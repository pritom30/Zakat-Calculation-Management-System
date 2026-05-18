using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using FormStart;

namespace ZakatCalc
{
    public partial class ucDonorHistory : UserControl
    {
        private int userId;
        private DataAccess da;

        private PrintDocument printDocument = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();

        private string printTxnId = "";
        private string printDate = "";
        private decimal printTotalAmount = 0;
        private string printMethod = "";
        private string printSenderNo = "";
        private string printMfsTrxId = "";

        private DataTable printSplitsTable = new DataTable();

        public ucDonorHistory()
        {
            InitializeComponent();
        }

        public ucDonorHistory(int loggedInUserId)
        {
            InitializeComponent();

            this.userId = loggedInUserId;
            this.da = new DataAccess();

            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        private void ucDonorHistory_Load(object sender, EventArgs e)
        {
            LoadHistoryData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistoryData();
        }

        private void LoadHistoryData()
        {
            string sql = $@"
                SELECT 
                    d.donation_id AS [Receipt ID], 
                    o.name AS [Organization], 
                    CAST((d.amount * ds.percentage / 100.0) AS DECIMAL(18,2)) AS [Amount (BDT)],
                    d.payment_method AS [Method], 
                    d.sender_number AS [Sender A/C],
                    d.trx_id AS [TrxID],
                    d.payment_status AS [Status],
                    d.donated_at AS [Date & Time]
                FROM DONATIONS d
                INNER JOIN DONATION_SPLITS ds 
                    ON d.donation_id = ds.donation_id
                INNER JOIN ORGANIZATIONS o 
                    ON ds.org_id = o.org_id
                WHERE d.user_id = {userId}
                ORDER BY d.donated_at DESC";

            try
            {
                DataTable dt = da.ExecuteQueryTable(sql);
                dgvHistory.DataSource = dt;

                dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvHistory.MultiSelect = false;
                dgvHistory.ReadOnly = true;
                dgvHistory.AllowUserToAddRows = false;
                dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvHistory.Rows.Count > 0)
                {
                    dgvHistory.Rows[0].Selected = true;
                    dgvHistory.CurrentCell = dgvHistory.Rows[0].Cells[0];
                }

                if (dgvHistory.Columns["Date & Time"] != null)
                {
                    dgvHistory.Columns["Date & Time"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                }

                decimal totalDonated = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["Amount (BDT)"] != DBNull.Value)
                    {
                        totalDonated += Convert.ToDecimal(row["Amount (BDT)"]);
                    }
                }

                lblTotalDonated.Text = $"Total Donated: {totalDonated:N2} BDT";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading history: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (dgvHistory.CurrentRow == null || dgvHistory.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Please select a donation row first.",
                    "Select Donation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int donationId = Convert.ToInt32(dgvHistory.CurrentRow.Cells["Receipt ID"].Value);

            try
            {
                printTxnId = "TXN-" + DateTime.Now.ToString("yyyyMMdd") + "-" + donationId;
                printDate = DateTime.Now.ToString("MMM dd, yyyy hh:mm tt");

                string detailSql = $@"
                    SELECT
                        amount,
                        payment_method,
                        sender_number,
                        trx_id
                    FROM DONATIONS
                    WHERE donation_id = {donationId}";

                DataTable dtDetails = da.ExecuteQueryTable(detailSql);

                if (dtDetails.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Donation details not found.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                printTotalAmount = Convert.ToDecimal(dtDetails.Rows[0]["amount"]);
                printMethod = dtDetails.Rows[0]["payment_method"].ToString();

                printSenderNo =
                    dtDetails.Rows[0]["sender_number"] != DBNull.Value
                    ? dtDetails.Rows[0]["sender_number"].ToString()
                    : "N/A";

                printMfsTrxId =
                    dtDetails.Rows[0]["trx_id"] != DBNull.Value
                    ? dtDetails.Rows[0]["trx_id"].ToString()
                    : "N/A";

                string splitSql = $@"
                    SELECT
                        o.name,
                        CAST((d.amount * ds.percentage / 100.0) AS DECIMAL(18,2)) AS amount,
                        ds.percentage
                    FROM DONATION_SPLITS ds
                    INNER JOIN DONATIONS d
                        ON ds.donation_id = d.donation_id
                    INNER JOIN ORGANIZATIONS o
                        ON ds.org_id = o.org_id
                    WHERE ds.donation_id = {donationId}";

                printSplitsTable = da.ExecuteQueryTable(splitSql);

                printPreviewDialog.Document = printDocument;
                printPreviewDialog.Width = 800;
                printPreviewDialog.Height = 1000;
                printPreviewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error generating receipt:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;

            int startX = 50;
            int startY = 40;
            int offset = 0;

            Font arabicFont = new Font("Arial", 28, FontStyle.Regular);
            Font titleFont = new Font("Segoe UI", 20, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold);
            Font regularFont = new Font("Segoe UI", 12, FontStyle.Regular);
            Font italicFont = new Font("Segoe UI", 11, FontStyle.Italic);

            SolidBrush greenBrush = new SolidBrush(Color.DarkGreen);
            Brush blackBrush = Brushes.Black;
            Pen goldPen = new Pen(Color.DarkGoldenrod, 2);

            graphics.DrawRectangle(goldPen, 20, 20, 780, 1060);

            string bismillah = "بِسْمِ اللَّهِ الرَّحْمَنِ الرَّحِيمِ";

            StringFormat centerFormat = new StringFormat();
            centerFormat.Alignment = StringAlignment.Center;

            graphics.DrawString(bismillah, arabicFont, greenBrush, 400, startY, centerFormat);

            offset += 60;

            graphics.DrawString("ZAKAT RECEIPT", titleFont, greenBrush, 260, startY + offset);

            offset += 40;

            graphics.DrawLine(goldPen, startX, startY + offset, 770, startY + offset);

            offset += 30;

            graphics.DrawString("Receipt ID:", headerFont, blackBrush, startX, startY + offset);
            graphics.DrawString(printTxnId, regularFont, blackBrush, startX + 180, startY + offset);

            offset += 30;

            graphics.DrawString("Issued Date:", headerFont, blackBrush, startX, startY + offset);
            graphics.DrawString(printDate, regularFont, blackBrush, startX + 180, startY + offset);

            offset += 30;

            graphics.DrawString("Payment Method:", headerFont, blackBrush, startX, startY + offset);
            graphics.DrawString(printMethod, regularFont, blackBrush, startX + 180, startY + offset);

            offset += 30;

            graphics.DrawString("Sender A/C:", headerFont, blackBrush, startX, startY + offset);
            graphics.DrawString(printSenderNo, regularFont, blackBrush, startX + 180, startY + offset);

            offset += 30;

            graphics.DrawString("Payment TrxID:", headerFont, blackBrush, startX, startY + offset);
            graphics.DrawString(printMfsTrxId, regularFont, blackBrush, startX + 180, startY + offset);

            offset += 40;

            graphics.DrawLine(goldPen, startX, startY + offset, 770, startY + offset);

            offset += 20;

            graphics.DrawString("Donation Breakdown:", headerFont, greenBrush, startX, startY + offset);

            offset += 30;

            foreach (DataRow row in printSplitsTable.Rows)
            {
                string orgName = row["name"].ToString();
                string amount = Convert.ToDecimal(row["amount"]).ToString("N2") + " BDT";

                graphics.DrawString("- " + orgName, regularFont, blackBrush, startX + 20, startY + offset);
                graphics.DrawString(amount, regularFont, blackBrush, startX + 420, startY + offset);

                offset += 30;
            }

            offset += 20;

            graphics.DrawLine(goldPen, startX, startY + offset, 770, startY + offset);

            offset += 30;

            graphics.DrawString("TOTAL AMOUNT:", titleFont, greenBrush, startX, startY + offset);
            graphics.DrawString(printTotalAmount.ToString("N2") + " BDT", titleFont, greenBrush, startX + 320, startY + offset);

            offset += 80;

            graphics.DrawLine(goldPen, startX, startY + offset, 770, startY + offset);

            offset += 20;

            graphics.DrawString("Jazakallah Khair for your generous contribution.", italicFont, greenBrush, startX, startY + offset);

            offset += 25;

            graphics.DrawString(
                "May Allah (SWT) accept your Zakat and reward you abundantly. (Ameen)",
                italicFont,
                greenBrush,
                startX,
                startY + offset
            );
        }

        private void dgvHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}