using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using System.Data.Objects;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterLeaveApplicationDO
    {
        private Entities dataContext;
        public MasterLeaveApplicationDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        //public long InsertLeaveApplication(LeaveApplicationMaster LeaveApplication)
        //{
        //    dataContext.LeaveApplicationMasters.Add(LeaveApplication);
        //    return dataContext.SaveChanges();
        //}
        public string GetLeaveApplicationSentTo(string TransactionID)
        {

            return (from r in dataContext.HR_SYSTEM_ACTIVITIES_MASTER.DefaultIfEmpty()
                    where r.Transaction_ID == TransactionID
                    orderby r.Send_Date descending
                    select r).ToList().First().Sent_To;

        }
        public LeaveApplicationMaster GetLeaveApplicationByTransactionID(string TransactionID)
        {
            return dataContext.LeaveApplicationMasters.Where(r => r.TransactionID == TransactionID).FirstOrDefault();
        }
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            dataContext.HR_SYSTEM_ACTIVITIES_MASTER.Add(HRsystemActivity);
            return dataContext.SaveChanges();
        }
        public object GetSystemActvityLeave(string TransactionID)
        {
            return (from s in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                    join j in dataContext.EmployeePersonalMasters on s.Sent_To equals j.UserID
                    where s.Transaction_ID == TransactionID
                    orderby s.Activity_Date descending
                    select new { s.Sent_Comments, s.Activity_Date, s.Activity_Type, s.Send_Date, s.User_ID, sentTo = j.UserID, SentName = j.FirstName + (j.MiddleName == null ? " " : j.MiddleName) + j.LastName }).ToList();
        }
        public string InsertLeaveApplication(LeaveApplicationMaster LeaveApplication, string empIDs, string timeIn, string timeOut)
        {
            ObjectResult<string> result;
            result = dataContext.CreateLeaveApplication(
            LeaveApplication.CompanyID,
            LeaveApplication.TransactionDate,
            LeaveApplication.EmployeeID,
            LeaveApplication.LeaveTypeID,
            LeaveApplication.LeaveStatusID,
            LeaveApplication.NoOfLeave,
            LeaveApplication.LeaveFromDate,
            LeaveApplication.LeaveToDate,
            LeaveApplication.Comment,
            LeaveApplication.ApprovalComment,
            LeaveApplication.StatusID,
            LeaveApplication.PreparedByID,
            LeaveApplication.PreparedDate,
            LeaveApplication.Modified_By_ID,
            LeaveApplication.Modified_Date,
            LeaveApplication.StatusChangedByID,
            LeaveApplication.StatusChangedDate,
            LeaveApplication.Approved1ByID,
            LeaveApplication.Approved1Date,
            LeaveApplication.Approved2ByID,
            LeaveApplication.Approved2Date,
            LeaveApplication.Approved3ByID,
            LeaveApplication.Approved3ByDate,
            LeaveApplication.Leave_ID,
            empIDs,
            timeIn,
            timeOut
                 );
            return result.SingleOrDefault();
        }
        public object GetLeaveApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            if (dateFrom != null && dateTo != null)
            {
                dateFrom = Convert.ToDateTime(dateFrom, ci);
                dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
            }
            var GetLeaveApp = from l in dataContext.LeaveApplicationMasters

                              join lt1 in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt1.LeaveTypeID into lm
                              from lt in lm.DefaultIfEmpty()

                              join e1 in dataContext.EmployeePersonalMasters on l.EmployeeID equals e1.EmployeeID into empId
                              from e in empId.DefaultIfEmpty()

                              join ls1 in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals ls1.LeaveStatusID into ltemp
                              from ls in ltemp.DefaultIfEmpty()

                              join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on l.TransactionID equals sa1.Transaction_ID into sys
                              from sa in sys.DefaultIfEmpty()

                              join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                              join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
                              join e1 in dataContext.EmployeePersonalMasters on l.PreparedByID equals e1.UserID into etemp1
                              from et1 in etemp1.DefaultIfEmpty()
                              where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                         where saMax.Transaction_ID == l.TransactionID
                                                         orderby saMax.Activity_Date descending
                                                         select saMax).FirstOrDefault().Activity_Date

                              orderby l.TransactionID descending
                              select new
                              {
                                  l.LeaveTypeID,
                                  l.LeaveApplicationID,
                                  l.TransactionID,
                                  l.TransactionDate,
                                  l.EmployeeID,
                                  name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                  lt.LeaveType,
                                  l.LeaveStatusID,
                                  ls.LeaveStatusName,
                                  l.NoOfLeave,
                                  l.LeaveFromDate,
                                  l.LeaveToDate,
                                  l.Comment,
                                  l.StatusID,
                                  l.ApprovalComment,
                                  l.Approved1Date,
                                  l.Approved2Date,
                                  l.Approved3ByDate,
                                  IsApproved1 = (l.IsApproved1 == null ? false : l.IsApproved1),
                                  IsApproved2 = (l.IsApproved2 == null ? false : l.IsApproved2),
                                  l.Approved1ByID,
                                  l.Approved2ByID,
                                  l.Approved3ByID,

                                  PrePerdByName = et1.FirstName + (et1.MiddleName == null ? (" " + et1.LastName) : (" " + et1.MiddleName + " ") + et1.LastName),
                                  SentFrom = sa.User_ID,
                                  SendTo = sa.Sent_To,
                                  SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
                                  SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName),
                                  sa.Send_Date
                              };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetLeaveApp = GetLeaveApp.Where(sa => sa.SendTo == userid && sa.Approved3ByID == null && sa.StatusID != 3);
                        break;
                    case "Ongoing":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved3ByID == null && r.StatusID != 3);
                        break;
                    case "Completed":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved3ByID != null && r.StatusID != 3);
                        break;
                    case "Cancelled":
                        GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 3);
                        break;
                }
            }
            if (leavestatus != 0)
            {
                GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == leavestatus);
            }
            //////////fawad edit
            if (transactionid != "") GetLeaveApp = GetLeaveApp.Where(t => t.TransactionID.Contains(transactionid));
            if (leavetype != null)
            {
                GetLeaveApp = GetLeaveApp.Where(lt => lt.LeaveTypeID == leavetype);
            }
            if (leavestatusmaster != null)
            {
                GetLeaveApp = GetLeaveApp.Where(ls => ls.LeaveStatusID == leavestatusmaster);
            }
            if (empployeeid != null) GetLeaveApp = GetLeaveApp.Where(eid => eid.EmployeeID == empployeeid);
            ////////////////////////////
            if (dateFrom != null && dateTo != null)
                GetLeaveApp = GetLeaveApp.Where(l => (l.LeaveFromDate >= (dateFrom == null ? l.LeaveFromDate : dateFrom) && l.LeaveToDate <= (dateTo == null ? l.LeaveToDate : dateTo)));
            return GetLeaveApp.ToList()
                .GroupBy(g => g.TransactionID).Select(s => s.First())
                .Skip(startRowIndex)
                .Take(maximumRows);
        }
        public int CountLeaveApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            var GetLeaveApp = from l in dataContext.LeaveApplicationMasters

                              join lt1 in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt1.LeaveTypeID into lm
                              from lt in lm.DefaultIfEmpty()

                              join e1 in dataContext.EmployeePersonalMasters on l.EmployeeID equals e1.EmployeeID into empId
                              from e in empId.DefaultIfEmpty()

                              join ls1 in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals ls1.LeaveStatusID into ltemp
                              from ls in ltemp.DefaultIfEmpty()

                              join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on l.TransactionID equals sa1.Transaction_ID into sys
                              from sa in sys.DefaultIfEmpty()

                              join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID

                              join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID

                              join e1 in dataContext.EmployeePersonalMasters on l.PreparedByID equals e1.UserID into etemp1
                              from et1 in etemp1.DefaultIfEmpty()

                              where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                         where saMax.Transaction_ID == l.TransactionID
                                                         orderby saMax.Activity_Date descending
                                                         select saMax).FirstOrDefault().Activity_Date

                              orderby l.TransactionDate, sa.Activity_Date descending
                              select new
                              {
                                  l.LeaveTypeID,
                                  l.LeaveApplicationID,
                                  l.TransactionID,
                                  l.TransactionDate,
                                  l.EmployeeID,
                                  name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                  lt.LeaveType,
                                  l.LeaveStatusID,
                                  ls.LeaveStatusName,
                                  l.NoOfLeave,
                                  l.LeaveFromDate,
                                  l.LeaveToDate,
                                  l.Comment,
                                  l.StatusID,
                                  l.ApprovalComment,
                                  l.Approved1Date,
                                  l.Approved2Date,
                                  l.Approved3ByDate,
                                  IsApproved1 = (l.IsApproved1 == null ? false : l.IsApproved1),
                                  IsApproved2 = (l.IsApproved2 == null ? false : l.IsApproved2),
                                  l.Approved1ByID,
                                  l.Approved2ByID,
                                  l.Approved3ByID,
                                  SentFrom = sa.User_ID,
                                  SendTo = sa.Sent_To,
                                  PrePerdByName = et1.FirstName + (et1.MiddleName == null ? (" " + et1.LastName) : (" " + et1.MiddleName + " ") + et1.LastName),
                                  SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
                                  SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
                              };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetLeaveApp = GetLeaveApp.Where(sa => sa.SendTo == userid && sa.Approved3ByID == null);
                        break;
                    case "Ongoing":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved3ByID == null && r.StatusID != 3);
                        break;
                    case "Completed":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved3ByID != null && r.StatusID != 3);
                        break;
                    case "Cancelled":
                        GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 3);
                        break;
                }
            }
            if (leavestatus != 0)
            {
                GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == leavestatus);
            }
            //////////fawad edit
            if (transactionid != "") GetLeaveApp = GetLeaveApp.Where(t => t.TransactionID.Contains(transactionid));
            if (leavetype != null)
            {


                GetLeaveApp = GetLeaveApp.Where(lt => lt.LeaveTypeID == leavetype);
            }
            if (leavestatusmaster != null)
            {
                GetLeaveApp = GetLeaveApp.Where(ls => ls.LeaveStatusID == leavestatusmaster);
            }
            if (empployeeid != null) GetLeaveApp = GetLeaveApp.Where(eid => eid.EmployeeID == empployeeid);
            ////////////////////////////

            if (dateFrom != null && dateTo != null)
                GetLeaveApp = GetLeaveApp.Where(l => (l.LeaveFromDate >= (dateFrom == null ? l.LeaveFromDate : dateFrom) && l.LeaveToDate <= (dateTo == null ? l.LeaveToDate : dateTo)));
            return GetLeaveApp
                  .Count();
        }
        public LeaveApplicationMaster GetLeaveApplicationByID(long LeaveApplicationID)
        {
            return dataContext.LeaveApplicationMasters.Where(l => l.LeaveApplicationID == LeaveApplicationID).First();
        }
        public long UpdateLeaveApplication(LeaveApplicationMaster LeaveApplication)
        {
            int result = 0;
            try
            {
                dataContext.Entry(LeaveApplication).State = System.Data.EntityState.Modified;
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
        public object GetLeaveStatus()
        {
            return (from ls in dataContext.SetupLeaveStatusMasters
                    orderby ls.LeaveStatusName
                    select new { ls.LeaveStatusID, ls.LeaveStatusName }).ToList();
        }
        public object GetTransactionIDs()
        {
            return (from t in dataContext.LeaveApplicationMasters
                    orderby t.TransactionID descending
                    select new { t.LeaveApplicationID, t.TransactionID }).ToList();
        }
        public object GetLeaveType()
        {
            return (from lt in dataContext.SetupLeaveTypeMasters
                    where lt.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby lt.LeaveType ascending
                    select new { lt.LeaveTypeID, lt.LeaveType }).ToList();
        }
        public string GetLeaveStatusByID(int LeaveStatusID)
        {
            return dataContext.SetupLeaveStatusMasters.Where(l => l.LeaveStatusID == LeaveStatusID).FirstOrDefault().LeaveStatusName;
        }
        //Detail
        public long InsertLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        {
            dataContext.LeaveApplicationDetails.Add(LeaveApplicationDetail);
            return dataContext.SaveChanges();
        }
        public object GetLeaveApplicationDetail(long LeaveApplicationMasterID)
        {
            return (from l in dataContext.LeaveApplicationDetails
                    where l.LeaveApplicationID == LeaveApplicationMasterID
                    select new { l.LeaveApplicationID, l.LeaveApplicationDetailID, Time_In = l.TimeIn, Time_Out = l.TimeOut, Leave_Application_WOH_Detail_ID = l.LeaveApplicationDetailID }).ToList();
        }
        public LeaveApplicationDetail GetLeaveApplicationDetailByID(long LeaveApplicationDetailByID)
        {
            return dataContext.LeaveApplicationDetails.Where(l => l.LeaveApplicationDetailID == LeaveApplicationDetailByID).First();
        }
        public long UpdateLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        {
            int result = 0;
            try
            {
                dataContext.Entry(LeaveApplicationDetail).State = System.Data.EntityState.Modified;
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
        public HRSetupLeaveEntitleDetail GetEntitledLeaveCount(long employeeId, long leaveType, DateTime applyDates)
        {
            var leavePolicy = (from lt in dataContext.SetupLeaveMasters
                               join ltd in dataContext.HRSetupLeaveEntitleDetails on lt.LeaveID equals ltd.Leave_ID
                               where ltd.Leave_Type_ID == leaveType
                               && lt.LeaveID == (from l in dataContext.SetupLeaveEmployeeDetails
                                                 where l.EmployeeID == employeeId
                                                 && l.EffectiveDate == (from l1 in dataContext.SetupLeaveEmployeeDetails
                                                                        where l.EmployeeID == employeeId && l1.EffectiveDate <= applyDates
                                                                        select l1.EffectiveDate).Max()
                                                 select l.LeaveID).FirstOrDefault()
                               select ltd);
            return leavePolicy.SingleOrDefault();
        }
        public string GetLeavesCountByEmployeeID(LeaveApplicationMaster LeaveAppMaster)
        {
            var result = dataContext.GetRemainingLeavesByEmployeeId(
                  LeaveAppMaster.EmployeeID,
                  LeaveAppMaster.LeaveTypeID,
                  LeaveAppMaster.LeaveFromDate,
                  LeaveAppMaster.CompanyID,
                  LeaveAppMaster.TransactionID
                  );
            return result
                .SingleOrDefault();
        }
        public object DeleteLeaveDetail(long Id)
        {
            var delete = dataContext.LeaveApplicationDetails.First(a => a.LeaveApplicationDetailID == Id);
            dataContext.LeaveApplicationDetails.Remove(delete);
            dataContext.SaveChanges();
            return delete;
        }
        //public int GetAvailedLeaveCount(long employeeId, long leaveType, DateTime applyDates)
        //{
        //    return from l in dataContext.LeaveApplicationMasters
        //           where l.Approved3ByID != null && l.StatusID != 2
        //                                          && l.LeaveID == (from l in dataContext.SetupLeaveEmployeeDetails
        //                                        where l.EmployeeID == employeeId
        //                                        && l.EffectiveDate == (from l1 in dataContext.SetupLeaveEmployeeDetails
        //                                                               where l.EmployeeID == employeeId && l1.EffectiveDate <= applyDates
        //                                                               select l1.EffectiveDate).Max()
        //                                        select l.LeaveID).FirstOrDefault()

        //}

        //public string GetEmployeeDeptByEmpId(long EmpId)
        //{
        //    var getDept = from employeePersonal in dataContext.EmployeePersonalMasters
        //                  join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
        //                  join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
        //                  join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

        //                  join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp2
        //                  from b in temp2.DefaultIfEmpty()
        //                  join businessUnit in dataContext.SetupBusinessUnitMasters on dept.BusinessUnitID equals businessUnit.BusinessUnitID into temp3
        //                  from bu in temp3.DefaultIfEmpty()
        //                  where employeeCompany.EmployeeID == EmpId
        //                  && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
        //                                                       where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
        //                                                       select employeeCompany1.EffectiveDate).Max()
        //                  select new { Department = dept.Name + (bu.BusinessUnitName == null ? (" - " + b.Branch_Name) : (" - " + bu.BusinessUnitName + " - ") + b.Branch_Name) };
        //    return getDept.First().Department;

        //}
        public IEnumerable<HR_Leave_Application_Emp_Detail> GetDetailByTransactionID(string TransactionID)
        {
            return (from t in dataContext.HR_Leave_Application_Emp_Detail
                    join j in dataContext.LeaveApplicationMasters on t.Leave_Application_ID equals j.LeaveApplicationID
                    join e in dataContext.EmployeePersonalMasters on t.Employee_ID equals e.EmployeeID
                    where j.TransactionID == TransactionID
                    orderby e.FirstName, e.LastName
                    select t).ToList();
        }
        public IEnumerable<HR_Leave_Application_Emp_Detail> GetDetailByMasterId(long LeaveAppID)
        {
            return (from t in dataContext.HR_Leave_Application_Emp_Detail
                    join e in dataContext.EmployeePersonalMasters on t.Employee_ID equals e.EmployeeID
                    where t.Leave_Application_ID == LeaveAppID
                    orderby e.FirstName, e.LastName
                    select t).ToList();
        }
        public long InsertLeaveEmpDetail(HR_Leave_Application_Emp_Detail empTrainingRequestDetail)
        {
            dataContext.HR_Leave_Application_Emp_Detail.Add(empTrainingRequestDetail);
            int result = dataContext.SaveChanges();
            return result != 0 ? empTrainingRequestDetail.Leave_Application_Emp_Detail_ID : result;
        }
        public long UpdateLeaveEmpDetail(HR_Leave_Application_Emp_Detail empTrainingRequestDetail)
        {
            int result = 0;
            try
            {
                dataContext.Entry(empTrainingRequestDetail).State = System.Data.EntityState.Modified;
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
        public HR_Leave_Application_Emp_Detail GetLeaveEmpDetailByID(long tDetailID)
        {
            return dataContext.HR_Leave_Application_Emp_Detail.Where(t => t.Leave_Application_Emp_Detail_ID == tDetailID).First();
        }
        public string GetEmployeeNameByEmpId(long EmpId)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == EmpId).Select(s => new { EmployeeName = s.FirstName + (s.MiddleName == null ? (" " + s.LastName) : (" " + s.MiddleName + " ") + s.LastName) }).FirstOrDefault().EmployeeName;
        }
        public string GetEmpDeptByEmpId(long EmpId)
        {
            var getDept = from employeePersonal in dataContext.EmployeePersonalMasters
                          join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                          join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                          join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                          join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp2
                          from b in temp2.DefaultIfEmpty()
                          where employeeCompany.EmployeeID == EmpId
                          && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                               where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                               select employeeCompany1.EffectiveDate).Max()
                          select new { Department = dept.Name + "-" + b.Branch_Name };
            return getDept.FirstOrDefault().Department;

        }
        public string GetEmployeeDeptByEmpId(long EmpId)
        {
            var getDept = from employeePersonal in dataContext.EmployeePersonalMasters
                          join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                          join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                          join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                          join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp2
                          from b in temp2.DefaultIfEmpty()
                          where employeeCompany.EmployeeID == EmpId
                          && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                               where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                               select employeeCompany1.EffectiveDate).Max()
                          select new { Department = dept.Name + (b.Branch_Name == null ? " " : (" - " + b.Branch_Name)) };
            return getDept.FirstOrDefault().Department;
        }
        public object DeleteLeaveEmpDetail(long Id)
        {
            var query = dataContext.HR_Leave_Application_Emp_Detail.First(e => e.Leave_Application_Emp_Detail_ID == Id);
            dataContext.HR_Leave_Application_Emp_Detail.Remove(query);
            return dataContext.SaveChanges();
        }
        public long InsertHRLeaveEmployeeOtherDetail(HR_Setup_Leave_Employee_Other_Detail HRLeaveEmployeeOtherDetail)
        {
            int result = 0;
            try
            {
                dataContext.HR_Setup_Leave_Employee_Other_Detail.Add(HRLeaveEmployeeOtherDetail);
                return dataContext.SaveChanges();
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
        public string GetStatusByStatusID(int statusID)
        {
            return dataContext.SETUP_STATUS_MASTER.First(s => s.Status_ID == statusID).Status_Name;
        }
        public string UpdateLeaveApplicationOtherDetailStatus(long? LeaveApplicationID, int status)
        {
            ObjectResult<string> result;

            result = dataContext.UpdateLeaveApplicationOtherDetailStatus(LeaveApplicationID, status);
            return result.SingleOrDefault();
        }

        public LeaveApplicationDetail GetLPdetailByID(long LPDetailID)
        {
            return dataContext.LeaveApplicationDetails.Where(l => l.LeaveApplicationDetailID == LPDetailID).First();
        }
        public IEnumerable<LeaveApplicationDetail> GetWorkOnHildayDetail(long workOnHolidayId)
        {
            return (from a in dataContext.LeaveApplicationDetails
                    where a.LeaveApplicationID == workOnHolidayId
                    select a).ToList();
        }
    }
}
