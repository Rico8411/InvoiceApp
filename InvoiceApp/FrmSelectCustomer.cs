using InvoiceApp.DataAccess;
using System;
using System.Windows.Forms;
using InvoiceApp.Models;



namespace InvoiceApp
{
    public partial class FrmSelectCustomer : Form
    {

        public Customer SelectedCustomer { get; private set; }


        public FrmSelectCustomer()
        {
            InitializeComponent();

            dgvCustomers.CellDoubleClick += dgvCustomers_CellDoubleClick;
            dgvCustomers.KeyDown += dgvCustomers_KeyDown;
        }

        private void LoadCustomers(string searchText = "")
        {
            CustomerRepository repository = new CustomerRepository();

            dgvCustomers.DataSource = repository.GetCustomers(searchText);

            dgvCustomers.Columns["Id"].Visible = false;

            dgvCustomers.Columns["FirstName"].HeaderText = "نام";
            dgvCustomers.Columns["LastName"].HeaderText = "نام خانوادگی";

            dgvCustomers.Columns["FirstName"].DisplayIndex = 0;
            dgvCustomers.Columns["LastName"].DisplayIndex = 1;
        }


        private void FrmSelectCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectCurrentCustomer();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            LoadCustomers(txtSearch.Text.Trim());
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.Cancel;
            this.Close();
        }

        private void SelectCurrentCustomer()
        {
            if (dgvCustomers.CurrentRow == null)
                return;

            Customer customer =
                dgvCustomers.CurrentRow.DataBoundItem as Customer;

            if (customer == null)
                return;

            SelectedCustomer = customer;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void dgvCustomers_CellDoubleClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            SelectCurrentCustomer();
        }

        private void dgvCustomers_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                SelectCurrentCustomer();
            }
        }
    }
}
