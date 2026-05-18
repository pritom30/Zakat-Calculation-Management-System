using FormStart;
using System;
using System.Data;
using System.Windows.Forms;

namespace ZakatCalc
{
    public partial class ucDonorProfile : UserControl
    {
        private FormLoginReg prevForm;
        private FormDonor container;
        private DataAccess Da { get; set; }
        private string name;

        // Make sure to have a default constructor for the designer
        public ucDonorProfile()
        {
            InitializeComponent();
        }

        public ucDonorProfile(string username, FormLoginReg prevForm, FormDonor container)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.name = username;
            this.prevForm = prevForm;
            this.container = container;
        }

        private void ucDonorProfile_Load(object sender, EventArgs e)
        {
            try
            {
                // Fetch current user details based on the username passed in
                string query = $"SELECT user_id, username, password, contact_no FROM USERS WHERE username = '{name}'";
                DataTable dt = Da.ExecuteQueryTable(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    txtID.Text = row["user_id"].ToString();
                    txtUsername.Text = row["username"].ToString();
                    txtContact.Text = row["contact_no"].ToString();
                    txtPass.Text = row["password"].ToString();
                }
                else
                {
                    MessageBox.Show("No profile data found.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading user data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string password = txtPass.Text.Trim();
            string contact = txtContact.Text.Trim();

            // Form Validation
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(contact))
            {
                MessageBox.Show("Please ensure Password and Contact Number are not empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Notice we only update the password and contact! The username is protected.
                string sql = $"UPDATE USERS SET password = '{password}', contact_no = '{contact}' WHERE username = '{name}'";

                int rows = Da.ExecuteQuery(sql);

                if (rows > 0)
                {
                    MessageBox.Show("Your profile information changed successfully! Please log in again with your new credentials.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Successfully log them out
                    prevForm.Show();
                    container.Hide();
                }
                else
                {
                    MessageBox.Show("Failed to update profile.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating profile: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Show/Hide Password Toggle
        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPass.Checked)
            {
                txtPass.UseSystemPasswordChar = false;
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
            }
        }
    }
}