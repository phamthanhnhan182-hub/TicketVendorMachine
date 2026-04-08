using System;
using System.Windows.Forms;

namespace TicketVendorMachine
{
    public partial class FrmSuccess : Form
    {
        public FrmSuccess(int transactionId, string destination, decimal fare, string paymentMethod, string ticketCode)
        {
            InitializeComponent();

            lblTransactionId.Text = transactionId.ToString();
            lblDestination.Text = destination;
            lblFare.Text = fare.ToString();
            lblPaymentMethod.Text = paymentMethod;
            lblTicketCode.Text = ticketCode;
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            FrmStart frm = new FrmStart();
            frm.Show();
            this.Hide();
        }

        private void lblTransactionId_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void btnViewReport_Click(object sender, EventArgs e)
        {
            FrmReport frm = new FrmReport();
            frm.Show();
        }
    }
}