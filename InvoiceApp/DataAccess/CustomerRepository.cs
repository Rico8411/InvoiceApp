using InvoiceApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InvoiceApp.DataAccess
{
    internal class CustomerRepository
    {
        public List<Customer> GetCustomers(string searchText = "")
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = Database.CreateStoredProcedureCommand(connection, "SearchCustomers"))
            {
                command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100).Value = searchText ?? "";
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new Customer(
                            Convert.ToInt32(reader["Id"]),
                            Convert.ToString(reader["FirstName"]),
                            Convert.ToString(reader["LastName"])));
                    }
                }
            }
            return customers;
        }

        public int InsertCustomer(string firstName, string lastName)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.Customers(FirstName,LastName) VALUES(@FirstName,@LastName); SELECT CAST(SCOPE_IDENTITY() AS INT);", c))
            {
                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = firstName;
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 100).Value = lastName;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdateCustomer(int id, string firstName, string lastName)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Customers SET FirstName=@FirstName, LastName=@LastName WHERE Id=@Id;", c))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = firstName;
                cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 100).Value = lastName;
                if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("مشتری پیدا نشد.");
            }
        }

        public void DeleteCustomer(int id)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Customers WHERE Id=@Id;", c))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("مشتری پیدا نشد.");
            }
        }
    }
}
