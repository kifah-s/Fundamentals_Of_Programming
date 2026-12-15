using DVLD.Global_Classes;
using DVLD.People;
using DVLD_Business;

namespace DVLD.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private clsApplication _Application;

        private int _applicationID = -1;

        public int applicationID
        {
            get
            {
                return _applicationID;
            }
        }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void ResetApplicationInfo()
        {
            _applicationID = -1;

            lblApplicationID.Text = "????";
            lblStatus.Text = "????";
            lblType.Text = "????";
            lblFees.Text = "????";
            lblApplicant.Text = "????";
            lblDate.Text = "????";
            lblStatusDate.Text = "????";
            lblCreatedByUser.Text = "????";
        }

        private void _FillApplicationInfo()
        {
            _applicationID = _Application.applicationID;
            lblApplicationID.Text = _Application.applicationID.ToString();
            lblStatus.Text = _Application.statusText;
            lblType.Text = _Application.applicationTypeInfo.title;
            lblFees.Text = _Application.paidFees.ToString();
            lblApplicant.Text = _Application.applicantFullName;
            lblDate.Text = clsFormat.DateToShort(_Application.applicationDate);
            lblStatusDate.Text = clsFormat.DateToShort(_Application.lastStatusDate);
            lblCreatedByUser.Text = _Application.createdByUserInfo.userName;
        }

        public void LoadApplicationInfo(int applicationID)
        {
            _Application = clsApplication.FindBaseApplication(applicationID);

            if (_Application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + applicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                _FillApplicationInfo();
            }
        }

        private void btnViewPersonInfo_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo(_Application.applicantPersonID);
            frm.ShowDialog();

            // Refresh.
            LoadApplicationInfo(_applicationID);
        }
    }
}
