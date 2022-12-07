using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;

namespace SecurityCS.BAL
{
    public class DashboardBO
    {
        #region Declaration
        DashboardDO DBDO = new DashboardDO(Connections.SECURITY);
        #endregion

        #region Methods
        public Result DashboardStartupData(string EmployeeID)
        {
            return DBDO.DashboardStartupData(EmployeeID);
        }

        public Result Get_AMR_GENERATED_List(int _strRecord, int _maxRecord, string _Status, string _UserID)
        {
            return DBDO.Get_AMR_GENERATED_List(_strRecord, _maxRecord, _Status, _UserID);
        }

        public Result Get_AMR_PENDING_List(int _strRecord, int _maxRecord, string _Status, string _UserID)
        {
            return DBDO.Get_AMR_PENDING_List(_strRecord, _maxRecord, _Status, _UserID);
        }

        public Result Get_AMR_List_MY_APPROVAL_DISAPPROVAL(string _UserID)
        {
            return DBDO.Get_AMR_List_MY_APPROVAL_DISAPPROVAL(_UserID);
        }

        public Result Get_AMR_List_MY_PO_APPROVAL_DISAPPROVAL(string _UserID)
        {
            return DBDO.Get_AMR_List_MY_PO_APPROVAL_DISAPPROVAL(_UserID);
        }

        public Result Get_PO_List_MY_PENDING_PO(string _UserID)
        {
            return DBDO.Get_PO_List_MY_PENDING_PO(_UserID);
        }

        public Result Get_PO_List_MY_RECEIPT(string _UserID)
        {
            return DBDO.Get_PO_List_MY_RECEIPT(_UserID);
        }

        public Result Get_List_MY_ISSUE(string _UserID)
        {
            return DBDO.Get_List_MY_ISSUE(_UserID);
        }

        public Result Get_AMR_List_PENDING_COUNT(string _UserID, int _companyId)
        {
            return DBDO.Get_AMR_List_PENDING_COUNT(_UserID, _companyId);
        }

        public Result GetAvailableBudget(Int64 _expenseBudgetID)
        {
            return DBDO.GetAvailableBudget(_expenseBudgetID);
        }

        public Result Get_Searched_Transaction(string _TransactionID,string _Prefix,string _UserID)
        {
            return DBDO.Get_Searched_Transaction(_TransactionID, _Prefix, _UserID);
        }

        public Result Get_PO_List_MY_PENDING_PO_FOR_SUPPLIER( string _UserID)
        {
            return DBDO.Get_PO_List_MY_PENDING_PO_FOR_SUPPLIER( _UserID);
        }

        public Result Get_BPO_List_MY_PENDING_BPO_FOR_SUPPLIER(string _UserID)
        {
            return DBDO.Get_BPO_List_MY_PENDING_BPO_FOR_SUPPLIER(_UserID);
        }

        public Result SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR(string _UserID)
        {
            return DBDO.SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR(_UserID);
        }
        #endregion
    }

}
