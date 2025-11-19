namespace EnigmaProject
{
    partial class Job
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvJob = new DataGridView();
            lblTitle = new Label();
            btnMain = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvJob).BeginInit();
            SuspendLayout();
            // 
            // dgvJob
            // 
            dgvJob.AllowUserToAddRows = false;
            dgvJob.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJob.Location = new Point(110, 89);
            dgvJob.MultiSelect = false;
            dgvJob.Name = "dgvJob";
            dgvJob.ReadOnly = true;
            dgvJob.RowHeadersWidth = 62;
            dgvJob.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJob.Size = new Size(584, 225);
            dgvJob.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(301, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(202, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Job Clasification";
            // 
            // btnMain
            // 
            btnMain.Location = new Point(343, 360);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(112, 34);
            btnMain.TabIndex = 2;
            btnMain.Text = "Main Menu";
            btnMain.UseVisualStyleBackColor = true;
            btnMain.Click += btnMain_Click;
            // 
            // Job
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMain);
            Controls.Add(lblTitle);
            Controls.Add(dgvJob);
            Name = "Job";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Job";
            Load += Job_Load;
            ((System.ComponentModel.ISupportInitialize)dgvJob).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvJob;
        private Label lblTitle;
        private Button btnMain;
    }
}
