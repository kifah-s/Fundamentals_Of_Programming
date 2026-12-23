namespace DVLD.Applications.Local_Driving_License
{
    partial class ctrlDrivingLicenseApplicationInfo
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
            ctrlApplicationBasicInfo1 = new DVLD.Applications.Controls.ctrlApplicationBasicInfo();
            groupBox1 = new GroupBox();
            btnShowLicenseInfo = new Button();
            lblPassedTests = new Label();
            lblAppliedFor = new Label();
            lblLocalDrivingLicenseApplicationID = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlApplicationBasicInfo1
            // 
            ctrlApplicationBasicInfo1.Location = new Point(3, 153);
            ctrlApplicationBasicInfo1.Name = "ctrlApplicationBasicInfo1";
            ctrlApplicationBasicInfo1.Size = new Size(868, 180);
            ctrlApplicationBasicInfo1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(btnShowLicenseInfo);
            groupBox1.Controls.Add(lblPassedTests);
            groupBox1.Controls.Add(lblAppliedFor);
            groupBox1.Controls.Add(lblLocalDrivingLicenseApplicationID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(3, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(868, 135);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Driving License Application Info";
            // 
            // btnShowLicenseInfo
            // 
            btnShowLicenseInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnShowLicenseInfo.BackColor = Color.Transparent;
            btnShowLicenseInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowLicenseInfo.Location = new Point(647, 90);
            btnShowLicenseInfo.Name = "btnShowLicenseInfo";
            btnShowLicenseInfo.Size = new Size(215, 30);
            btnShowLicenseInfo.TabIndex = 21;
            btnShowLicenseInfo.Text = "Show License Info";
            btnShowLicenseInfo.UseVisualStyleBackColor = false;
            btnShowLicenseInfo.Click += btnShowLicenseInfo_Click;
            // 
            // lblPassedTests
            // 
            lblPassedTests.AutoSize = true;
            lblPassedTests.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassedTests.Location = new Point(176, 98);
            lblPassedTests.Name = "lblPassedTests";
            lblPassedTests.Size = new Size(15, 17);
            lblPassedTests.TabIndex = 7;
            lblPassedTests.Text = "0";
            // 
            // lblAppliedFor
            // 
            lblAppliedFor.AutoSize = true;
            lblAppliedFor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppliedFor.Location = new Point(176, 64);
            lblAppliedFor.Name = "lblAppliedFor";
            lblAppliedFor.Size = new Size(32, 17);
            lblAppliedFor.TabIndex = 6;
            lblAppliedFor.Text = "????";
            // 
            // lblLocalDrivingLicenseApplicationID
            // 
            lblLocalDrivingLicenseApplicationID.AutoSize = true;
            lblLocalDrivingLicenseApplicationID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLocalDrivingLicenseApplicationID.Location = new Point(176, 34);
            lblLocalDrivingLicenseApplicationID.Name = "lblLocalDrivingLicenseApplicationID";
            lblLocalDrivingLicenseApplicationID.Size = new Size(32, 17);
            lblLocalDrivingLicenseApplicationID.TabIndex = 5;
            lblLocalDrivingLicenseApplicationID.Text = "????";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 98);
            label3.Name = "label3";
            label3.Size = new Size(89, 17);
            label3.TabIndex = 4;
            label3.Text = "Passed Tests:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 64);
            label1.Name = "label1";
            label1.Size = new Size(133, 17);
            label1.TabIndex = 3;
            label1.Text = "Applied For License:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 34);
            label2.Name = "label2";
            label2.Size = new Size(79, 17);
            label2.TabIndex = 2;
            label2.Text = "D.L.App ID:";
            // 
            // ctrlDrivingLicenseApplicationInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(groupBox1);
            Controls.Add(ctrlApplicationBasicInfo1);
            Name = "ctrlDrivingLicenseApplicationInfo";
            Size = new Size(884, 346);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Controls.ctrlApplicationBasicInfo ctrlApplicationBasicInfo1;
        private GroupBox groupBox1;
        private Label lblLocalDrivingLicenseApplicationID;
        private Label label3;
        private Label label1;
        private Label label2;
        private Label lblPassedTests;
        private Label lblAppliedFor;
        private Button btnShowLicenseInfo;
    }
}
