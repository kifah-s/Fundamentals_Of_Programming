using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsTestAppointment
    {
        public clsTestType.enTestType testTypeID { set; get; }

        public clsApplication retakeTestAppInfo { set; get; }

        public enum enMode { addNew = 0, update = 1 };
        enMode mode = enMode.addNew;

        public int testAppointmentID { set; get; }

        public int localDrivingLicenseApplicationID { set; get; }

        public DateTime appointmentDate { set; get; }

        public float paidFees { set; get; }

        public int createdByUserID { set; get; }

        public bool isLocked { set; get; }

        public int retakeTestApplicationID { set; get; }

        public int testID
        {
            get
            {
                return _GetTestID();
            }
        }

        public clsTestAppointment()
        {
            this.testAppointmentID = -1;
            this.testTypeID = clsTestType.enTestType.visionTest;
            this.appointmentDate = DateTime.Now;
            this.paidFees = 0;
            this.createdByUserID = -1;
            this.retakeTestApplicationID = -1;

            mode = enMode.addNew;
        }

        public clsTestAppointment(int testAppointmentID, clsTestType.enTestType testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked, int retakeTestApplicationID)
        {
            this.testAppointmentID = testAppointmentID;
            this.testTypeID = testTypeID;
            this.localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.appointmentDate = appointmentDate;
            this.paidFees = paidFees;
            this.createdByUserID = createdByUserID;
            this.isLocked = isLocked;
            this.retakeTestApplicationID = retakeTestApplicationID;
            this.retakeTestAppInfo = clsApplication.FindBaseApplication(retakeTestApplicationID);

            mode = enMode.update;
        }

        private bool _AddNewTestAppointment()
        {
            // Call DataAccess Layer.
            this.testAppointmentID = clsTestAppointmentData.AddNewTestAppointment((int)this.testTypeID, this.localDrivingLicenseApplicationID, this.appointmentDate, this.paidFees, this.createdByUserID, this.retakeTestApplicationID);

            return (this.testAppointmentID != -1);
        }

        private bool _UpdateTestAppointment()
        {
            // Call DataAccess Layer 
            return clsTestAppointmentData.UpdateTestAppointment(this.testAppointmentID, (int)this.testTypeID, this.localDrivingLicenseApplicationID, this.appointmentDate, this.paidFees, this.createdByUserID, this.isLocked, this.retakeTestApplicationID);
        }

        public static clsTestAppointment Find(int testAppointmentID)
        {
            int testTypeID = 1;
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            float paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;
            int retakeTestApplicationID = -1;

            if (clsTestAppointmentData.GetTestAppointmentInfoByID(testAppointmentID, ref testTypeID, ref localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID))
            {
                return new clsTestAppointment(testAppointmentID, (clsTestType.enTestType)testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID);
            }
            else
            {
                return null;
            }
        }

        public static clsTestAppointment GetLastTestAppointment(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID)
        {
            int testAppointmentID = -1;
            DateTime appointmentDate = DateTime.Now;
            float paidFees = 0;
            int createdByUserID = -1;
            bool isLocked = false;
            int retakeTestApplicationID = -1;

            if (clsTestAppointmentData.GetLastTestAppointment(localDrivingLicenseApplicationID, (int)testTypeID, ref testAppointmentID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID))
            {
                return new clsTestAppointment(testAppointmentID, testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments();
        }

        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestType.enTestType testTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(this.localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.addNew:
                    {
                        if (_AddNewTestAppointment())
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
                        return _UpdateTestAppointment();
                    }

            }

            return false;
        }

        private int _GetTestID()
        {
            return clsTestAppointmentData.GetTestID(testAppointmentID);
        }
    }
}
