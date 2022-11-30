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
    public class HHLDapperContext
    {
        

        public IDbConnection CreateConnection()
            => new SqlConnection("Data Source=DESKTOP-IVNGFGB;Initial Catalog=HHL;User ID=sa;Password=123;Connection Timeout=300");
    }
}
