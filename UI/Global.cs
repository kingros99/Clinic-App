using BL;
using System;
using System.Collections.Generic;
using System.Text;

namespace UI
{
    public static class Global
    {
        // BL 
        internal static clsPatientService Patients = new clsPatientService();
        internal static DoctorsService Doctors = new DoctorsService();
        internal static BookingService Booking = new BookingService(Patients, Doctors);
        internal static WaitingListService WaitingList = new WaitingListService(Patients, Doctors, Booking);
        internal static ReportService Reports = new ReportService();
    }
}
