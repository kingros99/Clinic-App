using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL
{
    public class WaitingListData
    {
        #region Get WaitingList Info

        public static bool GetWaitingListInfoByID(int waitID, ref int patientID, ref int doctorID,
            ref DateTime createdAt)
        {
            bool isFound = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "SELECT * FROM WaitingList WHERE WaitID = @WaitID");
            command.Parameters.AddWithValue("@WaitID", waitID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    patientID = (int)reader["PatientID"];
                    doctorID = (int)reader["DoctorID"];
                    createdAt = (DateTime)reader["CreatedAt"];
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error retrieving waiting list info by ID ({waitID}).", ex);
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

        public static int AddNewWaitingList(int patientID, int doctorID, DateTime createdAt)
        {
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
INSERT INTO WaitingList (PatientID, DoctorID, CreatedAt)
VALUES (@PatientID, @DoctorID, @CreatedAt);
SELECT SCOPE_IDENTITY();");

            int newWaitID = -1;
            command.Parameters.AddWithValue("@PatientID", patientID);
            command.Parameters.AddWithValue("@DoctorID", doctorID);
            command.Parameters.AddWithValue("@CreatedAt", createdAt);

            try
            {
                connection.Open();
                newWaitID = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error adding new waiting list entry for PatientID ({patientID}) and DoctorID ({doctorID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return newWaitID;
        }

        #endregion

        #region Update

        public static bool UpdateWaitingList(int waitID, int patientID, int doctorID, DateTime createdAt)
        {
            bool isUpdated = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(@"
UPDATE WaitingList SET
    PatientID = @PatientID,
    DoctorID = @DoctorID,
    CreatedAt = @CreatedAt
WHERE WaitID = @WaitID;");

            command.Parameters.AddWithValue("@WaitID", waitID);
            command.Parameters.AddWithValue("@PatientID", patientID);
            command.Parameters.AddWithValue("@DoctorID", doctorID);
            command.Parameters.AddWithValue("@CreatedAt", createdAt);

            try
            {
                connection.Open();
                isUpdated = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating waiting list ID ({waitID}).", ex);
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

        public static bool DeleteWaitingList(int waitID)
        {
            bool isDeleted = false;
            var (connection, command) = clsDataAcessSettings.CreateCommand(
                "DELETE FROM WaitingList WHERE WaitID = @WaitID");
            command.Parameters.AddWithValue("@WaitID", waitID);

            try
            {
                connection.Open();
                isDeleted = command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting waiting list ID ({waitID}).", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isDeleted;
        }

        #endregion

        #region Get All WaitingList

        public static int GetWaitingListCount()
        {
            int count = -1;
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT COUNT(*) FROM WaitingList");

            try
            {
                connection.Open();
                count = (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving waiting list count.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return count;
        }

        public static DataTable GetAllWaitingList()
        {
            DataTable dtWaitingList = new DataTable();
            // i added ORDER BY CreatedAt, WaitID to ensure the waiting list is retrieved in the order of creation and then by ID for consistency
            var (connection, command) = clsDataAcessSettings.CreateCommand("SELECT * FROM WaitingList ORDER BY CreatedAt ,WaitID");

            try
            {
                connection.Open();
                var data = command.ExecuteReader();
                if (data.HasRows) { dtWaitingList.Load(data); }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error retrieving all waiting list entries.", ex);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dtWaitingList;
        }

        #endregion
    
}
}
