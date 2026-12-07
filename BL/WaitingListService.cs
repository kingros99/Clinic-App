using DAL;
using System.Data;
using WaitingEntries = DataStructures.LinkedList.LinkedList<BL.clsWaitingList>;

namespace BL
{
    public class WaitingListService
    {
        # region Feilds
       
        private clsPatientService _patients;
        private DoctorsService _doctors;
        private BookingService _bookingService;
        #endregion

       
        # region constructors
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
           
            DataTable dt = WaitingListData.GetAllWaitingList();
            foreach (DataRow row in dt.Rows)
            {
                int waitID = Convert.ToInt32(row["WaitID"]);
                DateTime createdAt = Convert.ToDateTime(row["CreatedAt"]);
                if (createdAt.Date < DateTime.Now.Date)
                {
                  try
                    {
                        WaitingListData.DeleteWaitingList(waitID);
                    }
                    catch (Exception )
                    {
                      // log the error in DAL
                    }
                    continue; 
                }


                int patientID = Convert.ToInt32(row["PatientID"]);
                int doctorID = Convert.ToInt32(row["DoctorID"]);

              var entry = new clsWaitingList(waitID, patientID, doctorID, createdAt);

              _doctors.GetDoctorByID(doctorID)?.WaitingList.Enqueue(entry);
            }


        }
        #endregion
        # region AddToWaitingList
        // 
        public clsValidationResult addToWaitingList(int patientID, int doctorID)
        {

             var result = new clsValidationResult();
            // check patient and doctor from memory (bst)'
            clsPatient? patient = _patients.GetByIDFromBST(patientID);
            if (patient==null)
            {
                result.AddError(" patient not found");
                return result;
            }
            clsDoctor?  doctor = _doctors.GetDoctorByID(doctorID);
            if (doctor == null)
            {
                result.AddError("doctor not found ");
                return result;
            }

           var  entry = new clsWaitingList(patientID, doctorID, DateTime.Now);
           try
            {
                
               // if day end and no more slots you can not join waitlist
                if (doctor.GenerateSlots(DateTime.Today).Length == 0)
                {
                    result.AddError("There are no more appointments today.");
                    return result;
                }

              // just an extra condition that he can not join waitlist if any slots avalible 
                if (doctor.GetAvailableSlots(DateTime.Today).Length > 0)
                {
                    result.AddError("There are free appointments today. Book one directly.");
                    return result;
                }

                result = entry.Save();
            } catch (Exception)
            {
                result.AddError("database error, patient was not add it to waitlist");

            }
            if (result.IsValid)
            {
                doctor.WaitingList.Enqueue(entry);
            }
      return result;


        }
        
            
            # endregion 
# region GetWaitingListForDoctor

//instead using queue of the doctor direct to save data 
public WaitingEntries GetWaitingListForDoctor(int doctorID)
{
    var entries = new WaitingEntries();

    clsDoctor? doctor = _doctors.GetDoctorByID(doctorID);
    if (doctor == null)
        return entries;

  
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

        #region afferfreedslot 

        // once someone cancel or make a reschadule this fun will be called 

        public clsValidationResult offerfreedSlot(clsAppointment freeSlot, Func<clsWaitingList, bool> decision)
        {
    var result = new clsValidationResult();
     // past or not today
    if (freeSlot.AppointmentDate.Date != DateTime.Today ||
        DateTime.Today + freeSlot.StartTime <= DateTime.Now)
        return result;

    clsDoctor? doctor = _doctors.GetDoctorByID(freeSlot.DoctorID);
    if (doctor == null)
        return result;

    try
    {
        // offer tha freeslot to the fisrt patient until someone accept it 
        while (!doctor.WaitingList.IsEmpty)
        {
            clsWaitingList entry = doctor.WaitingList.Peek();
                    bool accepted =  decision(entry);
                    if (accepted)
            {
                var booking = _bookingService.BookAppointment(entry.PatientID, freeSlot.DoctorID,
                                  freeSlot.AppointmentDate, freeSlot.StartTime, freeSlot.EndTime);
                if (!booking.IsSuccess)
                {
                    result.AddErrors(booking.ValidationResult.Errors);
                    return result;
                }
            }

            result = clsWaitingList.DeleteWaitingListByID(entry.WaitID);
            if (!result.IsValid)
                return result;
            doctor.WaitingList.Dequeue();

            if (accepted)
                return result;
        }
    }
    catch (Exception)
    {
        result = new clsValidationResult();
        result.AddError("Database error. Please try again.");
    }

    return result;
}
#endregion
        }

        



} 
