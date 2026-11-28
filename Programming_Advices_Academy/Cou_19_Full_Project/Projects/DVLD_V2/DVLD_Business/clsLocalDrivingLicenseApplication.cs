namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { addNew = 0, Update = 1 }
        public enMode mode = enMode.addNew;

        public int localDrivingLicenseApplicationID { set; get; }

        public int licenseClassID { set; get; }

        //public clsLicenseClass LicenseClassInfo;
    }
}
