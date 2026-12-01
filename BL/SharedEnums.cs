namespace BL
{
    public enum enMode
    {
        Update,
        New
    }

    public enum enAppointmentStatus : byte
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
}