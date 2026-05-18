namespace ZakatCalc
{
    partial class ucZakatCalculator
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
            this.grpAssets = new System.Windows.Forms.GroupBox();
            this.txtReceivables = new System.Windows.Forms.TextBox();
            this.lblReceivables = new System.Windows.Forms.Label();
            this.txtBusiness = new System.Windows.Forms.TextBox();
            this.lblBusiness = new System.Windows.Forms.Label();
            this.txtGold = new System.Windows.Forms.TextBox();
            this.lblGold = new System.Windows.Forms.Label();
            this.txtBank = new System.Windows.Forms.TextBox();
            this.lblBank = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.lblCash = new System.Windows.Forms.Label();
            this.grpLiabilities = new System.Windows.Forms.GroupBox();
            this.txtBills = new System.Windows.Forms.TextBox();
            this.lblBills = new System.Windows.Forms.Label();
            this.txtDebts = new System.Windows.Forms.TextBox();
            this.lblDebts = new System.Windows.Forms.Label();
            this.grpNisab = new System.Windows.Forms.GroupBox();
            this.lblNisabDesc = new System.Windows.Forms.Label();
            this.txtNisab = new System.Windows.Forms.TextBox();
            this.lblNisab = new System.Windows.Forms.Label();
            this.btnCalculateZakat = new System.Windows.Forms.Button();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.lblZakatDue = new System.Windows.Forms.Label();
            this.lblNetWealth = new System.Windows.Forms.Label();
            this.lblTotalLiabilities = new System.Windows.Forms.Label();
            this.lblTotalAssets = new System.Windows.Forms.Label();
            this.grpAssets.SuspendLayout();
            this.grpLiabilities.SuspendLayout();
            this.grpNisab.SuspendLayout();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(40, 25);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(324, 37);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Islamic Zakat Calculator";
            // 
            // grpAssets
            // 
            this.grpAssets.Controls.Add(this.txtReceivables);
            this.grpAssets.Controls.Add(this.lblReceivables);
            this.grpAssets.Controls.Add(this.txtBusiness);
            this.grpAssets.Controls.Add(this.lblBusiness);
            this.grpAssets.Controls.Add(this.txtGold);
            this.grpAssets.Controls.Add(this.lblGold);
            this.grpAssets.Controls.Add(this.txtBank);
            this.grpAssets.Controls.Add(this.lblBank);
            this.grpAssets.Controls.Add(this.txtCash);
            this.grpAssets.Controls.Add(this.lblCash);
            this.grpAssets.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpAssets.Location = new System.Drawing.Point(47, 86);
            this.grpAssets.Margin = new System.Windows.Forms.Padding(4);
            this.grpAssets.Name = "grpAssets";
            this.grpAssets.Padding = new System.Windows.Forms.Padding(4);
            this.grpAssets.Size = new System.Drawing.Size(461, 344);
            this.grpAssets.TabIndex = 4;
            this.grpAssets.TabStop = false;
            this.grpAssets.Text = "Zakatable Assets (BDT)";
            // 
            // txtReceivables
            // 
            this.txtReceivables.Location = new System.Drawing.Point(240, 292);
            this.txtReceivables.Margin = new System.Windows.Forms.Padding(4);
            this.txtReceivables.Name = "txtReceivables";
            this.txtReceivables.Size = new System.Drawing.Size(199, 32);
            this.txtReceivables.TabIndex = 0;
            this.txtReceivables.Text = "0";
            // 
            // lblReceivables
            // 
            this.lblReceivables.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReceivables.Location = new System.Drawing.Point(27, 295);
            this.lblReceivables.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReceivables.Name = "lblReceivables";
            this.lblReceivables.Size = new System.Drawing.Size(133, 28);
            this.lblReceivables.TabIndex = 1;
            this.lblReceivables.Text = "Receivables (Loans):";
            // 
            // txtBusiness
            // 
            this.txtBusiness.Location = new System.Drawing.Point(240, 230);
            this.txtBusiness.Margin = new System.Windows.Forms.Padding(4);
            this.txtBusiness.Name = "txtBusiness";
            this.txtBusiness.Size = new System.Drawing.Size(199, 32);
            this.txtBusiness.TabIndex = 2;
            this.txtBusiness.Text = "0";
            // 
            // lblBusiness
            // 
            this.lblBusiness.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBusiness.Location = new System.Drawing.Point(27, 234);
            this.lblBusiness.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBusiness.Name = "lblBusiness";
            this.lblBusiness.Size = new System.Drawing.Size(133, 28);
            this.lblBusiness.TabIndex = 3;
            this.lblBusiness.Text = "Business / Stocks:";
            // 
            // txtGold
            // 
            this.txtGold.Location = new System.Drawing.Point(240, 169);
            this.txtGold.Margin = new System.Windows.Forms.Padding(4);
            this.txtGold.Name = "txtGold";
            this.txtGold.Size = new System.Drawing.Size(199, 32);
            this.txtGold.TabIndex = 4;
            this.txtGold.Text = "0";
            // 
            // lblGold
            // 
            this.lblGold.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGold.Location = new System.Drawing.Point(27, 172);
            this.lblGold.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGold.Name = "lblGold";
            this.lblGold.Size = new System.Drawing.Size(133, 28);
            this.lblGold.TabIndex = 5;
            this.lblGold.Text = "Gold / Silver Value:";
            // 
            // txtBank
            // 
            this.txtBank.Location = new System.Drawing.Point(240, 107);
            this.txtBank.Margin = new System.Windows.Forms.Padding(4);
            this.txtBank.Name = "txtBank";
            this.txtBank.Size = new System.Drawing.Size(199, 32);
            this.txtBank.TabIndex = 6;
            this.txtBank.Text = "0";
            // 
            // lblBank
            // 
            this.lblBank.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBank.Location = new System.Drawing.Point(27, 111);
            this.lblBank.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBank.Name = "lblBank";
            this.lblBank.Size = new System.Drawing.Size(133, 28);
            this.lblBank.TabIndex = 7;
            this.lblBank.Text = "Bank Balance:";
            // 
            // txtCash
            // 
            this.txtCash.Location = new System.Drawing.Point(240, 46);
            this.txtCash.Margin = new System.Windows.Forms.Padding(4);
            this.txtCash.Name = "txtCash";
            this.txtCash.Size = new System.Drawing.Size(199, 32);
            this.txtCash.TabIndex = 8;
            this.txtCash.Text = "0";
            // 
            // lblCash
            // 
            this.lblCash.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCash.Location = new System.Drawing.Point(27, 49);
            this.lblCash.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCash.Name = "lblCash";
            this.lblCash.Size = new System.Drawing.Size(133, 28);
            this.lblCash.TabIndex = 9;
            this.lblCash.Text = "Cash in Hand:";
            // 
            // grpLiabilities
            // 
            this.grpLiabilities.Controls.Add(this.txtBills);
            this.grpLiabilities.Controls.Add(this.lblBills);
            this.grpLiabilities.Controls.Add(this.txtDebts);
            this.grpLiabilities.Controls.Add(this.lblDebts);
            this.grpLiabilities.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpLiabilities.Location = new System.Drawing.Point(560, 86);
            this.grpLiabilities.Margin = new System.Windows.Forms.Padding(4);
            this.grpLiabilities.Name = "grpLiabilities";
            this.grpLiabilities.Padding = new System.Windows.Forms.Padding(4);
            this.grpLiabilities.Size = new System.Drawing.Size(449, 154);
            this.grpLiabilities.TabIndex = 3;
            this.grpLiabilities.TabStop = false;
            this.grpLiabilities.Text = "Immediate Liabilities (BDT)";
            // 
            // txtBills
            // 
            this.txtBills.Location = new System.Drawing.Point(240, 107);
            this.txtBills.Margin = new System.Windows.Forms.Padding(4);
            this.txtBills.Name = "txtBills";
            this.txtBills.Size = new System.Drawing.Size(199, 32);
            this.txtBills.TabIndex = 0;
            this.txtBills.Text = "0";
            // 
            // lblBills
            // 
            this.lblBills.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBills.Location = new System.Drawing.Point(27, 111);
            this.lblBills.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBills.Name = "lblBills";
            this.lblBills.Size = new System.Drawing.Size(133, 28);
            this.lblBills.TabIndex = 1;
            this.lblBills.Text = "Immediate Bills Due:";
            // 
            // txtDebts
            // 
            this.txtDebts.Location = new System.Drawing.Point(240, 46);
            this.txtDebts.Margin = new System.Windows.Forms.Padding(4);
            this.txtDebts.Name = "txtDebts";
            this.txtDebts.Size = new System.Drawing.Size(199, 32);
            this.txtDebts.TabIndex = 2;
            this.txtDebts.Text = "0";
            // 
            // lblDebts
            // 
            this.lblDebts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDebts.Location = new System.Drawing.Point(27, 49);
            this.lblDebts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDebts.Name = "lblDebts";
            this.lblDebts.Size = new System.Drawing.Size(133, 28);
            this.lblDebts.TabIndex = 3;
            this.lblDebts.Text = "Debts / Loans Owed:";
            // 
            // grpNisab
            // 
            this.grpNisab.Controls.Add(this.lblNisabDesc);
            this.grpNisab.Controls.Add(this.txtNisab);
            this.grpNisab.Controls.Add(this.lblNisab);
            this.grpNisab.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpNisab.Location = new System.Drawing.Point(560, 258);
            this.grpNisab.Margin = new System.Windows.Forms.Padding(4);
            this.grpNisab.Name = "grpNisab";
            this.grpNisab.Padding = new System.Windows.Forms.Padding(4);
            this.grpNisab.Size = new System.Drawing.Size(449, 172);
            this.grpNisab.TabIndex = 2;
            this.grpNisab.TabStop = false;
            this.grpNisab.Text = "Nisab Threshold";
            // 
            // lblNisabDesc
            // 
            this.lblNisabDesc.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblNisabDesc.Location = new System.Drawing.Point(27, 98);
            this.lblNisabDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNisabDesc.Name = "lblNisabDesc";
            this.lblNisabDesc.Size = new System.Drawing.Size(413, 49);
            this.lblNisabDesc.TabIndex = 0;
            this.lblNisabDesc.Text = "* Based on the value of 52.5 tola of silver. You may update this value based on t" +
    "oday\'s exact market rate.";
            // 
            // txtNisab
            // 
            this.txtNisab.Location = new System.Drawing.Point(240, 46);
            this.txtNisab.Margin = new System.Windows.Forms.Padding(4);
            this.txtNisab.Name = "txtNisab";
            this.txtNisab.Size = new System.Drawing.Size(199, 32);
            this.txtNisab.TabIndex = 1;
            this.txtNisab.Text = "450000";
            // 
            // lblNisab
            // 
            this.lblNisab.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNisab.Location = new System.Drawing.Point(27, 49);
            this.lblNisab.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNisab.Name = "lblNisab";
            this.lblNisab.Size = new System.Drawing.Size(133, 28);
            this.lblNisab.TabIndex = 2;
            this.lblNisab.Text = "Current Nisab Value:";
            // 
            // btnCalculateZakat
            // 
            this.btnCalculateZakat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.btnCalculateZakat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateZakat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculateZakat.ForeColor = System.Drawing.Color.White;
            this.btnCalculateZakat.Location = new System.Drawing.Point(46, 449);
            this.btnCalculateZakat.Margin = new System.Windows.Forms.Padding(4);
            this.btnCalculateZakat.Name = "btnCalculateZakat";
            this.btnCalculateZakat.Size = new System.Drawing.Size(980, 62);
            this.btnCalculateZakat.TabIndex = 1;
            this.btnCalculateZakat.Text = "CALCULATE MY ZAKAT";
            this.btnCalculateZakat.UseVisualStyleBackColor = false;
            this.btnCalculateZakat.Click += new System.EventHandler(this.btnCalculateZakat_Click);
            // 
            // pnlResults
            // 
            this.pnlResults.BackColor = System.Drawing.Color.MintCream;
            this.pnlResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResults.Controls.Add(this.lblZakatDue);
            this.pnlResults.Controls.Add(this.lblNetWealth);
            this.pnlResults.Controls.Add(this.lblTotalLiabilities);
            this.pnlResults.Controls.Add(this.lblTotalAssets);
            this.pnlResults.Location = new System.Drawing.Point(46, 529);
            this.pnlResults.Margin = new System.Windows.Forms.Padding(4);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(979, 123);
            this.pnlResults.TabIndex = 0;
            // 
            // lblZakatDue
            // 
            this.lblZakatDue.AutoSize = true;
            this.lblZakatDue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblZakatDue.ForeColor = System.Drawing.Color.DarkRed;
            this.lblZakatDue.Location = new System.Drawing.Point(461, 40);
            this.lblZakatDue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblZakatDue.Name = "lblZakatDue";
            this.lblZakatDue.Size = new System.Drawing.Size(292, 37);
            this.lblZakatDue.TabIndex = 0;
            this.lblZakatDue.Text = "ZAKAT DUE: 0.00 BDT";
            // 
            // lblNetWealth
            // 
            this.lblNetWealth.AutoSize = true;
            this.lblNetWealth.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNetWealth.Location = new System.Drawing.Point(27, 86);
            this.lblNetWealth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNetWealth.Name = "lblNetWealth";
            this.lblNetWealth.Size = new System.Drawing.Size(291, 25);
            this.lblNetWealth.TabIndex = 1;
            this.lblNetWealth.Text = "Net Zakatable Wealth: 0.00 BDT";
            // 
            // lblTotalLiabilities
            // 
            this.lblTotalLiabilities.AutoSize = true;
            this.lblTotalLiabilities.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTotalLiabilities.Location = new System.Drawing.Point(27, 50);
            this.lblTotalLiabilities.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalLiabilities.Name = "lblTotalLiabilities";
            this.lblTotalLiabilities.Size = new System.Drawing.Size(217, 25);
            this.lblTotalLiabilities.TabIndex = 2;
            this.lblTotalLiabilities.Text = "Total Liabilities: 0.00 BDT";
            // 
            // lblTotalAssets
            // 
            this.lblTotalAssets.AutoSize = true;
            this.lblTotalAssets.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTotalAssets.Location = new System.Drawing.Point(27, 14);
            this.lblTotalAssets.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalAssets.Name = "lblTotalAssets";
            this.lblTotalAssets.Size = new System.Drawing.Size(190, 25);
            this.lblTotalAssets.TabIndex = 3;
            this.lblTotalAssets.Text = "Total Assets: 0.00 BDT";
            // 
            // ucZakatCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.btnCalculateZakat);
            this.Controls.Add(this.grpNisab);
            this.Controls.Add(this.grpLiabilities);
            this.Controls.Add(this.grpAssets);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucZakatCalculator";
            this.Size = new System.Drawing.Size(1217, 763);
            this.grpAssets.ResumeLayout(false);
            this.grpAssets.PerformLayout();
            this.grpLiabilities.ResumeLayout(false);
            this.grpLiabilities.PerformLayout();
            this.grpNisab.ResumeLayout(false);
            this.grpNisab.PerformLayout();
            this.pnlResults.ResumeLayout(false);
            this.pnlResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpAssets;
        private System.Windows.Forms.TextBox txtReceivables;
        private System.Windows.Forms.Label lblReceivables;
        private System.Windows.Forms.TextBox txtBusiness;
        private System.Windows.Forms.Label lblBusiness;
        private System.Windows.Forms.TextBox txtGold;
        private System.Windows.Forms.Label lblGold;
        private System.Windows.Forms.TextBox txtBank;
        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.TextBox txtCash;
        private System.Windows.Forms.Label lblCash;
        private System.Windows.Forms.GroupBox grpLiabilities;
        private System.Windows.Forms.TextBox txtBills;
        private System.Windows.Forms.Label lblBills;
        private System.Windows.Forms.TextBox txtDebts;
        private System.Windows.Forms.Label lblDebts;
        private System.Windows.Forms.GroupBox grpNisab;
        private System.Windows.Forms.TextBox txtNisab;
        private System.Windows.Forms.Label lblNisab;
        private System.Windows.Forms.Label lblNisabDesc;
        private System.Windows.Forms.Button btnCalculateZakat;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label lblTotalAssets;
        private System.Windows.Forms.Label lblTotalLiabilities;
        private System.Windows.Forms.Label lblNetWealth;
        private System.Windows.Forms.Label lblZakatDue;
    }
}