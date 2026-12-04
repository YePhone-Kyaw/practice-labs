using CustomerBusinessLogics;
using DataAccessLayer;
using System.Data;

namespace Lab3
{
    public partial class CustomerUI : Form
    {
        public CustomerUI()
        {
            InitializeComponent();
            customersDataGrid.AllowUserToAddRows = false;
        }

        private void LoadGrid()
        {
            CustomerDAL dal = new CustomerDAL();
            DataSet customers = dal.Read();
            customersDataGrid.DataSource = customers.Tables[0];
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtBillAmount.Text, out decimal billAmount))
                {
                    MessageBox.Show("Bill Amount must be a valid number!");
                    return;
                }
                Customer customer = new Customer();
                customer.CustomerName = txtCustomerName.Text;
                customer.PhoneNumber = txtPhoneNumber.Text;
                customer.ProductName = txtProductName.Text;
                customer.BillAmount = billAmount;
                if (customer.Validate())
                {
                    CustomerDAL dal = new CustomerDAL();
                    dal.Add(customer);
                }

                LoadGrid();
                ClearUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void CustomerUI_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void customersDataGrid_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            int selectedRow = e.RowIndex;
            txtCustomerId.Text = customersDataGrid.Rows[selectedRow].Cells["CustomerId"].Value?.ToString();
            txtCustomerName.Text = customersDataGrid.Rows[selectedRow].Cells["CustomerName"].Value?.ToString();
            txtPhoneNumber.Text = customersDataGrid.Rows[selectedRow].Cells["PhoneNumber"].Value?.ToString();
            txtProductName.Text = customersDataGrid.Rows[selectedRow].Cells["ProductName"].Value?.ToString();
            txtBillAmount.Text = customersDataGrid.Rows[selectedRow].Cells["BillAmount"].Value?.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Loading the values from the UI
            Customer updatedCustomer = new Customer();
            updatedCustomer.CustomerName = txtCustomerName.Text;
            updatedCustomer.PhoneNumber = txtPhoneNumber.Text;
            updatedCustomer.ProductName = txtProductName.Text;
            updatedCustomer.BillAmount = Convert.ToDecimal(txtBillAmount.Text);

            // Updating on the server
            CustomerDAL dal = new CustomerDAL();
            dal.Update(updatedCustomer, Convert.ToInt16(txtCustomerId.Text));

            // Refreshing the grid
            LoadGrid();

            // Clear UI
            ClearUI();
        }

        private void ClearUI()
        {
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtProductName.Text = "";
            txtBillAmount.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Customer deletedUser = new Customer();
            deletedUser.CustomerId = Convert.ToInt16(
                customersDataGrid.CurrentRow?.Cells["CustomerId"].Value);

            CustomerDAL dal = new CustomerDAL();
            dal.Delete(deletedUser.CustomerId);

            LoadGrid();
            ClearUI();
        }
    }
}
