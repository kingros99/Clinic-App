using DAL;
using System.Data;
using System.Text.RegularExpressions;
using SlotList = DataStructures.LinkedList.LinkedList<BL.clsSlots>;
using WaitingQueue = DataStructures.Queues.LinkedQueue<BL.clsWaitingList>;
namespace BL
{

    public class clsDoctor
    {
        #region Fields

        public static readonly string emailPattern =
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        #endregion


        #region Properties

        public int DoctorID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string SocialID { get; set; }
        public enDoctorSpecialty Specialty { get; set; }
        public TimeSpan startTime {get; set;}
        public TimeSpan endTime {get; set;}
        public  int sessionTime {get; set;}
        internal WaitingQueue WaitingList { get; } = new WaitingQueue();  // ui will not use it  
      
        public enMode mode { get; set; }

        #endregion


        #region Constructors

        public clsDoctor(string name, string email, string phoneNumber, string socialID, enDoctorSpecialty specialty, TimeSpan startTime, TimeSpan endTime, int sessionTime)
        {
            this.DoctorID = -1;
            this.Name = name;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.SocialID = socialID;
            this.Specialty = specialty;
            this.startTime = startTime;
            this.endTime = endTime;
            this.sessionTime = sessionTime;
            this.mode = enMode.New;
        }

        internal clsDoctor(int doctorID, string name, string email, string phoneNumber, string socialID, enDoctorSpecialty specialty, TimeSpan startTime, TimeSpan endTime, int sessionTime)
        {
            this.DoctorID = doctorID;
            this.Name = name;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.SocialID = socialID;
            this.Specialty = specialty;
            this.startTime = startTime;
            this.endTime = endTime;
            this.sessionTime = sessionTime;
            this.mode = enMode.Update;
        }

        #endregion


        #region Validation

        private clsValidationResult ValidateFields()
        {
            var result = new clsValidationResult();

            if (string.IsNullOrWhiteSpace(Name))
                result.AddError("Name is required.");

            if (string.IsNullOrWhiteSpace(PhoneNumber))
                result.AddError("Phone Number is required.");

            if (string.IsNullOrWhiteSpace(SocialID))
                result.AddError("Social ID is required.");

            if (!string.IsNullOrWhiteSpace(Email) && !Regex.IsMatch(Email, emailPattern))
                result.AddError("Email is not valid.");

            if (!Enum.IsDefined(typeof(enDoctorSpecialty), Specialty))
                result.AddError("Invalid doctor specialty.");

            if (endTime <= startTime )
            result.AddError("End Time must be after Start Time.");
             
            if (sessionTime <= 0)
                result.AddError("Session Time must be a positive value.");

            if (sessionTime > (endTime - startTime).TotalMinutes)
                result.AddError("Session Time must be less than the total available time.");  

            return result;
        }

        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            if (DoctorsData.DoesDoctorExistSocialID(SocialID, DoctorID))
            {
                result.AddError("A doctor already exists with this Social ID.");
                return result;
            }

            return result;
        }

        #endregion


        #region Add / Update / Delete

        private clsValidationResult _AddDoctor()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            DoctorID = DoctorsData.AddNewDoctor(Name, Email, PhoneNumber, SocialID, (byte)Specialty, startTime, endTime, sessionTime);

            if (DoctorID == -1)
            {
                result.AddError("Failed to add doctor to database.");
            }
            else
            {
                mode = enMode.Update;
            }

