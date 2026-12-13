namespace week6_secure
{
    partial class DashboardForm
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
            lblWelcome = new Label();
            label1 = new Label();
            btnSaveSetting = new Button();
            btnExportReport = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = SystemColors.ControlText;
            lblWelcome.Location = new Point(337, 36);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(127, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(316, 68);
            label1.Name = "label1";
            label1.Size = new Size(169, 19);
            label1.TabIndex = 1;
            label1.Text = "\tWeek 6 Secure Dashboard";
            label1.Click += label1_Click;
            // 
            // btnSaveSetting
            // 
            btnSaveSetting.Location = new Point(345, 94);
            btnSaveSetting.Name = "btnSaveSetting";
            btnSaveSetting.Size = new Size(110, 23);
            btnSaveSetting.TabIndex = 2;
            btnSaveSetting.Text = "Save Setting";
            btnSaveSetting.UseVisualStyleBackColor = true;
            btnSaveSetting.Click += btnSaveSetting_Click;
            // 
            // btnExportReport
            // 
            btnExportReport.Location = new Point(345, 123);
            btnExportReport.Name = "btnExportReport";
            btnExportReport.Size = new Size(110, 23);
            btnExportReport.TabIndex = 3;
            btnExportReport.Text = "Export Report";
            btnExportReport.UseVisualStyleBackColor = true;
            btnExportReport.Click += btnExportReport_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(345, 152);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 23);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnExportReport);
            Controls.Add(btnSaveSetting);
            Controls.Add(label1);
            Controls.Add(lblWelcome);
            Name = "DashboardForm";
            Text = "DashboardForm";
            Load += DashboardForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label label1;
        private Button btnSaveSetting;
        private Button btnExportReport;
        private Button btnLogout;
    }
}