using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class SetupLeaveTypeBO
    {
        SetupLeaveTypeDO LeveType = new SetupLeaveTypeDO(Connections.HUMAN_RESOURCE);
        public long InsertLeaveTypeMaster(SetupLeaveTypeMaster LType)
        {
            return LeveType.InsertLeaveTypeMaster(LType);
        }
        public long UpdateLeaveTypeMaster(SetupLeaveTypeMaster LType)
        {
            return LeveType.UpdateLeaveTypeMaster(LType);
        }

        public object GetLeaveTypeMaster(int startRowIndex, int maximumRows)
        {
            return LeveType.GetLeaveTypeMaster(startRowIndex, maximumRows);
        }
        public int CountLeaveTypeMaster(int startRowIndex, int maximumRows)
        {
            return LeveType.CountLeaveTypeMaster(startRowIndex, maximumRows);
        }

        public long PolicyExists(long leaveTypeId)
        {
            return LeveType.PolicyExists(leaveTypeId);
        }
        public object DeleteLeaveType(long leaveTypeId)
        {
            return LeveType.DeleteLeaveType(leaveTypeId);
        }
        public object GetLeaveTypeDropDown()
        {
            return LeveType.GetLeaveTypeDropDown();
        }
        public SetupLeaveTypeMaster GetLeaveTypeByID(long LeaveTypeID)
        {
            return LeveType.GetLeaveTypeByID(LeaveTypeID);
        }
    }
}
