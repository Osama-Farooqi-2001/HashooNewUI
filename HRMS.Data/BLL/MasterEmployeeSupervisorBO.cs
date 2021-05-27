using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterEmployeeSupervisorBO
    {
        MasterEmployeeSupervisorDO EmpSupervisor = new MasterEmployeeSupervisorDO(Connections.HUMAN_RESOURCE);

        public object GetEmpSupervisor(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpSupervisor.GetEmpSupervisor(startRowIndex, maximumRows, empID, compID);
        }
        public int CountEmpSupervisor(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpSupervisor.CountEmpSupervisor(startRowIndex, maximumRows, empID, compID);
        }

        public object GetEmpSupervisorDetail(long EmpSupervisorID)
        {
            return EmpSupervisor.GetEmpSupervisorDetail(EmpSupervisorID);
        }
        public IEnumerable<SetupEmployeeSupervisorDetail> GetEmpSupervisordetail(long EmpSupervisorID)
        {
            return EmpSupervisor.GetEmpSupervisordetail(EmpSupervisorID);
        }
        public SetupEmployeeSupervisorMaster GetEmpSupervisorByID(long EmpSupervisorID)
        {
            return EmpSupervisor.GetEmpSupervisorByID(EmpSupervisorID);
        }
        public SetupEmployeeSupervisorDetail GetEmpSupervisorDetailByID(long EmpSupervisorDetailID)
        {
            return EmpSupervisor.GetEmpSupervisorDetailByID(EmpSupervisorDetailID);
        }
        public long InsertEmpSupervisor(SetupEmployeeSupervisorMaster EmployeeSupervisor)
        {
            return EmpSupervisor.InsertEmpSupervisor(EmployeeSupervisor);
        }
        public long UpdateEmpSupervisor(SetupEmployeeSupervisorMaster EmployeeSupervisor)
        {
            return EmpSupervisor.UpdateEmpSupervisor(EmployeeSupervisor);
        }
        public long InsertEmpSupervisorDetail(SetupEmployeeSupervisorDetail EmpSupervisorDetail)
        {
            return EmpSupervisor.InsertEmpSupervisorDetail(EmpSupervisorDetail);
        }
        public long UpdateEmpSupervisorDetail(SetupEmployeeSupervisorDetail EmpSupervisorDetail)
        {
            return EmpSupervisor.UpdateEmpSupervisorDetail(EmpSupervisorDetail);
        }
        public object DeleteSpDetail(long Id)
        {
            return EmpSupervisor.DeleteSpDetail(Id);
        }
    }
}
