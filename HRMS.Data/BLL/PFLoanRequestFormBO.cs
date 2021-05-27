using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class PFLoanRequestFormBO
    {
        PFLoanRequestFormDO PFLoanRequestFormDLL = new PFLoanRequestFormDO(Connections.HUMAN_RESOURCE);
        public string InsertPFLoanRequest(HR_PF_Loan_Application PFLoanRequestForm)
        {
            return PFLoanRequestFormDLL.InsertPFLoanRequest(PFLoanRequestForm);
        }
        //public long UpdatePersonnelRecruitment(PersonnelRecruitmentMaster PersonnelRecruitment)
        //{
        //    return PersonnalRecuritmentDLL.UpdatePersonnelRecruitment(PersonnelRecruitment);
        //}
        //public object GetPersonnelRecruitment(string userid, string status, string recruitmentstatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, int? employmentstatus,long? dept, int startRowIndex, int maximumRows) 
        //{
        //    return PersonnalRecuritmentDLL.GetPersonnelRecruitment(userid, status, recruitmentstatus, dateFrom, dateTo, transactionid, employmentstatus, dept, startRowIndex, maximumRows);
        //}
        //public int CountPersonnelRecruitment(string userid, string status, string recruitmentstatus, DateTime? dateFrom, DateTime? dateTo,string transactionid,int? employmentstatus,long? dept, int startRowIndex, int maximumRows)
        //{
        //    return PersonnalRecuritmentDLL.CountPersonnelRecruitment(userid, status, recruitmentstatus, dateFrom, dateTo, transactionid, employmentstatus,dept);
        //}     
        public HR_PF_Loan_Application GetPFLoanByID(long PFLoanID)
        {
            return PFLoanRequestFormDLL.GetPFLoanByID(PFLoanID);
        }
        public HR_PF_Loan_Application GetPFLoanByTransactionID(string TransactionID)
        {
            return PFLoanRequestFormDLL.GetPFLoanByTransactionID(TransactionID);
        }
        //public object GetEmployeeState()
        //{
        //    return PersonnalRecuritmentDLL.GetEmployeeState();
        //}
        //public object GetDeaprtBrnach()
        //{
        //    return PersonnalRecuritmentDLL.GetDeaprtBrnach();
        //}
        //public object GetAdminMaterial()
        //{
        //    return PersonnalRecuritmentDLL.GetAdminMaterial();
        //}
        //////////////////////////////////////////////////////////////////////////////////Detail
        //public long InsertPersonnelRecruitmentDetail(SetupPersonnelRecruitmentDetail PersonnelRecruitmentDetail)
        //{
        //    return PersonnalRecuritmentDLL.InsertPersonnelRecruitmentDetail(PersonnelRecruitmentDetail);
        //}
        public long UpdatePFLoan(HR_PF_Loan_Application PFLoan)
        {
            return PFLoanRequestFormDLL.UpdatePFLoan(PFLoan);
        }
        //public object GetPersonnelRecruitmentDetail(long PersonnelRecruitmentMasterID)
        //{
        //    return PersonnalRecuritmentDLL.GetPersonnelRecruitmentDetail(PersonnelRecruitmentMasterID);
        //}
        //public SetupPersonnelRecruitmentDetail GetPersonnelRecruitmentDetailByID(long PersonnelRecruitmentDetailByID)
        //{
        //    return PersonnalRecuritmentDLL.GetPersonnelRecruitmentDetailByID(PersonnelRecruitmentDetailByID);
        //}
        //public object DeleteAdminMaterial(long admId)
        //{
        //    return PersonnalRecuritmentDLL.DeleteAdminMaterial(admId);
        //}
        ////////////////////////////////////////////////////////////////////////////////Routing
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            return PFLoanRequestFormDLL.InsertHRsystemActivity(HRsystemActivity);
        }
        public object GetSystemActvityRecruitment(string TransactionID)
        {
            return PFLoanRequestFormDLL.GetSystemActvityRecruitment(TransactionID);
        }
        //////////////////////////////////////////////////////////////////////////////gET rOLES
        //public SECURITY_ROLE_RIGHTS GetFormRights(int formId, string userId)
        //{
        //    return PersonnalRecuritmentDLL.GetFormRights(formId, userId);
        //}
        public string GetPFLoanSentTo(string TransactionID)
        {
            return PFLoanRequestFormDLL.GetPFLoanSentTo(TransactionID);
        }
        //public object GetEmploymentLevel()
        //{
        //    return PersonnalRecuritmentDLL.GetEmploymentLevel();
        //}

        public object GetJoiningDateByID(long empID)
        {
            return PFLoanRequestFormDLL.GetJoiningDateByID(empID);
        }


        public object GetEmployeeDeptByID(long empID)
        {
            return PFLoanRequestFormDLL.GetEmployeeDeptByID(empID);
        }

        public object PopupSearchEmployeeByRightGeneral(string name)
        {
            return PFLoanRequestFormDLL.PopupSearchEmployeeByRightGeneral(name);
        
        }

        public int CountPopupSearchEmployeeByRightGeneral(string name, long id, int startRowIndex, int maximumRows,int formid)
        {

            return PFLoanRequestFormDLL.CountPopupSearchEmployeeByRightGeneral(name, id, startRowIndex, maximumRows, formid);
        }
    }
}
