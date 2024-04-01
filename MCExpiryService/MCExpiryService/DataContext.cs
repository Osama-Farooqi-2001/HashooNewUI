using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCExpiryService
{
    public class DataContext
    {
        // Get the connection string by name
        string connectionString = ConfigurationManager.ConnectionStrings["AppConnectionString"].ConnectionString;

        public DataTable GetMasterCatalgueEmail()
        {
            DataTable dataTable = new DataTable();

            // Create connection and command objects
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SP_EMAIL_ESCALATION_MASTER_CATALOGUE_EMAIL", connection))
            {
                // Specify command type as stored procedure
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 0;

                try
                {
                    // Open connection
                    connection.Open();

                    // Execute the command and fill the DataTable
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (SqlException ex)
                {
                    // Handle exceptions
                    Console.WriteLine("An error occurred: " + ex.Message);

                    Logging.Log(ex.Message + " -InnerException " + ex.InnerException, "Error");

                }
                finally
                {
                    // Close connection in finally block to ensure it gets closed even if an exception occurs
                    if (connection != null)
                    {
                        connection.Close();
                        connection.Dispose(); // Optional, but recommended for explicitly releasing resources
                    }
                }
            }

            return dataTable;
        }





    }
}
