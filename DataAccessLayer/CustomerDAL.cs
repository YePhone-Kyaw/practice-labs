using CustomerBusinessLogics;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DataAccessLayer
{
    public class CustomerDAL
    {
        private readonly string _connectionStr;
        public CustomerDAL(string connectionStr)
        {
            _connectionStr = connectionStr;
        }

        private SqlConnection CreateConnection()
        {
            SqlConnection connection = new SqlConnection(_connectionStr);
            connection.Open();
            return connection;
        }
        public bool Add(Customer obj)
        {
            // ADO.NET
            try
            {
                // Step 1: Open the connection
                SqlConnection connection = CreateConnection();

                // Step 2: Execute SQL command
                SqlCommand command = new SqlCommand("InsertCustomer", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CustomerName", obj.CustomerName);
                command.Parameters.AddWithValue("@PhoneNumber", obj.PhoneNumber);
                command.Parameters.AddWithValue("@ProductId", obj.ProductId);
                command.Parameters.AddWithValue("@BillAmount", obj.BillAmount);

                command.ExecuteNonQuery();

                // Step 3: Close the connection
                connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool Update(Customer obj, int customerId)
        {
            try
            {
                SqlConnection connection = CreateConnection();

                SqlCommand command = new SqlCommand("UpdateCustomer", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CustomerName", obj.CustomerName);
                command.Parameters.AddWithValue("@PhoneNumber", obj.PhoneNumber);
                command.Parameters.AddWithValue("@ProductId", obj.ProductId);
                command.Parameters.AddWithValue("@BillAmount", obj.BillAmount);
                command.Parameters.AddWithValue("@CustomerId", customerId);

                command.ExecuteNonQuery();
                connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Delete(int customerId)
        {
            try
            {
                SqlConnection connection = CreateConnection();

                SqlCommand command = new SqlCommand("DeleteCustomer", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CustomerId", customerId);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<Customer> Read()
        {
            {
                List<Customer> customers = new List<Customer>();
                SqlConnection connection = CreateConnection();

                SqlCommand command = new SqlCommand("SelectCustomer", connection);
                command.CommandType = CommandType.StoredProcedure;

                SqlDataReader dataReader = command.ExecuteReader();
                while (dataReader.Read())
                {
                    Customer customer = new Customer();
                    customer.CustomerId = Convert.ToInt16(dataReader["CustomerId"]);
                    customer.CustomerName = dataReader["CustomerName"].ToString()!;
                    customer.PhoneNumber = dataReader["PhoneNumber"].ToString()!;
                    customer.ProductName = dataReader["ProductName"].ToString()!;
                    customer.ProductId = Convert.ToInt16(dataReader["ProductId"]);
                    customer.BillAmount = Convert.ToDecimal(dataReader["BillAmount"]);
                    customers.Add(customer);
                }

                connection.Close();
                return customers;
            }
        }

        public DataSet ReadProduct()
        {
            {
                SqlConnection connection = CreateConnection();

                SqlCommand command = new SqlCommand("ReadProduct", connection);
                command.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataSet products = new DataSet();
                adapter.Fill(products);

                connection.Close();
                return products;
            }
        }

        public bool Save(List<Customer> customers)
        {
            try
            {
                foreach (Customer customer in customers)
                {
                    if (customer.IsDeleted)
                    {
                        Delete(customer.CustomerId);
                    }
                    else
                    {
                        if (customer.CustomerId == 0)
                        {
                            Add(customer);
                        }
                        else
                        {
                            Update(customer, customer.CustomerId);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Cannot save the information. Try again!", ex);
            }
        }
    }
}
