using DVLD.Global_Classes;
using DVLD_Business;
using System.Data;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        public enum enMode { addNew = 0, update = 1 }
        private enMode _mode;

        private int _localDrivingLicenseApplicationID = -1;

        private int _selectedPersonID = -1;

        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();

            _mode = enMode.addNew;
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();

            _mode = enMode.update;

            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }

        private void _ResetDefaultValues()
        {
            // This will initialize the reset the default values.
            _FillLicenseClassesInComboBox();

            if (_mode == enMode.addNew)
            {
                lblTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                ctrlPersonCardWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;
                cbLicenseClass.SelectedIndex = 2;
                lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.newDrivingLicense).fees.ToString();
                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedByUser.Text = clsGlobal.currentUser.userName;
            }
            else
            {
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void _LoadData()
        {
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_localDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application with ID = " + _localDrivingLicenseApplicationID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                this.Close();

                return;
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.applicantPersonID);

            lblLocalDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.localDrivingLicenseApplicationID.ToString();

            lblApplicationDate.Text = clsFormat.DateToShort(_LocalDrivingLicenseApplication.applicationDate);

            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClass.Find(_LocalDrivingLicenseApplication.licenseClassID).className);

            lblFees.Text = _LocalDrivingLicenseApplication.paidFees.ToString();

            lblCreatedByUser.Text = clsUser.FindByUserID(_LocalDrivingLicenseApplication.createdByUserID).userName;
        }

        private void DataBackEvent(Object sender, int personID)
        {
            // Handle the data received.
            _selectedPersonID = personID;
            ctrlPersonCardWithFilter1.LoadPersonInfo(personID);
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_mode == enMode.update)
            {
                _LoadData();
            }
        }

        private void btnApplicationInfoNext_Click(object sender, EventArgs e)
        {
            // Update mode.
            if (_mode == enMode.update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];

                return;
            }

            // Incase of add new mode.
            if (ctrlPersonCardWithFilter1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
            }
            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);

                ctrlPersonCardWithFilter1.FilterFocus();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                // Here we don't continue because the form is not valid.
                MessageBox.Show("Some fields are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            int licenseClassID = clsLicenseClass.Find(cbLicenseClass.Text).licenseClassID;

            int activeApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(_selectedPersonID, clsApplication.enApplicationType.newDrivingLicense, licenseClassID);

            if (activeApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id: " + activeApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                cbLicenseClass.Focus();

                return;
            }

            // Check if user already have issued license of the same driving  class.
            if (clsLicense.IsLicenseExistByPersonID(ctrlPersonCardWithFilter1.PersonID, licenseClassID))
            {
                MessageBox.Show("Person already have a license with the same applied driving class, Choose different driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _LocalDrivingLicenseApplication.applicantPersonID = ctrlPersonCardWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.applicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.applicationTypeID = 1;
            _LocalDrivingLicenseApplication.applicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.lastStatusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.paidFees = Convert.ToSingle(lblFees.Text);
            _LocalDrivingLicenseApplication.createdByUserID = clsGlobal.currentUser.userID;
            _LocalDrivingLicenseApplication.licenseClassID = licenseClassID;

            if (_LocalDrivingLicenseApplication.Save())
            {
                lblLocalDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.localDrivingLicenseApplicationID.ToString();

                // Change form mode to update.
                _mode = enMode.update;

                lblTitle.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ctrlPersonCardWithFilter1_onPersonSelected(int obj)
        {
            _selectedPersonID = obj;
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
