using DAL;
using System;
using System.Data;
using System.Text.RegularExpressions;

namespace BL
{
    public class clsPatient
    {
        #region Fields

        public static readonly string emailPattern =
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        #endregion


        #region Properties

        public int PatientID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string SocialID { get; set; }
        public enMode mode { get; set; }

        #endregion


        #region Constructors

        public clsPatient(string name, string email, string phoneNumber, string socialID)
        {
            this.PatientID = -1;
            this.Name = name;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.SocialID = socialID;
            this.mode = enMode.New;
        }

        private clsPatient(int patientID, string name, string email, string phoneNumber, string socialID)
        {
            this.PatientID = patientID;
            this.Name = name;
            this.Email = email;
            this.PhoneNumber = phoneNumber;
            this.SocialID = socialID;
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

            return result;
        }

        private clsValidationResult ValidateBusiness()
        {
            var result = new clsValidationResult();

            if (PatientsData.DoesPatientExistSocialID(SocialID, PatientID))
            {
                result.AddError("A patient already exists with this Social ID.");
                return result;
            }

            return result;
        }

        #endregion


        #region Add / Update / Delete

        private clsValidationResult _AddPatient()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            PatientID = PatientsData.AddNewPatient(Name, Email, PhoneNumber, SocialID);

            if (PatientID == -1)
            {
                result.AddError("Failed to add patient to database.");
            }
            else
            {
                mode = enMode.Update;
            }

            return result;
        }

        private clsValidationResult _UpdatePatient()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            if (PatientID == -1)
            {
                result.AddError("This patient is not found.");
                return result;
            }

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            bool updated = PatientsData.UpdatePatient(PatientID, Name, Email, PhoneNumber, SocialID);

            if (!updated)
            {
                result.AddError("Patient couldn't be updated. Problem in database.");
            }

            return result;
        }

        public static clsValidationResult DeletePatientByID(int id)
        {
            var result = new clsValidationResult();

            if (PatientsData.DoesPatientHaveAppointments(id))
                result.AddError("This patient has appointments linked to them.");

            if (PatientsData.DoesPatientHaveWaitingList(id))
                result.AddError("This patient has waiting list entries linked to them.");

            if (!result.IsValid) return result;

            bool deleted = PatientsData.DeletePatient(id);

            if (!deleted)
                result.AddError("Couldn't delete patient. Problem with database.");

            return result;
        }

        #endregion


        #region Find & Exists

        public static clsPatient? GetPatientByID(int id)
        {
            string name = "";
            string email = "";
            string phoneNumber = "";
            string socialID = "";

            if (PatientsData.GetPatientInfoByID(id, ref name, ref email, ref phoneNumber, ref socialID))
            {
                return new clsPatient(id, name, email, phoneNumber, socialID);
            }

            return null;
        }

        public static clsPatient? GetPatientBySocialID(string socialID)
        {
            int patientID = -1;
            string name = "";
            string email = "";
            string phoneNumber = "";

            if (PatientsData.GetPatientInfoBySocialID(socialID, ref patientID, ref name, ref email, ref phoneNumber))
            {
                return new clsPatient(patientID, name, email, phoneNumber, socialID);
            }

            return null;
        }

        public static bool DoesPatientExistWithID(int id)
        {
            return PatientsData.DoesPatientExist(id);
        }

        public static bool DoesPatientExistWithSocialID(string socialID, int patientID = -1)
        {
            return PatientsData.DoesPatientExistSocialID(socialID, patientID);
        }

        #endregion


        #region Getters For View

        public static int GetAllPatientsCount()
        {
            return PatientsData.GetPatientsCount();
        }

        public static DataTable GetAllPatients()
        {
            return PatientsData.GetAllPatients();
        }

        #endregion


        public clsValidationResult Save()
        {
            switch (this.mode)
            {
                case enMode.New:
                    return _AddPatient();

                case enMode.Update:
                    return _UpdatePatient();

                default:
                    var result = new clsValidationResult();
                    result.AddError("Problem with saving internally.");
                    return result;
            }
        }
    }
}