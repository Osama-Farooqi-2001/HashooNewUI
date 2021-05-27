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
    public class EmployeeReportBO
    {
        EmployeeReportDO STDO = new EmployeeReportDO(Connections.SECURITY);
        public Result GetEmployeeReport(int RowIndex,int Pagesize,int? Employee_ID,int Property_ID)
        {
            return STDO.GetEmployeeReport(RowIndex, Pagesize, Employee_ID, Property_ID);
        }

        public Result GetEmployeeReportExcel(int? Employee_ID, string CRC_Code, int Property_ID)
        {
            return STDO.GetEmployeeReportExcel(Employee_ID, CRC_Code, Property_ID);
        }

        public Result EmployeeReportStartUpData()
        {
            return STDO.EmployeeReportStartUpData();
        }

        
    }
}
