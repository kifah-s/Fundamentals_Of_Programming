using DVLD.Global_Classes;
using DVLD.Properties;
using DVLD_Business;

namespace DVLD.Tests.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        private clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;

        private clsTestAppointment _testAppointment;


        private clsTestType.enTestType _testTypeID;

        public clsTestType.enTestType testTypeID
        {
            get
            {
                return _testTypeID;
            }
            set
            {
                _testTypeID = value;

                switch (_testTypeID)
                {
                    case clsTestType.enTestType.visionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestTypeImage.Image = Resources.vision_test;

                            break;
                        }

                    case clsTestType.enTestType.writtenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestTypeImage.Image = Resources.written_test;

                            break;
                        }
                    case clsTestType.enTestType.streetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pbTestTypeImage.Image = Resources.car_test;

                            break;
                        }
                }
            }
        }


        private int _testID = -1;

        public int testID
        {
            get
            {
                return _testID;
            }
        }


        private int _testAppointmentID = -1;

        public int testAppointmentID
        {
            get
            {
                return _testAppointmentID;
            }
        }


        private int _localDrivingLicenseApplicationID = -1;


        public void LoadInfo(int testAppointmentID)
        {
            _testAppointmentID = testAppointmentID;

            _testAppointment = clsTestAppointment.Find(_testAppointmentID);

            // Incase we did not find any appointment.
            if (_testAppointment == null)
            {
                MessageBox.Show("Error: No  Appointment ID = " + _testAppointmentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _testAppointmentID = -1;

                return;
            }

            _testID = _testAppointment.testID;
            _localDrivingLicenseApplicationID = _testAppointment.localDrivingLicenseApplicationID;
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_localDrivingLicenseApplicationID);

            if (_localDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _localDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblLocalDrivingLicenseAppID.Text = _localDrivingLicenseApplication.localDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _localDrivingLicenseApplication.LicenseClassInfo.className;
            lblFullName.Text = _localDrivingLicenseApplication.personFullName;
            // This will show the trials for this test before.
            lblTrial.Text = _localDrivingLicenseApplication.TotalTrialsPerTest(_testTypeID).ToString();
            lblDate.Text = clsFormat.DateToShort(_testAppointment.appointmentDate);
            lblFees.Text = _testAppointment.paidFees.ToString();
            lblTestID.Text = (_testAppointment.testID == -1) ? "Not Taken Yet" : _testAppointment.testID.ToString();
        }


        public ctrlScheduledTest()
        {
            InitializeComponent();
        }
    }
}
