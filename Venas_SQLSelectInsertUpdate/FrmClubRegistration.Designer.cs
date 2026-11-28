namespace Venas_SQLSelectInsertUpdate
{
    partial class FrmClubRegistration
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.grpMembers = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.cmbProgram = new System.Windows.Forms.ComboBox();
            this.lblProgram = new System.Windows.Forms.Label();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.lblStudentId = new System.Windows.Forms.Label();
            this.grpRegistration = new System.Windows.Forms.GroupBox();
            this.grpMembers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.grpRegistration.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMembers
            // 
            this.grpMembers.Controls.Add(this.btnRefresh);
            this.grpMembers.Controls.Add(this.dataGridView);
            this.grpMembers.Location = new System.Drawing.Point(12, 226);
            this.grpMembers.Name = "grpMembers";
            this.grpMembers.Size = new System.Drawing.Size(830, 248);
            this.grpMembers.TabIndex = 1;
            this.grpMembers.TabStop = false;
            this.grpMembers.Text = "List Of Club Members";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(722, 28);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 38);
            this.btnRefresh.TabIndex = 18;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dataGridView.ColumnHeadersHeight = 29;
            this.dataGridView.Location = new System.Drawing.Point(8, 28);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowHeadersWidth = 51;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(700, 208);
            this.dataGridView.TabIndex = 19;
            // 
            // btnRegister
            // 
            this.btnRegister.Enabled = false;
            this.btnRegister.Location = new System.Drawing.Point(734, 20);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(108, 40);
            this.btnRegister.TabIndex = 16;
            this.btnRegister.Text = "Register";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Location = new System.Drawing.Point(734, 68);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(108, 40);
            this.btnUpdate.TabIndex = 17;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // cmbGender
            // 
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cmbGender.Location = new System.Drawing.Point(242, 163);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(162, 28);
            this.cmbGender.TabIndex = 15;
            // 
            // lblGender
            // 
            this.lblGender.Location = new System.Drawing.Point(242, 142);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(162, 20);
            this.lblGender.TabIndex = 14;
            this.lblGender.Text = "Gender:";
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(20, 163);
            this.txtAge.MaxLength = 3;
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(130, 27);
            this.txtAge.TabIndex = 13;
            // 
            // lblAge
            // 
            this.lblAge.Location = new System.Drawing.Point(20, 142);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(130, 20);
            this.lblAge.TabIndex = 12;
            this.lblAge.Text = "Age:";
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Location = new System.Drawing.Point(464, 106);
            this.txtMiddleName.MaxLength = 50;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(200, 27);
            this.txtMiddleName.TabIndex = 11;
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.Location = new System.Drawing.Point(464, 85);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new System.Drawing.Size(200, 20);
            this.lblMiddleName.TabIndex = 10;
            this.lblMiddleName.Text = "Middle name:";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(242, 106);
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(200, 27);
            this.txtFirstName.TabIndex = 9;
            // 
            // lblFirstName
            // 
            this.lblFirstName.Location = new System.Drawing.Point(242, 85);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(200, 20);
            this.lblFirstName.TabIndex = 8;
            this.lblFirstName.Text = "First Name:";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(20, 106);
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(200, 27);
            this.txtLastName.TabIndex = 7;
            // 
            // lblLastName
            // 
            this.lblLastName.Location = new System.Drawing.Point(20, 85);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(200, 20);
            this.lblLastName.TabIndex = 6;
            this.lblLastName.Text = "Last name:";
            // 
            // cmbProgram
            // 
            this.cmbProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgram.Items.AddRange(new object[] {
            "BS Information Technology",
            "BS Computer Science",
            "BS Information Systems",
            "BS Business Administration",
            "BS Accountancy",
            "BS Hospitality Management",
            "BS Tourism Management"});
            this.cmbProgram.Location = new System.Drawing.Point(464, 49);
            this.cmbProgram.Name = "cmbProgram";
            this.cmbProgram.Size = new System.Drawing.Size(225, 28);
            this.cmbProgram.TabIndex = 5;
            // 
            // lblProgram
            // 
            this.lblProgram.Location = new System.Drawing.Point(464, 28);
            this.lblProgram.Name = "lblProgram";
            this.lblProgram.Size = new System.Drawing.Size(225, 20);
            this.lblProgram.TabIndex = 4;
            this.lblProgram.Text = "Program:";
            // 
            // txtStudentId
            // 
            this.txtStudentId.Location = new System.Drawing.Point(20, 49);
            this.txtStudentId.MaxLength = 19;
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.Size = new System.Drawing.Size(185, 27);
            this.txtStudentId.TabIndex = 3;
            // 
            // lblStudentId
            // 
            this.lblStudentId.Location = new System.Drawing.Point(20, 28);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.Size = new System.Drawing.Size(185, 20);
            this.lblStudentId.TabIndex = 2;
            this.lblStudentId.Text = "Student ID:";
            // 
            // grpRegistration
            // 
            this.grpRegistration.Controls.Add(this.lblStudentId);
            this.grpRegistration.Controls.Add(this.txtStudentId);
            this.grpRegistration.Controls.Add(this.lblProgram);
            this.grpRegistration.Controls.Add(this.cmbProgram);
            this.grpRegistration.Controls.Add(this.lblLastName);
            this.grpRegistration.Controls.Add(this.txtLastName);
            this.grpRegistration.Controls.Add(this.lblFirstName);
            this.grpRegistration.Controls.Add(this.txtFirstName);
            this.grpRegistration.Controls.Add(this.lblMiddleName);
            this.grpRegistration.Controls.Add(this.txtMiddleName);
            this.grpRegistration.Controls.Add(this.lblAge);
            this.grpRegistration.Controls.Add(this.txtAge);
            this.grpRegistration.Controls.Add(this.lblGender);
            this.grpRegistration.Controls.Add(this.cmbGender);
            this.grpRegistration.Location = new System.Drawing.Point(12, 10);
            this.grpRegistration.Name = "grpRegistration";
            this.grpRegistration.Size = new System.Drawing.Size(710, 205);
            this.grpRegistration.TabIndex = 0;
            this.grpRegistration.TabStop = false;
            // 
            // FrmClubRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 486);
            this.Controls.Add(this.grpRegistration);
            this.Controls.Add(this.grpMembers);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnUpdate);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmClubRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmClubRegistration";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmClubRegistration_FormClosed);
            this.Load += new System.EventHandler(this.FrmClubRegistration_Load);
            this.grpMembers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.grpRegistration.ResumeLayout(false);
            this.grpRegistration.PerformLayout();
            this.ResumeLayout(false);

        }
        private System.Windows.Forms.GroupBox grpMembers;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.ComboBox cmbProgram;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.GroupBox grpRegistration;
    }
}
