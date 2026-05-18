using FormStart;
using System;
using System.Data;
using System.Windows.Forms;

namespace ZakatCalc
{
    public partial class ucRegistration : UserControl
    {
        private DataAccess Da { get; set; }

        public ucRegistration()
        {
            InitializeComponent();
            Da = new DataAccess();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text.Trim();
            string contact = txtContact.Text.Trim();

            // Form Validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(contact))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = $"INSERT INTO USERS (username, password, contact_no, role, is_active) VALUES ('{username}', '{password}', '{contact}', 'donor', 1)";

                int rows = Da.ExecuteQuery(sql);

                if (rows > 0)
                {
                    MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Load the login screen after successful registration
                    ((FormLoginReg)this.FindForm()).LoadControl(new ucLogin());
                }
                else
                {
                    MessageBox.Show("Registration failed. Try again.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // This matches the new connection we added in the designer!
        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPass.Checked)
            {
                // Show password
                txtPass.UseSystemPasswordChar = false;
            }
            else
            {
                // Hide password
                txtPass.UseSystemPasswordChar = true;
            }
        }
    }
}