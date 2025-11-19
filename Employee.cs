using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnigmaProject
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            LoadEmployee();
        }

        private void LoadEmployee()
        {
            SqliteConnection conn = new SqliteConnection(@"Data Source=Project-Enigma.db");
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT e.EMP_FNAME||' '||e.EMP_LNAME AS 'Name', e.EMP_EMAIL AS 'Email', e.EMP_TELNO AS 'Phone. No', j.JOB_CLASS AS 'Position' FROM Employee e INNER JOIN Job j ON (j.JOB_ID = e.JOB_ID);";

            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);

            dgvEmployee.DataSource = dt;
            conn.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mn = new MainMenu();
            mn.ShowDialog();
        }
    }
}
