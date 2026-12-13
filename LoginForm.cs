using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace week6_secure
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)

        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            try
            {
                if (DatabaseHelper.VerifyUser(username, password))
                {
                    LogHelper.WriteLog("INFO", "Successful login: " + username);
                    MessageBox.Show("Login successful!");


                    DashboardForm dashboard = new DashboardForm(username);
                    this.Hide();
                    dashboard.ShowDialog();
                    this.Show();

                    txtPassword.Clear();
                    txtUsername.Focus();
                }
                else
                {
                    LogHelper.WriteLog("WARNING", "Failed login attempt: " + username);
                    MessageBox.Show("Invalid username or password.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to log in. Please try again.");
            }


        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm register = new RegistrationForm();
            register.ShowDialog();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
