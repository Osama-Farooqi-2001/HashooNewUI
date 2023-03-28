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
        //=>
        //new SqlConnection("Data Source=10.0.0.5; Initial Catalog=HHL; User ID=sa; Password=#@asho03are(P);Connection Timeout=300");
        //public IDbConnection CreateConnection()
        //=> new SqlConnection("Data Source=WIN-HQCFA7CVH4C\\SQLEXPRESS;Initial Catalog=HHL;User ID=sa;Password=p2p@12345; Connection Timeout=300");
        //=> new SqlConnection("Data Source=65.108.81.207;Initial Catalog=HHL;User ID=sa;Password=p2p@12345; Connection Timeout=300");
        => new SqlConnection("Data Source=DESKTOP-37JS8VD\\SQLSERVER2017;Initial Catalog=HHL_LIVE;User ID=sa;Password=123; Connection Timeout=300");

    }
}
