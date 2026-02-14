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
    public partial class Appoinment : Form
    {
        public string passedUserRole;
        public Appoinment(string UserRole)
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtPatientName_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtPatientName.Text.Trim();

            // Clear the existing suggestions
            PatientNameSugessions.Items.Clear();

            if (!string.IsNullOrEmpty(searchText))
            {
                try
                {
                    // Establish a database connection (replace with your connection code)
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Create a SQL query to retrieve patient names based on input
                        string query = "SELECT Name FROM Patient WHERE Name LIKE @SearchText";

                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            // Add a parameter for the search text
                            cmd.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    // Add patient names to the ListBox as suggestions
                                    PatientNameSugessions.Items.Add(reader["Name"].ToString());
                                }
                            }
                        }
                    }

                    // Show the ListBox with suggestions
                    PatientNameSugessions.Visible = true;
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
            }
            else
            {
                // Hide the ListBox when there is no text entered
                PatientNameSugessions.Visible = false;
            }
        }

        private void PatientNameSugessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPatientName.Text = PatientNameSugessions.SelectedItem?.ToString();
            PatientNameSugessions.Visible = false; // Hide the ListBox
        }

        private void cmbChanellingArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Get the selected specialty from the ComboBox
                string selectedSpeciality = cmbChanellingArea.SelectedItem.ToString();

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
                        dtViewDoctor.DataSource = dataSet.Tables[0];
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
        }

        private void dtViewDoctor_SelectionChanged(object sender, EventArgs e)
        {
            if (dtViewDoctor.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dtViewDoctor.SelectedRows[0];

                // Extract data from the selected row and populate TextBox controls

                txtDoctor.Text = selectedRow.Cells["Name"].Value.ToString();


            }
        }

        private void btnDoctorAvailability_Click(object sender, EventArgs e)
        {
            CheckDoctorAvailability();
        }

        // check doctor availability on selected date

        public void CheckDoctorAvailability()
        {
            DateTime selectedDateTime = AppointmentDate.Value;
            DateTime SelectedAppointmentDate = AppointmentDate.Value.Date;
            string SelectedDoctor = txtDoctor.ToString(); // 
          




            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Create a SqlCommand to execute the SQL query
                using (SqlCommand command = new SqlCommand(
                    "SELECT COUNT(*) FROM Schedule WHERE AppointmentDate = @SelectedAppointmentDate AND DoctorName=@SelectedDoctor",
                    connection))
                {
                    // Add parameters to the SqlCommand
                    command.Parameters.AddWithValue("@SelectedAppointmentDate", SelectedAppointmentDate);
                    command.Parameters.AddWithValue("@SelectedDoctor", SelectedDoctor);
                    


                    // Execute the query and get the result (count of appointments)
                    int appointmentCount = (int)command.ExecuteScalar();

                    // Check room availability
                    if (appointmentCount > 0)
                    {
                        MessageBox.Show("Doctor is available for the selected date. You can Proceed the appointment.");
                        btnSave.Enabled = true;
                        
                    }
                    else
                    {
                        MessageBox.Show("Doctor is not available for the selected date ");
                        btnSave.Enabled = false;


                    }
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnReschedule_Click(object sender, EventArgs e)
        {

        }

        private void btnAppointmentsAvailability_Click(object sender, EventArgs e)
        {
            CheckAppointmentAvailability();
        }

        //------------ check appointment availability----

        public void CheckAppointmentAvailability()
        {


            string DoctorName = txtDoctor.Text; // Replace with the actual doctor's ID
            DateTime selectedDate = DateTime.Now.Date; // Replace with the selected date

            // Retrieve the doctor's maximum appointments per day from the database
            int maxAppointmentsPerDay = GetMaxAppointmentsPerDay(DoctorName, selectedDate);

            // Query the database to count the appointments for the doctor on the selected date
            int appointmentsCount = CountAppointmentsForDoctorOnDate(DoctorName, selectedDate);

            // Check if there are available appointments
            if (appointmentsCount < maxAppointmentsPerDay)
            {
                // Allow the patient to book the appointment
                MessageBox.Show("Appointment available. You can book it.");
            }
            else
            {
                // Inform the patient that no more appointments are available for that day
                MessageBox.Show("No more appointments available for this day.");
            }
        }

        public int GetMaxAppointmentsPerDay(string DoctorName, DateTime AppointmentDate)
        {
            int maxAppointments = 0;

            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Define the SQL query to retrieve the doctor's maximum appointments per day
                string query = "SELECT NoOfAppointments FROM Schedule WHERE DoctorName = @DoctorName and AppointmentDate=@AppointmentDate";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorName", DoctorName);
                    command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);

                    // Execute the query and retrieve the maximum appointments value
                    object result = command.ExecuteScalar();

                    // Check if the result is not null and can be converted to an integer
                    if (result != null && result != DBNull.Value)
                    {
                        maxAppointments = Convert.ToInt32(result);
                    }
                }
            }

            return maxAppointments;
        }

        public int CountAppointmentsForDoctorOnDate(string DoctorName, DateTime AppointmentDate)
        {
            int appointmentsCount = 0;

            // Replace "Your_Connection_String" with your actual database connection string
           // string connectionString = "Your_Connection_String";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Define the SQL query to count appointments for the doctor on the selected date
                string query = "SELECT COUNT(*) FROM Appointment WHERE DoctorName = @DoctorName AND AppointmentDate = @AppointmentDate";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorName", DoctorName);
                    command.Parameters.AddWithValue("@SelectedDate", AppointmentDate);

                    // Execute the query and retrieve the count
                    object result = command.ExecuteScalar();

                    // Check if the result is not null and can be converted to an integer
                    if (result != null && result != DBNull.Value)
                    {
                        appointmentsCount = Convert.ToInt32(result);
                    }
                }
            }

            return appointmentsCount;
        }

        private void Appoinment_Load(object sender, EventArgs e)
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
