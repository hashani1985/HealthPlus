using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HealthPlus.Forms
{
    public partial class Patient : Form
    {
       
        public string passedUserRole;
        public Patient(string UserRole)
        {
            InitializeComponent();
            passedUserRole = UserRole;

        }
        string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";
        private void Patient_Load(object sender, EventArgs e)
        {
            if (passedUserRole == "Staff")
            {
                btnSave.Enabled = false;
                btnDelete.Enabled = false;
                lblWelcome.Text = lblWelcome.Text + "Staff";
            }
            else
            {
                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                lblWelcome.Text = lblWelcome.Text + "Administrator";
            }


            try
            {
                // Create a DataTable to store the data
                DataTable dataTable = new DataTable();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to select data from the database table
                    string selectQuery = "SELECT * FROM Patient";

                    using (SqlCommand command = new SqlCommand(selectQuery, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            // Fill the DataTable with data from the database
                            adapter.Fill(dataTable);
                        }
                    }
                }

                // Bind the DataTable to the DataGridView
                dtgViewPatient.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //------- contact number validation ---------------------------
        private void txtContact_TextChanged(object sender, EventArgs e)
        {
            if (txtContact.Text.Length >= 10)
            {
                txtContact.Text = txtContact.Text.Substring(0, 10);
            }
            if (int.TryParse(txtContact.Text, out _))
            {
                // Valid number input
                txtContact.BackColor = System.Drawing.Color.White;
                lblContactError.Text = "";
                btnSave.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                // Invalid input (not a number)
                txtContact.BackColor = System.Drawing.Color.LightPink;
                lblContactError.Text = "Enter a valid number";
                btnSave.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;

            }
        }

        //--------------- email address validation ------------------
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Regex regex = new Regex(emailPattern);

            if (regex.IsMatch(txtEmail.Text) || txtEmail.Text=="No")
            {
                // Valid email address
                txtEmail.BackColor = System.Drawing.Color.White;
                lblEmailError.Text = "";
                btnSave.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                // Invalid email address
                txtEmail.BackColor = System.Drawing.Color.LightPink;
                lblEmailError.Text = "Type a valid email address";
                btnSave.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        //-------------------- clear form ------------------------


        public void ClearForm()
        {
            txtName.Text = string.Empty;
            txtNIC.Text=string.Empty;
            txtAddress.Text = string.Empty;
            txtContact.Text = string.Empty;
            txtEmail.Text = string.Empty;
            cmbGender.Text = string.Empty;
            cmbBloodGroup.Text= string.Empty;
            cmbMaritalStatus.Text = string.Empty;
            DOB.Text = string.Empty;

            txtEmail.BackColor = System.Drawing.Color.White;
            lblEmailError.Text = "";
            txtContact.BackColor = System.Drawing.Color.White;
            lblContactError.Text = "";
            btnSave.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        //----- function to check database with NIC

        private bool IsNICAlreadyExists(string nic)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT COUNT(*) FROM Patient WHERE NIC = @NIC";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@NIC", nic);

                    int count = (int)command.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            string nic = txtNIC.Text.Trim();
            string Name = txtName.Text.Trim();
            string Address = txtAddress.Text.Trim();
            string Email = txtEmail.Text.Trim();
            string Contact = txtContact.Text.Trim();
            string Gender=cmbGender.SelectedItem.ToString();
            string BloodGroup=cmbBloodGroup.SelectedItem.ToString();
            string MaritalStatus=cmbMaritalStatus.SelectedItem.ToString();
            DateTime DOBValue = DOB.Value;


            // Check if NIC already exists in the database
            if (IsNICAlreadyExists(nic))
            {
                MessageBox.Show("A patient with this NIC number already exists in the database.", "Duplicate NIC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Generate the custom PatientID
                    string customPatientID = GenerateCustomPatientID();

                    string insertQuery = "INSERT INTO Patient (PatientId, NIC, Name,DOB, Gender,MaritalStatus,BloodGroup,Address,Contact,Email) VALUES (@PatientId, @NIC, @Name,@DOB,@Gender,@MaritalStatus,@BloodGroup, @Address,@Contact,@Email)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@PatientId", customPatientID);
                        command.Parameters.AddWithValue("@NIC", nic);
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@DOB", DOBValue);
                        command.Parameters.AddWithValue("@Gender", Gender);
                        command.Parameters.AddWithValue("@MaritalStatus", MaritalStatus);
                        command.Parameters.AddWithValue("@BloodGroup", BloodGroup);
                        command.Parameters.AddWithValue("@Address", Address);
                        command.Parameters.AddWithValue("@Contact", Contact);
                        command.Parameters.AddWithValue("@Email", Email);
                        
                                              
                        
                        

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Patient data inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            RefreshDataGridView();
        }
        // --------- generate auto number for patient id ------------- 

        private string GenerateCustomPatientID()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT MAX(CONVERT(INT, SUBSTRING(PatientId, 2, LEN(PatientId) - 1))) FROM Patient";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    object result = command.ExecuteScalar();
                    int nextNumericValue = 1; // Default if no existing records

                    if (result != DBNull.Value)
                    {
                        // If there are existing records, parse the numeric part and increment it
                        nextNumericValue = Convert.ToInt32(result) + 1;
                    }

                    string customPatientID = "P" + nextNumericValue.ToString("D3");
                    return customPatientID;
                }
            }
        }



        //--------  refresh datagrid----
        private void RefreshDataGridView()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();



                // SQL query to select data from the database table
                string selectQuery = "SELECT * FROM Patient";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        // Clear the DataTable to remove existing data
                        dataTable.Clear();

                        // Fill the DataTable with fresh data from the database
                        adapter.Fill(dataTable);
                    }
                }
            }

            // Update the DataGridView's data source
            dtgViewPatient.DataSource = dataTable;
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string nic = txtNIC.Text.Trim();
            string Name = txtName.Text.Trim();
            string Address = txtAddress.Text.Trim();
            string Email = txtEmail.Text.Trim();
            string Contact = txtContact.Text.Trim();
            string Gender = cmbGender.SelectedItem.ToString();
            string BloodGroup = cmbBloodGroup.SelectedItem.ToString();
            string MaritalStatus = cmbMaritalStatus.SelectedItem.ToString();
            DateTime DOBValue = DOB.Value;

           


            if (dtgViewPatient.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtgViewPatient.SelectedRows[0];

                String PatientId = selectedRow.Cells["PatientId"].Value.ToString();

                // SQL query to insert data
                string insertQuery = "UPDATE Patient SET NIC = @NIC, Name=@Name, DOB=@DOB, Gender=@Gender, MaritalStatus=@MaritalStatus, BloodGroup=@BloodGroup, Address=@Address, Contact=@Contact, Email=@Email WHERE PatientId = @PatientId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        // Add parameters to the query
                        command.Parameters.AddWithValue("@PatientId", PatientId);
                        command.Parameters.AddWithValue("@NIC", nic);
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@DOB", DOBValue);
                        command.Parameters.AddWithValue("@Gender", Gender);
                        command.Parameters.AddWithValue("@MaritalStatus", MaritalStatus);
                        command.Parameters.AddWithValue("@BloodGroup", BloodGroup);
                        command.Parameters.AddWithValue("@Address", Address);
                        command.Parameters.AddWithValue("@Contact", Contact);
                        command.Parameters.AddWithValue("@Email", Email);


                        try
                        {
                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();
                            MessageBox.Show($"Rows affected: {rowsAffected}");
                            ClearForm();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error: {ex.Message}");
                        }
                    }
                }
            }
            RefreshDataGridView();
        }

        private void dtgViewPatient_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgViewPatient.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtgViewPatient.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls
               
                txtNIC.Text = selectedRow.Cells["NIC"].Value.ToString();
                txtName.Text = selectedRow.Cells["Name"].Value.ToString();
                txtAddress.Text = selectedRow.Cells["Address"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                txtContact.Text = selectedRow.Cells["Contact"].Value.ToString();
                cmbGender.SelectedItem = selectedRow.Cells["Gender"].Value.ToString();
                cmbBloodGroup.SelectedItem = selectedRow.Cells["BloodGroup"].Value.ToString();
                cmbMaritalStatus.SelectedItem = selectedRow.Cells["MaritalStatus"].Value.ToString();
                


            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgViewPatient.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    DataGridViewRow selectedRow = dtgViewPatient.SelectedRows[0];

                    // Extract the unique identifier (e.g., primary key) from the selected row
                    string primaryKeyValue = selectedRow.Cells["PatientId"].Value.ToString();

                    // Delete the row from the databaseSecon using a SQL DELETE statement
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string deleteQuery = "DELETE FROM Patient WHERE PatientId = @PatientId";
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@PatientId", primaryKeyValue);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Deletion successful, you can provide feedback to the user
                                MessageBox.Show("Deletion successful.");
                            }
                            else
                            {
                                // No rows were deleted, handle accordingly
                                MessageBox.Show("Deletion failed or no rows were affected.");
                            }
                        }
                    }

                    // Refresh the DataGridView to reflect the updated data
                    RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Please select a row to delete.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ClearForm();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard(passedUserRole);
            dashboardForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();

            // Show the login form (LoginForm)
            Login loginForm = new Login();
            loginForm.Show();
        }
    }
}






