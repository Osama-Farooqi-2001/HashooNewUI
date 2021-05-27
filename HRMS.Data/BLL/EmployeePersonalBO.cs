using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeePersonalBO
    {
        EmployeePersonalDO EmpDO = new EmployeePersonalDO(Connections.HUMAN_RESOURCE);
        public long InsertEmployeePersonal(EmployeePersonalMaster EmpMaster)
        {
            return EmpDO.InsertEmployeePersonal(EmpMaster);
        }
        public long UpdateEmployeePersonal(EmployeePersonalMaster EmpMaster)
        {
            return EmpDO.UpdateEmployeePersonal(EmpMaster);
        }
        public long InsertEmployeeQualification(EmployeeQualificationDetail EmpQual)
        {
            return EmpDO.InsertEmployeeQualification(EmpQual);
        }
        public long UpdateEmployeeQualification(EmployeeQualificationDetail EmpQual)
        {
            return EmpDO.UpdateEmployeeQualification(EmpQual);
        }
        public long InsertEmployeeExperience(EmployeeExperienceDetail EmpExperience)
        {
            return EmpDO.InsertEmployeeExperience(EmpExperience);
        }
        public long UpdateEmployeeExperience(EmployeeExperienceDetail EmpExperience)
        {
            return EmpDO.UpdateEmployeeExperience(EmpExperience);
        }
        public EmployeePersonalMaster GetEmployeeDataByID(long EmpID)
        {
            return EmpDO.GetEmployeeDataByID(EmpID);
        }
        public EmployeePersonalMaster GetEmployeeDataByUserID(string UserID)
        {
            return EmpDO.GetEmployeeByUserID(UserID);
        }
        public EmployeeQualificationDetail GetQualificationDataByID(long QualID)
        {
            return EmpDO.GetQualificationDataByID(QualID);
        }
        public EmployeeExperienceDetail GetExperienceDataByID(long ExpID)
        {
            return EmpDO.GetExperienceDataByID(ExpID);
        }
        public string GetEmployeeNameByID(long Id)
        {
            return EmpDO.GetEmployeeNameByID(Id);
        }
        public object GetCity()
        {
            return EmpDO.GetCity();
        }
        public string GetEmployeeByID(long Id)
        {
            return EmpDO.GetEmployeeNameByID(Id);
        }
        public long GetEmpByID(long Id)
        {
            return EmpDO.GetEmpByID(Id);
        }
        public string GetEmployeeByIDNullable(long? Id)
        {
            return EmpDO.GetEmployeeByIDNullable(Id);
        }
        public string GetEmployeeUserID(long Id)
        {
            return EmpDO.GetEmployeeUserID(Id);
        }
        public long GetEmployeeIdByUserId(string userId)
        {
            return EmpDO.GetEmployeeIdByUserId(userId);
        }
        public object SearchEmployee(string name)
        {
            return EmpDO.SearchEmployee(name);
        }
        public long ExistEmployeeID(long EmpID)
        {
            return EmpDO.ExistEmployeeID(EmpID);
        }
        public object GetSearchEmployee(string name, int startRowIndex, int maximumRows)
        {
            return EmpDO.GetSearchEmployee(name, startRowIndex, maximumRows);
        }
        public int CountSearchEmployee(string name, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountSearchEmployee(name, startRowIndex, maximumRows);
        }
        public object GetEmployeePersonal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpDO.GetEmployeePersonal(startRowIndex, maximumRows, empID, compID);
        }
        public int CountEmployeePersonal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpDO.CountEmployeePersonal(startRowIndex, maximumRows, empID, compID);
        }
        public object GetEmployeeQualification(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            return EmpDO.GetEmployeeQualification(EmpID, CompID, startRowIndex, maximumRows);
        }
        public int CountEmployeeQualification(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountEmployeeQualification(EmpID, CompID, startRowIndex, maximumRows);
        }
        public object GetExperience(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            return EmpDO.GetExperience(EmpID, CompID, startRowIndex, maximumRows);
        }
        public int CountExperience(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountExperience(EmpID, CompID, startRowIndex, maximumRows);
        }
        public string GetEmployeeNameByUserID(string userId)
        {
            return EmpDO.GetEmployeeNameByUserID(userId);
        }
        public object PopupSearchEmployee(string name, long id, string status, int startRowIndex, int maximumRows)
        {
            return EmpDO.PopupSearchEmployee(name, id, status, startRowIndex, maximumRows);
        }
        public int CountpopupSearchEmployee(string name, long id, string status, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountPopupSearchEmployee(name, id, status, startRowIndex, maximumRows);
        }
        public object PopupSearchEmployeeCompany(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.PopupSearchEmployeeCompany(name, id, startRowIndex, maximumRows);
        }
        public int CountPopupSearchEmployeeCompany(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountPopupSearchEmployeeCompany(name, id, startRowIndex, maximumRows);
        }

        public object PopupSearchEmployeePersonal(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.PopupSearchEmployeePersonal(name, id, startRowIndex, maximumRows);
        }
        public int CountPopupSearchEmployeePersonal(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountPopupSearchEmployeePersonal(name, id, startRowIndex, maximumRows);
        }

        public object PopupSearchEmployeeByRightForRecuritment(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.PopupSearchEmployeeByRightForRecuritment(name, id, startRowIndex, maximumRows);
        }
        public int CountPopupSearchEmployeeByRightForRecuritment(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountPopupSearchEmployeeByRightForRecuritment(name, id, startRowIndex, maximumRows);
        }

        public object PopupSearchEmployeeByRightForLeave(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.PopupSearchEmployeeByRightForLeave(name, id, startRowIndex, maximumRows);
        }
        public int CountPopupSearchEmployeeByRightForLeave(string name, long id, int startRowIndex, int maximumRows)
        {
            return EmpDO.CountPopupSearchEmployeeByRightForLeave(name, id, startRowIndex, maximumRows);
        }

        public object DeleteQualification(long qualId)
        {
            return EmpDO.DeleteQualification(qualId);
        }
        public object DeleteExperience(long expId)
        {
            return EmpDO.DeleteExperience(expId);
        }

        public object GetUserInfoById(long empID, long compID)
        {
            return EmpDO.GetUserInfoById(empID, compID);
        }

        public string GetEmailAddressByUserId(string userId)
        {
            return EmpDO.GetEmailAddressByUserId(userId);
        }

        public int ExistNic(string nic, int id)
        {
            return EmpDO.ExistNic(nic, id);
        }
    }
}
