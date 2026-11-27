using System.Drawing;
using System.Windows.Forms;
namespace InvoiceApp
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle, lblUsername, lblPassword;
        private TextBox txtUser, txtPassword, txtFullName;
        private Label lblFullName;
        private Button btnAction;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label(); lblUsername = new Label(); lblPassword = new Label();
            txtUser = new TextBox(); txtPassword = new TextBox(); txtFullName = new TextBox();
            lblFullName = new Label(); btnAction = new Button();
            SuspendLayout();
            // lblTitle
            lblTitle.Text = "سیستم مدیریت فاکتور"; lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(22, 40, 68); lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter; lblTitle.Location = new Point(25, 20); lblTitle.Size = new Size(350, 42); lblTitle.Name = "lblTitle";
            // lblUsername
            lblUsername.Text = "نام کاربری"; lblUsername.Location = new Point(40, 85); lblUsername.Size = new Size(320, 24); lblUsername.Name = "lblUsername";
            // txtUser
            txtUser.Location = new Point(40, 110); txtUser.Size = new Size(320, 28); txtUser.Name = "txtUser";
            // lblPassword
            lblPassword.Text = "رمز عبور"; lblPassword.Location = new Point(40, 150); lblPassword.Size = new Size(320, 24); lblPassword.Name = "lblPassword";
            // txtPassword
            txtPassword.Location = new Point(40, 175); txtPassword.Size = new Size(320, 28); txtPassword.UseSystemPasswordChar = true; txtPassword.Name = "txtPassword";
            // lblFullName
            lblFullName.Text = "نام و نام خانوادگی"; lblFullName.Location = new Point(40, 215); lblFullName.Size = new Size(320, 25); lblFullName.Visible = false; lblFullName.Name = "lblFullName";
            // txtFullName
            txtFullName.Location = new Point(40, 240); txtFullName.Size = new Size(320, 28); txtFullName.Visible = false; txtFullName.Name = "txtFullName";
            // btnAction
            btnAction.Location = new Point(40, 285); btnAction.Size = new Size(320, 38); btnAction.Text = "ورود";
            btnAction.BackColor = Color.FromArgb(37, 99, 235); btnAction.ForeColor = Color.White; btnAction.FlatStyle = FlatStyle.Flat; btnAction.Name = "btnAction";
            // Form
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; Text = "ورود به سیستم";
            StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; Width = 420; Height = 360; Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(245, 247, 251); RightToLeft = RightToLeft.Yes; RightToLeftLayout = false; Name = "FrmLogin";
            Controls.Add(lblTitle); Controls.Add(lblUsername); Controls.Add(txtUser); Controls.Add(lblPassword); Controls.Add(txtPassword);
            Controls.Add(lblFullName); Controls.Add(txtFullName); Controls.Add(btnAction);
            ResumeLayout(false);
        }
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    }
}
