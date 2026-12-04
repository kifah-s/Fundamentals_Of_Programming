using DVLD_DataAccess;

namespace DVLD_Test.DataAccessTests
{
    public class clsDriverDataTests
    {
        public static void TestGetDriverInfoByDriverID(int driverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.MinValue;

            bool isFound = clsDriverData.GetDriverInfoByDriverID(driverID, ref personID, ref createdByUserID, ref createdDate);

            if (isFound)
            {
                Console.WriteLine($"[PASS] Driver #{driverID} FOUND!");
                Console.WriteLine($"PersonID        : {personID}");
                Console.WriteLine($"CreatedByUserID : {createdByUserID}");
                Console.WriteLine($"CreatedDate     : {createdDate}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] Driver #{driverID} was not found.");
            }
        }

        public static void TestGetDriverInfoByPersonID(int personID)
        {
            int driverID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.MinValue;

            bool isFound = clsDriverData.GetDriverInfoByPersonID(personID, ref driverID, ref createdByUserID, ref createdDate);

            if (isFound)
            {
                Console.WriteLine($"[PASS] Driver FOUND for Person #{personID}!");
                Console.WriteLine($"DriverID        : {driverID}");
                Console.WriteLine($"CreatedByUserID : {createdByUserID}");
                Console.WriteLine($"CreatedDate     : {createdDate}");
            }
            else
            {
                Console.WriteLine($"[NOT FOUND / FALSE] No Driver found for Person #{personID}.");
            }
        }
    }
}
