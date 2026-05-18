using System;
using System.Data;
using System.Windows.Forms;
using FormStart;

namespace ZakatCalc
{
    public partial class FormAdmin : Form
    {
        private FormLoginReg prevForm;
        private string name;
        private DataAccess da;

        private string selectedUserId = "";
        private string selectedOrgId = "";
        private string selectedDonationId = ""; // NEW: Track selected donation

        public FormAdmin(string username, FormLoginReg form1)
        {
            InitializeComponent();
            this.prevForm = form1;
            this.name = username;
            this.da = new DataAccess();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome Admin\n" + name;
            btnManageOrgs.PerformClick();
        }

        private void FormAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (prevForm != null) prevForm.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (prevForm != null) prevForm.Show();
        }

        // --- NAVIGATION BUTTONS ---
        private void btnManageOrgs_Click(object sender, EventArgs e)
        {
            lblDashboardTitle.Text = "Registered Organizations";
            pnlUserCrud.Visible = false;
            pnlOrgCrud.Visible = true;
            btnVerifyPayment.Visible = false; // Hide verify button
            txtSearch.Clear();
            LoadOrganizations();
            ClearOrgFields();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            lblDashboardTitle.Text = "System Users";
            pnlOrgCrud.Visible = false;
            pnlUserCrud.Visible = true;
            btnVerifyPayment.Visible = false; // Hide verify button
            txtSearch.Clear();
            LoadUsers();
            ClearUserFields();
        }

        private void btnViewDonations_Click(object sender, EventArgs e)
        {
            lblDashboardTitle.Text = "Donation History";
            pnlUserCrud.Visible = false;
            pnlOrgCrud.Visible = false;
            btnVerifyPayment.Visible = true;  // SHOW VERIFY BUTTON!
            btnVerifyPayment.Enabled = false; // Disabled until they click a pending row
            txtSearch.Clear();
            LoadDonations();
        }

