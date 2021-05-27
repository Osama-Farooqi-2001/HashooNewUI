using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class SetupLeaveAdjustmentBO
    {
        SetupLeaveAdjustmentDO LeaveAdjustmentDO = new SetupLeaveAdjustmentDO(Connections.HUMAN_RESOURCE);
        public long InsertLeaveAdjustment(HR_Setup_Leave_Employee_Other_Detail LeaveAdjustment)
        {
            return LeaveAdjustmentDO.InsertLeaveAdjustment(LeaveAdjustment);
        }
        public long UpdateLeaveAdjustment(HR_Setup_Leave_Employee_Other_Detail LeaveAdjustment)
        {
            return LeaveAdjustmentDO.UpdateLeaveAdjustment(LeaveAdjustment);
        }
        public object GetLeaveAdjustment(int startRowIndex, int maximumRows, long empID)
        {
            return LeaveAdjustmentDO.GetLeaveAdjustment(startRowIndex, maximumRows, empID);
        }
        public int CountLeaveAdjustment(int startRowIndex, int maximumRows, long empID)
        {
            return LeaveAdjustmentDO.CountLeaveAdjustment(startRowIndex, maximumRows, empID);
        }
        public HR_Setup_Leave_Employee_Other_Detail GetLeaveAdjustmentByID(long LeaveAdjustmentID)
        {
            return LeaveAdjustmentDO.GetLeaveAdjustmentByID(LeaveAdjustmentID);
        }
        public object GetEmployeeDepartByEmpId(long empId)
        {
            return LeaveAdjustmentDO.GetEmployeeDepartByEmpId(empId);
        }
    }
}
