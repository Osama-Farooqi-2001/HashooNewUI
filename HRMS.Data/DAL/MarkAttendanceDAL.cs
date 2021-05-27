using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using Modules.Common;
using System.Data.Objects;

namespace HRMS.Data.DAL
{
    public class MarkAttendanceDAL
    {
        private Entities datacontext;
        public MarkAttendanceDAL(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public string GetEmployeeAttendance(long empId, string conStr)
        {
            SqlConnection conn = new SqlConnection(conStr);
            SqlCommand sqlCom = new SqlCommand();
            conn.Open();
            sqlCom.Connection = conn;
            sqlCom.CommandText = "EXEC SP_HR_MarkAttendanceService " + empId;
            object obj = (object)sqlCom.ExecuteScalar();

            if (obj == null || obj.ToString() == "")
                return string.Empty;
            else

                return (string)obj;
        }
        public string GetEmployeeAttendanceMachine(long machineEmpId, DateTime time)
        {
            ObjectResult<string> result;
            result = datacontext.MarkAttendanceServiceMachine(machineEmpId, time);
            return result.SingleOrDefault();
        }
    }
}
