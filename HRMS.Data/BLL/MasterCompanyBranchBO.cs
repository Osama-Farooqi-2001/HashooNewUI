using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterCompanyBranchBO
    {
        MasterCompanyBranchDO EmpCo = new MasterCompanyBranchDO(Connections.HUMAN_RESOURCE);
        public object GetCompanyName()
        {
            return EmpCo.GetCompanyName();
        }
        public object GetRootBranch()
        {
            return EmpCo.GetRootBranch();
        }
        public long InsertCompanyBranch(SetupBranchMaster BranchMaster)
        {
            return EmpCo.InsertCompanyBranch(BranchMaster);
        }

        public object GetCompanyBranch(int startRowIndex, int maximumRows) 
        {
            return EmpCo.GetCompanyBranch(startRowIndex, maximumRows);
        }
        public int CountCompanyBranch(int startRowIndex, int maximumRows)
        {
            return EmpCo.CountCompanyBranch(startRowIndex, maximumRows);
        }


        public SetupBranchMaster GetBranchDataByID(long BranchID)
        {
            return EmpCo.GetBranchDataByID(BranchID);
        }
        public long UpdateCompanyBranch(SetupBranchMaster CompanyBranch)
        {
            return EmpCo.UpdateCompanyBranch(CompanyBranch);
        }
        public object GetCharOfAccountData(string CoaName) 
        {
            return EmpCo.GetCharOfAccountData(CoaName);
        }

        public object SearchCOA(string CoaName, int startRowIndex, int maximumRows)
        {
            return EmpCo.SearchCOA(CoaName, startRowIndex, maximumRows); 
        }
        public int CountSearchCOA(string CoaName, int startRowIndex, int maximumRows)
        {
            return EmpCo.CountSearchCOA(CoaName, startRowIndex, maximumRows);
        }

        public int CheckBranchExists(long BranchID)
        {
            return EmpCo.CheckBranchExists(BranchID);
        }

        public object GetCompanyBranchFind(string BranchName)
        {
            return EmpCo.GetCompanyBranchFind(BranchName);
        }
    }
}
