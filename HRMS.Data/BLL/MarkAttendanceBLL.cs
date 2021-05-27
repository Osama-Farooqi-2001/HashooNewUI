using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DAL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MarkAttendanceBLL
    {
        MarkAttendanceDAL mark;
        public string GetEmployeeAttendance(long empId, string conStr)
        {   
            if (!string.IsNullOrEmpty(conStr))
            {
                mark = new MarkAttendanceDAL(conStr);
            }
            else
            {
                mark = new MarkAttendanceDAL(Connections.HUMAN_RESOURCE);
            }
            
            return mark.GetEmployeeAttendance(empId, conStr);
        }


        public string GetEmployeeAttendanceMachine(long machineEmpId, DateTime time)
        {
            mark = new MarkAttendanceDAL(Connections.HUMAN_RESOURCE);
            return mark.GetEmployeeAttendanceMachine(machineEmpId, time);
        }

    }
}
