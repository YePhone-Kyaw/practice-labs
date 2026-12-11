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
                SqlCommand command = new SqlCommand(
                    "INSERT INTO Customer (CustomerName, PhoneNumber, ProductId_fk, BillAmount) " +
                    "VALUES (@name, @phone, @product, @amount)", connection);

                command.Parameters.AddWithValue("@name", obj.CustomerName);
                command.Parameters.AddWithValue("@phone", obj.PhoneNumber);
                command.Parameters.AddWithValue("@product", obj.ProductId);
                command.Parameters.AddWithValue("@amount", obj.BillAmount);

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

                SqlCommand command = new SqlCommand(
                    "UPDATE Customer " +
                    "SET CustomerName = @name, PhoneNumber = @phone, ProductId_fk = @product, BillAmount = @amount " + 
                    "WHERE customerId = @id", connection);

                command.Parameters.AddWithValue("@name", obj.CustomerName);
                command.Parameters.AddWithValue("@phone", obj.PhoneNumber);
                command.Parameters.AddWithValue("@product", obj.ProductId);
                command.Parameters.AddWithValue("@amount", obj.BillAmount);
                command.Parameters.AddWithValue("@id", customerId);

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

                SqlCommand command = new SqlCommand(
                    "DELETE FROM Customer WHERE CustomerId = @id", connection);

                command.Parameters.AddWithValue("@id", customerId);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataSet Read()
        {
            {
                SqlConnection connection = CreateConnection();

                SqlCommand command = new SqlCommand(
                    "SELECT c.CustomerId, c.CustomerName, c.PhoneNumber, " +
                    "p.ProductName, c.BillAmount " +
                    "FROM Customer c " +
                    "INNER JOIN masterProduct p ON c.ProductId_fk = p.ProductId", connection);

                // Dataset and Data Adapter
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataSet customers = new DataSet();
                adapter.Fill(customers);

                connection.Close();
                return customers;
            }
        }
        
        public DataSet ReadProduct()
        {
            {
                SqlConnection connection = CreateConnection();

                SqlCommand command = new SqlCommand(
                    "SELECT * FROM masterProduct", connection);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataSet products = new DataSet();
                adapter.Fill(products);

                connection.Close();
                return products;
            }
        }
    }
}
