namespace EnigmaProject
{
    partial class MainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnViewJob = new Button();
            btnViewAssignment = new Button();
            btnViewSalary = new Button();
            btnEmployee = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(328, 48);
            label1.Name = "label1";
            label1.Size = new Size(168, 38);
            label1.TabIndex = 0;
            label1.Text = "Main Menu";
            // 
            // btnViewJob
            // 
            btnViewJob.Location = new Point(24, 156);
            btnViewJob.Name = "btnViewJob";
            btnViewJob.Size = new Size(112, 34);
            btnViewJob.TabIndex = 1;
            btnViewJob.Text = "View Job";
            btnViewJob.UseVisualStyleBackColor = true;
            btnViewJob.Click += btnViewJob_Click;
            // 
            // btnViewAssignment
            // 
            btnViewAssignment.Location = new Point(383, 154);
            btnViewAssignment.Name = "btnViewAssignment";
            btnViewAssignment.Size = new Size(186, 37);
            btnViewAssignment.TabIndex = 2;
            btnViewAssignment.Text = "View Assignment";
            btnViewAssignment.UseVisualStyleBackColor = true;
            btnViewAssignment.Click += btnViewAssignment_Click;
            // 
            // btnViewSalary
            // 
            btnViewSalary.Location = new Point(616, 155);
            btnViewSalary.Name = "btnViewSalary";
            btnViewSalary.Size = new Size(172, 34);
            btnViewSalary.TabIndex = 3;
            btnViewSalary.Text = "View Salary";
            btnViewSalary.UseVisualStyleBackColor = true;
            btnViewSalary.Click += btnViewSalary_Click;
            // 
            // btnEmployee
            // 
            btnEmployee.Location = new Point(192, 156);
            btnEmployee.Name = "btnEmployee";
            btnEmployee.Size = new Size(149, 34);
            btnEmployee.TabIndex = 4;
            btnEmployee.Text = "View Employee";
            btnEmployee.UseVisualStyleBackColor = true;
            btnEmployee.Click += btnEmployee_Click;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 286);
            Controls.Add(btnEmployee);
            Controls.Add(btnViewSalary);
            Controls.Add(btnViewAssignment);
            Controls.Add(btnViewJob);
            Controls.Add(label1);
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Project Enigma";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnViewJob;
        private Button btnViewAssignment;
        private Button btnViewSalary;
        private Button btnEmployee;
    }
}