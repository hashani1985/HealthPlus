using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HealthPlus.Forms
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }
        public string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            //passwordMatch();
        }

        private void txtPasswordRetype_TextChanged(object sender, EventArgs e)
        {
            passwordMatch();
        }

        //----------- check password maching --------------

        public void passwordMatch()
        {
            string password = txtPassword.Text;
            string reenteredPassword = txtPasswordRetype.Text;

            if (password == reenteredPassword)
            {
                // Passwords match, provide real-time feedback
                //labelFeedback.Text = "Passwords match.";
                lblPassword.Text = "";
                btnSave.Enabled = true;
            }
            else
            {
                // Passwords do not match, provide real-time feedback
                lblPassword.Text = "Passwords do not match.";
                btnSave.Enabled = false;
            }

        }

        //-------------- clear form--------------

        public void ClearForm()
        {
            cmbDesignation.Text = string.Empty;
            txtName.Text=string.Empty; 
            txtEmpID.Text=string.Empty;
            txtPassword.Text=string.Empty;
            txtPasswordRetype.Text=string.Empty;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string Name = txtName.Text.Trim();
            string EmpId = txtEmpID.Text.Trim();
            string UserRole = cmbUserRole.Text.Trim();
            string Designation = cmbDesignation.Text.Trim();
            string Password = txtPassword.Text.Trim();

            //-------- add username and password to users table-----

            string Username=Designation;

          
            


            // Check if NIC already exists in the database
            if (IsEmpIdExists(EmpId))
            {
                MessageBox.Show("This Employee is already registered for the same user role in the database.", "Duplicate Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Generate the custom DoctorID
                    string customStaffID = GenerateCustomStaffID();

                    string insertQuery = "INSERT INTO Staff (StaffId, Name, EmpID,UserRole, Designation,Password) VALUES (@StaffId, @Name, @EmpID,@UserRole, @Designation,@Password)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@StaffId", customStaffID);
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@EmpID", EmpId);
                        command.Parameters.AddWithValue("@UserRole", UserRole);
                        command.Parameters.AddWithValue("@Designation", Designation);
                        command.Parameters.AddWithValue("@Password", Password);
                        


                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Staff data inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Insertion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //----------------------  add data to users table----------------------
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Generate the custom DoctorID
                    string customStaffID = GenerateCustomStaffID();

                    string insertQuery = "INSERT INTO Users (Username, Password,UserRole) VALUES (@UserRole,@UserRole,@Password)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Username", UserRole);
                        command.Parameters.AddWithValue("@Password", Password);
                        command.Parameters.AddWithValue("@UserRole", UserRole);
                        


                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("User data inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Insertion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearForm();
        }

        private bool IsEmpIdExists(string EmpId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT COUNT(*) FROM Staff WHERE EmpId = @EmpId";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@EmpId", EmpId);

                    int count = (int)command.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        // --------- generate auto number for Doctor id ------------- 

        private string GenerateCustomStaffID()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT MAX(CONVERT(INT, SUBSTRING(StaffId, 2, LEN(StaffId) - 1))) FROM Staff";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    object result = command.ExecuteScalar();
                    int nextNumericValue = 1; // Default if no existing records

                    if (result != DBNull.Value)
                    {
                        // If there are existing records, parse the numeric part and increment it
                        nextNumericValue = Convert.ToInt32(result) + 1;
                    }

                    string customStaffID = "S" + nextNumericValue.ToString("D3");
                    return customStaffID;
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
    }
}
