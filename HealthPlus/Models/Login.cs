using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace HealthPlus.Models
{
    public class Login
    {
        private string connectionString;

        public Login(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public bool AuthenticateUser(string Username, string Password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Password", Password);

                int count = (int)cmd.ExecuteScalar();
                return count == 1;
            }
        }

        public bool IsUserInRole(string username, string roleName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM UserRoles UR " +
                               "INNER JOIN Users U ON UR.UserId = U.UserId " +
                               "INNER JOIN Roles R ON UR.RoleId = R.RoleId " +
                               "WHERE U.Username = @Username AND R.RoleName = @RoleName";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@RoleName", roleName);

                int count = (int)cmd.ExecuteScalar();
                return count == 1;
            }
        }
    }
}
