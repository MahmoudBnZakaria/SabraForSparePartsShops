/* =====================================================================================
   Sabra — إصلاح إجراءات الداتابيز اللي البرنامج بينادي عليها ومالهاش وجود
   =====================================================================================

   المشكلة اللي الملف ده بيحلها:
   - لوحة التحكم: SQL error 8144 — Procedure or function sp_Report_TopSellingParts
     has too many arguments specified. السبب إن نسخة الإجراء في الداتابيز أقدم من
     الكود، وملهاش بارامترات الفترة (@From و @To) اللي الكود بيبعتها.
   - شاشة المخزون: sp_Inventory_SearchPaged مش موجودة خالص في الداتابيز.
   - شاشة توافق السيارات: sp_CarCompatibility_GetAll مش موجودة خالص في الداتابيز.

   الملف بيحدّث ٣ إجراءات مخزّنة بس، وبستخدم CREATE OR ALTER:
   آمن إنك تشغّله أكتر من مرة، ومش بيمسح ولا بيغيّر أي بيانات أو جداول.

   طريقة التشغيل: افتح SQL Server Management Studio → اختار قاعدة بيانات صبرة →
   افتح الملف ده → Execute.

   بعد التنفيذ: شغّل database/99_verify.sql للتأكد إن كل الإجراءات موجودة،
   وبعدها اعمل Restart للبرنامج.
===================================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- ١. sp_Report_TopSellingParts — بارامترات فترة اختيارية (خطأ 8144) ---------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_TopSellingParts]
    @Top  INT      = 10,
    @From DATETIME2 = NULL,
    @To   DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- من غير فترة: نفس نتيجة العرض القديم (لوحة التحكم بتستدعيها كده).
    IF @From IS NULL AND @To IS NULL
    BEGIN
        SELECT TOP (@Top) *
        FROM dbo.V_Top_Selling_Parts
        ORDER BY Total_Qty_Sold DESC;

        RETURN;
    END

    -- مع فترة: نفس الحساب بس على الفواتير اللي جوه الفترة،
    -- عشان التقرير المالي ما يخلطش أرقام فترتين.
    SELECT TOP (@Top)
        inv.Part_ID,
        inv.Barcode,
        inv.Part_Name,
        c.Category_Name,
        b.Brand_Name,
        SUM(id.Quantity)                                        AS Total_Qty_Sold,
        SUM(id.Line_Total)                                      AS Total_Revenue,
        SUM(id.Quantity * id.Unit_Cost)                         AS Total_Cost,
        SUM(id.Line_Total) - SUM(id.Quantity * id.Unit_Cost)    AS Total_Profit,
        COUNT(DISTINCT id.Invoice_ID)                           AS Invoice_Count,
        inv.Current_Stock,
        inv.Selling_Price,
        MAX(si.Date_Time)                                       AS Last_Sale_Date
    FROM dbo.INVENTORY inv
    INNER JOIN dbo.INVOICE_DETAILS id ON inv.Part_ID = id.Part_ID
    INNER JOIN dbo.SALES_INVOICES si  ON id.Invoice_ID = si.Invoice_ID
    LEFT JOIN dbo.CATEGORIES c ON inv.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS b     ON inv.Brand_ID    = b.Brand_ID
    WHERE inv.Is_Deleted = 0
      AND (@From IS NULL OR si.Date_Time >= @From)
      AND (@To   IS NULL OR si.Date_Time <  DATEADD(DAY, 1, @To))
    GROUP BY
        inv.Part_ID, inv.Barcode, inv.Part_Name,
        c.Category_Name, b.Brand_Name,
        inv.Current_Stock, inv.Selling_Price
    ORDER BY Total_Qty_Sold DESC, inv.Part_ID;
END
GO

/* ---------- ٢. sp_Inventory_SearchPaged — بحث وترقيم صفحات المخزون ---------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_SearchPaged]
    @Keyword     NVARCHAR(200) = NULL,
    @CategoryID  INT           = NULL,
    @BrandID     INT           = NULL,
    @StockFilter NVARCHAR(10)  = NULL,   -- 'low' | 'zero' | NULL
    @PageNumber  INT           = 1,
    @PageSize    INT           = 50,
    @TotalCount  INT           = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize   IS NULL OR @PageSize   < 1 SET @PageSize   = 50;
    IF @PageSize   > 500 SET @PageSize = 500;

    DECLARE @kw NVARCHAR(202) = N'%' + ISNULL(@Keyword, N'') + N'%';

    SELECT @TotalCount = COUNT(*)
    FROM dbo.INVENTORY i
    WHERE i.Is_Deleted = 0
      AND (@Keyword IS NULL OR i.Part_Name LIKE @kw OR i.Barcode LIKE @kw OR i.Technical_Number LIKE @kw)
      AND (@CategoryID IS NULL OR i.Category_ID = @CategoryID)
      AND (@BrandID    IS NULL OR i.Brand_ID    = @BrandID)
      AND (
            @StockFilter IS NULL
         OR (@StockFilter = 'low'  AND i.Current_Stock <= i.Min_Limit AND i.Current_Stock > 0)
         OR (@StockFilter = 'zero' AND i.Current_Stock = 0)
          );

    SELECT i.*, c.Category_Name, b.Brand_Name, u.Unit_Name, s.Supplier_Name
    FROM dbo.INVENTORY i
    LEFT JOIN dbo.CATEGORIES c ON i.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS     b ON i.Brand_ID    = b.Brand_ID
    LEFT JOIN dbo.UNITS      u ON i.Unit_ID     = u.Unit_ID
    LEFT JOIN dbo.SUPPLIERS  s ON i.Supplier_ID = s.Supplier_ID
    WHERE i.Is_Deleted = 0
      AND (@Keyword IS NULL OR i.Part_Name LIKE @kw OR i.Barcode LIKE @kw OR i.Technical_Number LIKE @kw)
      AND (@CategoryID IS NULL OR i.Category_ID = @CategoryID)
      AND (@BrandID    IS NULL OR i.Brand_ID    = @BrandID)
      AND (
            @StockFilter IS NULL
         OR (@StockFilter = 'low'  AND i.Current_Stock <= i.Min_Limit AND i.Current_Stock > 0)
         OR (@StockFilter = 'zero' AND i.Current_Stock = 0)
          )
    -- بند ٩٨: ترقيم الصفحات لازم يكون ثابت. الأسماء المتساوية من غير مفتاح فاصل
    -- كانت ممكن تتكرر في صفحة وتغيب من اللي بعدها.
    ORDER BY i.Part_Name, i.Part_ID
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY
    OPTION (RECOMPILE);
END
GO

/* ---------- ٣. sp_CarCompatibility_GetAll — توافق قطع الغيار مع السيارات ---------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_CarCompatibility_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cc.*, i.Part_Name
    FROM dbo.CAR_COMPATIBILITY cc
    JOIN dbo.INVENTORY i ON cc.Part_ID = i.Part_ID
    ORDER BY i.Part_Name, cc.Car_Make, cc.Car_Model;
END
GO
