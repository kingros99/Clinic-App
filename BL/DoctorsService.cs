using DAL;
using DataStructures.Binary_Search_Tree;
using System.Data;
using DoctorList = DataStructures.LinkedList.LinkedList<BL.clsDoctor>;
using SlotList = DataStructures.LinkedList.LinkedList<BL.clsSlots>;
using DoctorSlotList = DataStructures.LinkedList.LinkedList<BL.DoctorSlot>;
namespace BL

{
    // to connect doctor with his available slots  it will be used in the search for available slots for a specific doctor
    public class DoctorSlot
    {
        public clsDoctor Doctor { get; set; }
        public clsSlots Slot { get; set; }

        public DoctorSlot(clsDoctor doctor, clsSlots slot)
        {
            Doctor = doctor;
            Slot = slot;
        }
    }

    public class DoctorsService
    {
       private BinarySearchTree<clsDoctor, int> _doctorsTree;

        public DoctorsService()
        {
            _doctorsTree = new BinarySearchTree<clsDoctor, int>(
                (doc1, doc2) => doc1.DoctorID.CompareTo(doc2.DoctorID),
                (doc, id) => doc.DoctorID.CompareTo(id));
        }
    #region load doctors on startup
        public void LoadDoctors()
        {
            DataTable dt = DoctorsData.GetAllDoctors();
            foreach (DataRow row in dt.Rows)
            {
                int doctorID = Convert.ToInt32(row["DoctorID"]);
                string name = row["Name"].ToString()??" ";
                string email = row["Email"].ToString()??" ";
                string phoneNumber = row["PhoneNumber"].ToString()??" ";
                string socialID = row["SocialID"].ToString()??" ";
                enDoctorSpecialty specialty = (enDoctorSpecialty)Convert.ToInt32(row["Specialty"]);
                TimeSpan startTime = TimeSpan.Parse(row["StartTime"].ToString()??" ");
                TimeSpan endTime = TimeSpan.Parse(row["EndTime"].ToString()??" ");
                int sessionTime = Convert.ToInt32(row["SessionTime"]);

                clsDoctor doctor = new clsDoctor(doctorID, name, email, phoneNumber, socialID, specialty, startTime, endTime, sessionTime);
                _doctorsTree.Insert(doctor);
            }
        }
    # endregion
    # region register doctor
        public clsValidationResult RegisterDoctor(string name, string email, string phoneNumber, string socialID, enDoctorSpecialty specialty, TimeSpan startTime, TimeSpan endTime, int sessionTime)
        {  // we can add try catch to handle exceptions in case of database errors
            var result = new clsValidationResult();
            clsDoctor doctor = new clsDoctor(name, email, phoneNumber, socialID, specialty, startTime, endTime, sessionTime);
            try
            {
                result = doctor.Save();
                if (result.IsValid)
                {
                    _doctorsTree.Insert(doctor);
                }
            }
            catch (Exception)
            {
                result = new clsValidationResult();
                result.AddError("Database error. The doctor was not registered.");
            }
            return result;
        }

       
        public static Array GetSpecialties()
        {
            return Enum.GetValues(typeof(enDoctorSpecialty));
        }
       #endregion
        # region search by id, specialty, name
        public clsDoctor? GetDoctorByID(int id)
        {
            var node = _doctorsTree.SearchForValue(id);
            if (node != null)
                return node.Value;
            else
                return null;
        }

        // this is the flow that i used it get ids with specialty then get the doctor by id from tree and add it to the list to return it

       public DoctorList GetBySpecialty(enDoctorSpecialty specialty)
{
    var list = new DoctorList();

    DataTable ids = clsDoctor.GetDoctorIDsBySpecialty(specialty);

    foreach (DataRow row in ids.Rows)
    {
        int id = Convert.ToInt32(row["DoctorID"]);
        clsDoctor? doctor = GetDoctorByID(id);      

        if (doctor != null)
            list.InsertAtEnd(doctor);
    }

    return list;
}
    // for search by name 
    public DoctorList SearchByName(string name)
{
    var found = new DoctorList();

    if (string.IsNullOrWhiteSpace(name))
        return found;

    DataTable ids = clsDoctor.GetDoctorIDsByName(name.Trim());

    foreach (DataRow row in ids.Rows)
    {
        int id = Convert.ToInt32(row["DoctorID"]);
        clsDoctor? doctor = GetDoctorByID(id);     

        if (doctor != null)
            found.InsertAtEnd(doctor);
    }

    return found;
}
# endregion

# region update 
 public clsValidationResult UpdateDoctor(int id, string name, string email, string phoneNumber, string socialID, enDoctorSpecialty specialty)
        {
            var result = new clsValidationResult();
            clsDoctor? doctor = GetDoctorByID(id);
            if (doctor == null)
            {
                result.AddError("Doctor not found.");
                return result;
            }

            // Store old values 
            string oldName = doctor.Name;
            string oldEmail = doctor.Email;
            string oldPhoneNumber = doctor.PhoneNumber;
            string oldSocialID = doctor.SocialID;
            enDoctorSpecialty oldSpecialty = doctor.Specialty;
           
            // Update the doctor's properties
            doctor.Name = name;
            doctor.Email = email;
            doctor.PhoneNumber = phoneNumber;
            doctor.SocialID = socialID;
            doctor.Specialty = specialty;

            try
            {
                result = doctor.Save();
            }
            catch (Exception)
            {
                result = new clsValidationResult();
                result.AddError("Database error. The doctor was not updated.");
            }

            // restore the old values if saving failed
            if (!result.IsValid)
            {
                doctor.Name = oldName;
                doctor.Email = oldEmail;
                doctor.PhoneNumber = oldPhoneNumber;
                doctor.SocialID = oldSocialID;
                doctor.Specialty = oldSpecialty;
            }

            return result;
        }
        # endregion
      # region getall
        public DoctorList GetAllDoctors()
        {
            return _doctorsTree.InOrder();
        }
        #endregion

# region delete
        public clsValidationResult DeleteDoctor(int id)
        {
            var result = new clsValidationResult();
            clsDoctor? doctor = GetDoctorByID(id);
            if (doctor == null)
            {
                result.AddError("Doctor not found.");
                return result;
            }

            try
            {
                result = clsDoctor.DeleteDoctorByID(id);
                if (result.IsValid)
                {
                    _doctorsTree.Delete(id);   // delete from the tree
                }
            }
            catch (Exception)
            {
                result = new clsValidationResult();
                result.AddError("Database error. The doctor was not deleted.");
            }

            return result;
        }
        #endregion
   # region get available slots for a specific doctor
        public SlotList GetAvailableSlotsForDoctor(int doctorID, DateTime date)
        {
            clsDoctor? doctor = GetDoctorByID(doctorID);
            if (doctor == null)
                return new SlotList();
            try
            {
                return doctor.GetAvailableSlots(date);
            }
            catch (Exception)
            {
                // Handle any exceptions that may occur while retrieving available slots
                return new SlotList();
            }
           
        }
        #endregion

        
    }

}
