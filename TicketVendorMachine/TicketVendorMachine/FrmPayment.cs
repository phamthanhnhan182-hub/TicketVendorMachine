using System;
using System.Windows.Forms;
using TicketVendorMachine.Models;
using TicketVendorMachine.Data;

namespace TicketVendorMachine
{
    public partial class FrmPayment : Form
    {
        private Destination selectedDestination;
        private DatabaseHelper db = new DatabaseHelper();

        public FrmPayment(Destination destination)
        {
            InitializeComponent();
            selectedDestination = destination;
        }

        private void FrmPayment_Load(object sender, EventArgs e)
        {
            lblDestination.Text = selectedDestination.DestinationName;
            lblFare.Text = selectedDestination.Fare.ToString();

            txtCardNumber.Visible = false;
            picQR.Visible = false;

        }

        private void rdoCreditCard_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCreditCard.Checked)
            {
                txtCardNumber.Visible = true;
                picQR.Visible = false;
            }
        }

        private void rdoQR_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoQR.Checked)
            {
                txtCardNumber.Visible = false;
                picQR.Visible = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmDestination frm = new FrmDestination();
            frm.Show();
            this.Hide();
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            string paymentMethod = "";
            string cardNumber = null;

            if (rdoCreditCard.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập số thẻ.");
                    return;
                }

                paymentMethod = "Credit Card";
                cardNumber = txtCardNumber.Text.Trim();
            }
            else if (rdoQR.Checked)
            {
                paymentMethod = "QR Payment";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán.");
                return;
            }

            try
            {
                int transactionId = db.InsertTransaction(
                    selectedDestination.DestinationID,
                    paymentMethod,
                    cardNumber,
                    selectedDestination.Fare,
                    "Success"
                );

                string ticketCode = "TICKET-" + transactionId.ToString("0000");

                db.InsertTicket(transactionId, ticketCode);

                FrmSuccess frm = new FrmSuccess(
                    transactionId,
                    selectedDestination.DestinationName,
                    selectedDestination.Fare,
                    paymentMethod,
                    ticketCode
                );

                frm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu giao dịch: " + ex.Message);
            }
        }

        private void lblFare_Click(object sender, EventArgs e)
        {

        }
    }
}