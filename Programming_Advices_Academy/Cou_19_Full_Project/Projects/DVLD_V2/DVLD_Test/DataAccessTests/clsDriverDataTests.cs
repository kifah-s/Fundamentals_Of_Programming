using DVLD_DataAccess;
using System.Data;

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

        public static void TestGetAllDrivers()
        {
            DataTable dt = clsDriverData.GetAllDrivers();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine($"[PASS] Retrieved {dt.Rows.Count} driver record(s) from Drivers_View (ordered by FullName ASC).");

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
                Console.WriteLine("[EMPTY / NO ROWS] No drivers found in Drivers_View.");
            }
        }
    }
}
