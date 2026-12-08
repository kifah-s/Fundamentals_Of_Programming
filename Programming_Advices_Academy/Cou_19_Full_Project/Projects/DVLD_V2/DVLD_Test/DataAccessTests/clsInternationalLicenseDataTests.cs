using DVLD_DataAccess;
using System.Data;

namespace DVLD_Test.DataAccessTests
{
    public class clsInternationalLicenseDataTests
    {
        public static void TestGetInternationalLicenseInfoByID(int internationalLicenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int issuedUsingLocalLicenseID = -1;
            DateTime issueDate = DateTime.MinValue;
            DateTime expirationDate = DateTime.MinValue;
            bool isActive = false;
            int createdByUserID = -1;

            bool isFound = clsInternationalLicenseData.GetInternationalLicenseInfoByID(internationalLicenseID, ref applicationID, ref driverID, ref issuedUsingLocalLicenseID, ref issueDate, ref expirationDate, ref isActive, ref createdByUserID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] InternationalLicense #{internationalLicenseID} FOUND!");
                Console.WriteLine($"ApplicationID             : {applicationID}");
                Console.WriteLine($"DriverID                  : {driverID}");
                Console.WriteLine($"IssuedUsingLocalLicenseID : {issuedUsingLocalLicenseID}");
                Console.WriteLine($"IssueDate                 : {issueDate}");
                Console.WriteLine($"ExpirationDate            : {expirationDate}");
                Console.WriteLine($"IsActive                  : {isActive}");
                Console.WriteLine($"CreatedByUserID           : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] InternationalLicense #{internationalLicenseID} was not found.");
            }
        }

        public static void TestGetAllInternationalLicenses()
        {
            DataTable dt = clsInternationalLicenseData.GetAllInternationalLicenses();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} international license record(s) " + "(ordered by IsActive ASC, ExpirationDate DESC).");

                Console.WriteLine("Columns: " + string.Join(" | ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                int maxRowsToPrint = Math.Min(dt.Rows.Count, 20);

                for (int i = 0; i < maxRowsToPrint; i++)
                {
                    DataRow row = dt.Rows[i];
                    Console.WriteLine($"Row {i + 1}: " + $"IntlLicenseID={row["InternationalLicenseID"]} | " + $"AppID={row["ApplicationID"]} | " + $"DriverID={row["DriverID"]} | " + $"LocalLicenseID={row["IssuedUsingLocalLicenseID"]} | " + $"IssueDate={row["IssueDate"]} | " + $"ExpirationDate={row["ExpirationDate"]} | " + $"IsActive={row["IsActive"]}");
                }

                if (dt.Rows.Count > maxRowsToPrint)
                {
                    Console.WriteLine($"... ({dt.Rows.Count - maxRowsToPrint} more row(s) not printed)");
                }
            }
            else
            {
                Console.WriteLine("[EMPTY / NO ROWS] No international licenses found in InternationalLicenses table.");
            }
        }

        public static void TestGetDriverInternationalLicenses(int driverID)
        {
            DataTable dt = clsInternationalLicenseData.GetDriverInternationalLicenses(driverID);

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} international license(s) for Driver #{driverID} " + "(ordered by ExpirationDate DESC).");

                Console.WriteLine("Columns: " + string.Join(" | ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    Console.WriteLine($"  Row {i + 1}: " + $"IntlLicenseID={row["InternationalLicenseID"]} | " + $"AppID={row["ApplicationID"]} | " + $"LocalLicenseID={row["IssuedUsingLocalLicenseID"]} | " + $"IssueDate={row["IssueDate"]} | " + $"ExpirationDate={row["ExpirationDate"]} | " + $"IsActive={row["IsActive"]}");
                }
            }
            else
            {
                Console.WriteLine($"[EMPTY / NO ROWS] No international licenses found for Driver #{driverID}.");
            }
        }

        public static void TestGetActiveInternationalLicenseIDByDriverID(int driverID)
        {
            int activeInternationalLicenseID = clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(driverID);

            if (activeInternationalLicenseID == -1)
            {
                Console.WriteLine($"[INFO] No valid international license found for Driver #{driverID} (returned -1).");

                return;
            }

            Console.WriteLine($"[PASS] Active/Valid International License FOUND for Driver #{driverID}:");
            Console.WriteLine("-------------------------------------------------------------------------");
            Console.WriteLine($"DriverID: {driverID} | " + $"InternationalLicenseID: {activeInternationalLicenseID}");
            Console.WriteLine("-------------------------------------------------------------------------");
        }
    }
}
