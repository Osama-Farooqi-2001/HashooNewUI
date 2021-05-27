using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class AnnualPAppraisalBO
    {
        AnnualPAppraisalDO PApraisalDO = new AnnualPAppraisalDO(Connections.HUMAN_RESOURCE);

        //MASTER SECTION
        public string InsertPerformanceAppraisal(HR_Performance_Appraisal_Master performanceAppraisal)
        {
            return PApraisalDO.InsertPerformanceAppraisal(performanceAppraisal);
        }
        public long? UpdateSpecificRecord(HR_Performance_Appraisal_Master performanceAppraisal)
        {
            return PApraisalDO.UpdateSpecificRecord(performanceAppraisal);
        }
        public long UpdatePerformanceAppraisal()
        {
            return PApraisalDO.UpdatePerformanceAppraisal();
        }
        public string GetAppraisalSentTo(string TransactionID)
        {
            return PApraisalDO.GetAppraisalSentTo(TransactionID);
        }
        public HR_Performance_Appraisal_Master GetAppraisalByTransactionId(string transId)
        {
            return PApraisalDO.GetAppraisalByTransactionId(transId);
        }
        public HR_Performance_Appraisal_Master GetAppraisalById(long appraisalID)
        {
            return PApraisalDO.GetAppraisalById(appraisalID);
        }

        //INSERT MODE
        public object GetEmpPersonalInfoInsertMode(long empId)
        {
            return PApraisalDO.GetEmpPersonalInfoInsertMode(empId);
        }
        public object GetEmpPresentJdInsertMode(long empId)
        {
            return PApraisalDO.GetEmpPresentJdInsertMode(empId);
        }

        //EDIT MODE
        public object GetPersonalInfoEditMode(long appraisalID)
        {
            return PApraisalDO.GetPersonalInfoEditMode(appraisalID);
        }
        public object GetEducationEditMode(long appraisalID)
        {
            return PApraisalDO.GetEducationEditMode(appraisalID);
        }
        public object GetJdEditMode(long appraisalID)
        {
            return PApraisalDO.GetJdEditMode(appraisalID);
        }

        //ACHIEVEMENT SECTION
        public long InsertAchievementDetail(HR_Performance_Appraisal_Achievements_Detail Appraisal)
        {
            return PApraisalDO.InsertAchievementDetail(Appraisal);
        }
        public long UpdateAchievementDetail()
        {
            return PApraisalDO.UpdateAchievementDetail();
        }
        public HR_Performance_Appraisal_Achievements_Detail GetAchievementDetailByID(long APDetailID)
        {
            return PApraisalDO.GetAchievementDetailByID(APDetailID);
        }
        public object GetAchievementDetail(long appraisalID)
        {
            return PApraisalDO.GetAchievementDetail(appraisalID);
        }
        public object DeleteAchievement(long Id)
        {
            return PApraisalDO.DeleteAchievement(Id);
        }

        //CURRENT FUNCTIONAL GOAL SECTION
        public long UpdateFunctionalGoal()
        {
            return PApraisalDO.UpdateFunctionalGoal();
        }
        public object GetCurrentAppraisalFunctionalGoal()
        {
            return PApraisalDO.GetCurrentAppraisalFunctionalGoal();
        }

        //PERSONAL SKILL RATING SECTION
        public object GetPersonalSkillRating()
        {
            return PApraisalDO.GetPersonalSkillRating();
        }
        public object GetFinalRating()
        {
            return PApraisalDO.GetFinalRating();
        }
        public object GetPersonalSkill(long appraisalID)
        {
            return PApraisalDO.GetPersonalSkill(appraisalID);
        }
        public HR_Performance_Appraisal_PS_Detail GetPersonalSkillById(long PsDetailID)
        {
            return PApraisalDO.GetPersonalSkillById(PsDetailID);
        }
        public long UpdatePersonalSkillDetail()
        {
            return PApraisalDO.UpdatePersonalSkillDetail();
        }
        public decimal? SumOfScoreObtainedByAppraisalId(long appraisalId)
        {
            return PApraisalDO.SumOfScoreObtainedByAppraisalId(appraisalId);
        }

        //REVISED JOB DESCRPITION SECTION
        public long InsertRevisedJdDetail(HR_Performance_Appraisal_Revised_JD_Detail RevisedJd)
        {
            return PApraisalDO.InsertRevisedJdDetail(RevisedJd);
        }
        public long UpdateRevisedJdDetail()
        {
            return PApraisalDO.UpdateRevisedJdDetail();
        }
        public HR_Performance_Appraisal_Revised_JD_Detail GetRevisedJdDetailByID(long RevisedJd)
        {
            return PApraisalDO.GetRevisedJdDetailByID(RevisedJd);
        }
        public object GetRevisedJdDetail(long appraisalID)
        {
            return PApraisalDO.GetRevisedJdDetail(appraisalID);
        }
        public object DeleteRevisedJd(long Id)
        {
            return PApraisalDO.DeleteRevisedJd(Id);
        }
        public long? InsertJobDescriptionMaster(EmpJobDescriptionMaster jobDescription)
        {
            return PApraisalDO.InsertJobDescriptionMaster(jobDescription);
        }

        //TRAINING NEED SECTION
        public long InsertTrainingNeedDetail(HR_Performance_Appraisal_Training_Need_Detail TrainingNeed)
        {
            return PApraisalDO.InsertTrainingNeedDetail(TrainingNeed);
        }
        public long UpdateTrainingNeedDetail()
        {
            return PApraisalDO.UpdateTrainingNeedDetail();
        }
        public HR_Performance_Appraisal_Training_Need_Detail GetTrainingNeedDetailByID(long TrainingNeed)
        {
            return PApraisalDO.GetTrainingNeedDetailByID(TrainingNeed);
        }
        public object GetTrainingNeedDetail(long appraisalID)
        {
            return PApraisalDO.GetTrainingNeedDetail(appraisalID);
        }
        public object DeleteTrainingNeed(long Id)
        {
            return PApraisalDO.DeleteTrainingNeed(Id);
        }

        //NEW FUNCTIONAL GOAL SECTION
        public long InsertNewFunctionalGoalDetail(HR_Performance_Appraisal_New_FG_Detail NewFunctionalGoal)
        {
            return PApraisalDO.InsertNewFunctionalGoalDetail(NewFunctionalGoal);
        }
        public long InsertFunctionalGoalMaster(HRSetupEmployeeFunctionalGoalMaster FunctionalGoal)
        {
            return PApraisalDO.InsertFunctionalGoalMaster(FunctionalGoal);
        }
        public long InsertAppraisalFunctionalGoal(HR_Performance_Appraisal_FG_Detail FunctionalGoal)
        {
            return PApraisalDO.InsertAppraisalFunctionalGoal(FunctionalGoal);
        }
        public long UpdateNewFunctionalGoalDetail()
        {
            return PApraisalDO.UpdateNewFunctionalGoalDetail();
        }
        public HR_Performance_Appraisal_New_FG_Detail GetNewFunctionalGoalDetailByID(long NewFunctionalGoal)
        {
            return PApraisalDO.GetNewFunctionalGoalDetailByID(NewFunctionalGoal);
        }
        public object GetNewFunctionalGoalDetail(long appraisalID)
        {
            return PApraisalDO.GetNewFunctionalGoalDetail(appraisalID);
        }
        public HR_Performance_Appraisal_FG_Detail GetEditModeFunctionalGoalDetailByID(long FunctionalGoal)
        {
            return PApraisalDO.GetEditModeFunctionalGoalDetailByID(FunctionalGoal);
        }
        public object GetFunctionalGoalEditModeDetail(long appraisalId)
        {
            return PApraisalDO.GetFunctionalGoalEditModeDetail(appraisalId);
        }
        public object DeleteNewFunctionalGoal(long Id)
        {
            return PApraisalDO.DeleteNewFunctionalGoal(Id);
        }

        //GET PERFOMANCE APPRAISAL LIST SECTION
        public object GetPerformanceAppraisalList(string userId, string status, int? periodDate, string transId, long? deptId, long? empId, int startRowIndex, int maximumRows)
        {
            return PApraisalDO.GetPerformanceAppraisalList(userId, status, periodDate, transId, deptId, empId, startRowIndex, maximumRows);
        }
        public int CountPerformanceAppraisalList(string userId, string status, int? periodDate, string transId, long? deptId, long? empId, int startRowIndex, int maximumRows)
        {
            return PApraisalDO.CountPerformanceAppraisalList(userId, status, periodDate, transId, deptId, empId, startRowIndex, maximumRows);
        }
        public string GetStatusByStatusID(int statusID)
        {
            return PApraisalDO.GetStatusByStatusID(statusID);
        }

        //ROUTING SECTION
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            return PApraisalDO.InsertHRsystemActivity(HRsystemActivity);
        }
        public object GetSystemActvityTraining(string TransactionID)
        {
            return PApraisalDO.GetSystemActvityTraining(TransactionID);
        }
    }
}
