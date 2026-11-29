using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {

        public enum enMode { addNew = 0, Update = 1 }
        public enMode mode = enMode.addNew;

        public int localDrivingLicenseApplicationID { set; get; }

        public int licenseClassID { set; get; }

        public clsLicenseClass LicenseClassInfo;

        public string personFullName
        {
            get
            {
                return clsPerson.Find(applicantPersonID).fullName;
            }
        }

        public clsLocalDrivingLicenseApplication()
        {
            this.localDrivingLicenseApplicationID = -1;
            this.licenseClassID = -1;

            mode = enMode.addNew;
        }

        private clsLocalDrivingLicenseApplication(int localDrivingLicenseApplicationID, int applicationID, int applicantPersonID, DateTime applicationDate, int applicationTypeID, enApplicationStatus applicationStatus, DateTime lastStatusDate, float paidFees, int createdByUserID, int licenseClassID)
        {
            this.localDrivingLicenseApplicationID = localDrivingLicenseApplicationID; ;
            this.applicationID = applicationID;
            this.applicantPersonID = applicantPersonID;
            this.applicationDate = applicationDate;
            this.applicationTypeID = (int)applicationTypeID;
            this.applicationStatus = applicationStatus;
            this.lastStatusDate = lastStatusDate;
            this.paidFees = paidFees;
            this.createdByUserID = createdByUserID;
            this.licenseClassID = licenseClassID;
            this.LicenseClassInfo = clsLicenseClass.Find(licenseClassID);

            mode = enMode.Update;
        }

        private bool _AddNewLocalDrivingLicenseApplication()
        {
            // Call DataAccess Layer.
            this.localDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.applicationID, this.licenseClassID);

            return (this.localDrivingLicenseApplicationID != -1);
        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {
            // Call DataAccess Layer .
            return clsLocalDrivingLicenseApplicationData.UpdateLocalDrivingLicenseApplication(this.localDrivingLicenseApplicationID, this.applicationID, this.licenseClassID);
        }

        public static clsLocalDrivingLicenseApplication FindByLocalDrivingAppLicenseID(int localDrivingLicenseApplicationID)
        {
            int applicationID = -1, licenseClassID = -1;

            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByID(localDrivingLicenseApplicationID, ref applicationID, ref licenseClassID);

            if (isFound)
            {
                // Now we find the base application.
                clsApplication application = clsApplication.FindBaseApplication(applicationID);

                // We return new object of that person with the right data.
                return new clsLocalDrivingLicenseApplication(localDrivingLicenseApplicationID, application.applicationID, application.applicantPersonID, application.applicationDate, application.applicationTypeID, (enApplicationStatus)application.applicationStatus, application.lastStatusDate, application.paidFees, application.createdByUserID, licenseClassID);
            }
            else
            {
                return null;
            }
        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int applicationID)
        {
            int localDrivingLicenseApplicationID = -1, licenseClassID = -1;

            bool IsFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID(applicationID, ref localDrivingLicenseApplicationID, ref licenseClassID);

            if (IsFound)
            {
                // Now we find the base application.
                clsApplication application = clsApplication.FindBaseApplication(applicationID);

                // We return new object of that person with the right data.
                return new clsLocalDrivingLicenseApplication(localDrivingLicenseApplicationID, application.applicationID, application.applicantPersonID, application.applicationDate, application.applicationTypeID, (enApplicationStatus)application.applicationStatus, application.lastStatusDate, application.paidFees, application.createdByUserID, licenseClassID);
            }
            else
            {
                return null;
            }
        }


    }
}
