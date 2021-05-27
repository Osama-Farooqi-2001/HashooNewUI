using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Data.Objects;
using System.Globalization;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;

namespace HRMS.Data.DAL
{
    public class EmployeeTrainingDAL
    {
        //MODEL REFRENCE
        private Entities dataContext;
        private SqlDataAccessLayer con;
        //CONTRUCTOR
        public EmployeeTrainingDAL(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
            con = new SqlDataAccessLayer(connectionString);
        }

        //MASTER
        public object GetEmpTraining(string userid, string status, DateTime? dateFrom, DateTime? dateTo, int transStatus, string transactionid, long empID, string courseTitle, int startRowIndex, int maximumRows)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            if (dateFrom != null && dateTo != null)
            {
                dateFrom = Convert.ToDateTime(dateFrom, ci);
                dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
            }
            var GetEmpTraining = from t in dataContext.HR_Employee_Training_Request
                                 join j in dataContext.HR_Employee_Training_Request_Detail on t.Training_Request_ID equals j.Training_Request_ID

                                 join employeeCompany in dataContext.SetupEmployeeCompanyMasters on j.Employee_ID equals employeeCompany.EmployeeID

                                 join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on t.Transaction_ID equals sa1.Transaction_ID into activity
                                 from sa in activity.DefaultIfEmpty()

                                 join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                                 join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID

                                 join e1 in dataContext.EmployeePersonalMasters on t.Prepared_By_ID equals e1.UserID into etemp1
                                 from et1 in etemp1.DefaultIfEmpty()