        // --- LIVE SEARCH EVENT ---
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (lblDashboardTitle.Text == "System Users") LoadUsers();
            else if (lblDashboardTitle.Text == "Registered Organizations") LoadOrganizations();
            else if (lblDashboardTitle.Text == "Donation History") LoadDonations();
        }

        // --- DATABASE FETCHING ---
        private void LoadOrganizations()
        {
            string search = txtSearch.Text.Trim();
            string sql = $"SELECT org_id, name, category, contact_phone, is_active, is_verified FROM ORGANIZATIONS WHERE name LIKE '%{search}%'";
            dgvAdminView.DataSource = da.ExecuteQueryTable(sql);
        }

        private void LoadUsers()
        {
            string search = txtSearch.Text.Trim();
            string sql = $"SELECT user_id, username, password, contact_no, role FROM USERS WHERE username LIKE '%{search}%'";
            dgvAdminView.DataSource = da.ExecuteQueryTable(sql);
        }

        private void LoadDonations()
        {
            string search = txtSearch.Text.Trim();
            string sql = $@"
                SELECT 
                    d.donation_id AS [Donation ID], 
                    u.username AS [Donor Name], 
                    d.total_amount AS [Amount], 
                    d.payment_method AS [Method], 
                    d.sender_number AS [Sender A/C],
                    d.trx_id AS [TrxID],
                    d.payment_status AS [Status], 
                    d.donated_at AS [Date]
                FROM DONATIONS d 
                INNER JOIN USERS u ON d.user_id = u.user_id
                WHERE u.username LIKE '%{search}%' 
                   OR d.trx_id LIKE '%{search}%' 
                   OR d.sender_number LIKE '%{search}%'
                ORDER BY d.donated_at DESC";

            dgvAdminView.DataSource = da.ExecuteQueryTable(sql);
            btnVerifyPayment.Enabled = false; // Reset button state
        }

        // --- GRID CLICK ROUTING ---
        private void dgvAdminView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAdminView.Rows[e.RowIndex];

                if (pnlUserCrud.Visible)
                {
                    selectedUserId = row.Cells["user_id"].Value.ToString();
                    txtUName.Text = row.Cells["username"].Value.ToString();
                    txtUPass.Text = row.Cells["password"].Value.ToString();
                    txtUContact.Text = row.Cells["contact_no"].Value.ToString();
                    cmbURole.Text = row.Cells["role"].Value.ToString();
                }
                else if (pnlOrgCrud.Visible)
                {
                    selectedOrgId = row.Cells["org_id"].Value.ToString();
                    txtOName.Text = row.Cells["name"].Value.ToString();
                    txtOCat.Text = row.Cells["category"].Value.ToString();
                    txtOPhone.Text = row.Cells["contact_phone"].Value.ToString();
                    chkOActive.Checked = Convert.ToBoolean(row.Cells["is_active"].Value);
                    chkOVerified.Checked = Convert.ToBoolean(row.Cells["is_verified"].Value);
                }
                else if (lblDashboardTitle.Text == "Donation History")
                {
                    // NEW: Check if the clicked donation is 'Pending'
                    selectedDonationId = row.Cells["Donation ID"].Value.ToString();
                    string status = row.Cells["Status"].Value.ToString();

                    // Only enable the button if it's currently Pending
                    if (status == "Pending")
                    {
                        btnVerifyPayment.Enabled = true;
                    }
                    else
                    {
                        btnVerifyPayment.Enabled = false;
                    }
                }
            }
        }

        // --- NEW: VERIFY PAYMENT ACTION ---
        private void btnVerifyPayment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedDonationId)) return;

            if (MessageBox.Show("Are you sure you want to verify this payment and mark it as Completed?", "Confirm Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Update the status in the database
                    string sql = $"UPDATE DONATIONS SET payment_status = 'Completed' WHERE donation_id = {selectedDonationId}";
                    da.ExecuteQuery(sql);

                    MessageBox.Show("Payment successfully verified!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the grid to show the new 'Completed' status
                    LoadDonations();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error verifying payment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- ORG CRUD OPERATIONS ---
        private void btnAddOrg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOName.Text)) { MessageBox.Show("Organization Name is required."); return; }
            int active = chkOActive.Checked ? 1 : 0;
            int verified = chkOVerified.Checked ? 1 : 0;
            string sql = $"INSERT INTO ORGANIZATIONS (name, category, contact_phone, is_active, is_verified) VALUES ('{txtOName.Text}', '{txtOCat.Text}', '{txtOPhone.Text}', {active}, {verified})";
            da.ExecuteQuery(sql); ClearOrgFields(); LoadOrganizations();
        }

        private void btnUpdateOrg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedOrgId)) return;
            int active = chkOActive.Checked ? 1 : 0;
            int verified = chkOVerified.Checked ? 1 : 0;
            string sql = $"UPDATE ORGANIZATIONS SET name = '{txtOName.Text}', category = '{txtOCat.Text}', contact_phone = '{txtOPhone.Text}', is_active = {active}, is_verified = {verified} WHERE org_id = {selectedOrgId}";
            da.ExecuteQuery(sql); ClearOrgFields(); LoadOrganizations();
        }

        private void btnDeleteOrg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedOrgId)) return;
            if (MessageBox.Show("Delete this organization?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string sql = $"DELETE FROM ORGANIZATIONS WHERE org_id = {selectedOrgId}";
                da.ExecuteQuery(sql); ClearOrgFields(); LoadOrganizations();
            }
        }

        private void btnClearOrg_Click(object sender, EventArgs e) { ClearOrgFields(); }

        private void ClearOrgFields()
        {
            selectedOrgId = ""; txtOName.Clear(); txtOCat.Clear(); txtOPhone.Clear();
            chkOActive.Checked = true; chkOVerified.Checked = false;
        }

        // --- USER CRUD OPERATIONS ---
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string sql = $"INSERT INTO USERS (username, password, contact_no, role, is_active) VALUES ('{txtUName.Text}', '{txtUPass.Text}', '{txtUContact.Text}', '{cmbURole.Text}', 1)";
            da.ExecuteQuery(sql); ClearUserFields(); LoadUsers();
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedUserId)) return;
            string sql = $"UPDATE USERS SET username = '{txtUName.Text}', password = '{txtUPass.Text}', contact_no = '{txtUContact.Text}', role = '{cmbURole.Text}' WHERE user_id = {selectedUserId}";
            da.ExecuteQuery(sql); ClearUserFields(); LoadUsers();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedUserId)) return;
            string sql = $"DELETE FROM USERS WHERE user_id = {selectedUserId}";
            da.ExecuteQuery(sql); ClearUserFields(); LoadUsers();
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearUserFields(); }

        private void ClearUserFields()
        {
            selectedUserId = ""; txtUName.Clear(); txtUPass.Clear(); txtUContact.Clear(); cmbURole.SelectedIndex = -1;
        }
    }
}