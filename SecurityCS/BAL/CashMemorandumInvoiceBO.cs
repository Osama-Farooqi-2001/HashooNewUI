using Modules.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using System.Data;

namespace SecurityCS.BAL
{
    public class CashMemorandumInvoiceBO
    {
        #region Declaration

        CashmemorandumInvoiceDO CMIDO = new CashmemorandumInvoiceDO(Connections.SECURITY);

        #endregion

        public Result GetStartUpData(string UserID)
        {
            return CMIDO.GetStartUpData(UserID);
        }

        public Result GetPOS(int Supplier)
        {
            return CMIDO.GetPOS(Supplier);
        }

        public Result GetItemDetail(int POID)
        {
            return CMIDO.GetItemDetail(POID);
        }

        public Result CheckCashMemo(string POID)
        {
            return CMIDO.CheckCashMemo(POID);
        }

        public Result InsertRecord(DateTime TransactionDate, int SupplierID, int DeparmentID, int PropertyID, int POID, string RefNo, string Comment, string CreatedBy, string ModifiedBy, string CloseBy, int CashMemorandumInvoice, int sentTo, DataTable ItemTable)
        {
            return CMIDO.InsertMasterRecord(TransactionDate, SupplierID, DeparmentID, PropertyID, POID, RefNo, Comment, CreatedBy, ModifiedBy, CloseBy, CashMemorandumInvoice, sentTo, ItemTable);
        }

        public Result GetCashMemoInvoiceData(long CashMemoID)
        {
            return CMIDO.GetCashMemoInvoiceData(CashMemoID);
        }

        public Result GetCashMemoInvoiceList(string Status, Nullable<Int32> Transaction_ID, Nullable<Int32> Source_ref_ID, Nullable<Int32> Supplier_ID, string UserID, string FromDate, string ToDate, string Item, int _strRecord, int _formID)
        {
            return CMIDO.GetCashMemoInvoiceList(Status, Transaction_ID, Source_ref_ID, Supplier_ID, UserID, FromDate, ToDate, Item, _strRecord, _formID);
        }

        public Result GetCMIReport(long strCashMemoID)
        {
            return CMIDO.GetCMIReport(strCashMemoID);
        }
    }
}