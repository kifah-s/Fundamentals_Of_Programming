using DVLD_DataAccess;
using System.Data;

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

        public static void TestGetAllTests()
        {
            DataTable dt = clsTestData.GetAllTests();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} Test record(s) ordered by TestID.");

                Console.WriteLine("Columns: " + string.Join(" | ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                int maxRowsToPrint = Math.Min(dt.Rows.Count, 20);

                for (int i = 0; i < maxRowsToPrint; i++)
                {
                    DataRow row = dt.Rows[i];
                    Console.WriteLine($"Row {i + 1}: " + string.Join(" | ", row.ItemArray));
                }

                if (dt.Rows.Count > maxRowsToPrint)
                {
                    Console.WriteLine($"... ({dt.Rows.Count - maxRowsToPrint} more row(s) not printed)");
                }
            }
            else
            {
                Console.WriteLine("[EMPTY / NO ROWS] No test records found (DataTable is empty).");
            }
        }

        public static void TestAddNewTest(int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            int newTestID = clsTestData.AddNewTest(testAppointmentID, testResult, notes, createdByUserID);

            if (newTestID != -1)
            {
                Console.WriteLine($"[PASS] Added new Test! New TestID: {newTestID}");
                Console.WriteLine($"TestAppointmentID : {testAppointmentID} (Expected IsLocked = 1)");
                Console.WriteLine($"TestResult        : {(testResult ? "Passed (true)" : "Failed (false)")}");
                Console.WriteLine($"Notes : {(string.IsNullOrEmpty(notes) ? "[DBNull / Empty]" : notes)}");
                Console.WriteLine($"CreatedByUserID : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not add Test for TestAppointment #{testAppointmentID}. " + "Check if TestAppointmentID exists or if constraints failed.");
            }
        }

        public static void TestUpdateTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            bool isUpdated = clsTestData.UpdateTest(testID, testAppointmentID, testResult, notes, createdByUserID);

            if (isUpdated)
            {
                Console.WriteLine($"[PASS] Updated Test #{testID} successfully.");
                Console.WriteLine($"TestAppointmentID : {testAppointmentID} | " + $"Result: {(testResult ? "Passed (true)" : "Failed (false)")} | " + $"UserID: {createdByUserID}");
                Console.WriteLine($"Notes             : {(string.IsNullOrEmpty(notes) ? "[Empty]" : notes)}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not update Test #{testID}. " + "Check if TestID exists or if foreign keys / constraints are valid.");
            }
        }

        public static void TestGetPassedTestCount(int localDrivingLicenseApplicationID)
        {
            byte passedCount = clsTestData.GetPassedTestCount(localDrivingLicenseApplicationID);

            Console.WriteLine($"[INFO] LocalDrivingLicenseApplicationID #{localDrivingLicenseApplicationID} -> " + $"PassedTestCount: {passedCount} / 3");
        }
    }
}
