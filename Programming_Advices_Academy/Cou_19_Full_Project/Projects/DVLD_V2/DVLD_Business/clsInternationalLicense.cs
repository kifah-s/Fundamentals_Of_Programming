using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsInternationalLicense : clsApplication
    {
        public clsDriver driverInfo;

        public enum enMode { addNew = 0, update = 1 };
        public enMode mode = enMode.addNew;

        public int internationalLicenseID { set; get; }

        public int driverID { set; get; }

        public int issuedUsingLocalLicenseID { set; get; }

        public DateTime issueDate { set; get; }

        public DateTime expirationDate { set; get; }

        public bool isActive { set; get; }

        public clsInternationalLicense()
        {
            // Here we set the application type to New International License.
            this.applicationTypeID = (int)clsApplication.enApplicationType.newInternationalLicense;
            this.internationalLicenseID = -1;
            this.driverID = -1;
            this.issuedUsingLocalLicenseID = -1;
            this.issueDate = DateTime.Now;
            this.expirationDate = DateTime.Now;
            this.isActive = true;

            mode = enMode.addNew;
        }

        public clsInternationalLicense(int applicationID, int applicantPersonID, DateTime applicationDate, enApplicationStatus applicationStatus, DateTime lastStatusDate, float paidFees, int createdByUserID, int internationalLicenseID, int driverID, int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate, bool isActive)
        {
            // This is for the base class.
            base.applicationID = applicationID;
            base.applicantPersonID = applicantPersonID;
            base.applicationDate = applicationDate;
            base.applicationTypeID = (int)clsApplication.enApplicationType.newInternationalLicense;
            base.applicationStatus = applicationStatus;
            base.lastStatusDate = lastStatusDate;
            base.paidFees = paidFees;
            base.createdByUserID = createdByUserID;

            this.internationalLicenseID = internationalLicenseID;
            this.applicationID = applicationID;
            this.driverID = driverID;
            this.issuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.issueDate = issueDate;
            this.expirationDate = expirationDate;
            this.isActive = isActive;
            this.createdByUserID = createdByUserID;

            this.driverInfo = clsDriver.FindByDriverID(this.driverID);

            mode = enMode.update;
        }

        private bool _AddNewInternationalLicense()
        {
            // Call DataAccess Layer.
            this.internationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(this.applicationID, this.driverID, this.issuedUsingLocalLicenseID, this.issueDate, this.expirationDate, this.isActive, this.createdByUserID);

            return (this.internationalLicenseID != -1);
        }

        private bool _UpdateInternationalLicense()
        {
            // Call DataAccess Layer.
            return clsInternationalLicenseData.UpdateInternationalLicense(this.internationalLicenseID, this.applicationID, this.driverID, this.issuedUsingLocalLicenseID, this.issueDate, this.expirationDate, this.isActive, this.createdByUserID);
        }

        public static clsInternationalLicense Find(int internationalLicenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int issuedUsingLocalLicenseID = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            bool isActive = true;
            int createdByUserID = 1;

            if (clsInternationalLicenseData.GetInternationalLicenseInfoByID(internationalLicenseID, ref applicationID, ref driverID, ref issuedUsingLocalLicenseID, ref issueDate, ref expirationDate, ref isActive, ref createdByUserID))
            {
                // Now we find the base application.
                clsApplication application = clsApplication.FindBaseApplication(applicationID);

                return new clsInternationalLicense(application.applicationID, application.applicantPersonID, application.applicationDate, (enApplicationStatus)application.applicationStatus, application.lastStatusDate, application.paidFees, application.createdByUserID, internationalLicenseID, driverID, issuedUsingLocalLicenseID, issueDate, expirationDate, isActive);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();
        }

        public bool Save()
        {
            // Because of inheritance first we call the save method in the base class,
            // it will take care of adding all information to the application table.
            base.mode = (clsApplication.enMode)mode;

            if (!base.Save())
            {
                return false;
            }

            switch (mode)
            {
                case enMode.addNew:
                    {
                        if (_AddNewInternationalLicense())
                        {
                            mode = enMode.update;

                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.update:
                    {
                        return _UpdateInternationalLicense();
                    }
            }

            return false;
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int driverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(driverID);
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }
    }
}
