using DVLD_DataAccess;

namespace DVLD_Test.DataAccessTests
{
    public class clsTestDataTests
    {
        public static void TestGetTestInfoByID(int testID)
        {
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = string.Empty;
            int createdByUserID = -1;

            bool isFound = clsTestData.GetTestInfoByID(testID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] Test #{testID} FOUND!");
                Console.WriteLine($"TestAppointmentID : {testAppointmentID}");
                Console.WriteLine($"TestResult        : {(testResult ? "Passed (true)" : "Failed (false)")}");
                Console.WriteLine($"Notes             : {(string.IsNullOrEmpty(notes) ? "[Empty / NULL]" : notes)}");
                Console.WriteLine($"CreatedByUserID   : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] Test #{testID} was not found.");
            }
        }

        public static void TestGetLastTestByPersonAndTestTypeAndLicenseClass(int personID, int licenseClassID, int testTypeID)
        {
            int testID = -1;
            int testAppointmentID = -1;
            bool testResult = false;
            string notes = string.Empty;
            int createdByUserID = -1;

            bool isFound = clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass(personID, licenseClassID, testTypeID, ref testID, ref testAppointmentID, ref testResult, ref notes, ref createdByUserID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] Last Test FOUND for Person #{personID} | " + $"LicenseClass #{licenseClassID} | TestType #{testTypeID}:");
                Console.WriteLine($"TestID            : {testID}");
                Console.WriteLine($"TestAppointmentID : {testAppointmentID}");
                Console.WriteLine($"TestResult        : {(testResult ? "Passed (true)" : "Failed (false)")}");
                Console.WriteLine($"Notes             : {(string.IsNullOrEmpty(notes) ? "[Empty / NULL]" : notes)}");
                Console.WriteLine($"CreatedByUserID   : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] No test found for Person #{personID} | " + $"LicenseClass #{licenseClassID} | TestType #{testTypeID}.");
            }
        }
    }
}
