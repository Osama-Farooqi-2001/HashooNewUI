
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class SetupMarkInvoicesBO
    {
        SetupMarkInvoicesDO SMIDO = new SetupMarkInvoicesDO(Connections.SECURITY);

        #region "SetupMarkInvoices"
        public Result GetInvoices(int _strRecord, int _maxRecord, string userid, string fromDate, string toDate, string fromInvoice, string toInvoice)
        {
            return SMIDO.GetInvoices(_strRecord, _maxRecord, userid, fromDate, toDate, fromInvoice, toInvoice);
        }

        public Result GetInvoicesDetail(string Transaction_ID)
        {
            return SMIDO.GetInvoicesDetail(Transaction_ID);
        }

        public Result MarkPaidToMultipleInvoices(string Transaction, string VendorInvoiceNo, string UserID)
        {
            return SMIDO.MarkPaidToMultipleInvoices(Transaction,VendorInvoiceNo, UserID);
        }

        public Result InsertRecord(string userID, string transactionID, int formID, string activityType, string sentTO, string sentComments)
        {
            ArrayList data = new ArrayList();
            SqlCommand objCommand = new SqlCommand();

            data.Add(new SqlParameter("@User_ID", userID));
            data.Add(new SqlParameter("@Transaction_ID", transactionID));
            data.Add(new SqlParameter("@Form_ID", formID));
            data.Add(new SqlParameter("@Activity_Type", activityType));
            data.Add(new SqlParameter("@Sent_To", sentTO));
            data.Add(new SqlParameter("@Sent_Comments", sentComments));
            data.Add(new SqlParameter("@Activity_Date", DateTime.Now));
            data.Add(new SqlParameter("@Send_Date", DateTime.Now));
            return SMIDO.InsertRecord(data);
        }
        #endregion
    }
}
