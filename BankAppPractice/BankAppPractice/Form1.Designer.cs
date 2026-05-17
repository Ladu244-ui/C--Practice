namespace BankAppPractice
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            OwnerLabel = new Label();
            Ownertxt = new TextBox();
            dataGridView = new DataGridView();
            CreateAccountBtn = new Button();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            Amount = new NumericUpDown();
            AmountLabel = new Label();
            InterestRateNum = new NumericUpDown();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Amount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // OwnerLabel
            // 
            OwnerLabel.AutoSize = true;
            OwnerLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OwnerLabel.Location = new Point(24, 26);
            OwnerLabel.Name = "OwnerLabel";
            OwnerLabel.Size = new Size(84, 32);
            OwnerLabel.TabIndex = 0;
            OwnerLabel.Text = "Owner";
            // 
            // Ownertxt
            // 
            Ownertxt.Location = new Point(114, 29);
            Ownertxt.Name = "Ownertxt";
            Ownertxt.Size = new Size(234, 31);
            Ownertxt.TabIndex = 1;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(354, 29);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(421, 280);
            dataGridView.TabIndex = 2;
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(114, 132);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(234, 49);
            CreateAccountBtn.TabIndex = 3;
            CreateAccountBtn.Text = "Create Account";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(354, 328);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(198, 49);
            DepositBtn.TabIndex = 4;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(586, 328);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(189, 49);
            WithdrawBtn.TabIndex = 5;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // Amount
            // 
            Amount.Location = new Point(114, 247);
            Amount.Name = "Amount";
            Amount.Size = new Size(218, 31);
            Amount.TabIndex = 6;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AmountLabel.Location = new Point(8, 243);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(100, 32);
            AmountLabel.TabIndex = 7;
            AmountLabel.Text = "Amount";
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(177, 81);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(171, 31);
            InterestRateNum.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 77);
            label1.Name = "label1";
            label1.Size = new Size(168, 32);
            label1.TabIndex = 9;
            label1.Text = "interestRate %";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(InterestRateNum);
            Controls.Add(AmountLabel);
            Controls.Add(Amount);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(CreateAccountBtn);
            Controls.Add(dataGridView);
            Controls.Add(Ownertxt);
            Controls.Add(OwnerLabel);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)Amount).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label OwnerLabel;
        private TextBox Ownertxt;
        private DataGridView dataGridView;
        private Button CreateAccountBtn;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private NumericUpDown Amount;
        private Label AmountLabel;
        private NumericUpDown InterestRateNum;
        private Label label1;
    }
}
