using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class AttendanceStatusBO
    {
        AttendanceStatusDO AttendanceStatus = new AttendanceStatusDO(Connections.HUMAN_RESOURCE);
        public long InsertAStatusMaster(SetupAttendanceStatusMaster AStatus)
        {
            return AttendanceStatus.InsertAStatusMaster(AStatus);
        }
        public long UpdateAStatusMaster(SetupAttendanceStatusMaster AStatus)
        {
            return AttendanceStatus.UpdateAStatusMaster(AStatus);
        }
        public object GetAStatusMaster(int startRowIndex, int maximumRows)
        {
            return AttendanceStatus.GetAStatusMaster(startRowIndex, maximumRows);
        }
        public int CountAStatusMaster(int startRowIndex, int maximumRows)
        {
            return AttendanceStatus.CountAtStatus(startRowIndex, maximumRows);
        }
        public int PolicyExists(int attendanceStatusId)
        {
            return AttendanceStatus.PolicyExists(attendanceStatusId);
        }
        public object DeleteAttendanceStatus(int attendanceStatusId)
        {
            return AttendanceStatus.DeleteAttendanceStatus(attendanceStatusId);
        }
        public SetupAttendanceStatusMaster GetAStatusByID(long AStatusID)
        {
            return AttendanceStatus.GetAStatusByID(AStatusID);
        }
    }
}
