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

        /// <summary>صف من الملف بعد ما اتحوّل لقطعة، مع سبب رفضه لو فيه مشكلة.</summary>
        public class ImportRow
        {
            public int RowNumber { get; set; }
            public int PartID { get; set; }
            public string PartName { get; set; } = string.Empty;
            public string CarMake { get; set; } = string.Empty;
            public string CarModel { get; set; } = string.Empty;
            public string? YearRange { get; set; }

            /// <summary>فاضي = الصف سليم وجاهز للإضافة.</summary>
            public string Error { get; set; } = string.Empty;

            public bool IsValid => string.IsNullOrEmpty(Error);
        }

        /// <summary>معاينة الملف قبل الحفظ: كل الصفوف وأسباب الرفض.</summary>
        public class ImportPreview
        {
            public int TotalRows { get; set; }
            public List<ImportRow> Rows { get; } = new List<ImportRow>();

            public List<ImportRow> ValidRows => Rows.Where(r => r.IsValid).ToList();

            public List<ImportRow> RejectedRows => Rows.Where(r => !r.IsValid).ToList();

            public string Describe()
            {
                var lines = new List<string>
                {
                    $"الملف فيه {TotalRows} صف: {ValidRows.Count} جاهز للإضافة، {RejectedRows.Count} فيه مشكلة."
                };

                foreach (var row in RejectedRows.Take(15))
                    lines.Add($"صف {row.RowNumber}: {row.Error}");

                if (RejectedRows.Count > 15)
                    lines.Add($"...و{RejectedRows.Count - 15} صف كمان.");

                return string.Join(Environment.NewLine, lines);
            }
        }

        private static readonly string[] PartHeaders = { "اسم القطعة", "القطعة", "الصنف", "part", "partname" };
        private static readonly string[] BarcodeHeaders = { "باركود", "الباركود", "barcode" };
        private static readonly string[] MakeHeaders = { "شركة السيارة", "الشركة", "ماركة السيارة", "make", "brand" };
        private static readonly string[] ModelHeaders = { "الموديل", "موديل", "model" };
        private static readonly string[] YearsHeaders = { "السنوات", "سنوات التشغيل", "سنة", "years", "yearrange" };

        /// <summary>
        /// بيقرا الملف ويرجّع معاينة كاملة من غير أي كتابة في الداتابيز.
        /// القطعة بتتحدد بالباركود؛ ولو الصف فيه باركود مش موجود في المخزون
        /// بنرفض الصف وما بنرجعش للاسم (ده كان بيسند التوافق لقطعة غلط).
        /// الاسم بيتستخدم بس لما الباركود يبقى فاضي، ولازم يكون مطابق لقطعة واحدة.
        /// </summary>
        public static ImportPreview Preview(string filePath)
        {
            var preview = new ImportPreview();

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
            var inventory = new clsInventoryBusiness().GetAll();

            if (!inventory.Success || inventory.Data == null)
                throw new InvalidOperationException("تعذر تحميل المخزون: " + inventory.Message);

            var byBarcode = new Dictionary<string, InventoryItem>(StringComparer.OrdinalIgnoreCase);
            var byName = new Dictionary<string, List<InventoryItem>>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in inventory.Data.Where(i => !i.IsDeleted))
            {
                if (!string.IsNullOrWhiteSpace(item.Barcode))
                    byBarcode[item.Barcode.Trim()] = item;

                if (string.IsNullOrWhiteSpace(item.PartName))
                    continue;

                string name = item.PartName.Trim();

                if (!byName.TryGetValue(name, out var matches))
                {
                    matches = new List<InventoryItem>();
                    byName[name] = matches;
                }

                matches.Add(item);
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

                preview.TotalRows++;

                var importRow = new ImportRow
                {
                    RowNumber = row,
                    PartName = partName ?? string.Empty,
                    CarMake = make ?? string.Empty,
                    CarModel = model ?? string.Empty,
                    YearRange = string.IsNullOrWhiteSpace(years) ? null : years
                };

                InventoryItem? part = null;

                if (!string.IsNullOrWhiteSpace(barcode))
                {
                    byBarcode.TryGetValue(barcode.Trim(), out part);

                    if (part == null)
                        importRow.Error = $"الباركود «{barcode}» مش موجود في المخزون.";
                }
                else if (!string.IsNullOrWhiteSpace(partName))
                {
                    if (!byName.TryGetValue(partName.Trim(), out var matches) || matches.Count == 0)
                    {
                        importRow.Error = $"مفيش قطعة بالاسم «{partName}».";
                    }
                    else if (matches.Count > 1)
                    {
                        importRow.Error =
                            $"الاسم «{partName}» مكرر على {matches.Count} قطع — اكتب الباركود بدل الاسم.";
                    }
                    else
                    {
                        part = matches[0];
                    }
                }
                else
                {
                    importRow.Error = "الصف مفيهوش باركود ولا اسم قطعة.";
                }

                if (part == null)
                {
                    preview.Rows.Add(importRow);
                    continue;
                }

                importRow.PartID = part.PartID;
                importRow.PartName = part.PartName ?? importRow.PartName;

                if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
                    importRow.Error = "شركة السيارة أو الموديل ناقص.";

                preview.Rows.Add(importRow);
            }

            return preview;
        }

        /// <summary>
        /// بيضيف الصفوف السليمة من المعاينة في معاملة واحدة.
        /// الصفوف اللي فيها مشكلة مش بتتكتب، والمستخدم شافها قبل كده في المعاينة.
        /// </summary>
        public static ImportResult Apply(ImportPreview preview)
        {
            var result = new ImportResult
            {
                TotalRows = preview?.TotalRows ?? 0
            };

            if (preview == null)
                return result;

            foreach (var rejected in preview.RejectedRows)
            {
                result.Skipped++;
                result.Problems.Add($"صف {rejected.RowNumber}: {rejected.Error}");
            }

            var business = new clsCompatibilityBusiness();
            var existing = business.GetAll();

            if (!existing.Success || existing.Data == null)
                throw new InvalidOperationException("تعذر تحميل التوافقات الحالية: " + existing.Message);

            var seen = new HashSet<string>(
                existing.Data.Select(BuildKey), StringComparer.OrdinalIgnoreCase);

            var toInsert = new List<CarCompatibility>();

            foreach (var row in preview.ValidRows)
            {
                var cc = new CarCompatibility
                {
                    PartID = row.PartID,
                    CarMake = row.CarMake.Trim(),
                    CarModel = row.CarModel.Trim(),
                    YearRange = row.YearRange
                };

                string key = BuildKey(cc);

                if (!seen.Add(key))
                {
                    result.Skipped++;
                    result.Problems.Add($"صف {row.RowNumber} ({row.PartName}): التوافق ده مسجل بالفعل.");
                    continue;
                }

                toInsert.Add(cc);
            }

            if (toInsert.Count > 0)
            {
                var addRange = business.AddRange(toInsert);

                if (addRange == null || !addRange.Success)
                {
                    result.Skipped += toInsert.Count;
                    result.Problems.Add("تعذر حفظ الدفعة: " + (addRange?.Message ?? "خطأ غير معروف"));

                    return result;
                }

                result.Added = addRange.Data;
            }

            clsLogger.Info(
                $"استيراد توافق من Excel: اتضاف {result.Added}، اتخطّى {result.Skipped} من {result.TotalRows}",
                "import");

            return result;
        }

        /// <summary>قراءة الملف وإضافة الصفوف السليمة على طول (من غير معاينة منفصلة).</summary>
        public static ImportResult Import(string filePath)
        {
            return Apply(Preview(filePath));
        }

        private static string BuildKey(CarCompatibility cc) =>
            $"{cc.PartID}|{(cc.CarMake ?? string.Empty).Trim()}|{(cc.CarModel ?? string.Empty).Trim()}|{(cc.YearRange ?? string.Empty).Trim()}";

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
