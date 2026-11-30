using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InvoiceApp.DataAccess
{
    internal class ProductRepository
    {
        public List<Product> GetProducts()
        {
            return GetProducts("");
        }

        public List<Product> GetProducts(string searchText)
        {
            List<Product> products = new List<Product>();
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT Id,Name,Price FROM dbo.Products WHERE (@Search=N'' OR Name LIKE N'%' + @Search + N'%') ORDER BY Id DESC;", connection))
            {
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = searchText ?? "";
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        products.Add(new Product(Convert.ToInt32(reader["Id"]), Convert.ToString(reader["Name"]), Convert.ToDecimal(reader["Price"])));
                }
            }
            return products;
        }

        public Product GetProductById(int productId)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = Database.CreateStoredProcedureCommand(connection, "GetProductById"))
            {
                command.Parameters.AddWithValue("@Id", productId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return new Product(Convert.ToInt32(reader["Id"]), Convert.ToString(reader["Name"]), Convert.ToDecimal(reader["Price"]));
                }
            }
            return null;
        }

        public Product GetProductByName(string productName)
        {
            using (SqlConnection connection = Database.OpenConnection())
            using (SqlCommand command = Database.CreateStoredProcedureCommand(connection, "GetProductByName"))
            {
                command.Parameters.AddWithValue("@Name", productName);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return new Product(Convert.ToInt32(reader["Id"]), Convert.ToString(reader["Name"]), Convert.ToDecimal(reader["Price"]));
                }
            }
            return null;
        }

        public int InsertProduct(string name, decimal price)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.Products(Name,Price) VALUES(@Name,@Price); SELECT CAST(SCOPE_IDENTITY() AS INT);", c))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;
                cmd.Parameters.Add("@Price", SqlDbType.Decimal).Precision = 18;
                cmd.Parameters["@Price"].Scale = 0;
                cmd.Parameters["@Price"].Value = price;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdateProduct(int id, string name, decimal price)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Products SET Name=@Name,Price=@Price WHERE Id=@Id;", c))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;
                SqlParameter priceParameter = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
                priceParameter.Precision = 18;
                priceParameter.Scale = 0;
                priceParameter.Value = price;
                if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("کالا پیدا نشد.");
            }
        }

        public void DeleteProduct(int id)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Products WHERE Id=@Id;", c))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("کالا پیدا نشد.");
            }
        }
    }
}
