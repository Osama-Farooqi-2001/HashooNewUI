using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class SetupDepartmentBO
    {
        SetupDepartmentDO SDDO = new SetupDepartmentDO(Connections.SECURITY);

        public string InsertRecords(string Department_Name, int Business_Unit_ID, string PreparedBy, DateTime PreparedDate, string Address, bool IsActive, string COA_ID, int Company_ID, string DeptCode, bool Is_Project)
        {
            string _RetVal = null;
            _RetVal = SDDO.InsertRecords(Department_Name, Business_Unit_ID, PreparedBy, PreparedDate, Address, IsActive, COA_ID, Company_ID, DeptCode, Is_Project);
            return _RetVal;
        }
        public string UpdateRecords(int Department_ID, string Department_Name, int Business_Unit_ID, string ModifiedBy, DateTime ModifiedDate, string Address, bool IsActive, string COA_ID, int Company_ID, string DeptCode, bool Is_Project)
        {
            string _RetVal = null;
            _RetVal = SDDO.UpdateRecords(Department_ID, Department_Name, Business_Unit_ID, ModifiedBy, ModifiedDate, Address, IsActive, COA_ID, Company_ID, DeptCode, Is_Project);
            return _RetVal;
        }
        public Result GetAllRecords(int _startRowIndex, int _pageSize, string _Department_Name)
        {
            return SDDO.GetAllRecords(_startRowIndex, _pageSize, _Department_Name);
        }
    }
}
