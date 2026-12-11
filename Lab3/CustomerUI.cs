using CustomerBusinessLogics;
using DataAccessLayer;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace Lab3
{
    public partial class CustomerUI : Form
    {
        private readonly CustomerDAL _dal;
        private readonly IConfiguration _config;
        public CustomerUI()
        {
            InitializeComponent();
            customersDataGrid.AllowUserToAddRows = false;

            _config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionStr = _config.GetConnectionString("CustomerDb")!;
            _dal = new CustomerDAL(connectionStr);
        }

        private void LoadGrid()
        {
            DataSet customers = _dal.Read();
            customersDataGrid.DataSource = customers.Tables[0];
            //customersDataGrid.Columns["ProductId_fk"]?.Visible = false;
        }

        private void FillProducts()
        {
            DataSet products = _dal.ReadProduct();
            productDropdown.DisplayMember = "ProductName";
            productDropdown.ValueMember = "ProductId";
            productDropdown.DataSource = products.Tables[0];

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
                customer.ProductId = Convert.ToInt16(productDropdown.SelectedValue);
                customer.BillAmount = billAmount;
                if (customer.Validate())
                {
                    _dal.Add(customer);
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
            // Read the configuration apply it to the screen
            this.Text = _config["AppSettings:NameOfTheApplication"];
            btnSave.Text = _config["AppSettings:AddButton"];
            btnUpdate.Text = _config["AppSettings:UpdateButton"];
            btnDelete.Text = _config["AppSettings:DeleteButton"];

            FillProducts();
            LoadGrid();
        }

        private void customersDataGrid_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = customersDataGrid.Rows[e.RowIndex];

            txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString();
            txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString();
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString();
            productDropdown.Text = row.Cells["ProductName"].Value?.ToString();
            txtBillAmount.Text = row.Cells["BillAmount"].Value?.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Loading the values from the UI
            Customer updatedCustomer = new Customer();
            updatedCustomer.CustomerName = txtCustomerName.Text;
            updatedCustomer.PhoneNumber = txtPhoneNumber.Text;
            updatedCustomer.ProductId = Convert.ToInt16(productDropdown.SelectedValue);
            updatedCustomer.BillAmount = Convert.ToDecimal(txtBillAmount.Text);

            // Updating on the server
            _dal.Update(updatedCustomer, Convert.ToInt16(txtCustomerId.Text));

            // Refreshing the grid
            LoadGrid();

            // Clear UI
            ClearUI();
        }

        private void ClearUI()
        {
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            productDropdown.SelectedIndex = -1;
            txtBillAmount.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Customer deletedUser = new Customer();
            deletedUser.CustomerId = Convert.ToInt16(
                customersDataGrid.CurrentRow?.Cells["CustomerId"].Value);

            _dal.Delete(deletedUser.CustomerId);

            LoadGrid();
            ClearUI();
        }

        private void productDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
