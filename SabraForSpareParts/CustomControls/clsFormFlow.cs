using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// تخطيط نماذج الإدخال: عنوان كل حقل مع حقله في خلية واحدة، والخلايا
    /// بتترص في عمود أو اتنين أو تلاتة حسب عرض الشاشة.
    ///
    /// قبل كده النموذج كان مرسوم لعرض ~١٤٠٠ بإحداثيات مطلقة، فأي شاشة أصغر
    /// كانت بتطلع حقول على X موجب كبير (بره البانل) أو X سالب. هنا المحتوى
    /// بيسكرول أفقيًا لو الشاشة أضيق من ٩٠٠، ومفيش حقل بيطلع بره المحتوى:
    /// عرض الحقل = عرض العمود ناقص هوامشه، مهما كان مقاس الشاشة.
    /// </summary>
    internal sealed class clsFormFlow
    {
        /// <summary>
        /// جدول ربط صريح: اسم الحقل ← عنوانه العربي.
        ///
        /// المصمم مش متسق: بعض الليبلات فوق حقولها وبعضها مرمي على بعد ٥٠٠ بكسل،
        /// فأي خوارزمية موضع هتنجح في ناس وتفشل في ناس. الجدول ده هو المصدر
        /// الوحيد للعنوان؛ وأي حقل مش موجود فيه بيتعرض باسمه الإنجليزي مؤقتًا.
        /// </summary>
        private static readonly Dictionary<string, string> Captions =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // إضافة / تعديل قطعة
                { "stxbxPartName", "أسم القطعة" },
                { "stxbxParcode", "الباركود" },
                { "stbxTechnicalNum", "الرقم الفني" },
                { "scbxClassification", "التصنيف" },
                { "scbxBrand", "الماركة" },
                { "scbxUnitOfSale", "وحدة البيع" },
                { "scbxSupplier", "المورد الأساسي" },
                { "stbxPurchasePrice", "سعر الشراء" },
                { "stbxSellPrice", "سعر البيع" },
                { "stbxProfitPercentage", "نسبة المكسب %" },
                { "stbxCurrentAmount", "الكمية الحالية" },
                { "stbxMiniAmount", "الحد الأدني" },
                { "stbxNotes", "ملاحظات" },
                { "stbxAlternativePart", "قطعة بديلة" },

                // أمر شراء جديد
                { "dtpPurchaseOrderDate", "تاريخ الطلب" },
                { "stbxAmount", "الكمية" },
                { "stbxAddPart", "القطعة" },
                { "addSupplier", "مورد جديد" },
                { "lblNewPurchaseOrderNumber", "رقم الطلب" },

                // إيصال استلام
                { "lblNewPurchaseOrderSupplier", "المورد" },
                { "lblNewPurchaseOrderReciveDate", "تاريخ الاستلام" },

                // فاتورة جديدة
                { "stxbCustomer", "العميل" },
                { "sabraNumericUpDownPrice", "السعر" },
                { "sabraNumericUpDownAmount", "الكمية" },
                { "numUpDownGlobalDiscount", "خصم عام" },
                { "sabraDateTimePicker1", "التاريخ" },
                { "lblInvoiceNumber", "رقم الفاتورة" },

                // الإعدادات
                { "stbxTheNameOfStore", "أسم المتجر" },
                { "stbxPhoneNumber", "رقم الهاتف" },
                { "stbxMainEmail", "البريد الإلكتروني" },
                { "stbxAddressOfStore", "عنوان المتجر" },
                { "sabraTextBoxCommercialregistrationnumber", "السجل التجاري" },
                { "sabraNumericUpDownNumberOfDaysForDeadStock", "أيام المخزون الميت" },

                // النسخ الاحتياطي
                { "stbxSaveLocationPath", "مسار الحفظ" },
                { "sabraTextBox1", "مجلد النسخ" },
                { "TimePicker", "وقت النسخ" },
                { "cmbxRepition", "التكرار" },
                { "checkBoxActiveAutomaticBackup", "نسخ تلقائي" },
            };

        /// <summary>ترتيب ظهور الحقول في النموذج — ترتيب الجدول فوق بالحرف.</summary>
        private static readonly Dictionary<string, int> Order =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        /// <summary>أقل عرض للمحتوى — تحته بيبقى فيه سكرول أفقي.</summary>
        public const int MinContentWidth = 900;

        static clsFormFlow()
        {
            int index = 0;

            foreach (string name in Captions.Keys)
                Order[name] = index++;
        }

        private const int CaptionHeight = 20;
        private const int FieldHeight = 34;
        private const int CellGap = 10;
        private const int SectionHeight = 32;

        private readonly TableLayoutPanel _content;
        private readonly Panel _body;
        private readonly List<Item> _items = new List<Item>();

        /// <summary>
        /// بانلات المصدر بعد ما محتواها اتنقل. بتتشال من الشجرة (وإلا بتفضل
        /// بإحداثياتها القديمة وتحدد ارتفاع الجذر) وبنسيبها عايشة عشان كود
        /// الشاشة اللي بيشاور عليها (Layout / Height) ما يقعش.
        /// </summary>
        private static readonly List<Control> _parked = new List<Control>();

        /// <summary>أزرار النموذج اللي كانت جوه بانلات الحقول — بتتحط في شريط الأزرار.</summary>
        public static readonly List<Control> ActionButtons = new List<Control>();

        /// <summary>سطر في اللوج لكل وحدة: الاسم والنوع والنص — للتشخيص البصري.</summary>
        private void Dump()
        {
            try
            {
                foreach (Item item in _items)
                {
                    Sabra.DataLayer.clsLogger.Info(
                        "حقل: " + (item.Field?.Name ?? "-") +
                        " (" + item.Field?.GetType().Name + ")" +
                        " عنوان: «" + (item.Caption?.Text ?? "-") + "»" +
                        (item.IsSection ? " [قسم]" : "") +
                        (item.Extra != null ? " + " + item.Extra.Name : ""),
                        "clsFormFlow");
                }
            }
            catch
            {
            }
        }

        private bool _reflowing;

        private sealed class Item
        {
            public Label Caption;
            public Control Field;
            public Control Extra;
            public bool IsSection;
            public string SectionTitle;
            public int FieldTop;
            public int FieldLeft;
            public int FieldWidth;
            public int FieldHeight;
            public Control Cell;
        }

        private clsFormFlow(Panel body, TableLayoutPanel content)
        {
            _body = body;
            _content = content;
        }

        /// <summary>الجسم اللي بيتحط في الشاشة (بيسكرول).</summary>
        public Panel Body => _body;

        /// <summary>
        /// بيبني جسم النموذج من بانلات الحقول. البانلات نفسها بتتشال من الشجرة
        /// (محتواها بس اللي بيتنقل).
        /// </summary>
        public static clsFormFlow Build(params Control[] sources)
        {
            var body = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            var flow = new clsFormFlow(body, content);

            List<Control> used = (sources ?? Array.Empty<Control>())
                .Where(s => s != null)
                .OrderBy(s => s.Top)
                .ToList();

            List<Control> children = used
                .SelectMany(s => s.Controls.Cast<Control>())
                .Where(c => !(c is DataGridView) && !(c is TableLayoutPanel))
                .ToList();

            flow.Collect(children);

            // البانلات نفسها بتخرج من الشاشة بعد ما محتواها اتنقل — كانت لسه
            // أبناء مباشرين بإحداثيات المصمم، فالجذر كان بيطلع ٩٣٠ في شاشة ٧٦٨.
            foreach (Control panel in used)
            {
                if (panel.Parent != null)
                    panel.Parent.Controls.Remove(panel);

                _parked.Add(panel);
            }

            body.Controls.Add(content);

            body.SizeChanged += (_, _) => flow.Reflow();

            flow.Reflow();

            return flow;
        }

        /// <summary>تجميع الحقول في وحدات (عنوان + حقل + زرار صغير ملزوق).</summary>
        private void Collect(List<Control> children)
        {
            List<Label> labels = children.OfType<Label>().ToList();

            // الأزرار مش حقول إدخال — بتتحط في شريط الأزرار تحت، مش في خلية.
            // الزرار اللي مالوش نص بيتشال: زرار أزرق فاضي أسوأ من مفيش زرار.
            foreach (Button button in children.OfType<Button>())
            {
                if (string.IsNullOrWhiteSpace(button.Text))
                {
                    button.Parent?.Controls.Remove(button);
                    _parked.Add(button);

                    continue;
                }

                ActionButtons.Add(button);
            }

            List<Control> fields = children
                .Where(c => c is not Label && !(c is Panel) && !(c is Button))
                .ToList();

            // عناوين الأقسام (slbl*) بتتعرض كسطر بعرض النموذج، ومش داخلة
            // في القرعة بتاعة ربط العنوان بالحقل.
            var captions = new List<Label>();

            foreach (Label label in labels)
            {
                if ((label.Name ?? string.Empty).StartsWith("slbl", StringComparison.OrdinalIgnoreCase) &&
                    label.Width > 200)
                {
                    _items.Add(new Item
                    {
                        IsSection = true,
                        SectionTitle = label.Text,
                        FieldTop = label.Top,
                        FieldLeft = label.Left
                    });

                    continue;
                }

                captions.Add(label);
            }

            var units = fields
                .Select(field => new Item
                {
                    Field = field,
                    FieldTop = field.Top,
                    FieldLeft = field.Left,
                    FieldWidth = field.Width,
                    FieldHeight = field.Height
                })
                .ToList();

            // ١) الجدول الصريح: هو المصدر الأول للعنوان.
            foreach (Item unit in units)
            {
                string name = unit.Field?.Name ?? string.Empty;

                if (Captions.TryGetValue(name, out string caption))
                    unit.Caption = NewCaption(caption);
            }

            // ٢) أي حقل مش في الجدول بيتعرض باسمه الإنجليزي — مفيش استنتاج
            //    من الإحداثيات خالص (المصمم نفسه مش متسق).
            foreach (Item unit in units.Where(u => u.Caption == null))
                unit.Caption = NewCaption(unit.Field?.Name ?? "حقل");

            // الأزرار الصغيرة (زي «إضافة تصنيف») كانت بتتحط جوه خلية الحقل،
            // وده كان بيقص الحقل نفسه (الكومبو كان بيطلع خط أفقي). بتروح
            // شريط الأزرار مع باقي أزرار النموذج.
            foreach (Control child in children.Where(c => c.GetType().Name.Contains("Icon")))
                ActionButtons.Add(child);

            // عنوان من غير حقل = خلية فاضية على الشاشة، فمش بنعرضه.
            // الترتيب: ترتيب الجدول (المنطقي) الأول، وبعده موضع الحقل في المصمم.
            _items.AddRange(
                units
                    .Where(u => u.Field != null)
                    .OrderBy(u => OrderOf(u.Field?.Name))
                    .ThenBy(u => u.FieldTop)
                    .ThenByDescending(u => u.FieldLeft));

            Dump();
        }

        /// <summary>ترتيب الحقل حسب الجدول؛ اللي مش في الجدول بيروح آخر النموذج.</summary>
        private static int OrderOf(string name)
        {
            if (!string.IsNullOrWhiteSpace(name) && Order.TryGetValue(name, out int index))
                return index;

            return 1000;
        }

        /// <summary>عنوان جديد بنكتبه إحنا — مش ليبل المصمم.</summary>
        private static Label NewCaption(string text)
        {
            return new Label
            {
                Text = text ?? string.Empty,
                AutoSize = false,
                Height = 20,
                TextAlign = ContentAlignment.MiddleRight,
                Font = clsTheme.Font(9F),
                ForeColor = clsTheme.TextMuted,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                RightToLeft = RightToLeft.Yes
            };
        }

        /// <summary>عدد الأعمدة حسب عرض الجسم.</summary>
        private int Columns()
        {
            int width = Math.Max(_body.ClientSize.Width, MinContentWidth);

            if (width < 900)
                return 1;

            return width < 1200 ? 2 : 3;
        }

        private void Reflow()
        {
            if (_body == null || _body.IsDisposed || _content == null)
                return;

            // السكرول بيغيّر ClientSize، وClientSize بيرفع SizeChanged اللي
            // بينادي Reflow تاني — القفل ده بيمنع الحلقة.
            if (_reflowing)
                return;

            _reflowing = true;

            int bodyWidth = _body.ClientSize.Width;

            int contentWidth = Math.Max(MinContentWidth, bodyWidth - 4);

            int columns = Columns();

            _content.SuspendLayout();

            try
            {
                _content.Controls.Clear();
                _content.ColumnStyles.Clear();
                _content.RowStyles.Clear();

                _content.ColumnCount = columns;
                _content.RowCount = 0;

                for (int c = 0; c < columns; c++)
                    _content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));

                int row = 0;
                int column = 0;

                foreach (Item item in _items)
                {
                    if (item.IsSection)
                    {
                        if (column > 0)
                        {
                            row++;
                            column = 0;
                        }

                        var title = new Label
                        {
                            Text = item.SectionTitle ?? string.Empty,
                            Dock = DockStyle.Fill,
                            AutoSize = false,
                            TextAlign = ContentAlignment.MiddleRight,
                            Font = clsTheme.Font(10F, FontStyle.Bold),
                            ForeColor = clsTheme.TextBody,
                            Margin = new Padding(4, 4, 4, 0)
                        };

                        _content.RowStyles.Add(new RowStyle(SizeType.Absolute, SectionHeight));
                        clsTableLayoutSafe.Place(_content, title, 0, row, columns, 1);

                        row++;

                        continue;
                    }

                    Control cell = BuildCell(item, contentWidth / columns, row, column);

                    Sabra.DataLayer.clsLogger.Info(
                        "عنوان مضاف: «" + (item.Caption?.Text ?? "-") + "» للخلية " + row + "," + column +
                        " visible=" + (item.Caption?.Visible.ToString() ?? "false") +
                        " field=" + (item.Field?.Name ?? "-"),
                        "clsFormFlow");

                    _content.RowStyles.Add(new RowStyle(SizeType.Absolute, CaptionHeight + FieldHeight + CellGap));
                    clsTableLayoutSafe.Place(_content, cell, column, row);

                    column++;

                    if (column >= columns)
                    {
                        column = 0;
                        row++;
                    }
                }

                if (column > 0)
                    row++;

                _content.RowCount = Math.Max(1, row);
                _content.Width = contentWidth;
                _content.Height = Math.Max(
                    SectionHeight,
                    (int)_content.RowStyles.Cast<RowStyle>().Sum(r => r.Height));

                foreach (Item item in _items)
                {
                    if (item.Caption == null)
                        continue;

                    Rectangle bounds = item.Caption.Bounds;

                    Sabra.DataLayer.clsLogger.Info(
                        "عنوان: «" + item.Caption.Text + "» bounds=(" + bounds.X + "," + bounds.Y + "," +
                        bounds.Width + "," + bounds.Height + ") cellSize=(" +
                        (item.Cell?.Width ?? 0) + "," + (item.Cell?.Height ?? 0) + ") field=" +
                        (item.Field?.Name ?? "-"),
                        "clsFormFlow");
                }

                var wanted = new Size(contentWidth, _content.Height);

                if (_body.AutoScrollMinSize != wanted)
                    _body.AutoScrollMinSize = wanted;
            }
            finally
            {
                _content.ResumeLayout(true);

                _reflowing = false;
            }
        }

        /// <summary>
        /// أزرار شريط النموذج (حفظ/إلغاء): بتترص من اليمين للشمال بعرض ثابت
        /// في نص ارتفاع الشريط. الشريط نفسه كان بيحتفظ بإحداثيات المصمم،
        /// فكان زرار الحفظ بيقع على X=1247 في شريط عرضه ٩٧٥.
        /// </summary>
        public static void ArrangeButtons(Control bar, int buttonHeight = 40, int gap = 8, int padding = 12)
        {
            if (bar == null)
                return;

            void Arrange()
            {
                if (bar.IsDisposed || bar.ClientSize.Width <= 0)
                    return;

                var buttons = bar.Controls.Cast<Control>()
                    .Where(c => c is Button)
                    .OrderByDescending(c => c.Left)
                    .ToList();

                int x = bar.ClientSize.Width - padding;

                foreach (Control button in buttons)
                {
                    int width = Math.Max(120, button.Width);

                    button.Dock = DockStyle.None;
                    button.Anchor = AnchorStyles.None;
                    button.MinimumSize = new Size(width, buttonHeight);
                    button.MaximumSize = new Size(width, buttonHeight);
                    button.Size = new Size(width, buttonHeight);
                    button.Location = new Point(
                        Math.Max(0, x - width),
                        Math.Max(0, (bar.ClientSize.Height - buttonHeight) / 2));

                    x -= width + gap;
                }
            }

            bar.SizeChanged -= (_, _) => Arrange();
            bar.SizeChanged += (_, _) => Arrange();

            Arrange();
        }

        /// <summary>
        /// خلية واحدة: عنوان فوق، وحقل تحته، وزرار صغير على شماله.
        ///
        /// مش بنستخدم Dock على طول: كل خلية جوّاها TableLayoutPanel بصفوف
        /// صريحة (صف ٠ = ٢٠ بكسل للعنوان، صف ١ = الباقي للحقل). الـDock كان
        /// بيدي المساحة للكنترول اللي بيتضاف الأول، فالعنوان كان بيطلع بارتفاع
        /// صفر مهما عملنا في ترتيب الإضافة.
        /// </summary>
        private static Control BuildCell(Item item, int width, int row, int column)
        {
            var cell = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 4, 6),
                Padding = new Padding(0),
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            var inner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, CaptionHeight));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // صف ٠: العنوان.
            Control caption = item.Caption;

            if (caption == null)
                caption = NewCaption(string.Empty);

            caption.Dock = DockStyle.Fill;
            caption.Margin = new Padding(0);
            caption.Visible = true;

            if (caption is Label label)
            {
                label.AutoSize = false;
                label.TextAlign = ContentAlignment.MiddleRight;
                label.Font = clsTheme.Font(9F);
                label.ForeColor = clsTheme.TextBody;
                label.BackColor = Color.Transparent;
            }

            clsTableLayoutSafe.Place(inner, caption, 0, 0);

            // صف ١: الحقل (+ الزرار الصغير على شماله).
            Control fieldHost = BuildFieldHost(item);

            clsTableLayoutSafe.Place(inner, fieldHost, 0, 1);

            cell.Controls.Add(inner);

            item.Cell = cell;

            return cell;
        }

        /// <summary>صف الحقل: الحقل نفسه، ولو فيه زرار صغير بيبقى عمود ٣٤ بكسل.</summary>
        private static Control BuildFieldHost(Item item)
        {
            if (item.Field == null && item.Extra == null)
                return new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            StyleField(item.Field);

            // الكومبو بيتلف في حقل بإطار.
            Control visual = SabraComboField.Wrap(item.Field);

            if (item.Extra == null)
            {
                visual.Dock = DockStyle.Fill;
                visual.Margin = new Padding(0);

                return visual;
            }

            var host = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            host.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            if (visual != null)
            {
                visual.Dock = DockStyle.Fill;
                visual.Margin = new Padding(0);

                clsTableLayoutSafe.Place(host, visual, 0, 0);
            }

            item.Extra.Dock = DockStyle.Fill;
            item.Extra.Margin = new Padding(4, 0, 0, 0);

            clsTableLayoutSafe.Place(host, item.Extra, 1, 0);

            return host;
        }

        /// <summary>شكل الحقل الموحّد.</summary>
        private static void StyleField(Control field)
        {
            if (field == null)
                return;

            field.MinimumSize = new Size(120, FieldHeight);

            if (field is SabraTextBox textBox)
            {
                textBox.BackColor = clsTheme.Surface;
                textBox.ForeColor = clsTheme.TextBody;
                textBox.BorderColor = clsTheme.BorderField;
                textBox.BorderSize = 1;
                textBox.BorderRadius = 8;
            }
            else if (field is SabraComboBox combo)
            {
                combo.BackColor = clsTheme.Surface;
                combo.ForeColor = clsTheme.TextBody;
                combo.BorderColor = clsTheme.BorderField;
                combo.BorderSize = 1;
                combo.BorderRadius = 8;
                combo.ArrowColor = clsTheme.TextMuted;
                combo.FlatStyle = FlatStyle.Flat;
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.ItemHeight = 28;

                if (combo.Items.Count > 0 && combo.SelectedIndex < 0)
                    combo.SelectedIndex = 0;
            }
            else if (field is SabraDateTimePicker picker)
            {
                picker.BackColor = clsTheme.Surface;
                picker.BorderColor = clsTheme.BorderField;
            }
        }
    }
}
