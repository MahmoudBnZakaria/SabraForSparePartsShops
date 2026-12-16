/* =====================================================================================
   08_partial_receipt.sql
   -------------------------------------------------------------------------------------
   الاستلام الجزئي لأوامر الشراء + تاريخ استلام قابل للتعديل.

   - بيتأكد إن حالة «مستلم جزئياً» موجودة في جدول حالات أمر الشراء.
   - بيضيف sp_PurchaseOrder_ReceivePartial اللي بتاخد كمية لكل سطر.
   - بيحدّث sp_PurchaseOrder_Receive عشان تاخد @ReceivedAt (اختياري، لو NULL بتاخد وقت التنفيذ).

   السكربت آمن للتشغيل أكتر من مرة (idempotent).
   ===================================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- 1) حالة «مستلم جزئياً» ---------- */
INSERT INTO dbo.Purchase_Order_Status (Status_Name)
SELECT N'مستلم جزئياً'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Purchase_Order_Status WHERE Status_Name = N'مستلم جزئياً');
GO

/* ---------- 2) sp_PurchaseOrder_Receive مع تاريخ استلام ---------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_Receive]
    @POID                   INT,
    @ReceivedStatusID       INT,
    @PurchaseMovementTypeID INT,
    @UserID                 INT,
    @ReceivedAt             DATETIME2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @When DATETIME2(7) = ISNULL(@ReceivedAt, SYSDATETIME());

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 FROM dbo.PURCHASE_ORDERS WITH (UPDLOCK, ROWLOCK)
            WHERE PO_ID = @POID AND Status_ID = @ReceivedStatusID
        )
        BEGIN
            RAISERROR(N'أمر الشراء هذا تم استلامه بالفعل.', 16, 1);
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.PURCHASE_ORDERS WHERE PO_ID = @POID)
        BEGIN
            RAISERROR(N'أمر الشراء غير موجود.', 16, 1);
        END

        UPDATE i
        SET i.Current_Stock = i.Current_Stock + (pod.Quantity - pod.Received_Quantity),
            i.Updated_At     = @When
        FROM dbo.INVENTORY i
        JOIN dbo.PURCHASE_ORDER_DETAILS pod ON pod.Part_ID = i.Part_ID
        WHERE pod.PO_ID = @POID AND pod.Received_Quantity < pod.Quantity;

        INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
        SELECT Part_ID, @PurchaseMovementTypeID, (Quantity - Received_Quantity), @UserID, @When,
               N'استلام أمر شراء رقم ' + CAST(@POID AS NVARCHAR(20))
        FROM dbo.PURCHASE_ORDER_DETAILS
        WHERE PO_ID = @POID AND Received_Quantity < Quantity;

        UPDATE dbo.PURCHASE_ORDER_DETAILS
        SET Received_Quantity = Quantity
        WHERE PO_ID = @POID;

        UPDATE dbo.PURCHASE_ORDERS
        SET Status_ID = @ReceivedStatusID, Received_At = @When
        WHERE PO_ID = @POID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks)
        VALUES (N'PurchaseOrder', @POID, N'Receive', @UserID, @When, N'استلام بضاعة أمر الشراء');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

/* ---------- 3) sp_PurchaseOrder_ReceivePartial : كمية لكل سطر ---------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_ReceivePartial]
    @POID                   INT,
    @PartialStatusID        INT,
    @ReceivedStatusID       INT,
    @PurchaseMovementTypeID INT,
    @UserID                 INT,
    @Lines                  NVARCHAR(MAX),          -- [{"PartID":1,"Quantity":5}, ...]
    @ReceivedAt             DATETIME2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @When DATETIME2(7) = ISNULL(@ReceivedAt, SYSDATETIME());

    IF @Lines IS NULL OR LTRIM(RTRIM(@Lines)) = N'' OR ISJSON(@Lines) <> 1
    BEGIN
        RAISERROR(N'تفاصيل الاستلام غير صحيحة.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.PURCHASE_ORDERS WITH (UPDLOCK, ROWLOCK) WHERE PO_ID = @POID)
        BEGIN
            RAISERROR(N'أمر الشراء غير موجود.', 16, 1);
        END

        IF EXISTS (SELECT 1 FROM dbo.PURCHASE_ORDERS WHERE PO_ID = @POID AND Status_ID = @ReceivedStatusID)
        BEGIN
            RAISERROR(N'أمر الشراء هذا تم استلامه بالفعل.', 16, 1);
        END

        DECLARE @Items TABLE (Part_ID INT PRIMARY KEY, Quantity INT NOT NULL);

        INSERT INTO @Items (Part_ID, Quantity)
        SELECT PartID, SUM(Quantity)
        FROM OPENJSON(@Lines) WITH (PartID INT '$.PartID', Quantity INT '$.Quantity')
        WHERE PartID IS NOT NULL
        GROUP BY PartID;

        IF NOT EXISTS (SELECT 1 FROM @Items)
        BEGIN
            RAISERROR(N'مفيش أي كمية للاستلام.', 16, 1);
        END

        IF EXISTS (SELECT 1 FROM @Items WHERE Quantity <= 0)
        BEGIN
            RAISERROR(N'الكمية لازم تكون أكبر من صفر.', 16, 1);
        END

        IF EXISTS (
            SELECT 1 FROM @Items i
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.PURCHASE_ORDER_DETAILS d
                WHERE d.PO_ID = @POID AND d.Part_ID = i.Part_ID)
        )
        BEGIN
            RAISERROR(N'فيه صنف مش تابع لأمر الشراء ده.', 16, 1);
        END

        IF EXISTS (
            SELECT 1 FROM @Items i
            JOIN dbo.PURCHASE_ORDER_DETAILS d
              ON d.PO_ID = @POID AND d.Part_ID = i.Part_ID
            WHERE i.Quantity > (d.Quantity - d.Received_Quantity)
        )
        BEGIN
            RAISERROR(N'الكمية المستلمة أكبر من المتبقي في أمر الشراء.', 16, 1);
        END

        UPDATE inv
        SET inv.Current_Stock = inv.Current_Stock + x.Quantity,
            inv.Updated_At    = @When
        FROM dbo.INVENTORY inv
        JOIN @Items x ON x.Part_ID = inv.Part_ID;

        INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
        SELECT x.Part_ID, @PurchaseMovementTypeID, x.Quantity, @UserID, @When,
               N'استلام جزئي أمر شراء رقم ' + CAST(@POID AS NVARCHAR(20))
        FROM @Items x;

        UPDATE d
        SET d.Received_Quantity = d.Received_Quantity + x.Quantity
        FROM dbo.PURCHASE_ORDER_DETAILS d
        JOIN @Items x ON x.Part_ID = d.Part_ID
        WHERE d.PO_ID = @POID;

        DECLARE @AllReceived BIT =
            CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.PURCHASE_ORDER_DETAILS
                    WHERE PO_ID = @POID AND Received_Quantity < Quantity)
                 THEN 0 ELSE 1 END;

        UPDATE dbo.PURCHASE_ORDERS
        SET Status_ID   = CASE WHEN @AllReceived = 1 THEN @ReceivedStatusID ELSE @PartialStatusID END,
            Received_At = @When
        WHERE PO_ID = @POID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks)
        VALUES (N'PurchaseOrder', @POID,
                CASE WHEN @AllReceived = 1 THEN N'Receive' ELSE N'PartialReceive' END,
                @UserID, @When,
                CASE WHEN @AllReceived = 1 THEN N'استلام بضاعة أمر الشراء'
                     ELSE N'استلام جزئي لأمر الشراء' END);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT N'08_partial_receipt.sql: تم تنفيذ الاستلام الجزئي وتاريخ الاستلام.';
GO
