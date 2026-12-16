using Microsoft.Data.SqlClient;
using System.Linq;
using Sabra.DataLayer.DataAccess;
using Sabra.DataLayer.Models;
using Sabra.DataLayer.ModelsAndSP;
namespace Sabra.DataLayer
{

    public class clsCarCompatibilityDAL
    {
        private CarCompatibility MapItem(SqlDataReader r) => new CarCompatibility
        {
            CompatibilityID = r.GetInt("Compatibility_ID"),
            PartID = r.GetInt("Part_ID"),
            PartName = r.GetStr("Part_Name"),
            CarMake = r.GetStr("Car_Make"),
            CarModel = r.GetStr("Car_Model"),
            YearRange = r.GetStr("Year_Range")
        };

        public List<CarCompatibility> GetByPart(int partID)
        {
            var list = new List<CarCompatibility>();
            using (var conn = clsConnectionManager.GetConnection())
            using (var cmd = clsDBHelper.CreateSpCommand(conn, SP.CarCompatibility_GetByPart))
            {
                clsDBHelper.AddParam(cmd, "@PartID", partID);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapItem(r));
            }
            return list;
        }

        /// <summary>كل التوافقات المسجلة — للشاشة اللي بتعرض القائمة كاملة.</summary>
        public List<CarCompatibility> GetAll()
        {
            var list = new List<CarCompatibility>();
            using (var conn = clsConnectionManager.GetConnection())
            using (var cmd = clsDBHelper.CreateSpCommand(conn, SP.CarCompatibility_GetAll))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapItem(r));
            }
            return list;
        }

        public List<CarCompatibility> SearchByCar(string make, string model, string year = null)
        {
            var list = new List<CarCompatibility>();
            using (var conn = clsConnectionManager.GetConnection())
            using (var cmd = clsDBHelper.CreateSpCommand(conn, SP.CarCompatibility_SearchByCar))
            {
                clsDBHelper.AddParam(cmd, "@Make", make);
                clsDBHelper.AddParam(cmd, "@Model", model);
                clsDBHelper.AddParam(cmd, "@Year", year);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapItem(r));
            }
            return list;
        }

        public bool Add(CarCompatibility cc)
        {
            using (var conn = clsConnectionManager.GetConnection())
            using (var cmd = clsDBHelper.CreateSpCommand(conn, SP.CarCompatibility_Add))
            {
                clsDBHelper.AddParam(cmd, "@PartID", cc.PartID);
                clsDBHelper.AddParam(cmd, "@CarMake", cc.CarMake);
                clsDBHelper.AddParam(cmd, "@CarModel", cc.CarModel);
                clsDBHelper.AddParam(cmd, "@YearRange", cc.YearRange);
                conn.Open();
                return clsDBHelper.ExecuteBool(cmd);
            }
        }

        /// <summary>
        /// إضافة دفعة توافقات في معاملة واحدة: يا كلهم بيتضافوا يا مفيش حاجة بتتضاف.
        /// الاستيراد من Excel كان بيعمل Add لكل صف لوحده، فنجاح جزء من الملف
        /// قبل فشل الباقي كان بيسيب الملف نصه متسجل.
        /// </summary>
        public int AddRange(IEnumerable<CarCompatibility> items)
        {
            var list = (items ?? Enumerable.Empty<CarCompatibility>()).ToList();

            if (list.Count == 0)
                return 0;

            using var conn = clsConnectionManager.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                int added = 0;

                foreach (var cc in list)
                {
                    using var cmd = clsDBHelper.CreateSpCommand(conn, SP.CarCompatibility_Add, transaction);
                    clsDBHelper.AddParam(cmd, "@PartID", cc.PartID);
                    clsDBHelper.AddParam(cmd, "@CarMake", cc.CarMake);
                    clsDBHelper.AddParam(cmd, "@CarModel", cc.CarModel);
                    clsDBHelper.AddParam(cmd, "@YearRange", cc.YearRange);

                    clsDBHelper.ExecuteBool(cmd);
                    added++;
                }

                transaction.Commit();
                return added;
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // التراجع نفسه فشل: الخطأ الأصلي هو اللي بيتسجل.
                }

                throw;
            }
        }

        public bool Delete(int compatibilityID)
        {
            using (var conn = clsConnectionManager.GetConnection())
            using (var cmd = clsDBHelper.CreateSpCommand(conn, SP.CarCompatibility_Delete))
            {
                clsDBHelper.AddParam(cmd, "@CompatibilityID", compatibilityID);
                conn.Open();
                return clsDBHelper.ExecuteBool(cmd);
            }
        }
    }

}