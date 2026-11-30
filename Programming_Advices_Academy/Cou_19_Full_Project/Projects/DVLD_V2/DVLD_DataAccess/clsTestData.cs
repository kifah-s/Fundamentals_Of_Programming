using Microsoft.Data.SqlClient;
using System.Data;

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

        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "SELECT * FROM Tests ORDER BY TestID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewTest(int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            int TestID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"INSERT INTO Tests
                             (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                             VALUES
                             (@testAppointmentID, @testResult, @notes, @createdByUserID);
                             UPDATE TestAppointments 
                             SET IsLocked = 1
                             WHERE TestAppointmentID = @testAppointmentID

                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@testAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@testResult", testResult);

            if (notes != "" && notes != null)
            {
                command.Parameters.AddWithValue("@notes", notes);
            }
            else
            {
                command.Parameters.AddWithValue("@notes", System.DBNull.Value);
            }

            command.Parameters.AddWithValue("@createdByUserID", createdByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TestID = insertedID;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return TestID;
        }

        public static bool UpdateTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"UPDATE Tests
                             SET TestAppointmentID = @testAppointmentID,
                                 TestResult = @testResult,
                                 Notes = @notes,
                                 CreatedByUserID = @createdByUserID
                             WHERE
                                TestID = @testID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@testID", testID);
            command.Parameters.AddWithValue("@testAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@testResult", testResult);
            command.Parameters.AddWithValue("@notes", notes);
            command.Parameters.AddWithValue("@createdByUserID", createdByUserID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static byte GetPassedTestCount(int localDrivingLicenseApplicationID)
        {
            byte passedTestCount = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT PassedTestCount = count(TestTypeID)
                            FROM
                            Tests
                            INNER JOIN
                            TestAppointments
                            ON
                            Tests.TestAppointmentID = TestAppointments.TestAppointmentID
						    WHERE LocalDrivingLicenseApplicationID = @localDrivingLicenseApplicationID
                            and TestResult = 1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@localDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && byte.TryParse(result.ToString(), out byte ptCount))
                {
                    passedTestCount = ptCount;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return passedTestCount;
        }
    }
}
