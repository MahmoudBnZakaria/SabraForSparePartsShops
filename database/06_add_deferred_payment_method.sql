/* ============================================================
   06_add_deferred_payment_method.sql
   ------------------------------------------------------------
   إضافة طريقة دفع «آجل» للجداول المرجعية.

   ليه: الفاتورة الآجلة كانت بتتسجل بطريقة «نقدي» لأنها أول طريقة
   في الجدول، وده بيلخبط أي تقرير بيقرا طريقة الدفع.

   السكريبت ده آمن ويتنفذ أكتر من مرة: بيضيف الصف بس لو مش موجود.
   شغّله مرة واحدة على SabraForSparePartsDatabase في SSMS.
   ============================================================ */

USE [SabraForSparePartsDatabase];
GO

SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Payment_Methods WHERE Method_Name = N'آجل')
BEGIN
    INSERT INTO dbo.Payment_Methods (Method_Name) VALUES (N'آجل');
    PRINT N'تمت إضافة طريقة الدفع «آجل».';
END
ELSE
    PRINT N'طريقة الدفع «آجل» موجودة بالفعل، مفيش تغيير.';
GO

SELECT Payment_Method_ID, Method_Name FROM dbo.Payment_Methods ORDER BY Payment_Method_ID;
GO
