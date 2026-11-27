using InvoiceApp.Models;
using InvoiceApp.Security;
using System;
using System.Data;
using System.Data.SqlClient;
namespace InvoiceApp.DataAccess
{
    internal class UserRepository
    {
        public int CountUsers()
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Users", c)) return Convert.ToInt32(cmd.ExecuteScalar());
        }
        public void CreateUser(string username, string fullName, string password, string role)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("dbo.CreateUser", c))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = fullName;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = PasswordHasher.Hash(password);
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
                cmd.ExecuteNonQuery();
            }
        }
        public User Authenticate(string username, string password)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 Id, Username, FullName, Role, PasswordHash, IsActive FROM dbo.Users WHERE Username=@Username", c))
            {
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read() || !Convert.ToBoolean(r["IsActive"])) return null;
                    if (!PasswordHasher.Verify(password, Convert.ToString(r["PasswordHash"]))) return null;
                    return new User { Id=Convert.ToInt32(r["Id"]), Username=Convert.ToString(r["Username"]), FullName=Convert.ToString(r["FullName"]), Role=Convert.ToString(r["Role"]), IsActive=true };
                }
            }
        }
        public System.Collections.Generic.List<User> GetUsers()
        {
            var list = new System.Collections.Generic.List<User>();
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT Id,Username,FullName,Role,IsActive FROM dbo.Users ORDER BY Id", c))
            using (SqlDataReader r = cmd.ExecuteReader())
                while(r.Read()) list.Add(new User { Id=Convert.ToInt32(r["Id"]), Username=Convert.ToString(r["Username"]), FullName=Convert.ToString(r["FullName"]), Role=Convert.ToString(r["Role"]), IsActive=Convert.ToBoolean(r["IsActive"]) });
            return list;
        }
        public void UpdateUser(int userId, string username, string fullName, string role, string password)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Users SET Username=@Username, FullName=@FullName, Role=@Role" + (string.IsNullOrWhiteSpace(password) ? "" : ", PasswordHash=@PasswordHash") + " WHERE Id=@Id", c))
            {
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = fullName;
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                if (!string.IsNullOrWhiteSpace(password))
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = PasswordHasher.Hash(password);
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(int userId, bool active)
        {
            using (SqlConnection c = Database.OpenConnection())
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.Users SET IsActive=@Active WHERE Id=@Id", c))
            { cmd.Parameters.Add("@Active", SqlDbType.Bit).Value=active; cmd.Parameters.Add("@Id",SqlDbType.Int).Value=userId; cmd.ExecuteNonQuery(); }
        }
    }
}
