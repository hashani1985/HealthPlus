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
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;

namespace HealthPlus.Forms
{
    public partial class Doctor : Form
    {
        public string passedUserRole;
        public Doctor(string UserRole)
        {
            InitializeComponent();
            passedUserRole = UserRole;
           
        }

        public string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";

        private void label5_Click(object sender, EventArgs e)
        {


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        //----------- validation for contact number ------------------
        private void textBox3_TextChanged(object sender, EventArgs e)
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

        //-------email validation--------------------
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Regex regex = new Regex(emailPattern);

            if (regex.IsMatch(txtEmail.Text))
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

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        //-------------  clear form------------

        public void ClearForm()
        {
            txtName.Text = string.Empty;
            //txtNIC.Text
            txtAddress.Text = string.Empty;
            txtContact.Text = string.Empty;
            txtEmail.Text = string.Empty;
            cmbSpeciality.Text = string.Empty;
            txtQualifications.Text = string.Empty;
            DOB.Text = string.Empty;

            

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void Doctor_Load(object sender, EventArgs e)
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
                    string selectQuery = "SELECT * FROM Doctor";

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
                dtgViewDoctor.DataSource = dataTable;

                //------------ adding view button-----

                DataGridViewButtonColumn viewDetailsButtonColumn = new DataGridViewButtonColumn();
                viewDetailsButtonColumn.HeaderText = "ViewDetails";
                viewDetailsButtonColumn.Text = "View Details";
                viewDetailsButtonColumn.UseColumnTextForButtonValue = true;
                dtgViewDoctor.Columns.Add(viewDetailsButtonColumn);

                // Handle the button click event
                dtgViewDoctor.CellContentClick += dtgViewDoctor_CellContentClick;

                // Add the DataGridView to the form
                Controls.Add(dtgViewDoctor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgViewDoctor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try {
                if (e.RowIndex >= 0 && e.ColumnIndex == dtgViewDoctor.Columns["ViewDetails"].Index)
                {
                    // Get the selected doctor's information from the DataGridView
                   string doctorName = dtgViewDoctor.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                string doctorSpeciality = dtgViewDoctor.Rows[e.RowIndex].Cells["Speciality"].Value.ToString();
                // Add more columns as needed

                // Open a new form to display detailed doctor information
                DoctorProfile detailsForm = new DoctorProfile(doctorName, doctorSpeciality);
                detailsForm.ShowDialog();
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string nic = txtNIC.Text.Trim();
            string Name = txtName.Text.Trim();
            string Address = txtAddress.Text.Trim();
            string Email = txtEmail.Text.Trim();
            string Contact = txtContact.Text.Trim();
            string Speciality = cmbSpeciality.Text.Trim(); 
            string Qualifications = txtQualifications.Text.Trim();
            DateTime DOBValue = DOB.Value;


            // Check if NIC already exists in the database
            if (IsNICAlreadyExists(nic))
            {
                MessageBox.Show("A Doctor with this NIC number already exists in the database.", "Duplicate NIC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Generate the custom DoctorID
                    string customDoctorID = GenerateCustomDoctorID();

                    string insertQuery = "INSERT INTO Doctor (DoctorId, NIC, Name,DOB, Address,Contact,Email,Speciality,Qualifications) VALUES (@DoctorID, @NIC, @Name,@DOB, @Address,@Contact,@Email,@Speciality,@Qualifications)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@DoctorID", customDoctorID);
                        command.Parameters.AddWithValue("@NIC", nic);
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@DOB", DOBValue);
                        command.Parameters.AddWithValue("@Address", Address);
                        command.Parameters.AddWithValue("@Contact", Contact);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@Speciality",Speciality );
                        command.Parameters.AddWithValue("@Qualifications",Qualifications );
                       





                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Doctor data inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private bool IsNICAlreadyExists(string nic)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT COUNT(*) FROM Doctor WHERE NIC = @NIC";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@NIC", nic);

                    int count = (int)command.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        // --------- generate auto number for Doctor id ------------- 

        private string GenerateCustomDoctorID()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT MAX(CONVERT(INT, SUBSTRING(DoctorId, 2, LEN(DoctorId) - 1))) FROM Doctor";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    object result = command.ExecuteScalar();
                    int nextNumericValue = 1; // Default if no existing records

                    if (result != DBNull.Value)
                    {
                        // If there are existing records, parse the numeric part and increment it
                        nextNumericValue = Convert.ToInt32(result) + 1;
                    }

                    string customDoctorID = "D" + nextNumericValue.ToString("D3");
                    return customDoctorID;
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
                string selectQuery = "SELECT * FROM Doctor";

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
            dtgViewDoctor.DataSource = dataTable;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string nic = txtNIC.Text.Trim();
            string Name = txtName.Text.Trim();
            string Address = txtAddress.Text.Trim();
            string Email = txtEmail.Text.Trim();
            string Contact = txtContact.Text.Trim();
            string Speciality = cmbSpeciality.Text.Trim();
            string Qualifications = txtQualifications.Text.Trim();
            DateTime DOBValue = DOB.Value;

           

            if (dtgViewDoctor.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtgViewDoctor.SelectedRows[0];

                String DoctorId = selectedRow.Cells["DoctorId"].Value.ToString();

                // SQL query to insert data
                string insertQuery = "UPDATE Doctor SET NIC = @NIC, Name=@Name, DOB=@DOB, Address=@Address, Contact=@Contact, Email=@Email, Speciality=@Speciality, Qualifications=@Qualifications WHERE DoctorId = @DoctorId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        // Add parameters to the query

                        command.Parameters.AddWithValue("@DoctorId", DoctorId);
                        command.Parameters.AddWithValue("@NIC", nic);
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@DOB", DOBValue);
                        command.Parameters.AddWithValue("@Address", Address);
                        command.Parameters.AddWithValue("@Contact", Contact);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@Speciality", Speciality);
                        command.Parameters.AddWithValue("@Qualifications", Qualifications);


                        try
                        {
                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();
                            MessageBox.Show($"Updated Doctor: {rowsAffected}");
                            ClearForm();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error: {ex.Message}");
                        }
                    }
                }
                RefreshDataGridView();
            }
        }

        private void dtgViewDoctor_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgViewDoctor.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtgViewDoctor.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls

                txtNIC.Text = selectedRow.Cells["NIC"].Value.ToString();
                txtName.Text = selectedRow.Cells["Name"].Value.ToString();
                txtAddress.Text = selectedRow.Cells["Address"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                txtContact.Text = selectedRow.Cells["Contact"].Value.ToString();
                cmbSpeciality.Text = selectedRow.Cells["Speciality"].Value.ToString();
                txtQualifications.Text = selectedRow.Cells["Qualifications"].Value.ToString();



            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (dtgViewDoctor.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    DataGridViewRow selectedRow = dtgViewDoctor.SelectedRows[0];

                    // Extract the unique identifier (e.g., primary key) from the selected row
                    string primaryKeyValue = selectedRow.Cells["DoctorId"].Value.ToString();

                    // Delete the row from the databaseSecon using a SQL DELETE statement
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string deleteQuery = "DELETE FROM Doctor WHERE DoctorId = @DoctorId";
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@DoctorId", primaryKeyValue);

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
