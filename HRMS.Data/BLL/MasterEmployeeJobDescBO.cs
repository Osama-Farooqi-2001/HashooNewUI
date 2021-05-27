using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterEmployeeJobDescBO
    {
        MasterEmployeeJobDescDO EmpJD = new MasterEmployeeJobDescDO(Connections.HUMAN_RESOURCE);

        public object GetJD(int startRowIndex, int maximumRows, long empID, long compID) 
        {
            return EmpJD.GetJD(startRowIndex, maximumRows, empID, compID);
        }
        public int CountJD(int startRowIndex, int maximumRows, long empID, long compID)
        {
            return EmpJD.CountJD(startRowIndex, maximumRows, empID, compID);
        }

        public object GetJobDescriptionDetail(long JdID)
        {
            return EmpJD.GetJobDescriptionDetail(JdID);
        }
        public IEnumerable<EmpJobDescriptionDetail> GetJDdetail(long EmpJDid)
        {
            return EmpJD.GetJDdetail(EmpJDid);
        }
        public EmpJobDescriptionMaster GetJdID(long JdID) 
        {
            return EmpJD.GetJDByID(JdID);
        }
        public EmpJobDescriptionDetail GetJDdetailByID(long JdDetailID)
        {
            return EmpJD.GetJDdetailByID(JdDetailID);
        }
        public long InsertJD(EmpJobDescriptionMaster EmployeeJD)
        {
            return EmpJD.InsertJD(EmployeeJD);
        }
        public long UpdateJD(EmpJobDescriptionMaster EmployeeJD)
        {
            return EmpJD.UpdateJD(EmployeeJD);
        }
        public long InsertJDdetail(EmpJobDescriptionDetail EmpJobDescription)
        {
            return EmpJD.InsertJDdetail(EmpJobDescription);
        }
        public long UpdateJDdetail(EmpJobDescriptionDetail EmpJobDescription)
        {
            return EmpJD.UpdateJDdetail(EmpJobDescription);

        }
        public object DeleteJdDetail(long Id)
        {
            return EmpJD.DeleteJdDetail(Id);
        }
    }
}
