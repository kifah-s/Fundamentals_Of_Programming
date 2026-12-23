namespace DVLD.Tests.Controls
{
    partial class ctrlScheduleTest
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            gbTestType = new GroupBox();
            btnSave = new Button();
            gbRetakeTestInfo = new GroupBox();
            lblRetakeTestAppID = new Label();
            lblTotalFees = new Label();
            lblRetakeAppFees = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            lblFees = new Label();
            dtpTestDate = new DateTimePicker();
            lblTrial = new Label();
            lblFullName = new Label();
            lblDrivingClass = new Label();
            lblLocalDrivingLicenseAppID = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblUserMessage = new Label();
            lblTitle = new Label();
            pbTestTypeImage = new PictureBox();
            gbTestType.SuspendLayout();
            gbRetakeTestInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).BeginInit();
            SuspendLayout();
            // 
            // gbTestType
            // 
            gbTestType.Controls.Add(btnSave);
            gbTestType.Controls.Add(gbRetakeTestInfo);
            gbTestType.Controls.Add(lblFees);
            gbTestType.Controls.Add(dtpTestDate);
            gbTestType.Controls.Add(lblTrial);
            gbTestType.Controls.Add(lblFullName);
            gbTestType.Controls.Add(lblDrivingClass);
            gbTestType.Controls.Add(lblLocalDrivingLicenseAppID);
            gbTestType.Controls.Add(label6);
            gbTestType.Controls.Add(label5);
            gbTestType.Controls.Add(label4);
            gbTestType.Controls.Add(label3);
            gbTestType.Controls.Add(label2);
            gbTestType.Controls.Add(label1);
            gbTestType.Controls.Add(lblUserMessage);
            gbTestType.Controls.Add(lblTitle);
            gbTestType.Controls.Add(pbTestTypeImage);
            gbTestType.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbTestType.Location = new Point(14, 3);
            gbTestType.Name = "gbTestType";
            gbTestType.Size = new Size(743, 503);
            gbTestType.TabIndex = 0;
            gbTestType.TabStop = false;
            gbTestType.Text = "TestType";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(623, 460);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 32);
            btnSave.TabIndex = 38;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // gbRetakeTestInfo
            // 
            gbRetakeTestInfo.Controls.Add(lblRetakeTestAppID);
            gbRetakeTestInfo.Controls.Add(lblTotalFees);
            gbRetakeTestInfo.Controls.Add(lblRetakeAppFees);
            gbRetakeTestInfo.Controls.Add(label9);
            gbRetakeTestInfo.Controls.Add(label8);
            gbRetakeTestInfo.Controls.Add(label7);
            gbRetakeTestInfo.Location = new Point(6, 370);
            gbRetakeTestInfo.Name = "gbRetakeTestInfo";
            gbRetakeTestInfo.Size = new Size(731, 78);
            gbRetakeTestInfo.TabIndex = 1;
            gbRetakeTestInfo.TabStop = false;
            gbRetakeTestInfo.Text = "Retake Test Info";
            // 
            // lblRetakeTestAppID
            // 
            lblRetakeTestAppID.AutoSize = true;
            lblRetakeTestAppID.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRetakeTestAppID.ForeColor = Color.Red;
            lblRetakeTestAppID.Location = new Point(124, 36);
            lblRetakeTestAppID.Name = "lblRetakeTestAppID";
            lblRetakeTestAppID.Size = new Size(23, 20);
            lblRetakeTestAppID.TabIndex = 15;
            lblRetakeTestAppID.Text = "??";
            // 
            // lblTotalFees
            // 
            lblTotalFees.AutoSize = true;
            lblTotalFees.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalFees.Location = new Point(665, 36);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(45, 20);
            lblTotalFees.TabIndex = 18;
            lblTotalFees.Text = "$$$$";
            // 
            // lblRetakeAppFees
            // 
            lblRetakeAppFees.AutoSize = true;
            lblRetakeAppFees.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRetakeAppFees.Location = new Point(375, 36);
            lblRetakeAppFees.Name = "lblRetakeAppFees";
            lblRetakeAppFees.Size = new Size(45, 20);
            lblRetakeAppFees.TabIndex = 15;
            lblRetakeAppFees.Text = "$$$$";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(582, 36);
            label9.Name = "label9";
            label9.Size = new Size(83, 20);
            label9.TabIndex = 17;
            label9.Text = "Total Fees:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(284, 36);
            label8.Name = "label8";
            label8.Size = new Size(91, 20);
            label8.TabIndex = 16;
            label8.Text = "R.App.Fees:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Red;
            label7.Location = new Point(14, 36);
            label7.Name = "label7";
            label7.Size = new Size(109, 20);
            label7.TabIndex = 15;
            label7.Text = "R.Test.App.ID:";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFees.Location = new Point(610, 322);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(45, 20);
            lblFees.TabIndex = 14;
            lblFees.Text = "$$$$";
            // 
            // dtpTestDate
            // 
            dtpTestDate.CalendarFont = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpTestDate.CustomFormat = "dd/m/yyyy";
            dtpTestDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpTestDate.Format = DateTimePickerFormat.Custom;
            dtpTestDate.Location = new Point(614, 278);
            dtpTestDate.Name = "dtpTestDate";
            dtpTestDate.Size = new Size(123, 25);
            dtpTestDate.TabIndex = 13;
            // 
            // lblTrial
            // 
            lblTrial.AutoSize = true;
            lblTrial.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrial.Location = new Point(610, 245);
            lblTrial.Name = "lblTrial";
            lblTrial.Size = new Size(23, 20);
            lblTrial.TabIndex = 12;
            lblTrial.Text = "??";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(75, 322);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(37, 20);
            lblFullName.TabIndex = 11;
            lblFullName.Text = "????";
            // 
            // lblDrivingClass
            // 
            lblDrivingClass.AutoSize = true;
            lblDrivingClass.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDrivingClass.Location = new Point(86, 283);
            lblDrivingClass.Name = "lblDrivingClass";
            lblDrivingClass.Size = new Size(37, 20);
            lblDrivingClass.TabIndex = 10;
            lblDrivingClass.Text = "????";
            // 
            // lblLocalDrivingLicenseAppID
            // 
            lblLocalDrivingLicenseAppID.AutoSize = true;
            lblLocalDrivingLicenseAppID.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocalDrivingLicenseAppID.ForeColor = Color.Red;
            lblLocalDrivingLicenseAppID.Location = new Point(109, 245);
            lblLocalDrivingLicenseAppID.Name = "lblLocalDrivingLicenseAppID";
            lblLocalDrivingLicenseAppID.Size = new Size(23, 20);
            lblLocalDrivingLicenseAppID.TabIndex = 9;
            lblLocalDrivingLicenseAppID.Text = "??";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(566, 245);
            label6.Name = "label6";
            label6.Size = new Size(43, 20);
            label6.TabIndex = 8;
            label6.Text = "Trial:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(566, 283);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 7;
            label5.Text = "Date:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(566, 322);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 6;
            label4.Text = "Fees:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 322);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 5;
            label3.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 283);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 4;
            label2.Text = "D. Class:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(20, 245);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 3;
            label1.Text = "D.L.App.ID:";
            // 
            // lblUserMessage
            // 
            lblUserMessage.AutoSize = true;
            lblUserMessage.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserMessage.ForeColor = Color.Lime;
            lblUserMessage.Location = new Point(185, 213);
            lblUserMessage.Name = "lblUserMessage";
            lblUserMessage.Size = new Size(364, 20);
            lblUserMessage.TabIndex = 2;
            lblUserMessage.Text = "Cannot Sechule, Vision Test Should be Passed First.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(257, 173);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(202, 40);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Schedule Test";
            // 
            // pbTestTypeImage
            // 
            pbTestTypeImage.Image = Properties.Resources.car_test;
            pbTestTypeImage.Location = new Point(284, 28);
            pbTestTypeImage.Name = "pbTestTypeImage";
            pbTestTypeImage.Size = new Size(154, 142);
            pbTestTypeImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbTestTypeImage.TabIndex = 0;
            pbTestTypeImage.TabStop = false;
            // 
            // crlScheduleTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(gbTestType);
            Name = "crlScheduleTest";
            Size = new Size(771, 525);
            gbTestType.ResumeLayout(false);
            gbTestType.PerformLayout();
            gbRetakeTestInfo.ResumeLayout(false);
            gbRetakeTestInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox gbTestType;
        private PictureBox pbTestTypeImage;
        private Label lblUserMessage;
        private Label lblTitle;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblDrivingClass;
        private Label lblLocalDrivingLicenseAppID;
        private Label label6;
        private DateTimePicker dtpTestDate;
        private Label lblTrial;
        private Label lblFullName;
        private Label lblFees;
        private GroupBox gbRetakeTestInfo;
        private Label label7;
        private Label lblRetakeTestAppID;
        private Label lblTotalFees;
        private Label lblRetakeAppFees;
        private Label label9;
        private Label label8;
        private Button btnSave;
    }
}
