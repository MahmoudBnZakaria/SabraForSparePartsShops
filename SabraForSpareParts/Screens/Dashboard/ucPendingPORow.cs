using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucPendingPORow : UserControl
    {
        public ucPendingPORow()
        {
            InitializeComponent();

            // الصف كان بإحداثيات ثابتة؛ بقى جدول بنسب من التصميم الأصلي.
            clsAutoGrid.Build(this);
        }
        public void SetData(int poCode, string supplierName, decimal amount)
        {
            lblPOInfo.Text = $"{poCode} — {supplierName}";
            // مبلغ أمر شراء: بالقرشين بدل تقريب للنقطة.
            lblAmount.Text = clsFormat.Money(amount);
        }
    }
}
