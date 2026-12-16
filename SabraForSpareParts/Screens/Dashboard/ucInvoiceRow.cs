using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucInvoiceRow : UserControl
    {
        public ucInvoiceRow()
        {
            InitializeComponent();

            // الصف كان بإحداثيات ثابتة؛ بقى جدول بنسب من التصميم الأصلي.
            clsAutoGrid.Build(this);
        }

        public void SetData(int invoiceId, string customerName, decimal amount, string status)
        {
            lblInvoiceID.Text = invoiceId.ToString();
            lblCustomerName.Text = customerName;
            // مبلغ معاملة: بيتكتب بالقرشين زي باقي الشاشات، مش مقرّب لصفر كسور.
            lblAmount.Text = clsFormat.Money(amount);
            lblStatus.Text = status;

            switch (status)
            {
                case clsStatusNames.Paid:
                    lblStatus.BackColor = Color.FromArgb(236, 253, 245);   // أخضر فاتح
                    lblStatus.ForeColor = Color.FromArgb(5, 150, 105);   // أخضر غامق
                    break;

                case "جزئي":
                    lblStatus.BackColor = Color.FromArgb(255, 251, 235);   // أصفر فاتح
                    lblStatus.ForeColor = clsTheme.Warning;    // برتقالي/ذهبي
                    break;

                case "آجل":
                    lblStatus.BackColor = clsTheme.DangerTint;   // أحمر فاتح
                    lblStatus.ForeColor = clsTheme.Danger;    // أحمر غامق
                    break;

                default:
                    lblStatus.BackColor = clsTheme.SlatePale;
                    lblStatus.ForeColor = clsTheme.TextMuted;
                    break;
            }
        }
    }
}