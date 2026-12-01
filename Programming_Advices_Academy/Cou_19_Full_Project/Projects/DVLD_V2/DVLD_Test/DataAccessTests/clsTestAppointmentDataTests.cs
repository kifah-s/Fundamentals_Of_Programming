using DVLD_DataAccess;
using System.Data;

namespace DVLD_Test.DataAccessTests
{
    public class clsTestAppointmentDataTests
    {
        public static void TestGetTestAppointmentInfoByID(int testAppointmentID)
        {
            int testTypeID = -1;
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.MinValue;
            float paidFees = 0f;
            int createdByUserID = -1;
            bool isLocked = false;
            int retakeTestApplicationID = -1;

            bool isFound = clsTestAppointmentData.GetTestAppointmentInfoByID(testAppointmentID, ref testTypeID, ref localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] TestAppointment #{testAppointmentID} FOUND!");
                Console.WriteLine($"TestTypeID                       : {testTypeID}");
                Console.WriteLine($"LocalDrivingLicenseApplicationID : {localDrivingLicenseApplicationID}");
                Console.WriteLine($"AppointmentDate                  : {appointmentDate}");
                Console.WriteLine($"PaidFees                         : {paidFees}");
                Console.WriteLine($"CreatedByUserID                  : {createdByUserID}");
                Console.WriteLine($"IsLocked                         : {isLocked}");
                Console.WriteLine($"RetakeTestApplicationID          : " + $"{(retakeTestApplicationID == -1 ? "None (-1 / NULL)" : retakeTestApplicationID.ToString())}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] TestAppointment #{testAppointmentID} was not found.");
            }
        }

        public static void TestGetLastTestAppointment(int localDrivingLicenseApplicationID, int testTypeID)
        {
            int testAppointmentID = -1;
            DateTime appointmentDate = DateTime.MinValue;
            float paidFees = 0f;
            int createdByUserID = -1;
            bool isLocked = false;
            int retakeTestApplicationID = -1;

            bool isFound = clsTestAppointmentData.GetLastTestAppointment(localDrivingLicenseApplicationID, testTypeID, ref testAppointmentID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] Last TestAppointment FOUND for LocalApp #{localDrivingLicenseApplicationID} | " + $"TestType #{testTypeID}:");
                Console.WriteLine($"TestAppointmentID       : {testAppointmentID}");
                Console.WriteLine($"AppointmentDate         : {appointmentDate}");
                Console.WriteLine($"PaidFees                : {paidFees}");
                Console.WriteLine($"CreatedByUserID         : {createdByUserID}");
                Console.WriteLine($"IsLocked                : {isLocked}");
                Console.WriteLine($"  RetakeTestApplicationID : " + $"{(retakeTestApplicationID == -1 ? "None (-1 / NULL)" : retakeTestApplicationID.ToString())}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] No TestAppointment found for LocalApp #{localDrivingLicenseApplicationID} | " + $"TestType #{testTypeID}.");
            }
        }

        public static void TestGetAllTestAppointments()
        {
            DataTable dt = clsTestAppointmentData.GetAllTestAppointments();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} appointment record(s) from TestAppointments_View (ordered by AppointmentDate DESC).");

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
                Console.WriteLine("[EMPTY / NO ROWS] No test appointments found in TestAppointments_View.");
            }
        }

        public static void TestGetApplicationTestAppointmentsPerTestType(int localDrivingLicenseApplicationID, int testTypeID)
        {
            DataTable dt = clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(localDrivingLicenseApplicationID, testTypeID);

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} appointment(s) for " +
                                  $"LocalApp #{localDrivingLicenseApplicationID} | TestType #{testTypeID} " +
                                  "(ordered by TestAppointmentID DESC).");

                Console.WriteLine("Columns: " + string.Join(" | ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    Console.WriteLine($"Row {i + 1}: " +
                                      $"AppointmentID={row["TestAppointmentID"]} | " +
                                      $"Date={row["AppointmentDate"]} | " +
                                      $"Fees={row["PaidFees"]} | " +
                                      $"IsLocked={row["IsLocked"]}");
                }
            }
            else
            {
                Console.WriteLine($"[EMPTY / NO ROWS] No appointments found for " +
                                  $"LocalApp #{localDrivingLicenseApplicationID} | TestType #{testTypeID}.");
            }
        }

        public static void TestAddNewTestAppointment(int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, float paidFees, int createdByUserID, int retakeTestApplicationID)
        {
            int newAppointmentID = clsTestAppointmentData.AddNewTestAppointment(testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, retakeTestApplicationID);

            if (newAppointmentID != -1)
            {
                Console.WriteLine($"[PASS] Added new TestAppointment! New ID: {newAppointmentID}");
                Console.WriteLine($"TestTypeID                       : {testTypeID}");
                Console.WriteLine($"LocalDrivingLicenseApplicationID : {localDrivingLicenseApplicationID}");
                Console.WriteLine($"AppointmentDate                  : {appointmentDate}");
                Console.WriteLine($"PaidFees                         : {paidFees}");
                Console.WriteLine($"CreatedByUserID                  : {createdByUserID}");
                Console.WriteLine($"IsLocked                         : false (0 by default)");
                Console.WriteLine($"RetakeTestApplicationID          : " + $"{(retakeTestApplicationID == -1 ? "None (-1 -> DBNull.Value)" : retakeTestApplicationID.ToString())}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not add TestAppointment for LocalApp #{localDrivingLicenseApplicationID} | " + $"TestType #{testTypeID}. Check Foreign Keys (TestTypeID, LocalAppID, UserID, RetakeAppID).");
            }
        }

        public static void TestUpdateTestAppointment(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked, int retakeTestApplicationID)
        {
            bool isUpdated = clsTestAppointmentData.UpdateTestAppointment(testAppointmentID, testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID);

            if (isUpdated)
            {
                Console.WriteLine($"[PASS] Updated TestAppointment #{testAppointmentID} successfully.");
                Console.WriteLine($"TestTypeID                       : {testTypeID} | " +
                                  $"LocalAppID: {localDrivingLicenseApplicationID} | " +
                                  $"UserID: {createdByUserID}");
                Console.WriteLine($"AppointmentDate                  : {appointmentDate}");
                Console.WriteLine($"PaidFees                         : {paidFees}");
                Console.WriteLine($"IsLocked                         : {isLocked}");
                Console.WriteLine($"  RetakeTestApplicationID          : " +
                                  $"{(retakeTestApplicationID == -1 ? "None (-1 -> DBNull.Value)" : retakeTestApplicationID.ToString())}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not update TestAppointment #{testAppointmentID}. " +
                                 "Check if TestAppointmentID exists or if foreign keys / constraints are valid.");
            }
        }

        public static void TestGetTestID(int testAppointmentID)
        {
            int testID = clsTestAppointmentData.GetTestID(testAppointmentID);

            if (testID != -1)
            {
                Console.WriteLine($"[PASS] TestAppointment #{testAppointmentID} -> TestID: {testID}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / -1] No Test found for TestAppointment #{testAppointmentID} " +
                                   "(either appointment does not exist or no test has been recorded yet).");
            }
        }
    }
}
