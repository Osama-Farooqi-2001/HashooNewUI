using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FxIntegration.Data
{
    public class PSLDapperContext
    {


        public IDbConnection CreateConnection()
            => new SqlConnection("Data Source=TF\\TEJARIP2P;Initial Catalog=PSL;User ID=sa;Password=123; Connection Timeout=300");
    }
}
