using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace SabraForSpareParts
{
    /// <summary>
    /// أيقونات صغيرة (١٦×١٦) لقوايم الكليك يمين.
    ///
    /// البرنامج مش بيستخدم مكتبة أيقونات في القوايم، والقوايم كانت نص بس،
    /// فكانت بتتلغبط مع بعضها. الأيقونات دي مرسومة بالكود بنفس لون الثيم،
    /// فمفيش ملفات صور ولا اعتماد على مكتبة خارجية.
    /// </summary>
    internal static class clsMenuIcons
    {
        private const int Size = 16;

        private static Bitmap _copy;
        private static Bitmap _copyAll;
        private static Bitmap _refresh;
        private static Bitmap _edit;
        private static Bitmap _delete;
        private static Bitmap _export;
        private static Bitmap _search;

        public static Image Copy => _copy ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawRectangle(pen, 2, 1, 8, 9);
            g.DrawRectangle(pen, 5, 5, 8, 9);
        });

        public static Image CopyAll => _copyAll ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawRectangle(pen, 2, 2, 8, 11);
            g.DrawLine(pen, 5, 6, 12, 6);
            g.DrawLine(pen, 5, 9, 12, 9);
            g.DrawLine(pen, 5, 12, 12, 12);
        });

        public static Image Refresh => _refresh ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawArc(pen, 2, 2, 12, 12, 40, 280);
            using var brush = new SolidBrush(clsTheme.Primary);
            g.FillPolygon(brush, new[]
            {
                new PointF(11f, 1f),
                new PointF(15f, 4f),
                new PointF(10.5f, 6f)
            });
        });

        public static Image Edit => _edit ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawLine(pen, 3, 13, 12, 4);
            g.DrawLine(pen, 2.5f, 13.5f, 5, 12.5f);
            g.DrawRectangle(pen, 9, 1, 5, 5);
        });

        public static Image Delete => _delete ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawLine(pen, 2, 4, 14, 4);
            g.DrawLine(pen, 6, 2, 10, 2);
            g.DrawRectangle(pen, 3, 4, 10, 10);
            g.DrawLine(pen, 6, 7, 6, 12);
            g.DrawLine(pen, 10, 7, 10, 12);
        });

        public static Image Export => _export ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawRectangle(pen, 2, 9, 12, 5);
            g.DrawLine(pen, 8, 2, 8, 9);
            using var brush = new SolidBrush(clsTheme.Primary);
            g.FillPolygon(brush, new[]
            {
                new PointF(8f, 1f),
                new PointF(11.5f, 5f),
                new PointF(4.5f, 5f)
            });
        });

        public static Image Search => _search ??= Draw(g =>
        {
            using var pen = NewPen();
            g.DrawEllipse(pen, 2, 2, 9, 9);
            g.DrawLine(pen, 10, 10, 14, 14);
        });

        private static Pen NewPen() => new Pen(clsTheme.Primary, 1.4f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        private static Bitmap Draw(Action<Graphics> paint)
        {
            var bitmap = new Bitmap(Size, Size);

            using Graphics graphics = Graphics.FromImage(bitmap);

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            try
            {
                paint(graphics);
            }
            catch
            {
                // أيقونة ناقصة مش سبب تكسر القايمة
            }

            return bitmap;
        }
    }
}
