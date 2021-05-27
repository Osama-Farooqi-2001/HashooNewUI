using System;
using Modules.Common;
using System.Data.SqlClient;
using RFQ.DAL;
using System.Collections;

public class SystemActivityBusinessObject
{
    SystemActivityDataObject saDO = new SystemActivityDataObject(Connections.Procurement);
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
        return saDO.InsertRecord(data);
    }


    public Result InsertEmailLogs(int FormID, string transactionID, long Sent_By_ID, string Email, string Sent_By_Type, string Sent_To_Type) 
{
        ArrayList data = new ArrayList();
        // Warning!!! Optional parameters not supported
        SqlCommand objCommand = new SqlCommand();
        data.Add(new SqlParameter("@Form_ID", FormID));
        data.Add(new SqlParameter("@Transaction_ID", transactionID));
        data.Add(new SqlParameter("@Sent_By_ID", Sent_By_ID));
        data.Add(new SqlParameter("@Sent_By_Email", Email));
        data.Add(new SqlParameter("@Sent_By_Type", Sent_By_Type));
        data.Add(new SqlParameter("@Sent_To_Type", Sent_To_Type));
        
        return saDO.InsertEmailLogs(data);
    }

}


 
