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
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void btnViewAssignment_Click(object sender, EventArgs e)
        {
            this.Hide();
            Assignment asg = new Assignment();
            asg.ShowDialog();
        }

        private void btnViewSalary_Click(object sender, EventArgs e)
        {
            this.Hide();
            Salary sal = new Salary();
            sal.ShowDialog();
        }

        private void btnViewJob_Click(object sender, EventArgs e)
        {
            this.Hide();
            Job job = new Job();
            job.ShowDialog();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            this.Hide();
            Employee employee = new Employee();
            employee.ShowDialog();
        }
    }
}
