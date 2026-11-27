using InvoiceApp.DataAccess;
using InvoiceApp.Models;
using System;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;

namespace InvoiceApp
{
    internal partial class FrmUserManagement : Form
    {

        public FrmUserManagement()
        {
            InitializeComponent();
            add.Click += AddClick;
            toggle.Click += ToggleClick;
            grid.MouseDown += GridMouseDown;
            editMenu.Click += EditClick;
            toggleMenu.Click += ToggleClick;
            Load += FrmUserManagement_Load;
        }

        private void FrmUserManagement_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadUsers();
        }

        private void LoadUsers()
        {
            grid.DataSource = new UserRepository().GetUsers();
            if (grid.Columns["Id"] != null) grid.Columns["Id"].HeaderText = "شناسه";
            if (grid.Columns["Username"] != null) grid.Columns["Username"].HeaderText = "نام کاربری";
            if (grid.Columns["FullName"] != null) grid.Columns["FullName"].HeaderText = "نام کامل";
            if (grid.Columns["Role"] != null) grid.Columns["Role"].HeaderText = "نقش";
            if (grid.Columns["IsActive"] != null)
            {
                grid.Columns["IsActive"].HeaderText = "وضعیت";
                grid.Columns["IsActive"].FillWeight = 10;
            }
        }

        private User SelectedUser()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return null;
            return grid.CurrentRow.DataBoundItem as User;
        }

        private void GridMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            DataGridView.HitTestInfo hit = grid.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0)
            {
                grid.ClearSelection();
                grid.Rows[hit.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[hit.RowIndex].Cells[Math.Max(0, hit.ColumnIndex)];
                User user = SelectedUser();
                if (user != null)
                {
                    editMenu.Enabled = true;
                    toggleMenu.Text = user.IsActive ? "غیرفعال کردن کاربر" : "فعال کردن کاربر";
                    userMenu.Show(grid, e.Location);
                }
            }
        }

        private void AddClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(fullName.Text) || password.Text.Length < 6)
            {
                MessageBox.Show("همه فیلدها را تکمیل کنید و رمز حداقل ۶ کاراکتر باشد.");
                return;
            }
            try
            {
                new UserRepository().CreateUser(username.Text.Trim(), fullName.Text.Trim(), password.Text, Convert.ToString(role.SelectedItem));
                new AuditLogRepository().Write("CREATE", "Users", null, "ایجاد حساب کاربری: " + username.Text.Trim());
                MessageBox.Show("کاربر ساخته شد.");
                username.Clear(); fullName.Clear(); password.Clear();
                LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show("خطا: " + ex.Message); }
        }

        private void EditClick(object sender, EventArgs e)
        {
            User user = SelectedUser();
            if (user == null) return;
            if (user.Id == CurrentUser.User.Id && user.Role == "Admin")
            {
                // Editing own details is allowed, but the role must not be changed away from Admin in this dialog.
            }
            using (FrmEditUser dialog = new FrmEditUser(user))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    new UserRepository().UpdateUser(user.Id, dialog.UsernameValue, dialog.FullNameValue, dialog.RoleValue, dialog.PasswordValue);
                    new AuditLogRepository().Write("UPDATE", "Users", user.Id, "ویرایش اطلاعات کاربر " + user.Username,
                        "Username=" + user.Username + "; FullName=" + user.FullName + "; Role=" + user.Role,
                        "Username=" + dialog.UsernameValue + "; FullName=" + dialog.FullNameValue + "; Role=" + dialog.RoleValue);
                    LoadUsers();
                }
                catch (Exception ex) { MessageBox.Show("خطا در ویرایش کاربر: " + ex.Message); }
            }
        }

        private void ToggleClick(object sender, EventArgs e)
        {
            User user = SelectedUser();
            if (user == null) return;
            if (user.Id == CurrentUser.User.Id && user.IsActive)
            {
                MessageBox.Show("نمی‌توانید حساب خودتان را غیرفعال کنید.");
                return;
            }
            bool newActive = !user.IsActive;
            string actionText = newActive ? "فعال‌سازی" : "غیرفعال‌سازی";
            if (MessageBox.Show("آیا " + actionText + " کاربر «" + user.Username + "» را تأیید می‌کنید؟",
                "تأیید", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                new UserRepository().SetActive(user.Id, newActive);
                new AuditLogRepository().Write("UPDATE", "Users", user.Id, "تغییر وضعیت کاربر " + user.Username,
                    "IsActive=" + user.IsActive, "IsActive=" + newActive);
                LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show("خطا: " + ex.Message); }
        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
