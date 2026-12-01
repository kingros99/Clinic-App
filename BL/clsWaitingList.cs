using DAL;
using System;
using System.Data;

namespace BL
{
    public class clsWaitingList
    {
        #region Properties

        public int WaitID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime RequestedDate { get; set; }
        public TimeSpan RequestedStartTime { get; set; }
        public TimeSpan RequestedEndTime { get; set; }
        public DateTime CreatedAt { get; set; }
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

        public clsWaitingList(int patientID, int doctorID, DateTime requestedDate,
            TimeSpan requestedStartTime, TimeSpan requestedEndTime, DateTime createdAt)
        {
            this.WaitID = -1;
            this.PatientID = patientID;
            this.DoctorID = doctorID;
            this.RequestedDate = requestedDate.Date;
            this.RequestedStartTime = requestedStartTime;
            this.RequestedEndTime = requestedEndTime;
            this.CreatedAt = createdAt;
            this.mode = enMode.New;
        }

        private clsWaitingList(int waitID, int patientID, int doctorID, DateTime requestedDate,
            TimeSpan requestedStartTime, TimeSpan requestedEndTime, DateTime createdAt)
        {
            this.WaitID = waitID;
            this.PatientID = patientID;
            this.DoctorID = doctorID;
            this.RequestedDate = requestedDate.Date;
            this.RequestedStartTime = requestedStartTime;
            this.RequestedEndTime = requestedEndTime;
            this.CreatedAt = createdAt;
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

            if (RequestedDate == DateTime.MinValue)
                result.AddError("Requested Date is required.");

            if (RequestedEndTime <= RequestedStartTime)
                result.AddError("Requested End Time must be after Requested Start Time.");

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

        private clsValidationResult _AddWaitingList()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            WaitID = WaitingListData.AddNewWaitingList(
                PatientID, DoctorID, RequestedDate, RequestedStartTime, RequestedEndTime, CreatedAt);

            if (WaitID == -1)
            {
                result.AddError("Failed to add waiting list entry to database.");
            }
            else
            {
                mode = enMode.Update;
            }

            return result;
        }

        private clsValidationResult _UpdateWaitingList()
        {
            var result = ValidateFields();
            if (!result.IsValid) return result;

            if (WaitID == -1)
            {
                result.AddError("This waiting list entry is not found.");
                return result;
            }

            result = ValidateBusiness();
            if (!result.IsValid) return result;

            bool updated = WaitingListData.UpdateWaitingList(
                WaitID, PatientID, DoctorID, RequestedDate, RequestedStartTime, RequestedEndTime, CreatedAt);

            if (!updated)
            {
                result.AddError("Waiting list entry couldn't be updated. Problem in database.");
            }

            return result;
        }

        public static clsValidationResult DeleteWaitingListByID(int id)
        {
            var result = new clsValidationResult();

            bool deleted = WaitingListData.DeleteWaitingList(id);

            if (!deleted)
                result.AddError("Couldn't delete waiting list entry. Problem with database.");

            return result;
        }

        #endregion


        #region Find

        public static clsWaitingList? GetWaitingListByID(int id)
        {
            int patientID = -1;
            int doctorID = -1;
            DateTime requestedDate = DateTime.MinValue;
            TimeSpan requestedStartTime = TimeSpan.Zero;
            TimeSpan requestedEndTime = TimeSpan.Zero;
            DateTime createdAt = DateTime.MinValue;

            if (WaitingListData.GetWaitingListInfoByID(
                id, ref patientID, ref doctorID, ref requestedDate, ref requestedStartTime, ref requestedEndTime, ref createdAt))
            {
                return new clsWaitingList(
                    id, patientID, doctorID, requestedDate, requestedStartTime, requestedEndTime, createdAt);
            }

            return null;
        }

        #endregion


        #region Getters For View

        public static int GetAllWaitingListCount()
        {
            return WaitingListData.GetWaitingListCount();
        }

        public static DataTable GetAllWaitingList()
        {
            return WaitingListData.GetAllWaitingList();
        }

        #endregion


        public clsValidationResult Save()
        {
            switch (this.mode)
            {
                case enMode.New:
                    return _AddWaitingList();

                case enMode.Update:
                    return _UpdateWaitingList();

                default:
                    var result = new clsValidationResult();
                    result.AddError("Problem with saving internally.");
                    return result;
            }
        }
    }
}