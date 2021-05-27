using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class LeaveSetupBO
    {
        LeaveSetupDO LatePenaltyDO = new LeaveSetupDO(Connections.HUMAN_RESOURCE);
        public long InsertLatePenalty(SetupLeaveMaster LatePenaltyRecord)
        {
            return LatePenaltyDO.InsertLatePenalty(LatePenaltyRecord);
        }
        public object GetLatePenalty(int startRowIndex, int maximumRows)
        {
            return LatePenaltyDO.GetLatePenalty(startRowIndex, maximumRows);
        }
        public int CountLatePenalty(int startRowIndex, int maximumRows)
        {
            return LatePenaltyDO.CountLatePenalty(startRowIndex, maximumRows);
        }
        public int UpdateLatePenalty(SetupLeaveMaster LatePenaltyRecord)
        {
            return LatePenaltyDO.UpdateLatePenalty(LatePenaltyRecord);

        }
        public object GetLatePenaltyDetail(long LatePenaltyID)
        {
            return LatePenaltyDO.GetLatePenaltyDetail(LatePenaltyID);
        }
        public SetupLeaveMaster LatePenaltyByID(long LatePenaltyID)
        {

            return LatePenaltyDO.LatePenaltyByID(LatePenaltyID);
        }
        public object GetLatePenaltyType()
        {
            return LatePenaltyDO.GetLatePenaltyType();

        }
        public object GetEmploymentStatus()
        {
            return LatePenaltyDO.GetEmploymentStatus();

        }
        public long InsertLatePenaltyDetail(HRSetupLeaveEntitleDetail LatePenaltyDetailRecord)
        {
            return LatePenaltyDO.InsertLatePenaltyDetail(LatePenaltyDetailRecord);
        }
        public int ExistLatePenaltyDetail(long leaveTypeId, long LatePenaltyID)
        {
            return LatePenaltyDO.ExistLatePenaltyDetail(leaveTypeId, LatePenaltyID);
        }
        public HRSetupLeaveEntitleDetail LatePenaltyDetailByID(long LatePenaltyDetailID)
        {

            return LatePenaltyDO.LatePenaltyDetailByID(LatePenaltyDetailID);
        }
        public int UpdateLatePenaltyDetail(HRSetupLeaveEntitleDetail LatePenaltyDetailRecord)
        {

            return LatePenaltyDO.UpdateLatePenaltyDetail(LatePenaltyDetailRecord);
        }
        public int ExistLeave(string leaveName, long leaveId)
        {
            return LatePenaltyDO.ExistLeave(leaveName, leaveId);
        }
        public object DeleteLeave(long Id)
        {
            return LatePenaltyDO.DeleteLeave(Id);
        }
        public object DeleteLeaveDetail(long Id)
        {
            return LatePenaltyDO.DeleteLeaveDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return LatePenaltyDO.PolicyExists(Id);
        }
    }
}
