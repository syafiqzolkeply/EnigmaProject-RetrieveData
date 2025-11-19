namespace EnigmaProject
{
    partial class Salary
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
            dgvSalary = new DataGridView();
            btnMain = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSalary).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(245, 40);
            label1.Name = "label1";
            label1.Size = new Size(364, 45);
            label1.TabIndex = 0;
            label1.Text = "Employees Total Salary";
            // 
            // dgvSalary
            // 
            dgvSalary.AllowUserToAddRows = false;
            dgvSalary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalary.Location = new Point(113, 113);
            dgvSalary.MultiSelect = false;
            dgvSalary.Name = "dgvSalary";
            dgvSalary.ReadOnly = true;
            dgvSalary.RowHeadersWidth = 62;
            dgvSalary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalary.Size = new Size(587, 225);
            dgvSalary.TabIndex = 1;
            // 
            // btnMain
            // 
            btnMain.Location = new Point(365, 365);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(112, 34);
            btnMain.TabIndex = 2;
            btnMain.Text = "Main Menu";
            btnMain.UseVisualStyleBackColor = true;
            btnMain.Click += btnMain_Click;
            // 
            // Salary
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMain);
            Controls.Add(dgvSalary);
            Controls.Add(label1);
            Name = "Salary";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Salary";
            Load += Salary_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSalary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvSalary;
        private Button btnMain;
    }
}