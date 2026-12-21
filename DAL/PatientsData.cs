using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class PatientsData
    {

        #region Get Patient Info

        public static bool GetPatientInfoByID(int patientID, ref string name, ref string email,
            ref string phoneNumber, ref string socialID)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Patients WHERE PatientID = @PatientID");
            command.Parameters.AddWithValue("@PatientID", patientID);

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
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving patient info by ID ({patientID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetPatientInfoBySocialID(string socialID, ref int patientID, ref string name,
            ref string email, ref string phoneNumber)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM Patients WHERE SocialID = @SocialID");
            command.Parameters.AddWithValue("@SocialID", socialID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    patientID = (int)reader["PatientID"];
                    name = (string)reader["Name"];
                    email = reader["Email"] == DBNull.Value ? "" : (string)reader["Email"];
                    phoneNumber = (string)reader["PhoneNumber"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving patient info by SocialID ({socialID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        // i will add a method if we need to search by name instead of linear search in the tree we can use this method to get the ids of the patients with this name and then get them from the tree by id
        public static DataTable GetPatientIDsByName(string name)
        {
            DataTable dt = new DataTable(); 
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT PatientID FROM Patients WHERE Name LIKE @Name");
            command.Parameters.AddWithValue("@Name", "%" + name + "%");

            try
            {
                connection.Open();
                var data = command.ExecuteReader();
                if (data.HasRows)
                {
                    dt.Load(data);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error searching patients by name ({name}).", ex);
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

        public static int AddNewPatient(string name, string email, string phoneNumber, string socialID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
INSERT INTO Patients (Name, Email, PhoneNumber, SocialID)
VALUES (@Name, @Email, @PhoneNumber, @SocialID);
SELECT SCOPE_IDENTITY();");

            int newPatientID = -1;
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? DBNull.Value : email);
            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
            command.Parameters.AddWithValue("@SocialID", socialID);

            try
            {
                connection.Open();
                newPatientID = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new patient with SocialID ({socialID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return newPatientID;
        }

        #endregion

        #region Update

        public static bool UpdatePatient(int patientID, string name, string email, string phoneNumber, string socialID)
        {
            bool isUpdated = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
UPDATE Patients SET
    Name = @Name,
    Email = @Email,
    PhoneNumber = @PhoneNumber,
    SocialID = @SocialID
WHERE PatientID = @PatientID;");

            command.Parameters.AddWithValue("@PatientID", patientID);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? DBNull.Value : email);
            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
            command.Parameters.AddWithValue("@SocialID", socialID);

            try
            {
                connection.Open();
                isUpdated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating patient ID ({patientID}).", ex);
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

        public static bool DeletePatient(int patientID)
        {
            bool isDeleted = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "DELETE FROM Patients WHERE PatientID = @PatientID");
            command.Parameters.AddWithValue("@PatientID", patientID);

            try
            {
                connection.Open();
                isDeleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting patient ID ({patientID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
        }

        #endregion

        #region Get All Patients

        public static int GetPatientsCount()
        {
            int count = -1;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT COUNT(*) FROM Patients");

            try
            {
                connection.Open();
                count = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving patients count.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return count;
        }

        public static DataTable GetAllPatients()
        {
            DataTable dtPatients = new DataTable();
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT * FROM Patients");

            try
            {
                connection.Open();
                var data = command.ExecuteReader();
                if (data.HasRows) { dtPatients.Load(data); }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all patients.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dtPatients;
        }

        #endregion

        #region Validations
        public static bool DoesPatientExist(int patientID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM Patients WHERE PatientID = @PatientID");
            command.Parameters.AddWithValue("@PatientID", patientID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking patient existence ({patientID}).", ex); throw; }
            finally { connection.Close(); }
        }

        public static bool DoesPatientExistSocialID(string socialID, int excludePatientID = -1)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM Patients WHERE SocialID = @SocialID AND PatientID <> @ExcludeID");
            command.Parameters.AddWithValue("@SocialID", socialID);
            command.Parameters.AddWithValue("@ExcludeID", excludePatientID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking patient SocialID ({socialID}).", ex); throw; }
            finally { connection.Close(); }
        }

        public static bool DoesPatientHaveAppointments(int patientID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM Appointments WHERE PatientID = @PatientID");
            command.Parameters.AddWithValue("@PatientID", patientID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking patient appointments ({patientID}).", ex); throw; }
            finally { connection.Close(); }
        }

        public static bool DoesPatientHaveWaitingList(int patientID)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT 1 FROM WaitingList WHERE PatientID = @PatientID");
            command.Parameters.AddWithValue("@PatientID", patientID);

            try { connection.Open(); return command.ExecuteScalar() != null; }
            catch (Exception ex) { Logger.LogError($"Error checking patient waiting list ({patientID}).", ex); throw; }
            finally { connection.Close(); }
        }
        #endregion



    }
}

