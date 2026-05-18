namespace ZakatCalc
{
    partial class ucDonate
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();

            // NEW: MFS Payment Panel Elements
            this.pnlPaymentDetails = new System.Windows.Forms.Panel();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.lblSender = new System.Windows.Forms.Label();
            this.txtSenderNo = new System.Windows.Forms.TextBox();
            this.lblTrxID = new System.Windows.Forms.Label();
            this.txtTrxID = new System.Windows.Forms.TextBox();

            // Split Controls
            this.grpSplit = new System.Windows.Forms.GroupBox();
            this.lblOrg = new System.Windows.Forms.Label();
            this.cmbOrganizations = new System.Windows.Forms.ComboBox();
            this.lblPercent = new System.Windows.Forms.Label();
            this.txtPercent = new System.Windows.Forms.TextBox();
            this.btnAddSplit = new System.Windows.Forms.Button();

            // Grid and Submission
            this.dgvSplits = new System.Windows.Forms.DataGridView();
            this.lblTotalPercent = new System.Windows.Forms.Label();
            this.btnSubmitDonation = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.pnlPaymentDetails.SuspendLayout();
            this.grpSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSplits)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(262, 30);
            this.lblTitle.Text = "Make a Split Donation";

            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAmount.Location = new System.Drawing.Point(30, 60);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Text = "Total Donation Amount (BDT):";

            // txtAmount
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtAmount.Location = new System.Drawing.Point(34, 85);
            this.txtAmount.Size = new System.Drawing.Size(200, 29);

            // lblMethod
            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMethod.Location = new System.Drawing.Point(250, 60);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Text = "Payment Method:";

            // cmbPaymentMethod
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbPaymentMethod.Items.AddRange(new object[] { "bKash", "Rocket", "Nagad", "Bank Account" });
            this.cmbPaymentMethod.Location = new System.Drawing.Point(254, 85);
            this.cmbPaymentMethod.Size = new System.Drawing.Size(200, 29);
            this.cmbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cmbPaymentMethod_SelectedIndexChanged);

            // --- NEW: PAYMENT DETAILS PANEL ---
            this.pnlPaymentDetails.BackColor = System.Drawing.Color.MintCream;
            this.pnlPaymentDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPaymentDetails.Controls.Add(this.lblInstruction);
            this.pnlPaymentDetails.Controls.Add(this.lblSender);
            this.pnlPaymentDetails.Controls.Add(this.txtSenderNo);
            this.pnlPaymentDetails.Controls.Add(this.lblTrxID);
            this.pnlPaymentDetails.Controls.Add(this.txtTrxID);
            this.pnlPaymentDetails.Location = new System.Drawing.Point(34, 130);
            this.pnlPaymentDetails.Name = "pnlPaymentDetails";
            this.pnlPaymentDetails.Size = new System.Drawing.Size(800, 75);

            this.lblInstruction.AutoSize = true;
            this.lblInstruction.Font = new System.Drawing.Font("Segoe UI", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblInstruction.ForeColor = System.Drawing.Color.DarkRed;
            this.lblInstruction.Location = new System.Drawing.Point(15, 10);
            this.lblInstruction.Text = "Please send your donation to Merchant Number: 017XXXXXXXX";

            this.lblSender.AutoSize = true;
            this.lblSender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSender.Location = new System.Drawing.Point(15, 40);
            this.lblSender.Text = "Sender A/C Number:";

            this.txtSenderNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSenderNo.Location = new System.Drawing.Point(150, 37);
            this.txtSenderNo.Size = new System.Drawing.Size(180, 25);

            this.lblTrxID.AutoSize = true;
            this.lblTrxID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTrxID.Location = new System.Drawing.Point(350, 40);
            this.lblTrxID.Text = "Transaction ID (TrxID):";

            this.txtTrxID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTrxID.Location = new System.Drawing.Point(500, 37);
            this.txtTrxID.Size = new System.Drawing.Size(200, 25);

            // grpSplit
            this.grpSplit.Controls.Add(this.btnAddSplit);
            this.grpSplit.Controls.Add(this.txtPercent);
            this.grpSplit.Controls.Add(this.lblPercent);
            this.grpSplit.Controls.Add(this.cmbOrganizations);
            this.grpSplit.Controls.Add(this.lblOrg);
            this.grpSplit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSplit.Location = new System.Drawing.Point(34, 220);
            this.grpSplit.Size = new System.Drawing.Size(800, 90);
            this.grpSplit.Text = "Add Organizations to your Split";

            this.lblOrg.Location = new System.Drawing.Point(20, 30); this.lblOrg.Text = "Organization:";
            this.cmbOrganizations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrganizations.Location = new System.Drawing.Point(20, 50); this.cmbOrganizations.Size = new System.Drawing.Size(350, 25);

            this.lblPercent.Location = new System.Drawing.Point(390, 30); this.lblPercent.Text = "Percentage (%):";
            this.txtPercent.Location = new System.Drawing.Point(390, 50); this.txtPercent.Size = new System.Drawing.Size(120, 25);

            this.btnAddSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.btnAddSplit.ForeColor = System.Drawing.Color.White;
            this.btnAddSplit.Location = new System.Drawing.Point(530, 45);
            this.btnAddSplit.Size = new System.Drawing.Size(120, 35);
            this.btnAddSplit.Text = "Add to Split";
            this.btnAddSplit.Click += new System.EventHandler(this.btnAddSplit_Click);

            // dgvSplits
            this.dgvSplits.AllowUserToAddRows = false;
            this.dgvSplits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSplits.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvSplits.Location = new System.Drawing.Point(34, 325);
            this.dgvSplits.ReadOnly = true;
            this.dgvSplits.Size = new System.Drawing.Size(800, 160);

            // lblTotalPercent
            this.lblTotalPercent.AutoSize = true;
            this.lblTotalPercent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalPercent.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotalPercent.Location = new System.Drawing.Point(30, 500);
            this.lblTotalPercent.Text = "Total Allocated: 0%";

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(34, 530);
            this.btnClear.Size = new System.Drawing.Size(120, 40);
            this.btnClear.Text = "Clear Splits";
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // btnSubmitDonation
            this.btnSubmitDonation.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSubmitDonation.ForeColor = System.Drawing.Color.White;
            this.btnSubmitDonation.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSubmitDonation.Location = new System.Drawing.Point(534, 530);
            this.btnSubmitDonation.Size = new System.Drawing.Size(300, 45);
            this.btnSubmitDonation.Text = "CONFIRM DONATION";
            this.btnSubmitDonation.Click += new System.EventHandler(this.btnSubmitDonation_Click);

            // ucDonate
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true; // Enables scrolling if screen is too small!
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlPaymentDetails);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSubmitDonation);
            this.Controls.Add(this.lblTotalPercent);
            this.Controls.Add(this.dgvSplits);
            this.Controls.Add(this.grpSplit);
            this.Controls.Add(this.cmbPaymentMethod);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblTitle);
            this.Name = "ucDonate";
            this.Size = new System.Drawing.Size(900, 600);
            this.Load += new System.EventHandler(this.ucDonate_Load);
            this.pnlPaymentDetails.ResumeLayout(false);
            this.pnlPaymentDetails.PerformLayout();
            this.grpSplit.ResumeLayout(false);
            this.grpSplit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSplits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;

        // MFS Panel
        private System.Windows.Forms.Panel pnlPaymentDetails;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.Label lblSender;
        private System.Windows.Forms.TextBox txtSenderNo;
        private System.Windows.Forms.Label lblTrxID;
        private System.Windows.Forms.TextBox txtTrxID;

        private System.Windows.Forms.GroupBox grpSplit;
        private System.Windows.Forms.Label lblOrg;
        private System.Windows.Forms.ComboBox cmbOrganizations;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.TextBox txtPercent;
        private System.Windows.Forms.Button btnAddSplit;
        private System.Windows.Forms.DataGridView dgvSplits;
        private System.Windows.Forms.Label lblTotalPercent;
        private System.Windows.Forms.Button btnSubmitDonation;
        private System.Windows.Forms.Button btnClear;
    }
}