namespace DVLD_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // clsPersonDataTests ..
            //clsPersonDataTests.TestGetPersonInfoByID(1);
            //clsPersonDataTests.GetPersonInfoByNationalNoTest("N1");
            //clsPersonDataTests.TestAddNewPerson();
            //clsPersonDataTests.TestUpdatePerson(1030);
            //clsPersonDataTests.TestGetAllPeople();
            //clsPersonDataTests.TestDeletePerson(1030);
            //clsPersonDataTests.TestIsPersonExist(9999);
            //clsPersonDataTests.TestIsPersonExist("N500");

            // ---------------------------------------------------------------

            // clsCountryDataTests ..
            //clsCountryDataTests.TestGetCountryInfoByID(1);
            //clsCountryDataTests.TestGetCountryInfoByName("Italy");
            //clsCountryDataTests.TestGetAllCountries();

            // ---------------------------------------------------------------

            // clsCountryTests ..
            //clsCountryTests.TestFindCountry(1);
            //clsCountryTests.TestFindCountry("syria");
            //clsCountryTests.TestGetAllCountries();

            // ---------------------------------------------------------------

            // clsUserDataTests ..
            //clsUserDataTests.TestGetUserInfoByUserID(1);
            //clsUserDataTests.TestGetUserInfoByPersonID(1025);
            //clsUserDataTests.TestGetUserInfoByUsernameAndPassword("user4", "12345");
            //clsUserDataTests.TestAddNewUser();
            //clsUserDataTests.TestUpdateUser();
            //clsUserDataTests.TestGetAllUsers();
            //clsUserDataTests.TestDeleteUser();
            //clsUserDataTests.TestIsUserExist(1);
            //clsUserDataTests.TestIsUserExist("user4");
            //clsUserDataTests.TestIsUserExistForPersonID(1025);
            //clsUserDataTests.TestDoesPersonHaveUser(1025);
            //clsUserDataTests.TestChangePassword(17, "12345");

            // ---------------------------------------------------------------

            // clsApplicationTypeDataTests ..
            //clsApplicationTypeDataTests.TestGetApplicationTypeInfoByID(10);
            //clsApplicationTypeDataTests.TestGetAllApplicationTypes();
            //clsApplicationTypeDataTests.TestAddNewApplicationType("Test 1", 20);

            // ---------------------------------------------------------------

            // clsTestTypeDataTests ..
            //clsTestTypeDataTests.TestGetTestTypeInfoByID(1);
            //clsTestTypeDataTests.TestGetAllTestTypes();
            //clsTestTypeDataTests.TestAddNewTestType("Test1", "kkkkkkkk", 50);

            // ---------------------------------------------------------------

            // clsApplicationDataTests ..
            //clsApplicationDataTests.TestGetApplicationInfoByID(110);
            //clsApplicationDataTests.TestGetAllApplications();
            //clsApplicationDataTests.TestAddNewApplication(1, DateTime.Now, 5, 1, DateTime.Now, 15, 1);
            //clsApplicationDataTests.TestUpdateApplication(138, 1, DateTime.Now, 1, 2, DateTime.Now, 10, 1);
            //clsApplicationDataTests.TestDeleteApplication(138);
            //clsApplicationDataTests.TestIsApplicationExist(132);
            //clsApplicationDataTests.TestGetActiveApplicationID(personID: 1, applicationTypeID: 1);
            //clsApplicationDataTests.TestGetActiveApplicationIDForLicenseClass(1, 1, 3);
            //clsApplicationDataTests.TestUpdateStatus(132, 2);

            // ---------------------------------------------------------------

            // clsLocalDrivingLicenseApplicationDataTests ..
            //clsLocalDrivingLicenseApplicationDataTests.TestGetLocalDrivingLicenseApplicationInfoByID(36);
            //clsLocalDrivingLicenseApplicationDataTests.TestGetLocalDrivingLicenseApplicationInfoByApplicationID(110);
            //clsLocalDrivingLicenseApplicationDataTests.TestGetAllLocalDrivingLicenseApplications();
            //clsLocalDrivingLicenseApplicationDataTests.TestAddNewLocalDrivingLicenseApplication(110, 1);
            //clsLocalDrivingLicenseApplicationDataTests.TestUpdateLocalDrivingLicenseApplication(36, 110, 3);
            //clsLocalDrivingLicenseApplicationDataTests.TestDeleteLocalDrivingLicenseApplication(46);
            //clsLocalDrivingLicenseApplicationDataTests.TestDoesPassTestType(36, 2);
            //clsLocalDrivingLicenseApplicationDataTests.TestDoesAttendTestType(36, 2);
            //clsLocalDrivingLicenseApplicationDataTests.TestTotalTrialsPerTest(localDrivingLicenseApplicationID: 1, testTypeID: 2);
            //clsLocalDrivingLicenseApplicationDataTests.TestIsThereAnActiveScheduledTest(localDrivingLicenseApplicationID: 1, testTypeID: 2);

            // ---------------------------------------------------------------

            // clsLicenseClassDataTests ..
            //clsLicenseClassDataTests.TestGetLicenseClassInfoByID(1);
            //clsLicenseClassDataTests.TestGetLicenseClassInfoByClassName("Class 3 - Small Motorcycle");
            //clsLicenseClassDataTests.TestGetAllLicenseClasses();
            //clsLicenseClassDataTests.TestAddNewLicenseClass("test", "test", 18, 5, 10);
            //clsLicenseClassDataTests.TestUpdateLicenseClass(8, "test2", "test2", 18, 5, 10);

            // ---------------------------------------------------------------

            // clsTestDataTests ..
            //clsTestDataTests.TestGetTestInfoByID(64);
            //clsTestDataTests.TestGetLastTestByPersonAndTestTypeAndLicenseClass(1, 1, 1);
            //clsTestDataTests.TestGetAllTests();

            // ---------------------------------------------------------------

            // clsTestAppointmentDataTests ..
            //clsTestAppointmentDataTests.TestGetTestAppointmentInfoByID(110);
            //clsTestAppointmentDataTests.TestGetLastTestAppointment(36, 2);
            //clsTestAppointmentDataTests.TestGetAllTestAppointments();
            //clsTestAppointmentDataTests.TestGetApplicationTestAppointmentsPerTestType(36, 2);
            //clsTestAppointmentDataTests.TestAddNewTestAppointment(2, 36, DateTime.Now, 20, 1, 115);
            //clsTestAppointmentDataTests.TestUpdateTestAppointment(128, 3, 36, DateTime.Now, 20, 1, true, 115);
            //clsTestAppointmentDataTests.TestGetTestID(111);

            // ---------------------------------------------------------------

            // clsDriverDataTests..
            //clsDriverDataTests.TestGetDriverInfoByDriverID(8);
            //clsDriverDataTests.TestGetDriverInfoByPersonID(1025);
            //clsDriverDataTests.TestGetAllDrivers();
            //clsDriverDataTests.TestAddNewDriver(1029, 1);
            //clsDriverDataTests.TestUpdateDriver(14, 1029, 1);

            // ---------------------------------------------------------------

            // clsLicenseDataTests ..
            //clsLicenseDataTests.TestGetLicenseInfoByID(23);
            //clsLicenseDataTests.TestGetAllLicenses();
            //clsLicenseDataTests.TestGetDriverLicenses(8);
            //clsLicenseDataTests.TestAddNewLicense(110, 8, 2, DateTime.Now, DateTime.Now, "Test", 20, true, 1, 1);
            //clsLicenseDataTests.TestUpdateLicense(29, 110, 8, 2, DateTime.Now, DateTime.Now, "Test 2", 20, true, 1, 1);
            //clsLicenseDataTests.TestGetActiveLicenseIDByPersonID(1031, 2);
            //clsLicenseDataTests.TestDeactivateLicense(29);

            // ---------------------------------------------------------------

            // clsDetainedLicenseDataTests ..
            //clsDetainedLicenseDataTests.TestGetDetainedLicenseInfoByID(12);
            //clsDetainedLicenseDataTests.TestGetDetainedLicenseInfoByLicenseID(27);
            //clsDetainedLicenseDataTests.TestGetAllDetainedLicenses();

            // ---------------------------------------------------------------

            // clsDetainedLicenseDataTests ..
            //clsInternationalLicenseDataTests.TestGetInternationalLicenseInfoByID(16);
            //clsInternationalLicenseDataTests.TestGetAllInternationalLicenses();
            //clsInternationalLicenseDataTests.TestGetDriverInternationalLicenses(9);
            //clsInternationalLicenseDataTests.TestGetActiveInternationalLicenseIDByDriverID(11);

            // ---------------------------------------------------------------




            Console.ReadKey();
        }
    }
}