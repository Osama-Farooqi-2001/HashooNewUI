using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using HRMS.Data.DLL;

namespace HRMS.Data.BLL
{
    public class MasterEmployeeStateBO
    {
        MasterEmployeeStateDO EmpState = new MasterEmployeeStateDO(Connections.HUMAN_RESOURCE);
        public object GetLeavingState()
        {
            return EmpState.GetLeavingState();
        }

        public object GetEmployeeState(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpState.GetEmployeeState(startRowIndex, maximumRows, empID, compID);
        }
        public int CountEmployeeState(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpState.CountEmployeeState(startRowIndex, maximumRows, empID , compID);
        }
        public string GetEmployeementSatusByID(long EmpStatusID)
        {
            return EmpState.GetEmployeementSatusByID(EmpStatusID);
        }        
        public SetupEmployeeStateMaster GetEmployeeStateByID(long EmpStateID)
        {
            return EmpState.GetEmployeeStateByID(EmpStateID);
        }
        public long InsertEmployeeStateMaster(SetupEmployeeStateMaster EmpStateMaster)
        {
            return EmpState.InsertEmployeeStateMaster(EmpStateMaster);

        }
        public long UpdateEmployeeStateMaster(SetupEmployeeStateMaster EmpStateMaster)
        {
            return EmpState.UpdateEmployeeStateMaster(EmpStateMaster);
        }
    }
}
