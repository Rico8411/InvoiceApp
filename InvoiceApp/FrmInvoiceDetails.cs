using InvoiceApp.DataAccess;
using InvoiceApp.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace InvoiceApp
{
    public partial class FrmInvoiceDetails : Form
    {
        private readonly InvoiceListItem invoice;
        private readonly InvoiceDetailsRepository repository = new InvoiceDetailsRepository();

        public FrmInvoiceDetails(InvoiceListItem selectedInvoice)
        {
            if (selectedInvoice == null)
                throw new ArgumentNullException("selectedInvoice");

            invoice = selectedInvoice;


            InitializeComponent();
            lblInvoiceNumber.Text = "شماره فاکتور: " + invoice.InvoiceNumber;
            lblInvoiceDate.Text = "تاریخ: " + invoice.InvoiceDatePersian;
            lblCustomerName.Text = "نام مشتری: " + invoice.CustomerName;
            LoadInvoiceItems();
        }

        private void LoadInvoiceItems()
        {
            List<InvoiceItem> items = repository.GetInvoiceItems(invoice.InvoiceId);
            dgvItems.DataSource = items;

            dgvItems.Columns["ProductId"].Visible = false;
            dgvItems.Columns["ProductName"].HeaderText = "نام کالا";
            dgvItems.Columns["Quantity"].HeaderText = "تعداد";
            dgvItems.Columns["UnitPrice"].HeaderText = "قیمت واحد";
            dgvItems.Columns["Amount"].HeaderText = "مبلغ";

            dgvItems.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
            dgvItems.Columns["Amount"].DefaultCellStyle.Format = "N0";
            dgvItems.Columns["Quantity"].DefaultCellStyle.Format = "N0";

            decimal total = 0;
            foreach (InvoiceItem item in items)
                total += item.Amount;

            lblTotal.Text = "جمع کل: " + total.ToString("N0") + " تومان";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmInvoiceDetails_Load(object sender, EventArgs e)
        {

        }
    }
}
