using System;
using System.Windows.Forms;
using FormStart;

namespace ZakatCalc
{
    public partial class ucLogin : UserControl
    {
        public ucLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataAccess da = new DataAccess();
            string role = da.LoginOnUserRole(username, password);
            FormLoginReg parentForm = (FormLoginReg)this.FindForm();

            if (role == "admin")
            {
                FormAdmin adminForm = new FormAdmin(username, parentForm);
                adminForm.Show();
                parentForm.Hide();
                ClearFields();
            }
            else if (role == "donor")
            {
                FormDonor donorForm = new FormDonor(username, parentForm);
                donorForm.Show();
                parentForm.Hide();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("If you have lost your password, please contact the System Administrator to have it reset.\n\nEmail: admin@zakatcalc.com", "Password Recovery", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cbShowPass.Checked = false; // Uncheck the box when clearing fields
        }

        // --- NEW: SHOW/HIDE PASSWORD LOGIC ---
        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPass.Checked)
            {
                txtPassword.UseSystemPasswordChar = false; // Show the password
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;  // Hide the password
            }
        }
    }
}