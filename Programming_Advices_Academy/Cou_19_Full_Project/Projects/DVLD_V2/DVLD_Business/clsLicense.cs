using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsLicense
    {
        public clsDriver driverInfo;

        public clsLicenseClass licenseClassInfo;

        public clsDetainedLicense detainedInfo { set; get; }

        public enum enMode { addNew = 0, update = 1 }
        public enMode mode = enMode.addNew;

        public enum enIssueReason { firstTime = 1, renew = 2, damagedReplacement = 3, lostReplacement = 4 }

        public int licenseID { set; get; }

        public int applicationID { set; get; }

        public int driverID { set; get; }

        public int licenseClass { set; get; }

        public DateTime issueDate { set; get; }

        public DateTime expirationDate { set; get; }

        public string notes { set; get; }

        public float paidFees { set; get; }

        public bool isActive { set; get; }

        public enIssueReason issueReason { set; get; }

        public string issueReasonText
        {
            get
            {
                return GetIssueReasonText(this.issueReason);
            }
        }

        public static string GetIssueReasonText(enIssueReason issueReason)
        {
            switch (issueReason)
            {
                case enIssueReason.firstTime:
                    return "First Time";

                case enIssueReason.renew:
                    return "Renew";

                case enIssueReason.damagedReplacement:
                    return "Damaged Replacement";

                case enIssueReason.lostReplacement:
                    return "Replacement for Lost";

                default:
                    return "First Time";
            }
        }

        public int createdByUserID { set; get; }

        public bool isDetained
        {
            get
            {
                return clsDetainedLicense.IsLicenseDetained(this.licenseID);
            }
        }

        public clsLicense()
        {
            this.licenseID = -1;
            this.applicationID = -1;
            this.driverID = -1;
            this.licenseClass = -1;
            this.issueDate = DateTime.Now;
            this.expirationDate = DateTime.Now;
            this.notes = "";
            this.paidFees = 0;
            this.isActive = true;
            this.issueReason = enIssueReason.firstTime;
            this.createdByUserID = -1;

            mode = enMode.addNew;

        }

        public clsLicense(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, string notes, float paidFees, bool isActive, enIssueReason issueReason, int createdByUserID)
        {
            this.licenseID = licenseID;
            this.applicationID = applicationID;
            this.driverID = driverID;
            this.licenseClass = licenseClass;
            this.issueDate = issueDate;
            this.expirationDate = expirationDate;
            this.notes = notes;
            this.paidFees = paidFees;
            this.isActive = isActive;
            this.issueReason = issueReason;
            this.createdByUserID = createdByUserID;

            this.driverInfo = clsDriver.FindByDriverID(this.driverID);
            this.licenseClassInfo = clsLicenseClass.Find(this.licenseClass);
            this.detainedInfo = clsDetainedLicense.FindByLicenseID(this.licenseID);

            mode = enMode.update;
        }

        private bool _AddNewLicense()
        {
            // Call DataAccess Layer.
            this.licenseID = clsLicenseData.AddNewLicense(this.applicationID, this.driverID, this.licenseClass, this.issueDate, this.expirationDate, this.notes, this.paidFees, this.isActive, (byte)this.issueReason, this.createdByUserID);

            return (licenseID != -1);
        }

        private bool _UpdateLicense()
        {
            // Call DataAccess Layer.

            return clsLicenseData.UpdateLicense(this.applicationID, this.licenseID, this.driverID, this.licenseClass, this.issueDate, this.expirationDate, this.notes, this.paidFees, this.isActive, (byte)this.issueReason, this.createdByUserID);
        }

        public static clsLicense Find(int licenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = "";
            float paidFees = 0;
            bool isActive = true;
            int createdByUserID = 1;
            byte issueReason = 1;

            if (clsLicenseData.GetLicenseInfoByID(licenseID, ref applicationID, ref driverID, ref licenseClass, ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLicense(licenseID, applicationID, driverID, licenseClass, issueDate, expirationDate, notes, paidFees, isActive, (enIssueReason)issueReason, createdByUserID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.addNew:
                    if (_AddNewLicense())
                    {
                        mode = enMode.update;

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.update:
                    return _UpdateLicense();
            }

            return false;
        }

        public static bool IsLicenseExistByPersonID(int personID, int licenseClassID)
        {
            return (clsLicenseData.GetActiveLicenseIDByPersonID(personID, licenseClassID) != -1);
        }

        public static int GetActiveLicenseIDByPersonID(int personID, int licenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(personID, licenseClassID);
        }

        public static DataTable GetDriverLicenses(int driverID)
        {
            return clsLicenseData.GetDriverLicenses(driverID);
        }

        public Boolean IsLicenseExpired()
        {
            return (this.expirationDate < DateTime.Now);
        }

        public bool DeactivateCurrentLicense()
        {
            return (clsLicenseData.DeactivateLicense(this.licenseID));
        }

        public int Detain(float fineFees, int createdByUserId)
        {
            clsDetainedLicense detainedLicense = new clsDetainedLicense();

            detainedLicense.licenseID = this.licenseID;
            detainedLicense.detainDate = DateTime.Now;
            detainedLicense.fineFees = Convert.ToSingle(fineFees);
            detainedLicense.createdByUserID = createdByUserID;

            if (!detainedLicense.Save())
            {
                return -1;
            }

            return detainedLicense.detainID;
        }

        public bool ReleaseDetainedLicense(int releasedByUserID, ref int applicationID)
        {
            // First Create Application.
            clsApplication application = new clsApplication();

            application.applicantPersonID = this.driverInfo.personID;
            application.applicationDate = DateTime.Now;
            application.applicationTypeID = (int)clsApplication.enApplicationType.releaseDetainedDrivingLicense;
            application.applicationStatus = clsApplication.enApplicationStatus.Completed;
            application.lastStatusDate = DateTime.Now;
            application.paidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.releaseDetainedDrivingLicense).fees;
            application.createdByUserID = releasedByUserID;

            if (!application.Save())
            {
                applicationID = -1;

                return false;
            }

            applicationID = application.applicationID;

            return this.detainedInfo.ReleaseDetainedLicense(releasedByUserID, application.applicationID);
        }

        public clsLicense RenewLicense()
        {
            // First Create Application.
            clsApplication application = new clsApplication();
            application.applicantPersonID = this.driverInfo.personID;
            application.applicationDate = DateTime.Now;
            application.applicationTypeID = (int)clsApplication.enApplicationType.renewDrivingLicense;
            application.applicationStatus = clsApplication.enApplicationStatus.Completed;
            application.lastStatusDate = DateTime.Now;
            application.paidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.renewDrivingLicense).fees;
            application.createdByUserID = createdByUserID;

            if (!application.Save())
            {
                return null;
            }

            clsLicense newLicense = new clsLicense();
            newLicense.applicationID = application.applicationID;
            newLicense.driverID = this.driverID;
            newLicense.licenseClass = this.licenseClass;
            newLicense.issueDate = DateTime.Now;

            int defaultValidityLength = this.licenseClassInfo.defaultValidityLength;

            newLicense.expirationDate = DateTime.Now.AddYears(defaultValidityLength);
            newLicense.notes = notes;
            newLicense.paidFees = this.licenseClassInfo.classFees;
            newLicense.isActive = true;
            newLicense.issueReason = clsLicense.enIssueReason.renew;
            newLicense.createdByUserID = createdByUserID;

            if (!newLicense.Save())
            {
                return null;
            }

            // We need to deactivate the old License.
            DeactivateCurrentLicense();

            return newLicense;
        }

        public clsLicense Replace(enIssueReason issueReason, int createdByUserID)
        {
            // First Create Application.
            clsApplication application = new clsApplication();

            application.applicantPersonID = this.driverInfo.personID;
            application.applicationDate = DateTime.Now;

            application.applicationTypeID = (issueReason == enIssueReason.damagedReplacement) ?
                (int)clsApplication.enApplicationType.replaceDamagedDrivingLicense :
                (int)clsApplication.enApplicationType.replaceLostDrivingLicense;

            application.applicationStatus = clsApplication.enApplicationStatus.Completed;
            application.lastStatusDate = DateTime.Now;
            application.paidFees = clsApplicationType.Find(application.applicationTypeID).fees;
            application.createdByUserID = createdByUserID;

            if (!application.Save())
            {
                return null;
            }

            clsLicense newLicense = new clsLicense();

            newLicense.applicationID = application.applicationID;
            newLicense.driverID = this.driverID;
            newLicense.licenseClass = this.licenseClass;
            newLicense.issueDate = DateTime.Now;
            newLicense.expirationDate = this.expirationDate;
            newLicense.notes = this.notes;
            newLicense.paidFees = 0; // No fees for the license because it's a replacement.
            newLicense.isActive = true;
            newLicense.issueReason = issueReason;
            newLicense.createdByUserID = createdByUserID;

            if (!newLicense.Save())
            {
                return null;
            }

            // We need to deactivate the old License.
            DeactivateCurrentLicense();

            return newLicense;
        }
    }
}
