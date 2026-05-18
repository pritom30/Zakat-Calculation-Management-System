using System;
using System.Data;
using System.Windows.Forms;
using FormStart;

namespace ZakatCalc
{
    public partial class ucDonate : UserControl
    {
        private int userId;
        private DataAccess da;

        private DataTable splitTable;
        private decimal currentTotalPercentage = 0;

        public ucDonate()
        {
            InitializeComponent();
        }

        public ucDonate(int loggedInUserId)
        {
            InitializeComponent();
            this.userId = loggedInUserId;
            this.da = new DataAccess();
        }

        private void ucDonate_Load(object sender, EventArgs e)
        {
            LoadOrganizations();

            if (cmbPaymentMethod.Items.Count > 0)
            {
                cmbPaymentMethod.SelectedIndex = 0;
            }

            splitTable = new DataTable();
            splitTable.Columns.Add("org_id", typeof(int));
            splitTable.Columns.Add("Organization Name", typeof(string));
            splitTable.Columns.Add("Percentage (%)", typeof(decimal));
            splitTable.Columns.Add("Calculated Amount", typeof(decimal));

            dgvSplits.DataSource = splitTable;
            dgvSplits.Columns["org_id"].Visible = false;
        }

        private void LoadOrganizations()
        {
            string sql = @"
                SELECT org_id, name
                FROM ORGANIZATIONS
                WHERE is_active = 1 AND is_verified = 1";

            DataTable dt = da.ExecuteQueryTable(sql);

            cmbOrganizations.DataSource = dt;
            cmbOrganizations.DisplayMember = "name";
            cmbOrganizations.ValueMember = "org_id";
        }

        private void cmbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            string method = cmbPaymentMethod.Text;

            if (method == "bKash")
            {
                lblInstruction.Text = "Please bKash your donation to Merchant Number: 01711-XXXXXX";
                lblTrxID.Text = "bKash TrxID:";
            }
            else if (method == "Nagad")
            {
                lblInstruction.Text = "Please Nagad your donation to Merchant Number: 01611-XXXXXX";
                lblTrxID.Text = "Nagad TrxID:";
            }
            else if (method == "Rocket")
            {
                lblInstruction.Text = "Please Rocket your donation to Merchant Number: 01911-XXXXXX-X";
                lblTrxID.Text = "Rocket TrxID:";
            }
            else
            {
                lblInstruction.Text = "Transfer to Dutch-Bangla Bank A/C: 105.110.XXXXX";
                lblTrxID.Text = "Deposit Ref No:";
            }
        }

        private void btnAddSplit_Click(object sender, EventArgs e)
        {
            if (cmbOrganizations.SelectedValue == null)
            {
                MessageBox.Show("Please select an organization.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal totalAmount) || totalAmount <= 0)
            {
                MessageBox.Show("Please enter a valid Total Donation Amount first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPercent.Text, out decimal percent) || percent <= 0)
            {
                MessageBox.Show("Please enter a valid Percentage greater than 0.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentTotalPercentage + percent > 100)
            {
                MessageBox.Show(
                    $"You cannot exceed 100%. You only have {100 - currentTotalPercentage}% left to allocate.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal calculatedAmount = totalAmount * (percent / 100m);

            splitTable.Rows.Add(
                cmbOrganizations.SelectedValue,
                cmbOrganizations.Text,
                percent,
                calculatedAmount
            );

            currentTotalPercentage += percent;
            UpdatePercentageLabel();
            txtPercent.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            splitTable.Clear();
            currentTotalPercentage = 0;
            UpdatePercentageLabel();
        }

        private void UpdatePercentageLabel()
        {
            lblTotalPercent.Text = $"Total Allocated: {currentTotalPercentage}%";

            lblTotalPercent.ForeColor =
                currentTotalPercentage == 100
                ? System.Drawing.Color.ForestGreen
                : System.Drawing.Color.DarkRed;
        }

        private void btnSubmitDonation_Click(object sender, EventArgs e)
        {
            if (currentTotalPercentage != 100)
            {
                MessageBox.Show(
                    "Please allocate exactly 100% of your donation before submitting.",
                    "Incomplete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal totalAmount) || totalAmount <= 0)
            {
                MessageBox.Show("Please enter a valid donation amount.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string senderNo = txtSenderNo.Text.Trim();
            string trxId = txtTrxID.Text.Trim();
            string method = cmbPaymentMethod.Text;

            if (string.IsNullOrEmpty(senderNo) || string.IsNullOrEmpty(trxId))
            {
                MessageBox.Show(
                    "Please enter your Sender Account Number and the Transaction ID.",
                    "Missing Payment Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                string insertMainSql = $@"
                    INSERT INTO DONATIONS
                    (
                        user_id,
                        amount,
                        payment_method,
                        payment_status,
                        donated_at,
                        sender_number,
                        trx_id
                    )
                    VALUES
                    (
                        {userId},
                        {totalAmount},
                        '{method}',
                        'Pending',
                        GETDATE(),
                        '{senderNo}',
                        '{trxId}'
                    );

                    SELECT SCOPE_IDENTITY() AS NewID;";

                DataTable dt = da.ExecuteQueryTable(insertMainSql);

                int newDonationId = Convert.ToInt32(dt.Rows[0]["NewID"]);

                foreach (DataRow row in splitTable.Rows)
                {
                    int orgId = Convert.ToInt32(row["org_id"]);
                    decimal percent = Convert.ToDecimal(row["Percentage (%)"]);

                    string insertSplitSql = $@"
                        INSERT INTO DONATION_SPLITS
                        (
                            donation_id,
                            org_id,
                            percentage
                        )
                        VALUES
                        (
                            {newDonationId},
                            {orgId},
                            {percent}
                        );";

                    da.ExecuteQuery(insertSplitSql);
                }

                MessageBox.Show(
                    "Jazakallah Khair! Your donation has been recorded and is currently Pending Verification by our Admins.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtAmount.Clear();
                txtSenderNo.Clear();
                txtTrxID.Clear();
                btnClear.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred saving your donation:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}