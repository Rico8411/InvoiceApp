using System;
using System.Windows.Forms;
using InvoiceApp.DataAccess;

namespace InvoiceApp
{
    public partial class FrmProductManagement : Form
    {
        private readonly ProductRepository repository = new ProductRepository();
        private int selectedProductId = 0;

        public FrmProductManagement()
        {
            InitializeComponent();
        }

        private void FrmProductManagement_Load(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text);
            ClearInputs();
        }

        private void LoadProducts(string search)
        {
            try
            {
                dgvProducts.DataSource = repository.GetProducts(search);
                if (dgvProducts.Columns["Id"] != null) dgvProducts.Columns["Id"].HeaderText = "شناسه";
                if (dgvProducts.Columns["Name"] != null) dgvProducts.Columns["Name"].HeaderText = "نام کالا";
                if (dgvProducts.Columns["Price"] != null) dgvProducts.Columns["Price"].HeaderText = "قیمت";
            }
            catch (Exception ex)
            {
                MessageBox.Show("بارگذاری کالاها ناموفق بود:\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { LoadProducts(txtSearch.Text.Trim()); }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem == null) return;
            Product p = dgvProducts.Rows[e.RowIndex].DataBoundItem as Product;
            if (p == null) return;
            selectedProductId = p.Id;
            txtName.Text = p.Name;
            txtPrice.Text = p.Price.ToString("0");
            lblMode.Text = "ویرایش کالا با شناسه " + p.Id;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            decimal price;
            if (name.Length == 0)
            {
                MessageBox.Show("نام کالا را وارد کنید.", "اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("قیمت باید عدد معتبر و صفر یا بیشتر باشد.", "اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (selectedProductId == 0)
                {
                    int newId = repository.InsertProduct(name, price);
                    TryAudit("CREATE", newId, null, name + " | " + price);
                    MessageBox.Show("کالا ثبت شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Product oldProduct = dgvProducts.CurrentRow == null ? null : dgvProducts.CurrentRow.DataBoundItem as Product;
                    string old = selectedProductId + " | " + (oldProduct == null ? "" : oldProduct.Name + " | " + oldProduct.Price);
                    repository.UpdateProduct(selectedProductId, name, price);
                    TryAudit("UPDATE", selectedProductId, old, selectedProductId + " | " + name + " | " + price);
                    MessageBox.Show("اطلاعات کالا ویرایش شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadProducts(txtSearch.Text.Trim());
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ذخیره کالا ناموفق بود:\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0) { MessageBox.Show("ابتدا یک کالا را از جدول انتخاب کنید."); return; }
            if (MessageBox.Show("کالای انتخاب‌شده حذف شود؟", "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Product p = dgvProducts.CurrentRow == null ? null : dgvProducts.CurrentRow.DataBoundItem as Product;
                string old = selectedProductId + " | " + (p == null ? "" : p.Name + " | " + p.Price);
                repository.DeleteProduct(selectedProductId);
                TryAudit("DELETE", selectedProductId, old, null);
                LoadProducts(txtSearch.Text.Trim());
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حذف کالا انجام نشد. ممکن است کالا در فاکتورهای ثبت‌شده استفاده شده باشد.\n\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e) { ClearInputs(); }

        private void ClearInputs()
        {
            selectedProductId = 0;
            txtName.Clear();
            txtPrice.Clear();
            lblMode.Text = "ثبت کالای جدید";
            dgvProducts.ClearSelection();
            txtName.Focus();
        }

        private void TryAudit(string action, int id, string oldValue, string newValue)
        {
            try { new AuditLogRepository().Write(action, "Products", id, "مدیریت کالا", oldValue, newValue); }
            catch { /* Audit failure should not roll back the product operation. */ }
        }
    }
}
