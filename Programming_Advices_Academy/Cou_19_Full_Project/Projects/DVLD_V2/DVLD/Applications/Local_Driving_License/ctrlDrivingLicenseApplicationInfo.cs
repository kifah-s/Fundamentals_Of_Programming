using DVLD_Business;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        private int _localDrivingLicenseApplicationID = -1;

        public int localDrivingLicenseApplicationID
        {
            get
            {
                return _localDrivingLicenseApplicationID;
            }
        }

        private int _licenseID;

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        private void _ResetLocalDrivingLicenseApplicationInfo()
        {
            _localDrivingLicenseApplicationID = -1;
            lblLocalDrivingLicenseApplicationID.Text = "????";
            lblAppliedFor.Text = "????";

            ctrlApplicationBasicInfo1.ResetApplicationInfo();
        }

        private void _FillLocalDrivingLicenseApplicationInfo()
        {
            _licenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();

            // Incase there is license enable the show link.
            btnShowLicenseInfo.Enabled = (_licenseID != -1);

            lblLocalDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.localDrivingLicenseApplicationID.ToString();
            lblAppliedFor.Text = clsLicenseClass.Find(_LocalDrivingLicenseApplication.licenseClassID).className;
            lblPassedTests.Text = _LocalDrivingLicenseApplication.GetPassedTestCount().ToString() + "/3";
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingLicenseApplication.applicationID);
        }

        public void LoadApplicationInfoByLocalDrivingAppID(int localDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();

                MessageBox.Show("No Application with ApplicationID = " + localDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }

        public void LoadApplicationInfoByApplicationID(int applicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(applicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();

                MessageBox.Show("No Application with ApplicationID = " + localDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }

        private void btnShowLicenseInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //frmShowLicenseInfo frm = new frmShowLicenseInfo(_LocalDrivingLicenseApplication.GetActiveLicenseID());
            //frm.ShowDialog();
        }
    }
}
