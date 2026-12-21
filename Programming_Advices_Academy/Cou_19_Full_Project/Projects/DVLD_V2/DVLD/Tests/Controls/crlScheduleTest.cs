using DVLD.Global_Classes;
using DVLD.Properties;
using DVLD_Business;

namespace DVLD.Tests.Controls
{
    public partial class crlScheduleTest : UserControl
    {
        public enum enMode { addNew = 0, update = 1 };
        private enMode _mode = enMode.addNew;

        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1 };
        private enCreationMode _creationMode = enCreationMode.FirstTimeSchedule;

        private clsTestType.enTestType _testTypeID = clsTestType.enTestType.visionTest;

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _localDrivingLicenseApplicationID;

        private clsTestAppointment _TestAppointment;
        private int _testAppointmentID = -1;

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

        public void LoadInfo(int localDrivingLicenseApplicationID, int appointmentID = -1)
        {
            // If no appointment id this means AddNew mode otherwise it's update mode.
            if (appointmentID == -1)
            {
                _mode = enMode.addNew;
            }
            else
            {
                _mode = enMode.update;
            }

            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _testAppointmentID = appointmentID;
            //_localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_localDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _localDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnSave.Enabled = false;

                return;
            }

            // Decide if the creation mode is retake test or not based if the person attended this test before.
            if (_LocalDrivingLicenseApplication.DoesAttendTestType(_testTypeID))
            {
                _creationMode = enCreationMode.RetakeTestSchedule;
            }
            else
            {
                _creationMode = enCreationMode.FirstTimeSchedule;
            }

