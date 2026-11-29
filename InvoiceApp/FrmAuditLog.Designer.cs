using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace InvoiceApp
{
    partial class FrmAuditLog
    {
        private IContainer components = null;
        private Panel filters;
        private Label lblUsername;
        private Label lblEntity;
        private Label lblFromDate;
        private Label lblToDate;
        private Label lblDetailsTitle;
        private TextBox username;
        private TextBox entity;
        private TextBox fromDate;
        private TextBox toDate;
        private TextBox details;
        private Button search;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colLogId;
        private DataGridViewTextBoxColumn colLogDate;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colEntityName;
        private DataGridViewTextBoxColumn colEntityId;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colUserId;
        private DataGridViewTextBoxColumn colOldValue;
        private DataGridViewTextBoxColumn colNewValue;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.filters = new Panel();
            this.lblUsername = new Label();
            this.lblEntity = new Label();
            this.lblFromDate = new Label();
            this.lblToDate = new Label();
            this.lblDetailsTitle = new Label();
            this.username = new TextBox();
            this.entity = new TextBox();
            this.fromDate = new TextBox();
            this.toDate = new TextBox();
            this.details = new TextBox();
            this.search = new Button();
            this.grid = new DataGridView();
            this.colLogId = new DataGridViewTextBoxColumn();
            this.colLogDate = new DataGridViewTextBoxColumn();
            this.colUsername = new DataGridViewTextBoxColumn();
            this.colAction = new DataGridViewTextBoxColumn();
            this.colEntityName = new DataGridViewTextBoxColumn();
            this.colEntityId = new DataGridViewTextBoxColumn();
            this.colDescription = new DataGridViewTextBoxColumn();
            this.colUserId = new DataGridViewTextBoxColumn();
            this.colOldValue = new DataGridViewTextBoxColumn();
            this.colNewValue = new DataGridViewTextBoxColumn();
            ((ISupportInitialize)(this.grid)).BeginInit();
            this.filters.SuspendLayout();
            this.SuspendLayout();
            // 
            // filters
            // 
            this.filters.BackColor = Color.White;
            this.filters.Dock = DockStyle.Top;
            this.filters.Height = 100;
            this.filters.Name = "filters";
            this.filters.Controls.Add(this.lblUsername);
            this.filters.Controls.Add(this.username);
            this.filters.Controls.Add(this.lblEntity);
            this.filters.Controls.Add(this.entity);
            this.filters.Controls.Add(this.lblFromDate);
            this.filters.Controls.Add(this.fromDate);
            this.filters.Controls.Add(this.lblToDate);
            this.filters.Controls.Add(this.toDate);
            this.filters.Controls.Add(this.search);
            // 
            // lblUsername
            // 
            this.lblUsername.Location = new Point(15, 10);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(140, 22);
            this.lblUsername.Text = "نام کاربر";
            // 
            // username
            // 
            this.username.Location = new Point(15, 35);
            this.username.Name = "username";
            this.username.Size = new Size(140, 23);
            // 
            // lblEntity
            // 
            this.lblEntity.Location = new Point(175, 10);
            this.lblEntity.Name = "lblEntity";
            this.lblEntity.Size = new Size(150, 22);
            this.lblEntity.Text = "بخش / جدول";
            // 
            // entity
            // 
            this.entity.Location = new Point(175, 35);
            this.entity.Name = "entity";
            this.entity.Size = new Size(150, 23);
            // 
            // lblFromDate
            // 
            this.lblFromDate.Location = new Point(345, 10);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new Size(185, 22);
            this.lblFromDate.Text = "از تاریخ (شمسی yyyy/MM/dd)";
            // 
            // fromDate
            // 
            this.fromDate.Location = new Point(345, 35);
            this.fromDate.Name = "fromDate";
            this.fromDate.Size = new Size(185, 23);
            // 
            // lblToDate
            // 
            this.lblToDate.Location = new Point(545, 10);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new Size(185, 22);
            this.lblToDate.Text = "تا تاریخ (شمسی yyyy/MM/dd)";
            // 
            // toDate
            // 
            this.toDate.Location = new Point(545, 35);
            this.toDate.Name = "toDate";
            this.toDate.Size = new Size(185, 23);
            // 
            // search
            // 
            this.search.BackColor = Color.FromArgb(37, 99, 235);
            this.search.FlatStyle = FlatStyle.Flat;
            this.search.ForeColor = Color.White;
            this.search.Location = new Point(750, 33);
            this.search.Name = "search";
            this.search.Size = new Size(100, 32);
            this.search.Text = "جستجو";
            this.search.UseVisualStyleBackColor = false;
            // 
            // details
            // 
            this.details.BackColor = Color.White;
            this.details.Dock = DockStyle.Bottom;
            this.details.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.details.Height = 145;
            this.details.Multiline = true;
            this.details.Name = "details";
            this.details.ReadOnly = true;
            this.details.ScrollBars = ScrollBars.Vertical;
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.Dock = DockStyle.Bottom;
            this.lblDetailsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblDetailsTitle.ForeColor = Color.FromArgb(22, 40, 68);
            this.lblDetailsTitle.Height = 28;
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Text = "جزئیات رکورد انتخاب‌شده";
            this.lblDetailsTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoGenerateColumns = false;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = Color.White;
            this.grid.BorderStyle = BorderStyle.None;
            this.grid.Dock = DockStyle.Fill;
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.Columns.AddRange(new DataGridViewColumn[] {
                this.colLogId, this.colLogDate, this.colUsername, this.colAction,
                this.colEntityName, this.colEntityId, this.colDescription,
                this.colUserId, this.colOldValue, this.colNewValue});
            // 
            // columns
            // 
            this.colLogId.DataPropertyName = "LogId";
            this.colLogId.HeaderText = "شماره لاگ";
            this.colLogId.MinimumWidth = 60;
            this.colLogId.Name = "colLogId";
            this.colLogId.FillWeight = 8F;
            this.colLogDate.DataPropertyName = "LogDate";
            this.colLogDate.HeaderText = "تاریخ و ساعت";
            this.colLogDate.MinimumWidth = 120;
            this.colLogDate.Name = "colLogDate";
            this.colLogDate.FillWeight = 18F;
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "نام کاربر";
            this.colUsername.MinimumWidth = 80;
            this.colUsername.Name = "colUsername";
            this.colUsername.FillWeight = 12F;
            this.colAction.DataPropertyName = "Action";
            this.colAction.HeaderText = "نوع عملیات";
            this.colAction.MinimumWidth = 80;
            this.colAction.Name = "colAction";
            this.colAction.FillWeight = 12F;
            this.colEntityName.DataPropertyName = "EntityName";
            this.colEntityName.HeaderText = "بخش";
            this.colEntityName.MinimumWidth = 70;
            this.colEntityName.Name = "colEntityName";
            this.colEntityName.FillWeight = 12F;
            this.colEntityId.DataPropertyName = "EntityId";
            this.colEntityId.HeaderText = "شماره رکورد";
            this.colEntityId.MinimumWidth = 70;
            this.colEntityId.Name = "colEntityId";
            this.colEntityId.FillWeight = 10F;
            this.colDescription.DataPropertyName = "Description";
            this.colDescription.HeaderText = "شرح عملیات";
            this.colDescription.MinimumWidth = 130;
            this.colDescription.Name = "colDescription";
            this.colDescription.FillWeight = 28F;
            this.colUserId.DataPropertyName = "UserId";
            this.colUserId.HeaderText = "شناسه کاربر";
            this.colUserId.Name = "colUserId";
            this.colUserId.Visible = false;
            this.colOldValue.DataPropertyName = "OldValue";
            this.colOldValue.HeaderText = "مقدار قبلی";
            this.colOldValue.Name = "colOldValue";
            this.colOldValue.Visible = false;
            this.colNewValue.DataPropertyName = "NewValue";
            this.colNewValue.HeaderText = "مقدار جدید";
            this.colNewValue.Name = "colNewValue";
            this.colNewValue.Visible = false;
            // 
            // FrmAuditLog
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 247, 251);
            this.ClientSize = new Size(1120, 680);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblDetailsTitle);
            this.Controls.Add(this.details);
            this.Controls.Add(this.filters);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.Name = "FrmAuditLog";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "گزارش فعالیت کاربران";
            this.filters.ResumeLayout(false);
            this.filters.PerformLayout();
            ((ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && this.components != null)
                this.components.Dispose();
            base.Dispose(disposing);
        }
    }
}
