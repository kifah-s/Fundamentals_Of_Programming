using DVLD.Global_Classes;
using DVLD_Business;

namespace DVLD.Tests
{
    public partial class frmTakeTest : Form
    {
        private int _appointmentID;

        private clsTestType.enTestType _testType;

        private int _testID = -1;

        private clsTest _test;

        public frmTakeTest(int appointmentID, clsTestType.enTestType testType)
        {
            InitializeComponent();

            _appointmentID = appointmentID;
            _testType = testType;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.testTypeID = _testType;

            ctrlScheduledTest1.LoadInfo(_appointmentID);

            if (ctrlScheduledTest1.testAppointmentID == -1)
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }

            int _testID = ctrlScheduledTest1.testID;
            if (_testID != -1)
            {
                _test = clsTest.Find(_testID);

                if (_test.testResult)
                {
                    rbPass.Checked = true;
                }
                else
                {
                    rbFail.Checked = true;
                    txtNotes.Text = _test.notes;
                }
            }
            else
            {
                _test = new clsTest();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save?.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            _test.testAppointmentID = _appointmentID;
            _test.testResult = rbPass.Checked;
            _test.notes = txtNotes.Text.Trim();
            _test.createdByUserID = clsGlobal.currentUser.userID;

            if (_test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
