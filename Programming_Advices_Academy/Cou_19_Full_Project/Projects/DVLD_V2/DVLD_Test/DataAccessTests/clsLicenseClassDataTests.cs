using DVLD_DataAccess;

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
    }
}
