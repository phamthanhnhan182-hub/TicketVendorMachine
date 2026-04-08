namespace TicketVendorMachine
{
    partial class FrmPayment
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
            lbDes = new Label();
            lbFare = new Label();
            rdoCreditCard = new RadioButton();
            rdoQR = new RadioButton();
            txtCardNumber = new TextBox();
            btnBack = new Button();
            btnConfirmPayment = new Button();
            lblDestination = new Label();
            lblFare = new Label();
            picQR = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 38);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Payment";
            // 
            // lbDes
            // 
            lbDes.AutoSize = true;
            lbDes.Location = new Point(544, 38);
            lbDes.Name = "lbDes";
            lbDes.Size = new Size(85, 20);
            lbDes.TabIndex = 1;
            lbDes.Text = "Destination";
            // 
            // lbFare
            // 
            lbFare.AutoSize = true;
            lbFare.Location = new Point(566, 139);
            lbFare.Name = "lbFare";
            lbFare.Size = new Size(36, 20);
            lbFare.TabIndex = 2;
            lbFare.Text = "Fare";
            // 
            // rdoCreditCard
            // 
            rdoCreditCard.AutoSize = true;
            rdoCreditCard.Location = new Point(63, 78);
            rdoCreditCard.Name = "rdoCreditCard";
            rdoCreditCard.Size = new Size(105, 24);
            rdoCreditCard.TabIndex = 3;
            rdoCreditCard.TabStop = true;
            rdoCreditCard.Text = "Credit Card";
            rdoCreditCard.UseVisualStyleBackColor = true;
            rdoCreditCard.CheckedChanged += rdoCreditCard_CheckedChanged;
            // 
            // rdoQR
            // 
            rdoQR.AutoSize = true;
            rdoQR.Location = new Point(63, 183);
            rdoQR.Name = "rdoQR";
            rdoQR.Size = new Size(110, 24);
            rdoQR.TabIndex = 4;
            rdoQR.TabStop = true;
            rdoQR.Text = "QR Payment";
            rdoQR.UseVisualStyleBackColor = true;
            rdoQR.CheckedChanged += rdoQR_CheckedChanged;
            // 
            // txtCardNumber
            // 
            txtCardNumber.Location = new Point(174, 78);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(125, 27);
            txtCardNumber.TabIndex = 5;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(12, 276);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnConfirmPayment
            // 
            btnConfirmPayment.Location = new Point(660, 289);
            btnConfirmPayment.Name = "btnConfirmPayment";
            btnConfirmPayment.Size = new Size(94, 29);
            btnConfirmPayment.TabIndex = 7;
            btnConfirmPayment.Text = "Confirm Payment";
            btnConfirmPayment.UseVisualStyleBackColor = true;
            btnConfirmPayment.Click += btnConfirmPayment_Click;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(686, 24);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(50, 20);
            lblDestination.TabIndex = 8;
            lblDestination.Text = "label2";
            // 
            // lblFare
            // 
            lblFare.AutoSize = true;
            lblFare.Location = new Point(686, 151);
            lblFare.Name = "lblFare";
            lblFare.Size = new Size(50, 20);
            lblFare.TabIndex = 9;
            lblFare.Text = "label3";
            lblFare.Click += lblFare_Click;
            // 
            // picQR
            // 
            picQR.BorderStyle = BorderStyle.FixedSingle;
            picQR.Image = Properties.Resources.mã_qr;
            picQR.Location = new Point(188, 111);
            picQR.Name = "picQR";
            picQR.Size = new Size(267, 295);
            picQR.SizeMode = PictureBoxSizeMode.StretchImage;
            picQR.TabIndex = 10;
            picQR.TabStop = false;
            picQR.Visible = false;
            // 
            // FrmPayment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picQR);
            Controls.Add(lblFare);
            Controls.Add(lblDestination);
            Controls.Add(btnConfirmPayment);
            Controls.Add(btnBack);
            Controls.Add(txtCardNumber);
            Controls.Add(rdoQR);
            Controls.Add(rdoCreditCard);
            Controls.Add(lbFare);
            Controls.Add(lbDes);
            Controls.Add(label1);
            Name = "FrmPayment";
            Text = "FrmPayment";
            Load += FrmPayment_Load;
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private RadioButton radioButton1;
        private Label lblDestination;
        private Label lblFare;
        private RadioButton rdoCreditCard;
        private RadioButton rdoQR;
        private TextBox txtCardNumber;
        private Button button1;
        private Button btnBack;
        private Button btnConfirmPayment;
        private Label lbDes;
        private Label lbFare;
        private PictureBox picQR;
    }
}