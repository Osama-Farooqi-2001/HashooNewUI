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
        public Result GetEmployeeReport(int RowIndex, int Pagesize, string UserId, int? Employee_ID, int Property_ID, int Department_Id, int Status)
        {
            return STDO.GetEmployeeReport(RowIndex, Pagesize, UserId ,Employee_ID, Property_ID, Department_Id, Status);
        }

        public Result GetEmployeeReportExcel(int? Employee_ID, string UserId, int Property_ID, int Department_Id, int Status)
        {
            return STDO.GetEmployeeReportExcel(Employee_ID, UserId, Property_ID, Department_Id, Status);
        }

        public Result EmployeeReportStartUpData()
        {
            return STDO.EmployeeReportStartUpData();
        }


    }
}
