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
    public class PFLoanListDO
    {
        private Entities dataContext;
        public PFLoanListDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        ////public long InsertLeaveApplication(LeaveApplicationMaster LeaveApplication)
        ////{
        ////    dataContext.LeaveApplicationMasters.Add(LeaveApplication);
        ////    return dataContext.SaveChanges();
        ////}
        //public string GetLeaveApplicationSentTo(string TransactionID)
        //{

        //    return (from r in dataContext.HR_SYSTEM_ACTIVITIES_MASTER.DefaultIfEmpty()
        //            where r.Transaction_ID == TransactionID
        //            orderby r.Send_Date descending
        //            select r).ToList().First().Sent_To;

        //}
        //public LeaveApplicationMaster GetLeaveApplicationByTransactionID(string TransactionID)
        //{
        //    return dataContext.LeaveApplicationMasters.Where(r => r.TransactionID == TransactionID).FirstOrDefault();
        //}
        //public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        //{
        //    dataContext.HR_SYSTEM_ACTIVITIES_MASTER.Add(HRsystemActivity);
        //    return dataContext.SaveChanges();
        //}
        //public object GetSystemActvityLeave(string TransactionID)
        //{
        //    return (from s in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
        //            join j in dataContext.EmployeePersonalMasters on s.Sent_To equals j.UserID
        //            where s.Transaction_ID == TransactionID
        //            orderby s.Activity_Date descending
        //            select new { s.Sent_Comments, s.Activity_Date, s.Activity_Type, s.Send_Date, s.User_ID, sentTo = j.UserID, SentName = j.FirstName + (j.MiddleName == null ? " " : j.MiddleName) + j.LastName }).ToList();
        //}
        //public string InsertLeaveApplication(LeaveApplicationMaster LeaveApplication)
        //{
        //    ObjectResult<string> result;
        //    result = dataContext.CreateLeaveApplication(

        //   LeaveApplication.CompanyID,
        //   LeaveApplication.TransactionDate,
        //   LeaveApplication.EmployeeID,
        //   LeaveApplication.LeaveTypeID,
        //   LeaveApplication.LeaveStatusID,
        //   LeaveApplication.NoOfLeave,
        //   LeaveApplication.LeaveFromDate,
        //   LeaveApplication.LeaveToDate,
        //   LeaveApplication.Comment,
        //   LeaveApplication.StandByEmployeeID,
        //   LeaveApplication.ApprovalComment,
        //   LeaveApplication.StatusID,
        //   LeaveApplication.PreparedByID,
        //   LeaveApplication.PreparedDate,
        //   LeaveApplication.Modified_By_ID,
        //   LeaveApplication.Modified_Date,
        //   LeaveApplication.StatusChangedByID,
        //   LeaveApplication.StatusChangedDate,
        //   LeaveApplication.Approved1ByID,
        //   LeaveApplication.Approved1Date,
        //   LeaveApplication.Approved2ByID,
        //   LeaveApplication.Approved2Date,
        //   LeaveApplication.Approved3ByID,
        //   LeaveApplication.Approved3ByDate,
        //   LeaveApplication.Leave_ID
        //        );
        //    return result.SingleOrDefault();
        //}
        ////public object GetLoanApplication(int startRowIndex, int maximumRows)
        ////{
        ////    var GetLeaveApp = from l in dataContext.LeaveApplicationMasters
        ////                      join lt in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt.LeaveTypeID
        ////                      join e in dataContext.EmployeePersonalMasters on l.EmployeeID equals e.EmployeeID
        ////                      join s in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals s.EmployeeID
        ////                      join ls in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals ls.LeaveStatusID
        ////                      orderby l.TransactionDate
        ////                      select new
        ////                      {
        ////                          l.LeaveApplicationID,
        ////                          l.TransactionID,
        ////                          l.TransactionDate,
        ////                          l.EmployeeID,
        ////                          name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
        ////                          lt.LeaveType,
        ////                          l.LeaveStatusID,
        ////                          ls.LeaveStatusName,
        ////                          l.NoOfLeave,
        ////                          l.LeaveFromDate,
        ////                          l.LeaveToDate,
        ////                          l.Comment,
        ////                          l.StandByEmployeeID,
        ////                          StandByEmployee = s.FirstName + (s.MiddleName == null ? (" " + s.LastName) : (" " + s.MiddleName + " ") + s.LastName),
        ////                          l.StatusID,
        ////                          l.ApprovalComment,
        ////                          l.Approved1Date,
        ////                          l.Approved2Date,
        ////                          l.Approved3ByDate,
        ////                          IsApproved1 = (l.IsApproved1 == null ? false : l.IsApproved1),
        ////                          IsApproved2 = (l.IsApproved2 == null ? false : l.IsApproved2),
        ////                          l.Approved1ByID,
        ////                          l.Approved2ByID,
        ////                          l.Approved3ByID
        ////                      };
        ////    return GetLeaveApp
        ////        .Skip(startRowIndex)
        ////        .Take(maximumRows)
        ////        .ToList();
        ////}
        public object GetLoanApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            if (dateFrom != null && dateTo != null)
            {
                dateFrom = Convert.ToDateTime(dateFrom, ci);
                dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
            }
            var GetLeaveApp = from l in dataContext.HR_PF_Loan_Application
                             // join lt1 in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt1.LeaveTypeID into lm
                             // from lt in lm.DefaultIfEmpty()
                              join e1 in dataContext.EmployeePersonalMasters on l.Employee_ID equals e1.EmployeeID into empId
                              from e in empId.DefaultIfEmpty()
                              //join s1 in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals s1.EmployeeID into emp
                              //from s in emp.DefaultIfEmpty()
                              //join ls1 in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals ls1.LeaveStatusID into ltemp
                             // from ls in ltemp.DefaultIfEmpty()
                              join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on l.Transaction_ID equals sa1.Transaction_ID into sys
                              from sa in sys.DefaultIfEmpty()
                              join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                              join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
                              //join e in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals e.EmployeeID into etemp
                              //from et in etemp.DefaultIfEmpty()
                              join e1 in dataContext.EmployeePersonalMasters on l.Prepared_By_ID equals e1.UserID into etemp1
                              from et1 in etemp1.DefaultIfEmpty()
                              where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                         where saMax.Transaction_ID == l.Transaction_ID
                                                         orderby saMax.Activity_Date descending
                                                         select saMax).FirstOrDefault().Activity_Date

                              orderby l.Transaction_ID descending
                              select new
                              {
                             
                                  l.Transaction_ID,
                                  l.Prepared_Date,
                                  l.Employee_ID,
                                  name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                  l.Status_ID,
                                  l.Comment,
                                  l.Approved1_Date,
                                  l.Approved2_Date,
                                  l.Approved3_Date,
                                  l.Approved4_Date,
                                //  IsApproved1 = (l.Approved1_By_ID == null ? false : l.IsApproved1),
                                //  IsApproved2 = (l.IsApproved2 == null ? false : l.IsApproved2),
                                  l.Approved1_By_ID,
                                  l.Approved2_By_ID,
                                  l.Approved3_By_ID,
                                  l.Approved4_By_ID,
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
                        GetLeaveApp = GetLeaveApp.Where(sa => sa.SendTo == userid && sa.Approved4_By_ID == null && sa.Status_ID != 0);
                        break;
                    case "Ongoing":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved4_By_ID == null && r.Status_ID != 0);
                        break;
                    case "Completed":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved4_By_ID != null && r.Status_ID != 0);
                        break;
                    case "Cancelled":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == 0);
                        break;
                }
            }
            if (leavestatus != 0)
            {
                //switch (leavestatus)
                //{
                //    case "1": // Active
                //        GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == 1);
                //        break;
                //    //case "1": // Hold
                //    //    GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 1);
                //    //    break;
                //    case "0": // Cancel
                //        GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == 0);
                //        break;
                //}
                GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == leavestatus);
            }
            //////////fawad edit
           if (transactionid != "") GetLeaveApp = GetLeaveApp.Where(t => t.Transaction_ID.Contains(transactionid));
            ////if (leavetype != null)
            ////{


            ////    GetLeaveApp = GetLeaveApp.Where(lt => lt.LeaveTypeID == leavetype);
            ////}
            ////if (leavestatusmaster != null)
            ////{
            ////    GetLeaveApp = GetLeaveApp.Where(ls => ls.LeaveStatusID == leavestatusmaster);
            ////}
            if (empployeeid != null) GetLeaveApp = GetLeaveApp.Where(eid => eid.Employee_ID == empployeeid);
            ////////////////////////////
            if (dateFrom != null && dateTo != null)
                GetLeaveApp = GetLeaveApp.Where(l => (l.Prepared_Date >= (dateFrom == null ? l.Prepared_Date : dateFrom) && l.Prepared_Date <= (dateTo == null ? l.Prepared_Date : dateTo)));
            return GetLeaveApp.ToList().GroupBy(g => g.Transaction_ID).Select(s => s.First())
                .Skip(startRowIndex)
                .Take(maximumRows);
        }
        public int CountLoanApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            var GetLeaveApp = from l in dataContext.HR_PF_Loan_Application
                              // join lt1 in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt1.LeaveTypeID into lm
                              // from lt in lm.DefaultIfEmpty()
                              join e1 in dataContext.EmployeePersonalMasters on l.Employee_ID equals e1.EmployeeID into empId
                              from e in empId.DefaultIfEmpty()
                              //join s1 in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals s1.EmployeeID into emp
                              //from s in emp.DefaultIfEmpty()
                              //join ls1 in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals ls1.LeaveStatusID into ltemp
                              // from ls in ltemp.DefaultIfEmpty()
                              join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on l.Transaction_ID equals sa1.Transaction_ID into sys
                              from sa in sys.DefaultIfEmpty()
                              join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                              join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
                              //join e in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals e.EmployeeID into etemp
                              //from et in etemp.DefaultIfEmpty()
                              join e1 in dataContext.EmployeePersonalMasters on l.Prepared_By_ID equals e1.UserID into etemp1
                              from et1 in etemp1.DefaultIfEmpty()
                              where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                         where saMax.Transaction_ID == l.Transaction_ID
                                                         orderby saMax.Activity_Date descending
                                                         select saMax).FirstOrDefault().Activity_Date

                              orderby l.Transaction_ID descending
                              select new
                              {

                                  l.Transaction_ID,
                                  l.Prepared_Date,
                                  l.Employee_ID,
                                  name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                  l.Status_ID,
                                  l.Comment,
                                  l.Approved1_Date,
                                  l.Approved2_Date,
                                  l.Approved3_Date,
                                  l.Approved4_Date,
                                  //  IsApproved1 = (l.Approved1_By_ID == null ? false : l.IsApproved1),
                                  //  IsApproved2 = (l.IsApproved2 == null ? false : l.IsApproved2),
                                  l.Approved1_By_ID,
                                  l.Approved2_By_ID,
                                  l.Approved3_By_ID,
                                  l.Approved4_By_ID,
                                  PrePerdByName = et1.FirstName + (et1.MiddleName == null ? (" " + et1.LastName) : (" " + et1.MiddleName + " ") + et1.LastName),
                                  SentFrom = sa.User_ID,
                                  SendTo = sa.Sent_To,
                                  SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
                                  SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
                              };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetLeaveApp = GetLeaveApp.Where(sa => sa.SendTo == userid && sa.Approved4_By_ID == null && sa.Status_ID != 0);
                        break;
                    case "Ongoing":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved4_By_ID == null && r.Status_ID != 0);
                        break;
                    case "Completed":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Approved4_By_ID != null && r.Status_ID != 0);
                        break;
                    case "Cancelled":
                        GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == 0);
                        break;
                }
            }
            if (leavestatus != 0)
            {
                //switch (leavestatus)
                //{
                //    case "1": // Active
                //        GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == 1);
                //        break;
                //    //case "1": // Hold
                //    //    GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 1);
                //    //    break;
                //    case "0": // Cancel
                //        GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == 0);
                //        break;
                //}

                GetLeaveApp = GetLeaveApp.Where(r => r.Status_ID == leavestatus);
            }
            //////////fawad edit
            if (transactionid != "") GetLeaveApp = GetLeaveApp.Where(t => t.Transaction_ID.Contains(transactionid));
            ////if (leavetype != null)
            ////{


            ////    GetLeaveApp = GetLeaveApp.Where(lt => lt.LeaveTypeID == leavetype);
            ////}
            ////if (leavestatusmaster != null)
            ////{
            ////    GetLeaveApp = GetLeaveApp.Where(ls => ls.LeaveStatusID == leavestatusmaster);
            ////}
            if (empployeeid != null) GetLeaveApp = GetLeaveApp.Where(eid => eid.Employee_ID == empployeeid);
            ////////////////////////////

            if (dateFrom != null && dateTo != null)
                GetLeaveApp = GetLeaveApp.Where(l => (l.Prepared_Date >= (dateFrom == null ? l.Prepared_Date : dateFrom) && l.Prepared_Date <= (dateTo == null ? l.Prepared_Date : dateTo)));
            return GetLeaveApp
                  .Count();

        }
        //public int CountLoanApplication(string userid, string status, string leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        //{
        //    //var GetLeaveApp = from l in dataContext.LeaveApplicationMasters
        //    //                  join lt1 in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt1.LeaveTypeID into lm
        //    //                  from lt in lm.DefaultIfEmpty()
        //    //                  join e1 in dataContext.EmployeePersonalMasters on l.EmployeeID equals e1.EmployeeID into empId
        //    //                  from e in empId.DefaultIfEmpty()                      
        //    //                  join s1 in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals s1.EmployeeID into emp
        //    //                  from s in emp.DefaultIfEmpty()                              
        //    //                  join lst in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals lst.LeaveStatusID into ltemp
        //    //                  from ls in ltemp.DefaultIfEmpty()
        //    //                  join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on l.TransactionID equals sa1.Transaction_ID into sys
        //    //                  from sa in sys.DefaultIfEmpty()                             
        //    //                  join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
        //    //                  join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID                             
        //    //                  join e in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals e.EmployeeID into etemp
        //    //                  from et in etemp.DefaultIfEmpty()
        //    //                  select l;
        //    //return GetLeaveApp
        //    //    .Count();


        //    var GetLeaveApp = from l in dataContext.LeaveApplicationMasters
        //                      join lt1 in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals lt1.LeaveTypeID into lm
        //                      from lt in lm.DefaultIfEmpty()
        //                      join e1 in dataContext.EmployeePersonalMasters on l.EmployeeID equals e1.EmployeeID into empId
        //                      from e in empId.DefaultIfEmpty()
        //                      join s1 in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals s1.EmployeeID into emp
        //                      from s in emp.DefaultIfEmpty()
        //                      join ls1 in dataContext.SetupLeaveStatusMasters on l.LeaveStatusID equals ls1.LeaveStatusID into ltemp
        //                      from ls in ltemp.DefaultIfEmpty()
        //                      join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on l.TransactionID equals sa1.Transaction_ID into sys
        //                      from sa in sys.DefaultIfEmpty()
        //                      join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
        //                      join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID
        //                      join e in dataContext.EmployeePersonalMasters on l.StandByEmployeeID equals e.EmployeeID into etemp
        //                      from et in etemp.DefaultIfEmpty()
        //                      join e1 in dataContext.EmployeePersonalMasters on l.PreparedByID equals e1.UserID into etemp1
        //                      from et1 in etemp1.DefaultIfEmpty()
        //                      where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
        //                                                 where saMax.Transaction_ID == l.TransactionID
        //                                                 orderby saMax.Activity_Date descending
        //                                                 select saMax).FirstOrDefault().Activity_Date

        //                      orderby l.TransactionDate, sa.Activity_Date descending
        //                      select new
        //                      {
        //                          l.LeaveTypeID,
        //                          l.LeaveApplicationID,
        //                          l.TransactionID,
        //                          l.TransactionDate,
        //                          l.EmployeeID,
        //                          name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
        //                          lt.LeaveType,
        //                          l.LeaveStatusID,
        //                          ls.LeaveStatusName,
        //                          l.NoOfLeave,
        //                          l.LeaveFromDate,
        //                          l.LeaveToDate,
        //                          l.Comment,
        //                          l.StandByEmployeeID,
        //                          StandByEmployee = s.FirstName + (s.MiddleName == null ? (" " + s.LastName) : (" " + s.MiddleName + " ") + s.LastName),
        //                          l.StatusID,
        //                          l.ApprovalComment,
        //                          l.Approved1Date,
        //                          l.Approved2Date,
        //                          l.Approved3ByDate,
        //                          IsApproved1 = (l.IsApproved1 == null ? false : l.IsApproved1),
        //                          IsApproved2 = (l.IsApproved2 == null ? false : l.IsApproved2),
        //                          l.Approved1ByID,
        //                          l.Approved2ByID,
        //                          l.Approved3ByID,
        //                          SentFrom = sa.User_ID,
        //                          SendTo = sa.Sent_To,
        //                          PrePerdByName = et1.FirstName + (et1.MiddleName == null ? (" " + et1.LastName) : (" " + et1.MiddleName + " ") + et1.LastName),
        //                          SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
        //                          SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName)
        //                      };
        //    if (status != string.Empty)
        //    {
        //        switch (status)
        //        {
        //            case "Action Item":
        //                GetLeaveApp = GetLeaveApp.Where(sa => sa.SendTo == userid && sa.Approved3ByID == null);
        //                break;
        //            case "Ongoing":
        //                GetLeaveApp = GetLeaveApp.Where(r => r.Approved3ByID == null && r.StatusID != 0);
        //                break;
        //            case "Completed":
        //                GetLeaveApp = GetLeaveApp.Where(r => r.Approved3ByID != null && r.StatusID != 0);
        //                break;
        //            case "Cancelled":
        //                GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 0);
        //                break;
        //        }
        //    }
        //    if (leavestatus != string.Empty)
        //    {
        //        switch (leavestatus)
        //        {
        //            case "1": // Active
        //                GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 1);
        //                break;
        //            //case "1": // Hold
        //            //    GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 1);
        //            //    break;
        //            case "0": // Cancel
        //                GetLeaveApp = GetLeaveApp.Where(r => r.StatusID == 0);
        //                break;
        //        }
        //    }
        //    //////////fawad edit
        //    if (transactionid != "") GetLeaveApp = GetLeaveApp.Where(t => t.TransactionID.Contains(transactionid));
        //    if (leavetype != null)
        //    {


        //        GetLeaveApp = GetLeaveApp.Where(lt => lt.LeaveTypeID == leavetype);
        //    }
        //    if (leavestatusmaster != null)
        //    {
        //        GetLeaveApp = GetLeaveApp.Where(ls => ls.LeaveStatusID == leavestatusmaster);
        //    }
        //    if (empployeeid != null) GetLeaveApp = GetLeaveApp.Where(eid => eid.EmployeeID == empployeeid);
        //    ////////////////////////////

        //    if (dateFrom != null && dateTo != null)
        //        GetLeaveApp = GetLeaveApp.Where(l => (l.LeaveFromDate >= (dateFrom == null ? l.LeaveFromDate : dateFrom) && l.LeaveToDate <= (dateTo == null ? l.LeaveToDate : dateTo)));
        //    return GetLeaveApp
        //          .Count();





        //}
        //public LeaveApplicationMaster GetLeaveApplicationByID(long LeaveApplicationID)
        //{
        //    return dataContext.LeaveApplicationMasters.Where(l => l.LeaveApplicationID == LeaveApplicationID).First();
        //}
        //public long UpdateLeaveApplication(LeaveApplicationMaster LeaveApplication)
        //{
        //    int result = 0;
        //    try
        //    {
        //        dataContext.Entry(LeaveApplication).State = System.Data.EntityState.Modified;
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
        public object GetLeaveStatus()
        {
            return (from ls in dataContext.SetupLeaveStatusMasters
                    orderby ls.LeaveStatusName
                    select new { ls.LeaveStatusID, ls.LeaveStatusName }).ToList();
        }
        //public object GetTransactionIDs()
        //{
        //    return (from t in dataContext.LeaveApplicationMasters
        //            orderby t.TransactionID descending
        //            select new { t.LeaveApplicationID, t.TransactionID }).ToList();
        //}
        //public object GetLeaveType()
        //{
        //    return (from lt in dataContext.SetupLeaveTypeMasters
        //            where lt.CompanyID == UserProfileInfo.GetProfile.CompanyID
        //            orderby lt.LeaveTypeID descending
        //            select new { lt.LeaveTypeID, lt.LeaveType }).ToList();
        //}
        //public string GetLeaveStatusByID(int LeaveStatusID)
        //{
        //    return dataContext.SetupLeaveStatusMasters.Where(l => l.LeaveStatusID == LeaveStatusID).FirstOrDefault().LeaveStatusName;
        //}
        ///////////////////////////////////////////////////////////////////////////////////Detail
        //public long InsertLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        //{
        //    dataContext.LeaveApplicationDetails.Add(LeaveApplicationDetail);
        //    return dataContext.SaveChanges();
        //}
        //public object GetLeaveApplicationDetail(long LeaveApplicationMasterID)
        //{
        //    return (from l in dataContext.LeaveApplicationDetails
        //            where l.LeaveApplicationID == LeaveApplicationMasterID
        //            select new { l.LeaveApplicationID, l.LeaveApplicationDetailID, l.TimeIn, l.TimeOut }).ToList();
        //}
        //public LeaveApplicationDetail GetLeaveApplicationDetailByID(long LeaveApplicationDetailByID)
        //{
        //    return dataContext.LeaveApplicationDetails.Where(l => l.LeaveApplicationDetailID == LeaveApplicationDetailByID).First();
        //}
        //public long UpdateLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        //{
        //    int result = 0;
        //    try
        //    {
        //        dataContext.Entry(LeaveApplicationDetail).State = System.Data.EntityState.Modified;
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
        //public HRSetupLeaveEntitleDetail GetEntitledLeaveCount(long employeeId, long leaveType, DateTime applyDates)
        //{
        //     var leavePolicy = (from lt in dataContext.SetupLeaveMasters
        //                       join ltd in dataContext.HRSetupLeaveEntitleDetails on lt.LeaveID equals ltd.Leave_ID
        //                       where ltd.Leave_Type_ID == leaveType
        //                       && lt.LeaveID == (from l in dataContext.SetupLeaveEmployeeDetails
        //                                        where l.EmployeeID == employeeId
        //                                        && l.EffectiveDate == (from l1 in dataContext.SetupLeaveEmployeeDetails
        //                                                               where l.EmployeeID == employeeId && l1.EffectiveDate <= applyDates
        //                                                               select l1.EffectiveDate).Max()
        //                                        select l.LeaveID).FirstOrDefault()
        //                        select ltd);
        //     return leavePolicy.SingleOrDefault();
        //}
        //public long GetLeavesCountByEmployeeID(LeaveApplicationMaster LeaveAppMaster)
        //{
        //   ObjectResult<Int64?> result = dataContext.GetRemainingLeavesByEmployeeId(
        //        LeaveAppMaster.EmployeeID,
        //        LeaveAppMaster.LeaveTypeID,
        //        LeaveAppMaster.LeaveFromDate,
        //        LeaveAppMaster.CompanyID,
        //        LeaveAppMaster.TransactionID
        //        );
        // return result.FirstOrDefault().Value;
        //}
        //public object DeleteLeaveDetail(long Id)
        //{
        //    var delete = dataContext.LeaveApplicationDetails.First(a => a.LeaveApplicationDetailID == Id);
        //    dataContext.LeaveApplicationDetails.Remove(delete);
        //    dataContext.SaveChanges();
        //    return delete;
        //}
        ////public int GetAvailedLeaveCount(long employeeId, long leaveType, DateTime applyDates)
        ////{
        ////    return from l in dataContext.LeaveApplicationMasters
        ////           where l.Approved3ByID != null && l.StatusID != 2
        ////                                          && l.LeaveID == (from l in dataContext.SetupLeaveEmployeeDetails
        ////                                        where l.EmployeeID == employeeId
        ////                                        && l.EffectiveDate == (from l1 in dataContext.SetupLeaveEmployeeDetails
        ////                                                               where l.EmployeeID == employeeId && l1.EffectiveDate <= applyDates
        ////                                                               select l1.EffectiveDate).Max()
        ////                                        select l.LeaveID).FirstOrDefault()

        ////}

        public string GetStatusByStatusID(int statusID)
        {
            return dataContext.SETUP_STATUS_MASTER.First(s => s.Status_ID == statusID).Status_Name;
        }


    }
}
