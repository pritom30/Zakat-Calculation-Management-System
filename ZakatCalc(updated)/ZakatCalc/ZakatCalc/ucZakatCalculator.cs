using System;
using System.Windows.Forms;
using FormStart; // Allows us to use DataAccess

namespace ZakatCalc
{
    public partial class ucZakatCalculator : UserControl
    {
        private int userId;
        private DataAccess da;

        public ucZakatCalculator()
        {
            InitializeComponent();
        }

        public ucZakatCalculator(int loggedInUserId)
        {
            InitializeComponent();
            this.userId = loggedInUserId;
            this.da = new DataAccess();
        }

        private void btnCalculateZakat_Click(object sender, EventArgs e)
        {
            // 1. Gather inputs securely (treats empty boxes or bad text as 0)
            decimal cash = ParseValue(txtCash.Text);
            decimal bank = ParseValue(txtBank.Text);
            decimal gold = ParseValue(txtGold.Text);
            decimal business = ParseValue(txtBusiness.Text);
            decimal receivables = ParseValue(txtReceivables.Text);

            decimal debts = ParseValue(txtDebts.Text);
            decimal bills = ParseValue(txtBills.Text);

            decimal nisab = ParseValue(txtNisab.Text);

            // 2. The Core Zakat Calculation Formula
            decimal totalAssets = cash + bank + gold + business + receivables;
            decimal totalLiabilities = debts + bills;
            decimal netWealth = totalAssets - totalLiabilities;

            decimal zakatDue = 0;

            // Only owe Zakat if net wealth is greater than or equal to Nisab
            if (netWealth >= nisab)
            {
                zakatDue = netWealth * 0.025m; // 2.5% calculation
            }

            // 3. Update the UI to show the user
            lblTotalAssets.Text = $"Total Assets: {totalAssets:N2} BDT";
            lblTotalLiabilities.Text = $"Total Liabilities: {totalLiabilities:N2} BDT";
            lblNetWealth.Text = $"Net Zakatable Wealth: {netWealth:N2} BDT";
            lblZakatDue.Text = $"ZAKAT DUE: {zakatDue:N2} BDT";

            // If they owe nothing, change text color to green, otherwise red
            lblZakatDue.ForeColor = zakatDue == 0 ? System.Drawing.Color.ForestGreen : System.Drawing.Color.DarkRed;

            // 4. Save this calculation to the database history
            SaveCalculationToDatabase(cash, bank, gold, business, receivables, debts, bills, totalAssets, totalLiabilities, netWealth, zakatDue, nisab);
        }

        // Helper Method: Safely turns textbox text into numbers
        private decimal ParseValue(string input)
        {
            if (decimal.TryParse(input, out decimal value))
            {
                // Return absolute value so negative numbers don't break the math
                return Math.Abs(value);
            }
            return 0; // If they left it blank or typed words, treat as 0
        }

        private void SaveCalculationToDatabase(decimal cash, decimal bank, decimal gold, decimal business, decimal receivables, decimal debts, decimal bills, decimal totalAssets, decimal totalLiabilities, decimal netWealth, decimal zakatDue, decimal nisab)
        {
            string sql = $@"
                INSERT INTO ZAKAT_CALCULATIONS 
                (user_id, cash_savings, bank_balance, gold_silver_value, business_inventory, receivables, debts, bills_due, total_assets, total_liabilities, zakatable_amount, zakat_due, nisab_at_time, calculated_at) 
                VALUES 
                ({userId}, {cash}, {bank}, {gold}, {business}, {receivables}, {debts}, {bills}, {totalAssets}, {totalLiabilities}, {netWealth}, {zakatDue}, {nisab}, GETDATE())";

            try
            {
                da.ExecuteQuery(sql);
                MessageBox.Show("Calculation completed and saved to your history successfully.", "Calculation Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving calculation to the database:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}