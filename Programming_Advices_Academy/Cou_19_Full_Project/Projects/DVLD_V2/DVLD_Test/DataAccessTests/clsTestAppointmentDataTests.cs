using DVLD_DataAccess;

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
    }
}
