using System;
using System.Windows.Forms;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class frmAddPosition : Form
    {
        private readonly clsEmployeeBusiness _employeeBusiness;

        public frmAddPosition(clsEmployeeBusiness employeeBusiness)
        {
            InitializeComponent();
            _employeeBusiness = employeeBusiness ?? new clsEmployeeBusiness();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string positionName = txtPositionName.Text.Trim();

            if (string.IsNullOrWhiteSpace(positionName))
            {
                SabraToast.Warning(this, "من فضلك أدخل اسم الوظيفة.");
                txtPositionName.Focus();
                return;
            }

            var result = _employeeBusiness.AddPosition(positionName);

            if (result == null || !result.Success)
            {
                string message = result?.Message ?? "تعذر حفظ الوظيفة.";

                // رسالة الحقل بترجع جوه النافذة على الخانة نفسها،
                // وفشل الاتصال/الداتابيز بيبقى له عنوانه ومحتواه المفهوم.
                if (LooksLikeFieldProblem(message))
                {
                    SabraToast.Warning(this, message);
                    txtPositionName.Focus();
                    txtPositionName.SelectAll();

                    return;
                }

                MessageBox.Show(
                    "تعذر حفظ الوظيفة بسبب مشكلة في الاتصال أو قاعدة البيانات، والوظيفة ما اتسجلتش."
                    + Environment.NewLine + Environment.NewLine + message,
                    "تعذر حفظ الوظيفة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            SabraToast.Success(this, result.Message);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// بيفرّق خطأ الإدخال (اسم مكرر أو ناقص) عن انقطاع الخدمة،
        /// عشان المستخدم يعرف يعيد المحاولة ولا يعدّل الخانة.
        /// </summary>
        private static bool LooksLikeFieldProblem(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            string[] fieldSignals =
            {
                "مكرر", "موجود بالفعل", "مسجل بالفعل", "مطلوب", "ناقص", "غير صحيح", "فارغ", "أدخل"
            };

            return fieldSignals.Any(signal =>
                message.IndexOf(signal, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}