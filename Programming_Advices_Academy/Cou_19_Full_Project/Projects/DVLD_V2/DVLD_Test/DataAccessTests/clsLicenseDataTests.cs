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

        public static void TestGetDriverLicenses(int driverID)
        {
            DataTable dt = clsLicenseData.GetDriverLicenses(driverID);

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} license(s) for Driver #{driverID} " + "(ordered by IsActive DESC, ExpirationDate DESC).");

                Console.WriteLine("Columns: " + string.Join(" | ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    Console.WriteLine($"  Row {i + 1}: " + $"LicenseID={row["LicenseID"]} | " + $"AppID={row["ApplicationID"]} | " + $"ClassName={row["ClassName"]} | " + $"IssueDate={row["IssueDate"]} | " + $"ExpirationDate={row["ExpirationDate"]} | " + $"IsActive={row["IsActive"]}");
                }
            }
            else
            {
                Console.WriteLine($"[EMPTY / NO ROWS] No licenses found for Driver #{driverID}.");
            }
        }

        public static void TestAddNewLicense(int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, string notes, float paidFees, bool isActive, byte issueReason, int createdByUserID)
        {
            int newLicenseID = clsLicenseData.AddNewLicense(applicationID, driverID, licenseClass, issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID);

            if (newLicenseID != -1)
            {
                Console.WriteLine($"[PASS] Added new License! New LicenseID: {newLicenseID}");
                Console.WriteLine($"ApplicationID   : {applicationID} | DriverID: {driverID} | Class: {licenseClass}");
                Console.WriteLine($"IssueDate       : {issueDate} | ExpirationDate: {expirationDate}");
                Console.WriteLine($"Notes           : {(string.IsNullOrEmpty(notes) ? "Empty (\"\" -> DBNull.Value)" : notes)}");
                Console.WriteLine($"PaidFees        : {paidFees} | IsActive: {isActive} | IssueReason: {issueReason}");
                Console.WriteLine($"CreatedByUserID : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not add License for Application #{applicationID} | Driver #{driverID}. " + "Check Foreign Keys (ApplicationID, DriverID, LicenseClass, UserID) or table constraints.");
            }
        }

        public static void TestUpdateLicense(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, string notes, float paidFees, bool isActive, byte issueReason, int createdByUserID)
        {
            bool isUpdated = clsLicenseData.UpdateLicense(licenseID, applicationID, driverID, licenseClass, issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID);

            if (isUpdated)
            {
                Console.WriteLine($"[PASS] Updated License #{licenseID} successfully.");
                Console.WriteLine($"ApplicationID   : {applicationID} | DriverID: {driverID} | Class: {licenseClass}");
                Console.WriteLine($"IssueDate       : {issueDate} | ExpirationDate: {expirationDate}");
                Console.WriteLine($"Notes           : {(string.IsNullOrEmpty(notes) ? "Empty (\"\" -> DBNull.Value)" : notes)}");
                Console.WriteLine($"PaidFees        : {paidFees} | IsActive: {isActive} | IssueReason: {issueReason}");
                Console.WriteLine($"CreatedByUserID : {createdByUserID}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not update License #{licenseID}. " + "Check if LicenseID exists or if Foreign Keys / constraints are valid.");
            }
        }

        public static void TestGetActiveLicenseIDByPersonID(int personID, int licenseClassID)
        {
            int activeLicenseID = clsLicenseData.GetActiveLicenseIDByPersonID(personID, licenseClassID);

            if (activeLicenseID != -1)
            {
                Console.WriteLine($"[PASS] Active License FOUND for Person #{personID} in LicenseClass #{licenseClassID} " + $"-> LicenseID: {activeLicenseID}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / -1] No active license (IsActive = 1) found for Person #{personID} " + $"in LicenseClass #{licenseClassID}.");
            }
        }

        public static void TestDeactivateLicense(int licenseID)
        {
            bool isDeactivated = clsLicenseData.DeactivateLicense(licenseID);

            if (isDeactivated)
            {
                Console.WriteLine($"[PASS] Deactivated License #{licenseID} successfully (IsActive set to 0).");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not deactivate License #{licenseID}. " + "Check if LicenseID exists or if a database error occurred.");
            }
        }
    }
}
