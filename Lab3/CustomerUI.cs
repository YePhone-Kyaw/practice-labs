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

        // Disconnected in-memory list
        private List<Customer> customers = new List<Customer>();
        private Customer selectedCustomer = new Customer();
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
            customers = _dal.Read();
            customersDataGrid.DataSource = customers;
            //customersDataGrid.Columns["ProductId_fk"]?.Visible = false;
        }

        private void LoadGridInMemory()
        {
            customersDataGrid.DataSource = null;
            customersDataGrid.DataSource = customers;
        }

        private void LoadCustomer()
        {
            txtCustomerName.Text = selectedCustomer.CustomerName;
            txtPhoneNumber.Text = selectedCustomer.PhoneNumber;
            productDropdown.SelectedValue = selectedCustomer.ProductId;
            productDropdown.Text = selectedCustomer.ProductName;
            txtBillAmount.Text = selectedCustomer.BillAmount.ToString();
            txtCustomerId.Text = selectedCustomer.CustomerId.ToString();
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

        private void btnAdd_Click(object sender, EventArgs e)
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
                customer.ProductName = productDropdown.Text;
                customer.ProductId = Convert.ToInt16(productDropdown.SelectedValue);
                customer.BillAmount = billAmount;
                if (customer.Validate())
                {
                    customers.Add(customer); // Adding customer in memory
                }

                LoadGridInMemory();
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
            btnAdd.Text = _config["AppSettings:AddButton"];
            btnUpdate.Text = _config["AppSettings:UpdateButton"];
            btnDelete.Text = _config["AppSettings:DeleteButton"];
            btnSave.Text = _config["AppSettings:SaveButton"];

            FillProducts();
            LoadGrid();
        }

        private void customersDataGrid_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            int row = e.RowIndex; // Current row
            selectedCustomer = customers[row];
            LoadCustomer();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Loading the values from the UI
            selectedCustomer.CustomerName = txtCustomerName.Text;
            selectedCustomer.PhoneNumber = txtPhoneNumber.Text;
            selectedCustomer.ProductName = productDropdown.Text;
            selectedCustomer.ProductId = Convert.ToInt16(productDropdown.SelectedValue);
            selectedCustomer.BillAmount = Convert.ToDecimal(txtBillAmount.Text);

            // Refreshing the grid
            LoadGridInMemory();

            // Clear UI
            ClearUI();
        }

        private void ClearUI()
        {
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            productDropdown.SelectedIndex = -1;
            txtBillAmount.Text = "";
            txtCustomerId.Text = "";
            selectedCustomer = new Customer();

            txtCustomerName.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            foreach(var temp in customers)
            {
                if (temp.CustomerId == selectedCustomer.CustomerId)
                {
                    temp.IsDeleted = true;
                }
            }

            LoadGridInMemory();
            ClearUI();
        }

        private void productDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _dal.Save(customers);

            LoadGrid();
            ClearUI();
        }
    }
}
