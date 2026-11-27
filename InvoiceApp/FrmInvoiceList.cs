using InvoiceApp.DataAccess;
using InvoiceApp.Models;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace InvoiceApp
{
    public partial class FrmInvoiceList : Form
    {
        public FrmInvoiceList()
        {
            InitializeComponent();

            btnClose.Click += btnClose_Click;
            btnSearch.Click += btnSearch_Click;
            dgvInvoices.CellDoubleClick += dgvInvoices_CellDoubleClick;
            txtAccount.KeyDown += SearchTextBox_KeyDown;
            txtFromDate.KeyDown += SearchTextBox_KeyDown;
            txtToDate.KeyDown += SearchTextBox_KeyDown;

            LoadInvoices();
        }


        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            InvoiceListItem selectedInvoice =
                dgvInvoices.Rows[e.RowIndex].DataBoundItem as InvoiceListItem;

            if (selectedInvoice == null)
                return;

            using (FrmInvoiceDetails detailsForm = new FrmInvoiceDetails(selectedInvoice))
            {
                detailsForm.ShowDialog(this);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ConfigureInvoiceGrid()
        {
            dgvInvoices.Columns["InvoiceId"].Visible = false;

            dgvInvoices.Columns["InvoiceNumber"].HeaderText = "شماره فاکتور";

            dgvInvoices.Columns["InvoiceDate"].Visible = false;

            dgvInvoices.Columns["InvoiceDatePersian"].HeaderText = "تاریخ فاکتور";

            dgvInvoices.Columns["CustomerName"].HeaderText = "نام مشتری";

            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoices.RowHeadersVisible = false;
        }

        private InvoiceRepository invoiceRepository = new InvoiceRepository();


        private void LoadInvoices()
        {
            dgvInvoices.DataSource = invoiceRepository.GetInvoices(
                null,
                null,
                null
            );

            ConfigureInvoiceGrid();
        }


        private bool TryConvertPersianDate(
     string dateText,
     out DateTime result)
        {
            result = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(dateText))
                return true;

            try
            {
                string[] parts = dateText.Split('/');

                if (parts.Length != 3)
                    return false;

                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int day = int.Parse(parts[2]);

                PersianCalendar calendar = new PersianCalendar();

                result = calendar.ToDateTime(
                    year, month, day, 0, 0, 0, 0);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime fromDate;
            DateTime toDate;

            if (!TryConvertPersianDate(txtFromDate.Text, out fromDate))
            {
                MessageBox.Show("تاریخ شروع معتبر نیست.");
                txtFromDate.Focus();
                return;
            }

            if (!TryConvertPersianDate(txtToDate.Text, out toDate))
            {
                MessageBox.Show("تاریخ پایان معتبر نیست.");
                txtToDate.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtFromDate.Text) &&
                !string.IsNullOrWhiteSpace(txtToDate.Text) &&
                fromDate > toDate)
            {
                MessageBox.Show("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");
                return;
            }

            DateTime? from = string.IsNullOrWhiteSpace(txtFromDate.Text)
                ? (DateTime?)null
                : fromDate;

            DateTime? to = string.IsNullOrWhiteSpace(txtToDate.Text)
                ? (DateTime?)null
                : toDate;

            dgvInvoices.DataSource = invoiceRepository.GetInvoices(
                txtAccount.Text.Trim(),
                from,
                to
            );
            ConfigureInvoiceGrid();


        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch.PerformClick();
            }
        }
    }
}
