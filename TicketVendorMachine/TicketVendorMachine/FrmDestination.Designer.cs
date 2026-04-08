namespace TicketVendorMachine
{
    partial class FrmDestination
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
            cboDestination = new ComboBox();
            label2 = new Label();
            txtFare = new TextBox();
            btnNext = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(222, 107);
            label1.Name = "label1";
            label1.Size = new Size(129, 20);
            label1.TabIndex = 0;
            label1.Text = "Select Destination";
            // 
            // cboDestination
            // 
            cboDestination.FormattingEnabled = true;
            cboDestination.Location = new Point(222, 155);
            cboDestination.Name = "cboDestination";
            cboDestination.Size = new Size(151, 28);
            cboDestination.TabIndex = 1;
            cboDestination.Text = "cboDestination";
            cboDestination.SelectedIndexChanged += cboDestination_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(459, 107);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 2;
            label2.Text = "Fare";
            // 
            // txtFare
            // 
            txtFare.Location = new Point(445, 156);
            txtFare.Name = "txtFare";
            txtFare.Size = new Size(125, 27);
            txtFare.TabIndex = 3;
            txtFare.Text = "txtFare";
            txtFare.TextChanged += txtFare_TextChanged;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(707, 348);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 4;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // FrmDestination
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(835, 450);
            Controls.Add(btnNext);
            Controls.Add(txtFare);
            Controls.Add(label2);
            Controls.Add(cboDestination);
            Controls.Add(label1);
            Name = "FrmDestination";
            Text = "FrmDestination";
            Load += FrmDestination_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboDestination;
        private Label label2;
        private TextBox txtFare;
        private Button btnNext;
    }
}