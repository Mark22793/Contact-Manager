namespace ContactsManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.mtbPhone = new System.Windows.Forms.MaskedTextBox();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddContact = new System.Windows.Forms.Button();
            this.btnUpdateContact = new System.Windows.Forms.Button();
            this.btnRemoveSelected = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.chkConfirmDelete = new System.Windows.Forms.CheckBox();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.cmbFilterGender = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.dgContacts = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCounts = new System.Windows.Forms.ToolStripStatusLabel();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.dgContacts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            // txtFullName
            this.txtFullName.Location = new System.Drawing.Point(12, 12);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Full Name";
            this.txtFullName.Size = new System.Drawing.Size(220, 23);

            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(12, 41);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "Email";
            this.txtEmail.Size = new System.Drawing.Size(220, 23);

            // mtbPhone
            this.mtbPhone.Location = new System.Drawing.Point(12, 70);
            this.mtbPhone.Mask = "00000000000";
            this.mtbPhone.Name = "mtbPhone";
            this.mtbPhone.Size = new System.Drawing.Size(220, 23);

            // cmbGender
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Location = new System.Drawing.Point(12, 99);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(220, 23);

            // dtpBirthDate
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(12, 128);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(220, 23);

            // btnAddContact
            this.btnAddContact.Location = new System.Drawing.Point(12, 157);
            this.btnAddContact.Name = "btnAddContact";
            this.btnAddContact.Size = new System.Drawing.Size(105, 30);
            this.btnAddContact.Text = "Add Contact";

            // btnUpdateContact
            this.btnUpdateContact.Location = new System.Drawing.Point(127, 157);
            this.btnUpdateContact.Name = "btnUpdateContact";
            this.btnUpdateContact.Size = new System.Drawing.Size(105, 30);
            this.btnUpdateContact.Text = "Update Selected";

            // btnRemoveSelected
            this.btnRemoveSelected.Location = new System.Drawing.Point(12, 193);
            this.btnRemoveSelected.Size = new System.Drawing.Size(220, 30);
            this.btnRemoveSelected.Text = "Remove Selected";

            // chkConfirmDelete
            this.chkConfirmDelete.Location = new System.Drawing.Point(12, 229);
            this.chkConfirmDelete.Text = "Confirm before deletion";

            // btnClearAll
            this.btnClearAll.Location = new System.Drawing.Point(12, 255);
            this.btnClearAll.Size = new System.Drawing.Size(220, 30);
            this.btnClearAll.Text = "Clear All";

            // btnExportCsv
            this.btnExportCsv.Location = new System.Drawing.Point(12, 291);
            this.btnExportCsv.Size = new System.Drawing.Size(220, 30);
            this.btnExportCsv.Text = "Export Visible to CSV";

            // cmbFilterGender
            this.cmbFilterGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterGender.Location = new System.Drawing.Point(260, 12);
            this.cmbFilterGender.Size = new System.Drawing.Size(150, 23);

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(420, 12);
            this.txtSearch.PlaceholderText = "Search by Name or Email...";
            this.txtSearch.Size = new System.Drawing.Size(200, 23);

            // btnApplyFilter
            this.btnApplyFilter.Location = new System.Drawing.Point(630, 11);
            this.btnApplyFilter.Size = new System.Drawing.Size(75, 25);
            this.btnApplyFilter.Text = "Apply";

            // btnResetFilter
            this.btnResetFilter.Location = new System.Drawing.Point(710, 11);
            this.btnResetFilter.Size = new System.Drawing.Size(75, 25);
            this.btnResetFilter.Text = "Reset";

            // dgContacts
            this.dgContacts.Location = new System.Drawing.Point(260, 45);
            this.dgContacts.Size = new System.Drawing.Size(525, 276);
            this.dgContacts.ReadOnly = true;
            this.dgContacts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgContacts.AllowUserToAddRows = false;
            this.dgContacts.AutoGenerateColumns = true;

            // statusStrip
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblCounts});
            this.statusStrip1.Location = new System.Drawing.Point(0, 335);

            // lblStatus
            this.lblStatus.Text = "Ready";

            // lblCounts
            this.lblCounts.Text = "Visible: 0 / Total: 0";

            // errorProvider
            this.errorProvider.ContainerControl = this;

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 360);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                txtFullName, txtEmail, mtbPhone, cmbGender, dtpBirthDate,
                btnAddContact, btnUpdateContact, btnRemoveSelected,
                chkConfirmDelete, btnClearAll, btnExportCsv,
                cmbFilterGender, txtSearch, btnApplyFilter, btnResetFilter,
                dgContacts, statusStrip1
            });

            this.Text = "Contacts Manager";
            ((System.ComponentModel.ISupportInitialize)(this.dgContacts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.MaskedTextBox mtbPhone;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Button btnAddContact;
        private System.Windows.Forms.Button btnUpdateContact;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.ComboBox cmbFilterGender;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.DataGridView dgContacts;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblCounts;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
