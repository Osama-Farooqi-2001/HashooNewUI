using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
   public class MasterSupplierSetupReportBO
    {
        MasterSupplierSetupReportDO MSSRDO = new MasterSupplierSetupReportDO(Connections.SECURITY);

        public Result GETMSSR_Report(int RowIndex, int Pagesize, string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction,int Property_Id, int Company_Id)
        {
            return MSSRDO.GETMSSR_Report(RowIndex, Pagesize, supplierName, Supplier_COA_Code, NTNo, User_ID, PrimaryEmail, TransactionId, Status, LastApproved, PreparedBy, LastSentTo, FromDate, ToDate, PendingAction, Property_Id, Company_Id);
        }

        public Result GetStartUpReportData()
        {
            return MSSRDO.GetStartUpReportData();
        }

        public Result GetChildSupplierReport(string SPTransaction_ID, string Status)
        {
            return MSSRDO.GetChildSupplierReport(SPTransaction_ID, Status);
        }

        public Result GetChildSupplierReportExcel(string SPTransaction_ID, string Status)
        {
            return MSSRDO.GetChildSupplierReportExcel(SPTransaction_ID, Status);
        }

        public Result GetMSSRReportExcel(string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            return MSSRDO.GETMSSRReportExcel(supplierName, Supplier_COA_Code, NTNo, User_ID, PrimaryEmail, TransactionId, Status, LastApproved, PreparedBy, LastSentTo, FromDate, ToDate, PendingAction, Property_Id, Company_Id);
        }

        public Result GETMSSR_Request_Report(int RowIndex, int Pagesize, string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            return MSSRDO.GETMSSR_Request_Report(RowIndex, Pagesize, supplierName, Supplier_COA_Code, NTNo, User_ID, PrimaryEmail, TransactionId, Status, LastApproved, PreparedBy, LastSentTo, FromDate, ToDate, PendingAction, Property_Id, Company_Id);
        }
        public Result GetMSSRRequestReportExcel(string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            return MSSRDO.GETMSSRRequestReportExcel(supplierName, Supplier_COA_Code, NTNo, User_ID, PrimaryEmail, TransactionId, Status, LastApproved, PreparedBy, LastSentTo, FromDate, ToDate, PendingAction,Property_Id, Company_Id);
        }
    }
}
