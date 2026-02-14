using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HealthPlus.Forms
{
    public partial class AppointmentScheduling : Form
    {
        public string passedUserRole;
        public AppointmentScheduling(string UserRole)
        {
            InitializeComponent();
            passedUserRole = UserRole;

        }


        public string connectionString = "Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True";
        private SqlConnection sqlConnection;
        private SqlDataAdapter specialtyDataAdapter;
        private SqlDataAdapter doctorDataAdapter;
        private SqlDataAdapter scheduleDataAdapter;
        private DataSet dataSet;
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void AppointmentScheduling_Load(object sender, EventArgs e)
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
                    string selectQuery = "SELECT * FROM Schedule";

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
                dtgViewSchedule.DataSource = dataTable;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           

        }

        private void cmbSpeciality_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                // Get the selected specialty from the ComboBox
                string selectedSpeciality = cmbSpeciality.SelectedItem.ToString();

                // Establish a database connection (replace with your connection code)
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Create a SQL query to retrieve doctors based on the selected specialty
                    string query = "SELECT * FROM Doctor WHERE Speciality = @Speciality";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Add a parameter for the specialty
                        cmd.Parameters.AddWithValue("@Speciality", selectedSpeciality);

                        // Create a DataAdapter to fill a DataSet
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataSet dataSet = new DataSet();

                        // Fill the DataSet with the results
                        adapter.Fill(dataSet);

                        // Bind the DataSet to the GridView
                        dtgViewDoctor.DataSource = dataSet.Tables[0];
                        //dtgViewDoctor
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle SQL-related exceptions
                MessageBox.Show("A database error occurred: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Handle other types of exceptions
                MessageBox.Show("An error occurred: " + ex.Message);
            }


            //try
            //{
            //    DataSet dataset= new DataSet();
            //    // Get the selected specialty from the ComboBox
            //    string selectedSpeciality = cmbSpeciality.SelectedItem.ToString();

            //    // Filter the dataset to get doctors with the selected specialty
            //    DataView dv = new DataView(dataset.Tables["Doctor"]);
            //    dv.RowFilter = $"Speciality = '{selectedSpeciality}'";

            //    // Bind the filtered data to the DataGridView
            //    dtgViewDoctor.DataSource = dv;
            //}
            //catch (Exception ex)
            //{
            //    // Handle any exceptions (e.g., display an error message)
            //    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

        }

        private void dtgViewDoctor_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgViewDoctor.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtgViewDoctor.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls

                txtSelectedDoctor.Text = selectedRow.Cells["Name"].Value.ToString();


            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!ValidateFields())
            {
                return; // Don't proceed with database insertion
            }

           
           
            try
            {

                string Doctor = txtSelectedDoctor.Text.Trim();
                //DateTime AppointmentDate = AppDate.Value;
                DateTime selectedDateTime = AppDate.Value;
                DateTime AppointmentDate = selectedDateTime.Date;
                string SessionTime = cmbTimeFrom.Text.Trim();
                //string TimeTo = cmbTimeTo.Text.Trim();
                int NoOfAppointments = int.Parse(txtNumberofAppointments.Text.Trim());
                string Floor = cmbFloor.Text.Trim();
                string Room = cmbRoom.Text.Trim();
                string DoctorFee = txtDoctorFee.Text.Trim();


                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Generate the custom AppointmentID
                    string customScheduleID = GenerateCustomScheduleID();

                    string insertQuery = "INSERT INTO Schedule (ScheduleId, DoctorName, AppointmentDate,SessionTime,NoOfAppointments,Floor,Room,DoctorFee) VALUES (@ScheduleID,@DoctorName, @AppointmentDate,@SessionTime ,@NoOfAppointments,@Floor,@Room,@DoctorFee)";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ScheduleId", customScheduleID);
                        command.Parameters.AddWithValue("@DoctorName", Doctor);
                        command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                        command.Parameters.AddWithValue("@SessionTime", SessionTime);
                        //command.Parameters.AddWithValue("@TimeTo", TimeTo);
                        command.Parameters.AddWithValue("@NoOfAppointments", NoOfAppointments);
                        command.Parameters.AddWithValue("@Floor", Floor);
                        command.Parameters.AddWithValue("@Room", Room);
                        command.Parameters.AddWithValue("@DoctorFee", DoctorFee);






                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Schedule data inserted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private string GenerateCustomScheduleID()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string selectQuery = "SELECT MAX(CONVERT(INT, SUBSTRING(ScheduleId, 2, LEN(ScheduleId) - 1))) FROM Schedule";

                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    object result = command.ExecuteScalar();
                    int nextNumericValue = 1; // Default if no existing records

                    if (result != DBNull.Value)
                    {
                        // If there are existing records, parse the numeric part and increment it
                        nextNumericValue = Convert.ToInt32(result) + 1;
                    }

                    string customDoctorID = "S" + nextNumericValue.ToString("D3");
                    return customDoctorID;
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
                string selectQuery = "SELECT * FROM Schedule";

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
            dtgViewSchedule.DataSource = dataTable;

        }

        public void ClearForm()
        {
            txtSelectedDoctor.Text = string.Empty;
            //txtNIC.Text
            txtNumberofAppointments.Text = string.Empty;
            txtDoctorFee.Text = string.Empty;
            //cmbFloor.SelectedIndex= -1;
            //cmbFloor.SelectedIndex = -1;
            //cmbSpeciality.SelectedIndex = -1;


        }

        //Check room availability

        public string CheckRoomAvailability()
        {
            DateTime selectedDateTime = AppDate.Value;
            DateTime AppointmentDate = selectedDateTime.Date;
            string selectedFloor = cmbFloor.SelectedItem.ToString(); // 
            string selectedRoomNumber = cmbRoom.SelectedItem.ToString(); // 
            string selectedSessionTime = cmbTimeFrom.SelectedItem.ToString();




            using (SqlConnection connection = new SqlConnection("Data Source=localhost;Initial Catalog=HealthPlus; Integrated Security=True"))
            {
                connection.Open();

                // Create a SqlCommand to execute the SQL query
                using (SqlCommand command = new SqlCommand(
                    "SELECT COUNT(*) FROM Schedule WHERE AppointmentDate = @SelectedDate AND Floor = @SelectedFloor AND Room = @SelectedRoomNumber AND SessionTime=@SelectedSessionTime",
                    connection))
                {
                    // Add parameters to the SqlCommand
                    command.Parameters.AddWithValue("@SelectedDate", AppointmentDate);
                    command.Parameters.AddWithValue("@SelectedFloor", selectedFloor);
                    command.Parameters.AddWithValue("@SelectedRoomNumber", selectedRoomNumber);
                    command.Parameters.AddWithValue("@SelectedSessionTime", selectedSessionTime);


                    // Execute the query and get the result (count of appointments)
                    int appointmentCount = (int)command.ExecuteScalar();

                    // Check room availability
                    if (appointmentCount > 0)
                    {
                        MessageBox.Show("Room is not available for the selected date and time.");
                        btnSave.Enabled = false;
                        return "no";
                    }
                    else
                    {
                        MessageBox.Show("Room is available for the selected date and time. You can schedule the appointment.");
                        btnSave.Enabled = true;
                        return "yes";
                    }
                }
            }
        }

        private void btnRoomCheck_Click(object sender, EventArgs e)
        {
            CheckRoomAvailability();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                return; // Don't proceed with database insertion
            }

            if (CheckRoomAvailability() == "yes") { 

            string Doctor = txtSelectedDoctor.Text.Trim();
            //DateTime AppointmentDate = AppDate.Value;
            DateTime selectedDateTime = AppDate.Value;
            DateTime AppointmentDate = selectedDateTime.Date;
            string SessionTime = cmbTimeFrom.Text.Trim();
            //string TimeTo = cmbTimeTo.Text.Trim();
            int NoOfAppointments = int.Parse(txtNumberofAppointments.Text.Trim());
            string Floor = cmbFloor.Text.Trim();
            string Room = cmbRoom.Text.Trim();
            string DoctorFee = txtDoctorFee.Text.Trim();




                if (dtgViewSchedule.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    DataGridViewRow selectedRow = dtgViewSchedule.SelectedRows[0];

                    String ScheduleId = selectedRow.Cells["ScheduleId"].Value.ToString();

                    // SQL query to insert data
                    string insertQuery = "UPDATE Schedule SET ScheduleId=@ScheduleId, DoctorName=@DoctorName, AppointmentDate=@AppointmentDate,SessionTime=@SessionTime,NoOfAppointments=NoOfAppointments,Floor=@Floor,Room=@Room,DoctorFee=@DoctorFee WHERE ScheduleId = @ScheduleId";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand(insertQuery, connection))
                        {
                            // Add parameters to the query

                            command.Parameters.AddWithValue("@ScheduleId", ScheduleId);
                            command.Parameters.AddWithValue("@DoctorName", Doctor);
                            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                            command.Parameters.AddWithValue("@SessionTime", SessionTime);
                            command.Parameters.AddWithValue("@NoOfAppointments", NoOfAppointments);
                            command.Parameters.AddWithValue("@Floor", Floor);
                            command.Parameters.AddWithValue("@Room", Room);
                            command.Parameters.AddWithValue("@DoctorFee", DoctorFee);



                            try
                            {
                                connection.Open();
                                int rowsAffected = command.ExecuteNonQuery();
                                MessageBox.Show($"Updated Schedule: {rowsAffected}");
                                ClearForm();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error: {ex.Message}");
                            }
                        }
                    }
                    RefreshDataGridView();
                    ClearForm();
                }
            }
        }


        //  ----- validate all required fields are filled

        private bool ValidateFields()
        {
            // Check if all required fields are filled/selected
            if (string.IsNullOrWhiteSpace(txtSelectedDoctor.Text) ||
                string.IsNullOrWhiteSpace(txtNumberofAppointments.Text) ||
                string.IsNullOrWhiteSpace(txtDoctorFee.Text) ||
                cmbTimeFrom.SelectedIndex == -1 || 
                cmbFloor.SelectedIndex == -1 || 
                cmbRoom.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields and select a specialty.");
                return false; // Validation failed
            }

            return true; // Validation passed
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cmbFloor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtgViewSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if (e.RowIndex >= 0 && e.ColumnIndex == dtgViewDoctor.Columns["ViewDetails"].Index)
            //    {
            //        // Get the selected doctor's information from the DataGridView
            //        string doctorName = dtgViewDoctor.Rows[e.RowIndex].Cells["Name"].Value.ToString();
            //        string doctorSpeciality = dtgViewDoctor.Rows[e.RowIndex].Cells["Speciality"].Value.ToString();
            //        // Add more columns as needed

            //        // Open a new form to display detailed doctor information
            //        DoctorProfile detailsForm = new DoctorProfile(doctorName, doctorSpeciality);
            //        detailsForm.ShowDialog();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void dtgViewSchedule_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgViewSchedule.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtgViewSchedule.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls


               
                txtSelectedDoctor.Text = selectedRow.Cells["DoctorName"].Value.ToString();
                //AppDate.Value = selectedRow.Cells["AppointmentDate"].Value.ToString();
                cmbTimeFrom.Text = selectedRow.Cells["SessionTime"].Value.ToString();
                txtNumberofAppointments.Text = selectedRow.Cells["NoOfAppointments"].Value.ToString();
                cmbFloor.Text = selectedRow.Cells["Floor"].Value.ToString();
                cmbRoom.Text = selectedRow.Cells["Room"].Value.ToString();
                txtDoctorFee.Text = selectedRow.Cells["DoctorFee"].Value.ToString();



            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgViewSchedule.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    DataGridViewRow selectedRow = dtgViewSchedule.SelectedRows[0];

                    // Extract the unique identifier (e.g., primary key) from the selected row
                    string primaryKeyValue = selectedRow.Cells["ScheduleId"].Value.ToString();

                    // Delete the row from the databaseSecon using a SQL DELETE statement
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string deleteQuery = "DELETE FROM Schedule WHERE ScheduleId = @ScheduleId";
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@ScheduleId", primaryKeyValue);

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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();

            // Show the login form (LoginForm)
            Login loginForm = new Login();
            loginForm.Show();
            
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard(passedUserRole);
            dashboardForm.Show();
            this.Hide();

        }
    }
}
