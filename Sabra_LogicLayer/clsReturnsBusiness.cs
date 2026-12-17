using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Sabra.DataLayer;
using Sabra.DataLayer.DataAccess;
using Sabra.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabra.LogicLayer
{

    public class clsReturnsBusiness : clsBusinessBase
    {
        private readonly clsReturnsDAL _returnsDAL = new clsReturnsDAL();
        private readonly clsInvoiceDAL _invoiceDAL = new clsInvoiceDAL();

        public OperationResult<List<Return>> GetAll(DateTime? from = null, DateTime? to = null) => Execute(()
            => OperationResult<List<Return>>.Ok(_returnsDAL.GetAll(from, to)));

        public OperationResult<List<ItemStatus>> GetItemStatuses() => Execute(()
            => OperationResult<List<ItemStatus>>.Ok(clsLookupCache.ItemStatuses));

        /// <summary>
        /// تسجيل مرتجع. الـ SP بتتحقق من الكمية المباعة فعليًا وبترجّع القطعة للمخزون
        /// لو الحالة "سليمة ترجع للمخزون". بعدها بنسوّي أثر المرتجع ماليًا:
        ///   - لو الفاتورة عليها مديونية → بنقلل المديونية بقيمة المرتجع.
        ///   - لو العميل دفع كاش وطلب فلوسه → refundCash = true بتصرف من الخزنة.
        /// </summary>
        public OperationResult ProcessReturn(Return ret, bool refundCash = false, int? paymentMethodID = null) => Execute(() =>
        {
            var guard = RequirePermission(Permission.Sales, "تسجيل المرتجعات");
                        if (!guard.Success) return guard;

            if (ret == null) return OperationResult.Fail("بيانات المرتجع غير صحيحة.");
            if (ret.Quantity <= 0) return OperationResult.Fail("الكمية المرتجعة يجب أن تكون أكبر من صفر.");
            if (string.IsNullOrWhiteSpace(ret.Reason)) return OperationResult.Fail("سبب الإرجاع مطلوب.");
            if (ret.StatusID <= 0) return OperationResult.Fail("يجب تحديد حالة الصنف المرتجع.");

            var invoice = _invoiceDAL.GetByID(ret.InvoiceID);
            if (invoice == null) return OperationResult.Fail("الفاتورة الأصلية غير موجودة.");

            var original = invoice.Details.FirstOrDefault(d => d.PartID == ret.PartID);
            if (original == null) return OperationResult.Fail("القطعة دي مش موجودة في الفاتورة الأصلية.");

            if (ret.Quantity > original.Quantity)
                return OperationResult.Fail(
                    $"الكمية المرتجعة ({ret.Quantity}) أكبر من الكمية في الفاتورة ({original.Quantity}).");

            if (refundCash)
            {
                if (!paymentMethodID.HasValue || !clsLookupCache.PaymentMethodExists(paymentMethodID.Value))
                    return OperationResult.Fail("يجب اختيار طريقة دفع صحيحة لرد المبلغ.");
                if (invoice.PaidAmount <= 0)
                    return OperationResult.Fail("الفاتورة دي مادفعش فيها العميل حاجة كاش.");
            }

            int acceptedStatusID = clsLookupCache.ItemStatusID(clsSystemNames.ItemBackToStock);
            int restockMovementID = clsLookupCache.MovementTypeID(clsSystemNames.MovSaleReturn);

            ret.ReturnDate = ret.ReturnDate == default ? DateTime.Today : ret.ReturnDate;
            ret.Reason = ret.Reason.Trim();

            decimal refunded;
            int returnID = _returnsDAL.Add(
                ret,
                clsAppSession.UserID,
                restockOnAccept: true,
                acceptedStatusID: acceptedStatusID,
                restockMovementTypeID: restockMovementID,
                refundCash: refundCash,
                paymentMethodID: refundCash ? paymentMethodID : null,
                refundAmount: out refunded);

            // (H3) تخفيض مديونية العميل والرد النقدي بقوا جوه sp_Returns_Add في نفس
            // المعاملة، فمفيش استدعاءات متسلسلة هنا تاني (كانت بتسيب المخزون والفلوس
            // في حالة مختلفة لو واحد منهم فشل).
            if (refunded > 0)
                return OperationResult.Ok($"تم تسجيل المرتجع ورد {refunded:N2} جنيه للعميل.", returnID);

            return OperationResult.Ok("تم تسجيل المرتجع بنجاح.", returnID);
        });
    }
}
