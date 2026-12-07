using DAL;
using System;
using System.Data;

namespace BL
{
    public class clsAppointment
    {
        #region Properties

        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public enAppointmentStatus Status { get; set; }
        public enMode mode { get; set; }

        private clsPatient? _patient;
        public clsPatient? Patient
        {
            get
            {
                if (_patient == null)
                    _patient = clsPatient.GetPatientByID(PatientID);
                return _patient;
            }
        }

        private clsDoctor? _doctor;
        public clsDoctor? Doctor
        {
            get
            {
                if (_doctor == null)
                    _doctor = clsDoctor.GetDoctorByID(DoctorID);
                return _doctor;
            }
        }

        #endregion


        #region Constructors

        public clsAppointment(int patientID, int doctorID, DateTime appointmentDate,
            TimeSpan startTime, TimeSpan endTime, enAppointmentStatus status)
        {
            this.AppointmentID = -1;
            this.PatientID = patientID;
            this.DoctorID = doctorID;
            this.AppointmentDate = appointmentDate.Date;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.Status = status;
            this.mode = enMode.New;
        }

          internal clsAppointment(int appointmentID, int patientID, int doctorID, DateTime appointmentDate,
            TimeSpan startTime, TimeSpan endTime, enAppointmentStatus status)
        {
            this.AppointmentID = appointmentID;
            this.PatientID = patientID;
            this.DoctorID = doctorID;
            this.AppointmentDate = appointmentDate.Date;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.Status = status;
            this.mode = enMode.Update;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();

            if (PatientID <= 0)
                result.AddError("Patient is required.");

            if (DoctorID <= 0)
                result.AddError("Doctor is required.");

            if (AppointmentDate == DateTime.MinValue)
                result.AddError("Appointment Date is required.");

            if (EndTime <= StartTime)
                result.AddError("End Time must be after Start Time.");

            if (!Enum.IsDefined(typeof(enAppointmentStatus), Status))
                result.AddError("Invalid appointment status.");

            return result;
        }

        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            if (Patient is null)
            {
                result.AddError("Selected patient does not exist.");
                return result;
            }

            if (Doctor is null)
            {
                result.AddError("Selected doctor does not exist.");
                return result;
            }

            return result;
        }

        #endregion


        #region Add / Update / Delete

        private clsValidationResult _AddAppointment()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            AppointmentID = AppointmentsData.AddNewAppointment(
                PatientID, DoctorID, AppointmentDate, StartTime, EndTime, (byte)Status);

            if (AppointmentID == -1)
            {
                result.AddError("Failed to add appointment to database.");
            }
            else
            {
                mode = enMode.Update;
            }

            return result;
        }

        private clsValidationResult _UpdateAppointment()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            if (AppointmentID == -1)
            {
                result.AddError("This appointment is not found.");
                return result;
            }

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            bool updated = AppointmentsData.UpdateAppointment(
                AppointmentID, PatientID, DoctorID, AppointmentDate, StartTime, EndTime, (byte)Status);

            if (!updated)
            {
                result.AddError("Appointment couldn't be updated. Problem in database.");
            }

            return result;
        }

        public static clsValidationResult DeleteAppointmentByID(int id)
        {
            var result = new clsValidationResult();

            bool deleted = AppointmentsData.DeleteAppointment(id);

            if (!deleted)
                result.AddError("Couldn't delete appointment. Problem with database.");

            return result;
        }

        #endregion


        #region Find

        public static clsAppointment? GetAppointmentByID(int id)
        {
            int patientID = -1;
            int doctorID = -1;
            DateTime appointmentDate = DateTime.MinValue;
            TimeSpan startTime = TimeSpan.Zero;
            TimeSpan endTime = TimeSpan.Zero;
            byte status = 0;

            if (AppointmentsData.GetAppointmentInfoByID(
                id, ref patientID, ref doctorID, ref appointmentDate, ref startTime, ref endTime, ref status))
            {
                return new clsAppointment(
                    id, patientID, doctorID, appointmentDate, startTime, endTime, (enAppointmentStatus)status);
            }

            return null;
        }

        #endregion


        #region Getters For View

        public static int GetAllAppointmentsCount()
        {
            return AppointmentsData.GetAppointmentsCount();
        }

        public static DataTable GetAllAppointments()
        {
            return AppointmentsData.GetAllAppointments();
        }

        #endregion


        public clsValidationResult Save()
        {
            switch (this.mode)
            {
                case enMode.New:
                    return _AddAppointment();

                case enMode.Update:
                    return _UpdateAppointment();

                default:
                    var result = new clsValidationResult();
                    result.AddError("Problem with saving internally.");
                    return result;
            }
        }
    }
}