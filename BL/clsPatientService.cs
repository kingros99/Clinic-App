using DataStructures.Binary_Search_Tree;
using DAL;
using System.Data;
using PatientList = DataStructures.LinkedList.LinkedList<BL.clsPatient>;

namespace BL
{
    public class clsPatientService
    {
        #region Fields

        private BinarySearchTree<clsPatient, int> patients;
        #endregion

        #region constructors
        public clsPatientService()
        {
            patients = new BinarySearchTree<clsPatient, int>(
                (p1, p2) => p1.PatientID.CompareTo(p2.PatientID),  //  add 
                (p, id) => p.PatientID.CompareTo(id));     // for search 

        }


       #endregion
       # region methods

        public void loadOnStartup()
        {
            DataTable dt = PatientsData.GetAllPatients();
            foreach (DataRow row in dt.Rows)
            {
                int patientID = Convert.ToInt32(row["PatientID"]);
                string name = row["Name"].ToString()??" " ;
                string email = row["Email"].ToString()??" ";
                string phoneNumber = row["PhoneNumber"].ToString()??" ";
                string socialID = row["SocialID"].ToString()??" ";

                clsPatient patient = new clsPatient(patientID, name, email, phoneNumber, socialID);
                patient.mode = enMode.Update;
                patients.Insert(patient);
            }

        }


       public clsValidationResult Register (string name, string email, string phoneNumber, string socialID, out int patientID)
        {
            patientID = -1;
            var result = new clsValidationResult();
            clsPatient patient = new clsPatient(name, email, phoneNumber, socialID);
            try
            {
                result = patient.Save();
                if (result.IsValid)
                {
                    patients.Insert(patient);
                    patientID = patient.PatientID;
                }
            }
            catch (Exception)
            {
                result = new clsValidationResult();
                result.AddError("Database error. The patient was not registered.");
            }
            return result;
        }
        public clsPatient GetByIDFromBST(int id)
        {
         var node = patients.SearchForValue(id);
            if (node != null)
                return node.Value;
            else
                return null;
        }
     

        public clsValidationResult Update (int id, string name, string email, string phoneNumber, string socialID)   // instead of take the patient object we take the id and the new values to update it  for data integrity 
        {
          var result = new clsValidationResult();
          clsPatient? patient = GetByIDFromBST(id);
          // check
          if (patient == null)
          {
            result.AddError("this patient is not found");
            return result;
          }
       // save old data first
       
          string oldName = patient.Name;
          string oldEmail = patient.Email;
          string oldPhoneNumber = patient.PhoneNumber;
          string oldSocialID = patient.SocialID;

          // update the patient object with new values
          patient.Name = name;
          patient.Email = email;
          patient.PhoneNumber = phoneNumber;
          patient.SocialID = socialID;

          try
          {
              result = patient.Save();
          }
          catch (Exception)
          {
              result = new clsValidationResult();
              result.AddError("Database error. The patient was not updated.");
          }
         // if the validation failed we will restore the old values
          if (!result.IsValid){
            patient.Name = oldName;
            patient.Email = oldEmail;
            patient.PhoneNumber = oldPhoneNumber;
            patient.SocialID = oldSocialID;
          }
       
          return result;
        
        }
        public clsValidationResult DeleteFromTree(int id)
        {
            var result = new clsValidationResult();
            clsPatient? patient = null;
            try
            {
                patient = clsPatient.GetPatientByID(id);
            }
            catch (Exception)
            {
                result.AddError("Database error. Could not check the patient.");
                return result;
            }
           
            if (patient == null)
            {
                result.AddError("this patient is not found");
                return result;
            }
            try
            {
                result = clsPatient.DeletePatientByID(id);
                if (result.IsValid)
                {
                    patients.Delete(patient.PatientID);   // delete from the tree
                }
            }
            catch (Exception)
            {
                result = new clsValidationResult();
                result.AddError("Database error. The patient was not deleted.");
            }
            return result;
        }
        // search by name
        public PatientList SearchByName(string name)
{
    var found = new PatientList();

    if (string.IsNullOrWhiteSpace(name))
        return found;

    DataTable ids = clsPatient.GetPatientIDsByName(name.Trim());

    foreach (DataRow row in ids.Rows)
    {
        int id = Convert.ToInt32(row["PatientID"]);
        clsPatient? patient = GetByIDFromBST(id);     

        if (patient != null)
            found.InsertAtEnd(patient);
    }

    return found;
}

// search using social id 
public clsPatient? GetBySocialID(string socialID)
{
    if (string.IsNullOrWhiteSpace(socialID))
        return null;

    try
    {
        clsPatient? found = clsPatient.GetPatientBySocialID(socialID.Trim());
        if (found == null)
            return null;

        return GetByIDFromBST(found.PatientID);
    }
    catch (Exception)
    {
        return null;   // database error
    }
}
// for ui to get all patients in the tree
public PatientList GetAll()
{
    return patients.InOrder();
}

           
          
}
# endregion
}


        