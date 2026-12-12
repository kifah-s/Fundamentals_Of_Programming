using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { addNew = 0, Update = 1 }
        public enMode mode = enMode.addNew;

        public int localDrivingLicenseApplicationID { set; get; }

        public int licenseClassID { set; get; }

        public clsLicenseClass LicenseClassInfo;

        public string personFullName
        {
            get
            {
                return base.personInfo.fullName;
                //return clsPerson.Find(applicantPersonID).fullName;
            }
        }

        public clsLocalDrivingLicenseApplication()
        {
            this.localDrivingLicenseApplicationID = -1;
            this.licenseClassID = -1;

            mode = enMode.addNew;
        }

        private clsLocalDrivingLicenseApplication(int localDrivingLicenseApplicationID, int applicationID, int applicantPersonID, DateTime applicationDate, int applicationTypeID, enApplicationStatus applicationStatus, DateTime lastStatusDate, float paidFees, int createdByUserID, int licenseClassID)
        {
            this.localDrivingLicenseApplicationID = localDrivingLicenseApplicationID; ;
            this.applicationID = applicationID;
            this.applicantPersonID = applicantPersonID;
            this.applicationDate = applicationDate;
            this.applicationTypeID = (int)applicationTypeID;
            this.applicationStatus = applicationStatus;
            this.lastStatusDate = lastStatusDate;
            this.paidFees = paidFees;
            this.createdByUserID = createdByUserID;
            this.licenseClassID = licenseClassID;
            this.LicenseClassInfo = clsLicenseClass.Find(licenseClassID);

            mode = enMode.Update;
        }

        private bool _AddNewLocalDrivingLicenseApplication()
        {
            // Call DataAccess Layer.
            this.localDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.applicationID, this.licenseClassID);

            return (this.localDrivingLicenseApplicationID != -1);
        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {
            // Call DataAccess Layer .
            return clsLocalDrivingLicenseApplicationData.UpdateLocalDrivingLicenseApplication(this.localDrivingLicenseApplicationID, this.applicationID, this.licenseClassID);
        }

        public static clsLocalDrivingLicenseApplication FindByLocalDrivingAppLicenseID(int localDrivingLicenseApplicationID)
        {
            int applicationID = -1, licenseClassID = -1;

            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByID(localDrivingLicenseApplicationID, ref applicationID, ref licenseClassID);

            if (isFound)
            {
                // Now we find the base application.
                clsApplication application = clsApplication.FindBaseApplication(applicationID);

                // We return new object of that person with the right data.
                return new clsLocalDrivingLicenseApplication(localDrivingLicenseApplicationID, application.applicationID, application.applicantPersonID, application.applicationDate, application.applicationTypeID, (enApplicationStatus)application.applicationStatus, application.lastStatusDate, application.paidFees, application.createdByUserID, licenseClassID);
            }
            else
            {
                return null;
            }
        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int applicationID)
        {
            int localDrivingLicenseApplicationID = -1, licenseClassID = -1;

            bool IsFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID(applicationID, ref localDrivingLicenseApplicationID, ref licenseClassID);

            if (IsFound)
            {
                // Now we find the base application.
                clsApplication application = clsApplication.FindBaseApplication(applicationID);

                // We return new object of that person with the right data.
                return new clsLocalDrivingLicenseApplication(localDrivingLicenseApplicationID, application.applicationID, application.applicantPersonID, application.applicationDate, application.applicationTypeID, (enApplicationStatus)application.applicationStatus, application.lastStatusDate, application.paidFees, application.createdByUserID, licenseClassID);
            }
            else
            {
                return null;
            }
        }

        public bool Save()
        {
            /*
             Because of inheritance first we call the save method in the base class,
             it will take care of adding all information to the application table.
            */
            base.mode = (clsApplication.enMode)mode;
            if (!base.Save())
            {
                return false;
            }

            // After we save the main application now we save the sub application.
            switch (mode)
            {
                case enMode.addNew:
                    if (_AddNewLocalDrivingLicenseApplication())
                    {
                        mode = enMode.Update;

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    {
                        return _UpdateLocalDrivingLicenseApplication();
                    }
            }

            return false;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplications();
        }

        public bool Delete()
        {
            bool isLocalDrivingApplicationDeleted = false;
            bool isBaseApplicationDeleted = false;

            // First we delete the Local Driving License Application.
            isLocalDrivingApplicationDeleted = clsLocalDrivingLicenseApplicationData.DeleteLocalDrivingLicenseApplication(this.localDrivingLicenseApplicationID);

            if (!isLocalDrivingApplicationDeleted)
            {
                return false;
            }

            // Then we delete the base Application.
            isBaseApplicationDeleted = base.SetDelete();

            return isBaseApplicationDeleted;
        }

        public bool DoesPassTestType(clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesPassTestType(this.localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public static bool DoesPassTestType(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesPassTestType(localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public bool DoesPassPreviousTest(clsTestType.enTestType currentTestType)
        {
            switch (currentTestType)
            {
                case clsTestType.enTestType.visionTest:
                    {
                        // In this case no required previous test to pass.
                        return true;
                    }

                case clsTestType.enTestType.writtenTest:
                    {
                        /*
                         Written Test, you cannot schedule it before person passes the vision test.
                         We check if pass vision test 1.
                        */
                        return this.DoesPassPreviousTest(clsTestType.enTestType.visionTest);
                    }

                case clsTestType.enTestType.streetTest:
                    {
                        /*
                         Street Test, you cannot schedule it before person passes the written test.
                         We check if pass Written 2.
                        */
                        return this.DoesPassPreviousTest(clsTestType.enTestType.writtenTest);
                    }

                default:
                    {
                        return false;
                    }
            }

        }

        public bool DoesAttendTestType(clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.DoesAttendTestType(this.localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public byte TotalTrialsPerTest(clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(this.localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public static byte TotalTrialsPerTest(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public bool AttendedTest(clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(this.localDrivingLicenseApplicationID, (int)testTypeID) > 0;
        }

        public static bool AttendedTest(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.TotalTrialsPerTest(localDrivingLicenseApplicationID, (int)testTypeID) > 0;
        }

        public bool IsThereAnActiveScheduledTest(clsTestType.enTestType testTypeID)
        {
            return clsLocalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(this.localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public static bool IsThereAnActiveScheduledTest(int localDrivingLicenseApplicationID, clsTestType.enTestType testTypeID)
        {

            return clsLocalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(localDrivingLicenseApplicationID, (int)testTypeID);
        }

        public clsTest GetLastTestPerTestType(clsTestType.enTestType testTypeID)
        {
            return clsTest.FindLastTestPerPersonAndLicenseClass(this.applicantPersonID, this.licenseClassID, testTypeID);
        }

        public byte GetPassedTestCount()
        {
            return clsTest.GetPassedTestCount(this.localDrivingLicenseApplicationID);
        }

        public static byte GetPassedTestCount(int localDrivingLicenseApplicationID)
        {
            return clsTest.GetPassedTestCount(localDrivingLicenseApplicationID);
        }

        public bool PassedAllTests()
        {
            return clsTest.PassedAllTests(this.localDrivingLicenseApplicationID);
        }

        public static bool PassedAllTests(int localDrivingLicenseApplicationID)
        {
            // If total passed test less than 3 it will return false otherwise will return true.
            return clsTest.PassedAllTests(localDrivingLicenseApplicationID);
        }

        public int IssueLicenseForTheFirstTime(string notes, int createdByUserID)
        {
            int driverID = -1;

            clsDriver driver = clsDriver.FindByPersonID(this.applicantPersonID);

            if (driver == null)
            {
                // We check if the driver already there for this person.
                driver = new clsDriver();

                driver.personID = this.applicantPersonID;
                driver.createdByUserID = createdByUserID;

                if (driver.Save())
                {
                    driverID = driver.driverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                driverID = driver.driverID;
            }

            // Now we diver is there, so we add new license.
            clsLicense license = new clsLicense();
            license.applicationID = this.applicationID;
            license.driverID = driverID;
            license.licenseClass = this.licenseClassID;
            license.issueDate = DateTime.Now;
            license.expirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.defaultValidityLength);
            license.notes = notes;
            license.paidFees = this.LicenseClassInfo.classFees;
            license.isActive = true;
            license.issueReason = clsLicense.enIssueReason.firstTime;
            license.createdByUserID = createdByUserID;

            if (license.Save())
            {
                // Now we should set the application status to complete.
                this.SetComplete();

                return license.licenseID;
            }
            else
            {
                return -1;
            }
        }

        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID() != -1);
        }

        public int GetActiveLicenseID()
        {
            // This will get the license id that belongs to this application.
            return clsLicense.GetActiveLicenseIDByPersonID(this.applicantPersonID, this.licenseClassID);
        }
    }
}
