using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsDriver
    {
        clsPerson personInfo;

        public enum enMode { addNew = 0, update = 1 }
        public enMode mode = enMode.addNew;

        public int driverID { set; get; }
        public int personID { set; get; }
        public int createdByUserID { set; get; }
        public DateTime createdDate { get; }

        public clsDriver()
        {
            this.driverID = -1;
            this.personID = -1;
            this.createdByUserID = -1;
            this.createdDate = DateTime.Now;

            mode = enMode.addNew;
        }

        public clsDriver(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            this.driverID = driverID;
            this.personID = personID;
            this.createdByUserID = createdByUserID;
            this.createdDate = createdDate;
            this.personInfo = clsPerson.Find(personID);

            mode = enMode.update;
        }

        private bool _AddNewDriver()
        {
            // Call DataAccess Layer .
            this.driverID = clsDriverData.AddNewDriver(personID, createdByUserID);

            return (this.driverID != -1);
        }

        private bool _UpdateDriver()
        {
            // Call DataAccess Layer.
            return clsDriverData.UpdateDriver(this.driverID, this.personID, this.createdByUserID);
        }

        public static clsDriver FindByDriverID(int driverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (clsDriverData.GetDriverInfoByDriverID(driverID, ref personID, ref createdByUserID, ref createdDate))
            {
                return new clsDriver(driverID, personID, createdByUserID, createdDate);
            }
            else
            {
                return null;
            }
        }

        public static clsDriver FindByPersonID(int personID)
        {
            int driverID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (clsDriverData.GetDriverInfoByPersonID(personID, ref driverID, ref createdByUserID, ref createdDate))
            {
                return new clsDriver(driverID, personID, createdByUserID, createdDate);
            }
            else
            {
                return null;
            }

        }

        public static DataTable GetAllDrivers()
        {
            return clsDriverData.GetAllDrivers();
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.addNew:
                    {
                        if (_AddNewDriver())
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
                        return _UpdateDriver();
                    }
            }

            return false;
        }

        public static DataTable GetLicenses(int driverID)
        {
            return clsLicense.GetDriverLicenses(driverID);
        }

        //public static DataTable GetInternationalLicenses(int driverID)
        //{
        //    return clsInternationalLicense.GetDriverInternationalLicenses(driverID);
        //}
    }
}
