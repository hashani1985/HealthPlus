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


    partial class DataSet1
    {
        // Assuming you have a reference to your dataset
        public void CreateDataset()
        {
            DataSet1 dataSet = new DataSet1();

            // Create a DataTable and add it to the dataset
            DataTable dataTable = dataSet.Tables.Add("SampleTable");

            // Add columns to the DataTable
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Name", typeof(string));

            // Add data rows
            dataTable.Rows.Add(1, "John Doe");
            dataTable.Rows.Add(2, "Jane Smith");

        }
    }
}
