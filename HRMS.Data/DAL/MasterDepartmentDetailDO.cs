using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterDepartmentDetailDO
    {
         private Entities dbContext;
         public MasterDepartmentDetailDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
         public object GetDepartmentMaster()
         {
             var dept = from deptmaster in dbContext.SetupDepartmentMasters

                        where deptmaster.IsActive == true && deptmaster.CompanyID == UserProfileInfo.GetProfile.CompanyID
                        orderby deptmaster.Name
                        select new { deptmaster.DepartmentID, deptmaster.Name };
             return dept.ToList();
         }
         public object GetBranchMaster()
         {
             var branchs = from branch in dbContext.SetupBranchMasters
                           where branch.IsActive == true 
                           && branch.CompanyID == UserProfileInfo.GetProfile.CompanyID
                           orderby branch.Branch_Name
                           select new { branch.BranchID, branch.Branch_Name };
             return branchs.ToList(); //.Where(c=>c.departmentName.Contains("Karachi"));
         }
         public int InsertDeptDetailRecord(SetupDepartmentDetails DepartmentDetailRecord)
         {
             dbContext.SetupDepartmentDetails.Add(DepartmentDetailRecord);
             int result = dbContext.SaveChanges();
             return result;
         }
         public object fillDeptDetailInGrid(int startRowIndex, int maximumRows)
         {
             var GetDeptDetail = from DeptDetail in dbContext.SetupDepartmentDetails
                     join Dept in dbContext.SetupDepartmentMasters on DeptDetail.DepartmentID equals Dept.DepartmentID
                     join Branch in dbContext.SetupBranchMasters on DeptDetail.BranchID equals Branch.BranchID
                     join EmplopyeePersonal in dbContext.EmployeePersonalMasters on DeptDetail.ContactPersonID1 equals EmplopyeePersonal.EmployeeID
                     join EmplopyeePersonal2 in dbContext.EmployeePersonalMasters on DeptDetail.ContactPersonID2 equals EmplopyeePersonal2.EmployeeID into temp
                     from EmplopyeePersonal2 in temp.DefaultIfEmpty()
                     where DeptDetail.Company_ID == UserProfileInfo.GetProfile.CompanyID
                     orderby Branch.Branch_Name
                     select new { Dept.DepartmentID, Branch.BranchID, DeptDetail.ContactPersonID1, DeptDetail.ContactPersonID2, DeptDetail.DepartmentDetailID, DeptDetail.Company_ID, DeptDetail.CreatedByID, DeptDetail.CreatedDate, DeptDetail.ExtensionNo, DeptDetail.FaxNo, DeptDetail.IsActive, DeptDetail.MobileNo, DeptDetail.PhoneNo, DeptDetail.URL, DeptDetail.Email, Dept.Name, Branch.Branch_Name, EmployeeName1 = EmplopyeePersonal.FirstName + (EmplopyeePersonal.MiddleName == null ? (" " + EmplopyeePersonal.LastName) : (" " + EmplopyeePersonal.MiddleName + " ") + EmplopyeePersonal.LastName), EmployeeName2 = EmplopyeePersonal2.FirstName + (EmplopyeePersonal2.MiddleName == null ? (" " + EmplopyeePersonal2.LastName) : (" " + EmplopyeePersonal2.MiddleName + " ") + EmplopyeePersonal2.LastName) };
                return GetDeptDetail
                    .Skip(startRowIndex)
                    .Take(maximumRows)
                    .ToList();
         }
         public int CountDeptDetailInGrid(int startRowIndex, int maximumRows)
         {
             var GetDeptDetail = from DeptDetail in dbContext.SetupDepartmentDetails
                                 join Dept in dbContext.SetupDepartmentMasters on DeptDetail.DepartmentID equals Dept.DepartmentID
                                 join Branch in dbContext.SetupBranchMasters on DeptDetail.BranchID equals Branch.BranchID
                                 join EmplopyeePersonal in dbContext.EmployeePersonalMasters on DeptDetail.ContactPersonID1 equals EmplopyeePersonal.EmployeeID
                                 join EmplopyeePersonal2 in dbContext.EmployeePersonalMasters on DeptDetail.ContactPersonID2 equals EmplopyeePersonal2.EmployeeID into temp
                                 from EmplopyeePersonal2 in temp.DefaultIfEmpty()
                                 where DeptDetail.Company_ID == UserProfileInfo.GetProfile.CompanyID
                                 select DeptDetail;
                return GetDeptDetail
                    .Count();
         }
         public EmployeePersonalMaster GetEmployeeByID(long empid)
         {
             return dbContext.EmployeePersonalMasters.Where(d => d.EmployeeID == empid).First();
         }
         public SetupDepartmentDetails GetDeptDetailDataByID(long DeptID)
         {
             return dbContext.SetupDepartmentDetails.AsNoTracking().Where(d => d.DepartmentDetailID == DeptID).First();
         }
         public long EditDeptDetail(SetupDepartmentDetails DeptDetailRecord)
         {
             int result = 0;
             try
             {
                 dbContext.Entry(DeptDetailRecord).State = System.Data.EntityState.Modified;
                 result = dbContext.SaveChanges();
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
             //dbContext.SetupDepartmentDetails.Attach(DeptDetailRecord);
             //dbContext.Entry(DeptDetailRecord).Property(c => c.BranchID).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.DepartmentID).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.ExtensionNo).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.PhoneNo).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.MobileNo).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.FaxNo).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.URL).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.Email).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.ContactPersonID1).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.ContactPersonID2).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.ModifiedDate).IsModified = true;
             //dbContext.Entry(DeptDetailRecord).Property(c => c.IsActive).IsModified = true;
             //int i;
             //return i = dbContext.SaveChanges();
         }


         public object fillDeptDetailInGridFind(string BranchName)
         {
             var GetDeptDetail = from DeptDetail in dbContext.SetupDepartmentDetails
                                 join Dept in dbContext.SetupDepartmentMasters on DeptDetail.DepartmentID equals Dept.DepartmentID
                                 join Branch in dbContext.SetupBranchMasters on DeptDetail.BranchID equals Branch.BranchID
                                 join EmplopyeePersonal in dbContext.EmployeePersonalMasters on DeptDetail.ContactPersonID1 equals EmplopyeePersonal.EmployeeID
                                 join EmplopyeePersonal2 in dbContext.EmployeePersonalMasters on DeptDetail.ContactPersonID2 equals EmplopyeePersonal2.EmployeeID into temp
                                 from EmplopyeePersonal2 in temp.DefaultIfEmpty()
                                 where DeptDetail.Company_ID == UserProfileInfo.GetProfile.CompanyID && Branch.Branch_Name.Contains(BranchName)
                                 orderby Branch.Branch_Name
                                 select new { Dept.DepartmentID, Branch.BranchID, DeptDetail.ContactPersonID1, DeptDetail.ContactPersonID2, DeptDetail.DepartmentDetailID, DeptDetail.Company_ID, DeptDetail.CreatedByID, DeptDetail.CreatedDate, DeptDetail.ExtensionNo, DeptDetail.FaxNo, DeptDetail.IsActive, DeptDetail.MobileNo, DeptDetail.PhoneNo, DeptDetail.URL, DeptDetail.Email, Dept.Name, Branch.Branch_Name, EmployeeName1 = EmplopyeePersonal.FirstName + (EmplopyeePersonal.MiddleName == null ? (" " + EmplopyeePersonal.LastName) : (" " + EmplopyeePersonal.MiddleName + " ") + EmplopyeePersonal.LastName), EmployeeName2 = EmplopyeePersonal2.FirstName + (EmplopyeePersonal2.MiddleName == null ? (" " + EmplopyeePersonal2.LastName) : (" " + EmplopyeePersonal2.MiddleName + " ") + EmplopyeePersonal2.LastName) };
             return GetDeptDetail
           
                 .ToList();
         }



    }
}
