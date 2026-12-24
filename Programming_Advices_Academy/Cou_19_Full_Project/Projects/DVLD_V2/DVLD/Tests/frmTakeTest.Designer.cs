namespace DVLD.Tests
{
    partial class frmTakeTest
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
            ctrlScheduledTest1 = new DVLD.Tests.Controls.ctrlScheduledTest();
            label1 = new Label();
            rbPass = new RadioButton();
            rbFail = new RadioButton();
            lblUserMessage = new Label();
            label2 = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // ctrlScheduledTest1
            // 
            ctrlScheduledTest1.BackColor = Color.White;
            ctrlScheduledTest1.Location = new Point(0, 0);
            ctrlScheduledTest1.Name = "ctrlScheduledTest1";
            ctrlScheduledTest1.Size = new Size(640, 376);
            ctrlScheduledTest1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 379);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 1;
            label1.Text = "Result:";
            // 
            // rbPass
            // 
            rbPass.AutoSize = true;
            rbPass.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbPass.Location = new Point(76, 380);
            rbPass.Name = "rbPass";
            rbPass.Size = new Size(53, 21);
            rbPass.TabIndex = 2;
            rbPass.TabStop = true;
            rbPass.Text = "Pass";
            rbPass.UseVisualStyleBackColor = true;
            // 
            // rbFail
            // 
            rbFail.AutoSize = true;
            rbFail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbFail.Location = new Point(135, 380);
            rbFail.Name = "rbFail";
            rbFail.Size = new Size(48, 21);
            rbFail.TabIndex = 3;
            rbFail.TabStop = true;
            rbFail.Text = "Fail";
            rbFail.UseVisualStyleBackColor = true;
            // 
            // lblUserMessage
            // 
            lblUserMessage.AutoSize = true;
            lblUserMessage.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserMessage.ForeColor = Color.Lime;
            lblUserMessage.Location = new Point(208, 379);
            lblUserMessage.Name = "lblUserMessage";
            lblUserMessage.Size = new Size(219, 20);
            lblUserMessage.TabIndex = 4;
            lblUserMessage.Text = "You cannot change the results";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 411);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 5;
            label2.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(74, 417);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(552, 113);
            txtNotes.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(512, 536);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 32);
            btnSave.TabIndex = 29;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Red;
            btnClose.Location = new Point(76, 536);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 32);
            btnClose.TabIndex = 28;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // frmTakeTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(644, 575);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(txtNotes);
            Controls.Add(label2);
            Controls.Add(lblUserMessage);
            Controls.Add(rbFail);
            Controls.Add(rbPass);
            Controls.Add(label1);
            Controls.Add(ctrlScheduledTest1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmTakeTest";
            Text = "Take Test";
            Load += frmTakeTest_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.ctrlScheduledTest ctrlScheduledTest1;
        private Label label1;
        private RadioButton rbPass;
        private RadioButton rbFail;
        private Label lblUserMessage;
        private Label label2;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnClose;
    }
}