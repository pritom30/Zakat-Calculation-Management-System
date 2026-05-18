using System;
using System.Data;
using System.Windows.Forms;
using FormStart; // Allows us to use DataAccess

namespace ZakatCalc
{
    public partial class FormDonor : Form
    {
        private FormLoginReg prevForm;
        private string name;
        private int loggedInUserId; // Crucial for saving calculations and donations to the right person
        private DataAccess da;

        public FormDonor()
        {
            InitializeComponent();
        }

        public FormDonor(string username, FormLoginReg Form1)
        {
            InitializeComponent();
            this.prevForm = Form1;
            this.name = username;
            this.da = new DataAccess();
        }

        // This is your excellent method for swapping screens inside the right panel
        public void LoadControl(UserControl control)
        {
            pnlLoader.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlLoader.Controls.Add(control);
        }

        private void FormDonor_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome\n" + name;

            // 1. Fetch the exact User ID based on the logged-in username
            FetchUserId();

            // 2. Load a default view when they log in (e.g., Profile or Calculator)
            btnProfile.PerformClick();
        }

        private void FetchUserId()
        {
            string sql = $"SELECT user_id FROM USERS WHERE username = '{name}'";
            DataTable dt = da.ExecuteQueryTable(sql);
            if (dt.Rows.Count > 0)
            {
                loggedInUserId = Convert.ToInt32(dt.Rows[0]["user_id"]);
            }
        }

        private void FormDonor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (prevForm != null) prevForm.Close();
        }

        // --- NAVIGATION BUTTONS ---

        private void btnLog_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            if (prevForm != null) prevForm.Show();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            LoadControl(new ucDonorProfile(name, prevForm, this));
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // We pass the loggedInUserId so the calculator knows WHO is saving the calculation
            LoadControl(new ucZakatCalculator(loggedInUserId));
        }

        private void btnDonate_Click(object sender, EventArgs e)
        {
            // This loads the new donation panel!
            LoadControl(new ucDonate(loggedInUserId));
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            // We pass the loggedInUserId so history only shows this user's data
            LoadControl(new ucDonorHistory(loggedInUserId));
        }
    }
}