using DVLD_DataAccess;
using System.Data;

namespace DVLD_Test.DataAccessTests
{
    public class clsLicenseDataTests
    {
        public static void TestGetLicenseInfoByID(int licenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.MinValue;
            DateTime expirationDate = DateTime.MinValue;
            string notes = string.Empty;
            float paidFees = 0f;
            bool isActive = false;
            byte issueReason = 0;
            int createdByUserID = -1;

            bool isFound = clsLicenseData.GetLicenseInfoByID(licenseID, ref applicationID, ref driverID, ref licenseClass, ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive, ref issueReason, ref createdByUserID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] License #{licenseID} FOUND!");
                Console.WriteLine($"ApplicationID   : {applicationID}");
                Console.WriteLine($"DriverID        : {driverID}");
                Console.WriteLine($"LicenseClass    : {licenseClass}");
                Console.WriteLine($"IssueDate       : {issueDate}");
                Console.WriteLine($"ExpirationDate  : {expirationDate}");
                Console.WriteLine($"Notes           : {(string.IsNullOrEmpty(notes) ? "None / Empty" : notes)}");
                Console.WriteLine($"PaidFees        : {paidFees}");
                Console.WriteLine($"IsActive        : {isActive}");
                Console.WriteLine($"IssueReason     : {issueReason}");
                Console.WriteLine($"CreatedByUserID : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] License #{licenseID} was not found.");
            }
        }

        public static void TestGetAllLicenses()
        {
            DataTable dt = clsLicenseData.GetAllLicenses();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} license record(s) from Licenses table.");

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
                Console.WriteLine("[EMPTY / NO ROWS] No licenses found in Licenses table.");
            }
        }


    }
}
