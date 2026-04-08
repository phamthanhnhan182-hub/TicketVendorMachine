using System;
using System.Windows.Forms;
using TicketVendorMachine.Data;

namespace TicketVendorMachine
{
    public partial class FrmReport : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public FrmReport()
        {
            InitializeComponent();
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.GetTransactionsReport();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.GetTransactionsReport();
        }
    }
}