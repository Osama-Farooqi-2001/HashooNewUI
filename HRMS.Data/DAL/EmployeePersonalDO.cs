using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;

namespace HRMS.Data.DLL
{
    public class EmployeePersonalDO
    {
        private Entities dataContext;
        public EmployeePersonalDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertEmployeePersonal(EmployeePersonalMaster EmpMaster)
        {
            int result = 0;
            try
            {
                dataContext.EmployeePersonalMasters.Add(EmpMaster);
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
            catch (Exception ex)
            {
                string exption = ex.Message;
            }
            return result;





        }
        public long UpdateEmployeePersonal(EmployeePersonalMaster EmpMaster)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpMaster).State = System.Data.EntityState.Modified;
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
        public long InsertEmployeeQualification(EmployeeQualificationDetail EmpQual)
        {
            dataContext.EmployeeQualificationDetails.Add(EmpQual);
            int result = dataContext.SaveChanges();
            return result;

        }
        public long UpdateEmployeeQualification(EmployeeQualificationDetail EmpQual)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpQual).State = System.Data.EntityState.Modified;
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
        public long InsertEmployeeExperience(EmployeeExperienceDetail EmpExp)
        {
            dataContext.EmployeeExperienceDetails.Add(EmpExp);
            int result = dataContext.SaveChanges();
            return result;

        }
        public long UpdateEmployeeExperience(EmployeeExperienceDetail EmpExp)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpExp).State = System.Data.EntityState.Modified;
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
        public EmployeePersonalMaster GetEmployeeDataByID(long EmpID)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == EmpID).First();
        }
        public EmployeeQualificationDetail GetQualificationDataByID(long QualID)
        {
            return dataContext.EmployeeQualificationDetails.Where(q => q.QualificationDetailID == QualID).First();
        }
        public EmployeeExperienceDetail GetExperienceDataByID(long ExpID)
        {
            return dataContext.EmployeeExperienceDetails.Where(e => e.ExperienceDetailID == ExpID).First();
        }
        public object GetEmployeePersonal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var GetEmpPersonal = from e in dataContext.EmployeePersonalMasters
                                 where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID
                                 orderby e.FirstName, e.LastName
                                 select new { e.EmployeeID, Name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), e.FatherName, e.DOB, e.Address1, e.Address2, e.IDMark, e.CNICNo, e.PassportNo, e.EOBINo, e.Gender, e.Religion, e.Disability, e.PhoneNo, e.MobileNo, e.NTNNo, e.Natioinality, e.PlaceOfBirth, e.BloodGroup, e.MaritalStatus, e.COAID, e.Comment, e.Email, e.PostalCode, e.IsActive };
            return GetEmpPersonal
                    .Skip(startRowIndex)
                    .Take(maximumRows)
                    .ToList();
        }
        public int CountEmployeePersonal(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var GetEmpPersonal = from e in dataContext.EmployeePersonalMasters
                                 where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID
                                 select e;
            return GetEmpPersonal
                 .Count();
        }
        public object GetEmployeeQualification(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            var GetEmpQualification = from q in dataContext.EmployeeQualificationDetails
                                      where q.EmployeeID == EmpID & q.CompanyID == CompID
                                      join j in dataContext.EmployeePersonalMasters on q.EmployeeID equals j.EmployeeID
                                      orderby j.FirstName, j.LastName
                                      select new { q.QualificationDetailID, q.Qualification, q.PassingYear, q.Institute, q.EmployeeID, EmpName = j.FirstName + (j.MiddleName == null ? (" " + j.LastName) : (" " + j.MiddleName + " ") + j.LastName) };
            return GetEmpQualification
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountEmployeeQualification(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            var GetEmpQualification = from q in dataContext.EmployeeQualificationDetails
                                      where q.EmployeeID == EmpID
                                      select q;
            return GetEmpQualification
                .Count();
        }
        public object GetExperience(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            var GetEmpExperience = from e in dataContext.EmployeeExperienceDetails
                                   join j in dataContext.EmployeePersonalMasters on e.EmployeeID equals j.EmployeeID
                                   where e.EmployeeID == EmpID & e.CompanyID == CompID
                                   orderby j.FirstName, j.LastName
                                   select new { e.ExperienceDetailID, e.EmployeeID, e.Company, e.FromDate, e.ToDate, e.Description, EmpName = j.FirstName + (j.MiddleName == null ? (" " + j.LastName) : (" " + j.MiddleName + " ") + j.LastName) };
            return GetEmpExperience
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountExperience(long EmpID, long CompID, int startRowIndex, int maximumRows)
        {
            var GetEmpExperience = from e in dataContext.EmployeeExperienceDetails
                                   where e.EmployeeID == EmpID
                                   select e;
            return GetEmpExperience
                .Count();
        }


        public string GetEmployeeNameByID(long Id)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == Id).Select(s => new { EmployeeName = s.FirstName + (s.MiddleName == null ? (" " + s.LastName) : (" " + s.MiddleName + " ") + s.LastName) }).FirstOrDefault().EmployeeName;
        }
        public long GetEmpByID(long Id)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == Id).FirstOrDefault().EmployeeID;
        }
        public string GetEmployeeByIDNullable(long? Id)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == Id).Select(s => new { EmployeeName = s.FirstName + (s.MiddleName == null ? (" " + s.LastName) : (" " + s.MiddleName + " ") + s.LastName) }).FirstOrDefault().EmployeeName;
        }
        public string GetEmployeeNameByUserID(string userId)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.UserID == userId).Select(s => new { EmployeeName = s.FirstName + " " + (s.MiddleName == null ? s.LastName : s.MiddleName + "" + s.LastName) }).FirstOrDefault().EmployeeName;
        }
        public EmployeePersonalMaster GetEmployeeByUserID(string UserId)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.UserID == UserId).First();
        }
        public string GetEmployeeUserID(long Id)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == Id).Select(s => new { UserId = s.UserID }).FirstOrDefault().UserId;
        }
        public string GetEmailAddressByUserId(string userId)
        {
            return dataContext.EmployeePersonalMasters.Where(u => u.UserID == userId).FirstOrDefault().Email;
        }
        public long GetEmployeeIdByUserId(string userId)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.UserID == userId).FirstOrDefault().EmployeeID;
        }


        public object GetCity()
        {
            return (from c in dataContext.CityMasters
                    orderby c.CityName
                    select new { c.CityName, c.CityID }).ToList(); ;
        }
        public object SearchEmployee(string name)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID
                            join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                            join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                            join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                            where e.FirstName.Contains(name) && e.IsActive == true
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dept.Name, branch.Branch_Name };
            return SearchEmp
                .Distinct()
                .ToList();
        }
        public long ExistEmployeeID(long EmpID)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == EmpID).Count();
        }
        public object DeleteQualification(long qualId)
        {
            var query = dataContext.EmployeeQualificationDetails.First(q => q.QualificationDetailID == qualId);
            dataContext.EmployeeQualificationDetails.Remove(query);
            dataContext.SaveChanges();
            return query;
        }
        public object DeleteExperience(long expId)
        {
            var query = dataContext.EmployeeExperienceDetails.First(e => e.ExperienceDetailID == expId);
            dataContext.EmployeeExperienceDetails.Remove(query);
            dataContext.SaveChanges();
            return query;
        }
        public object GetSearchEmployee(string name, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()
                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()
                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()
                            where e.FirstName.Contains(name) && e.IsActive == true
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name };
            return SearchEmp
                .Skip(startRowIndex)
                .Take(maximumRows)
                .Distinct()
                .ToList();
        }
        public int CountSearchEmployee(string name, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID
                            join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                            join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                            join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                            where e.FirstName.Contains(name) && e.IsActive == true
                            select e;
            return SearchEmp
                .Count();
        }

        //public object PopupSearchEmployee(string name, long id, string status, int startRowIndex, int maximumRows)
        //{
        //    var SearchEmp = from e in dataContext.EmployeePersonalMasters
        //                    join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
        //                    from ec in temp1.DefaultIfEmpty()
        //                    join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
        //                    from dp in temp2.DefaultIfEmpty()
        //                    join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
        //                    from dm in temp3.DefaultIfEmpty()
        //                    join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
        //                    from bm in temp4.DefaultIfEmpty()
        //                    where ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
        //                                               where employeeCompany1.EmployeeID == ec.EmployeeID
        //                                               select employeeCompany1.EffectiveDate).Max()
        //                    orderby e.FirstName, e.LastName
        //                    select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name, e.IsActive };


        //    if (!string.IsNullOrEmpty(name))
        //        SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
        //    else if (id != 0)
        //        SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

        //    switch (status)
        //    {
        //        case "1":
        //            SearchEmp = SearchEmp.Where(e => e.IsActive == true);
        //            break;
        //        case "0":
        //            SearchEmp = SearchEmp.Where(e => e.IsActive == false);
        //            break;
        //    }
        //    return SearchEmp
        //       .Skip(startRowIndex)
        //       .Take(maximumRows)
        //       .Distinct()
        //       .ToList();
        //}
        //public int CountPopupSearchEmployee(string name, long id, string status, int startRowIndex, int maximumRows)
        //{
        //    var SearchEmp = from e in dataContext.EmployeePersonalMasters
        //                    join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
        //                    from ec in temp1.DefaultIfEmpty()
        //                    join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
        //                    from dp in temp2.DefaultIfEmpty()
        //                    join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
        //                    from dm in temp3.DefaultIfEmpty()
        //                    join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
        //                    from bm in temp4.DefaultIfEmpty()
        //                    where ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
        //                                               where employeeCompany1.EmployeeID == ec.EmployeeID
        //                                               select employeeCompany1.EffectiveDate).Max()
        //                    select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name, e.IsActive };


        //    if (!string.IsNullOrEmpty(name))
        //        SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
        //    else if (id != 0)
        //        SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

        //    switch (status)
        //    {
        //        case "1":
        //            SearchEmp = SearchEmp.Where(e => e.IsActive == true);
        //            break;
        //        case "0":
        //            SearchEmp = SearchEmp.Where(e => e.IsActive == false);
        //            break;
        //    }

        //    return SearchEmp
        //        .Count();
        //}
        public object PopupSearchEmployee(string name, long id, string status, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            where ec == null ? true :
                               ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                    where employeeCompany1.EmployeeID == ec.EmployeeID
                                                    select employeeCompany1.EffectiveDate).Max()

                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()

                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()

                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()

                            orderby e.FirstName, e.LastName
                            //where ec.Effective_Date == (from employeeCompany1 in dbContext.SETUP_EMPLOYEE_COMPANY_MASTER
                            //                            where employeeCompany1.Employee_ID == ec.Employee_ID
                            //                            select employeeCompany1.Effective_Date).Max()
                            select new
                            {
                                e.EmployeeID,
                                EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                dm.Name,
                                bm.Branch_Name,
                                e.IsActive
                            };



            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

            switch (status)
            {
                case "1":
                    SearchEmp = SearchEmp.Where(e => e.IsActive == true);
                    break;
                case "0":
                    SearchEmp = SearchEmp.Where(e => e.IsActive == false);
                    break;
            }
            return SearchEmp
               .Skip(startRowIndex)
               .Take(maximumRows)
               .Distinct()
               .ToList();
        }
        public int CountPopupSearchEmployee(string name, long id, string status, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            where ec == null ? true :
                               ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                    where employeeCompany1.EmployeeID == ec.EmployeeID
                                                    select employeeCompany1.EffectiveDate).Max()

                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()

                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()

                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()


                            //where ec.Effective_Date == (from employeeCompany1 in dbContext.SETUP_EMPLOYEE_COMPANY_MASTER
                            //                            where employeeCompany1.Employee_ID == ec.Employee_ID
                            //                            select employeeCompany1.Effective_Date).Max()
                            select new
                            {
                                e.EmployeeID,
                                EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                dm.Name,
                                bm.Branch_Name,
                                e.IsActive
                            };


            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

            switch (status)
            {
                case "1":
                    SearchEmp = SearchEmp.Where(e => e.IsActive == true);
                    break;
                case "0":
                    SearchEmp = SearchEmp.Where(e => e.IsActive == false);
                    break;
            }

            return SearchEmp
                .Count();
        }

        public object PopupSearchEmployeePersonal(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName) };

            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

            return SearchEmp
                .Skip(startRowIndex)
                .Take(maximumRows)
                .Distinct()
                .ToList();
        }
        public int CountPopupSearchEmployeePersonal(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName) };

            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

            return SearchEmp
                .Count();
        }
        public object PopupSearchEmployeeCompany(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            //join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            //from ec in temp1.DefaultIfEmpty()
                            //join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            //from dp in temp2.DefaultIfEmpty()
                            //join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            //from dm in temp3.DefaultIfEmpty()
                            //join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            //from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            //&& ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                            //                                     where employeeCompany1.EmployeeID == ec.EmployeeID
                            //                                     select employeeCompany1.EffectiveDate).Max()
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName) };

            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

            return SearchEmp
                .Skip(startRowIndex)
                .Take(maximumRows)
                .Distinct()
                .ToList();
        }
        public int CountPopupSearchEmployeeCompany(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            //join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            //from ec in temp1.DefaultIfEmpty()
                            //join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            //from dp in temp2.DefaultIfEmpty()
                            //join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            //from dm in temp3.DefaultIfEmpty()
                            //join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            //from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            //&& ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                            //                                     where employeeCompany1.EmployeeID == ec.EmployeeID
                            //                                     select employeeCompany1.EffectiveDate).Max()
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName) };

            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);

            return SearchEmp
                .Count();
        }
        public object PopupSearchEmployeeByRightForRecuritment(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join emp in dataContext.SECURITY_EMPLOYEE_ROLES on e.UserID equals emp.User_ID
                            join SRR in dataContext.SECURITY_ROLE_RIGHTS on emp.Role_ID equals SRR.Role_ID
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()
                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()
                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            && SRR.Form_ID == 209
                                               && (SRR.Can_View == true
                                               || SRR.Can_Prepare_By == true
                                               || SRR.Can_Change_Status_By == true
                                               || SRR.Can_Edit == true
                                               || SRR.Can_Approve1_By == true
                                               || SRR.Can_Approve2_By == true
                                               || SRR.Can_Approve3_By == true
                                               || SRR.Can_Approve4_By == true
                                               || SRR.Can_Approve5_By == true)

                            //&& e.UserID == (from SER in dataContext.SECURITY_EMPLOYEE_ROLES
                                //                join SRR in dataContext.SECURITY_ROLE_RIGHTS on SER.Role_ID equals SRR.Role_ID
                                //                where SRR.Form_ID == 209
                                //                   && (SRR.Can_View == true
                                //                   || SRR.Can_Prepare_By == true
                                //                   || SRR.Can_Change_Status_By == true
                                //                   || SRR.Can_Approve1_By == true
                                //                   || SRR.Can_Approve2_By == true
                                //                   || SRR.Can_Approve3_By == true
                                //                   || SRR.Can_Approve4_By == true
                                //                   || SRR.Can_Approve5_By == true
                                //                   || SRR.Can_Approve6_By == true
                                //                   || SRR.Can_Approve7_By == true)
                                //                   select new { SER.User_ID })
                                //                .Distinct().First().User_ID

                                            && ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                    where employeeCompany1.EmployeeID == ec.EmployeeID
                                                                    select employeeCompany1.EffectiveDate).Max()
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name };
            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);
            return SearchEmp
                .Skip(startRowIndex)
                .Take(maximumRows)
                .Distinct()
                .ToList();
        }
        public int CountPopupSearchEmployeeByRightForRecuritment(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join emp in dataContext.SECURITY_EMPLOYEE_ROLES on e.UserID equals emp.User_ID
                            join SRR in dataContext.SECURITY_ROLE_RIGHTS on emp.Role_ID equals SRR.Role_ID
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()
                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()
                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            && SRR.Form_ID == 209
                                               && (SRR.Can_View == true
                                               || SRR.Can_Prepare_By == true
                                               || SRR.Can_Change_Status_By == true
                                               || SRR.Can_Approve1_By == true
                                               || SRR.Can_Approve2_By == true
                                               || SRR.Can_Approve3_By == true
                                               || SRR.Can_Approve4_By == true
                                               || SRR.Can_Approve5_By == true
                                               || SRR.Can_Approve6_By == true
                                               || SRR.Can_Approve7_By == true)

                            //&& e.UserID == (from SER in dataContext.SECURITY_EMPLOYEE_ROLES
                                //               join SRR in dataContext.SECURITY_ROLE_RIGHTS on SER.Role_ID equals SRR.Role_ID
                                //               where SRR.Form_ID == 209
                                //                  && (SRR.Can_View == true
                                //                  || SRR.Can_Prepare_By == true
                                //                  || SRR.Can_Change_Status_By == true
                                //                  || SRR.Can_Approve1_By == true
                                //                  || SRR.Can_Approve2_By == true
                                //                  || SRR.Can_Approve3_By == true
                                //                  || SRR.Can_Approve4_By == true
                                //                  || SRR.Can_Approve5_By == true
                                //                  || SRR.Can_Approve6_By == true
                                //                  || SRR.Can_Approve7_By == true)
                                //               select new { SER.User_ID })
                                //                .Distinct().First().User_ID

                                            && ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                    where employeeCompany1.EmployeeID == ec.EmployeeID
                                                                    select employeeCompany1.EffectiveDate).Max()
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name };
            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);
            return SearchEmp
                .Count();
        }
        public object PopupSearchEmployeeByRightForLeave(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join emp in dataContext.SECURITY_EMPLOYEE_ROLES on e.UserID equals emp.User_ID
                            join SRR in dataContext.SECURITY_ROLE_RIGHTS on emp.Role_ID equals SRR.Role_ID
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()
                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()
                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            && SRR.Form_ID == 232
                                               && (SRR.Can_View == true
                                               || SRR.Can_Prepare_By == true
                                               || SRR.Can_Change_Status_By == true
                                               || SRR.Can_Edit == true
                                               || SRR.Can_Approve1_By == true
                                               || SRR.Can_Approve2_By == true
                                               || SRR.Can_Approve3_By == true)
                                            && ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                    where employeeCompany1.EmployeeID == ec.EmployeeID
                                                                    select employeeCompany1.EffectiveDate).Max()
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name };
            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);
            return SearchEmp
                .Skip(startRowIndex)
                .Take(maximumRows)
                .Distinct()
                .ToList();
        }
        public int CountPopupSearchEmployeeByRightForLeave(string name, long id, int startRowIndex, int maximumRows)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join emp in dataContext.SECURITY_EMPLOYEE_ROLES on e.UserID equals emp.User_ID
                            join SRR in dataContext.SECURITY_ROLE_RIGHTS on emp.Role_ID equals SRR.Role_ID
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            from dp in temp2.DefaultIfEmpty()
                            join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            from dm in temp3.DefaultIfEmpty()
                            join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            && SRR.Form_ID == 232
                                               && (SRR.Can_View == true
                                               || SRR.Can_Prepare_By == true
                                               || SRR.Can_Change_Status_By == true
                                               || SRR.Can_Approve1_By == true
                                               || SRR.Can_Approve2_By == true
                                               || SRR.Can_Approve3_By == true)
                                               && ec.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                       where employeeCompany1.EmployeeID == ec.EmployeeID
                                                                       select employeeCompany1.EffectiveDate).Max()
                            orderby e.FirstName, e.LastName
                            select new { e.EmployeeID, EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), dm.Name, bm.Branch_Name };
            if (!string.IsNullOrEmpty(name))
                SearchEmp = SearchEmp.Where(e => e.EmployeeName.Contains(name));
            else if (id != 0)
                SearchEmp = SearchEmp.Where(e => e.EmployeeID == id);
            return SearchEmp
                .Count();
        }
        public object GetUserInfoById(long empID, long compID)
        {
            var GetEmpPersonal = from e in dataContext.EmployeePersonalMasters
                                 where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID
                                 orderby e.FirstName, e.LastName
                                 select new { e.EmployeeID, Name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), e.FatherName, e.DOB, e.Address1, e.Address2, e.CNICNo, e.Gender, e.Religion, e.MobileNo, e.Natioinality, e.PlaceOfBirth, e.MaritalStatus, e.Email, e.PostalCode, e.IsActive };
            return GetEmpPersonal
                    .First();
        }

        public int ExistNic(string nic, int id)
        {
            var getData = from p in dataContext.EmployeePersonalMasters
                          where p.CNICNo == nic
                          select p;
            if(id != 0)
                getData = getData.Where(w => w.EmployeeID != id);

            return getData
                .Count();
        }



        //public string UpdateUserID(EmployeePersonalMaster EmployeePersonalMaster)
        //{
        //    ObjectResult<string> result;
        //    result = dbContext.SP_CMS_COMPLAINT_MASTER_INSERT(
        //    ComplaintMaster.Employee_ID,
        //    ComplaintMaster.Company_ID,
        //    ComplaintMaster.Assigned_To_Team_ID,
        //    ComplaintMaster.Problem_ID,
        //    ComplaintMaster.Problem_Description,
        //    ComplaintMaster.Occurred_Date,
        //    ComplaintMaster.Reported_Date,
        //    ComplaintMaster.Mobile,
        //    ComplaintMaster.Phone,
        //    ComplaintMaster.Email,
        //    ComplaintMaster.Fax,
        //    ComplaintMaster.Created_By_ID,
        //    ComplaintMaster.Created_Date,
        //    ComplaintMaster.Branch_ID,
        //    ComplaintMaster.Department_ID
        //        //, files
        //        );
        //    return result.SingleOrDefault();

        //}



    }
}
