using InvoiceApp.Models;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace InvoiceApp
{
    internal sealed partial class FrmEditUser : Form
    {
        private User original;

        public string UsernameValue { get { return txtUsername.Text.Trim(); } }
        public string FullNameValue { get { return txtFullName.Text.Trim(); } }
        public string PasswordValue { get { return txtPassword.Text; } }
        public string RoleValue { get { return Convert.ToString(cmbRole.SelectedItem); } }

        // Parameterless constructor is required by the WinForms Designer.
        public FrmEditUser()
        {
            InitializeComponent();
            save.Click += SaveClick;
        }

        public FrmEditUser(User user) : this()
        {
            original = user;
            if (user == null) return;
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            cmbRole.SelectedItem = user.Role;
        }

        private void SaveClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameValue) || string.IsNullOrWhiteSpace(FullNameValue))
            {
                MessageBox.Show("نام کاربری و نام کامل نمی‌توانند خالی باشند.");
                return;
            }
            if (!string.IsNullOrEmpty(PasswordValue) && PasswordValue.Length < 6)
            {
                MessageBox.Show("رمز جدید باید حداقل ۶ کاراکتر باشد.");
                return;
            }
            if (original != null && CurrentUser.User != null && original.Id == CurrentUser.User.Id && original.Role == "Admin" && RoleValue != "Admin")
            {
                MessageBox.Show("نمی‌توانید نقش مدیر حساب خودتان را به کاربر عادی تغییر دهید.");
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
