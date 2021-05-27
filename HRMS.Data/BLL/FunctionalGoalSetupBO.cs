using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class FunctionalGoalSetupBO
    {
        FunctionalGoalSetupDO FunctionalGoal = new FunctionalGoalSetupDO(Connections.HUMAN_RESOURCE);
        public long InsertFunctionalGoal(HRSetupEmployeeFunctionalGoalMaster FunctionalGoalRecord)
        {
            return FunctionalGoal.InsertFunctionalGoal(FunctionalGoalRecord);
        }

        public object GetFunctionalGoal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return FunctionalGoal.GetFunctionalGoal(startRowIndex, maximumRows, empID, compID);
        }
        public int CountFunctionalGoal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return FunctionalGoal.CountFunctionalGoal(startRowIndex, maximumRows, empID, compID);
        }

        public HRSetupEmployeeFunctionalGoalMaster GetFunctionalGoalByID(long FunctionalGoalID)
        {
            return FunctionalGoal.GetFunctionalGoalByID(FunctionalGoalID);
        }
        public int UpdateFunctionalGoal(HRSetupEmployeeFunctionalGoalMaster FunctionalGoalRecord)
        {
            return FunctionalGoal.UpdateFunctionalGoal(FunctionalGoalRecord);
        }
        public long InsertFunctionalGoalDetail(HRSetupEmployeeFunctionalGoalDetail FunctionalGoalDetailRecord)
        {
            return FunctionalGoal.InsertFunctionalGoalDetail(FunctionalGoalDetailRecord);
        }
        public object GetFunctionalGoalNestedDetail(long FnID)
        {
            return FunctionalGoal.GetFunctionalGoalNestedDetail(FnID);
        }
        public IEnumerable<HRSetupEmployeeFunctionalGoalDetail> GetFunctionalGoaldetail(long FunctionalGoalID)
        {
            return FunctionalGoal.GetFunctionalGoaldetail(FunctionalGoalID);
        }
        public object GetFunctionalGoalDetail(long FunctionalGoalID)
        {
            return FunctionalGoal.GetFunctionalGoaldetail(FunctionalGoalID);
        }
        public HRSetupEmployeeFunctionalGoalMaster FunctionalGoalByID(long FunctionalGoalID)
        {
            return FunctionalGoal.FunctionalGoalByID(FunctionalGoalID);
        }
        public int UpdateFunctionalGoalDetail(HRSetupEmployeeFunctionalGoalDetail FunctionalGoalDetailRecord)
        {
            return FunctionalGoal.UpdateFunctionalGoalDetail(FunctionalGoalDetailRecord);
        }
        public EmployeePersonalMaster GetEmployeeByID(long empid)
        {
            return FunctionalGoal.GetEmployeeByID(empid);
        }
        public HRSetupEmployeeFunctionalGoalDetail FunctionalGoalDetailByID(long FunctionalGoalDetailID)
        {
            return FunctionalGoal.FunctionalGoalDetailByID(FunctionalGoalDetailID);
        }
        public object DeleteFgDetail(long Id)
        {
            return FunctionalGoal.DeleteFgDetail(Id);
        }
    }
}
