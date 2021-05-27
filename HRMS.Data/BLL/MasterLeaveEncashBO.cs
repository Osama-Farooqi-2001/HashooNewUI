using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterLeaveEncashBO
    {
        MasterLeaveEncashDO LeaveEncashDLL = new MasterLeaveEncashDO(Connections.HUMAN_RESOURCE);
        public long InsertCompanyBranch(SetupLeaveEncashMaster LeaveEnCash)
        {
            return LeaveEncashDLL.InsertLeaveEnCash(LeaveEnCash);
        }
        public long UpdateLeaveEnCash(SetupLeaveEncashMaster LeaveEnCash)
        {
            return LeaveEncashDLL.UpdateLeaveEnCash(LeaveEnCash);
        }

        public object GetLeaveEnCash(int startRowIndex, int maximumRows) 
        {
            return LeaveEncashDLL.GetLeaveEnCash(startRowIndex, maximumRows);
        }
        public int CountLeaveEnCash(int startRowIndex, int maximumRows)
        {
            return LeaveEncashDLL.CountLeaveEnCash(startRowIndex, maximumRows);
        }
        
        public SetupLeaveEncashMaster GetLeaveEnCashByID(long LeaveEnCashID)
        {
            return LeaveEncashDLL.GetLeaveEnCashByID(LeaveEnCashID);
        }

        ////////////////////////////////////////////////////////////////////////////////Detail

        public long InsertLeaveEnCashDetail(SetupLeaveEncashDetail LeaveEnCashDetail)
        {
            return LeaveEncashDLL.InsertLeaveEnCashDetail(LeaveEnCashDetail);
        }
        public object GetLeaveEnCashDetail(long LeaveEnCashMasterID)
        {
            return LeaveEncashDLL.GetLeaveEnCashDetail(LeaveEnCashMasterID);
        }
        public SetupLeaveEncashDetail GetLeaveEnCashDetailByID(long LeaveEnCashDetailID)
        {
            return LeaveEncashDLL.GetLeaveEnCashDetailByID(LeaveEnCashDetailID);
        }
        public long UpdateLeaveEnCashDetail(SetupLeaveEncashDetail LeaveEnCashDetail)
        {
            return LeaveEncashDLL.UpdateLeaveEnCashDetail(LeaveEnCashDetail);
        }

        public object DeleteLeaveEnCashDetail(long Id)
        {
            return LeaveEncashDLL.DeleteLeaveEnCashDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return LeaveEncashDLL.PolicyExists(Id);
        }
    }
}
