using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class EmployeeFinaciallimitReportBO
    {
        EmployeeFinaciallimitReportDO STDO = new EmployeeFinaciallimitReportDO(Connections.SECURITY);
        public Result GetEmployeeFinaciallimitReportDO()
        {
            return STDO.GetEmployeeFinaciallimitReportDO();
        }
    }
}
