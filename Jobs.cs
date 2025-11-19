using Microsoft.Data.Sqlite;
using System.Data;
namespace EnigmaProject
{
    public partial class Job : Form
    {
        public Job()
        {
            InitializeComponent();
        }

        private void Job_Load(object sender, EventArgs e)
        {
            LoadJob();
        }

        private void LoadJob()
        {
            SqliteConnection conn = new SqliteConnection(@"Data Source=Project-Enigma.db");
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Job;";

            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);

            dgvJob.DataSource = dt;
            conn.Close();
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu mn = new MainMenu();
            mn.ShowDialog();
        }
    }
}
