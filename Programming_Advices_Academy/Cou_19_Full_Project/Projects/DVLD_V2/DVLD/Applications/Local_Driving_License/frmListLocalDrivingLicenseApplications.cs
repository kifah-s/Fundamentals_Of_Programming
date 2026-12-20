using DVLD_Business;
using System.Data;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        private DataTable _dtAllLocalDrivingLicenseApplications;

        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();

            dgvLocalDrivingLicenseApplications.DataSource = _dtAllLocalDrivingLicenseApplications;

            lblRecordsCount.Text = _dtAllLocalDrivingLicenseApplications.Rows.Count.ToString();

            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {
                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 120;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 300;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 350;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 170;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Tests";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 150;
            }

            cbFilterBy.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";

            lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string filterColumn = "";

            // Map Selected Filter to real Column name.
            switch (cbFilterBy.Text)
            {
                case "L.D.L.AppID":
                    filterColumn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    filterColumn = "NationalNo";
                    break;

                case "Full Name":
                    filterColumn = "FullName";
                    break;

                case "Status":
                    filterColumn = "Status";
                    break;

                default:
                    filterColumn = "None";
                    break;
            }

            // Reset the filters in case nothing selected or filter value contains nothing.
            if (txtFilterValue.Text.Trim() == "" || filterColumn == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";

                lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

                return;
            }

            if (filterColumn == "LocalDrivingLicenseApplicationID")
            {
                // In this case we deal with integer not string.
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", filterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", filterColumn, txtFilterValue.Text.Trim());
            }

            lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // We allow number incase L.D.L.AppID id is selected.
            if (cbFilterBy.Text == "L.D.L.AppID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        /*******************vistionTestToolStripMenuItem_Click**************************
        private void vistionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsTestAppointment appointment = clsTestAppointment.GetLastTestAppointment(localDrivingLicenseApplicationID,clsTestType.enTestType.visionTest);

            if (appointment == null)
            {
                MessageBox.Show("No Vision Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            //frmTakeTest frm = new frmTakeTest(appointment.testAppointmentID, clsTestType.enTestType.visionTest);

            //frm.ShowDialog();
        }
        */

        /***************writtenTestToolStripMenuItem_Click**************************
        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            if (!clsLocalDrivingLicenseApplication.DoesPassTestType(localDrivingLicenseApplicationID, clsTestType.enTestType.visionTest))
            {
                MessageBox.Show("Person Should Pass the Vision Test First!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            clsTestAppointment appointment = clsTestAppointment.GetLastTestAppointment(localDrivingLicenseApplicationID, clsTestType.enTestType.writtenTest);

            if (appointment == null)
            {
                MessageBox.Show("No Written Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            //frmTakeTest frm = new frmTakeTest(appointment.testAppointmentID, clsTestType.enTestType.writtenTest);

            //frm.ShowDialog();
        }
        */

        /*******************streetTestToolStripMenuItem_Click*******************
        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            if (!clsLocalDrivingLicenseApplication.DoesPassTestType(localDrivingLicenseApplicationID, clsTestType.enTestType.writtenTest))
            {
                MessageBox.Show("Person Should Pass the Written Test First!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            clsTestAppointment appointment = clsTestAppointment.GetLastTestAppointment(localDrivingLicenseApplicationID, clsTestType.enTestType.streetTest);

            if (appointment == null)
            {
                MessageBox.Show("No Street Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }


            //frmTakeTest frm = new frmTakeTest(appointment.testAppointmentID, clsTestType.enTestType.streetTest);

            //frm.ShowDialog();
        }
        */

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();

            frm.ShowDialog();

            // Refresh.
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void cmsApplications_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localDrivingLicenseApplicationID);

            int totalPassedTests = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[5].Value;

            bool licenseExists = localDrivingLicenseApplication.IsLicenseIssued();

            //Enabled only if person passed all tests and Does not have license.
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (totalPassedTests == 3) && !licenseExists;

            showLicenseToolStripMenuItem.Enabled = licenseExists;

            editApplicationToolStripMenuItem.Enabled = !licenseExists && (localDrivingLicenseApplication.applicationStatus == clsApplication.enApplicationStatus.New);

            scheduleTestsToolStripMenuItem.Enabled = !licenseExists;

            // Enable / Disable Cancel Menu Item
            // We only cancel the applications with status = new.
            cancelApplicationToolStripMenuItem.Enabled = (localDrivingLicenseApplication.applicationStatus == clsApplication.enApplicationStatus.New);

            //Enable/Disable Delete Menu Item
            //We only allow delete incase the application status is new not complete or Cancelled.
            deleteApplicationToolStripMenuItem.Enabled = (localDrivingLicenseApplication.applicationStatus == clsApplication.enApplicationStatus.New);

            //Enable Disable Schedule menu and it's sub menu.
            bool passedVisionTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.visionTest);
            bool passedWrittenTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.writtenTest);
            bool passedStreetTest = localDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.streetTest);

            scheduleTestsToolStripMenuItem.Enabled = (!passedVisionTest || !passedWrittenTest || !passedStreetTest) && (localDrivingLicenseApplication.applicationStatus == clsApplication.enApplicationStatus.New);

            if (scheduleTestsToolStripMenuItem.Enabled)
            {
                // To Allow schedule vision test, Person must not passed the same test before.
                scheduleVisionTestToolStripMenuItem.Enabled = !passedVisionTest;

                // To Allow Schedule written test, Person must pass the vision test and must not passed the same test before.
                scheduleWrittenTestToolStripMenuItem.Enabled = passedVisionTest && !passedWrittenTest;

                // To Allow Schedule street test, Person must pass the vision * written tests, and must not passed the same test before.
                scheduleStreetTestToolStripMenuItem.Enabled = passedVisionTest && passedWrittenTest && !passedStreetTest;
            }
        }

        private void _ScheduleTest(clsTestType.enTestType testType)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            //frmListTestAppointments frm = new frmListTestAppointments(localDrivingLicenseApplicationID, testType);

            //frm.ShowDialog();

            // Refresh.
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        // StripMenu ..
        //-----------------------------------------------------------------------------------------------
        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            // Refresh.
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication(localDrivingLicenseApplicationID);

            frm.ShowDialog();

            // Refresh.
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication != null)
            {
                if (localDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the form again.
                    frmListLocalDrivingLicenseApplications_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not delete application, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication != null)
            {
                if (localDrivingLicenseApplication.SetCancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the form again.
                    frmListLocalDrivingLicenseApplications_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not cancel application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // _ScheduleTest(clsTestType.enTestType.visionTest);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // _ScheduleTest(clsTestType.enTestType.writtenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // _ScheduleTest(clsTestType.enTestType.streetTest);
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            // frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime(localDrivingLicenseApplicationID);

            // frm.ShowDialog();

            // Refresh.
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            int licenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localDrivingLicenseApplicationID).GetActiveLicenseID();

            if (licenseID != -1)
            {
                //frmShowLicenseInfo frm = new frmShowLicenseInfo(licenseID);

                //frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not ready yet.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);

            int localDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(localDrivingLicenseApplicationID);

            //frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDrivingLicenseApplication.applicantPersonID);

            //frm.ShowDialog();
        }
    }
}
