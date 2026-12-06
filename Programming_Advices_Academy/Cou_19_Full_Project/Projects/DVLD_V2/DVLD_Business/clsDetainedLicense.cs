using DVLD_DataAccess;
using System.Data;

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

        private bool _AddNewDetainedLicense()
        {
            // Call DataAccess Layer.
            this.detainID = clsDetainedLicenseData.AddNewDetainedLicense(this.licenseID, this.detainDate, this.fineFees, this.createdByUserID);

            return (this.detainID != -1);
        }

        private bool _UpdateDetainedLicense()
        {
            // Call DataAccess Layer.
            return clsDetainedLicenseData.UpdateDetainedLicense(this.detainID, this.licenseID, this.detainDate, this.fineFees, this.createdByUserID);
        }

        public static clsDetainedLicense Find(int detainID)
        {
            int licenseID = -1;
            DateTime detainDate = DateTime.Now;
            float fineFees = 0;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime releaseDate = DateTime.MaxValue;
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByID(detainID, ref licenseID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees, createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }

        public static clsDetainedLicense FindByLicenseID(int licenseID)
        {
            int detainID = -1;
            DateTime detainDate = DateTime.Now;
            float fineFees = 0;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime releaseDate = DateTime.MaxValue;
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(licenseID, ref detainID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees, createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }
            else
            {
                return null;
            }
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.addNew:
                    if (_AddNewDetainedLicense())
                    {
                        mode = enMode.update;

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.update:
                    {
                        return _UpdateDetainedLicense();
                    }
            }

            return false;
        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(LicenseID);
        }

        public bool ReleaseDetainedLicense(int releasedByUserID, int releaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.detainID, releasedByUserID, releaseApplicationID);
        }
    }
}
