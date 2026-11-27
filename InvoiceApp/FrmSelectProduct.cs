using InvoiceApp.DataAccess;
using InvoiceApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InvoiceApp
{
    public partial class FrmSelectProduct : Form
    {
        public int SelectedProductId { get; private set; }
        public string SelectedProductName { get; private set; }
        public decimal SelectedProductPrice { get; private set; }

        private List<Product> products;
        public FrmSelectProduct()
        {

            InitializeComponent();
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
            dgvProducts.KeyDown += dgvProducts_KeyDown;

        }

        private void LoadProducts()
        {
            ProductRepository repository = new ProductRepository();

            products = repository.GetProducts();

            dgvProducts.DataSource = products;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;

            dgvProducts.Columns["Id"].HeaderText = "کد کالا";
            dgvProducts.Columns["Name"].HeaderText = "نام کالا";
            dgvProducts.Columns["Price"].HeaderText = "قیمت";
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
           
            this.Close();


        }

        private void FrmSelectProduct_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectCurrentProduct();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();

            List<Product> filteredProducts = new List<Product>();

            foreach (Product product in products)
            {
                if (product.Name.IndexOf(
                    text, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    filteredProducts.Add(product);
                }
            }

            dgvProducts.DataSource = filteredProducts;

        }

        private void SelectCurrentProduct()
        {
            if (dgvProducts.CurrentRow == null)
                return;

            DataGridViewRow row = dgvProducts.CurrentRow;

            SelectedProductId = Convert.ToInt32(row.Cells["Id"].Value);
            SelectedProductName = row.Cells["Name"].Value.ToString();
            SelectedProductPrice = Convert.ToDecimal(row.Cells["Price"].Value);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            SelectCurrentProduct();
        }

        private void dgvProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                SelectCurrentProduct();
            }
        }
    }
}
