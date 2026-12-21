using BL;

namespace UI
{
    internal static class Program
    {


        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // load data from database
            Global.Patients.loadOnStartup();
            Global.Doctors.LoadDoctors();
            Global.WaitingList.LoadOnStart();

            Application.Run(new frmMain());
        }
    }
}