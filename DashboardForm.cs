
using System;
using System.IO;
using System.Windows.Forms;

namespace week6_secure
{
    public partial class DashboardForm : Form
    {
        private string loggedInUser;

        public DashboardForm(string username)
        {
            InitializeComponent();

            loggedInUser = username;
            lblWelcome.Text = "Welcome, " + loggedInUser + "! Updated Version";
            lblWelcome.AutoSize = false;
            lblWelcome.Left = 0;
            lblWelcome.Width = this.ClientSize.Width;
            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Text = "Week 6 Secure Dashboard - Version " + Application.ProductVersion;
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnSaveSetting_Click(object sender, EventArgs e)
        {
            try
            {
                string path = FileHelper.SaveSetting("Week 6 Secure App Settings");
                MessageBox.Show("Setting saved successfully!\nLocation:\n" + path);
            }
            catch (UnauthorizedAccessException)
            {
                LogHelper.WriteLog("ERROR", "Failed to save setting for user: " + loggedInUser);
                MessageBox.Show("Access denied. Unable to save the setting.");
            }
            catch (IOException)
            {
                LogHelper.WriteLog("ERROR", "Failed to save setting for user: " + loggedInUser);
                MessageBox.Show("A file error occurred while saving the setting.");
            }
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            try
            {
                string path = CsvHelper.ExportReport(loggedInUser, "Logged In");
                MessageBox.Show("Report exported successfully!\nLocation:\n" + path);
            }
            catch (UnauthorizedAccessException)
            {
                LogHelper.WriteLog("ERROR", "Failed to export report for user: " + loggedInUser);
                MessageBox.Show("Access denied. Unable to export the report.");
            }
            catch (IOException)
            {
                LogHelper.WriteLog("ERROR", "Failed to export report for user: " + loggedInUser);
                MessageBox.Show("A file error occurred while exporting the report.");
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
