namespace ZakatCalc
{
    partial class FormAdmin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnViewDonations = new System.Windows.Forms.Button();
            this.btnManageOrgs = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.dgvAdminView = new System.Windows.Forms.DataGridView();
            this.lblDashboardTitle = new System.Windows.Forms.Label();

            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();

            // NEW: Verify Payment Button
            this.btnVerifyPayment = new System.Windows.Forms.Button();

            this.pnlUserCrud = new System.Windows.Forms.Panel();
            this.lblUName = new System.Windows.Forms.Label();
            this.txtUName = new System.Windows.Forms.TextBox();
            this.lblUPass = new System.Windows.Forms.Label();
            this.txtUPass = new System.Windows.Forms.TextBox();
            this.lblUContact = new System.Windows.Forms.Label();
            this.txtUContact = new System.Windows.Forms.TextBox();
            this.lblURole = new System.Windows.Forms.Label();
            this.cmbURole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.pnlOrgCrud = new System.Windows.Forms.Panel();
            this.lblOName = new System.Windows.Forms.Label();
            this.txtOName = new System.Windows.Forms.TextBox();
            this.lblOCat = new System.Windows.Forms.Label();
            this.txtOCat = new System.Windows.Forms.TextBox();
            this.lblOPhone = new System.Windows.Forms.Label();
            this.txtOPhone = new System.Windows.Forms.TextBox();
            this.chkOVerified = new System.Windows.Forms.CheckBox();
            this.chkOActive = new System.Windows.Forms.CheckBox();
            this.btnAddOrg = new System.Windows.Forms.Button();
            this.btnUpdateOrg = new System.Windows.Forms.Button();
            this.btnDeleteOrg = new System.Windows.Forms.Button();
            this.btnClearOrg = new System.Windows.Forms.Button();

            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminView)).BeginInit();
            this.pnlUserCrud.SuspendLayout();
            this.pnlOrgCrud.SuspendLayout();
            this.SuspendLayout();

            // panelMenu
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.panelMenu.Controls.Add(this.btnLogout);
            this.panelMenu.Controls.Add(this.btnManageUsers);
            this.panelMenu.Controls.Add(this.btnViewDonations);
            this.panelMenu.Controls.Add(this.btnManageOrgs);
            this.panelMenu.Controls.Add(this.lblWelcome);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 500);

            // Buttons
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 450);
            this.btnLogout.Size = new System.Drawing.Size(200, 50);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.btnManageUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.ForeColor = System.Drawing.Color.White;
            this.btnManageUsers.Location = new System.Drawing.Point(0, 180);
            this.btnManageUsers.Size = new System.Drawing.Size(200, 50);
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);

            this.btnViewDonations.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnViewDonations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDonations.ForeColor = System.Drawing.Color.White;
            this.btnViewDonations.Location = new System.Drawing.Point(0, 130);
            this.btnViewDonations.Size = new System.Drawing.Size(200, 50);
            this.btnViewDonations.Text = "View Donations";
            this.btnViewDonations.Click += new System.EventHandler(this.btnViewDonations_Click);

            this.btnManageOrgs.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnManageOrgs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageOrgs.ForeColor = System.Drawing.Color.White;
            this.btnManageOrgs.Location = new System.Drawing.Point(0, 80);
            this.btnManageOrgs.Size = new System.Drawing.Size(200, 50);
            this.btnManageOrgs.Text = "Manage Organizations";
            this.btnManageOrgs.Click += new System.EventHandler(this.btnManageOrgs_Click);

            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Size = new System.Drawing.Size(200, 80);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // dgvAdminView
            this.dgvAdminView.AllowUserToAddRows = false;
            this.dgvAdminView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminView.Location = new System.Drawing.Point(220, 60);
            this.dgvAdminView.ReadOnly = true;
            this.dgvAdminView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminView.Size = new System.Drawing.Size(550, 270);
            this.dgvAdminView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAdminView_CellClick);

            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.Location = new System.Drawing.Point(215, 18);
            this.lblDashboardTitle.Text = "System Overview";

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(540, 25);
            this.lblSearch.Text = "Search:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(600, 22);
            this.txtSearch.Size = new System.Drawing.Size(170, 25);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // --- NEW: btnVerifyPayment ---
            this.btnVerifyPayment.BackColor = System.Drawing.Color.ForestGreen;
            this.btnVerifyPayment.ForeColor = System.Drawing.Color.White;
            this.btnVerifyPayment.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnVerifyPayment.Location = new System.Drawing.Point(220, 340);
            this.btnVerifyPayment.Size = new System.Drawing.Size(250, 40);
            this.btnVerifyPayment.Text = "MARK PAYMENT VERIFIED";
            this.btnVerifyPayment.UseVisualStyleBackColor = false;
            this.btnVerifyPayment.Visible = false; // Hidden by default!
            this.btnVerifyPayment.Click += new System.EventHandler(this.btnVerifyPayment_Click);

            // --- USER CRUD PANEL ---
            this.pnlUserCrud.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlUserCrud.Controls.Add(this.btnClear);
            this.pnlUserCrud.Controls.Add(this.btnDeleteUser);
            this.pnlUserCrud.Controls.Add(this.btnUpdateUser);
            this.pnlUserCrud.Controls.Add(this.btnAddUser);
            this.pnlUserCrud.Controls.Add(this.cmbURole);
            this.pnlUserCrud.Controls.Add(this.lblURole);
            this.pnlUserCrud.Controls.Add(this.txtUContact);
            this.pnlUserCrud.Controls.Add(this.lblUContact);
            this.pnlUserCrud.Controls.Add(this.txtUPass);
            this.pnlUserCrud.Controls.Add(this.lblUPass);
            this.pnlUserCrud.Controls.Add(this.txtUName);
            this.pnlUserCrud.Controls.Add(this.lblUName);
            this.pnlUserCrud.Location = new System.Drawing.Point(220, 340);
            this.pnlUserCrud.Size = new System.Drawing.Size(550, 140);
            this.pnlUserCrud.Visible = false;

            this.lblUName.Location = new System.Drawing.Point(10, 15); this.lblUName.Text = "Username:";
            this.txtUName.Location = new System.Drawing.Point(80, 12); this.txtUName.Size = new System.Drawing.Size(120, 20);
            this.lblUPass.Location = new System.Drawing.Point(220, 15); this.lblUPass.Text = "Password:";
            this.txtUPass.Location = new System.Drawing.Point(280, 12); this.txtUPass.Size = new System.Drawing.Size(100, 20);
            this.lblUContact.Location = new System.Drawing.Point(10, 55); this.lblUContact.Text = "Contact:";
            this.txtUContact.Location = new System.Drawing.Point(80, 52); this.txtUContact.Size = new System.Drawing.Size(120, 20);
            this.lblURole.Location = new System.Drawing.Point(220, 55); this.lblURole.Text = "Role:";
            this.cmbURole.Location = new System.Drawing.Point(280, 52); this.cmbURole.Size = new System.Drawing.Size(100, 20);
            this.cmbURole.Items.AddRange(new object[] { "admin", "donor" });
            this.cmbURole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnAddUser.Location = new System.Drawing.Point(10, 100); this.btnAddUser.Size = new System.Drawing.Size(80, 30); this.btnAddUser.Text = "Add User"; this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            this.btnUpdateUser.Location = new System.Drawing.Point(100, 100); this.btnUpdateUser.Size = new System.Drawing.Size(80, 30); this.btnUpdateUser.Text = "Update User"; this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
            this.btnDeleteUser.Location = new System.Drawing.Point(190, 100); this.btnDeleteUser.Size = new System.Drawing.Size(80, 30); this.btnDeleteUser.Text = "Delete User"; this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            this.btnClear.Location = new System.Drawing.Point(280, 100); this.btnClear.Size = new System.Drawing.Size(80, 30); this.btnClear.Text = "Clear"; this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // --- ORG CRUD PANEL ---
            this.pnlOrgCrud.BackColor = System.Drawing.Color.MintCream;
            this.pnlOrgCrud.Controls.Add(this.btnClearOrg);
            this.pnlOrgCrud.Controls.Add(this.btnDeleteOrg);
            this.pnlOrgCrud.Controls.Add(this.btnUpdateOrg);
            this.pnlOrgCrud.Controls.Add(this.btnAddOrg);
            this.pnlOrgCrud.Controls.Add(this.chkOActive);
            this.pnlOrgCrud.Controls.Add(this.chkOVerified);
            this.pnlOrgCrud.Controls.Add(this.txtOPhone);
            this.pnlOrgCrud.Controls.Add(this.lblOPhone);
            this.pnlOrgCrud.Controls.Add(this.txtOCat);
            this.pnlOrgCrud.Controls.Add(this.lblOCat);
            this.pnlOrgCrud.Controls.Add(this.txtOName);
            this.pnlOrgCrud.Controls.Add(this.lblOName);
            this.pnlOrgCrud.Location = new System.Drawing.Point(220, 340);
            this.pnlOrgCrud.Size = new System.Drawing.Size(550, 140);
            this.pnlOrgCrud.Visible = false;

            this.lblOName.Location = new System.Drawing.Point(10, 15); this.lblOName.Text = "Org Name:";
            this.txtOName.Location = new System.Drawing.Point(80, 12); this.txtOName.Size = new System.Drawing.Size(120, 20);
            this.lblOCat.Location = new System.Drawing.Point(220, 15); this.lblOCat.Text = "Category:";
            this.txtOCat.Location = new System.Drawing.Point(280, 12); this.txtOCat.Size = new System.Drawing.Size(100, 20);
            this.lblOPhone.Location = new System.Drawing.Point(10, 55); this.lblOPhone.Text = "Phone:";
            this.txtOPhone.Location = new System.Drawing.Point(80, 52); this.txtOPhone.Size = new System.Drawing.Size(120, 20);
            this.chkOVerified.AutoSize = true; this.chkOVerified.Location = new System.Drawing.Point(220, 54); this.chkOVerified.Text = "Verified Charity";
            this.chkOActive.AutoSize = true; this.chkOActive.Location = new System.Drawing.Point(320, 54); this.chkOActive.Text = "Active";

            this.btnAddOrg.Location = new System.Drawing.Point(10, 100); this.btnAddOrg.Size = new System.Drawing.Size(80, 30); this.btnAddOrg.Text = "Add Org"; this.btnAddOrg.Click += new System.EventHandler(this.btnAddOrg_Click);
            this.btnUpdateOrg.Location = new System.Drawing.Point(100, 100); this.btnUpdateOrg.Size = new System.Drawing.Size(80, 30); this.btnUpdateOrg.Text = "Update Org"; this.btnUpdateOrg.Click += new System.EventHandler(this.btnUpdateOrg_Click);
            this.btnDeleteOrg.Location = new System.Drawing.Point(190, 100); this.btnDeleteOrg.Size = new System.Drawing.Size(80, 30); this.btnDeleteOrg.Text = "Delete Org"; this.btnDeleteOrg.Click += new System.EventHandler(this.btnDeleteOrg_Click);
            this.btnClearOrg.Location = new System.Drawing.Point(280, 100); this.btnClearOrg.Size = new System.Drawing.Size(80, 30); this.btnClearOrg.Text = "Clear"; this.btnClearOrg.Click += new System.EventHandler(this.btnClearOrg_Click);

            // FormAdmin
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.btnVerifyPayment);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.pnlOrgCrud);
            this.Controls.Add(this.pnlUserCrud);
            this.Controls.Add(this.lblDashboardTitle);
            this.Controls.Add(this.dgvAdminView);
            this.Controls.Add(this.panelMenu);
            this.Name = "FormAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormAdmin_FormClosing);
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminView)).EndInit();
            this.pnlUserCrud.ResumeLayout(false);
            this.pnlUserCrud.PerformLayout();
            this.pnlOrgCrud.ResumeLayout(false);
            this.pnlOrgCrud.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnManageOrgs;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnViewDonations;
        private System.Windows.Forms.DataGridView dgvAdminView;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;

        // NEW Button
        private System.Windows.Forms.Button btnVerifyPayment;

        private System.Windows.Forms.Panel pnlUserCrud;
        private System.Windows.Forms.Label lblUName;
        private System.Windows.Forms.TextBox txtUName;
        private System.Windows.Forms.Label lblUPass;
        private System.Windows.Forms.TextBox txtUPass;
        private System.Windows.Forms.Label lblUContact;
        private System.Windows.Forms.TextBox txtUContact;
        private System.Windows.Forms.Label lblURole;
        private System.Windows.Forms.ComboBox cmbURole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.Panel pnlOrgCrud;
        private System.Windows.Forms.Label lblOName;
        private System.Windows.Forms.TextBox txtOName;
        private System.Windows.Forms.Label lblOCat;
        private System.Windows.Forms.TextBox txtOCat;
        private System.Windows.Forms.Label lblOPhone;
        private System.Windows.Forms.TextBox txtOPhone;
        private System.Windows.Forms.CheckBox chkOVerified;
        private System.Windows.Forms.CheckBox chkOActive;
        private System.Windows.Forms.Button btnAddOrg;
        private System.Windows.Forms.Button btnUpdateOrg;
        private System.Windows.Forms.Button btnDeleteOrg;
        private System.Windows.Forms.Button btnClearOrg;
    }
}