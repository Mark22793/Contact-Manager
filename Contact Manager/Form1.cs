using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;

namespace ContactsManager
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Contact> _contacts = new();
        private BindingSource _contactsSource = new();

        public Form1()
        {
            InitializeComponent();
            InitializeData();
            WireEvents();
        }

        private void InitializeData()
        {
            cmbGender.Items.AddRange(new[]
            {
                "Male", "Female", "Non-binary", "Prefer not to say"
            });

            cmbFilterGender.Items.AddRange(new[]
            {
                "All", "Male", "Female", "Non-binary", "Prefer not to say"
            });

            cmbFilterGender.SelectedIndex = 0;

            _contactsSource.DataSource = _contacts;
            dgContacts.DataSource = _contactsSource;

            lblStatus.Text = "Ready";
            UpdateCounts();
        }

        private void WireEvents()
        {
            btnAddContact.Click += btnAddContact_Click;
            btnUpdateContact.Click += btnUpdateContact_Click;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            btnClearAll.Click += btnClearAll_Click;
            btnApplyFilter.Click += btnApplyFilter_Click;
            btnResetFilter.Click += btnResetFilter_Click;
            btnExportCsv.Click += btnExportCsv_Click;

            dgContacts.SelectionChanged += dgContacts_SelectionChanged;

            txtFullName.TextChanged += ValidateLiveInputs;
            txtEmail.TextChanged += ValidateLiveInputs;
            mtbPhone.TextChanged += ValidateLiveInputs;
            cmbGender.SelectedIndexChanged += ValidateLiveInputs;
        }

        

        private bool ValidateInputs(Contact editingContact = null)
        {
            bool valid = true;
            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                txtFullName.Text.Any(char.IsDigit))
            {
                errorProvider.SetError(txtFullName, "Name required. No digits allowed.");
                valid = false;
            }

            if (!Regex.IsMatch(txtEmail.Text,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider.SetError(txtEmail, "Invalid email format.");
                valid = false;
            }
            else if (_contacts.Any(c =>
                c.Email.Equals(txtEmail.Text, StringComparison.OrdinalIgnoreCase)
                && c != editingContact))
            {
                errorProvider.SetError(txtEmail, "Email already exists.");
                valid = false;
            }

            return valid;
        }

        private void ValidateLiveInputs(object sender, EventArgs e)
        {
            btnAddContact.Enabled = ValidateInputs();
            btnUpdateContact.Enabled =
                dgContacts.SelectedRows.Count > 0 && ValidateInputs(GetSelectedContact());
        }

       

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                lblStatus.Text = "Invalid input.";
                return;
            }

            var contact = new Contact
            {
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = mtbPhone.Text,
                Gender = cmbGender.Text,
                BirthDate = dtpBirthDate.Value
            };

            _contacts.Add(contact);
            ClearInputs();
            UpdateCounts();
            lblStatus.Text = $"Added: {contact.FullName}";
        }

        

        private void btnUpdateContact_Click(object sender, EventArgs e)
        {
            var contact = GetSelectedContact();
            if (contact == null)
            {
                lblStatus.Text = "No contact selected.";
                return;
            }

            if (!ValidateInputs(contact))
            {
                lblStatus.Text = "Invalid input.";
                return;
            }

            contact.FullName = txtFullName.Text.Trim();
            contact.Email = txtEmail.Text.Trim();
            contact.Phone = mtbPhone.Text;
            contact.Gender = cmbGender.Text;
            contact.BirthDate = dtpBirthDate.Value;

            _contactsSource.ResetBindings(false);
            lblStatus.Text = $"Updated: {contact.FullName}";
        }

        

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgContacts.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No contact selected.";
                return;
            }

            if (chkConfirmDelete.Checked &&
                MessageBox.Show("Delete selected contact(s)?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            foreach (DataGridViewRow row in dgContacts.SelectedRows)
            {
                _contacts.Remove((Contact)row.DataBoundItem);
            }

            UpdateCounts();
            lblStatus.Text = "Contact(s) removed.";
        }

        

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_contacts.Count == 0) return;

            if (MessageBox.Show("Clear all contacts?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            _contacts.Clear();
            UpdateCounts();
            lblStatus.Text = "All contacts cleared.";
        }

       

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            var gender = cmbFilterGender.Text;
            var search = txtSearch.Text.ToLower();

            var filtered = _contacts.Where(c =>
                (gender == "All" || c.Gender == gender) &&
                (c.FullName.ToLower().Contains(search) ||
                 c.Email.ToLower().Contains(search)))
                .ToList();

            _contactsSource.DataSource = new BindingList<Contact>(filtered);
            UpdateCounts();
            lblStatus.Text = "Filter applied.";
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterGender.SelectedIndex = 0;
            _contactsSource.DataSource = _contacts;
            UpdateCounts();
            lblStatus.Text = "Filter reset.";
        }

        

        private void dgContacts_SelectionChanged(object sender, EventArgs e)
        {
            var contact = GetSelectedContact();
            if (contact == null) return;

            txtFullName.Text = contact.FullName;
            txtEmail.Text = contact.Email;
            mtbPhone.Text = contact.Phone;
            cmbGender.Text = contact.Gender;
            dtpBirthDate.Value = contact.BirthDate ?? DateTime.Now;

            lblStatus.Text =
                $"{contact.FullName} | Email: {contact.Email}";
        }

        private Contact GetSelectedContact()
        {
            return dgContacts.SelectedRows.Count > 0
                ? dgContacts.SelectedRows[0].DataBoundItem as Contact
                : null;
        }

       

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            try
            {
                using SaveFileDialog sfd = new() { Filter = "CSV (*.csv)|*.csv" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new();
                sb.AppendLine("FullName,Email,Phone,Gender,BirthDate,CreatedAt");

                foreach (Contact c in _contactsSource.List)
                {
                    sb.AppendLine($"{c.FullName},{c.Email},{c.Phone},{c.Gender},{c.BirthDate},{c.CreatedAt}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString());
                lblStatus.Text = "Export completed.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Export Error");
            }
        }

        

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            mtbPhone.Clear();
            cmbGender.SelectedIndex = -1;
        }

        private void UpdateCounts()
        {
            lblCounts.Text = $"Visible: {_contactsSource.Count} / Total: {_contacts.Count}";
        }
    }
}
