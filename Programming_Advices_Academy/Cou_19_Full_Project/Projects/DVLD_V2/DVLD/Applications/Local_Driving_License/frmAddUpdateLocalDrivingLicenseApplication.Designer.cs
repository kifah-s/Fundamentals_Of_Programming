namespace DVLD.Applications.Local_Driving_License
{
    partial class frmAddUpdateLocalDrivingLicenseApplication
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
            tcApplicationInfo = new TabControl();
            tpPersonalInfo = new TabPage();
            btnApplicationInfoNext = new Button();
            ctrlPersonCardWithFilter1 = new DVLD.People.Controls.ctrlPersonCardWithFilter();
            tpApplicationInfo = new TabPage();
            lblCreatedByUser = new Label();
            lblFees = new Label();
            cbLicenseClass = new ComboBox();
            lblApplicationDate = new Label();
            label5 = new Label();
            lblLocalDrivingLicenseApplicationID = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            lblTitle = new Label();
            btnClose = new Button();
            btnSave = new Button();
            tcApplicationInfo.SuspendLayout();
            tpPersonalInfo.SuspendLayout();
            tpApplicationInfo.SuspendLayout();
            SuspendLayout();
            // 
            // tcApplicationInfo
            // 
            tcApplicationInfo.Controls.Add(tpPersonalInfo);
            tcApplicationInfo.Controls.Add(tpApplicationInfo);
            tcApplicationInfo.Location = new Point(12, 67);
            tcApplicationInfo.Name = "tcApplicationInfo";
            tcApplicationInfo.SelectedIndex = 0;
            tcApplicationInfo.Size = new Size(731, 480);
            tcApplicationInfo.TabIndex = 3;
            // 
            // tpPersonalInfo
            // 
            tpPersonalInfo.BackColor = Color.White;
            tpPersonalInfo.Controls.Add(btnApplicationInfoNext);
            tpPersonalInfo.Controls.Add(ctrlPersonCardWithFilter1);
            tpPersonalInfo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tpPersonalInfo.Location = new Point(4, 24);
            tpPersonalInfo.Name = "tpPersonalInfo";
            tpPersonalInfo.Padding = new Padding(3);
            tpPersonalInfo.Size = new Size(723, 452);
            tpPersonalInfo.TabIndex = 0;
            tpPersonalInfo.Text = "Personal Info";
            // 
            // btnApplicationInfoNext
            // 
            btnApplicationInfoNext.BackColor = Color.Transparent;
            btnApplicationInfoNext.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApplicationInfoNext.Location = new Point(599, 415);
            btnApplicationInfoNext.Name = "btnApplicationInfoNext";
            btnApplicationInfoNext.Size = new Size(114, 32);
            btnApplicationInfoNext.TabIndex = 28;
            btnApplicationInfoNext.Text = "Next";
            btnApplicationInfoNext.UseVisualStyleBackColor = false;
            btnApplicationInfoNext.Click += btnApplicationInfoNext_Click;
            // 
            // ctrlPersonCardWithFilter1
            // 
            ctrlPersonCardWithFilter1.BackColor = Color.Transparent;
            ctrlPersonCardWithFilter1.FilterEnabled = true;
            ctrlPersonCardWithFilter1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlPersonCardWithFilter1.Location = new Point(-4, 6);
            ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            ctrlPersonCardWithFilter1.ShowAddPerson = true;
            ctrlPersonCardWithFilter1.Size = new Size(720, 450);
            ctrlPersonCardWithFilter1.TabIndex = 0;
            ctrlPersonCardWithFilter1.onPersonSelected += ctrlPersonCardWithFilter1_onPersonSelected;
            // 
            // tpApplicationInfo
            // 
            tpApplicationInfo.Controls.Add(lblCreatedByUser);
            tpApplicationInfo.Controls.Add(lblFees);
            tpApplicationInfo.Controls.Add(cbLicenseClass);
            tpApplicationInfo.Controls.Add(lblApplicationDate);
            tpApplicationInfo.Controls.Add(label5);
            tpApplicationInfo.Controls.Add(lblLocalDrivingLicenseApplicationID);
            tpApplicationInfo.Controls.Add(label4);
            tpApplicationInfo.Controls.Add(label3);
            tpApplicationInfo.Controls.Add(label1);
            tpApplicationInfo.Controls.Add(label2);
            tpApplicationInfo.Location = new Point(4, 24);
            tpApplicationInfo.Name = "tpApplicationInfo";
            tpApplicationInfo.Padding = new Padding(3);
            tpApplicationInfo.Size = new Size(723, 452);
            tpApplicationInfo.TabIndex = 1;
            tpApplicationInfo.Text = "Application Info";
            tpApplicationInfo.UseVisualStyleBackColor = true;
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreatedByUser.Location = new Point(167, 179);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(38, 21);
            lblCreatedByUser.TabIndex = 9;
            lblCreatedByUser.Text = "????";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFees.Location = new Point(167, 143);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(46, 21);
            lblFees.TabIndex = 8;
            lblFees.Text = "$$$$";
            // 
            // cbLicenseClass
            // 
            cbLicenseClass.BackColor = Color.White;
            cbLicenseClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLicenseClass.FormattingEnabled = true;
            cbLicenseClass.Location = new Point(167, 105);
            cbLicenseClass.Name = "cbLicenseClass";
            cbLicenseClass.Size = new Size(216, 23);
            cbLicenseClass.TabIndex = 7;
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplicationDate.Location = new Point(167, 71);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(80, 21);
            lblApplicationDate.TabIndex = 6;
            lblApplicationDate.Text = "??/??/????";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(9, 179);
            label5.Name = "label5";
            label5.Size = new Size(96, 21);
            label5.TabIndex = 5;
            label5.Text = "Created By:";
            // 
            // lblLocalDrivingLicenseApplicationID
            // 
            lblLocalDrivingLicenseApplicationID.AutoSize = true;
            lblLocalDrivingLicenseApplicationID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocalDrivingLicenseApplicationID.Location = new Point(167, 35);
            lblLocalDrivingLicenseApplicationID.Name = "lblLocalDrivingLicenseApplicationID";
            lblLocalDrivingLicenseApplicationID.Size = new Size(38, 21);
            lblLocalDrivingLicenseApplicationID.TabIndex = 4;
            lblLocalDrivingLicenseApplicationID.Text = "????";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(9, 143);
            label4.Name = "label4";
            label4.Size = new Size(140, 21);
            label4.TabIndex = 3;
            label4.Text = "Application Fees:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 107);
            label3.Name = "label3";
            label3.Size = new Size(112, 21);
            label3.TabIndex = 2;
            label3.Text = "License Class:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 71);
            label1.Name = "label1";
            label1.Size = new Size(143, 21);
            label1.TabIndex = 1;
            label1.Text = "Application Date:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(9, 35);
            label2.Name = "label2";
            label2.Size = new Size(151, 21);
            label2.TabIndex = 0;
            label2.Text = "D.L.Application ID:";
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(115, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(595, 42);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Local Driving License Application";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Red;
            btnClose.Location = new Point(240, 553);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 32);
            btnClose.TabIndex = 31;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(474, 553);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 32);
            btnSave.TabIndex = 30;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // frmAddUpdateLocalDrivingLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(757, 597);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(tcApplicationInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddUpdateLocalDrivingLicenseApplication";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add / Update Local Driving Licesnse Application";
            Activated += frmAddUpdateLocalDrivingLicenseApplication_Activated;
            Load += frmAddUpdateLocalDrivingLicenseApplication_Load;
            tcApplicationInfo.ResumeLayout(false);
            tpPersonalInfo.ResumeLayout(false);
            tpApplicationInfo.ResumeLayout(false);
            tpApplicationInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tcApplicationInfo;
        private TabPage tpPersonalInfo;
        private Button btnApplicationInfoNext;
        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private TabPage tpApplicationInfo;
        private Label lblLocalDrivingLicenseApplicationID;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
        private Label lblTitle;
        private Button btnClose;
        private Button btnSave;
        private Label label5;
        private ComboBox cbLicenseClass;
        private Label lblApplicationDate;
        private Label lblCreatedByUser;
        private Label lblFees;
    }
}