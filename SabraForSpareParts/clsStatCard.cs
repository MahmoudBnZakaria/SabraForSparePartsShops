using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// كروت الأرقام (إحصائية): الرقم وتحته وصفه.
    /// المشكلة كانت إن كل كارت بارتفاع ثابت ٩٦ والليبلات مرسومة فوق بعض،
    /// فالوصف كان بيتقص أو يتراكب مع الرقم. هنا الكارت بياخد ارتفاعه من محتواه،
    /// والوصف بيلف على سطرين بالكتير.
    /// </summary>
    internal static class clsStatCard
    {
        private const int Padding = 8;
        private const int Gap = 4;
        private const int MaxDescriptionLines = 3;

        /// <summary>الليبلات اللي اتربط عليها حدث التحديث (بدل استخدام Tag اللي شاشات تانية بتستخدمه).</summary>
        private static readonly HashSet<Control> _wired = new HashSet<Control>();

        /// <summary>بيمشي على الشاشة ويلاقي صفوف الكروت ويظبطها.</summary>
        public static void FixAll(Control root)
        {
            if (root == null)
                return;

            if (root is TableLayoutPanel table && table.RowCount == 1)
                FixRow(table);

            foreach (Control child in root.Controls)
                FixAll(child);
        }

        private static void FixRow(TableLayoutPanel table)
        {
            var cards = table.Controls.Cast<Control>().ToList();

            if (cards.Count == 0)
                return;

            // لازم كل عناصر الصف تكون بانلات فيها ليبلين على الأقل، وإلا يبقى مش صف كروت أرقام.
            bool looksLikeCards = cards.All(card =>
                card is Panel &&
                card.Height <= 140 &&
                card.Controls.Count <= 4 &&
                card.Controls.Cast<Control>().Count(IsTextLabel) >= 2);

            if (!looksLikeCards)
                return;

            int maxHeight = 0;

            foreach (Control card in cards)
            {
                LayoutCard(card);
                maxHeight = Math.Max(maxHeight, card.Height);
            }

            if (table.RowStyles.Count == 1 && table.RowStyles[0].Height < maxHeight)
            {
                table.RowStyles[0].SizeType = SizeType.Absolute;
                table.RowStyles[0].Height = maxHeight;
            }
        }

        private static void LayoutCard(Control card)
        {
            var labels = card.Controls
                .Cast<Control>()
                .Where(IsTextLabel)
                .OrderBy(c => c.Top)
                .ToList();

            if (labels.Count < 2)
                return;

            Control icon = card.Controls
                .Cast<Control>()
                .FirstOrDefault(c => !IsTextLabel(c));

            int left = Padding;
            int right = card.Width - Padding;

            if (icon != null)
            {
                if (icon.Left < card.Width / 2)
                    left = Math.Max(left, icon.Right + 6);
                else
                    right = Math.Min(right, icon.Left - 6);
            }

            // العرض الفعلي المتاح: قبل كده كان بيتفرض ٦٠ كحد أدنى حتى لو المساحة
            // بين الأيقونة والحافة أقل، فالنص كان بيخرج بره الكارت.
            int width = right - left;

            if (width <= 0)
                width = Math.Max(40, card.Width - (Padding * 2));

            int y = Padding;

            foreach (Control label in labels)
            {
                int height = MeasureHeight(label, width);

                label.AutoSize = false;
                label.Bounds = new Rectangle(left, y, width, height);

                y += height + Gap;
            }

            int needed = y - Gap + Padding;

            // سقف لارتفاع الكارت: قبل كده القياس كان بيكبّر الكارت، والصف بياخد
            // أكبر كارت، فالصف كان بينتفخ (٢٣٠px) والنص يفضل ملزوق فوق.
            int maxHeight = Math.Max(clsMetrics.StatCardHeight, card.Height);

            if (needed > maxHeight)
                needed = maxHeight;

            if (card.Height < needed)
                card.Height = needed;

            // أي نص مش داخل في السقف بيتقص بثلاث نقط بدل ما يتغطى.
            foreach (Control label in labels)
            {
                if (label is Label text)
                {
                    text.AutoEllipsis = true;
                    _toolTip.SetToolTip(text, text.Text);
                }
            }

            // البيانات بتتحمل بعد كده، فأي تغيير في النص بيعيد الحساب.
            foreach (Control label in labels)
            {
                if (!_wired.Add(label))
                    continue;

                label.TextChanged += (_, _) =>
                {
                    LayoutCard(card);

                    if (card.Parent is TableLayoutPanel parent && parent.RowStyles.Count == 1)
                        parent.RowStyles[0].Height = Math.Max(parent.RowStyles[0].Height, card.Height);
                };

                // الليبل اللي بيتشال لازم يخرج من القايمة، وإلا القايمة بتكبر
                // وبتفضل ماسكة كنترولز متشالة.
                label.Disposed += (_, _) => _wired.Remove(label);
            }

            // إعادة القياس عند تغيّر العرض الفعلي للكارت (زووم أو تصغير نافذة)،
            // مش عند تغيّر النص بس.
            if (_wired.Add(card))
            {
                int lastWidth = card.Width;

                card.SizeChanged += (_, _) =>
                {
                    if (card.Width == lastWidth)
                        return;

                    lastWidth = card.Width;

                    LayoutCard(card);
                };

                card.Disposed += (_, _) => _wired.Remove(card);
            }
        }

        private static readonly ToolTip _toolTip = new ToolTip();

        private static bool IsTextLabel(Control control)
        {
            return control is Label || control.GetType().Name.Contains("Label");
        }

        private static int MeasureHeight(Control label, int width)
        {
            string text = label.Text ?? string.Empty;

            int singleLine = label.Font.Height + 6;

            if (string.IsNullOrWhiteSpace(text))
                return singleLine;

            Size measured = TextRenderer.MeasureText(
                text,
                label.Font,
                new Size(width, 0),
                TextFormatFlags.WordBreak);

            int maxHeight = (label.Font.Height * MaxDescriptionLines) + 8;

            return Math.Max(singleLine, Math.Min(measured.Height + 4, maxHeight));
        }
    }
}