            return result;
        }

        private clsValidationResult _UpdateDoctor()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            if (DoctorID == -1)
            {
                result.AddError("This doctor is not found.");
                return result;
            }

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            bool updated = DoctorsData.UpdateDoctor(DoctorID, Name, Email, PhoneNumber, SocialID, (byte)Specialty, startTime, endTime, sessionTime);

            if (!updated)
            {
                result.AddError("Doctor couldn't be updated. Problem in database.");
            }

            return result;
        }

        public static clsValidationResult DeleteDoctorByID(int id)
        {
            var result = new clsValidationResult();

            if (DoctorsData.DoesDoctorHaveAppointments(id))
                result.AddError("This doctor has appointments linked to them.");

            if (DoctorsData.DoesDoctorHaveWaitingList(id))
                result.AddError("This doctor has waiting list entries linked to them.");

            if (!result.IsValid) return result;

            bool deleted = DoctorsData.DeleteDoctor(id);

            if (!deleted)
                result.AddError("Couldn't delete doctor. Problem with database.");

            return result;
        }

        #endregion


        #region Find & Exists

        public static clsDoctor? GetDoctorByID(int id)
        {
            string name = "";
            string email = "";
            string phoneNumber = "";
            string socialID = "";
            byte specialty = 0;


            if (DoctorsData.GetDoctorInfoByID(id, ref name, ref email, ref phoneNumber, ref socialID, ref specialty))
            {
                return new clsDoctor(id, name, email, phoneNumber, socialID, (enDoctorSpecialty)specialty, TimeSpan.Zero, TimeSpan.Zero, 0);
            }

            return null;
        }

        public static clsDoctor? GetDoctorBySocialID(string socialID)
        {
            int doctorID = -1;
            string name = "";
            string email = "";
            string phoneNumber = "";
            byte specialty = 0;

            if (DoctorsData.GetDoctorInfoBySocialID(socialID, ref doctorID, ref name, ref email, ref phoneNumber, ref specialty))
            {
                return new clsDoctor(doctorID, name, email, phoneNumber, socialID, (enDoctorSpecialty)specialty, TimeSpan.Zero, TimeSpan.Zero, 0);
            }

            return null;
        }
        public static DataTable GetDoctorIDsByName(string name)
        {
        return DoctorsData.GetDoctorIDsByName(name);
      }

        public static DataTable GetDoctorIDsBySpecialty(enDoctorSpecialty specialty)
           {
          return DoctorsData.GetDoctorIDsBySpecialty((byte)specialty);
           }

        public static bool DoesDoctorExistWithID(int id)
        {
            return DoctorsData.DoesDoctorExist(id);
        }

        public static bool DoesDoctorExistWithSocialID(string socialID, int doctorID = -1)
        {
            return DoctorsData.DoesDoctorExistSocialID(socialID, doctorID);
        }

        #endregion

        #region slots 
        public SlotList GenerateSlots (DateTime date)
        {
            var slotsList = new SlotList();
            if (sessionTime <= 0 || endTime <= startTime)
            {
                return slotsList; // Return an empty list if session time is invalid
            }
            TimeSpan session = TimeSpan.FromMinutes(sessionTime);
            for (TimeSpan t= startTime; t + session <= endTime; t += session)
            {
                if (date.Date+t< DateTime.Now)
                {
                    continue; // Skip past slots
                }
                slotsList.InsertAtEnd(new clsSlots { Date = date.Date, StartTime = t, EndTime = t + session });
            }

            return slotsList;
        }

        public static bool IsDoctorBusy(int doctorID, DateTime date, TimeSpan start)
          {
               return AppointmentsData.IsDoctorSlotBooked(doctorID, date, start);
          }
        
        public SlotList GetAvailableSlots(DateTime date)
        {
            var availableSlots = new SlotList();
            var allSlots = GenerateSlots(date);
            for (int i = 0; i < allSlots.Length; i++)
            {
              
                if (!IsDoctorBusy(DoctorID, date, allSlots[i].StartTime))
                {
                  
            
                    availableSlots.InsertAtEnd(allSlots[i]);
                
            }
                   
        }
         return availableSlots;  
        }
        
       #endregion

        #region Getters For View

        public static int GetAllDoctorsCount()
        {
            return DoctorsData.GetDoctorsCount();
        }

        public static DataTable GetAllDoctors()
        {
            return DAL.DoctorsData.GetAllDoctors();
        }

        #endregion


        public clsValidationResult Save()
        {
            switch (this.mode)
            {
                case enMode.New:
                    return _AddDoctor();

                case enMode.Update:
                    return _UpdateDoctor();

                default:
                    var result = new clsValidationResult();
                    result.AddError("Problem with saving internally.");
                    return result;
            }
        }
    }
}