                                 where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                            where saMax.Transaction_ID == t.Transaction_ID
                                                            orderby saMax.Activity_Date descending
                                                            select saMax).FirstOrDefault().Activity_Date
                                && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                                && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                     where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                     select employeeCompany1.EffectiveDate).Max()
                                 orderby t.Transaction_ID descending
                                 select new
                                 {
                                     t.Transaction_ID,
                                     t.Course_Title,
                                     t.Course_Start_Date,
                                     t.Course_End_Date,
                                     t.Course_Start_Time,
                                     t.Course_End_Time,
                                     t.Course_Benefit,
                                     t.Description,
                                     t.Status_ID,
                                     t.Approved1_By_ID,
                                     t.Approved2_By_ID,
                                     t.Approved3_By_ID,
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
                        GetEmpTraining = GetEmpTraining.Where(sa => sa.SendTo == userid && sa.Approved3_By_ID == null && sa.Status_ID != 3);
                        break;
                    case "Ongoing":
                        GetEmpTraining = GetEmpTraining.Where(t => t.Approved3_By_ID == null && t.Status_ID != 3);
                        break;
                    case "Completed":
                        GetEmpTraining = GetEmpTraining.Where(t => t.Approved3_By_ID != null && t.Status_ID != 3);
                        break;
                    case "Cancelled":
                        GetEmpTraining = GetEmpTraining.Where(t => t.Status_ID == 3);
                        break;
                }
            }

            if (transStatus != 0)
            {
                GetEmpTraining = GetEmpTraining.Where(r => r.Status_ID == transStatus);
            }

            if (!string.IsNullOrEmpty(courseTitle))
            {
                GetEmpTraining = GetEmpTraining.Where(c => c.Course_Title.Contains(courseTitle));
            }

            if (transactionid != "") GetEmpTraining = GetEmpTraining.Where(t => t.Transaction_ID.Contains(transactionid));

            if (dateFrom != null && dateTo != null)
                GetEmpTraining = GetEmpTraining.Where(l => (l.Course_Start_Date >= (dateFrom == null ? l.Course_Start_Date : dateFrom) && l.Course_End_Date <= (dateTo == null ? l.Course_End_Date : dateTo)));
            return GetEmpTraining.ToList()
                .GroupBy(g => g.Transaction_ID).Select(s => s.First())
                .Skip(startRowIndex)
                .Take(maximumRows);
        }
        public int CountEmpTraining(string userid, string status, DateTime? dateFrom, DateTime? dateTo, int transStatus, string transactionid, long? empID, string courseTitle, int startRowIndex, int maximumRows)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            if (dateFrom != null && dateTo != null)
            {
                dateFrom = Convert.ToDateTime(dateFrom, ci);
                dateTo = Convert.ToDateTime((Convert.ToDateTime(dateTo, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
            }
            var GetEmpTraining = from t in dataContext.HR_Employee_Training_Request
                                 join j in dataContext.HR_Employee_Training_Request_Detail on t.Training_Request_ID equals j.Training_Request_ID

                                 join employeeCompany in dataContext.SetupEmployeeCompanyMasters on j.Employee_ID equals employeeCompany.EmployeeID

                                 join sa1 in dataContext.HR_SYSTEM_ACTIVITIES_MASTER on t.Transaction_ID equals sa1.Transaction_ID into activity
                                 from sa in activity.DefaultIfEmpty()

                                 join saOne in dataContext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                                 join saTwo in dataContext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID

                                 join e1 in dataContext.EmployeePersonalMasters on t.Prepared_By_ID equals e1.UserID into etemp1
                                 from et1 in etemp1.DefaultIfEmpty()

                                 where sa.Activity_Date == (from saMax in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                                                            where saMax.Transaction_ID == t.Transaction_ID
                                                            orderby saMax.Activity_Date descending
                                                            select saMax).FirstOrDefault().Activity_Date

                                 orderby t.Transaction_ID descending
                                 select new
                                 {
                                     t.Transaction_ID,
                                     t.Course_Title,
                                     t.Course_Start_Date,
                                     t.Course_End_Date,
                                     t.Course_Start_Time,
                                     t.Course_End_Time,
                                     t.Course_Benefit,
                                     t.Description,
                                     t.Status_ID,
                                     t.Approved1_By_ID,
                                     t.Approved2_By_ID,
                                     t.Approved3_By_ID,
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
                        GetEmpTraining = GetEmpTraining.Where(sa => sa.SendTo == userid && sa.Approved3_By_ID == null && sa.Status_ID != 3);
                        break;
                    case "Ongoing":
                        GetEmpTraining = GetEmpTraining.Where(t => t.Approved3_By_ID == null && t.Status_ID != 3);
                        break;
                    case "Completed":
                        GetEmpTraining = GetEmpTraining.Where(t => t.Approved3_By_ID != null && t.Status_ID != 3);
                        break;
                    case "Cancelled":
                        GetEmpTraining = GetEmpTraining.Where(t => t.Status_ID == 3);
                        break;
                }
            }

            if (transStatus != 0)
            {
                GetEmpTraining = GetEmpTraining.Where(r => r.Status_ID == transStatus);
            }

            if (transactionid != "") GetEmpTraining = GetEmpTraining.Where(t => t.Transaction_ID.Contains(transactionid));

            if (!string.IsNullOrEmpty(courseTitle))
            {
                GetEmpTraining = GetEmpTraining.Where(c => c.Course_Title.Contains(courseTitle));
            }

            if (dateFrom != null && dateTo != null)
                GetEmpTraining = GetEmpTraining.Where(l => (l.Course_Start_Date >= (dateFrom == null ? l.Course_Start_Date : dateFrom) && l.Course_End_Date <= (dateTo == null ? l.Course_End_Date : dateTo)));
            return GetEmpTraining
                .Count();
        }
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            dataContext.HR_SYSTEM_ACTIVITIES_MASTER.Add(HRsystemActivity);
            return dataContext.SaveChanges();
        }
        public object GetSystemActvityTraining(string TransactionID)
        {
            return (from s in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                    join j in dataContext.EmployeePersonalMasters on s.Sent_To equals j.UserID
                    where s.Transaction_ID == TransactionID
                    orderby s.Activity_Date descending
                    select new { s.Sent_Comments, s.Activity_Date, s.Activity_Type, s.Send_Date, s.User_ID, sentTo = j.UserID, SentName = j.FirstName + (j.MiddleName == null ? " " : j.MiddleName) + j.LastName }).ToList();
        }
        public string GetTrainingSentTo(string TransactionID)
        {
            return (from r in dataContext.HR_SYSTEM_ACTIVITIES_MASTER.DefaultIfEmpty()
                    where r.Transaction_ID == TransactionID
                    orderby r.Send_Date descending
                    select r).ToList().First().Sent_To;
        }
        public HR_Employee_Training_Request GetEmpTrainingByTransactionID(string TransactionID)
        {
            return dataContext.HR_Employee_Training_Request.Where(r => r.Transaction_ID == TransactionID).FirstOrDefault();
        }
        public IEnumerable<HR_Employee_Training_Request_Detail> GetEmpTrainingDetail(long empTrainingId)
        {
            return (from t in dataContext.HR_Employee_Training_Request_Detail
                    where t.Training_Request_ID == empTrainingId
                    select t).ToList();
        }
        public HR_Employee_Training_Request GetTrainingByID(long tID)
        {
            return dataContext.HR_Employee_Training_Request.Where(t => t.Training_Request_ID == tID).First();
        }
        public string InsertEmpTraining(HR_Employee_Training_Request empTrainingRequest, string empIDs)
        {
            ObjectResult<string> result;
            result = dataContext.InsertEmployeeTrainingRequest(
                    empTrainingRequest.Company_ID,
                    empTrainingRequest.Course_Title,
                    empTrainingRequest.Insitute,
                    empTrainingRequest.Fee_Amount,
                    empTrainingRequest.Description,
                    empTrainingRequest.Course_Start_Time,
                    empTrainingRequest.Course_End_Time,
                    empTrainingRequest.Course_Start_Date,
                    empTrainingRequest.Course_End_Date,
                    empTrainingRequest.Course_Benefit,
                    empTrainingRequest.Brochure,
                    empTrainingRequest.Terms_conditions,
                    empTrainingRequest.Status_ID,
                    empTrainingRequest.Prepared_By_ID,
                    empTrainingRequest.Prepared_Date,
                    empIDs
                );
            return result.SingleOrDefault();
        }

        //DETAIL
        public HR_Employee_Training_Request_Detail GetTrainingDetailByID(long tDetailID)
        {
            return dataContext.HR_Employee_Training_Request_Detail.Where(t => t.Training_Request_Detail_ID == tDetailID).First();
        }
        public IEnumerable<HR_Employee_Training_Request_Detail> GetDetailByTransactionID(string TransactionID)
        {
            return (from t in dataContext.HR_Employee_Training_Request_Detail
                    join j in dataContext.HR_Employee_Training_Request on t.Training_Request_ID equals j.Training_Request_ID
                    join e in dataContext.EmployeePersonalMasters on t.Employee_ID equals e.EmployeeID
                    where j.Transaction_ID == TransactionID
                    orderby e.FirstName, e.LastName
                    select t).ToList();
        }
        public IEnumerable<HR_Employee_Training_Request_Detail> GetDetailByMasterId(long empTrainingID)
        {
            return (from t in dataContext.HR_Employee_Training_Request_Detail
                    join e in dataContext.EmployeePersonalMasters on t.Employee_ID equals e.EmployeeID
                    where t.Training_Request_ID == empTrainingID
                    orderby e.FirstName, e.LastName
                    select t).ToList();
        }
        public long UpdateEmpTraining(HR_Employee_Training_Request empTrainingRequest)
        {
            int result = 0;
            try
            {
                dataContext.Entry(empTrainingRequest).State = System.Data.EntityState.Modified;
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
        public long InsertEmpTrainingDetail(HR_Employee_Training_Request_Detail empTrainingRequestDetail)
        {
            dataContext.HR_Employee_Training_Request_Detail.Add(empTrainingRequestDetail);
            int result = dataContext.SaveChanges();
            return result != 0 ? empTrainingRequestDetail.Training_Request_Detail_ID : result;
        }
        public long UpdateEmpTrainingDetail(HR_Employee_Training_Request_Detail empTrainingRequestDetail)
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
        public string GetEmployeeNameByEmpId(long EmpId)
        {
            return dataContext.EmployeePersonalMasters.Where(e => e.EmployeeID == EmpId).Select(s => new { EmployeeName = s.FirstName + (s.MiddleName == null ? (" " + s.LastName) : (" " + s.MiddleName + " ") + s.LastName) }).FirstOrDefault().EmployeeName;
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
                          select new { Department = dept.Name + "-" + b.Branch_Name };
            return getDept.First().Department;

        }
        public object DeleteEmpTrainingDetail(long Id)
        {
            var query = dataContext.HR_Employee_Training_Request_Detail.First(e => e.Training_Request_Detail_ID == Id);
            dataContext.HR_Employee_Training_Request_Detail.Remove(query);
            return dataContext.SaveChanges();
        }
        public string GetStatusByStatusID(int statusID)
        {
            return dataContext.SETUP_STATUS_MASTER.First(s => s.Status_ID == statusID).Status_Name;
        }

        //public DataTable GetEmployeeList(string prefixText, int formID)
        //{
        //    //SqlCommand cmd = new SqlCommand("GET_EMPLOYEE_BY_RIGHTS");
        //    //cmd.CommandType = CommandType.StoredProcedure;
        //    //cmd.Connection = con;
        //    //cmd.Parameters.Add("@NAME", SqlDbType.VarChar).Value = prefixText;
        //    //cmd.Parameters.Add("@FORM_ID", SqlDbType.Int).Value = Convert.ToInt32(contextKey);
        //    //SqlDataAdapter da = new SqlDataAdapter(cmd);
        //    //DataSet ds = new DataSet();
        //    //da.Fill(ds);
        //    //if (ds.Tables[0].Rows.Count > 0) return ds;
        //    //return ds;
        //    //ObjectResult<result> = 0;
        //    //ObjectResult<GetEmployeeRightsResult> result;
        //    DataSet ds = new DataSet();
        //    //ds = dataContext.GetEmployeeRights(prefixText, formID);            
        //    //return ds.Tables[0];
        //}
    }
}
