using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using HealthPlus.Models;
using System.Data.SqlClient;


namespace HealthPlus.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        public string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";
        private SqlConnection sqlConnection;
        private SqlDataAdapter specialtyDataAdapter;
        private SqlDataAdapter doctorDataAdapter;
        private SqlDataAdapter scheduleDataAdapter;
        private DataSet dataSet;

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbUsername.Text=string.Empty;
            txtPassword.Text=string.Empty;
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {


            try
            {
                string enteredUsername = cmbUsername.Text;
                string enteredPassword = txtPassword.Text;

               
                //string connectionString = connectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to retrieve username and password for authentication
                    string query = "SELECT Username, Password, UserRole FROM Users WHERE Username = @Username";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", enteredUsername);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedUsername = reader["Username"].ToString();
                                string storedPassword = reader["Password"].ToString();
                                string storedUserRole = reader["UserRole"].ToString();

                                // Compare the stored username and password with the entered credentials
                                if (enteredUsername == storedUsername && enteredPassword == storedPassword)
                                {
                                    // Authentication successful
                                    MessageBox.Show("Login successful.");
                                    // Redirect to the admin dashboard form
                                    Dashboard adminDashboardForm = new Dashboard(storedUserRole);
                                    adminDashboardForm.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    // Authentication failed
                                    MessageBox.Show("Invalid username or password. Please try again.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                // Username not found in the database
                                MessageBox.Show("Username not found. Please try again.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle any unexpected exceptions
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private bool IsValidAdminUser(string username, string password)
        {
            // Replace with your authentication logic here (e.g., check against a database)
            // In this example, assume a hardcoded admin username and password
            const string adminUsername = "Admin";
            const string adminPassword = "admin123";

            return (username == adminUsername && password == adminPassword);
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            SignUp SignUpForm = new SignUp();
            SignUpForm.Show();
            this.Hide();

        }
    }
}
