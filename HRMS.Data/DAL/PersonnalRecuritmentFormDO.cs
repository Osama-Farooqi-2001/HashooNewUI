using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Data.Objects;
using System.Globalization;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class PersonnalRecuritmentFormDO
    {
        private Entities dataContext;
        public PersonnalRecuritmentFormDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public string InsertPersonnelRecruitment(PersonnelRecruitmentMaster PersonnelRecruitment, string adminMaterial, string comments, string functionalGoal, string weightage)
        {
            ObjectResult<string> result;
            result = dataContext.CreatePersonalRecruitment(PersonnelRecruitment.CompanyID,
                    PersonnelRecruitment.TransactionDate,
                    PersonnelRecruitment.JobTitle,
                    PersonnelRecruitment.Description,
                    PersonnelRecruitment.PositionForDepartmentDetailID,
                    PersonnelRecruitment.NoOfPosition,
                    PersonnelRecruitment.EmploymentStatusID,
                    PersonnelRecruitment.Duration,
                    PersonnelRecruitment.ReportingEmployeeID,
                    PersonnelRecruitment.RequiredQualification,
                    PersonnelRecruitment.RequiredExperience,
                    PersonnelRecruitment.HiringDeadline,
                    PersonnelRecruitment.HiringReason,
                    PersonnelRecruitment.SalaryFrom,
                    PersonnelRecruitment.SalaryTo,
                    PersonnelRecruitment.SalaryOffered,
                    PersonnelRecruitment.JoiningDate,
                    PersonnelRecruitment.StatusID,
                    PersonnelRecruitment.PreparedByID,
                    PersonnelRecruitment.PreparedDate,
                    PersonnelRecruitment.StatusChangedByID,
                    PersonnelRecruitment.StatusChangedDate,
                    adminMaterial,
                    comments,
                    functionalGoal,
                    weightage
                );
            return result.SingleOrDefault();
        }
        public long UpdatePersonnelRecruitment(PersonnelRecruitmentMaster PersonnelRecruitment)
        {
            int result = 0;
            try
            {
                dataContext.Entry(PersonnelRecruitment).State = System.Data.EntityState.Modified;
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
        public object GetPersonnelRecruitment(string userid, string status, int recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus, long? dept, int startRowIndex, int maximumRows)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            if (dateFrom != null && dateTo != null)
            {
                dateFrom = Convert.ToDateTime(dateFrom, ci);
                dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
            }
            var GetRecruitment = from r in dataContext.PersonnelRecruitmentMasters




                                 join deptDetail in dataContext.SetupDepartmentDetails on r.PositionForDepartmentDetailID equals deptDetail.DepartmentDetailID
                                 join deptt in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals deptt.DepartmentID
                                 join b in dataContext.SetupBranchMasters on deptDetail.BranchID equals b.BranchID






                                 join sa in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on r.TransactionID equals sa.Transaction_ID
                                 join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                                 join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
                                 join e in dataContext.EmployeePersonalMasters on r.ReportingEmployeeID equals e.EmployeeID into etemp
                                 from et in etemp.DefaultIfEmpty()
                                 join s in dataContext.EmploymentStatusMasters on r.EmploymentStatusID equals s.EmploymentStatusID into stemp
                                 from st in stemp.DefaultIfEmpty()
                                 join tid in dataContext.EmployeePersonalMasters on r.TransactionID equals tid.RecuritmentID into tidtemp
                                 from ttemp in tidtemp.DefaultIfEmpty()

                                 join preperdEmpName in dataContext.EmployeePersonalMasters on r.PreparedByID equals preperdEmpName.UserID into PreperdEmpName
                                 from preperdEmpName in PreperdEmpName.DefaultIfEmpty()

                                 where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                            where saMax.Transaction_ID == r.TransactionID
                                                            orderby saMax.Activity_Date descending
                                                            select saMax).FirstOrDefault().Activity_Date

                                 orderby r.TransactionID descending

                                 select new
                                 {
                                     r.PreparedByID,
                                     r.PRID,
                                     r.TransactionID,
                                     r.TransactionDate,
                                     r.JobTitle,
                                     r.PositionForDepartmentDetailID,
                                     deptt.DepartmentID,
                                     //dept = deptt.Name,
                                     dept = deptt.Name + " - " + b.Branch_Name,
                                     r.NoOfPosition,
                                     r.ReportingEmployeeID,
                                     reportingTo = et.FirstName + (et.MiddleName == null ? (" " + et.LastName) : (" " + et.MiddleName + " ") + et.LastName),
                                     r.EmploymentStatusID,
                                     st.EmploymentStatusName,
                                     r.SalaryFrom,
                                     r.SalaryTo,
                                     r.StatusID,
                                     r.SalaryOffered,
                                     r.JoiningDate,
                                     r.Approved3ByID,
                                     SentFrom = sa.User_ID,
                                     SendTo = sa.Sent_To,
                                     SendDate = sa.Send_Date,
                                     ttemp.RecuritmentID,
                                     SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
                                     SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName),
                                     PrePerdByName = preperdEmpName.FirstName + (preperdEmpName.MiddleName == null ? (" " + preperdEmpName.LastName) : (" " + preperdEmpName.MiddleName + " ") + preperdEmpName.LastName)
                                 };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetRecruitment = GetRecruitment.Where(r => r.SendTo == userid && r.StatusID != 3 && r.RecuritmentID == null);
                        break;
                    case "Ongoing":
                        GetRecruitment = GetRecruitment.Where(r => r.StatusID != 3 && r.RecuritmentID == null);
                        break;
                    case "Completed":
                        GetRecruitment = GetRecruitment.Where(r => r.StatusID != 3 && r.RecuritmentID != null);
                        break;
                    case "Cancelled":
                        GetRecruitment = GetRecruitment.Where(r => r.StatusID == 3);
                        break;
                }
            }
            if (recruitmentstatus != 0)
            {
                GetRecruitment = GetRecruitment.Where(r => r.StatusID == recruitmentstatus);
            }
            if (transactionid != "") GetRecruitment = GetRecruitment.Where(t => t.TransactionID.Contains(transactionid));
            if (employmentstatus != null) GetRecruitment = GetRecruitment.Where(lt => lt.EmploymentStatusID == employmentstatus);
            if (dept != null) GetRecruitment = GetRecruitment.Where(dpt => dpt.PositionForDepartmentDetailID == dept);

            if (dateFrom != null && dateTo != null)
                GetRecruitment = GetRecruitment.Where(w => (w.TransactionDate >= (dateFrom == null ? w.TransactionDate : dateFrom) && w.TransactionDate <= (dateTo == null ? w.TransactionDate : dateTo)));

            return GetRecruitment
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList().GroupBy(g => g.TransactionID).Select(s => s.First());
        }
        public int CountPersonnelRecruitment(string userid, string status, int recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus, long? dept)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            dateFrom = Convert.ToDateTime(dateFrom, ci);
            dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);

            var GetRecruitment = from r in dataContext.PersonnelRecruitmentMasters



                                 join deptDetail in dataContext.SetupDepartmentDetails on r.PositionForDepartmentDetailID equals deptDetail.DepartmentDetailID
                                 join deptt in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals deptt.DepartmentID
                                 join b in dataContext.SetupBranchMasters on deptDetail.BranchID equals b.BranchID



                                 join sa in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on r.TransactionID equals sa.Transaction_ID
                                 join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                                 join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
                                 join e in dataContext.EmployeePersonalMasters on r.ReportingEmployeeID equals e.EmployeeID into etemp
                                 from et in etemp.DefaultIfEmpty()
                                 join s in dataContext.EmploymentStatusMasters on r.EmploymentStatusID equals s.EmploymentStatusID into stemp
                                 from st in stemp.DefaultIfEmpty()
                                 join tid in dataContext.EmployeePersonalMasters on r.TransactionID equals tid.RecuritmentID into tidtemp
                                 from ttemp in tidtemp.DefaultIfEmpty()


                                 where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                            where saMax.Transaction_ID == r.TransactionID
                                                            orderby saMax.Activity_Date descending
                                                            select saMax).FirstOrDefault().Activity_Date

                                 orderby r.TransactionID descending
                                 select new
                                 {
                                     r.PreparedByID,
                                     r.PRID,
                                     r.TransactionID,
                                     r.TransactionDate,
                                     r.JobTitle,
                                     r.PositionForDepartmentDetailID,
                                     deptt.DepartmentID,
                                     //dept = deptt.Name,
                                     dept = deptt.Name + " - " + b.Branch_Name,
                                     r.NoOfPosition,
                                     r.ReportingEmployeeID,
                                     reportingTo = et.FirstName + (et.MiddleName == null ? (" " + et.LastName) : (" " + et.MiddleName + " ") + et.LastName),
                                     r.EmploymentStatusID,
                                     st.EmploymentStatusName,
                                     r.SalaryFrom,
                                     r.SalaryTo,
                                     r.StatusID,
                                     r.SalaryOffered,
                                     r.JoiningDate,
                                     r.Approved3ByID,
                                     SentFrom = sa.User_ID,
                                     SendTo = sa.Sent_To,
                                     SendDate = sa.Send_Date,
                                     ttemp.RecuritmentID,
                                     SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
                                     SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
                                 };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetRecruitment = GetRecruitment.Where(r => r.SendTo == userid && r.StatusID != 3 && r.RecuritmentID == null);
                        break;
                    case "Ongoing":
                        GetRecruitment = GetRecruitment.Where(r => r.StatusID != 3 && r.RecuritmentID == null);
                        break;
                    case "Completed":
                        GetRecruitment = GetRecruitment.Where(r => r.StatusID != 3 && r.RecuritmentID != null);
                        break;
                    case "Cancelled":
                        GetRecruitment = GetRecruitment.Where(r => r.StatusID == 3);
                        break;
                }
            }
            if (recruitmentstatus != 0)
            {
                GetRecruitment = GetRecruitment.Where(r => r.StatusID == recruitmentstatus);
            }
            if (transactionid != "") GetRecruitment = GetRecruitment.Where(t => t.TransactionID.Contains(transactionid));
            if (employmentstatus != null) GetRecruitment = GetRecruitment.Where(lt => lt.EmploymentStatusID == employmentstatus);
            if (dept != null) GetRecruitment = GetRecruitment.Where(dpt => dpt.PositionForDepartmentDetailID == dept);


            if (dateFrom != null && dateTo != null)
                GetRecruitment = GetRecruitment.Where(w => (w.TransactionDate >= (dateFrom == null ? w.TransactionDate : dateFrom) && w.TransactionDate <= (dateTo == null ? w.TransactionDate : dateTo)));

            return GetRecruitment.ToList().GroupBy(g => g.TransactionID).Select(s => s.First())
                .Count();
        }
        public PersonnelRecruitmentMaster GetPersonnelRecruitmentByID(long PersonnelRecruitmentID)
        {
            return dataContext.PersonnelRecruitmentMasters.Where(r => r.PRID == PersonnelRecruitmentID).First();
        }
        public PersonnelRecruitmentMaster GetPersonnelRecruitmentByTransactionID(string TransactionID)
        {
            return dataContext.PersonnelRecruitmentMasters.Where(r => r.TransactionID == TransactionID).FirstOrDefault();
        }
        public string GetRecrutimentSentTo(string TransactionID)
        {

            return (from r in dataContext.HR_SYSTEM_ACTIVITIES_MASTER.DefaultIfEmpty()
                    where r.Transaction_ID == TransactionID
                    orderby r.Send_Date descending
                    select r).ToList().First().Sent_To;

        }
        public object GetEmployeeState()
        {
            return (from e in dataContext.EmploymentStatusMasters
                    orderby e.EmploymentStatusName
                    select new { e.EmploymentStatusID, e.EmploymentStatusName }).ToList();
        }
        public object GetDeaprtBrnach()
        {
            return (from d in dataContext.SetupDepartmentMasters
                    join dd in dataContext.SetupDepartmentDetails on d.DepartmentID equals dd.DepartmentID
                    join b in dataContext.SetupBranchMasters on dd.BranchID equals b.BranchID
                    where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby d.Name
                    select new { DepartmentID = dd.DepartmentDetailID, dd.BranchID, dept = d.Name + " - " + b.Branch_Name }).ToList();
        }
        public object GetEmployeeDeptByUserId(string UserId)
        {
            var getDept = from employeePersonal in dataContext.EmployeePersonalMasters
                          join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                          join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                          join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

                          join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp2
                          from b in temp2.DefaultIfEmpty()
                          where employeePersonal.UserID == UserId
                          && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                               where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                               select employeeCompany1.EffectiveDate).Max()
                          select new { DepartmentID = deptDetail.DepartmentDetailID, dept = dept.Name + " - " + b.Branch_Name };
            return getDept.ToList();
        }
        public object GetAdminMaterial()
        {
            return (from d in dataContext.SetupEmployeeAdminMaterialMasters
                    orderby d.Name
                    select new { d.EmployeeAMID, d.Name }).ToList();
        }
        /////////////////////////////////////////////////////////////////////////////////Detail
        public long InsertPersonnelRecruitmentDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        {
            dataContext.SetupPersonnelRecruitmentDetails.Add(PersonnelRecruitmentDetail);
            return dataContext.SaveChanges();
        }
        public object GetPersonnelRecruitmentDetail(long PersonnelRecruitmentMasterID)
        {
            return (from r in dataContext.SetupPersonnelRecruitmentDetails
                    where r.PRID == PersonnelRecruitmentMasterID
                    select new { r.PRID, PR_AM_Detail_ID = r.PRAMDetailID, r.Comment, EmpAdminMaterial = r.EmployeeAMID }).ToList();
        }
        public string GetAdminMaterialName(long adminMaterialId)
        {
            return dataContext.SetupEmployeeAdminMaterialMasters.Where(a => a.EmployeeAMID == adminMaterialId).FirstOrDefault().Name;
        }
        public SetupPersonnelRecruitmentDetail GetPersonnelRecruitmentDetailByID(long PersonnelRecruitmentDetailByID)
        {
            return dataContext.SetupPersonnelRecruitmentDetails.Where(l => l.PRAMDetailID == PersonnelRecruitmentDetailByID).First();
        }
        public long UpdateLeaveApplicationDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        {
            int result = 0;
            try
            {
                dataContext.Entry(PersonnelRecruitmentDetail).State = System.Data.EntityState.Modified;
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
        public object DeleteAdminMaterial(long admId)
        {
            var delete = dataContext.SetupPersonnelRecruitmentDetails.First(a => a.PRAMDetailID == admId);
            dataContext.SetupPersonnelRecruitmentDetails.Remove(delete);
            dataContext.SaveChanges();
            return delete;
        }
        /////////////////////////////////////////////////////////////////////////////////Routing
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            dataContext.HR_SYSTEM_ACTIVITIES_MASTER.Add(HRsystemActivity);
            return dataContext.SaveChanges();
        }
        public object GetSystemActvityRecruitment(string TransactionID)
        {
            return (from s in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                    join j in dataContext.EmployeePersonalMasters on s.Sent_To equals j.UserID
                    where s.Transaction_ID == TransactionID
                    orderby s.Activity_Date descending
                    select new { s.Sent_Comments, s.Activity_Date, s.Activity_Type, s.Send_Date, s.User_ID, sentTo = j.UserID, SentName = j.FirstName + (j.MiddleName == null ? " " : j.MiddleName) + j.LastName }).ToList();
        }
        ////////////////////////////////////////////////////////////////////////////////cHECK rOLES
        public SECURITY_ROLE_RIGHTS GetFormRights(int FormId, string userId)
        {
            return (from r in dataContext.SECURITY_ROLE_RIGHTS
                    join e in dataContext.SECURITY_EMPLOYEE_ROLES on r.Role_ID equals e.Role_ID
                    where r.Form_ID == FormId
                    && e.User_ID == userId
                    select r).ToList().FirstOrDefault();
        }
        public object GetEmploymentLevel()
        {
            return (from EmploymentLevel in dataContext.SetupEmploymentLevelMasters
                    where EmploymentLevel.IsActive == true
                    orderby EmploymentLevel.GroupLevel
                    select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel }).ToList();
        }
        public string GetStatusByStatusID(int statusID)
        {
            return dataContext.SETUP_STATUS_MASTER.First(s => s.Status_ID == statusID).Status_Name;
        }

        public SetupPersonnelRecruitmentDetail GetAdminDetailById(long adminId)
        {
            return dataContext.SetupPersonnelRecruitmentDetails.Where(a => a.PRAMDetailID == adminId).First();
        }
        public IEnumerable<SetupPersonnelRecruitmentDetail> GetAdminMaterialDetail(long adminId)
        {
            return (from a in dataContext.SetupPersonnelRecruitmentDetails
                    where a.PRID == adminId
                    select a).ToList();
        }

        //MULTIPLE FUNCTIONAL GOAL ADD
        public long InsertFunctionalGoalDetail(HR_Personnel_Recruitment_FG_Detail functionalGoal)
        {
            int result = 0;
            try
            {
                dataContext.HR_Personnel_Recruitment_FG_Detail.Add(functionalGoal);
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
        public int UpdateFunctionalGoalDetail(HR_Personnel_Recruitment_FG_Detail functionalGoal)
        {
            int result = 0;
            try
            {
                dataContext.Entry(functionalGoal).State = System.Data.EntityState.Modified;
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
        public HR_Personnel_Recruitment_FG_Detail GetFunctionalGoalByID(long FunctionalGoalID)
        {
            return dataContext.HR_Personnel_Recruitment_FG_Detail.Where(h => h.PR_FG_Detail_ID == FunctionalGoalID).First();
        }
        public IEnumerable<HR_Personnel_Recruitment_FG_Detail> GetFunctionalGoaldetail(long FunctionalGoalID)
        {
            return dataContext.HR_Personnel_Recruitment_FG_Detail.Where(h => h.PR_ID == FunctionalGoalID).ToList();
        }
        public object DeleteFgDetail(long Id)
        {
            var query = dataContext.HR_Personnel_Recruitment_FG_Detail.First(f => f.PR_FG_Detail_ID == Id);
            dataContext.HR_Personnel_Recruitment_FG_Detail.Remove(query);
            return dataContext.SaveChanges();
        }
    }
}
