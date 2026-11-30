using System;
using System.Collections.Generic;
using System.Windows.Forms;
using InvoiceApp.Models;
using InvoiceApp.DataAccess;

namespace InvoiceApp
{
    public partial class FrmCustomerManagement : Form
    {
        private readonly CustomerRepository repository = new CustomerRepository();
        private int selectedCustomerId = 0;
        private string selectedOldFirstName = "";
        private string selectedOldLastName = "";

        public FrmCustomerManagement()
        {
            InitializeComponent();
        }

        private void FrmCustomerManagement_Load(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text);
            ClearInputs();
        }

        private void LoadCustomers(string search)
        {
            try
            {
                dgvCustomers.DataSource = repository.GetCustomers(search);
                if (dgvCustomers.Columns["Id"] != null) dgvCustomers.Columns["Id"].HeaderText = "شناسه";
                if (dgvCustomers.Columns["FirstName"] != null) dgvCustomers.Columns["FirstName"].HeaderText = "نام";
                if (dgvCustomers.Columns["LastName"] != null) dgvCustomers.Columns["LastName"].HeaderText = "نام خانوادگی";
            }
            catch (Exception ex)
            {
                MessageBox.Show("بارگذاری مشتریان ناموفق بود:\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text.Trim());
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCustomers.Rows[e.RowIndex].DataBoundItem == null) return;
            Customer c = dgvCustomers.Rows[e.RowIndex].DataBoundItem as Customer;
            if (c == null) return;
            selectedCustomerId = c.Id;
            selectedOldFirstName = c.FirstName;
            selectedOldLastName = c.LastName;
            txtFirstName.Text = c.FirstName;
            txtLastName.Text = c.LastName;
            lblMode.Text = "ویرایش مشتری با شناسه " + c.Id;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            if (first.Length == 0 || last.Length == 0)
            {
                MessageBox.Show("نام و نام خانوادگی را وارد کنید.", "اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (selectedCustomerId == 0)
                {
                    int newId = repository.InsertCustomer(first, last);
                    TryAudit("CREATE", newId, null, first + " " + last);
                    MessageBox.Show("مشتری ثبت شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string old = selectedCustomerId + " | " + selectedOldFirstName + " " + selectedOldLastName;
                    repository.UpdateCustomer(selectedCustomerId, first, last);
                    TryAudit("UPDATE", selectedCustomerId, old, selectedCustomerId + " | " + first + " " + last);
                    MessageBox.Show("اطلاعات مشتری ویرایش شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadCustomers(txtSearch.Text.Trim());
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ذخیره مشتری ناموفق بود:\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0) { MessageBox.Show("ابتدا یک مشتری را از جدول انتخاب کنید."); return; }
            if (MessageBox.Show("مشتری انتخاب‌شده حذف شود؟", "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Customer c = dgvCustomers.CurrentRow == null ? null : dgvCustomers.CurrentRow.DataBoundItem as Customer;
                string old = selectedCustomerId + " | " + (c == null ? "" : c.FirstName + " " + c.LastName);
                repository.DeleteCustomer(selectedCustomerId);
                TryAudit("DELETE", selectedCustomerId, old, null);
                LoadCustomers(txtSearch.Text.Trim());
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حذف مشتری انجام نشد. ممکن است مشتری در فاکتورهای ثبت‌شده استفاده شده باشد.\n\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e) { ClearInputs(); }

        private void ClearInputs()
        {
            selectedCustomerId = 0;
            selectedOldFirstName = "";
            selectedOldLastName = "";
            txtFirstName.Clear();
            txtLastName.Clear();
            lblMode.Text = "ثبت مشتری جدید";
            dgvCustomers.ClearSelection();
            txtFirstName.Focus();
        }

        private void TryAudit(string action, int id, string oldValue, string newValue)
        {
            try { new AuditLogRepository().Write(action, "Customers", id, "مدیریت مشتری", oldValue, newValue); }
            catch { /* Audit failure should not roll back the customer operation. */ }
        }
    }
}
