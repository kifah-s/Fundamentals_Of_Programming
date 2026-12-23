using DVLD_Business;

namespace DVLD.Tests
{
    public partial class frmScheduleTest : Form
    {
        private int _localDrivingLicenseApplicationID = -1;

        private clsTestType.enTestType _testTypeID = clsTestType.enTestType.visionTest;

        private int _appointmentID = -1;

        public frmScheduleTest(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID, int appointmentID = -1)
        {
            InitializeComponent();

            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _testTypeID = testTypeID;
            _appointmentID = appointmentID;
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.testTypeID = _testTypeID;
            ctrlScheduleTest1.LoadInfo(_localDrivingLicenseApplicationID, _appointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
