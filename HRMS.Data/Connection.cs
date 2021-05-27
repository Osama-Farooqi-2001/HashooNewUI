using System;
using System.Data.EntityClient;

namespace HRMS.Data
{
    // Class for Entity Model connection string
    public class ModelConnection
    {
        private EntityConnectionStringBuilder connectionBuilder;
        public string GetConnectionString
        {
            get
            {
                return connectionBuilder.ConnectionString;
            }
        }

        public ModelConnection(string connectionString)
        {
            connectionBuilder = new EntityConnectionStringBuilder();
            connectionBuilder.Metadata = "res://*/HRMSModel.csdl|res://*/HRMSModel.ssdl|res://*/HRMSModel.msl";
            connectionBuilder.Provider = "System.Data.SqlClient";
            connectionBuilder.ProviderConnectionString = connectionString;
        }
    }
}
