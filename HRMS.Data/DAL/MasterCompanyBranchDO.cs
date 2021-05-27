using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterCompanyBranchDO
    {
        private Entities dataContext;
        public MasterCompanyBranchDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetCompanyName()
        {
            return dataContext.SetupCompanyMasters.Where(c => c.IsActive == true).ToList();
        }
        public object GetRootBranch()
        {
            return (from b in dataContext.SetupBranchMasters
                    where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    select new { b.BranchID, b.Branch_Name }).ToList();
        }
        public long InsertCompanyBranch(SetupBranchMaster BranchMaster)
        {
            dataContext.SetupBranchMasters.Add(BranchMaster);
            return dataContext.SaveChanges();
        }

        public object GetCompanyBranch(int startRowIndex, int maximumRows)
        {
            var GetComp = from b in dataContext.SetupBranchMasters
                          join c in dataContext.SetupCompanyMasters on b.CompanyID equals c.CompanyID
                          join city in dataContext.CityMasters on b.CityID equals city.CityID
                          //join e1 in dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID != null) on b.Contact_PersonID1 equals e1.EmployeeID into etemp1
                          //from fn in etemp1.DefaultIfEmpty()
                          //join e2 in dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID != null) on b.Contact_PersonID2 equals e2.EmployeeID into etemp2
                          //from fn2 in etemp2.DefaultIfEmpty()
                          join e1 in dataContext.EmployeePersonalMasters on b.Contact_PersonID1 equals e1.EmployeeID into etemp1
                          from fn in etemp1.DefaultIfEmpty()

                          join e2 in dataContext.EmployeePersonalMasters on b.Contact_PersonID2 equals e2.EmployeeID into etemp2
                          from fn2 in etemp2.DefaultIfEmpty()
                    
                          join rb in dataContext.SetupBranchMasters.Where(r=> r.RootBranchID != null) on b.RootBranchID equals rb.BranchID into temp
                          from rt in temp.DefaultIfEmpty()
                          where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          orderby b.Branch_Name
                          select new { b.BranchID, b.Branch_Name, c.CompanyName, city.CityName, rbname = rt.Branch_Name, 
                              PersonID1 =  fn.FirstName + (fn.MiddleName == null ? (" " + fn.LastName) : (" " + fn.MiddleName + " ") + fn.LastName),          // fn.FirstName + " " + fn.MiddleName + " " + fn.LastName, 
                              PersonID2 = fn2.FirstName + (fn2.MiddleName == null ? (" " + fn2.LastName) : (" " + fn2.MiddleName + " ") + fn2.LastName),   //fn2.FirstName + " " + fn2.MiddleName + " " + fn2.LastName, 
                              b.BranchType, 
                              b.Contact_PersonID1, 
                              b.Contact_PersonID2, 
                              b.Address1, b.Address2, b.PhoneNo, b.Email, b.MobileNo, b.FaxNo, b.URL, b.COAID, b.PostalCode, b.IsActive, b.RootBranchID };
                    return GetComp
                        .Skip(startRowIndex)
                        .Take(maximumRows)
                        .ToList();
        }
        public int CountCompanyBranch(int startRowIndex, int maximumRows)
        {
            var GetComp = from b in dataContext.SetupBranchMasters
                          join c in dataContext.SetupCompanyMasters on b.CompanyID equals c.CompanyID
                          join city in dataContext.CityMasters on b.CityID equals city.CityID
                          //join e1 in dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID != null) on b.Contact_PersonID1 equals e1.EmployeeID into etemp1
                          //from fn in etemp1.DefaultIfEmpty()
                          //join e2 in dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID != null) on b.Contact_PersonID2 equals e2.EmployeeID into etemp2
                          //from fn2 in etemp2.DefaultIfEmpty()
                          join e1 in dataContext.EmployeePersonalMasters on b.Contact_PersonID1 equals e1.EmployeeID into etemp1
                          from fn in etemp1.DefaultIfEmpty()

                          join e2 in dataContext.EmployeePersonalMasters on b.Contact_PersonID2 equals e2.EmployeeID into etemp2
                          from fn2 in etemp2.DefaultIfEmpty()

                          join rb in dataContext.SetupBranchMasters.Where(r => r.RootBranchID != null) on b.RootBranchID equals rb.BranchID into temp
                          from rt in temp.DefaultIfEmpty()
                          where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          select b; 
                    return GetComp
                        .Count();                        
        }
        
        public SetupBranchMaster GetBranchDataByID(long BranchID)
        {
            return dataContext.SetupBranchMasters.Where(b=> b.BranchID == BranchID).First();
        }
        public long UpdateCompanyBranch(SetupBranchMaster CompanyBranch)
        {
            int result = 0;
            try
            {
                dataContext.Entry(CompanyBranch).State = System.Data.EntityState.Modified;
                result = dataContext.SaveChanges();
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

        public object GetCharOfAccountData(string CoaName)
        {
            var GetCOA = from a in dataContext.ChartOfAccounts
                         from j in dataContext.EmployeePersonalMasters.Where(e => a.COAID == e.COAID).DefaultIfEmpty()
                         where a.COAName.Contains(CoaName.ToUpper()) || a.COAName.Contains(CoaName)
                         && a.COALevel == 5 && a.IsActive == true
                         orderby a.COAName
                         select new { a.COAID, a.COAName };
            return GetCOA
                .ToList();
        }
        
        public object SearchCOA(string CoaName, int startRowIndex, int maximumRows)
        {
             var GetCOA = from a in dataContext.ChartOfAccounts
                    from j in dataContext.EmployeePersonalMasters.Where(e=> a.COAID == e.COAID ).DefaultIfEmpty() 
                    where a.COAName.Contains(CoaName.ToUpper()) || a.COAName.Contains(CoaName) 
                    && a.COALevel == 5 && a.IsActive == true
                    orderby a.COAName
                          select new { a.COAID, a.COAName };
             return GetCOA
                 .Skip(startRowIndex)
                 .Take(maximumRows)
                 .ToList();
        }
        public int CountSearchCOA(string CoaName, int startRowIndex, int maximumRows)
        {
            var GetCOA = from a in dataContext.ChartOfAccounts
                         from j in dataContext.EmployeePersonalMasters.Where(e => a.COAID == e.COAID).DefaultIfEmpty()
                         where a.COAName.Contains(CoaName.ToUpper()) || a.COAName.Contains(CoaName)
                         && a.COALevel == 5 && a.IsActive == true
                         select a;
            return GetCOA
                .Count();
        }

        public int CheckBranchExists(long BranchID)
        {
            var branch = from b in dataContext.SetupBranchMasters
                         where b.BranchID == BranchID
                         select b.BranchID;
            return branch.Count();
                
        }

        public object GetCompanyBranchFind(string BranchName)
        {
            var GetComp = from b in dataContext.SetupBranchMasters
                          join c in dataContext.SetupCompanyMasters on b.CompanyID equals c.CompanyID
                          join city in dataContext.CityMasters on b.CityID equals city.CityID
                          //join e1 in dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID != null) on b.Contact_PersonID1 equals e1.EmployeeID into etemp1
                          //from fn in etemp1.DefaultIfEmpty()
                          //join e2 in dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID != null) on b.Contact_PersonID2 equals e2.EmployeeID into etemp2
                          //from fn2 in etemp2.DefaultIfEmpty()
                          join e1 in dataContext.EmployeePersonalMasters on b.Contact_PersonID1 equals e1.EmployeeID into etemp1
                          from fn in etemp1.DefaultIfEmpty()

                          join e2 in dataContext.EmployeePersonalMasters on b.Contact_PersonID2 equals e2.EmployeeID into etemp2
                          from fn2 in etemp2.DefaultIfEmpty()

                          join rb in dataContext.SetupBranchMasters.Where(r => r.RootBranchID != null) on b.RootBranchID equals rb.BranchID into temp
                          from rt in temp.DefaultIfEmpty()
                          where b.CompanyID == UserProfileInfo.GetProfile.CompanyID 
                          //&& b.Branch_Name.Contains( 
            orderby b.Branch_Name
                          select new
                          {
                              b.BranchID,
                              b.Branch_Name,
                              c.CompanyName,
                              city.CityName,
                              rbname = rt.Branch_Name,
                              //PersonID1 = fn.FirstName + " " + fn.MiddleName + " " + fn.LastName,
                              //PersonID2 = fn2.FirstName + " " + fn2.MiddleName + " " + fn2.LastName,
                              PersonID1 = fn.FirstName + (fn.MiddleName == null ? (" " + fn.LastName) : (" " + fn.MiddleName + " ") + fn.LastName),          // fn.FirstName + " " + fn.MiddleName + " " + fn.LastName, 
                              PersonID2 = fn2.FirstName + (fn2.MiddleName == null ? (" " + fn2.LastName) : (" " + fn2.MiddleName + " ") + fn2.LastName),   //fn2.FirstName + " " + fn2.MiddleName + " " + fn2.LastName, 
                              b.BranchType,
                              b.Contact_PersonID1,
                              b.Contact_PersonID2,
                              b.Address1,
                              b.Address2,
                              b.PhoneNo,
                              b.Email,
                              b.MobileNo,
                              b.FaxNo,
                              b.URL,
                              b.COAID,
                              b.PostalCode,
                              b.IsActive,
                              b.RootBranchID
                          };
            if (!string.IsNullOrEmpty(BranchName)) GetComp = GetComp.Where(b => b.Branch_Name.Contains(BranchName));    
            return GetComp
                .ToList();
        }
    }
}
