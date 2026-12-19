using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL
{
    public class AppointmentsData
    {
        #region Get Appointment Info

        public static bool GetAppointmentInfoByID(int appointmentID, ref int patientID, ref int doctorID,
            ref DateTime appointmentDate, ref TimeSpan startTime, ref TimeSpan endTime, ref byte status)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Appointments WHERE AppointmentID = @AppointmentID");
            command.Parameters.AddWithValue("@AppointmentID", appointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    patientID = (int)reader["PatientID"];
                    doctorID = (int)reader["DoctorID"];
                    appointmentDate = (DateTime)reader["AppointmentDate"];
                    startTime = (TimeSpan)reader["StartTime"];
                    endTime = (TimeSpan)reader["EndTime"];
                    status = Convert.ToByte(reader["Status"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving appointment info by ID ({appointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


      // for lazy load 
        public static DataTable GetAppointmentsByPatientID(int patientID)
          {
                 DataTable dtAppointments = new DataTable();
                 var (connection, command) = clsDataAcessSettings.CreateCommand(
                   "SELECT * FROM Appointments WHERE PatientID = @PatientID ORDER BY AppointmentDate, StartTime");
                   command.Parameters.AddWithValue("@PatientID", patientID);

                  try
                  {
                  connection.Open();
                 var data = command.ExecuteReader();
                 if (data.HasRows) { dtAppointments.Load(data); }
              }
                   catch (Exception ex)
                {
                     Logger.LogError($"Error retrieving appointments of patient ({patientID}).", ex);
                    throw;
                  }
                  finally
                   {
                        connection.Close();
                      }

                     return dtAppointments;
            }

        #endregion 
        
        #region filters 
public static DataTable GetAppointmentsBYDate (DateTime date)
        {
            DataTable dt= new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand(
        "SELECT * FROM Appointments WHERE AppointmentDate = @Date");
            command.Parameters.AddWithValue("@Date", date.Date);

            try
            {
                connection.Open();
                var reader = command.ExecuteReader();
                if (reader.HasRows) dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving appointments by date.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAppointmentsByDoctorID(int doctorID)
        {
            DataTable dt = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Appointments WHERE DoctorID = @DoctorID");
            command.Parameters.AddWithValue("@DoctorID", doctorID);

            try
            {
                connection.Open();
                var reader = command.ExecuteReader();
                if (reader.HasRows) dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving appointments by doctor.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAppointmentsByStatus(byte status)
        {
            DataTable dt = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Appointments WHERE Status = @Status");
            command.Parameters.AddWithValue("@Status", status);

            try
            {
                connection.Open();
                var reader = command.ExecuteReader();
                if (reader.HasRows) dt.Load(reader);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving appointments by status.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }




        #endregion

        #region Add

        public static int AddNewAppointment(int patientID, int doctorID, DateTime appointmentDate,
            TimeSpan startTime, TimeSpan endTime, byte status)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, StartTime, EndTime, Status)
VALUES (@PatientID, @DoctorID, @AppointmentDate, @StartTime, @EndTime, @Status);
SELECT SCOPE_IDENTITY();");

            int newAppointmentID = -1;
            command.Parameters.AddWithValue("@PatientID", patientID);
            command.Parameters.AddWithValue("@DoctorID", doctorID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
            command.Parameters.AddWithValue("@StartTime", startTime);
            command.Parameters.AddWithValue("@EndTime", endTime);
            command.Parameters.AddWithValue("@Status", status);

            try
            {
                connection.Open();
                newAppointmentID = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new appointment for PatientID ({patientID}) and DoctorID ({doctorID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return newAppointmentID;
        }

        #endregion

        #region Update

        public static bool UpdateAppointment(int appointmentID, int patientID, int doctorID,
            DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, byte status)
        {
            bool isUpdated = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
UPDATE Appointments SET
    PatientID = @PatientID,
    DoctorID = @DoctorID,
    AppointmentDate = @AppointmentDate,
    StartTime = @StartTime,
    EndTime = @EndTime,
    Status = @Status
WHERE AppointmentID = @AppointmentID;");

            command.Parameters.AddWithValue("@AppointmentID", appointmentID);
            command.Parameters.AddWithValue("@PatientID", patientID);
            command.Parameters.AddWithValue("@DoctorID", doctorID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate.Date);
            command.Parameters.AddWithValue("@StartTime", startTime);
            command.Parameters.AddWithValue("@EndTime", endTime);
            command.Parameters.AddWithValue("@Status", status);

            try
            {
                connection.Open();
                isUpdated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating appointment ID ({appointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isUpdated;
        }

        #endregion

        #region Delete

        public static bool DeleteAppointment(int appointmentID)
        {
            bool isDeleted = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID");
            command.Parameters.AddWithValue("@AppointmentID", appointmentID);

            try
            {
                connection.Open();
                isDeleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting appointment ID ({appointmentID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
        }

        #endregion

        #region Get All Appointments

        public static int GetAppointmentsCount()
        {
            int count = -1;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT COUNT(*) FROM Appointments");

            try
            {
                connection.Open();
                count = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving appointments count.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return count;
        }

        public static DataTable GetAllAppointments()
        {
            DataTable dtAppointments = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT * FROM Appointments");

            try
            {
                connection.Open();
                var data = command.ExecuteReader();
                if (data.HasRows) { dtAppointments.Load(data); }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all appointments.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dtAppointments;
        }

        public static bool IsDoctorSlotBooked(int doctorID, DateTime date, TimeSpan startTime)
       {
    var (connection, command) = clsDataAcessSettings.CreateCommand(@"
      SELECT 1 FROM Appointments
     WHERE DoctorID = @DoctorID
     AND AppointmentDate = @Date
    AND StartTime = @StartTime
    AND Status IN (0, 1)");

    command.Parameters.AddWithValue("@DoctorID", doctorID);
    command.Parameters.AddWithValue("@Date", date.Date);
    command.Parameters.AddWithValue("@StartTime", startTime);

    try { connection.Open(); return command.ExecuteScalar() != null; }
    catch (Exception ex) { Logger.LogError($"Error checking doctor slot ({doctorID}).", ex); throw; }
    finally { connection.Close(); }
  }

        #endregion
    }
}

