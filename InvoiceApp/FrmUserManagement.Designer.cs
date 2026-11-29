using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace InvoiceApp
{
    partial class FrmUserManagement
    {
        private IContainer components = null;
        private Panel panel;
        private Label lblUsername, lblFullName, lblPassword, lblRole;
        private TextBox username, fullName, password;
        private ComboBox role;
        private Button add, toggle;
        private DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
        private ContextMenuStrip userMenu;
        private ToolStripMenuItem editMenu, toggleMenu;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.username = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.fullName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.role = new System.Windows.Forms.ComboBox();
            this.add = new System.Windows.Forms.Button();
            this.toggle = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.userMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toggleMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.userMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel
            // 
            this.panel.Controls.Add(this.lblUsername);
            this.panel.Controls.Add(this.username);
            this.panel.Controls.Add(this.lblFullName);
            this.panel.Controls.Add(this.fullName);
            this.panel.Controls.Add(this.lblPassword);
            this.panel.Controls.Add(this.password);
            this.panel.Controls.Add(this.lblRole);
            this.panel.Controls.Add(this.role);
            this.panel.Controls.Add(this.add);
            this.panel.Controls.Add(this.toggle);
            this.panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel.Location = new System.Drawing.Point(0, 0);
            this.panel.Name = "panel";
            this.panel.Padding = new System.Windows.Forms.Padding(10);
            this.panel.Size = new System.Drawing.Size(760, 155);
            this.panel.TabIndex = 2;
            // 
            // lblUsername
            // 
            this.lblUsername.Location = new System.Drawing.Point(10, 10);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(140, 22);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "نام کاربری";
            // 
            // username
            // 
            this.username.Location = new System.Drawing.Point(10, 35);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(140, 27);
            this.username.TabIndex = 1;
            // 
            // lblFullName
            // 
            this.lblFullName.Location = new System.Drawing.Point(170, 10);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(180, 22);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "نام کامل";
            // 
            // fullName
            // 
            this.fullName.Location = new System.Drawing.Point(170, 35);
            this.fullName.Name = "fullName";
            this.fullName.Size = new System.Drawing.Size(180, 27);
            this.fullName.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(370, 10);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(150, 22);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "رمز عبور";
            // 
            // password
            // 
            this.password.Location = new System.Drawing.Point(370, 35);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(150, 27);
            this.password.TabIndex = 5;
            this.password.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            this.lblRole.Location = new System.Drawing.Point(540, 10);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(110, 22);
            this.lblRole.TabIndex = 6;
            this.lblRole.Text = "نقش";
            // 
            // role
            // 
            this.role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.role.Items.AddRange(new object[] {
            "User",
            "Admin"});
            this.role.Location = new System.Drawing.Point(540, 35);
            this.role.Name = "role";
            this.role.Size = new System.Drawing.Size(110, 28);
            this.role.TabIndex = 7;
            // 
            // add
            // 
            this.add.Location = new System.Drawing.Point(10, 85);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(140, 35);
            this.add.TabIndex = 8;
            this.add.Text = "ایجاد کاربر";
            // 
            // toggle
            // 
            this.toggle.Location = new System.Drawing.Point(165, 85);
            this.toggle.Name = "toggle";
            this.toggle.Size = new System.Drawing.Size(180, 35);
            this.toggle.TabIndex = 9;
            this.toggle.Text = "فعال / غیرفعال کردن";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoGenerateColumns = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.colId.Name = "colId";
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "شناسه";
            this.colId.FillWeight = 8F;
            this.colId.MinimumWidth = 55;
            this.colUsername.Name = "colUsername";
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "نام کاربری";
            this.colUsername.FillWeight = 22F;
            this.colUsername.MinimumWidth = 95;
            this.colFullName.Name = "colFullName";
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.HeaderText = "نام کامل";
            this.colFullName.FillWeight = 30F;
            this.colFullName.MinimumWidth = 120;
            this.colRole.Name = "colRole";
            this.colRole.DataPropertyName = "Role";
            this.colRole.HeaderText = "نقش";
            this.colRole.FillWeight = 15F;
            this.colRole.MinimumWidth = 70;
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.HeaderText = "وضعیت";
            this.colIsActive.FillWeight = 15F;
            this.colIsActive.MinimumWidth = 65;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colId, this.colUsername, this.colFullName, this.colRole, this.colIsActive });
            this.grid.ColumnHeadersHeight = 29;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 155);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(760, 365);
            this.grid.TabIndex = 1;
            this.grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellContentClick);
            // 
            // userMenu
            // 
            this.userMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.userMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editMenu,
            this.toggleMenu});
            this.userMenu.Name = "userMenu";
            this.userMenu.Size = new System.Drawing.Size(242, 52);
            // 
            // editMenu
            // 
            this.editMenu.Name = "editMenu";
            this.editMenu.Size = new System.Drawing.Size(241, 24);
            this.editMenu.Text = "تغییر اطلاعات کاربر";
            // 
            // toggleMenu
            // 
            this.toggleMenu.Name = "toggleMenu";
            this.toggleMenu.Size = new System.Drawing.Size(241, 24);
            this.toggleMenu.Text = "فعال / غیرفعال کردن کاربر";
            // 
            // FrmUserManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmUserManagement";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "مدیریت کاربران";
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.userMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    }
}
