using DAL;
using System.Data;
using System.Numerics;
using WaitingEntries = DataStructures.LinkedList.LinkedList<BL.clsWaitingList>;

namespace BL
{
    public class WaitingListService
    {
        #region Feilds

        private clsPatientService _patients;
        private DoctorsService _doctors;
        private BookingService _bookingService;
        #endregion


        #region constructors
        public WaitingListService(clsPatientService patients, DoctorsService doctors, BookingService bookingService)
        {

            _patients = patients;
            _doctors = doctors;
            _bookingService = bookingService;
        }
        #endregion

        #region loadOnStart

        public void LoadOnStart()
        {
            var allDoctors = _doctors.GetAllDoctors();
            foreach (var doctor in allDoctors)
            {
                var queue = doctor.WaitingList;
                while (!queue.IsEmpty) queue.Dequeue();

            }
            DataTable dt = WaitingListData.GetAllWaitingList();
            foreach (DataRow row in dt.Rows)
            {
                int waitID = Convert.ToInt32(row["WaitID"]);
                DateTime createdAt = Convert.ToDateTime(row["CreatedAt"]);
                if (createdAt.Date < DateTime.Now.Date)
                {
                    WaitingListData.DeleteWaitingList(waitID);
                    continue;
                }


                int patientID = Convert.ToInt32(row["PatientID"]);
                int doctorID = Convert.ToInt32(row["DoctorID"]);

                var entry = new clsWaitingList(waitID, patientID, doctorID, createdAt);

                _doctors.GetDoctorByID(doctorID)?.WaitingList.Enqueue(entry);
            }


        }

        #endregion

        #region AddToWaitingList

        private bool IsPatientInWaitingList(clsDoctor doctor, int patientID)
        {
            bool found = false;

            for (int i = doctor.WaitingList.Length; i > 0; i--)
            {
                clsWaitingList entry = doctor.WaitingList.Peek();
                doctor.WaitingList.Dequeue();
                doctor.WaitingList.Enqueue(entry);
                if (entry.PatientID == patientID) found = true;
            }

            return found;
        }
        public clsValidationResult ValidateWatingListAdd(int patientID,int doctorID)
        {
            var result = new clsValidationResult();
            clsPatient? patient = _patients.GetByIDFromBST(patientID);
            if (patient is null)
            {
                result.AddError("patient not found");
                return result;
            }
            clsDoctor? doctor = _doctors.GetDoctorByID(doctorID);
            if (doctor is null)
            {
                result.AddError("doctor not found");
                return result;
            }
            // prevent adding the same patient twice to the same doctor's waiting list
            if (IsPatientInWaitingList(doctor, patientID))
            {
                result.AddError("Patient is already in this doctor's waiting list.");
            }

            // if day end and no more slots you can not join waitlist
            if (doctor.GenerateSlots(DateTime.Today).Length == 0)
            {
                result.AddError("There are no more appointments today.");
            }

            // just an extra condition that he can not join waitlist if any slots avalible ****
            if (doctor.GetAvailableSlots(DateTime.Today).Length > 0)
            {
                result.AddError("There are free appointments today. Book one directly.");
            }
            return result;
        }

        public clsValidationResult AddToWaitingList(int patientID, int doctorID)
        {
            var result = ValidateWatingListAdd(patientID, doctorID);

            if (!result.IsValid) return result;

            clsDoctor? doctor = _doctors.GetDoctorByID(doctorID);
        
            var entry = new clsWaitingList(patientID, doctorID, DateTime.Now);

            result = entry.Save();
            if (!result.IsValid) return result;

            doctor!.WaitingList.Enqueue(entry);
            return result;


        }

      

        #endregion

        #region GetWaitingListForDoctor

        //instead using queue of the doctor direct to save data 
        public WaitingEntries GetWaitingListForDoctor(int doctorID)
        {
            var entries = new WaitingEntries();

            clsDoctor? doctor = _doctors.GetDoctorByID(doctorID);
            if (doctor == null) return entries;


            for (int i = doctor.WaitingList.Length; i > 0; i--)
            {
                clsWaitingList entry = doctor.WaitingList.Peek();
                doctor.WaitingList.Dequeue();
                doctor.WaitingList.Enqueue(entry);
                entries.InsertAtEnd(entry);
            }

            return entries;
        }
        #endregion

        #region Offerfreedslot 

        // once someone cancel or make a reschadule this fun will be called 

        public clsValidationResult OfferFreedSlot(clsAppointment freeSlot, Func<clsWaitingList, bool> decision)
        {
            var result = new clsValidationResult();

            // past or not today
            if (freeSlot.AppointmentDate.Date != DateTime.Today || DateTime.Today + freeSlot.StartTime <= DateTime.Now)
            {
                result.AddError("This slot is not available for today's waiting list.");
                return result;
            }

            clsDoctor? doctor = _doctors.GetDoctorByID(freeSlot.DoctorID);
            if (doctor == null)
            {
                result.AddError("doctor not found");
                return result;
            }

            bool accepted = false;

            // offer tha freeslot to the fisrt patient until someone accept it 
            while (!doctor.WaitingList.IsEmpty && !accepted)
            {
                clsWaitingList entry = doctor.WaitingList.Peek();
                accepted = decision(entry);

                if (accepted)
                {
                    var booking = _bookingService.BookAppointment(
                        entry.PatientID,
                        freeSlot.DoctorID,
                        freeSlot.AppointmentDate,
                        freeSlot.StartTime,
                        freeSlot.EndTime);

                    if (!booking.IsSuccess)
                    {
                        result.AddErrors(booking.ValidationResult.Errors);
                        return result;
                    }
                }

                var deleteResult = clsWaitingList.DeleteWaitingListByID(entry.WaitID);
                if (!deleteResult.IsValid) return deleteResult;

                doctor.WaitingList.Dequeue();
            }

            return result;
        }
        #endregion
    }
}