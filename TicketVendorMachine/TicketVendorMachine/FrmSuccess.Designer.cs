namespace TicketVendorMachine
{
    partial class FrmSuccess
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblTransactionId = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblDestination = new Label();
            lblFare = new Label();
            lblPaymentMethod = new Label();
            lblTicketCode = new Label();
            btnFinish = new Button();
            btnViewReport = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(289, 27);
            label1.Name = "label1";
            label1.Size = new Size(136, 20);
            label1.TabIndex = 0;
            label1.Text = "Payment Successful";
            // 
            // lblTransactionId
            // 
            lblTransactionId.AutoSize = true;
            lblTransactionId.Location = new Point(416, 88);
            lblTransactionId.Name = "lblTransactionId";
            lblTransactionId.Size = new Size(18, 20);
            lblTransactionId.TabIndex = 1;
            lblTransactionId.Text = "...";
            lblTransactionId.Click += lblTransactionId_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 88);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 2;
            label2.Text = "Transaction ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(198, 159);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 3;
            label3.Text = "Destination";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(198, 223);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 4;
            label4.Text = "Fare";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(198, 290);
            label5.Name = "label5";
            label5.Size = new Size(121, 20);
            label5.TabIndex = 5;
            label5.Text = "Payment Method";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(198, 355);
            label6.Name = "label6";
            label6.Size = new Size(87, 20);
            label6.TabIndex = 6;
            label6.Text = "Ticket Code";
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(416, 159);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(18, 20);
            lblDestination.TabIndex = 7;
            lblDestination.Text = "...";
            // 
            // lblFare
            // 
            lblFare.AutoSize = true;
            lblFare.Location = new Point(416, 223);
            lblFare.Name = "lblFare";
            lblFare.Size = new Size(18, 20);
            lblFare.TabIndex = 8;
            lblFare.Text = "...";
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Location = new Point(416, 290);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(18, 20);
            lblPaymentMethod.TabIndex = 9;
            lblPaymentMethod.Text = "...";
            // 
            // lblTicketCode
            // 
            lblTicketCode.AutoSize = true;
            lblTicketCode.Location = new Point(416, 355);
            lblTicketCode.Name = "lblTicketCode";
            lblTicketCode.Size = new Size(18, 20);
            lblTicketCode.TabIndex = 10;
            lblTicketCode.Text = "...";
            lblTicketCode.Click += label9_Click;
            // 
            // btnFinish
            // 
            btnFinish.Location = new Point(527, 404);
            btnFinish.Name = "btnFinish";
            btnFinish.Size = new Size(94, 29);
            btnFinish.TabIndex = 11;
            btnFinish.Text = "Finish";
            btnFinish.UseVisualStyleBackColor = true;
            btnFinish.Click += btnFinish_Click;
            // 
            // btnViewReport
            // 
            btnViewReport.Location = new Point(64, 405);
            btnViewReport.Name = "btnViewReport";
            btnViewReport.Size = new Size(94, 29);
            btnViewReport.TabIndex = 12;
            btnViewReport.Text = "View Report";
            btnViewReport.UseVisualStyleBackColor = true;
            btnViewReport.Click += btnViewReport_Click;
            // 
            // FrmSuccess
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnViewReport);
            Controls.Add(btnFinish);
            Controls.Add(lblTicketCode);
            Controls.Add(lblPaymentMethod);
            Controls.Add(lblFare);
            Controls.Add(lblDestination);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTransactionId);
            Controls.Add(label1);
            Name = "FrmSuccess";
            Text = "FrmSuccess";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblTransactionId;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblDestination;
        private Label lblFare;
        private Label lblPaymentMethod;
        private Label lblTicketCode;
        private Button btnFinish;
        private Button btnViewReport;
    }
}