using DSW03A1.BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DSW03A1.Presentation
{
    public partial class Form1 : Form
    {
        private BusinessLogicLayer businessLogic;
        private string csvFilePath;

        public Form1()
        {
            InitializeComponent();
            csvFilePath = Path.Combine(Application.StartupPath, "contacts.csv");
            businessLogic = new BusinessLogicLayer(csvFilePath);
            this.Text = $"Contact Management System - {csvFilePath}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllContacts();
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllContacts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            businessLogic = new BusinessLogicLayer(csvFilePath);
            LoadAllContacts();
            MessageBox.Show("Contacts refreshed from file!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadAllContacts()
        {
            List<Contact> contacts = businessLogic.GetAllContacts();
            dgvContacts.DataSource = null;
            dgvContacts.DataSource = contacts;
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = businessLogic.AddContact(name, phone, email, category);

            if (success)
            {
                MessageBox.Show("Contact added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                cmbCategory.SelectedIndex = -1;
                LoadAllContacts();
            }
            else
            {
                MessageBox.Show("Failed to add contact.\n\n" +
                    "Please check:\n" +
                    "• Category must be Work, Personal, or Family\n" +
                    "• Email must be valid (e.g., user@example.com)\n" +
                    "• Phone must contain at least 7 digits (e.g., 555-1234)", 
                    "Validation Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchName.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Contact> results = businessLogic.SearchContactsByName(searchTerm);
            dgvContacts.DataSource = null;
            dgvContacts.DataSource = results;

            txtSearchName.Clear();

            if (results.Count == 0)
            {
                MessageBox.Show("No contacts found.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Found {results.Count} contact(s) matching '{searchTerm}'.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string contactId = txtDeleteId.Text.Trim();

            if (string.IsNullOrWhiteSpace(contactId))
            {
                MessageBox.Show("Please enter a Contact ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!businessLogic.ContactExists(contactId))
            {
                MessageBox.Show("Contact not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete contact {contactId}?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = businessLogic.DeleteContact(contactId);

                if (success)
                {
                    MessageBox.Show("Contact deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtDeleteId.Clear();
                    LoadAllContacts();
                }
                else
                {
                    MessageBox.Show("Failed to delete contact.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

