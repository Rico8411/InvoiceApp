using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace InvoiceApp
{
    partial class FrmAuditLog
    {
        private IContainer components = null;
        private Panel filters;
        private Label lblUsername, lblEntity, lblFromDate, lblToDate, lblDetailsTitle;
        private TextBox username, entity, fromDate, toDate, details;
        private Button search;
        private DataGridView grid;

        private void InitializeComponent()
        {
            components = new Container(); filters = new Panel(); lblUsername = new Label(); lblEntity = new Label(); lblFromDate = new Label(); lblToDate = new Label(); lblDetailsTitle = new Label(); username = new TextBox(); entity = new TextBox(); fromDate = new TextBox(); toDate = new TextBox(); details = new TextBox(); search = new Button(); grid = new DataGridView();
            SuspendLayout(); filters.SuspendLayout(); ((ISupportInitialize)grid).BeginInit();
            filters.Dock = DockStyle.Top; filters.Height = 100; filters.BackColor = Color.White; filters.Name = "filters";
            lblUsername.Location = new Point(15, 10); lblUsername.Size = new Size(140, 22); lblUsername.Text = "نام کاربر";
            username.Location = new Point(15, 35); username.Size = new Size(140, 23); username.Name = "username";
            lblEntity.Location = new Point(175, 10); lblEntity.Size = new Size(150, 22); lblEntity.Text = "بخش / جدول";
            entity.Location = new Point(175, 35); entity.Size = new Size(150, 23); entity.Name = "entity";
            lblFromDate.Location = new Point(345, 10); lblFromDate.Size = new Size(185, 22); lblFromDate.Text = "از تاریخ (شمسی yyyy/MM/dd)";
            fromDate.Location = new Point(345, 35); fromDate.Size = new Size(185, 23); fromDate.Name = "fromDate";
            lblToDate.Location = new Point(545, 10); lblToDate.Size = new Size(185, 22); lblToDate.Text = "تا تاریخ (شمسی yyyy/MM/dd)";
            toDate.Location = new Point(545, 35); toDate.Size = new Size(185, 23); toDate.Name = "toDate";
            search.Location = new Point(750, 33); search.Size = new Size(100, 32); search.BackColor = Color.FromArgb(37, 99, 235); search.ForeColor = Color.White; search.FlatStyle = FlatStyle.Flat; search.Text = "جستجو"; search.Name = "search";
            filters.Controls.AddRange(new Control[] { lblUsername, username, lblEntity, entity, lblFromDate, fromDate, lblToDate, toDate, search });
            details.Dock = DockStyle.Bottom; details.Height = 145; details.Multiline = true; details.ReadOnly = true; details.ScrollBars = ScrollBars.Vertical; details.Font = new Font("Segoe UI", 10F); details.BackColor = Color.White; details.Name = "details";
            lblDetailsTitle.Dock = DockStyle.Bottom; lblDetailsTitle.Height = 28; lblDetailsTitle.TextAlign = ContentAlignment.MiddleRight; lblDetailsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblDetailsTitle.ForeColor = Color.FromArgb(22, 40, 68); lblDetailsTitle.Text = "جزئیات رکورد انتخاب‌شده";
            grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.RowHeadersVisible = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false; grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None; grid.AutoGenerateColumns = true; grid.Name = "grid";
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1120, 680); Controls.Add(grid); Controls.Add(lblDetailsTitle); Controls.Add(details); Controls.Add(filters); Font = new Font("Segoe UI", 9F); Name = "FrmAuditLog"; RightToLeft = RightToLeft.Yes; RightToLeftLayout = false; StartPosition = FormStartPosition.CenterParent; Text = "گزارش فعالیت کاربران"; BackColor = Color.FromArgb(244, 247, 251);
            filters.ResumeLayout(false); ((ISupportInitialize)grid).EndInit(); ResumeLayout(false);
        }
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    }
}
