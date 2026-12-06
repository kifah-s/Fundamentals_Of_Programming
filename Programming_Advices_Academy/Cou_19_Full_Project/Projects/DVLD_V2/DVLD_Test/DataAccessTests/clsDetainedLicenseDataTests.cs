using DVLD_DataAccess;
using System.Data;

namespace DVLD_Test.DataAccessTests
{
    public class clsDetainedLicenseDataTests
    {
        public static void TestGetDetainedLicenseInfoByID(int detainID)
        {
            int licenseID = -1;
            DateTime detainDate = DateTime.MinValue;
            float fineFees = 0f;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime releaseDate = DateTime.MinValue;
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            bool isFound = clsDetainedLicenseData.GetDetainedLicenseInfoByID(detainID, ref licenseID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] DetainedLicense #{detainID} FOUND!");
                Console.WriteLine($"LicenseID            : {licenseID}");
                Console.WriteLine($"DetainDate           : {detainDate}");
                Console.WriteLine($"FineFees             : {fineFees}");
                Console.WriteLine($"CreatedByUserID      : {createdByUserID}");
                Console.WriteLine($"IsReleased           : {isReleased}");
                Console.WriteLine($"ReleaseDate          : " + $"{(releaseDate == DateTime.MaxValue ? "Not Released (DateTime.MaxValue)" : releaseDate.ToString())}");
                Console.WriteLine($"ReleasedByUserID     : " + $"{(releasedByUserID == -1 ? "None (-1)" : releasedByUserID.ToString())}");
                Console.WriteLine($"ReleaseApplicationID : " + $"{(releaseApplicationID == -1 ? "None (-1)" : releaseApplicationID.ToString())}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] DetainedLicense #{detainID} was not found.");
            }
        }

        public static void TestGetDetainedLicenseInfoByLicenseID(int licenseID)
        {
            int detainID = -1;
            DateTime detainDate = DateTime.MinValue;
            float fineFees = 0f;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime releaseDate = DateTime.MinValue;
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            bool isFound = clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(licenseID, ref detainID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID);

            if (isFound)
            {
                Console.WriteLine($"[PASS] Latest DetainedLicense FOUND for License #{licenseID}!");
                Console.WriteLine($"DetainID             : {detainID}");
                Console.WriteLine($"DetainDate           : {detainDate}");
                Console.WriteLine($"FineFees             : {fineFees}");
                Console.WriteLine($"CreatedByUserID      : {createdByUserID}");
                Console.WriteLine($"IsReleased           : {isReleased}");
                Console.WriteLine($"ReleaseDate          : " + $"{(releaseDate == DateTime.MaxValue ? "Not Released (DateTime.MaxValue)" : releaseDate.ToString())}");
                Console.WriteLine($"ReleasedByUserID     : " + $"{(releasedByUserID == -1 ? "None (-1)" : releasedByUserID.ToString())}");
                Console.WriteLine($"  ReleaseApplicationID : " + $"{(releaseApplicationID == -1 ? "None (-1)" : releaseApplicationID.ToString())}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] No detained license record found for License #{licenseID}.");
            }
        }

        public static void TestGetAllDetainedLicenses()
        {
            DataTable dt = clsDetainedLicenseData.GetAllDetainedLicenses();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} detained license record(s) from detainedLicenses_View " + "(ordered by IsReleased ASC, DetainID ASC).");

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
                Console.WriteLine("[EMPTY / NO ROWS] No detained licenses found in detainedLicenses_View.");
            }
        }
    }
}
