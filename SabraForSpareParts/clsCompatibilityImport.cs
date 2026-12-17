using ClosedXML.Excel;
using Sabra.DataLayer;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SabraForSpareParts
{
    /// <summary>
    /// استيراد توافق القطع مع السيارات من ملف Excel.
    ///
    /// الأعمدة المتوقعة في أول صف (الترتيب مش مهم، الأسماء هي اللي بتحدد):
    ///   اسم القطعة  |  باركود  |  شركة السيارة  |  الموديل  |  السنوات
    ///
    /// القطعة بتتحدد بالباركود الأول، ولو مفيش باركود بالاسم بالظبط — لأن التوافق
    /// في الداتابيز مربوط برقم القطعة (Part_ID) مش باسمها.
    /// كل صف بيمر على clsCompatibilityBusiness.Add، فالتكرار والتحقق زي الإضافة اليدوية.
    /// </summary>
    public static class clsCompatibilityImport
    {
        public class ImportResult
        {
            public int Added { get; set; }
            public int Skipped { get; set; }
            public List<string> Problems { get; } = new List<string>();
            public int TotalRows { get; set; }

            public string Summary =>
                $"تمت إضافة {Added} توافق من {TotalRows} صف. اتخطّى {Skipped}." +
                (Problems.Count == 0 ? string.Empty : Environment.NewLine + "أول المشاكل:" + Environment.NewLine +
                    string.Join(Environment.NewLine, Problems.Take(10)));
        }

        private static readonly string[] PartHeaders = { "اسم القطعة", "القطعة", "الصنف", "part", "partname" };
        private static readonly string[] BarcodeHeaders = { "باركود", "الباركود", "barcode" };
        private static readonly string[] MakeHeaders = { "شركة السيارة", "الشركة", "ماركة السيارة", "make", "brand" };
        private static readonly string[] ModelHeaders = { "الموديل", "موديل", "model" };
        private static readonly string[] YearsHeaders = { "السنوات", "سنوات التشغيل", "سنة", "years", "yearrange" };

        public static ImportResult Import(string filePath)
        {
            var result = new ImportResult();
            var business = new clsCompatibilityBusiness();
            var inventoryBusiness = new clsInventoryBusiness();

            using var workbook = new XLWorkbook(filePath);
            var sheet = workbook.Worksheets.First();

            var headerRow = sheet.Row(1);
            var lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
            var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;

            if (lastColumn == 0 || lastRow < 2)
                throw new InvalidOperationException("الملف فاضي أو مفيش صفوف بيانات بعد العناوين.");

            int partColumn = FindColumn(headerRow, lastColumn, PartHeaders);
            int barcodeColumn = FindColumn(headerRow, lastColumn, BarcodeHeaders);
            int makeColumn = FindColumn(headerRow, lastColumn, MakeHeaders);
            int modelColumn = FindColumn(headerRow, lastColumn, ModelHeaders);
            int yearsColumn = FindColumn(headerRow, lastColumn, YearsHeaders);

            if (partColumn == 0 && barcodeColumn == 0)
                throw new InvalidOperationException(
                    "مالقيتش عمود «اسم القطعة» ولا «باركود» في أول صف. الأعمدة المتوقعة: " +
                    "اسم القطعة / باركود / شركة السيارة / الموديل / السنوات.");

            if (makeColumn == 0 || modelColumn == 0)
                throw new InvalidOperationException(
                    "مالقيتش عمود «شركة السيارة» أو «الموديل» في أول صف.");

            // فهرس المخزون مرة واحدة بدل استعلام لكل صف
            var inventory = inventoryBusiness.GetAll();

            if (!inventory.Success || inventory.Data == null)
                throw new InvalidOperationException("تعذر تحميل المخزون: " + inventory.Message);

            var byBarcode = new Dictionary<string, InventoryItem>(StringComparer.OrdinalIgnoreCase);
            var byName = new Dictionary<string, InventoryItem>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in inventory.Data.Where(i => !i.IsDeleted))
            {
                if (!string.IsNullOrWhiteSpace(item.Barcode) && !byBarcode.ContainsKey(item.Barcode.Trim()))
                    byBarcode[item.Barcode.Trim()] = item;

                if (!string.IsNullOrWhiteSpace(item.PartName) && !byName.ContainsKey(item.PartName.Trim()))
                    byName[item.PartName.Trim()] = item;
            }

            for (int row = 2; row <= lastRow; row++)
            {
                var partName = GetText(sheet, row, partColumn);
                var barcode = GetText(sheet, row, barcodeColumn);
                var make = GetText(sheet, row, makeColumn);
                var model = GetText(sheet, row, modelColumn);
                var years = GetText(sheet, row, yearsColumn);

                if (string.IsNullOrWhiteSpace(partName) && string.IsNullOrWhiteSpace(barcode) &&
                    string.IsNullOrWhiteSpace(make) && string.IsNullOrWhiteSpace(model))
                    continue; // صف فاضي

                result.TotalRows++;

                InventoryItem? part = null;

                if (!string.IsNullOrWhiteSpace(barcode))
                    byBarcode.TryGetValue(barcode, out part);

                if (part == null && !string.IsNullOrWhiteSpace(partName))
                    byName.TryGetValue(partName, out part);

                if (part == null)
                {
                    result.Skipped++;
                    result.Problems.Add($"صف {row}: مفيش قطعة بالباركود «{barcode}» ولا بالاسم «{partName}».");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
                {
                    result.Skipped++;
                    result.Problems.Add($"صف {row}: شركة السيارة أو الموديل ناقص.");
                    continue;
                }

                var add = business.Add(new CarCompatibility
                {
                    PartID = part.PartID,
                    CarMake = make,
                    CarModel = model,
                    YearRange = string.IsNullOrWhiteSpace(years) ? null! : years
                });

                if (add.Success)
                {
                    result.Added++;
                }
                else
                {
                    result.Skipped++;
                    result.Problems.Add($"صف {row} ({part.PartName}): {add.Message}");
                }
            }

            clsLogger.Info(
                $"استيراد توافق من Excel: {filePath} — اتضاف {result.Added}، اتخطّى {result.Skipped} من {result.TotalRows}",
                "import");

            return result;
        }

        /// <summary>بيكتب قالب Excel فيه العناوين وصف مثال، عشان العميل يملا ويستورد.</summary>
        public static void SaveTemplate(string filePath)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("توافق السيارات");

            string[] headers = { "اسم القطعة", "باركود", "شركة السيارة", "الموديل", "السنوات" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = sheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            // صف مثال يوضح الصيغة المطلوبة
            sheet.Cell(2, 1).Value = "فلتر زيت OC90";
            sheet.Cell(2, 2).Value = "6220000000000";
            sheet.Cell(2, 3).Value = "تويوتا";
            sheet.Cell(2, 4).Value = "كورولا";
            sheet.Cell(2, 5).Value = "2018-2023";

            sheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);

            clsLogger.Info("تم إنشاء قالب استيراد التوافق: " + filePath, "import");
        }

        private static int FindColumn(IXLRow headerRow, int lastColumn, string[] candidates)
        {
            for (int column = 1; column <= lastColumn; column++)
            {
                var text = headerRow.Cell(column).GetString()?.Trim();

                if (string.IsNullOrWhiteSpace(text))
                    continue;

                foreach (var candidate in candidates)
                    if (text.Equals(candidate, StringComparison.OrdinalIgnoreCase) ||
                        text.Contains(candidate, StringComparison.OrdinalIgnoreCase))
                        return column;
            }

            return 0;
        }

        private static string GetText(IXLWorksheet sheet, int row, int column)
            => column <= 0 ? string.Empty : sheet.Cell(row, column).GetString()?.Trim() ?? string.Empty;
    }
}
