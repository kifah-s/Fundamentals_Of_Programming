using DVLD_DataAccess;
using System.Data;

namespace DVLD_Test.DataAccessTests
{
    public class clsLicenseClassDataTests
    {
        public static void TestGetLicenseClassInfoByID(int licenseClassID)
        {
            string className = string.Empty;
            string classDescription = string.Empty;
            byte minimumAllowedAge = 0;
            byte defaultValidityLength = 0;
            float classFees = 0f;

            bool isFound = clsLicenseClassData.GetLicenseClassInfoByID(licenseClassID, ref className, ref classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees);

            if (isFound)
            {
                Console.WriteLine($"[PASS] LicenseClass #{licenseClassID} FOUND!");
                Console.WriteLine($"Class Name            : {className}");
                Console.WriteLine($"Class Description     : {classDescription}");
                Console.WriteLine($"Minimum Allowed Age   : {minimumAllowedAge}");
                Console.WriteLine($"Default Validity (yrs): {defaultValidityLength}");
                Console.WriteLine($"Class Fees            : {classFees}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] LicenseClass #{licenseClassID} was not found.");
            }
        }

        public static void TestGetLicenseClassInfoByClassName(string className)
        {
            int licenseClassID = -1;
            string classDescription = string.Empty;
            byte minimumAllowedAge = 0;
            byte defaultValidityLength = 0;
            float classFees = 0f;

            bool isFound = clsLicenseClassData.GetLicenseClassInfoByClassName(className, ref licenseClassID, ref classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees);

            if (isFound)
            {
                Console.WriteLine($"[PASS] LicenseClass '{className}' FOUND!");
                Console.WriteLine($"LicenseClassID        : {licenseClassID}");
                Console.WriteLine($"Class Description     : {classDescription}");
                Console.WriteLine($"Minimum Allowed Age   : {minimumAllowedAge}");
                Console.WriteLine($"Default Validity (yrs): {defaultValidityLength}");
                Console.WriteLine($"Class Fees            : {classFees}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] LicenseClass '{className}' was not found.");
            }
        }

        public static void TestGetAllLicenseClasses()
        {
            DataTable dt = clsLicenseClassData.GetAllLicenseClasses();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} License Class(es) ordered by ClassName.");

                Console.WriteLine("Columns: " + string.Join(" | ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    Console.WriteLine($"  Row {i + 1}: " + string.Join(" | ", row.ItemArray));
                }
            }
            else
            {
                Console.WriteLine("[EMPTY / NO ROWS] No LicenseClasses found (DataTable is empty).");
            }
        }

        public static void TestAddNewLicenseClass(string className, string classDescription, byte minimumAllowedAge, byte defaultValidityLength, float classFees)
        {
            int newID = clsLicenseClassData.AddNewLicenseClass(className, classDescription, minimumAllowedAge, defaultValidityLength, classFees);

            if (newID != -1)
            {
                Console.WriteLine($"[PASS] Added new LicenseClass! New ID: {newID}");
                Console.WriteLine($"ClassName: {className} | MinAge: {minimumAllowedAge} | " + $"Validity: {defaultValidityLength} yrs | Fees: {classFees}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not add LicenseClass '{className}'. Check SQL query, constraints, or connection.");
            }
        }

        public static void TestUpdateLicenseClass(int licenseClassID, string className, string classDescription, byte minimumAllowedAge, byte defaultValidityLength, float classFees)
        {
            bool isUpdated = clsLicenseClassData.UpdateLicenseClass(licenseClassID, className, classDescription, minimumAllowedAge, defaultValidityLength, classFees);

            if (isUpdated)
            {
                Console.WriteLine($"[PASS] Updated LicenseClass #{licenseClassID} successfully.");
                Console.WriteLine($"ClassName: {className} | MinAge: {minimumAllowedAge} | " + $"Validity: {defaultValidityLength} yrs | Fees: {classFees}");
            }
            else
            {
                Console.WriteLine($"[FAIL] Could not update LicenseClass #{licenseClassID}. Check ID existence or SQL constraints.");
            }
        }
    }
}
