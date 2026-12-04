using DAL;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DAL
{
    public class DoctorsData
    {
        #region Get Doctor Info

        public static bool GetDoctorInfoByID(int doctorID, ref string name, ref string email,
            ref string phoneNumber, ref string socialID, ref byte specialty)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Doctors WHERE DoctorID = @DoctorID");
            command.Parameters.AddWithValue("@DoctorID", doctorID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    name = (string)reader["Name"];
                    email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];
                    phoneNumber = (string)reader["PhoneNumber"];
                    socialID = (string)reader["SocialID"];
                    specialty = Convert.ToByte(reader["Specialty"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving doctor info by ID ({doctorID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetDoctorInfoBySocialID(string socialID, ref int doctorID, ref string name,
            ref string email, ref string phoneNumber, ref byte specialty)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Doctors WHERE SocialID = @SocialID");
            command.Parameters.AddWithValue("@SocialID", socialID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    doctorID = (int)reader["DoctorID"];
                    name = (string)reader["Name"];
                    email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];
                    phoneNumber = (string)reader["PhoneNumber"];
                    specialty = Convert.ToByte(reader["Specialty"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving doctor info by SocialID ({socialID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetDoctorSchedule(int doctorID, ref TimeSpan startTime,
    ref TimeSpan endTime, ref int sessionTime)
{
    bool isFound = false;
    var (connection, command) = clsDataAcessSettings.CreateCommand(
        "SELECT StartTime, EndTime, SessionTime FROM Doctors WHERE DoctorID = @DoctorID");
    command.Parameters.AddWithValue("@DoctorID", doctorID);

    try
    {
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();

        if (reader.Read())
        {
            isFound = true;
            startTime = (TimeSpan)reader["StartTime"];
            endTime = (TimeSpan)reader["EndTime"];
            sessionTime = Convert.ToInt32(reader["SessionTime"]);
        }
    }
    catch (Exception ex)
    {
        Logger.LogError($"Error retrieving schedule for doctor ID ({doctorID}).", ex);
        throw;
    }
    finally
    {
        connection.Close();
    }

    return isFound;
}

        #endregion

        #region Add

        public static int AddNewDoctor(string name, string email, string phoneNumber, string socialID, byte specialty,TimeSpan startTime, TimeSpan endTime,int sessionTime  )
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
INSERT INTO Doctors (Name, Email, PhoneNumber, SocialID, Specialty,StartTime, EndTime, sessionTime )
VALUES (@Name, @Email, @PhoneNumber, @SocialID, @Specialty, @StartTime, @EndTime ,@SessionTime);
SELECT SCOPE_IDENTITY();");

            int newDoctorID = -1;
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? DBNull.Value : email);
            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
            command.Parameters.AddWithValue("@SocialID", socialID);
            command.Parameters.AddWithValue("@Specialty", specialty);
            command.Parameters.AddWithValue("@StartTime", startTime);
            command.Parameters.AddWithValue("@EndTime", endTime);
            command.Parameters.AddWithValue("@SessionTime", sessionTime);

            try
            {
                connection.Open();
                newDoctorID = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new doctor with SocialID ({socialID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return newDoctorID;
        }

        #endregion

        #region Update

        public static bool UpdateDoctor(int doctorID, string name, string email, string phoneNumber,
            string socialID, byte specialty,TimeSpan startTime, TimeSpan endTime, int sessionTime)
        {
            bool isUpdated = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
UPDATE Doctors SET
    Name = @Name,
    Email = @Email,
    PhoneNumber = @PhoneNumber,
    SocialID = @SocialID,
    Specialty = @Specialty,
    StartTime = @StartTime,
    EndTime = @EndTime,
    SessionTime = @SessionTime
WHERE DoctorID = @DoctorID;");

            command.Parameters.AddWithValue("@DoctorID", doctorID);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? DBNull.Value : email);
            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
            command.Parameters.AddWithValue("@SocialID", socialID);
            command.Parameters.AddWithValue("@Specialty", specialty);
            command.Parameters.AddWithValue("@StartTime", startTime);
            command.Parameters.AddWithValue("@EndTime", endTime);
            command.Parameters.AddWithValue("@SessionTime", sessionTime);

            try
            {
                connection.Open();
                isUpdated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating doctor ID ({doctorID}).", ex);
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

        public static bool DeleteDoctor(int doctorID)
          {
            bool isDeleted = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "DELETE FROM Doctors WHERE DoctorID = @DoctorID");
            command.Parameters.AddWithValue("@DoctorID", doctorID);

            try
            {
                connection.Open();
                isDeleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting doctor ID ({doctorID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
         }

        #endregion

        #region Get All Doctors

        public static int GetDoctorsCount()
        {
            int count = -1;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT COUNT(*) FROM Doctors");

            try
            {
                connection.Open();
                count = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving doctors count.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return count;
        }

        public static DataTable GetAllDoctors()
        {
            DataTable dtDoctors = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT * FROM Doctors");

            try
            {
                connection.Open();
                var data = command.ExecuteReader();
                if (data.HasRows) { dtDoctors.Load(data); }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all doctors.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dtDoctors;
        }

        public static DataTable GetDoctorIDsBySpecialty(byte specialty)
    {
    DataTable dt = new DataTable();
    var (connection, command) = clsDataAcessSettings.CreateCommand(
        "SELECT DoctorID FROM Doctors WHERE Specialty = @Specialty");
    command.Parameters.AddWithValue("@Specialty", specialty);

    try
    {
        connection.Open();
        var data = command.ExecuteReader();
        if (data.HasRows) { dt.Load(data); }
    }
    catch (Exception ex)
    {
        Logger.LogError($"Error retrieving doctor IDs for specialty ({specialty}).", ex);
        throw;
    }
    finally
    {
        connection.Close();
    }

    return dt;
     }

     // same idea for get doctor by name to be used in search by name in the view

     public static DataTable GetDoctorIDsByName(string name)
{
    DataTable dt = new DataTable();
    var (connection, command) = clsDataAcessSettings.CreateCommand(
        "SELECT DoctorID FROM Doctors WHERE Name LIKE @Name");
    command.Parameters.AddWithValue("@Name", "%" + name + "%");

    try
    {
        connection.Open();
        var data = command.ExecuteReader();
        if (data.HasRows) { dt.Load(data); }
    }
    catch (Exception ex)
    {
        Logger.LogError($"Error searching doctors by name ({name}).", ex);
        throw;
    }
    finally
    {
        connection.Close();
    }

    return dt;
}

        #endregion

        #region Validations


        public static bool DoesDoctorExist(int doctorID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM Doctors WHERE DoctorID = @DoctorID");
            command.Parameters.AddWithValue("@DoctorID", doctorID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking doctor existence ({doctorID}).", ex); throw; }
            finally { connection.Close(); }
        }

        public static bool DoesDoctorExistSocialID(string socialID, int excludeDoctorID = -1)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM Doctors WHERE SocialID = @SocialID AND DoctorID <> @ExcludeID");
            command.Parameters.AddWithValue("@SocialID", socialID);
            command.Parameters.AddWithValue("@ExcludeID", excludeDoctorID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking doctor SocialID ({socialID}).", ex); throw; }
            finally { connection.Close(); }
        }

        public static bool DoesDoctorHaveAppointments(int doctorID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM Appointments WHERE DoctorID = @DoctorID");
            command.Parameters.AddWithValue("@DoctorID", doctorID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking doctor appointments ({doctorID}).", ex); throw; }
            finally { connection.Close(); }
        }

        public static bool DoesDoctorHaveWaitingList(int doctorID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM WaitingList WHERE DoctorID = @DoctorID");
            command.Parameters.AddWithValue("@DoctorID", doctorID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking doctor waiting list ({doctorID}).", ex); throw; }
            finally { connection.Close(); }
        }


        #endregion

    }
}