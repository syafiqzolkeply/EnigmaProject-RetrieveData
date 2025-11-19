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
    public partial class Salary : Form
    {
        public Salary()
        {
            InitializeComponent();
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mn = new MainMenu();
            mn.ShowDialog();
        }

        private void Salary_Load(object sender, EventArgs e)
        {
            LoadSalary();
        }

        private void LoadSalary()
        {
            SqliteConnection conn = new SqliteConnection(@"Data Source=Project-Enigma.db");
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT e.EMP_FNAME||' '||e.EMP_LNAME AS 'Employee Name'," +
                "ROUND(SUM(a.HOURS*j.CHG_HOUR),2) AS 'Total Salary (£)'" +
                "FROM Assignment a " +
                "INNER JOIN Employee e ON (a.EMP_NUM = e.EMP_NUM) " +
                "INNER JOIN Job j ON (j.JOB_ID = e.JOB_ID)" +
                "GROUP BY e.EMP_NUM ORDER BY SUM(a.HOURS*j.CHG_HOUR) DESC;";

            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);

            dgvSalary.DataSource = dt;
            conn.Close();
        }
    }
}