            if (_creationMode == enCreationMode.RetakeTestSchedule)
            {
                lblRetakeAppFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.retakeTest).fees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppID.Text = "0";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTitle.Text = "Schedule Test";
                lblRetakeAppFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
            }

            lblLocalDrivingLicenseAppID.Text = _LocalDrivingLicenseApplication.localDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.className;
            lblFullName.Text = _LocalDrivingLicenseApplication.personFullName;

            // This will show the trials for this test before.
            lblTrial.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_testTypeID).ToString();

            if (_mode == enMode.addNew)
            {
                lblFees.Text = clsTestType.Find(_testTypeID).fees.ToString();
                dtpTestDate.MinDate = DateTime.Now;
                lblRetakeTestAppID.Text = "N/A";
                _TestAppointment = new clsTestAppointment();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                {
                    return;
                }
            }

            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblRetakeAppFees.Text)).ToString();

            if (!_HandleActiveTestAppointmentConstraint())
            {
                return;
            }

            if (!_HandleAppointmentLockedConstraint())
            {
                return;
            }

            if (!_HandlePreviousTestConstraint())
            {
                return;
            }

        }

        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointment.Find(_testAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No Appointment with ID = " + _testAppointmentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnSave.Enabled = false;

                return false;
            }

            lblFees.Text = _TestAppointment.paidFees.ToString();

            // We compare the current date with the appointment date to set the min date.
            if (DateTime.Compare(DateTime.Now, _TestAppointment.appointmentDate) < 0)
            {
                dtpTestDate.MinDate = DateTime.Now;
            }
            else
            {
                dtpTestDate.MinDate = _TestAppointment.appointmentDate;
            }

            dtpTestDate.Value = _TestAppointment.appointmentDate;

            if (_TestAppointment.retakeTestApplicationID == -1)
            {
                lblRetakeAppFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
            }
            else
            {
                lblRetakeAppFees.Text = _TestAppointment.retakeTestAppInfo.paidFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppID.Text = _TestAppointment.retakeTestApplicationID.ToString();
            }

            return true;
        }

        private bool _HandleActiveTestAppointmentConstraint()
        {
            if (_mode == enMode.addNew && clsLocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_localDrivingLicenseApplicationID, _testTypeID))
            {
                lblUserMessage.Text = "Person Already have an active appointment for this test";
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;

                return false;
            }

            return true;
        }

        private bool _HandleAppointmentLockedConstraint()
        {
            // If appointment is locked that means the person already sat for this test,
            // We cannot update locked appointment.
            if (_TestAppointment.isLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "Person already sat for the test, appointment locked.";
                dtpTestDate.Enabled = false;
                btnSave.Enabled = false;

                return false;
            }
            else
            {
                lblUserMessage.Visible = false;
            }

            return true;
        }

        private bool _HandlePreviousTestConstraint()
        {
            // We need to make sure that this person passed the previous required test before apply to the new test.
            // Person cannot apply for written test unless s/he passes the vision test.
            // Person cannot apply for street test unless s/he passes the written test.
            switch (testTypeID)
            {
                case clsTestType.enTestType.visionTest:
                    {
                        // In this case no required previous test to pass.
                        lblUserMessage.Visible = false;

                        return true;
                    }

                case clsTestType.enTestType.writtenTest:
                    {
                        // Written Test, you cannot schedule it before person passes the vision test.
                        // We check if pass vision test 1.
                        if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.visionTest))
                        {
                            lblUserMessage.Text = "Cannot Schedule, Vision Test should be passed first";
                            lblUserMessage.Visible = true;
                            btnSave.Enabled = false;
                            dtpTestDate.Enabled = false;

                            return false;
                        }
                        else
                        {
                            lblUserMessage.Visible = false;
                            btnSave.Enabled = true;
                            dtpTestDate.Enabled = true;
                        }

                        return true;
                    }

                case clsTestType.enTestType.streetTest:
                    {
                        // Street Test, you cannot schedule it before person passes the written test.
                        // We check if pass Written 2.
                        if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.writtenTest))
                        {
                            lblUserMessage.Text = "Cannot Schedule, Written Test should be passed first";
                            lblUserMessage.Visible = true;
                            btnSave.Enabled = false;
                            dtpTestDate.Enabled = false;

                            return false;
                        }
                        else
                        {
                            lblUserMessage.Visible = false;
                            btnSave.Enabled = true;
                            dtpTestDate.Enabled = true;
                        }

                        return true;
                    }
            }

            return true;
        }

        private bool _HandleRetakeApplication()
        {
            // This will decide to create a separate application for retake test or not.
            // And will create it if needed , then it will link it to the appointment.
            if (_mode == enMode.addNew && _creationMode == enCreationMode.RetakeTestSchedule)
            {
                // Incase the mode is add new and creation mode is retake test we should create a seperate application for it.
                // Then we link it with the appointment.

                // First Create Application.
                clsApplication Application = new clsApplication();
                Application.applicantPersonID = _LocalDrivingLicenseApplication.applicantPersonID;
                Application.applicationDate = DateTime.Now;
                Application.applicationTypeID = (int)clsApplication.enApplicationType.retakeTest;
                Application.applicationStatus = clsApplication.enApplicationStatus.Completed;
                Application.lastStatusDate = DateTime.Now;
                Application.paidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.retakeTest).fees;
                Application.createdByUserID = clsGlobal.currentUser.userID;

                if (!Application.Save())
                {
                    _TestAppointment.retakeTestApplicationID = -1;

                    MessageBox.Show("Failed to Create application", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return false;
                }

                _TestAppointment.retakeTestApplicationID = Application.applicationID;
            }

            return true;
        }

        public crlScheduleTest()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
            {
                return;
            }

            _TestAppointment.testTypeID = _testTypeID;
            _TestAppointment.localDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.localDrivingLicenseApplicationID;
            _TestAppointment.appointmentDate = dtpTestDate.Value;
            _TestAppointment.paidFees = Convert.ToSingle(lblFees.Text);
            _TestAppointment.createdByUserID = clsGlobal.currentUser.userID;

            if (_TestAppointment.Save())
            {
                _mode = enMode.update;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
