using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// قواعد التخطيط الواحدة لكل الشاشات.
    ///
    /// كل شاشة عندها حاوية واحدة (TableLayoutPanel بعمود واحد):
    /// الهيدر، الكروت، الفلاتر، شريط الشيبس، والجدول — بالترتيب ده.
    /// القاعدة: كل صف بارتفاع محتواه + حشو clsMetrics، والجدول وحده
    /// بياخد الباقي.
    ///
    /// الدرس من v45: النسخة اللي كانت بتقيس كل حاجة وتثبّت الصفوف على
    /// القياس ده كانت بتصفّر الشاشات. القياس وقت Load ممكن يطلع صفر
    /// (الشاشة لسه ما خدتش مقاسها، أو الابن Dock فمفيش إحداثيات تتقاس)،
    /// وساعتها الصف بيتقفل على ٨ بكسل والكنترول جواه بيختفي.
    ///
    /// فالقواعد هنا بقت:
    /// - مفيش شغل غير لما الشاشة يكون لها مقاس حقيقي (وإلا نستنى أول SizeChanged).
    /// - نقيس بس اللي إحداثياته واضحة (Dock = None)، وبـPreferredSize كمان.
    /// - أي قياس صفر = نسيب الصف بارتفاعه من التصميم، ممنوع صفر.
    /// - مفيش تصغير لأي صف، ومفيش MinimumSize، وأقل ارتفاع ٢٤.
    /// - الحاوية اللي فيها الجدول بس هي اللي تاخد الباقي.
    /// - بعد أي تعديل: عدد الكنترولز الظاهرة لازم ما يقلّش، وإلا نرجّع كل حاجة زي ما كانت.
    /// </summary>
    internal static class clsScreen
    {
        /// <summary>أقصى ارتفاع مسموح لصف مش جدول (حماية من أي انتفاخ).</summary>
        private const int MaxRowHeight = 320;

        /// <summary>أقل ارتفاع مقبول لصف فيه محتوى فعلي.</summary>
        private const int MinRowHeight = 24;

        /// <summary>الشاشات اللي مستنية مقاسها عشان نعيد القياس مرة واحدة.</summary>
        private static readonly HashSet<Control> PendingRetry = new HashSet<Control>();

        /// <summary>
        /// بتظبط قواعد التخطيط على حاوية الشاشة. بتتنادى بعد ما الشاشة تبني حاويتها،
        /// فالقواعد بتتطبق على كل الشاشات من مكان واحد.
        /// </summary>
        public static void Normalize(Control host)
        {
            if (host == null || host.IsDisposed)
                return;

            try
            {
                TableLayoutPanel root = FindRoot(host);

                if (root == null || root.RowStyles.Count == 0)
                    return;

                // لسه ما اترسمتش: أي قياس دلوقتي هيكون صفر، والنتيجة صفوف مقفولة.
                if (host.ClientSize.Width <= 0 || host.ClientSize.Height <= 0 ||
                    root.Width <= 0 || root.Height <= 0)
                {
                    RetryWhenSized(host);
                    return;
                }

                int visibleBefore = CountVisible(host);

                // لقطة لكل حاجة هنعدّلها، عشان نرجّعها لو الشاشة خسرت كنترول.
                var rowSnapshot = new List<RowState>();
                var maxSnapshot = new Dictionary<Control, Size>();

                for (int i = 0; i < root.RowStyles.Count; i++)
                {
                    RowStyle style = root.RowStyles[i];
                    rowSnapshot.Add(new RowState(i, style.SizeType, style.Height));

                    foreach (Control child in root.Controls.Cast<Control>().Where(c => root.GetRow(c) == i))
                    {
                        if (!maxSnapshot.ContainsKey(child))
                            maxSnapshot[child] = child.MaximumSize;
                    }
                }

                int adjusted = 0;
                int skipped = 0;
                var details = new List<string>();

                root.SuspendLayout();

                try
                {
                    for (int i = 0; i < root.RowStyles.Count; i++)
                    {
                        RowStyle style = root.RowStyles[i];

                        List<Control> children = root.Controls
                            .Cast<Control>()
                            .Where(c => root.GetRow(c) == i)
                            .ToList();

                        if (children.Count == 0)
                            continue;

                        // صف الجدول (مباشرة أو جوه حاوية) هو الوحيد اللي بيمتد.
                        if (children.Any(ContainsGrid))
                        {
                            if (style.SizeType != SizeType.Percent)
                            {
                                style.SizeType = SizeType.Percent;
                                style.Height = 100F;
                            }

                            Release(children);
                            adjusted++;
                            details.Add($"صف {i} [الجدول] ارتفاعه {(int)Math.Round(style.Height)} — " +
                                        $"أبناء: {Names(children)}");
                            continue;
                        }

                        // الصفوف النسبية مبنلمسهاش خالص: التصميم هو اللي حددها،
                        // وتحويلها لمطلق هو اللي كان بيقفل الشاشات.
                        if (style.SizeType == SizeType.Percent)
                        {
                            skipped++;
                            details.Add($"صف {i} [نسبي {style.Height:0.#}%] مسيب زي التصميم — " +
                                        $"أبناء: {Names(children)}");
                            continue;
                        }

                        // بنقيس بس الصفوف اللي إحداثيات محتواها واضحة.
                        int measured = MeasuredHeight(children);

                        if (measured <= 0)
                        {
                            skipped++;
                            details.Add($"صف {i} [مطلق] مسيب (مفيش قياس) ارتفاعه {(int)Math.Round(style.Height)} — " +
                                        $"أبناء: {Names(children)}");
                            continue;
                        }

                        int target = Math.Max(
                            MinRowHeight,
                            Math.Min(MaxRowHeight, measured + clsMetrics.RowGap));

                        int current = (int)Math.Round(style.Height);

                        // مفيش تصغير: لو الصف أكبر من محتواه سيبها زي ما هي.
                        if (target <= current)
                        {
                            skipped++;
                            details.Add($"صف {i} [مطلق] سايب {current} (محتاج {measured} فمش أكبر منه) — " +
                                        $"أبناء: {Names(children)}");
                            continue;
                        }

                        style.Height = target;

                        // سقف بس على ارتفاع الصف كامل، ومفيش حد أدنى خالص:
                        // الحد الأدنى هو اللي كان بيقصّ المحتوى ويخفيه.
                        Ceiling(children, target);
                        adjusted++;
                        details.Add($"صف {i} [مطلق] {current} → {target} (المحتاج {measured}) — " +
                                    $"أبناء: {Names(children)}");
                    }
                }
                finally
                {
                    root.ResumeLayout(true);
                }

                int visibleAfter = CountVisible(host);

                List<string> hidden = FindHidden(host, 20);

                if (hidden.Count > 0)
                {
                    Sabra.DataLayer.clsLogger.Error(
                        $"clsScreen {host.GetType().Name}: كنترولز ظاهرة بس مش باينة — " +
                        string.Join(" | ", hidden),
                        null,
                        "layout");
                }

                if (hidden.Count > 0 || visibleAfter < visibleBefore)
                {
                    // القاعدة المهمة: التخطيط ممنوع يخفّي أي كنترول.
                    root.SuspendLayout();

                    try
                    {
                        foreach (RowState state in rowSnapshot)
                        {
                            RowStyle style = root.RowStyles[state.Index];
                            style.SizeType = state.SizeType;
                            style.Height = state.Height;
                        }

                        foreach (KeyValuePair<Control, Size> pair in maxSnapshot)
                        {
                            if (pair.Key != null && !pair.Key.IsDisposed)
                                pair.Key.MaximumSize = pair.Value;
                        }
                    }
                    finally
                    {
                        root.ResumeLayout(true);
                    }

                    Sabra.DataLayer.clsLogger.Warning(
                        $"clsScreen {host.GetType().Name}: التعديل اترجّع زي التصميم " +
                        $"(كنترولز ظاهرة {visibleBefore} → {visibleAfter}, مش باين {hidden.Count})",
                        "layout");

                    return;
                }

                Sabra.DataLayer.clsLogger.Info(
                    $"clsScreen {host.GetType().Name}: صفوف معدّلة {adjusted} — متسابة زي التصميم {skipped} — " +
                    $"حاوية {root.Width}x{root.Height}" + Environment.NewLine +
                    string.Join(Environment.NewLine, details),
                    "layout");
            }
            catch (Exception ex)
            {
                // أي خطأ في طبقة التخطيط مينفعش يمنع شاشة إنها تفتح.
                Sabra.DataLayer.clsLogger.Error(
                    "clsScreen.Normalize فشل على " + host.GetType().Name,
                    ex,
                    "layout");
            }
        }

        /// <summary>أسماء أبناء الصف، عشان اللوج يقول صف إيه بالظبط.</summary>
        private static string Names(List<Control> children)
        {
            return string.Join(", ", children.Select(c =>
                $"{c.GetType().Name}:{c.Name}({c.Width}x{c.Height})"));
        }

        /// <summary>
        /// أي كنترول ظاهر بس مش باين فعلاً: ارتفاع أو عرض صفر،
        /// أو حدوده طالعة بره حدود أبوه.
        /// </summary>
        private static List<string> FindHidden(Control parent, int max)
        {
            var problems = new List<string>();

            foreach (Control child in parent.Controls)
            {
                if (problems.Count >= max)
                    break;

                if (!child.Visible)
                    continue;

                if (child.Width <= 0 || child.Height <= 0)
                {
                    problems.Add($"{child.Name} مقاسه {child.Width}x{child.Height} جوّه {parent.Name}");
                }
                else if (parent.ClientSize.Width > 0 &&
                         (child.Right > parent.ClientSize.Width + 2 ||
                          child.Bottom > parent.ClientSize.Height + 2))
                {
                    problems.Add($"{child.Name} بره حدود {parent.Name} " +
                                 $"({child.Right}x{child.Bottom} مقابل {parent.ClientSize.Width}x{parent.ClientSize.Height})");
                }

                if (child.HasChildren)
                    problems.AddRange(FindHidden(child, max - problems.Count));
            }

            return problems;
        }

        /// <summary>حالة صف قبل التعديل.</summary>
        private readonly struct RowState
        {
            public RowState(int index, SizeType sizeType, float height)
            {
                Index = index;
                SizeType = sizeType;
                Height = height;
            }

            public int Index { get; }
            public SizeType SizeType { get; }
            public float Height { get; }
        }

        /// <summary>عدد الكنترولز الظاهرة في الشاشة كلها.</summary>
        private static int CountVisible(Control host)
        {
            int count = 0;

            foreach (Control child in host.Controls)
            {
                if (!child.Visible)
                    continue;

                count++;

                if (child.HasChildren)
                    count += CountVisible(child);
            }

            return count;
        }

        /// <summary>سقف ارتفاع للابن، من غير أي حد أدنى.</summary>
        private static void Ceiling(List<Control> children, int height)
        {
            if (height <= 0)
                return;

            foreach (Control child in children)
            {
                if (child is DataGridView)
                    continue;

                child.MaximumSize = new Size(0, height);
            }
        }

        /// <summary>بترجّع الابن لحريته (بتشيل أي سقف قديم).</summary>
        private static void Release(List<Control> children)
        {
            foreach (Control child in children)
            {
                if (child.MaximumSize.Height != 0)
                    child.MaximumSize = Size.Empty;
            }
        }

        /// <summary>
        /// أطول محتوى في الصف — بترجع صفر لو مفيش قياس موثوق،
        /// وساعتها الصف بيسيب على حاله.
        /// </summary>
        private static int MeasuredHeight(List<Control> children)
        {
            int best = 0;

            foreach (Control child in children)
            {
                if (!child.Visible)
                    continue;

                // إحداثيات الكنترول نفسه لو مش ممتد.
                if (child.Dock == DockStyle.None)
                    best = Math.Max(best, child.Bottom);

                // وأعمق كنترول جواه بإحداثيات واضحة (مهما كان مستوى التداخل).
                best = Math.Max(best, DeepBottom(child));

                // ولو لسه مفيش رقم، نسأل الكنترول عن المقاس اللي محتاجه.
                if (best <= 0)
                {
                    int preferred = child.GetPreferredSize(new Size(
                        Math.Max(child.Width, 1),
                        Math.Max(child.Height, 1))).Height;

                    best = Math.Max(best, preferred);
                }
            }

            return best;
        }

        /// <summary>
        /// أعمق نقطة في الكنترول بتعتمد على إحداثيات التصميم، مش على الارتفاع الحالي.
        /// الكنترول الممتد مش بنستخدم نهايته (هي ارتفاع الحاوية)، بننزل جواه.
        /// </summary>
        private static int DeepBottom(Control container)
        {
            int best = 0;

            foreach (Control child in container.Controls)
            {
                if (!child.Visible)
                    continue;

                if (child.Dock == DockStyle.None)
                    best = Math.Max(best, child.Bottom);
                else
                    best = Math.Max(best, DeepBottom(child));
            }

            return best;
        }

        /// <summary>هل الكنترول ده أو جواه جدول بيانات؟</summary>
        private static bool ContainsGrid(Control control)
        {
            if (control is DataGridView)
                return true;

            foreach (Control child in control.Controls)
            {
                if (ContainsGrid(child))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// لو الشاشة اتفتحت قبل ما تاخد مقاسها، بنعيد القياس مرة واحدة
        /// أول ما المقاس يوصل. مفيش إعادة تركيب للحادث بعد كده.
        /// </summary>
        private static void RetryWhenSized(Control host)
        {
            if (!PendingRetry.Add(host))
                return;

            void OnSized(object sender, EventArgs e)
            {
                host.SizeChanged -= OnSized;
                PendingRetry.Remove(host);

                if (!host.IsDisposed)
                    Normalize(host);
            }

            // التنظيف عند الإغلاق: قبل كده التسجيل كان بيفضل ماسك مرجع الشاشة
            // لحد ما مقاسها يتغير، ولو اتقفلت الأول كان بيفضل في الذاكرة.
            void OnDisposed(object sender, EventArgs e)
            {
                host.SizeChanged -= OnSized;
                host.Disposed -= OnDisposed;
                PendingRetry.Remove(host);
            }

            host.SizeChanged += OnSized;
            host.Disposed += OnDisposed;
        }

        /// <summary>حاوية الشاشة: أول TableLayoutPanel ممتد على الكل.</summary>
        private static TableLayoutPanel FindRoot(Control host)
        {
            return host.Controls
                .OfType<TableLayoutPanel>()
                .FirstOrDefault(t => t.Dock == DockStyle.Fill);
        }
    }
}
