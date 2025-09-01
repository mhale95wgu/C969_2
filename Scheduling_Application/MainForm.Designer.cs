// Updated MainForm.Designer.cs with RowHeadersVisible set to false for dgvCustomers and dgvAppointments to remove the empty column.

namespace Scheduling_Application
{
    partial class MainForm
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
            txtCustomerName = new System.Windows.Forms.TextBox();
            txtAddress = new System.Windows.Forms.TextBox();
            txtPhone = new System.Windows.Forms.TextBox();
            lblCustomerName = new System.Windows.Forms.Label();
            lblAddress = new System.Windows.Forms.Label();
            lblPhone = new System.Windows.Forms.Label();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            dgvCustomers = new System.Windows.Forms.DataGridView();
            customerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            customerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            txtTitle = new System.Windows.Forms.TextBox();
            txtDescription = new System.Windows.Forms.TextBox();
            txtLocation = new System.Windows.Forms.TextBox();
            txtContact = new System.Windows.Forms.TextBox();
            txtType = new System.Windows.Forms.TextBox();
            txtUrl = new System.Windows.Forms.TextBox();
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            lblLocation = new System.Windows.Forms.Label();
            lblContact = new System.Windows.Forms.Label();
            lblType = new System.Windows.Forms.Label();
            lblUrl = new System.Windows.Forms.Label();
            dtpStart = new System.Windows.Forms.DateTimePicker();
            dtpEnd = new System.Windows.Forms.DateTimePicker();
            lblStart = new System.Windows.Forms.Label();
            lblEnd = new System.Windows.Forms.Label();
            btnAddAppointment = new System.Windows.Forms.Button();
            btnUpdateAppointment = new System.Windows.Forms.Button();
            btnDeleteAppointment = new System.Windows.Forms.Button();
            dgvAppointments = new System.Windows.Forms.DataGridView();
            appointmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            location = new System.Windows.Forms.DataGridViewTextBoxColumn();
            contact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            url = new System.Windows.Forms.DataGridViewTextBoxColumn();
            start = new System.Windows.Forms.DataGridViewTextBoxColumn();
            end = new System.Windows.Forms.DataGridViewTextBoxColumn();
            monthCalendar = new System.Windows.Forms.MonthCalendar();
            btnReport1 = new System.Windows.Forms.Button();
            btnReport2 = new System.Windows.Forms.Button();
            btnReport3 = new System.Windows.Forms.Button();
            richTextBoxReports = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new System.Drawing.Point(161, 25);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new System.Drawing.Size(200, 31);
            txtCustomerName.TabIndex = 0;
            // 
            // txtAddress
            // 
            txtAddress.Location = new System.Drawing.Point(161, 56);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new System.Drawing.Size(200, 31);
            txtAddress.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new System.Drawing.Point(161, 86);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(200, 31);
            txtPhone.TabIndex = 2;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new System.Drawing.Point(20, 26);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new System.Drawing.Size(141, 25);
            lblCustomerName.TabIndex = 3;
            lblCustomerName.Text = "Customer Name";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new System.Drawing.Point(20, 56);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new System.Drawing.Size(77, 25);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new System.Drawing.Point(20, 86);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(62, 25);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone";
            // 
            // btnAdd
            // 
            btnAdd.Location = new System.Drawing.Point(367, 83);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(75, 34);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(448, 83);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(93, 34);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new System.Drawing.Point(547, 83);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(75, 34);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { customerId, customerName, address, phone });
            dgvCustomers.Location = new System.Drawing.Point(20, 123);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new System.Drawing.Size(600, 260);
            dgvCustomers.TabIndex = 9;
            // 
            // customerId
            // 
            customerId.FillWeight = 50F;
            customerId.HeaderText = "ID";
            customerId.MinimumWidth = 8;
            customerId.Name = "customerId";
            customerId.ReadOnly = true;
            customerId.Width = 75;
            // 
            // customerName
            // 
            customerName.FillWeight = 150F;
            customerName.HeaderText = "Name";
            customerName.MinimumWidth = 8;
            customerName.Name = "customerName";
            customerName.ReadOnly = true;
            customerName.Width = 224;
            // 
            // address
            // 
            address.HeaderText = "Address";
            address.MinimumWidth = 8;
            address.Name = "address";
            address.ReadOnly = true;
            address.Width = 149;
            // 
            // phone
            // 
            phone.HeaderText = "Phone";
            phone.MinimumWidth = 8;
            phone.Name = "phone";
            phone.ReadOnly = true;
            phone.Width = 149;
            // 
            // txtTitle
            // 
            txtTitle.Location = new System.Drawing.Point(161, 389);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new System.Drawing.Size(200, 31);
            txtTitle.TabIndex = 10;
            // 
            // txtDescription
            // 
            txtDescription.Location = new System.Drawing.Point(161, 420);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new System.Drawing.Size(200, 31);
            txtDescription.TabIndex = 11;
            // 
            // txtLocation
            // 
            txtLocation.Location = new System.Drawing.Point(161, 451);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new System.Drawing.Size(200, 31);
            txtLocation.TabIndex = 12;
            // 
            // txtContact
            // 
            txtContact.Location = new System.Drawing.Point(161, 482);
            txtContact.Name = "txtContact";
            txtContact.Size = new System.Drawing.Size(200, 31);
            txtContact.TabIndex = 13;
            // 
            // txtType
            // 
            txtType.Location = new System.Drawing.Point(161, 513);
            txtType.Name = "txtType";
            txtType.Size = new System.Drawing.Size(200, 31);
            txtType.TabIndex = 14;
            // 
            // txtUrl
            // 
            txtUrl.Location = new System.Drawing.Point(161, 544);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new System.Drawing.Size(200, 31);
            txtUrl.TabIndex = 15;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new System.Drawing.Point(20, 390);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(44, 25);
            lblTitle.TabIndex = 16;
            lblTitle.Text = "Title";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new System.Drawing.Point(20, 421);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(102, 25);
            lblDescription.TabIndex = 17;
            lblDescription.Text = "Description";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new System.Drawing.Point(20, 452);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new System.Drawing.Size(79, 25);
            lblLocation.TabIndex = 18;
            lblLocation.Text = "Location";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Location = new System.Drawing.Point(20, 483);
            lblContact.Name = "lblContact";
            lblContact.Size = new System.Drawing.Size(73, 25);
            lblContact.TabIndex = 19;
            lblContact.Text = "Contact";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new System.Drawing.Point(20, 514);
            lblType.Name = "lblType";
            lblType.Size = new System.Drawing.Size(49, 25);
            lblType.TabIndex = 20;
            lblType.Text = "Type";
            // 
            // lblUrl
            // 
            lblUrl.AutoSize = true;
            lblUrl.Location = new System.Drawing.Point(20, 545);
            lblUrl.Name = "lblUrl";
            lblUrl.Size = new System.Drawing.Size(43, 25);
            lblUrl.TabIndex = 21;
            lblUrl.Text = "URL";
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "MM/dd/yyyy hh:mm tt";
            dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpStart.Location = new System.Drawing.Point(450, 389);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new System.Drawing.Size(200, 31);
            dtpStart.TabIndex = 22;
            // 
            // dtpEnd
            // 
            dtpEnd.CustomFormat = "MM/dd/yyyy hh:mm tt";
            dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpEnd.Location = new System.Drawing.Point(450, 420);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new System.Drawing.Size(200, 31);
            dtpEnd.TabIndex = 23;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new System.Drawing.Point(367, 390);
            lblStart.Name = "lblStart";
            lblStart.Size = new System.Drawing.Size(48, 25);
            lblStart.TabIndex = 24;
            lblStart.Text = "Start";
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new System.Drawing.Point(367, 421);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new System.Drawing.Size(42, 25);
            lblEnd.TabIndex = 25;
            lblEnd.Text = "End";
            // 
            // btnAddAppointment
            // 
            btnAddAppointment.Location = new System.Drawing.Point(367, 544);
            btnAddAppointment.Name = "btnAddAppointment";
            btnAddAppointment.Size = new System.Drawing.Size(75, 34);
            btnAddAppointment.TabIndex = 26;
            btnAddAppointment.Text = "Add";
            btnAddAppointment.UseVisualStyleBackColor = true;
            btnAddAppointment.Click += btnAddAppointment_Click;
            // 
            // btnUpdateAppointment
            // 
            btnUpdateAppointment.Location = new System.Drawing.Point(448, 544);
            btnUpdateAppointment.Name = "btnUpdateAppointment";
            btnUpdateAppointment.Size = new System.Drawing.Size(93, 34);
            btnUpdateAppointment.TabIndex = 27;
            btnUpdateAppointment.Text = "Update";
            btnUpdateAppointment.UseVisualStyleBackColor = true;
            btnUpdateAppointment.Click += btnUpdateAppointment_Click;
            // 
            // btnDeleteAppointment
            // 
            btnDeleteAppointment.Location = new System.Drawing.Point(547, 544);
            btnDeleteAppointment.Name = "btnDeleteAppointment";
            btnDeleteAppointment.Size = new System.Drawing.Size(75, 34);
            btnDeleteAppointment.TabIndex = 28;
            btnDeleteAppointment.Text = "Delete";
            btnDeleteAppointment.UseVisualStyleBackColor = true;
            btnDeleteAppointment.Click += btnDeleteAppointment_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { appointmentId, title, description, location, contact, type, url, start, end });
            dgvAppointments.Location = new System.Drawing.Point(20, 589);
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new System.Drawing.Size(1160, 260);
            dgvAppointments.TabIndex = 29;
            // 
            // appointmentId
            // 
            appointmentId.FillWeight = 50F;
            appointmentId.HeaderText = "ID";
            appointmentId.MinimumWidth = 8;
            appointmentId.Name = "appointmentId";
            appointmentId.ReadOnly = true;
            appointmentId.Width = 66;
            // 
            // title
            // 
            title.FillWeight = 120F;
            title.HeaderText = "Title";
            title.MinimumWidth = 8;
            title.Name = "title";
            title.ReadOnly = true;
            title.Width = 160;
            // 
            // description
            // 
            description.FillWeight = 120F;
            description.HeaderText = "Description";
            description.MinimumWidth = 8;
            description.Name = "description";
            description.ReadOnly = true;
            description.Width = 160;
            // 
            // location
            // 
            location.HeaderText = "Location";
            location.MinimumWidth = 8;
            location.Name = "location";
            location.ReadOnly = true;
            location.Width = 133;
            // 
            // contact
            // 
            contact.HeaderText = "Contact";
            contact.MinimumWidth = 8;
            contact.Name = "contact";
            contact.ReadOnly = true;
            contact.Width = 133;
            // 
            // type
            // 
            type.FillWeight = 80F;
            type.HeaderText = "Type";
            type.MinimumWidth = 8;
            type.Name = "type";
            type.ReadOnly = true;
            type.Width = 106;
            // 
            // url
            // 
            url.HeaderText = "URL";
            url.MinimumWidth = 8;
            url.Name = "url";
            url.ReadOnly = true;
            url.Width = 133;
            // 
            // start
            // 
            start.HeaderText = "Start";
            start.MinimumWidth = 8;
            start.Name = "start";
            start.ReadOnly = true;
            start.Width = 133;
            // 
            // end
            // 
            end.HeaderText = "End";
            end.MinimumWidth = 8;
            end.Name = "end";
            end.ReadOnly = true;
            end.Width = 133;
            // 
            // monthCalendar
            // 
            monthCalendar.Location = new System.Drawing.Point(650, 123);
            monthCalendar.Name = "monthCalendar";
            monthCalendar.TabIndex = 30;
            monthCalendar.DateChanged += monthCalendar_DateChanged;
            // 
            // btnReport1
            // 
            btnReport1.Location = new System.Drawing.Point(20, 859);
            btnReport1.Name = "btnReport1";
            btnReport1.Size = new System.Drawing.Size(200, 34);
            btnReport1.TabIndex = 31;
            btnReport1.Text = "Report 1: Types by Month";
            btnReport1.UseVisualStyleBackColor = true;
            btnReport1.Click += btnReport1_Click;
            // 
            // btnReport2
            // 
            btnReport2.Location = new System.Drawing.Point(230, 859);
            btnReport2.Name = "btnReport2";
            btnReport2.Size = new System.Drawing.Size(200, 34);
            btnReport2.TabIndex = 32;
            btnReport2.Text = "Report 2: Schedule per User";
            btnReport2.UseVisualStyleBackColor = true;
            btnReport2.Click += btnReport2_Click;
            // 
            // btnReport3
            // 
            btnReport3.Location = new System.Drawing.Point(440, 859);
            btnReport3.Name = "btnReport3";
            btnReport3.Size = new System.Drawing.Size(200, 34);
            btnReport3.TabIndex = 33;
            btnReport3.Text = "Report 3: Appts per Customer";
            btnReport3.UseVisualStyleBackColor = true;
            btnReport3.Click += btnReport3_Click;
            // 
            // richTextBoxReports
            // 
            richTextBoxReports.Location = new System.Drawing.Point(20, 899);
            richTextBoxReports.Name = "richTextBoxReports";
            richTextBoxReports.ReadOnly = true;
            richTextBoxReports.Size = new System.Drawing.Size(1160, 200);
            richTextBoxReports.TabIndex = 34;
            richTextBoxReports.Text = "";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 1119);
            Controls.Add(richTextBoxReports);
            Controls.Add(btnReport3);
            Controls.Add(btnReport2);
            Controls.Add(btnReport1);
            Controls.Add(monthCalendar);
            Controls.Add(dgvAppointments);
            Controls.Add(btnDeleteAppointment);
            Controls.Add(btnUpdateAppointment);
            Controls.Add(btnAddAppointment);
            Controls.Add(lblEnd);
            Controls.Add(lblStart);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(lblUrl);
            Controls.Add(lblType);
            Controls.Add(lblContact);
            Controls.Add(lblLocation);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Controls.Add(txtUrl);
            Controls.Add(txtType);
            Controls.Add(txtContact);
            Controls.Add(txtLocation);
            Controls.Add(txtDescription);
            Controls.Add(txtTitle);
            Controls.Add(dgvCustomers);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(lblPhone);
            Controls.Add(lblAddress);
            Controls.Add(lblCustomerName);
            Controls.Add(txtPhone);
            Controls.Add(txtAddress);
            Controls.Add(txtCustomerName);
            Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Main Scheduling Form";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn address;
        private System.Windows.Forms.DataGridViewTextBoxColumn phone;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.Button btnUpdateAppointment;
        private System.Windows.Forms.Button btnDeleteAppointment;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.DataGridViewTextBoxColumn appointmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn title;
        private System.Windows.Forms.DataGridViewTextBoxColumn description;
        private System.Windows.Forms.DataGridViewTextBoxColumn location;
        private System.Windows.Forms.DataGridViewTextBoxColumn contact;
        private System.Windows.Forms.DataGridViewTextBoxColumn type;
        private System.Windows.Forms.DataGridViewTextBoxColumn url;
        private System.Windows.Forms.DataGridViewTextBoxColumn start;
        private System.Windows.Forms.DataGridViewTextBoxColumn end;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.Button btnReport1;
        private System.Windows.Forms.Button btnReport2;
        private System.Windows.Forms.Button btnReport3;
        private System.Windows.Forms.RichTextBox richTextBoxReports;
    }
}