using InvoiceApp.DataAccess;
using InvoiceApp.Models;
using System;
using System.Drawing;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace InvoiceApp
{
    internal partial class FrmAuditLog : Form
    {
        private PersianCalendar persianCalendar = new PersianCalendar();

        public FrmAuditLog()
        {
            InitializeComponent();
            search.Click += SearchClick;
            grid.SelectionChanged += GridSelectionChanged;
            grid.CellFormatting += GridCellFormatting;
            Load += FrmAuditLog_Load;
        }

        private void FrmAuditLog_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            SearchClick(null, EventArgs.Empty);
        }

        private bool TryParsePersianDate(string text, out DateTime date)
        {
            date = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text)) return true;
            text = text.Trim().Replace('-', '/');
            text = ToLatinDigits(text);
            string[] parts = text.Split('/');
            if (parts.Length != 3) return false;
            int year, month, day;
            if (!int.TryParse(parts[0], out year) || !int.TryParse(parts[1], out month) || !int.TryParse(parts[2], out day)) return false;
            try { date = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0); return true; }
            catch { return false; }
        }
        private string ToLatinDigits(string input)
        {
            for (int i = 0; i < 10; i++) { input = input.Replace((char)('۰' + i), (char)('0' + i)); input = input.Replace((char)('٠' + i), (char)('0' + i)); }
            return input;
        }
        private string PersianDate(DateTime dt)
        { return string.Format("{0:0000}/{1:00}/{2:00}", persianCalendar.GetYear(dt), persianCalendar.GetMonth(dt), persianCalendar.GetDayOfMonth(dt)); }

        private void SearchClick(object sender, EventArgs e)
        {
            try
            {
                DateTime f, t;
                if (!TryParsePersianDate(fromDate.Text, out f)) { MessageBox.Show("تاریخ شروع نامعتبر است. فرمت: 1405/01/01"); return; }
                if (!TryParsePersianDate(toDate.Text, out t)) { MessageBox.Show("تاریخ پایان نامعتبر است. فرمت: 1405/12/29"); return; }
                DateTime? from = string.IsNullOrWhiteSpace(fromDate.Text) ? (DateTime?)null : f.Date;
                DateTime? to = string.IsNullOrWhiteSpace(toDate.Text) ? (DateTime?)null : t.Date;
                if (from.HasValue && to.HasValue && from.Value > to.Value) { MessageBox.Show("تاریخ شروع نباید بعد از تاریخ پایان باشد."); return; }
                grid.DataSource = new AuditLogRepository().GetLogs(from, to, username.Text.Trim(), entity.Text.Trim());
                ConfigureGrid();
                details.Clear();
            }
            catch (Exception ex) { MessageBox.Show("خطا در دریافت لاگ: " + ex.Message); }
        }
        private void ConfigureGrid()
        {
            if (grid.Columns.Count == 0) return;
            SetHeader("LogId", "شماره لاگ"); SetHeader("Username", "کاربر"); SetHeader("Action", "نوع عملیات");
            SetHeader("EntityName", "بخش"); SetHeader("EntityId", "شماره رکورد"); SetHeader("Description", "شرح عملیات");
            SetHeader("LogDate", "تاریخ و ساعت"); SetHeader("UserId", "شناسه کاربر"); SetHeader("OldValue", "مقدار قبلی"); SetHeader("NewValue", "مقدار جدید");
            Hide("UserId"); Hide("OldValue"); Hide("NewValue");
            // The grid uses AutoSizeColumnsMode.Fill; use FillWeight instead of Width.
            SetFillWeight("LogDate", 18);
            SetFillWeight("LogId", 8);
            SetFillWeight("Username", 12);
            SetFillWeight("Action", 12);
            SetFillWeight("EntityName", 12);
            SetFillWeight("EntityId", 10);
            SetFillWeight("Description", 28);
        }
        private void SetFillWeight(string name, float weight)
        {
            if (grid.Columns.Contains(name) && grid.Columns[name] != null)
                grid.Columns[name].FillWeight = weight;
        }
        private void SetHeader(string name, string header) { if (grid.Columns.Contains(name)) grid.Columns[name].HeaderText = header; }
        private void Hide(string name) { if (grid.Columns.Contains(name)) grid.Columns[name].Visible = false; }
        private void GridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (grid.Columns[e.ColumnIndex].Name == "LogDate" && e.Value is DateTime)
            { DateTime dt = (DateTime)e.Value; e.Value = PersianDate(dt) + " " + dt.ToString("HH:mm:ss"); e.FormattingApplied = true; }
        }
        private void GridSelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) { details.Clear(); return; }
            AuditLog log = grid.CurrentRow.DataBoundItem as AuditLog;
            if (log == null) return;
            details.Text = "شماره لاگ: " + log.LogId + Environment.NewLine +
                "کاربر: " + log.Username + Environment.NewLine +
                "عملیات: " + log.Action + Environment.NewLine +
                "بخش: " + log.EntityName + Environment.NewLine +
                "شناسه رکورد: " + (log.EntityId.HasValue ? log.EntityId.Value.ToString() : "-") + Environment.NewLine +
                "توضیحات: " + (log.Description ?? "-") + Environment.NewLine +
                "مقدار قبلی: " + (string.IsNullOrEmpty(log.OldValue) ? "-" : log.OldValue) + Environment.NewLine +
                "مقدار جدید: " + (string.IsNullOrEmpty(log.NewValue) ? "-" : log.NewValue) + Environment.NewLine +
                "تاریخ: " + PersianDate(log.LogDate) + "  " + log.LogDate.ToString("HH:mm:ss");
        }
    }
}
