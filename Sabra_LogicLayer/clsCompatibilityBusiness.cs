using Sabra.DataLayer;
using Sabra.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabra.LogicLayer
{
    public class clsCompatibilityBusiness : clsBusinessBase
    {
        private readonly clsCarCompatibilityDAL _dal = new clsCarCompatibilityDAL();

        private const string InventoryAction = "توافق السيارات";

        public OperationResult<List<CarCompatibility>> GetAll() => Execute(()
            => PermissionFailure<List<CarCompatibility>>(Permission.Inventory, InventoryAction)
               ?? OperationResult<List<CarCompatibility>>.Ok(_dal.GetAll()));

        public OperationResult<List<CarCompatibility>> GetByPart(int partID) => Execute(()
            => PermissionFailure<List<CarCompatibility>>(Permission.Inventory, InventoryAction)
               ?? OperationResult<List<CarCompatibility>>.Ok(_dal.GetByPart(partID)));

        public OperationResult<List<CarCompatibility>> SearchByCar(string make, string model, string year = null) => Execute(() =>
        {
            var denied = PermissionFailure<List<CarCompatibility>>(Permission.Inventory, InventoryAction);
            if (denied != null) return denied;

            if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
                return OperationResult<List<CarCompatibility>>.Fail("يجب إدخال الشركة والموديل.");

            return OperationResult<List<CarCompatibility>>.Ok(
                _dal.SearchByCar(make.Trim(), model.Trim(), string.IsNullOrWhiteSpace(year) ? null : year.Trim()));
        });

        public OperationResult Add(CarCompatibility cc) => Execute(() =>
        {
            var guard = RequirePermission(Permission.Inventory, "تعديل توافق السيارات");
            if (!guard.Success) return guard;

            if (cc == null) return OperationResult.Fail("بيانات التوافق غير صحيحة.");
            if (cc.PartID <= 0) return OperationResult.Fail("يجب اختيار قطعة.");
            if (string.IsNullOrWhiteSpace(cc.CarMake) || string.IsNullOrWhiteSpace(cc.CarModel))
                return OperationResult.Fail("الشركة والموديل مطلوبان.");

            cc.CarMake = cc.CarMake.Trim();
            cc.CarModel = cc.CarModel.Trim();

            bool duplicate = _dal.GetByPart(cc.PartID).Any(x =>
                string.Equals(x.CarMake, cc.CarMake, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.CarModel, cc.CarModel, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.YearRange ?? "", cc.YearRange ?? "", StringComparison.OrdinalIgnoreCase));

            if (duplicate) return OperationResult.Fail("التوافق ده مسجل بالفعل للقطعة دي.");

            _dal.Add(cc);
            return OperationResult.Ok("تمت إضافة التوافق.");
        });

        /// <summary>
        /// إضافة دفعة توافقات في معاملة واحدة (بتستخدمها شاشة الاستيراد من Excel).
        /// </summary>
        public OperationResult<int> AddRange(List<CarCompatibility> items) => Execute(() =>
        {
            var guard = RequirePermission(Permission.Inventory, "تعديل توافق السيارات");
            if (!guard.Success) return OperationResult<int>.Fail(guard.Message);

            var list = (items ?? new List<CarCompatibility>())
                .Where(x => x != null && x.PartID > 0
                            && !string.IsNullOrWhiteSpace(x.CarMake)
                            && !string.IsNullOrWhiteSpace(x.CarModel))
                .ToList();

            if (list.Count == 0)
                return OperationResult<int>.Ok(0);

            foreach (var cc in list)
            {
                cc.CarMake = cc.CarMake.Trim();
                cc.CarModel = cc.CarModel.Trim();
            }

            return OperationResult<int>.Ok(_dal.AddRange(list));
        });

        public OperationResult Delete(int compatibilityID) => Execute(() =>
        {
            var guard = RequirePermission(Permission.Inventory, "تعديل توافق السيارات");
            if (!guard.Success) return guard;

            if (compatibilityID <= 0) return OperationResult.Fail("رقم التوافق غير صحيح.");
            _dal.Delete(compatibilityID);
            return OperationResult.Ok("تم حذف التوافق.");
        });
    }

}
