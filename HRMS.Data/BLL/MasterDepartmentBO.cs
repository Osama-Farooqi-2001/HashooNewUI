using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
  public  class MasterDepartmentBO
    {
      MasterDepartmentDO DepartmentDO = new MasterDepartmentDO(Connections.HUMAN_RESOURCE);
      public object GetBusinessUnit()
      {
          return DepartmentDO.GetBusinessUnit();
      }
      public object GetCharOfAccountData(string CoaName)
      {
          return DepartmentDO.GetCharOfAccountData(CoaName);
      }

      public object fillDepartmenDataInGrid(int startRowIndex, int maximumRows)
      {
        return  DepartmentDO.fillDepartmenDataInGrid(startRowIndex, maximumRows);
      }
      public int CountDepartmenDataInGrid(int startRowIndex, int maximumRows)
      {
          return DepartmentDO.CountDepartmenDataInGrid(startRowIndex, maximumRows);
      }

      
      public int InsertDepartment(SetupDepartmentMaster DeptRecord)
      {
          return DepartmentDO.InsertDepartment(DeptRecord);
      }
      public SetupDepartmentMaster GetDeptDataByID(long deptid)
      {
         return DepartmentDO.GetDeptDataByID(deptid);

      }
      public SetupBusinessUnitMaster GetBussinessUnitByID(long BusinessUnitID)
      {
          return DepartmentDO.GetBussinessUnitByID(BusinessUnitID);
      }
      public int UpdateDepartment(SetupDepartmentMaster DepartmentRecord)
      {
          return DepartmentDO.UpdateDepartment(DepartmentRecord);

      }
    }
}
