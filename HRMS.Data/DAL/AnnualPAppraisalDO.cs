using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Data.Objects;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class AnnualPAppraisalDO
    {
        private Entities datacontext;
        CultureInfo ci = new CultureInfo("en-GB");
        public AnnualPAppraisalDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }

        //MASTER SECTION
        public string InsertPerformanceAppraisal(HR_Performance_Appraisal_Master performanceAppraisal)
        {
            ObjectResult<string> result;
            result = datacontext.AnnualPerfomanceAppraisalInsert(
                    performanceAppraisal.Appraisal_Period_From_Date,
                    performanceAppraisal.Appraisal_Period_To_Date,
                    performanceAppraisal.Company_ID,
                    performanceAppraisal.Employee_ID,
                    performanceAppraisal.Department_Detail_ID,
                    performanceAppraisal.Current_Designation,
                    performanceAppraisal.Employment_Status_ID,
                    performanceAppraisal.Group_Level,
                    performanceAppraisal.Current_Gross_Salary,
                    performanceAppraisal.Last_Increment_Effective_Date,
                    performanceAppraisal.Status_ID,
                    performanceAppraisal.Employee_JD_Master_ID,
                    performanceAppraisal.Prepared_By_ID,
                    performanceAppraisal.Prepared_Date
                );
            return result.SingleOrDefault();
        }
        public long? UpdateSpecificRecord(HR_Performance_Appraisal_Master performanceAppraisal)
        {
            ObjectResult<long?> result;
            result = datacontext.AnnualAppraisalMasterUpdate(
                    performanceAppraisal.PA_ID,
                    performanceAppraisal.Company_ID,
                    performanceAppraisal.Employee_ID
                );
            return result.SingleOrDefault();
        }
        public long UpdatePerformanceAppraisal()
        {
            int result = 0;
            result = datacontext.SaveChanges();
            return result;
        }
        public string GetAppraisalSentTo(string TransactionID)
        {
            return (from r in datacontext.HR_SYSTEM_ACTIVITIES_MASTER
                    where r.Transaction_ID == TransactionID
                    orderby r.Send_Date descending
                    select r).First().Sent_To;
        }
        public HR_Performance_Appraisal_Master GetAppraisalByTransactionId(string transId)
        {
            return datacontext.HR_Performance_Appraisal_Master.Where(a => a.Transaction_ID == transId).FirstOrDefault();
        }
        public HR_Performance_Appraisal_Master GetAppraisalById(long appraisalID)
        {
            return datacontext.HR_Performance_Appraisal_Master.Where(a => a.PA_ID == appraisalID).FirstOrDefault();
        }

        //INSERT MODE
        public object GetEmpPresentJdInsertMode(long empId)
        {
            var getData = from jd in datacontext.EmpJobDescriptionMasters
                          join jdDetail in datacontext.EmpJobDescriptionDetails on jd.EmpJDMasterID equals jdDetail.EmpJDMasterID
                          where jd.EmployeeID == empId
                          && jd.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          && jd.EffectiveDate == (from jd1 in datacontext.EmpJobDescriptionMasters
                                                  where jd1.EmployeeID == jd.EmployeeID
                                                  select jd1.EffectiveDate).Max()
                          select new
                          {
                              jdDetail.JobDescription,
                              jd.EmpJDMasterID
                          };
            return getData
                .ToList();
        }
        public object GetEmpPersonalInfoInsertMode(long empId)
        {
            var getData = from emp in datacontext.EmployeePersonalMasters
                          join empComp in datacontext.SetupEmployeeCompanyMasters on emp.EmployeeID equals empComp.EmployeeID
                          join empStatus in datacontext.EmploymentStatusMasters on empComp.EmploymentStatusID equals empStatus.EmploymentStatusID
                          join deptDetail in datacontext.SetupDepartmentDetails on empComp.DepartmentDetailID equals deptDetail.DepartmentDetailID
                          join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                          join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into tempBranch
                          from branch in tempBranch.DefaultIfEmpty()
                          where emp.EmployeeID == empId
                          && empComp.EffectiveDate == (from empComp1 in datacontext.SetupEmployeeCompanyMasters
                                                       where empComp1.EmployeeID == empComp.EmployeeID
                                                       select empComp1.EffectiveDate).Max()
                          select new
                          {
                              emp.EmployeeID,
                              JoiningDate = (from compJoiningDate in datacontext.SetupEmployeeCompanyMasters
                                             where compJoiningDate.EmployeeID == empComp.EmployeeID
                                             select compJoiningDate.EffectiveDate).Min(),
                              JoiningDesignation = (from compCurrentDesignation in datacontext.SetupEmployeeCompanyMasters
                                                    where compCurrentDesignation.EmployeeID == empComp.EmployeeID
                                                    select compCurrentDesignation.Designation).Min(),
                              CurrentDesignation = (from compCurrentDesignation in datacontext.SetupEmployeeCompanyMasters
                                                    where compCurrentDesignation.EmployeeID == empComp.EmployeeID
                                                    select compCurrentDesignation.Designation).Max(),
                              PresentGrossSalary = (from pGrossSalary in datacontext.SetupEmployeeCompanyMasters
                                                    where pGrossSalary.EmployeeID == empComp.EmployeeID
                                                    select pGrossSalary.GrossSalaryAmount).Max(),
                              LastIncrementEfDate = (from pLastIncrementDate in datacontext.SetupEmployeeCompanyMasters
                                                     where pLastIncrementDate.EmployeeID == empComp.EmployeeID
                                                     select pLastIncrementDate.EffectiveDate).Max(),
                              EmployeeName = emp.FirstName + (emp.MiddleName == null ? (" " + emp.LastName) : (" " + emp.MiddleName + " ") + emp.LastName),
                              dept = dept.Name,
                              deptDetail.DepartmentDetailID,
                              Branch = branch.Branch_Name,
                              empComp.GroupLevel,
                              empStatus.EmploymentStatusName,
                              empStatus.EmploymentStatusID
                          };
            return getData
                .ToList();
        }

        //EDIT MODE
        public object GetPersonalInfoEditMode(long appraisalID)
        {
            var getData = from e in datacontext.HR_Performance_Appraisal_Master

                          join emp in datacontext.EmployeePersonalMasters on e.Employee_ID equals emp.EmployeeID
                          join empComp in datacontext.SetupEmployeeCompanyMasters on e.Employee_ID equals empComp.EmployeeID

                          join empStatus in datacontext.EmploymentStatusMasters on empComp.EmploymentStatusID equals empStatus.EmploymentStatusID

                          join deptDetail in datacontext.SetupDepartmentDetails on empComp.DepartmentDetailID equals deptDetail.DepartmentDetailID
                          join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

                          join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into tempBranch
                          from branch in tempBranch.DefaultIfEmpty()

                          where e.PA_ID == appraisalID
                          && empComp.EffectiveDate == (from empComp1 in datacontext.SetupEmployeeCompanyMasters
                                                       where empComp1.EmployeeID == empComp.EmployeeID
                                                       select empComp1.EffectiveDate).Max()
                          select new
                          {
                              e.Employee_ID,
                              EmployeeName = emp.FirstName + (emp.MiddleName == null ? (" " + emp.LastName) : (" " + emp.MiddleName + " ") + emp.LastName),
                              JoiningDate = (from compJoiningDate in datacontext.SetupEmployeeCompanyMasters
                                             where compJoiningDate.EmployeeID == empComp.EmployeeID
                                             select compJoiningDate.EffectiveDate).Min(),
                              JoiningDesignation = (from compCurrentDesignation in datacontext.SetupEmployeeCompanyMasters
                                                    where compCurrentDesignation.EmployeeID == empComp.EmployeeID
                                                    select compCurrentDesignation.Designation).Min(),
                              e.Current_Designation,
                              e.Current_Gross_Salary,
                              e.Last_Increment_Effective_Date,
                              dept = dept.Name,
                              deptDetail.DepartmentDetailID,
                              Branch = branch.Branch_Name,
                              empComp.GroupLevel,
                              empStatus.EmploymentStatusName,
                              empStatus.EmploymentStatusID
                          };
            return getData
                .ToList();
        }
        public object GetEducationEditMode(long appraisalID)
        {
            var getData = from q in datacontext.HR_Performance_Appraisal_Qualification_Detail
                          where q.PA_ID == appraisalID
                          orderby q.Passing_Year descending
                          select new
                          {
                              PassingYear = q.Passing_Year,
                              q.Qualification,
                              q.Institute
                          };
            return getData
                .ToList();
        }
        public object GetJdEditMode(long appraisalID)
        {
            var getData = from a in datacontext.HR_Performance_Appraisal_Master
                          join jdDetail in datacontext.EmpJobDescriptionDetails on a.Employee_JD_Master_ID equals jdDetail.EmpJDMasterID
                          where a.PA_ID == appraisalID
                          select new
                          {
                              jdDetail.JobDescription,
                              EmpJDMasterID = a.Employee_JD_Master_ID
                          };
            return getData
                .ToList();
        }

        //ACHIEVEMENT SECTION
        public long InsertAchievementDetail(HR_Performance_Appraisal_Achievements_Detail Appraisal)
        {
            datacontext.HR_Performance_Appraisal_Achievements_Detail.Add(Appraisal);
            int result = datacontext.SaveChanges();
            return result != 0 ? Appraisal.PA_Achievement_Detail_ID : result;
        }
        public long UpdateAchievementDetail()
        {
            int result = 0;
            result = datacontext.SaveChanges();
            return result;
        }
        public HR_Performance_Appraisal_Achievements_Detail GetAchievementDetailByID(long APDetailID)
        {
            return datacontext.HR_Performance_Appraisal_Achievements_Detail.Where(a => a.PA_Achievement_Detail_ID == APDetailID).First();
        }
        public object GetAchievementDetail(long appraisalID)
        {
            var getData = from j in datacontext.HR_Performance_Appraisal_Achievements_Detail
                          where j.PA_ID == appraisalID
                          select new
                          {
                              j.Description,
                              j.PA_Achievement_Detail_ID
                          };
            return getData
                .ToList();
        }
        public object DeleteAchievement(long Id)
        {
            var query = datacontext.HR_Performance_Appraisal_Achievements_Detail.First(a => a.PA_Achievement_Detail_ID == Id);
            datacontext.HR_Performance_Appraisal_Achievements_Detail.Remove(query);
            return datacontext.SaveChanges();
        }

        //CURRENT FUNCTIONAL GOAL SECITON
        public long UpdateFunctionalGoal()
        {
            int result = datacontext.SaveChanges();
            return result;
        }
        public HR_Performance_Appraisal_FG_Detail GetEditModeFunctionalGoalDetailByID(long FunctionalGoal)
        {
            return datacontext.HR_Performance_Appraisal_FG_Detail.Where(f => f.PA_FG_Detail_ID == FunctionalGoal).First();
        }
        public object GetCurrentAppraisalFunctionalGoal()
        {
            var getData = from f in datacontext.HR_Performance_Appraisal_FG_Detail
                          select new
                          {
                              f.Functional_Goal,
                              f.Weightage,
                              f.Performance_Level,
                              f.Score_Obtained,
                              f.PA_FG_Detail_ID
                          };
            return getData
                .ToList();
        }
        public object GetFunctionalGoalEditModeDetail(long appraisalId)
        {
            var getData = from f in datacontext.HR_Performance_Appraisal_FG_Detail
                          where f.PA_ID == appraisalId
                          select new
                          {
                              f.Functional_Goal,
                              f.Weightage,
                              f.Performance_Level,
                              f.Score_Obtained,
                              f.PA_FG_Detail_ID
                          };
            return getData
                .ToList();
        }

        //PERSONAL SKILL SECTION
        public object GetPersonalSkillRating()
        {
            var getData = from p in datacontext.HR_Setup_Personal_Skill_Rating_Master
                          where p.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          && p.Rating_For == "1"
                          select new
                          {
                              p.Rating_Name,
                              p.Rating_For,
                              p.Criteria_Sign,
                              p.Criteria_Rate
                          };
            return getData.ToList();
        }
        public object GetFinalRating()
        {
            var getData = from p in datacontext.HR_Setup_Personal_Skill_Rating_Master
                          where p.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          && p.Rating_For == "2"
                          select new
                          {
                              p.Rating_Name,
                              p.Rating_For,
                              p.Criteria_Sign,
                              p.Criteria_Rate
                          };
            return getData.ToList();
        }
        public object GetPersonalSkill(long appraisalID)
        {
            var getData = from p in datacontext.HR_Setup_Personal_Skill_Master
                          join j in datacontext.HR_Performance_Appraisal_PS_Detail on p.PS_ID equals j.PS_ID
                          join appraisal in datacontext.HR_Performance_Appraisal_Master on j.PA_ID equals appraisal.PA_ID
                          where p.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          && p.Is_Active == true
                          && appraisal.PA_ID == appraisalID
                          orderby p.Name
                          select new
                          {
                              p.PS_ID,
                              p.Name,
                              p.Max_Score,
                              j.PA_PS_Detail_ID,
                              j.Score_Obtained
                          };
            return getData.ToList();
        }
        public HR_Performance_Appraisal_PS_Detail GetPersonalSkillById(long PsDetailID)
        {
            return datacontext.HR_Performance_Appraisal_PS_Detail.Where(a => a.PA_PS_Detail_ID == PsDetailID).FirstOrDefault();
        }
        public long UpdatePersonalSkillDetail()
        {
            int result = datacontext.SaveChanges();
            return result;
        }
        public decimal? SumOfScoreObtainedByAppraisalId(long appraisalId)
        {
            return datacontext.HR_Performance_Appraisal_PS_Detail.Where(p => p.PA_ID == appraisalId).Sum(s => s.Score_Obtained);
        }

        //REVISED JOB DESCRPITION SECTION
        public long InsertRevisedJdDetail(HR_Performance_Appraisal_Revised_JD_Detail RevisedJd)
        {
            datacontext.HR_Performance_Appraisal_Revised_JD_Detail.Add(RevisedJd);
            int result = datacontext.SaveChanges();
            return result != 0 ? RevisedJd.PA_RJD_Detail_ID : result;
        }
        public long UpdateRevisedJdDetail()
        {
            int result = 0;
            result = datacontext.SaveChanges();
            return result;
        }
        public HR_Performance_Appraisal_Revised_JD_Detail GetRevisedJdDetailByID(long RevisedJd)
        {
            return datacontext.HR_Performance_Appraisal_Revised_JD_Detail.Where(j => j.PA_RJD_Detail_ID == RevisedJd).First();
        }
        public object GetRevisedJdDetail(long appraisalID)
        {
            var getData = from j in datacontext.HR_Performance_Appraisal_Revised_JD_Detail
                          where j.PA_ID == appraisalID
                          select new
                          {
                              j.Job_Description,
                              j.PA_RJD_Detail_ID
                          };
            return getData
                .ToList();
        }
        public object DeleteRevisedJd(long Id)
        {
            var query = datacontext.HR_Performance_Appraisal_Revised_JD_Detail.First(j => j.PA_RJD_Detail_ID == Id);
            datacontext.HR_Performance_Appraisal_Revised_JD_Detail.Remove(query);
            return datacontext.SaveChanges();
        }
        public long? InsertJobDescriptionMaster(EmpJobDescriptionMaster jobDescription)
        {
            ObjectResult<long?> result;
            result = datacontext.AppraisalInsertJobDescriptionMaster(
                    jobDescription.EmployeeID,
                    jobDescription.CompanyID,
                    jobDescription.EffectiveDate,
                    jobDescription.PreparedByID,
                    jobDescription.PreparedDate
                );
            return result.SingleOrDefault();
        }

        //TRAINING NEED SECTION
        public long InsertTrainingNeedDetail(HR_Performance_Appraisal_Training_Need_Detail TrainingNeed)
        {
            datacontext.HR_Performance_Appraisal_Training_Need_Detail.Add(TrainingNeed);
            int result = datacontext.SaveChanges();
            return result != 0 ? TrainingNeed.PA_TN_Detail_ID : result;
        }
        public long UpdateTrainingNeedDetail()
        {
            int result = 0;
            result = datacontext.SaveChanges();
            return result;
        }
        public HR_Performance_Appraisal_Training_Need_Detail GetTrainingNeedDetailByID(long TrainingNeed)
        {
            return datacontext.HR_Performance_Appraisal_Training_Need_Detail.Where(t => t.PA_TN_Detail_ID == TrainingNeed).First();
        }
        public object GetTrainingNeedDetail(long appraisalID)
        {
            var getData = from t in datacontext.HR_Performance_Appraisal_Training_Need_Detail
                          where t.PA_ID == appraisalID
                          select new
                          {
                              t.Training_Need,
                              t.PA_TN_Detail_ID
                          };
            return getData
                .ToList();
        }
        public object DeleteTrainingNeed(long Id)
        {
            var query = datacontext.HR_Performance_Appraisal_Training_Need_Detail.First(t => t.PA_TN_Detail_ID == Id);
            datacontext.HR_Performance_Appraisal_Training_Need_Detail.Remove(query);
            return datacontext.SaveChanges();
        }

        //NEW FUNCTIONAL GOAL SECTION
        public long InsertNewFunctionalGoalDetail(HR_Performance_Appraisal_New_FG_Detail NewFunctionalGoal)
        {
            datacontext.HR_Performance_Appraisal_New_FG_Detail.Add(NewFunctionalGoal);
            int result = datacontext.SaveChanges();
            return result != 0 ? NewFunctionalGoal.PA_NFG_Detail_ID : result;
        }
        public long InsertFunctionalGoalMaster(HRSetupEmployeeFunctionalGoalMaster FunctionalGoal)
        {
            datacontext.HRSetupEmployeeFunctionalGoalMasters.Add(FunctionalGoal);
            long result = datacontext.SaveChanges();
            return result != 0 ? FunctionalGoal.Employee_FG_Master_ID : result;
        }
        public long InsertAppraisalFunctionalGoal(HR_Performance_Appraisal_FG_Detail FunctionalGoal)
        {
            datacontext.HR_Performance_Appraisal_FG_Detail.Add(FunctionalGoal);
            long result = datacontext.SaveChanges();
            return result;
        }
        public long UpdateNewFunctionalGoalDetail()
        {
            int result = 0;
            result = datacontext.SaveChanges();
            return result;
        }
        public HR_Performance_Appraisal_New_FG_Detail GetNewFunctionalGoalDetailByID(long NewFunctionalGoal)
        {
            return datacontext.HR_Performance_Appraisal_New_FG_Detail.Where(f => f.PA_NFG_Detail_ID == NewFunctionalGoal).First();
        }
        public object GetNewFunctionalGoalDetail(long appraisalID)
        {
            var getData = from f in datacontext.HR_Performance_Appraisal_New_FG_Detail
                          where f.PA_ID == appraisalID
                          select new
                          {
                              f.Functional_Goal,
                              f.Weightage,
                              f.PA_NFG_Detail_ID
                          };
            return getData
                .ToList();
        }
        public object DeleteNewFunctionalGoal(long Id)
        {
            var query = datacontext.HR_Performance_Appraisal_New_FG_Detail.First(f => f.PA_NFG_Detail_ID == Id);
            datacontext.HR_Performance_Appraisal_New_FG_Detail.Remove(query);
            return datacontext.SaveChanges();
        }
        public long GetFunctionalGoalDetailIdByEmployeeId(long empId)
        {
            var getData = datacontext.HRSetupEmployeeFunctionalGoalMasters.Where(f => f.Employee_ID == empId).Select(f => f.HR_Setup_Employee_Functional_Goal_Detail).FirstOrDefault().FirstOrDefault().Employee_FG_Detail_ID;
            return getData;
        }

        //PERFORMANCE APPRAISAL LIST SECTION
        public object GetPerformanceAppraisalList(string userId, string status, int? periodDate, string transId, long? deptId, long? empId, int startRowIndex, int maximumRows)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            var GetPerformanceAppraisal = from a in datacontext.HR_Performance_Appraisal_Master

                                          join employeeCompany in datacontext.SetupEmployeeCompanyMasters on a.Employee_ID equals employeeCompany.EmployeeID into tempCompany
                                          from employeeCompany in tempCompany.DefaultIfEmpty()

                                          join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID into tempDeptDetail
                                          from deptDetail in tempDeptDetail.DefaultIfEmpty()

                                          join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into tempbranch
                                          from branch in tempbranch.DefaultIfEmpty()

                                          join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID into tempDept
                                          from dept in tempDept.DefaultIfEmpty()

                                          join eM in datacontext.EmployeePersonalMasters on a.Employee_ID equals eM.EmployeeID into Employee
                                          from eM in Employee.DefaultIfEmpty()

                                          join sa1 in datacontext.HR_SYSTEM_ACTIVITIES_MASTER on a.Transaction_ID equals sa1.Transaction_ID into sys
                                          from sa in sys.DefaultIfEmpty()

                                          join sentFrom in datacontext.EmployeePersonalMasters on sa.User_ID equals sentFrom.UserID
                                          join sentTo in datacontext.EmployeePersonalMasters on sa.Sent_To equals sentTo.UserID

                                          join e1 in datacontext.EmployeePersonalMasters on a.Prepared_By_ID equals e1.UserID into etemp1
                                          from et1 in etemp1.DefaultIfEmpty()

                                          where sa.Activity_Date == (from saMax in datacontext.HR_SYSTEM_ACTIVITIES_MASTER
                                                                     where saMax.Transaction_ID == a.Transaction_ID
                                                                     orderby saMax.Activity_Date descending
                                                                     select saMax).FirstOrDefault().Activity_Date
                                          && employeeCompany.EmployeeID == ((empId == 0) ? employeeCompany.EmployeeID : empId)
                                          && employeeCompany.DepartmentDetailID == ((deptId == 0) ? employeeCompany.DepartmentDetailID : deptId)
                                          && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                               where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                               select employeeCompany1.EffectiveDate).Max()
                                          orderby a.Transaction_ID descending
                                          select new
                                          {
                                              TransactionID = a.Transaction_ID,
                                              EmployeeID = a.Employee_ID,
                                              EmployeeName = eM.FirstName + (eM.MiddleName == null ? (" " + eM.LastName) : (" " + eM.MiddleName + " ") + eM.LastName),
                                              a.Status_ID,
                                              a.Approved1_By_ID,
                                              a.Approved2_By_ID,
                                              a.Approved3_By_ID,
                                              a.Appraisee_ID,
                                              PrePerdByName = et1.FirstName + (et1.MiddleName == null ? (" " + et1.LastName) : (" " + et1.MiddleName + " ") + et1.LastName),
                                              SentFrom = sa.User_ID,
                                              SendTo = sa.Sent_To,
                                              SendFromName = sentFrom.FirstName + (sentFrom.MiddleName == null ? (" " + sentFrom.LastName) : (" " + sentFrom.MiddleName + " ") + sentFrom.LastName),
                                              SendToName = sentTo.FirstName + (sentTo.MiddleName == null ? (" " + sentTo.LastName) : (" " + sentTo.MiddleName + " ") + sentTo.LastName),
                                              sa.Send_Date,
                                              employeeCompany.Designation,
                                              preperdDate = a.Prepared_Date,
                                              a.Appraisal_Period_From_Date,
                                              a.Appraisal_Period_To_Date,
                                              department = dept.Name + " " + branch.Branch_Name
                                          };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.SendTo == userId && a.Appraisee_ID == null && a.Status_ID != 3);
                        break;
                    case "Ongoing":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Approved3_By_ID == null && a.Status_ID != 3);
                        break;
                    case "Completed":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Approved3_By_ID != null && a.Status_ID != 3);
                        break;
                    case "Cancelled":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Status_ID == 3);
                        break;
                }
            }
            if (transId != "") GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.TransactionID.Contains(transId));

            if (empId != 0) GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.EmployeeID == empId);

            if (periodDate != null)
                GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Appraisal_Period_To_Date.Value.Year == periodDate);

            return GetPerformanceAppraisal.ToList()
                .GroupBy(g => g.TransactionID).Select(s => s.First())
                .Skip(startRowIndex)
                .Take(maximumRows);
        }
        public int CountPerformanceAppraisalList(string userId, string status, int? periodDate, string transId, long? deptId, long? empId, int startRowIndex, int maximumRows)
        {
            var GetPerformanceAppraisal = from a in datacontext.HR_Performance_Appraisal_Master

                                          join employeeCompany in datacontext.SetupEmployeeCompanyMasters on a.Employee_ID equals employeeCompany.EmployeeID into tempCompany
                                          from employeeCompany in tempCompany.DefaultIfEmpty()

                                          join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID into tempDeptDetail
                                          from deptDetail in tempDeptDetail.DefaultIfEmpty()

                                          join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into tempbranch
                                          from branch in tempbranch.DefaultIfEmpty()

                                          join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID into tempDept
                                          from dept in tempDept.DefaultIfEmpty()

                                          join eM in datacontext.EmployeePersonalMasters on a.Employee_ID equals eM.EmployeeID into Employee
                                          from eM in Employee.DefaultIfEmpty()
                                          join sa1 in datacontext.HR_SYSTEM_ACTIVITIES_MASTER on a.Transaction_ID equals sa1.Transaction_ID into sys
                                          from sa in sys.DefaultIfEmpty()

                                          join saOne in datacontext.EmployeePersonalMasters on sa.User_ID equals saOne.UserID
                                          join saTwo in datacontext.EmployeePersonalMasters on sa.Sent_To equals saTwo.UserID

                                          join e1 in datacontext.EmployeePersonalMasters on a.Prepared_By_ID equals e1.UserID into etemp1
                                          from et1 in etemp1.DefaultIfEmpty()

                                          where sa.Activity_Date == (from saMax in datacontext.HR_SYSTEM_ACTIVITIES_MASTER
                                                                     where saMax.Transaction_ID == a.Transaction_ID
                                                                     orderby saMax.Activity_Date descending
                                                                     select saMax).FirstOrDefault().Activity_Date
                                          && employeeCompany.EmployeeID == ((empId == 0) ? employeeCompany.EmployeeID : empId)
                                          && employeeCompany.DepartmentDetailID == ((deptId == 0) ? employeeCompany.DepartmentDetailID : deptId)
                                          && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                               where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                               select employeeCompany1.EffectiveDate).Max()
                                          orderby a.Transaction_ID descending
                                          select new
                                          {
                                              TransactionID = a.Transaction_ID,
                                              EmployeeID = a.Employee_ID,
                                              EmployeeName = eM.FirstName + (eM.MiddleName == null ? (" " + eM.LastName) : (" " + eM.MiddleName + " ") + eM.LastName),
                                              a.Status_ID,
                                              a.Approved1_By_ID,
                                              a.Approved2_By_ID,
                                              a.Approved3_By_ID,
                                              PrePerdByName = et1.FirstName + (et1.MiddleName == null ? (" " + et1.LastName) : (" " + et1.MiddleName + " ") + et1.LastName),
                                              SentFrom = sa.User_ID,
                                              SendTo = sa.Sent_To,
                                              SendFromName = saOne.FirstName + (saOne.MiddleName == null ? (" " + saOne.LastName) : (" " + saOne.MiddleName + " ") + saOne.LastName),
                                              SendToName = saTwo.FirstName + (saTwo.MiddleName == null ? (" " + saTwo.LastName) : (" " + saTwo.MiddleName + " ") + saTwo.LastName),
                                              sa.Send_Date,
                                              a.Appraisal_Period_To_Date,
                                              department = dept.Name + " " + branch.Branch_Name
                                          };
            if (status != string.Empty)
            {
                switch (status)
                {
                    case "Action Item":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.SendTo == userId && a.Approved1_By_ID == null && a.Status_ID != 3);
                        break;
                    case "Ongoing":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Approved3_By_ID == null && a.Status_ID != 3);
                        break;
                    case "Completed":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Approved3_By_ID != null && a.Status_ID != 3);
                        break;
                    case "Cancelled":
                        GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Status_ID == 3);
                        break;
                }
            }
            if (transId != "") GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.TransactionID.Contains(transId));

            if (empId != 0) GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.EmployeeID == empId);

            if (periodDate != null)
                GetPerformanceAppraisal = GetPerformanceAppraisal.Where(a => a.Appraisal_Period_To_Date.Value.Year == periodDate);

            return GetPerformanceAppraisal
                  .Count();
        }
        public string GetStatusByStatusID(int statusID)
        {
            return datacontext.SETUP_STATUS_MASTER.First(s => s.Status_ID == statusID).Status_Name;
        }

        //ROUTING SECTION
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            datacontext.HR_SYSTEM_ACTIVITIES_MASTER.Add(HRsystemActivity);
            return datacontext.SaveChanges();
        }
        public object GetSystemActvityTraining(string TransactionID)
        {
            return (from s in datacontext.HR_SYSTEM_ACTIVITIES_MASTER
                    join j in datacontext.EmployeePersonalMasters on s.Sent_To equals j.UserID into temp
                    from j in temp.DefaultIfEmpty()
                    where s.Transaction_ID == TransactionID
                    orderby s.Activity_Date descending
                    select new { s.Sent_Comments, s.Activity_Date, s.Activity_Type, s.Send_Date, s.User_ID, sentTo = j.UserID, SentName = j.FirstName + (j.MiddleName == null ? " " : j.MiddleName) + j.LastName }).ToList();
        }
    }
}
