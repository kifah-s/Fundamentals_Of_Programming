using DVLD_DataAccess;
using System.Data;

namespace DVLD_Business
{
    public class clsLicenseClass
    {
        public enum enMode { addNew = 0, update = 1 };
        public enMode mode = enMode.addNew;

        public int licenseClassID { set; get; }
        public string className { set; get; }
        public string classDescription { set; get; }
        public byte minimumAllowedAge { set; get; }
        public byte defaultValidityLength { set; get; }
        public float classFees { set; get; }

        public clsLicenseClass()
        {
            this.licenseClassID = -1;
            this.className = "";
            this.classDescription = "";
            this.minimumAllowedAge = 18;
            this.defaultValidityLength = 10;
            this.classFees = 0;

            mode = enMode.addNew;
        }

        public clsLicenseClass(int licenseClassID, string className, string classDescription, byte minimumAllowedAge, byte defaultValidityLength, float classFees)
        {
            this.licenseClassID = licenseClassID;
            this.className = className;
            this.classDescription = classDescription;
            this.minimumAllowedAge = minimumAllowedAge;
            this.defaultValidityLength = defaultValidityLength;
            this.classFees = classFees;

            mode = enMode.update;
        }

        private bool _AddNewLicenseClass()
        {
            // Call DataAccess Layer.
            this.licenseClassID = clsLicenseClassData.AddNewLicenseClass(this.className, this.classDescription, this.minimumAllowedAge, this.defaultValidityLength, this.classFees);


            return (this.licenseClassID != -1);
        }

        private bool _UpdateLicenseClass()
        {
            // Call DataAccess Layer.
            return clsLicenseClassData.UpdateLicenseClass(this.licenseClassID, this.className, this.classDescription, this.minimumAllowedAge, this.defaultValidityLength, this.classFees);
        }

        public static clsLicenseClass Find(int licenseClassID)
        {
            string className = "";
            string classDescription = "";
            byte minimumAllowedAge = 18;
            byte defaultValidityLength = 10;
            float classFees = 0;

            if (clsLicenseClassData.GetLicenseClassInfoByID(licenseClassID, ref className, ref classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
            {
                return new clsLicenseClass(licenseClassID, className, classDescription, minimumAllowedAge, defaultValidityLength, classFees);
            }
            else
            {
                return null;
            }
        }

        public static clsLicenseClass Find(string className)
        {
            int licenseClassID = -1;
            string classDescription = "";
            byte minimumAllowedAge = 18;
            byte defaultValidityLength = 10;
            float classFees = 0;

            if (clsLicenseClassData.GetLicenseClassInfoByClassName(className, ref licenseClassID, ref classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
            {
                return new clsLicenseClass(licenseClassID, className, classDescription, minimumAllowedAge, defaultValidityLength, classFees);
            }
            else
            {
                return null;
            }

        }

        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassData.GetAllLicenseClasses();
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.addNew:
                    if (_AddNewLicenseClass())
                    {
                        mode = enMode.update;

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.update:
                    return _UpdateLicenseClass();
            }

            return false;
        }
    }
}
