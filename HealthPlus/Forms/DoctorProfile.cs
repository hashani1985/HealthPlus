using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HealthPlus.Forms
{
    public partial class DoctorProfile : Form
    {
        private string doctorName;
        private string doctorSpecialty;

        public DoctorProfile()
        {
            InitializeComponent();
        }

        public DoctorProfile(string doctorName, string doctorSpecialty)
        {
            this.doctorName = doctorName;
            this.doctorSpecialty = doctorSpecialty;
        }

        private void DoctorProfile_Load(object sender, EventArgs e)
        {
            lblDoctorName.Text = doctorName;
            lblSpeciality.Text = doctorSpecialty;
        }
    }
}
