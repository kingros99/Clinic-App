using BL;

namespace UI
{
    internal static class Program
    {
       // BL 
        internal static clsPatientService Patients = new clsPatientService();
        internal static DoctorsService Doctors = new DoctorsService();
        internal static BookingService Booking = new BookingService(Patients, Doctors);
        internal static WaitingListService WaitingList = new WaitingListService(Patients, Doctors, Booking);

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // load data from database
            Patients.loadOnStartup();
            Doctors.LoadDoctors();
            WaitingList.LoadOnStart();

            Application.Run(new frmMain());
        }
    }
}