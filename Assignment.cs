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
    public partial class Assignment : Form
    {
        public Assignment()
        {
            InitializeComponent();
        }

        private void Assignment_Load(object sender, EventArgs e)
        {
            LoadAssignment();
        }

        private void LoadAssignment()
        {
            SqliteConnection conn = new SqliteConnection(@"Data Source=Project-Enigma.db");
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT e.EMP_FNAME||' '||e.EMP_LNAME AS 'Employee Name',p.PROJ_NAME AS 'Project',a.HOURS AS 'Total Hours' FROM Assignment a INNER JOIN Employee e ON (a.EMP_NUM = e.EMP_NUM) INNER JOIN Project p ON (p.PROJ_NO = a.PROJ_NO);";

            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);

            dgvAssignment.DataSource = dt;
            conn.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mn = new MainMenu();
            mn.Show();
        }
    }
}
