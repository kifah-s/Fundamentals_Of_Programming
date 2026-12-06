namespace DVLD_Business
{
    public class clsDetainedLicense
    {
        public enum enMode { addNew = 0, update = 1 };
        public enMode mode = enMode.addNew;

        public int detainID { set; get; }

        public int licenseID { set; get; }

        public DateTime detainDate { set; get; }

        public float fineFees { set; get; }

        public int createdByUserID { set; get; }

        public clsUser createdByUserInfo { set; get; }

        public bool isReleased { set; get; }

        public DateTime releaseDate { set; get; }

        public int releasedByUserID { set; get; }

        public clsUser releasedByUserInfo { set; get; }

        public int releaseApplicationID { set; get; }

        public clsDetainedLicense()
        {
            this.detainID = -1;
            this.licenseID = -1;
            this.detainDate = DateTime.Now;
            this.fineFees = 0;
            this.createdByUserID = -1;
            this.isReleased = false;
            this.releaseDate = DateTime.MaxValue;
            this.releasedByUserID = 0;
            this.releaseApplicationID = -1;

            mode = enMode.addNew;
        }

        public clsDetainedLicense(int detainID, int licenseID, DateTime detainDate, float fineFees, int createdByUserID, bool isReleased, DateTime releaseDate, int releasedByUserID, int releaseApplicationID)
        {
            this.detainID = detainID;
            this.licenseID = licenseID;
            this.detainDate = detainDate;
            this.fineFees = fineFees;
            this.createdByUserID = createdByUserID;
            this.createdByUserInfo = clsUser.FindByUserID(this.createdByUserID);
            this.isReleased = isReleased;
            this.releaseDate = releaseDate;
            this.releasedByUserID = releasedByUserID;
            this.releaseApplicationID = releaseApplicationID;
            this.releasedByUserInfo = clsUser.FindByPersonID(this.releasedByUserID);

            mode = enMode.update;
        }
    }
}
