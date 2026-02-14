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
    public partial class Rooms : Form
    {
        string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";
        public Rooms()
        {
            InitializeComponent();


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Collect data from form controls
            string Floor = txtFloor.Text;
            string Room = txtRoom.Text;

            // SQL query to insert data
            string insertQuery = "INSERT INTO Rooms (Floor, Room) VALUES (@Floor, @Room)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    // Add parameters to the query
                    command.Parameters.AddWithValue("@Floor", Floor);
                    command.Parameters.AddWithValue("@Room", Room);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        MessageBox.Show($"Rows affected: {rowsAffected}");
                        txtFloor.Text = "";
                        txtRoom.Text = "";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}");
                    }
                }
            }

            RefreshDataGridView();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string Floor = txtFloor.Text;
            string Room = txtRoom.Text;

            if (dtViewRooms.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtViewRooms.SelectedRows[0];

                int RoomId = int.Parse(selectedRow.Cells["RoomId"].Value.ToString());

                // SQL query to insert data
                string insertQuery = "UPDATE Rooms SET Floor = @Floor, Room=@Room WHERE RoomId = @RoomId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        // Add parameters to the query
                        command.Parameters.AddWithValue("@Floor", Floor);
                        command.Parameters.AddWithValue("@Room", Room);
                        command.Parameters.AddWithValue("@RoomId", RoomId);

                        try
                        {
                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();
                            MessageBox.Show($"Rows affected: {rowsAffected}");
                            txtFloor.Text = "";
                            txtRoom.Text = "";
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

        private void Rooms_Load(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();
              
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try { 

                connection.Open();

                // SQL query to select data from the database table
                string selectQuery = "SELECT * FROM Rooms";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        // Fill the DataTable with data from the database
                        adapter.Fill(dataTable);
                    }
                }
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }

            // Bind the DataTable to the DataGridView
            dtViewRooms.DataSource = dataTable;

            // Add an event handler for the SelectionChanged event
            dtViewRooms.SelectionChanged += dtViewRooms_SelectionChanged;
        }

        private void dtViewRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (dtViewRooms.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtViewRooms.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls
                txtFloor.Text = selectedRow.Cells["Floor"].Value.ToString();
                txtRoom.Text = selectedRow.Cells["Room"].Value.ToString();
                
            }
        }

        //-Refresh datagridview

        private void RefreshDataGridView()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                

                // SQL query to select data from the database table
                string selectQuery = "SELECT * FROM Rooms";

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
            dtViewRooms.DataSource = dataTable;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtViewRooms.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    DataGridViewRow selectedRow = dtViewRooms.SelectedRows[0];

                    // Extract the unique identifier (e.g., primary key) from the selected row
                    int primaryKeyValue = int.Parse(selectedRow.Cells["RoomId"].Value.ToString());

                    // Delete the row from the databaseSecon using a SQL DELETE statement
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string deleteQuery = "DELETE FROM Rooms WHERE RoomId = @RoomId";
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@RoomId", primaryKeyValue);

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
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        //---------- Clear Form --------

        public void ClearForm()
        {
            txtFloor.Text = string.Empty;
            txtRoom.Text = string.Empty;
        }
    }
}
