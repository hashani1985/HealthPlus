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
    public partial class cmbDays : Form
    {

        public string passedUserRole;

        private Panel suggestionPanel;
        private List<string> suggestions = new List<string>();

        public cmbDays(string UserRole)
        {
            InitializeComponent();
            passedUserRole = UserRole;

            InitializeSuggestionPanel();

        }
        string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";

        private void cmbDays_Load(object sender, EventArgs e)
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
            txtPatient.TextChanged += txtPatient_TextChanged;
            txtPatient.KeyDown += txtPatient_KeyDown;

            try
            {
                // Create a DataTable to store the data
                DataTable dataTable = new DataTable();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to select data from the database table
                    string selectQuery = "SELECT * FROM Medication";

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
                dtViewMedication.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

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

        //----- generate custom resource id



        private string GenerateCustomMedicationID()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT MAX(CONVERT(INT, SUBSTRING(MedicationId, 2, LEN(ResourceId) - 1))) FROM Medication";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    object result = command.ExecuteScalar();
                    int nextNumericValue = 1; // Default if no existing records

                    if (result != DBNull.Value)
                    {
                        // If there are existing records, parse the numeric part and increment it
                        nextNumericValue = Convert.ToInt32(result) + 1;
                    }

                    string customMedicationID = "M" + nextNumericValue.ToString("D3");
                    return customMedicationID;
                }
            }
        }


        private void RefreshDataGridView()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();



                // SQL query to select data from the database table
                string selectQuery = "SELECT * FROM Medication";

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
            dtViewMedication.DataSource = dataTable;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            
        }

        //-----search patient name

        private void InitializeSuggestionPanel()
        {
            suggestionPanel = new Panel();
            suggestionPanel.BorderStyle = BorderStyle.FixedSingle;
            suggestionPanel.Location = new Point(txtPatient.Left, txtPatient.Bottom);
            suggestionPanel.Width = txtPatient.Width;
            suggestionPanel.Visible = false;
            this.Controls.Add(suggestionPanel);
        }

        private void txtPatient_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtPatient.Text.Trim();
            suggestions.Clear();

            if (!string.IsNullOrEmpty(searchText))
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Query the database to retrieve suggestions
                    string query = "SELECT Name FROM Patient WHERE Name LIKE @searchText";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string patientName = reader["Name"].ToString();
                                suggestions.Add(patientName);
                            }
                        }
                    }
                }
            }

            // Update the suggestion overlay
            UpdateSuggestionOverlay();
        }

        private void UpdateSuggestionOverlay()
        {
            suggestionPanel.Controls.Clear();
            int suggestionHeight = 0;

            foreach (string suggestion in suggestions)
            {
                Label suggestionLabel = new Label();
                suggestionLabel.Text = suggestion;
                suggestionLabel.AutoSize = true;
                suggestionLabel.Top = suggestionHeight;
                suggestionLabel.Cursor = Cursors.Hand;

                suggestionLabel.Click += (sender, e) =>
                {
                    txtPatient.Text = suggestionLabel.Text;
                    suggestionPanel.Visible = false;
                };

                suggestionPanel.Controls.Add(suggestionLabel);
                suggestionHeight += suggestionLabel.Height;
            }

            if (suggestions.Count > 0)
            {
                suggestionPanel.Height = Math.Min(suggestionHeight, 150); // Limit the height
                suggestionPanel.Visible = true;
            }
            else
            {
                suggestionPanel.Visible = false;
            }
        }

        private void txtPatient_KeyDown(object sender, KeyEventArgs e)
        {
            // Handle special keys like Enter and Escape
            if (e.KeyCode == Keys.Enter)
            {
                suggestionPanel.Visible = false;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                suggestionPanel.Visible = false;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}
