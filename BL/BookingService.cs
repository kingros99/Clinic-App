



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
  private bool SaveAppointment(clsAppointment appointment, clsValidationResult Result)
        {
            try 
            {
               var saveResult = appointment.Save();
                if (!saveResult.IsValid)
                {
                    Result.AddErrors(saveResult.Errors);

                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                Result.AddError("Database error. The appointment was not saved.");
                return false;
            }       
          
        }

    
private clsAppointment? GetActiveAppointment(int appointmentID, clsValidationResult result)
{
    clsAppointment? appointment = clsAppointment.GetAppointmentByID(appointmentID);
    if (appointment == null)
    {
        result.AddError("Appointment not found.");
        return null;
    }

    if (appointment.Status != enAppointmentStatus.Pending &&
        appointment.Status != enAppointmentStatus.Confirmed)
    {
        result.AddError("Only a pending or confirmed appointment can be changed.");
        return null;
    }
    return appointment;
}
    
   public BookingResult BookAppointment(int patientID, int doctorID, DateTime appointmentDate,
            TimeSpan startTime, TimeSpan endTime)
        {
            var result = new BookingResult();
            var valid = result.ValidationResult;
        // 1.check if patient exists and retrieve patient details
            clsPatient? patient = _patients.GetByIDFromBST(patientID);
            if (patient == null)
            {
                valid.AddError("Patient not found.");
                return result;
            }
// 2.check if doctor exists and retrieve doctor details
            clsDoctor? doctor = _doctors.GetDoctorByID(doctorID);
            if (doctor == null)
            {
                valid.AddError("Doctor not found.");
                return result;
            }
// 3. check if the doctor is available for the requested slot 
            if (clsDoctor.IsDoctorBusy(doctorID, appointmentDate, startTime))
            {
                valid.AddError("This slot is already booked.");
                return result;
            }
// 4. create a new appointment and save it to the database
            var appointment = new clsAppointment(patientID, doctorID, appointmentDate,
                startTime, endTime, enAppointmentStatus.Confirmed);
          if (!SaveAppointment(appointment, valid))
            {
                return result;
            }

            patient.AddAppointment(appointment);
            result.Appointment = appointment;
            return result;
        }
        public BookingResult BookWithNewPatient(string name, string email, string phone, string socialID,
    int doctorID, DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime)
{
    var registerResult = _patients.Register(name, email, phone, socialID, out int newID);
    if (!registerResult.IsValid)
    {
        var failed = new BookingResult();
        failed.ValidationResult.AddErrors(registerResult.Errors);
        return failed;
    }

    var result = BookAppointment(newID, doctorID, appointmentDate, startTime, endTime);
    result.NewPatientID = newID;
    return result;
}

// change status 
private clsValidationResult ChangeStatus(int appointmentID, enAppointmentStatus newStatus)
{
    var result = new clsValidationResult();

    clsAppointment? appointment = GetActiveAppointment(appointmentID, result);
    if (appointment == null)
        return result;

    appointment.Status = newStatus;
    if (!SaveAppointment(appointment, result))
        return result;

    clsPatient? patient = _patients.GetByIDFromBST(appointment.PatientID);
    if (patient != null)
        patient.UpdateAppointmentStatus(appointmentID, newStatus);

    return result;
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
            var result = new clsValidationResult();
            clsAppointment? appointment = GetActiveAppointment(appointmentID, result);
            if (appointment == null)
                return result;

            // check if the doctor is available for the new slot
            
            if (clsDoctor.IsDoctorBusy(newDoctorID, newDate, newStartTime))
            {
                result.AddError("The doctor is not available for the requested slot.");
                return result;
            }

            // update the appointment details
            appointment.DoctorID = newDoctorID;
          appointment.AppointmentDate = newDate.Date;
            appointment.StartTime = newStartTime;
            appointment.EndTime = newEndTime;

            if (!SaveAppointment(appointment, result))
                return result;

            clsPatient? patient = _patients.GetByIDFromBST(appointment.PatientID);
            if (patient != null)
            {
                patient.ReplaceAppointment(appointment);
                
            }

            return result;
        }


     
    }}


