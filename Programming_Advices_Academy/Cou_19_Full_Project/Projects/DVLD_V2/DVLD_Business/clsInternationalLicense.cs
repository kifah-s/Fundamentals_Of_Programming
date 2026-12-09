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
    }
}
