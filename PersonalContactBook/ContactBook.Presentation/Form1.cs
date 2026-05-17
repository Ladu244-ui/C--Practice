using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ContactBook.BusinessLogic;
using ContactBook.DataAccess;

namespace ContactBook.Presentation
{
    public partial class ContactBookForm : Form
    {
        private ContactService contactService;

        public ContactBookForm()
        {
            InitializeComponent();
            contactService = new ContactService();
            LoadContacts();
        }

        private void LoadContacts()
        {
            try
            {
                List<Contact> contacts = contactService.GetAllContacts();
                dataGridViewContacts.DataSource = null;
                dataGridViewContacts.DataSource = contacts;
                lblTotalContacts.Text = $"Total Contacts: {contacts.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contacts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadContacts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string category = cmbCategory.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || 
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = contactService.AddContact(name, phone, email, category);

            if (result.StartsWith("Success"))
            {
                MessageBox.Show(result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadContacts();
            }
            else
            {
                MessageBox.Show(result, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<Contact> results = contactService.SearchContactsByName(searchTerm);
                dataGridViewContacts.DataSource = null;
                dataGridViewContacts.DataSource = results;
                lblTotalContacts.Text = $"Search Results: {results.Count}";

                if (results.Count == 0)
                {
                    MessageBox.Show($"No contacts found matching '{searchTerm}'.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching contacts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string contactId = txtContactId.Text.Trim();

            if (string.IsNullOrWhiteSpace(contactId))
            {
                MessageBox.Show("Please enter a Contact ID to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to delete contact {contactId}?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                string result = contactService.DeleteContact(contactId);

                if (result.StartsWith("Success"))
                {
                    MessageBox.Show(result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtContactId.Clear();
                    LoadContacts();
                }
                else
                {
                    MessageBox.Show(result, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            cmbCategory.SelectedIndex = -1;
        }

        private void dataGridViewContacts_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewContacts.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridViewContacts.SelectedRows[0];
                if (row.DataBoundItem != null)
                {
                    Contact contact = (Contact)row.DataBoundItem;
                    txtContactId.Text = contact.ContactId;
                }
            }
        }
    }
}

