using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DSW.BusinessLogic;

namespace DSW.Presentation
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            l.Text = "Welcome " + User.name + " " + User.surname;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void l_Click(object sender, EventArgs e)
        {

        }

        private void viewTicketBtn_Click(object sender, EventArgs e)
        {
            listBoxTicket.Items.Clear();

            List<string> tickets = BusinessLogicLayer.GetMyTickets();

            foreach (string ticket in tickets)
            {
                listBoxTicket.Items.Add(ticket);
            }
        }

        private void viewAllBtn_Click(object sender, EventArgs e)
        {
            string description = descriptionTxt.Text;
            string priority = GetSelectedPriority();

            string result = BusinessLogicLayer.CreateTicket(description, priority);

            MessageBox.Show(result);
        }

        private string GetSelectedPriority()
        {
            if (radioButton1.Checked) return "High";
            if (radioButton2.Checked) return "Medium";
            if (radioButton3.Checked) return "Low";
            return "Medium";
        }

        private void logOutbtn_Click(object sender, EventArgs e)
        {
            Session.Logout();

            LoginForm login = new LoginForm();
            login.Show();

            this.Close();
        }
    }
}
