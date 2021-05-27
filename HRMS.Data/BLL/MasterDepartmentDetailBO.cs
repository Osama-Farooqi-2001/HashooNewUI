using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterDepartmentDetailBO
    {
        MasterDepartmentDetailDO DepartmentDetailDO = new MasterDepartmentDetailDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return DepartmentDetailDO.GetDepartmentMaster();
        }
        public object GetBranchMaster()
        {
            return DepartmentDetailDO.GetBranchMaster();
        }
        public int InsertDeptDetailRecord(SetupDepartmentDetails DepartmentDetailRecord)
        {
            return DepartmentDetailDO.InsertDeptDetailRecord(DepartmentDetailRecord);
        }
        public object fillDeptDetailInGrid(int startRowIndex, int maximumRows)
        {
            return DepartmentDetailDO.fillDeptDetailInGrid(startRowIndex, maximumRows);
        }
        public int CountDeptDetailInGrid(int startRowIndex, int maximumRows)
        {
            return DepartmentDetailDO.CountDeptDetailInGrid(startRowIndex, maximumRows);
        }
        public SetupDepartmentDetails GetDeptDetailDataByID(long DeptID)
        {
            return DepartmentDetailDO.GetDeptDetailDataByID(DeptID);
        }
        public EmployeePersonalMaster GetEmployeeByID(long empid)
        {
            return DepartmentDetailDO.GetEmployeeByID(empid);
        }
        public long EditDeptDetail(SetupDepartmentDetails DeptDetailRecord)
        {
            return DepartmentDetailDO.EditDeptDetail(DeptDetailRecord);

        }

        public object fillDeptDetailInGridFind(string BranchName)
        {
            return DepartmentDetailDO.fillDeptDetailInGridFind(BranchName);
        }
    }
}
