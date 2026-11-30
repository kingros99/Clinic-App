using System;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public static class clsDataAcessSettings
    {
        public static string connectionString = "Server=.;Database=CLINIC;User Id=sa;Password=sa123456;TrustServerCertificate=True";

        #region Helpers 
        public static (SqlConnection connection, SqlCommand command) CreateCommand(string query)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(query, connection);

            return (connection, command);
        }
        #endregion

    }
}
