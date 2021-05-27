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
    public class PFLoanRequestFormDO
    {
        private Entities dataContext;
        public PFLoanRequestFormDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public string InsertPFLoanRequest(HR_PF_Loan_Application PFLoanRequest)
        {
            ObjectResult<string> result;
            result = dataContext.CreatePFLoanApplication(
                    PFLoanRequest.Employee_ID,
                     PFLoanRequest.Company_ID,
                    PFLoanRequest.Purpose,
                    PFLoanRequest.Prepared_By_ID,
                    PFLoanRequest.Prepared_Date,
                    PFLoanRequest.Loan_Amount,
                    PFLoanRequest.Pay_Back_Month,
                    PFLoanRequest.Comment,
                    PFLoanRequest.PF_Outstanding_Loan_Amount,
                    PFLoanRequest.Last_Settlement_Date,
                    PFLoanRequest.PF_Balance_Amount,
                    PFLoanRequest.Status_ID,
                    PFLoanRequest.Loan_Approved_Amount,
                    PFLoanRequest.Pay_Back_Month_Decided,
                    PFLoanRequest.Amount_Monthly_Installment

                );
            return result.SingleOrDefault();
        }
        public long UpdatePFLoan(HR_PF_Loan_Application PFLoan)
        {
            int result = 0;
            try
            {
                dataContext.Entry(PFLoan).State = System.Data.EntityState.Modified;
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
        //public object GetPersonnelRecruitment(string userid, string status, string recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus, long? dept, int startRowIndex, int maximumRows)
        //{
        //    CultureInfo ci = new CultureInfo("en-GB");
        //    if (dateFrom != null && dateTo != null)
        //    {
        //        dateFrom = Convert.ToDateTime(dateFrom, ci);
        //        dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
        //    }

        //    var GetRecruitment = from r in dataContext.PersonnelRecruitmentMasters

        //                         join deptDetail in dataContext.SetupDepartmentDetails on r.PositionForDepartmentDetailID equals deptDetail.DepartmentDetailID
        //                         join deptt in dataContext.SetupDepartmentMasters on deptDetail.DepartmentDetailID equals deptt.DepartmentID
        //                         join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID

        //                         join d in dataContext.SetupDepartmentMasters on r.PositionForDepartmentDetailID equals d.DepartmentID
        //                         join sa in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on r.TransactionID equals sa.Transaction_ID
        //                         join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
        //                         join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
        //                         join e in dataContext.EmployeePersonalMasters on r.ReportingEmployeeID equals e.EmployeeID into etemp
        //                         from et in etemp.DefaultIfEmpty()
        //                         join s in dataContext.EmploymentStatusMasters on r.EmploymentStatusID equals s.EmploymentStatusID into stemp
        //                         from st in stemp.DefaultIfEmpty()
        //                         join tid in dataContext.EmployeePersonalMasters on r.TransactionID equals tid.RecuritmentID into tidtemp
        //                         from ttemp in tidtemp.DefaultIfEmpty()

        //                         where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
        //                                                    where saMax.Transaction_ID == r.TransactionID
        //                                                    orderby saMax.Activity_Date descending
        //                                                    select saMax).FirstOrDefault().Activity_Date

        //                         orderby r.TransactionID descending

        //                         select new
        //                         {
        //                             r.PreparedByID,
        //                             r.PRID,
        //                             r.TransactionID,
        //                             r.TransactionDate,
        //                             r.JobTitle,
        //                             r.PositionForDepartmentDetailID,
        //                             dept = d.Name,
        //                             r.NoOfPosition,
        //                             r.ReportingEmployeeID,
        //                             reportingTo = et.FirstName + (et.MiddleName == null ? (" " + et.LastName) : (" " + et.MiddleName + " ") + et.LastName),
        //                             r.EmploymentStatusID,
        //                             st.EmploymentStatusName,
        //                             r.SalaryFrom,
        //                             r.SalaryTo,
        //                             r.StatusID,
        //                             r.SalaryOffered,
        //                             r.JoiningDate,
        //                             r.Approved3ByID,
        //                             SentFrom = sa.User_ID,
        //                             SendTo = sa.Sent_To,
        //                             SendDate = sa.Send_Date,
        //                             ttemp.RecuritmentID,
        //                             SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
        //                             SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
        //                         };
        //    if (status != string.Empty)
        //    {
        //        switch (status)
        //        {
        //            case "Action Item":
        //                GetRecruitment = GetRecruitment.Where(r => r.SendTo == userid && r.StatusID != 0 && r.RecuritmentID == null);
        //                break;
        //            case "Ongoing":
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID != 0 && r.RecuritmentID == null);
        //                //GetRecruitment = GetRecruitment.Where(r => r.Approved3ByID == null && r.StatusID != 0 && r.RecuritmentID == null );
        //                break;
        //            case "Completed":
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID != 0 && r.RecuritmentID != null);
        //                break;
        //            case "Cancelled":
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 0);
        //                break;
        //        }
        //    }
        //    if (recruitmentstatus != string.Empty)
        //    {
        //        switch (recruitmentstatus)
        //        {
        //            case "2": // Active
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 2);
        //                break;
        //            case "1": // Hold
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 1);
        //                break;
        //            case "0": // Cancel
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 0);
        //                break;
        //        }
        //    }
        //    //////////fawad edit
        //    if (transactionid != "") GetRecruitment = GetRecruitment.Where(t => t.TransactionID.Contains(transactionid));
        //    if (employmentstatus != null) GetRecruitment = GetRecruitment.Where(lt => lt.EmploymentStatusID == employmentstatus);
        //    if (dept != null) GetRecruitment = GetRecruitment.Where(dpt => dpt.PositionForDepartmentDetailID == dept);

        //    if (dateFrom != null && dateTo != null)
        //        GetRecruitment = GetRecruitment.Where(w => (w.TransactionDate >= (dateFrom == null ? w.TransactionDate : dateFrom) && w.TransactionDate <= (dateTo == null ? w.TransactionDate : dateTo)));

        //    return GetRecruitment
        //        .Skip(startRowIndex)
        //        .Take(maximumRows)
        //        .ToList().GroupBy(g => g.TransactionID).Select(s => s.First());
        //}
        //public int CountPersonnelRecruitment(string userid, string status, string recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus, long? dept)
        //{
        //    CultureInfo ci = new CultureInfo("en-GB");
        //    dateFrom = Convert.ToDateTime(dateFrom, ci);
        //    dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);

        //    var GetRecruitment = from r in dataContext.PersonnelRecruitmentMasters

        //                         join deptDetail in dataContext.SetupDepartmentDetails on r.PositionForDepartmentDetailID equals deptDetail.DepartmentDetailID
        //                         join deptt in dataContext.SetupDepartmentMasters on deptDetail.DepartmentDetailID equals deptt.DepartmentID
        //                         join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID

        //                         join d in dataContext.SetupDepartmentMasters on r.PositionForDepartmentDetailID equals d.DepartmentID
        //                         join sa in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on r.TransactionID equals sa.Transaction_ID
        //                         join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
        //                         join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
        //                         join e in dataContext.EmployeePersonalMasters on r.ReportingEmployeeID equals e.EmployeeID into etemp
        //                         from et in etemp.DefaultIfEmpty()
        //                         join s in dataContext.EmploymentStatusMasters on r.EmploymentStatusID equals s.EmploymentStatusID into stemp
        //                         from st in stemp.DefaultIfEmpty()
        //                         join tid in dataContext.EmployeePersonalMasters on r.TransactionID equals tid.RecuritmentID into tidtemp
        //                         from ttemp in tidtemp.DefaultIfEmpty()


        //                         where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
        //                                                    where saMax.Transaction_ID == r.TransactionID
        //                                                    orderby saMax.Activity_Date descending
        //                                                    select saMax).FirstOrDefault().Activity_Date

        //                         orderby r.TransactionID descending
        //                         select new
        //                         {
        //                             r.PreparedByID,
        //                             r.PRID,
        //                             r.TransactionID,
        //                             r.TransactionDate,
        //                             r.JobTitle,
        //                             r.PositionForDepartmentDetailID,
        //                             dept = d.Name,
        //                             r.NoOfPosition,
        //                             r.ReportingEmployeeID,
        //                             reportingTo = et.FirstName + (et.MiddleName == null ? (" " + et.LastName) : (" " + et.MiddleName + " ") + et.LastName),
        //                             r.EmploymentStatusID,
        //                             st.EmploymentStatusName,
        //                             r.SalaryFrom,
        //                             r.SalaryTo,
        //                             r.StatusID,
        //                             r.SalaryOffered,
        //                             r.JoiningDate,
        //                             r.Approved3ByID,
        //                             SentFrom = sa.User_ID,
        //                             SendTo = sa.Sent_To,
        //                             SendDate = sa.Send_Date,
        //                             ttemp.RecuritmentID,
        //                             SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
        //                             SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
        //                         };
        //    if (status != string.Empty)
        //    {
        //        switch (status)
        //        {
        //            case "Action Item":
        //                GetRecruitment = GetRecruitment.Where(r => r.SendTo == userid && r.StatusID != 0 && r.RecuritmentID == null);
        //                break;
        //            case "Ongoing":
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID != 0 && r.RecuritmentID == null);
        //                //GetRecruitment = GetRecruitment.Where(r => r.Approved3ByID == null && r.StatusID != 0 && r.RecuritmentID == null );
        //                break;
        //            case "Completed":
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID != 0 && r.RecuritmentID != null);
        //                break;
        //            case "Cancelled":
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 0);
        //                break;
        //        }
        //    }
        //    if (recruitmentstatus != string.Empty)
        //    {
        //        switch (status)
        //        {
        //            case "2": // Active
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 2);
        //                break;
        //            case "1": // Hold
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 1);
        //                break;
        //            case "0": // Cancel
        //                GetRecruitment = GetRecruitment.Where(r => r.StatusID == 0);
        //                break;
        //        }
        //    }
        //    //////////fawad edit
        //    if (transactionid != "") GetRecruitment = GetRecruitment.Where(t => t.TransactionID.Contains(transactionid));
        //    if (employmentstatus != null) GetRecruitment = GetRecruitment.Where(lt => lt.EmploymentStatusID == employmentstatus);
        //    if (dept != null) GetRecruitment = GetRecruitment.Where(dpt => dpt.PositionForDepartmentDetailID == dept);


        //    if (dateFrom != null && dateTo != null)
        //        GetRecruitment = GetRecruitment.Where(w => (w.TransactionDate >= (dateFrom == null ? w.TransactionDate : dateFrom) && w.TransactionDate <= (dateTo == null ? w.TransactionDate : dateTo)));

        //    return GetRecruitment.ToList().GroupBy(g => g.TransactionID).Select(s => s.First())
        //        .Count();
        //}
        public HR_PF_Loan_Application GetPFLoanByID(long PFLoanID)
        {
            return dataContext.HR_PF_Loan_Application.Where(p => p.PF_Loan_Application_ID == PFLoanID).First();
        }
        public HR_PF_Loan_Application GetPFLoanByTransactionID(string TransactionID)
        {
            return dataContext.HR_PF_Loan_Application.Where(r => r.Transaction_ID == TransactionID).FirstOrDefault();


            //var GetRecruitment = from r in dataContext.PersonnelRecruitmentMasters
            //                     join d in dataContext.SetupDepartmentMasters on r.PositionForDepartmentDetailID equals d.DepartmentID
            //                     join sa in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on r.TransactionID equals sa.Transaction_ID
            //                     join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
            //                     join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
            //                     join e in dataContext.EmployeePersonalMasters on r.ReportingEmployeeID equals e.EmployeeID into etemp
            //                     from et in etemp.DefaultIfEmpty()
            //                     join s in dataContext.EmploymentStatusMasters on r.EmploymentStatusID equals s.EmploymentStatusID into stemp
            //                     from st in stemp.DefaultIfEmpty()
            //                     where r.TransactionID == TransactionID
            //                     orderby r.TransactionDate, sa.Activity_Date descending
            //                     select new
            //                     {
            //                         r.PRID,
            //                         r.TransactionID,
            //                         r.TransactionDate,
            //                         r.JobTitle,
            //                         r.PositionForDepartmentDetailID,
            //                         dept = d.Name,
            //                         r.NoOfPosition,
            //                         r.ReportingEmployeeID,
            //                         reportingTo = et.FirstName + (et.MiddleName == null ? (" " + et.LastName) : (" " + et.MiddleName + " ") + et.LastName),
            //                         r.EmploymentStatusID,
            //                         st.EmploymentStatusName,
            //                         r.SalaryFrom,
            //                         r.SalaryTo,
            //                         r.StatusID,
            //                         r.SalaryOffered,
            //                         r.JoiningDate,
            //                         r.Approved3ByID,
            //                         SentFrom = sa.User_ID,
            //                         SendTo = sa.Sent_To,
            //                         SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
            //                         SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
            //                     };

            //return GetRecruitment.FirstOrDefault();



        }
        public string GetPFLoanSentTo(string TransactionID)
        {

            return (from r in dataContext.HR_SYSTEM_ACTIVITIES_MASTER.DefaultIfEmpty()
                    where r.Transaction_ID == TransactionID
                    orderby r.Send_Date descending
                    select r).ToList().First().Sent_To;

        }
        //public object GetEmployeeState()
        //{
        //    return (from e in dataContext.EmploymentStatusMasters
        //            orderby e.EmploymentStatusName
        //            select new { e.EmploymentStatusID, e.EmploymentStatusName }).ToList();
        //}
        //public object GetDeaprtBrnach()
        //{
        //    return (from d in dataContext.SetupDepartmentMasters
        //            join dd in dataContext.SetupDepartmentDetails on d.DepartmentID equals dd.DepartmentID
        //            join b in dataContext.SetupBranchMasters on dd.BranchID equals b.BranchID
        //            where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
        //            orderby d.Name
        //            select new { d.DepartmentID, dd.BranchID, dept = d.Name + " - " + b.Branch_Name }).ToList();
        //}
        //public object GetAdminMaterial()
        //{
        //    return (from d in dataContext.SetupEmployeeAdminMaterialMasters
        //            orderby d.Name
        //            select new { d.EmployeeAMID, d.Name }).ToList();
        //}
        ///////////////////////////////////////////////////////////////////////////////////Detail
        //public long InsertPersonnelRecruitmentDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        //{
        //    dataContext.SetupPersonnelRecruitmentDetails.Add(PersonnelRecruitmentDetail);
        //    return dataContext.SaveChanges();
        //}
        //public object GetPersonnelRecruitmentDetail(long PersonnelRecruitmentMasterID)
        //{
        //    return (from r in dataContext.SetupPersonnelRecruitmentDetails
        //            join j in dataContext.SetupEmployeeAdminMaterialMasters on r.EmployeeAMID equals j.EmployeeAMID
        //            where r.PRID == PersonnelRecruitmentMasterID
        //            select new { r.PRID, r.PRAMDetailID, r.Comment, r.EmployeeAMID, j.Name }).ToList();
        //}
        //public SetupPersonnelRecruitmentDetail GetPersonnelRecruitmentDetailByID(long PersonnelRecruitmentDetailByID)
        //{
        //    return dataContext.SetupPersonnelRecruitmentDetails.Where(l => l.PRAMDetailID == PersonnelRecruitmentDetailByID).First();
        //}
        //public long UpdateLeaveApplicationDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        //{
        //    int result = 0;
        //    try
        //    {
        //        dataContext.Entry(PersonnelRecruitmentDetail).State = System.Data.EntityState.Modified;
        //        result = dataContext.SaveChanges();
        //    }
        //    catch (System.Data.Entity.Validation.DbEntityValidationException dex)
        //    {
        //        foreach (var validationerrors in dex.EntityValidationErrors)
        //        {
        //            foreach (var validationerror in validationerrors.ValidationErrors)
        //            {
        //                string error;
        //                error = string.Concat(validationerror.PropertyName, validationerror.ErrorMessage);
        //            }
        //        }
        //    }
        //    return result;

        //}
        //public object DeleteAdminMaterial(long admId) 
        //{
        //    var delete = dataContext.SetupPersonnelRecruitmentDetails.First(a=> a.PRAMDetailID == admId);
        //    dataContext.SetupPersonnelRecruitmentDetails.Remove(delete);
        //    dataContext.SaveChanges();
        //    return delete;
        //}
        ///////////////////////////////////////////////////////////////////////////////////Routing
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
        //////////////////////////////////////////////////////////////////////////////////cHECK rOLES
        //public SECURITY_ROLE_RIGHTS GetFormRights(int FormId, string userId)
        //{
        //    return (from r in dataContext.SECURITY_ROLE_RIGHTS
        //            join e in dataContext.SECURITY_EMPLOYEE_ROLES on r.Role_ID equals e.Role_ID
        //            where r.Form_ID == FormId
        //            && e.User_ID == userId
        //            select r).ToList().FirstOrDefault();
        //}
        //public object GetEmploymentLevel()
        //{
        //    return (from EmploymentLevel in dataContext.SetupEmploymentLevelMasters
        //            where EmploymentLevel.IsActive == true
        //            orderby EmploymentLevel.GroupLevel
        //            select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel }).ToList();
        //}

        //public HR_PF_Loan_Application GetPFLoanByID(long PFID)
        //{
        //    return dataContext.HR_PF_Loan_Application.Where(r => r.PF_Loan_Application_ID == PFID).First();
        //}
        public object GetEmployeeDeptByID(long empID)
        {
            return (from employeePersonal in dataContext.EmployeePersonalMasters
                    join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID

                    join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                    join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

                    join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp4
                    from branch in temp4.DefaultIfEmpty()

                    where employeePersonal.IsActive == true
                    && employeeCompany.EmployeeID == empID
                    && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                         where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                         select employeeCompany1.EffectiveDate).Max()
                    orderby employeePersonal.FirstName + employeePersonal.LastName
                    select new
                    {
                        Department = dept.Name + "-" + branch.Branch_Name
                    }).SingleOrDefault().Department;

        }
        public object GetJoiningDateByID(long empID)
        {
            return (from employeeState in dataContext.SetupEmployeeStateMasters
                    where employeeState.EmployeeID == empID
                    select new
                    {
                        JoiningDate = employeeState.JoiningDate
                    }).SingleOrDefault().JoiningDate.ToShortDateString();

        }
        public object PopupSearchEmployeeByRightGeneral(string name)
        {
            var SearchEmp = from e in dataContext.EmployeePersonalMasters
                            join emp in dataContext.SECURITY_EMPLOYEE_ROLES on e.UserID equals emp.User_ID
                            join SRR in dataContext.SECURITY_ROLE_RIGHTS on emp.Role_ID equals SRR.Role_ID
                            join employeeCompany in dataContext.SetupEmployeeCompanyMasters on e.EmployeeID equals employeeCompany.EmployeeID into temp1
                            from ec in temp1.DefaultIfEmpty()
                            //join deptDetail in dataContext.SetupDepartmentDetails on ec.DepartmentDetailID equals deptDetail.DepartmentDetailID into temp2
                            //from dp in temp2.DefaultIfEmpty()
                            //join dept in dataContext.SetupDepartmentMasters on dp.DepartmentID equals dept.DepartmentID into temp3
                            //from dm in temp3.DefaultIfEmpty()
                            //join branch in dataContext.SetupBranchMasters on dp.BranchID equals branch.BranchID into temp4
                            //from bm in temp4.DefaultIfEmpty()
                            where e.IsActive == true
                            && (e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName)).Contains(name)
                            //&& SRR.Form_ID == formid // formID //232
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
                            select new
                            {
                                e.EmployeeID,
                                EmployeeName = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName)
                            };

            return SearchEmp
                .Distinct()
                .ToList();
        }
        public int CountPopupSearchEmployeeByRightGeneral(string name, long id, int startRowIndex, int maximumRows, int formid)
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
                            && SRR.Form_ID == formid //fid 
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



    }
}
