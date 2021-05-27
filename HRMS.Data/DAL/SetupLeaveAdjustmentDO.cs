using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class SetupLeaveAdjustmentDO
    {
        private Entities datacontext;
        public SetupLeaveAdjustmentDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public long InsertLeaveAdjustment(HR_Setup_Leave_Employee_Other_Detail LeaveAdjustment)
        {
            datacontext.HR_Setup_Leave_Employee_Other_Detail.Add(LeaveAdjustment);
            return datacontext.SaveChanges();
        }
        public long UpdateLeaveAdjustment(HR_Setup_Leave_Employee_Other_Detail LeaveAdjustment)
        {
            int result = 0;
            try
            {
                datacontext.Entry(LeaveAdjustment).State = System.Data.EntityState.Modified;
                result = datacontext.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dex)
            {
                foreach (var validationerrors in dex.EntityValidationErrors)
                {
                    foreach (var validationerror in validationerrors.ValidationErrors)
                    {
                        string error;
                        error = string.Concat(validationerror.PropertyName, validationerror.ErrorMessage);
                    }
                }
            }
            return result;
        }
        public object GetLeaveAdjustment(int startRowIndex, int maximumRows, long empID)
        {
            var GetLeaveAdjustment = from l in datacontext.HR_Setup_Leave_Employee_Other_Detail
                                     join emp in datacontext.EmployeePersonalMasters on l.Employee_ID equals emp.EmployeeID
                                     join lType in datacontext.SetupLeaveTypeMasters on l.Leave_Type_ID equals lType.LeaveTypeID
                                     join s in datacontext.SETUP_STATUS_MASTER on l.Status_ID equals s.Status_ID
                                     where l.Company_ID == UserProfileInfo.GetProfile.CompanyID
                                     && l.Employee_ID == empID
                                     orderby l.Employee_ID
                                     select new
                                     {
                                         l.Employee_ID,
                                         EmployeeName = emp.FirstName + (emp.MiddleName == null ? (" " + emp.LastName) : (" " + emp.MiddleName + " ") + emp.LastName),
                                         l.From_Date,
                                         l.To_Date,
                                         l.Additional_Leave,
                                         l.Deduction_Leave,
                                         l.Comment,
                                         l.Leave_Employee_Other_Detail_ID,
                                         lType.LeaveType,
                                         s.Status_Name
                                     };
            return GetLeaveAdjustment
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLeaveAdjustment(int startRowIndex, int maximumRows, long empID)
        {
            var GetLeaveAdjustment = from l in datacontext.HR_Setup_Leave_Employee_Other_Detail
                                     join emp in datacontext.EmployeePersonalMasters on l.Employee_ID equals emp.EmployeeID
                                     where l.Company_ID == UserProfileInfo.GetProfile.CompanyID
                                     && l.Employee_ID == empID
                                     select l;
            return GetLeaveAdjustment
                .Count();
        }
        public HR_Setup_Leave_Employee_Other_Detail GetLeaveAdjustmentByID(long LeaveAdjustmentID)
        {
            return datacontext.HR_Setup_Leave_Employee_Other_Detail.Where(l => l.Leave_Employee_Other_Detail_ID == LeaveAdjustmentID).First();
        }
        public object GetEmployeeDepartByEmpId(long empId)
        {
            var getDept = from employeePersonal in datacontext.EmployeePersonalMasters
                          join employeeCompany in datacontext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                          join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                          join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

                          join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp2
                          from b in temp2.DefaultIfEmpty()
                          where employeePersonal.EmployeeID == empId
                          && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                               where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                               select employeeCompany1.EffectiveDate).Max()
                          select new { dept = dept.Name + " - " + b.Branch_Name };
            return getDept.First().dept;
        }
    }
}
