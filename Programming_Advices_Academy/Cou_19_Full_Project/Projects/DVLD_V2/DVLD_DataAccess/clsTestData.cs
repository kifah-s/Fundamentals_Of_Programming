using Microsoft.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsTestData
    {
        public static bool GetTestInfoByID(int testID, ref int testAppointmentID, ref bool testResult, ref string notes, ref int createdByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "SELECT * FROM Tests WHERE TestID = @testID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@testID", testID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found.
                    isFound = true;

                    testAppointmentID = (int)reader["TestAppointmentID"];
                    testResult = (bool)reader["TestResult"];

                    if (reader["Notes"] == DBNull.Value)
                    {
                        notes = "";
                    }
                    else
                    {
                        notes = (string)reader["Notes"];
                    }

                    createdByUserID = (int)reader["CreatedByUserID"];
                }
                else
                {
                    // The record was not found.
                    isFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(int personID, int licenseClassID, int testTypeID, ref int testID, ref int testAppointmentID, ref bool testResult, ref string notes, ref int createdByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT TOP 1
                            Tests.TestID,
                            Tests.TestAppointmentID,
                            Tests.TestResult, 
			                Tests.Notes,
                            Tests.CreatedByUserID,
                            Applications.ApplicantPersonID
                            FROM
                            LocalDrivingLicenseApplications
                            INNER JOIN
                            Tests
                            INNER JOIN
                            TestAppointments
                            ON
                            Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                            ON
                            LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                            INNER JOIN
                            Applications
                            ON
                            LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                            WHERE
                            (Applications.ApplicantPersonID = @personID) 
                            AND
                            (LocalDrivingLicenseApplications.LicenseClassID = @licenseClassID)
                            AND
                            (TestAppointments.TestTypeID = @testTypeID)
                            ORDER BY
                            Tests.TestAppointmentID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@personID", personID);
            command.Parameters.AddWithValue("@licenseClassID", licenseClassID);
            command.Parameters.AddWithValue("@testTypeID", testTypeID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found.
                    isFound = true;

                    testID = (int)reader["TestID"];
                    testAppointmentID = (int)reader["TestAppointmentID"];
                    testResult = (bool)reader["TestResult"];

                    if (reader["Notes"] == DBNull.Value)
                    {
                        notes = "";
                    }
                    else
                    {
                        notes = (string)reader["Notes"];
                    }

                    createdByUserID = (int)reader["CreatedByUserID"];
                }
                else
                {
                    // The record was not found.
                    isFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
    }
}
