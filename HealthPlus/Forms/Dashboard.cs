using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HealthPlus.Forms
{
    public partial class Dashboard : Form
    {
        public string passedUserRole;
        public Dashboard(string UserRole)
        {
            InitializeComponent();
            passedUserRole=UserRole;
            
        }
        
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Patient PatientForm = new Patient(passedUserRole);
            PatientForm.Show();
            this.Hide();
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        private void linkDoctor_Click(object sender, EventArgs e)
        {
            Doctor DoctorForm = new Doctor(passedUserRole);
            DoctorForm.Show();
            this.Hide();
        }

        private void btDoctor_Click(object sender, EventArgs e)
        {
            Doctor DoctorForm = new Doctor(passedUserRole);
            DoctorForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

            // Show the login form (LoginForm)
            Login loginForm = new Login();
            loginForm.Show();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Patient PatientForm = new Patient(passedUserRole);
            PatientForm.Show();
            this.Hide();
        }

        private void linkStaff_Click(object sender, EventArgs e)
        {

        }

        private void btnAppoinment_Click(object sender, EventArgs e)
        {

        }

        private void linkAppoinmentScheduling_Click(object sender, EventArgs e)
        {
            AppointmentScheduling AppointmentSchedulingForm = new AppointmentScheduling(passedUserRole);
            AppointmentSchedulingForm.Show();
            this.Hide();
        }

        private void btnAppoinmentScheduling_Click(object sender, EventArgs e)
        {

            AppointmentScheduling AppointmentSchedulingForm = new AppointmentScheduling(passedUserRole);
            AppointmentSchedulingForm.Show();
            this.Hide();
        }

        private void linkAppointments_Click(object sender, EventArgs e)
        {
            Appoinment AppointmentForm = new Appoinment(passedUserRole);
            AppointmentForm.Show();
            this.Hide();

        }

        private void btnHealthcareResources_Click(object sender, EventArgs e)
        {
            HealthResources HealthResourcesForm = new HealthResources(passedUserRole);
            HealthResourcesForm.Show();
            this.Hide();
        }

        private void linkResources_Click(object sender, EventArgs e)
        {
            HealthResources HealthResourcesForm = new HealthResources(passedUserRole);
            HealthResourcesForm.Show();
            this.Hide();
        }

        private void linkMedication_Click(object sender, EventArgs e)
        {
            cmbDays HealthResourcesForm = new cmbDays(passedUserRole);
            HealthResourcesForm.Show();
            this.Hide();
        }

        private void btnMedicationMgt_Click(object sender, EventArgs e)
        {
            cmbDays HealthResourcesForm = new cmbDays(passedUserRole);
            HealthResourcesForm.Show();
            this.Hide();

        }
    }
}
