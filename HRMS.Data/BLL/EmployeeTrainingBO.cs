using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DAL;
using Modules.Common;
using System.Data;

namespace HRMS.Data.BLL
{
    public class EmployeeTrainingBO
    {
        //CREATE A NEW INSTANCE EMPLOYEE TRAINING DATA ACCESS LAYER CLASS
        EmployeeTrainingDAL empTraining = new EmployeeTrainingDAL(Connections.HUMAN_RESOURCE);

        //MASTER
        public object GetEmpTraining(string userid, string status, DateTime? dateFrom, DateTime? dateTo, int transStatus, string transactionid, long empID, string courseTitle, int startRowIndex, int maximumRows)
        {
            return empTraining.GetEmpTraining(userid, status, dateFrom, dateTo, transStatus, transactionid, empID, courseTitle, startRowIndex, maximumRows);
        }
        public int CountEmpTraining(string userid, string status, DateTime? dateFrom, DateTime? dateTo, int transStatus, string transactionid, long empID, string courseTitle, int startRowIndex, int maximumRows)
        {
            return empTraining.CountEmpTraining(userid, status, dateFrom, dateTo, transStatus, transactionid, empID, courseTitle, startRowIndex, maximumRows);
        }
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            return empTraining.InsertHRsystemActivity(HRsystemActivity);
        }
        public object GetSystemActvityTraining(string TransactionID)
        {
            return empTraining.GetSystemActvityTraining(TransactionID);
        }
        public string GetTrainingSentTo(string TransactionID)
        {
            return empTraining.GetTrainingSentTo(TransactionID);
        }
        public HR_Employee_Training_Request GetEmpTrainingByTransactionID(string TransactionID)
        {
            return empTraining.GetEmpTrainingByTransactionID(TransactionID);
        }
        public string InsertEmpTraining(HR_Employee_Training_Request empTrainingRequest, string empIDs)
        {
            return empTraining.InsertEmpTraining(empTrainingRequest, empIDs);
        }
        public long UpdateEmpTraining(HR_Employee_Training_Request empTrainingRequest)
        {
            return empTraining.UpdateEmpTraining(empTrainingRequest);
        }

        //DETAIL
        public IEnumerable<HR_Employee_Training_Request_Detail> GetDetailByTransactionID(string TransactionID)
        {
            return empTraining.GetDetailByTransactionID(TransactionID);
        }
        public IEnumerable<HR_Employee_Training_Request_Detail> GetDetailByMasterId(long empTrainingID)
        {
            return empTraining.GetDetailByMasterId(empTrainingID);
        }
        public HR_Employee_Training_Request GetTrainingByID(long tID)
        {
            return empTraining.GetTrainingByID(tID);
        }
        public HR_Employee_Training_Request_Detail GetTrainingDetailByID(long tDetailID)
        {
            return empTraining.GetTrainingDetailByID(tDetailID);
        }
        public long InsertEmpTrainingDetail(HR_Employee_Training_Request_Detail empTrainingRequestDetail)
        {
            return empTraining.InsertEmpTrainingDetail(empTrainingRequestDetail);
        }
        public long UpdateEmpTrainingDetail(HR_Employee_Training_Request_Detail empTrainingRequestDetail)
        {
            return empTraining.UpdateEmpTrainingDetail(empTrainingRequestDetail);
        }
        public string GetEmployeeNameByEmpId(long EmpId)
        {
            return empTraining.GetEmployeeNameByEmpId(EmpId);
        }
        public string GetEmployeeDeptByEmpId(long EmpId)
        {
            return empTraining.GetEmployeeDeptByEmpId(EmpId);
        }
        public object DeleteEmpTrainingDetail(long Id)
        {
            return empTraining.DeleteEmpTrainingDetail(Id);
        }
        public string GetStatusByStatusID(int statusID)
        {
            return empTraining.GetStatusByStatusID(statusID);
        }

        //public object GetEmployeeList(string prefixText, int formID)
        //{
        //    return empTraining.GetEmployeeList(prefixText, formID);
        //}
    }
}
