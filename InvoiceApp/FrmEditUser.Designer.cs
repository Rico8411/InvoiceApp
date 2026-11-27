using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace InvoiceApp
{
    partial class FrmEditUser
    {
        private IContainer components = null;
        private Label lblUsername;
        private Label lblFullName;
        private Label lblRole;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button save;
        private Button cancel;

        private void InitializeComponent()
        {
            components = new Container();
            lblUsername = new Label();
            lblFullName = new Label();
            lblRole = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            cmbRole = new ComboBox();
            save = new Button();
            cancel = new Button();
            SuspendLayout();

            lblUsername.AutoSize = true; lblUsername.Location = new Point(25, 20); lblUsername.Name = "lblUsername"; lblUsername.Text = "نام کاربری";
            txtUsername.Location = new Point(25, 45); txtUsername.Name = "txtUsername"; txtUsername.Size = new Size(350, 23);
            lblFullName.AutoSize = true; lblFullName.Location = new Point(25, 80); lblFullName.Name = "lblFullName"; lblFullName.Text = "نام کامل";
            txtFullName.Location = new Point(25, 105); txtFullName.Name = "txtFullName"; txtFullName.Size = new Size(350, 23);
            lblRole.AutoSize = true; lblRole.Location = new Point(25, 140); lblRole.Name = "lblRole"; lblRole.Text = "نقش";
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList; cmbRole.Location = new Point(25, 165); cmbRole.Name = "cmbRole"; cmbRole.Size = new Size(350, 23); cmbRole.Items.AddRange(new object[] { "User", "Admin" }); cmbRole.SelectedIndex = 0;
            lblPassword.AutoSize = true; lblPassword.Location = new Point(25, 200); lblPassword.Name = "lblPassword"; lblPassword.Text = "رمز جدید (اختیاری)";
            txtPassword.Location = new Point(25, 225); txtPassword.Name = "txtPassword"; txtPassword.Size = new Size(350, 23); txtPassword.UseSystemPasswordChar = true;
            save.Location = new Point(220, 265); save.Name = "save"; save.Size = new Size(155, 32); save.Text = "ذخیره تغییرات"; save.UseVisualStyleBackColor = true;
            cancel.DialogResult = DialogResult.Cancel; cancel.Location = new Point(25, 265); cancel.Name = "cancel"; cancel.Size = new Size(155, 32); cancel.Text = "انصراف"; cancel.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 315); Controls.Add(lblUsername); Controls.Add(txtUsername); Controls.Add(lblFullName); Controls.Add(txtFullName); Controls.Add(lblRole); Controls.Add(cmbRole); Controls.Add(lblPassword); Controls.Add(txtPassword); Controls.Add(save); Controls.Add(cancel);
            AcceptButton = save; CancelButton = cancel; Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; Name = "FrmEditUser"; RightToLeft = RightToLeft.Yes; RightToLeftLayout = false; StartPosition = FormStartPosition.CenterParent; Text = "تغییر اطلاعات کاربر";
            ResumeLayout(false); PerformLayout();
        }
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    }
}
