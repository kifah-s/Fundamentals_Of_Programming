namespace DVLD_Business
{
    public class clsTest
    {
        public enum enMode { addNew = 0, update = 1 };
        public enMode mode = enMode.addNew;

        public int testID { set; get; }

        public int testAppointmentID { set; get; }

        //public clsTestAppointment testAppointmentInfo { set; get; }
    }
}
