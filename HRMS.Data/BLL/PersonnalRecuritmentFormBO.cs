using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class PersonnalRecuritmentFormBO
    {
        PersonnalRecuritmentFormDO PersonnalRecuritmentDLL = new PersonnalRecuritmentFormDO(Connections.HUMAN_RESOURCE);
        public string InsertPersonnelRecruitment(PersonnelRecruitmentMaster PersonnelRecruitment, string adminMaterial, string comments, string functionalGoal, string weightage)
        {
            return PersonnalRecuritmentDLL.InsertPersonnelRecruitment(PersonnelRecruitment, adminMaterial, comments, functionalGoal, weightage);
        }
        public long UpdatePersonnelRecruitment(PersonnelRecruitmentMaster PersonnelRecruitment)
        {
            return PersonnalRecuritmentDLL.UpdatePersonnelRecruitment(PersonnelRecruitment);
        }
        public object GetPersonnelRecruitment(string userid, string status, int recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus, long? dept, int startRowIndex, int maximumRows)
        {
            return PersonnalRecuritmentDLL.GetPersonnelRecruitment(userid, status, recruitmentstatus, dateFrom, dateTo, transactionid, employmentstatus, dept, startRowIndex, maximumRows);
        }
        public int CountPersonnelRecruitment(string userid, string status, int recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus, long? dept, int startRowIndex, int maximumRows)
        {
            return PersonnalRecuritmentDLL.CountPersonnelRecruitment(userid, status, recruitmentstatus, dateFrom, dateTo, transactionid, employmentstatus, dept);
        }
        public PersonnelRecruitmentMaster GetPersonnelRecruitmentByID(long PersonnelRecruitmentID)
        {
            return PersonnalRecuritmentDLL.GetPersonnelRecruitmentByID(PersonnelRecruitmentID);
        }
        public PersonnelRecruitmentMaster GetPersonnelRecruitmentByTransactionID(string TransactionID)
        {
            return PersonnalRecuritmentDLL.GetPersonnelRecruitmentByTransactionID(TransactionID);
        }
        public object GetEmployeeState()
        {
            return PersonnalRecuritmentDLL.GetEmployeeState();
        }
        public object GetDeaprtBrnach()
        {
            return PersonnalRecuritmentDLL.GetDeaprtBrnach();
        }
        public object GetEmployeeDeptByUserId(string UserId)
        {
            return PersonnalRecuritmentDLL.GetEmployeeDeptByUserId(UserId);
        }
        public object GetAdminMaterial()
        {
            return PersonnalRecuritmentDLL.GetAdminMaterial();
        }
        ////////////////////////////////////////////////////////////////////////////////Detail
        public long InsertPersonnelRecruitmentDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        {
            return PersonnalRecuritmentDLL.InsertPersonnelRecruitmentDetail(PersonnelRecruitmentDetail);
        }
        public long UpdatePersonnelRecruitmentDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        {
            return PersonnalRecuritmentDLL.UpdateLeaveApplicationDetail(PersonnelRecruitmentDetail);
        }
        public object GetPersonnelRecruitmentDetail(long PersonnelRecruitmentMasterID)
        {
            return PersonnalRecuritmentDLL.GetPersonnelRecruitmentDetail(PersonnelRecruitmentMasterID);
        }
        public SetupPersonnelRecruitmentDetail GetPersonnelRecruitmentDetailByID(long PersonnelRecruitmentDetailByID)
        {
            return PersonnalRecuritmentDLL.GetPersonnelRecruitmentDetailByID(PersonnelRecruitmentDetailByID);
        }
        public object DeleteAdminMaterial(long admId)
        {
            return PersonnalRecuritmentDLL.DeleteAdminMaterial(admId);
        }
        //////////////////////////////////////////////////////////////////////////////Routing
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            return PersonnalRecuritmentDLL.InsertHRsystemActivity(HRsystemActivity);
        }
        public object GetSystemActvityRecruitment(string TransactionID)
        {
            return PersonnalRecuritmentDLL.GetSystemActvityRecruitment(TransactionID);
        }
        ////////////////////////////////////////////////////////////////////////////gET rOLES
        public SECURITY_ROLE_RIGHTS GetFormRights(int formId, string userId)
        {
            return PersonnalRecuritmentDLL.GetFormRights(formId, userId);
        }
        public string GetRecrutimentSentTo(string TransactionID)
        {
            return PersonnalRecuritmentDLL.GetRecrutimentSentTo(TransactionID);
        }
        public object GetEmploymentLevel()
        {
            return PersonnalRecuritmentDLL.GetEmploymentLevel();
        }
        public string GetStatusByStatusID(int statusID)
        {
            return PersonnalRecuritmentDLL.GetStatusByStatusID(statusID);
        }

        public SetupPersonnelRecruitmentDetail GetAdminDetailById(long adminId)
        {
            return PersonnalRecuritmentDLL.GetAdminDetailById(adminId);
        }
        public IEnumerable<SetupPersonnelRecruitmentDetail> GetAdminMaterialDetail(long adminId)
        {
            return PersonnalRecuritmentDLL.GetAdminMaterialDetail(adminId);
        }
        public string GetAdminMaterialName(long adminMaterialId)
        {
            return PersonnalRecuritmentDLL.GetAdminMaterialName(adminMaterialId);
        }

        //MULTIPLE FUNCTIONAL GOAL ADD
        public long InsertFunctionalGoalDetail(HR_Personnel_Recruitment_FG_Detail functionalGoal)
        {
            return PersonnalRecuritmentDLL.InsertFunctionalGoalDetail(functionalGoal);
        }
        public int UpdateFunctionalGoalDetail(HR_Personnel_Recruitment_FG_Detail functionalGoal)
        {
            return PersonnalRecuritmentDLL.UpdateFunctionalGoalDetail(functionalGoal);
        }
        public HR_Personnel_Recruitment_FG_Detail GetFunctionalGoalByID(long FunctionalGoalID)
        {
            return PersonnalRecuritmentDLL.GetFunctionalGoalByID(FunctionalGoalID);
        }
        public IEnumerable<HR_Personnel_Recruitment_FG_Detail> GetFunctionalGoaldetail(long FunctionalGoalID)
        {
            return PersonnalRecuritmentDLL.GetFunctionalGoaldetail(FunctionalGoalID);
        }
        public object DeleteFgDetail(long Id)
        {
            return PersonnalRecuritmentDLL.DeleteFgDetail(Id);
        }
    }
}
