using System.Web;

namespace BankAppPractice
{
    public partial class Form1 : Form
    {

        List<BankAccount> Accounts = new List<BankAccount>();
        public Form1()
        {
            InitializeComponent();


        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Ownertxt.Text))
            {
                MessageBox.Show("Please enter an owner name.");
                return;
            }

            if (InterestRateNum.Value != 0 )
            {
                SavingsAccount savingsAccount = new SavingsAccount(Ownertxt.Text + "(" + InterestRateNum.Value + ")", InterestRateNum.Value);
                Accounts.Add(savingsAccount);
                refreshGrid();
                return;

            }

            BankAccount bankAccount = new BankAccount(Ownertxt.Text);

            Accounts.Add(bankAccount);

            refreshGrid();



        }

        public void refreshGrid()
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = Accounts;
            Ownertxt.Clear();
            Amount.Value = 0;
            InterestRateNum.Value = 0;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a specific account");
                return;
            }

            BankAccount selectedAccount = dataGridView.SelectedRows[0].DataBoundItem as BankAccount;

            if (selectedAccount != null)
            {
                selectedAccount.Deposit(Amount.Value);
                refreshGrid();
            }
        }

        private void WithdrawBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a specific account");
                return;
            }
            BankAccount selectedAccount = dataGridView.SelectedRows[0].DataBoundItem as BankAccount;

            if (selectedAccount != null)
            {
                selectedAccount.Withdraw(Amount.Value);

                refreshGrid();
            }
        }

       
    }
}
