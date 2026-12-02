using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsTest
    {
        public enum enMode { addNew = 0, update = 1 };
        public enMode mode = enMode.addNew;

        public int testID { set; get; }

        public int testAppointmentID { set; get; }

        public clsTestAppointment testAppointmentInfo { set; get; }

        public bool testResult { set; get; }

        public string notes { set; get; }

        public int createdByUserID { set; get; }

        public clsTest()
        {
            this.testID = -1;
            this.testAppointmentID = -1;
            this.testResult = false;
            this.notes = "";
            this.createdByUserID = -1;

            mode = enMode.addNew;
        }

        public clsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            this.testID = testID;
            this.testAppointmentID = testAppointmentID;
            this.testAppointmentInfo = clsTestAppointment.Find(testAppointmentID);
            this.testResult = testResult;
            this.notes = notes;
            this.createdByUserID = createdByUserID;

            mode = enMode.update;
        }

        private bool _AddNewTest()
        {
            // Call DataAccess Layer .
            this.testID = clsTestData.AddNewTest(this.testAppointmentID, this.testResult, this.notes, this.createdByUserID);

            return (this.testID != -1);
        }

        private bool _UpdateTest()
        {
            // Call DataAccess Layer.
            return clsTestData.UpdateTest(this.testID, this.testAppointmentID, this.testResult, this.notes, this.createdByUserID);
        }

        public static clsTest Find(int testID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = "";
            int createdByUserID = -1;

            if (clsTestData.GetTestInfoByID(testID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID))
            {
                return new clsTest(testID, testAppointmentID, testResult, notes, createdByUserID);
            }
            else
            {
                return null;
            }
        }

        public static clsTest FindLastTestPerPersonAndLicenseClass(int personID, int licenseClassID, clsTestType.enTestType testTypeID)
        {
            int testID = -1;
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = "";
            int createdByUserID = -1;

            if (clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass(personID, licenseClassID, (int)testTypeID, ref testID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID))
            {
                return new clsTest(testID, testAppointmentID, testResult, notes, createdByUserID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllTests()
        {
            return clsTestData.GetAllTests();
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.addNew:
                    if (_AddNewTest())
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
                        return _UpdateTest();
                    }
            }

            return false;
        }

        public static byte GetPassedTestCount(int localDrivingLicenseApplicationID)
        {
            return clsTestData.GetPassedTestCount(localDrivingLicenseApplicationID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            // If total passed test less than 3 it will return false otherwise will return true.
            return GetPassedTestCount(LocalDrivingLicenseApplicationID) == 3;
        }
    }
}
