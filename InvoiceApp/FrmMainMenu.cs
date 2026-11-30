
using System;
using System.Windows.Forms;

namespace InvoiceApp
{
    public partial class FrmMainMenu : Form
    {
        public FrmMainMenu()
        {
            InitializeComponent();

            lblUser.Text = "کاربر: " +
                CurrentUser.User.FullName +
                " (" + CurrentUser.User.Role + ")";

            btnUsers.Visible = CurrentUser.User.Role == "Admin";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                new DataAccess.AuditLogRepository().Write(
                    "LOGOUT",
                    "Users",
                    CurrentUser.User.Id,
                    "خروج کاربر از سیستم",
                    null,
                    null,
                    CurrentUser.User.Id,
                    CurrentUser.User.Username
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("ثبت لاگ خروج انجام نشد: " + ex.Message);
            }

            CurrentUser.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void btnAudit_Click(object sender, EventArgs e)
        {
            using (var f = new FrmAuditLog())
                f.ShowDialog(this);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            using (var f = new FrmUserManagement())
                f.ShowDialog(this);
        }

        private void FrmMainMenu_Load(object sender, EventArgs e)
        {
        }

        private void btnNewInvoice_Click(object sender, EventArgs e)
        {
            using (var f = new FrmInvoice())
                f.ShowDialog(this);
        }

        private void btnInvoices_Click(object sender, EventArgs e)
        {
            using (var f = new FrmInvoiceList())
                f.ShowDialog(this);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using (var f = new FrmProductManagement())
                f.ShowDialog(this);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using (var f = new FrmCustomerManagement())
                f.ShowDialog(this);
        }
    }
}
