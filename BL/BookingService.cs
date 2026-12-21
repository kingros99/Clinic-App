namespace BL
{
    public class BookingResult
    {
        public clsValidationResult ValidationResult { get; } = new clsValidationResult();
        public clsAppointment? Appointment { get; set; }
        public bool IsSuccess => ValidationResult.IsValid && Appointment != null;
        public int NewPatientID { get; set; } = -1;
    }

    public class BookingService
    {
        // to use the services for patients and doctors to check if they exist and to get their details
        private clsPatientService _patients;
        private DoctorsService _doctors;

        public BookingService(clsPatientService patients, DoctorsService doctors)
        {
            _patients = patients;
            _doctors = doctors;
        }

        // helper methods
        private clsAppointment? GetActiveAppointment(int appointmentID, out clsValidationResult result)
        {
            result = new clsValidationResult();
            clsAppointment? appointment = clsAppointment.GetAppointmentByID(appointmentID);
            if (appointment == null)
            {
                result.AddError("Appointment not found.");
                return null;
            }

            if (appointment.Status != enAppointmentStatus.Pending && appointment.Status != enAppointmentStatus.Confirmed)
            {
                result.AddError("Only a pending or confirmed appointment can be changed.");
                return null;
            }
            return appointment;
        }

        public BookingResult BookAppointment(int patientID, int doctorID, DateTime appointmentDate,TimeSpan startTime, TimeSpan endTime)
        {
            var result = new BookingResult();
            var validation = result.ValidationResult;
            // 1.check if patient exists and retrieve patient details
            clsPatient? patient = _patients.GetByIDFromBST(patientID);
            if (patient == null)
            {
                validation.AddError("Patient not found.");
                return result;
            }
            // 2.check if doctor exists and retrieve doctor details
            clsDoctor? doctor = _doctors.GetDoctorByID(doctorID);
            if (doctor == null)
            {
                validation.AddError("Doctor not found.");
                return result;
            }
            // 3. check if the doctor is available for the requested slot 
            if (clsDoctor.IsDoctorBusy(doctorID, appointmentDate, startTime))
            {
                validation.AddError("This slot is already booked.");
                return result;
            }
            // 4. create a new appointment and save it to the database
            var appointment = new clsAppointment(patientID, doctorID, appointmentDate,
                startTime, endTime, enAppointmentStatus.Confirmed);

            var saveResult = appointment.Save();
            if (!saveResult.IsValid)
            {
                validation.AddErrors(saveResult.Errors);
                return result;
            }

            patient.AddAppointment(appointment);
            result.Appointment = appointment;
            return result;
        }

       
        // change status 
        private clsValidationResult ChangeStatus(int appointmentID, enAppointmentStatus newStatus)
        {
            clsAppointment? appointment = GetActiveAppointment(appointmentID, out var result);
            if (appointment == null) return result;

            appointment.Status = newStatus;
            var saveResult = appointment.Save();
            if (!saveResult.IsValid) return saveResult;

            clsPatient? patient = _patients.GetByIDFromBST(appointment.PatientID);
            if (patient != null) patient.UpdateAppointmentStatus(appointmentID, newStatus);

            return saveResult;
        }

        public clsValidationResult CancelAppointment(int appointmentID)
        {
            return ChangeStatus(appointmentID, enAppointmentStatus.Cancelled);
        }

        public clsValidationResult CompleteAppointment(int appointmentID)
        {
            return ChangeStatus(appointmentID, enAppointmentStatus.Completed);
        }

        public clsValidationResult MarkNoShow(int appointmentID)
        {
            return ChangeStatus(appointmentID, enAppointmentStatus.NoShow);
        }

        //  reschedule appointment
        public clsValidationResult RescheduleAppointment(int appointmentID, int newDoctorID, DateTime newDate, TimeSpan newStartTime, TimeSpan newEndTime)
        {
            clsAppointment? appointment = GetActiveAppointment(appointmentID, out var result);
            if (!result.IsValid) return result;

            // check if the doctor is available for the new slot
            if (clsDoctor.IsDoctorBusy(newDoctorID, newDate, newStartTime))
            {
                result.AddError("The doctor is not available for the requested slot.");
                return result;
            }

            // update the appointment details
            appointment!.DoctorID = newDoctorID;
            appointment.AppointmentDate = newDate.Date;
            appointment.StartTime = newStartTime;
            appointment.EndTime = newEndTime;

            var saveResult = appointment.Save();
            if (!saveResult.IsValid) return saveResult;

            clsPatient? patient = _patients.GetByIDFromBST(appointment.PatientID);
            if (patient != null) patient.ReplaceAppointment(appointment);

            return saveResult;
        }
    }
}