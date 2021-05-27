using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
    public class RHReportBO
    {
        RHReportDO RHRDO = new RHReportDO(Connections.SECURITY);
        public Result GetRHReport(Int64 EmployeeID)
        {
            return RHRDO.GetRHReport(EmployeeID);
        }
        public Result RHReportStartUpData()
        {
            return RHRDO.RHReportStartUpData();
        }
        public Result GetRHReportExcel(Int64 EmployeeID)
        {
            return RHRDO.GetRHReportExcel(EmployeeID);
        }
    }
}
