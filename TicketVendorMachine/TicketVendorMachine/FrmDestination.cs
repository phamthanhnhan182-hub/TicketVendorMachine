using System;
using System.Windows.Forms;
using TicketVendorMachine.Data;
using TicketVendorMachine.Models;

namespace TicketVendorMachine
{
    public partial class FrmDestination : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public FrmDestination()
        {
            InitializeComponent();
        }

        private void FrmDestination_Load(object sender, EventArgs e)
        {
            cboDestination.DataSource = db.GetDestinations();
            cboDestination.DisplayMember = "DestinationName";
            cboDestination.ValueMember = "DestinationID";
            txtFare.ReadOnly = true;
        }

        private void cboDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDestination.SelectedItem is Destination d)
            {
                txtFare.Text = d.Fare.ToString();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (cboDestination.SelectedItem is Destination d)
            {
                FrmPayment frm = new FrmPayment(d);
                frm.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Vui lòng chọn điểm đến.");
            }
        }



        private void txtFare_TextChanged(object sender, EventArgs e)
        {

        }
    }
}