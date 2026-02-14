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
using System.Xml.Linq;

namespace HealthPlus.Forms
{
    public partial class HealthResources : Form
    {
        public string passedUserRole;
        public HealthResources(string UserRole)
        {
            InitializeComponent();
            passedUserRole = UserRole;

        }
        string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";

        private void btnSave_Click(object sender, EventArgs e)
        {

            //---------------load data to datagrid view

            string Resource = txtResource.Text.Trim();
            string Floor = cmbFloor.SelectedItem.ToString();
            string Room = cmbRoom.SelectedItem.ToString();
            string Status = cmbStatus.SelectedItem.ToString();



            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Generate the custom PatientID
                    string customResourceID = GenerateCustomResourceID();

                    string insertQuery = "INSERT INTO Resources (ResourceId, Resource, Floor,Room, Status) VALUES (@ResourceId, @Resource, @Floor,@Room,@Status)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ResourceId", customResourceID);
                        command.Parameters.AddWithValue("@Resource", Resource);
                        command.Parameters.AddWithValue("@Floor", Floor);
                        command.Parameters.AddWithValue("@Room", Room);
                        command.Parameters.AddWithValue("@Status", Status);



                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Resource data inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void HealthResources_Load(object sender, EventArgs e)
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
                    string selectQuery = "SELECT * FROM Resources";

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
                dtViewResources.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        //----- generate custom resource id



        private string GenerateCustomResourceID()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT MAX(CONVERT(INT, SUBSTRING(ResourceId, 2, LEN(ResourceId) - 1))) FROM Resources";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    object result = command.ExecuteScalar();
                    int nextNumericValue = 1; // Default if no existing records

                    if (result != DBNull.Value)
                    {
                        // If there are existing records, parse the numeric part and increment it
                        nextNumericValue = Convert.ToInt32(result) + 1;
                    }

                    string customPatientID = "R" + nextNumericValue.ToString("D3");
                    return customPatientID;
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        public void ClearForm()
        {

            txtResource.Text = string.Empty;
            cmbFloor.Text = string.Empty;
            cmbRoom.Text = string.Empty;
            cmbStatus.Text = string.Empty; ;

            btnSave.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

        }

        //--------  refresh datagrid----
        private void RefreshDataGridView()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();



                // SQL query to select data from the database table
                string selectQuery = "SELECT * FROM Resources";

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
            dtViewResources.DataSource = dataTable;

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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string Resource = txtResource.Text.Trim();
            string Floor = cmbFloor.Text.Trim();
            string Room = cmbRoom.Text.Trim();
            string Status = cmbStatus.Text.Trim();
           



            if (dtViewResources.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtViewResources.SelectedRows[0];

                String ResourceId = selectedRow.Cells["ResourceId"].Value.ToString();

                // SQL query to insert data
                string insertQuery = "UPDATE Resources SET Resource = @Resource, Floor=@Floor, Room=@Room, Status=@Status WHERE ResourceId = @ResourceId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        // Add parameters to the query

                        command.Parameters.AddWithValue("@ResourceId", ResourceId);
                        command.Parameters.AddWithValue("@Resource", Resource);
                        command.Parameters.AddWithValue("@Floor", Floor);
                        command.Parameters.AddWithValue("@Room", Room);
                        command.Parameters.AddWithValue("@Status", Status);
                       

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

        private void dtViewResources_SelectionChanged(object sender, EventArgs e)
        {
            if (dtViewResources.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtViewResources.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls

                txtResource.Text = selectedRow.Cells["Resource"].Value.ToString();
                cmbFloor.Text = selectedRow.Cells["Floor"].Value.ToString();
                cmbRoom.Text = selectedRow.Cells["Room"].Value.ToString();
                cmbStatus.Text = selectedRow.Cells["Status"].Value.ToString();
               



            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtViewResources.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    DataGridViewRow selectedRow = dtViewResources.SelectedRows[0];

                    // Extract the unique identifier (e.g., primary key) from the selected row
                    string primaryKeyValue = selectedRow.Cells["ResourceId"].Value.ToString();

                    // Delete the row from the databaseSecon using a SQL DELETE statement
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string deleteQuery = "DELETE FROM Resources WHERE ResourceId = @ResourceId";
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@ResourceId", primaryKeyValue);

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
    }
}
