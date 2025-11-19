namespace EnigmaProject
{
    partial class Assignment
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
            lblLabel = new Label();
            dgvAssignment = new DataGridView();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAssignment).BeginInit();
            SuspendLayout();
            // 
            // lblLabel
            // 
            lblLabel.AutoSize = true;
            lblLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLabel.Location = new Point(232, 34);
            lblLabel.Name = "lblLabel";
            lblLabel.Size = new Size(373, 38);
            lblLabel.TabIndex = 0;
            lblLabel.Text = "List of Project Assignments";
            // 
            // dgvAssignment
            // 
            dgvAssignment.AllowUserToAddRows = false;
            dgvAssignment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssignment.Location = new Point(105, 106);
            dgvAssignment.MultiSelect = false;
            dgvAssignment.Name = "dgvAssignment";
            dgvAssignment.ReadOnly = true;
            dgvAssignment.RowHeadersWidth = 62;
            dgvAssignment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssignment.Size = new Size(569, 225);
            dgvAssignment.TabIndex = 1;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(337, 358);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 2;
            btnBack.Text = "Main Menu";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // Assignment
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(dgvAssignment);
            Controls.Add(lblLabel);
            Name = "Assignment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Assignment";
            Load += Assignment_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAssignment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLabel;
        private DataGridView dgvAssignment;
        private Button btnBack;
    }
}