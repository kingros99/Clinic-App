namespace BL
{
    public enum enMode
    {
        Update,
        New 
    }

    public enum enAppointmentStatus : byte // tiny int 
    {
        Pending = 0,
        Confirmed = 1,
        Completed = 2,
        Cancelled = 3,
        NoShow = 4
    }

    public enum enDoctorSpecialty : byte
    {
        GeneralPractice = 0,
        Cardiology = 1,
        Dermatology = 2,
        Pediatrics = 3,
        Orthopedics = 4,
        Neurology = 5
    }
    public enum enReportFilter : byte
    {
        None = 0,
        Date = 1,
        Doctor = 2,
        Status = 3
    }
}