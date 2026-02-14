using HealthPlus.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HealthPlus
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Application.Run(new Form1());

            //Application.Run(new Dashboard());
            //Application.Run(new Doctor());

            //Application.Run(new Patient());
            //Application.Run(new SignUp());
            //Application.Run(new Login());
            //Application.Run(new Rooms());
            //Application.Run(new AppointmentScheduling());
            //Application.Run(new Appoinment());
            //Application.Run(new HealthResources("Admin"));
            Application.Run(new cmbDays("Admin"));
        }
    }
}
