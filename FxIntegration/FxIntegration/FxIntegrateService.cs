using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Azure;
using Dapper;
using FxIntegration.Data;
using FxIntegration.Enum;
using FxIntegration.Models.DB;
using FxIntegration.Models.IDX;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace FxIntegration
{
    public partial class FxIntegrateService : ServiceBase
    {
        private bool IsLogProcessing = false;
        private bool IsMonthEndProcessing = false;
        public FxIntegrateService()
        {
            InitializeComponent();
        }
        protected override void OnStart(string[] args)
        {

        }
        protected override void OnStop()
        {


        }
        public async Task ProcessMonthEndClosing(Company company)
        {

            //LogToFile("Start : ProcessMonthEndClosing for " + company.ToString() + " at " + DateTime.Now.ToLongDateString());
            if (IsMonthEndProcessing) return;

            IsMonthEndProcessing = true;


            var data = new List<SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA>();

            IDbConnection conn = null;
            //PSL Data
            try
            {
                //LogToFile("Creating connection.......");
                //if (company == Company.PSL)
                //{

                //    conn = new PSLDapperContext().CreateConnection();

                //}
                //else
                //{

                conn = new PSLDapperContext().CreateConnection();
                //}
                conn.Open();
                //LogToFile("Connection created.");

                //Get Month Detail List

                var propertyList = conn.Query<SETUP_MONTHLY_CLOSING_MASTER>("SP_GET_MONTH_DETAIL", commandTimeout: 300, commandType: CommandType.StoredProcedure).ToList();

                foreach (var property in propertyList)
                {
                    data = GetMonthEndClosing(conn, property.PropertyId, property.MonthDate);

                    if (data.Count > 0)
                    {
                        //LogToFile("Attempting to post fx finance.........");
                        using (var client = new HttpClient())
                        {

                            var request = new IdxRequest();

                            request.PRODUCTID = property.FXProductId;
                            request.FXPROPERTYCODE = property.FXPropertyCode;
                            request.USERID = property.IsPostedBy;
                            //request.USERID = "demouser7758@idsnext.com";                           
                            request.MESSAGE = data;

                            //LogToFile($"Serializing content for post");
                            var requestContent = System.Text.Json.JsonSerializer.Serialize<IdxRequest>(request);
                            //LogToFile(requestContent);

                            var httpContent = new StringContent(
                                  requestContent
                                , Encoding.UTF8, "application/json");

                            string URL = System.Configuration.ConfigurationManager.AppSettings["FxURL"];

                            var httpResponse = await client.PostAsync(URL,
                                httpContent
                                );

                            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                //Sent Successfully
                                string responsecontent = await httpResponse.Content.ReadAsStringAsync();
                                //LogToFile($"Response content:\n{responsecontent}");
                                var response = System.Text.Json.JsonSerializer.Deserialize<IdxResponse>(responsecontent);

                                if (response.Status == 1) //  success case 
                                {
                                    // update recipt and issue

                                    foreach (var a in data)
                                    {
                                        conn.Execute("update RECEIPT_MASTER set IDs_Posted_By = @IDs_Posted_By,IDs_Posted_Date = @IDs_Posted_Date,Is_IDs_Posted = @Is_IDs_Posted where Transaction_ID = @Transaction_ID", new { @IDs_Posted_By = "Service", @IDs_Posted_Date = a.DOCUMENTDATE, @Is_IDs_Posted = 1, Transaction_ID = a.DocumentNumber });
                                        conn.Execute("update Issue_Master set IDs_Posted_By = @IDs_Posted_By,IDs_Posted_Date = @IDs_Posted_Date,Is_IDs_Posted = @Is_IDs_Posted where Transaction_ID = @Transaction_ID", new { @IDs_Posted_By = "Service", @IDs_Posted_Date = a.DOCUMENTDATE, @Is_IDs_Posted = 1, Transaction_ID = a.DocumentNumber });
                                        //LogToFile("Successfully updated record in the RECEIPT_MASTER and Issue_Master. Posted_Date = " + a.DOCUMENTDATE + ", Transaction_ID = " + a.DocumentNumber);
                                    }

                                    //ToDo mark closing as posted
                                    conn.Execute("update SETUP_MONTHLY_CLOSING_MASTER set IsPosted = @IsPosted where convert(date,Closing_Month) = @Closing_Month and Property_id = @Property_id", new { @IsPosted = 1, @Closing_Month = property.MonthClosingDate, @Property_id = property.PropertyId });
                                    //LogToFile("Successfully posted fx finance data for Closing_Month = " + property.MonthClosingDate + ", Property_id = " + property.PropertyId);

                                    // Success Case
                                    IDsLogs dsLogs = new IDsLogs();
                                    dsLogs.ResponseMessage = responsecontent;
                                    dsLogs.RequestBody = System.Text.Json.JsonSerializer.Serialize<IdxRequest>(request);
                                    dsLogs.LogDate = dsLogs.LastProcess = DateTime.Now;
                                    dsLogs.StatusCode = response.Status;
                                    dsLogs.FailureAttempt = 0;
                                    dsLogs.IsDirty = true;
                                    conn.Execute("INSERT INTO FxFinanceLogs(logdate,statuscode,requestbody,responsemessage,lastprocess,failureattempt,IsDirty,PropertyId,MonthDate) VALUES (@LogDate, @statuscode,@RequestBody, @ResponseMessage,@LastProcess, @FailureAttempt,@IsDirty,@PropertyId,@MonthDate)", new { @LogDate = dsLogs.LogDate, @statuscode = 1, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, @PropertyId = property.PropertyId , @MonthDate = property.MonthDate });
                                    //LogToFile("Failure : Inserting fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", PropertyId = " + property.PropertyId);
                                }
                                else  //fail case
                                {
                                    IDsLogs dsLogs = new IDsLogs();
                                    dsLogs.ResponseMessage = responsecontent;
                                    dsLogs.RequestBody = System.Text.Json.JsonSerializer.Serialize<IdxRequest>(request);
                                    dsLogs.LogDate = dsLogs.LastProcess = DateTime.Now;
                                    dsLogs.StatusCode = response.Status;
                                    dsLogs.FailureAttempt = 1;
                                    dsLogs.IsDirty = false;

                                    // ToDo: save record 

                                    conn.Execute("INSERT INTO FxFinanceLogs(logdate,statuscode,requestbody,responsemessage,lastprocess,failureattempt,IsDirty,PropertyId,MonthDate) VALUES (@LogDate, @statuscode,@RequestBody, @ResponseMessage,@LastProcess, @FailureAttempt,@IsDirty,@PropertyId,@MonthDate)", new { @LogDate = dsLogs.LogDate, @statuscode = 1, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, @PropertyId = property.PropertyId, @MonthDate = property.MonthDate });
                                    //LogToFile("Failure : Inserting fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", PropertyId = " + property.PropertyId);
                                }

                            }
                            else
                            {
                                //Log Failure reason 

                                IDsLogs dsLogs = new IDsLogs();
                                dsLogs.ResponseMessage = await httpResponse.Content.ReadAsStringAsync();// crash from API
                                dsLogs.RequestBody = System.Text.Json.JsonSerializer.Serialize<IdxRequest>(request);
                                dsLogs.LogDate = dsLogs.LastProcess = DateTime.Now;
                                dsLogs.StatusCode = Convert.ToInt32(httpResponse.StatusCode);
                                dsLogs.FailureAttempt = 1;
                                dsLogs.IsDirty = false;
                                // save record

                                conn.Execute("INSERT INTO FxFinanceLogs(logdate,statuscode,requestbody,responsemessage,lastprocess,failureattempt,IsDirty,PropertyId,MonthDate) VALUES (@LogDate, @statuscode,@RequestBody, @ResponseMessage,@LastProcess, @FailureAttempt,@IsDirty,@PropertyId,@MonthDate)", new { @LogDate = dsLogs.LogDate, @statuscode = 1, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, @PropertyId = property.PropertyId, @MonthDate = property.MonthDate });
                                //LogToFile("Failure : Inserting fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", PropertyId = " + property.PropertyId);

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                //LogToFile(ex.Message);
            }
            finally
            {
                IsMonthEndProcessing = false;
                if (conn != null || conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                    conn = null;
                }
            }
        }

        public async Task ProcessFailureRequest(Company company)
        {
            //LogToFile("Start : ProcessFailureRequest for " + company.ToString() + " at " + DateTime.Now.ToLongDateString());
            if (IsLogProcessing) return;
            IsLogProcessing = true;


            var data = new List<IDsLogs>();

            IDbConnection conn = null;
            //PSL Data
            try
            {
                //LogToFile("Creating connection.......");

                conn = new PSLDapperContext().CreateConnection();


                conn.Open();
                //LogToFile("Connection created.");
                //Get Property List
                var logs = await conn.QueryAsync<IDsLogs>("select * from FxFinanceLogs where isDirty = 0", commandType: CommandType.Text);

                foreach (var log in logs)
                {
                    //LogToFile("Attempting to post fx finance.........");
                    using (var client = new HttpClient())
                    {

                        var httpContent = new StringContent(
                             log.RequestBody
                            , Encoding.UTF8, "application/json");

                        string URL = System.Configuration.ConfigurationManager.AppSettings["FxURL"];
                        var httpResponse = await client.PostAsync(URL,
                            httpContent
                            );

                        if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            //Sent Successfully
                            string responsecontent = await httpResponse.Content.ReadAsStringAsync();
                            var response = System.Text.Json.JsonSerializer.Deserialize<IdxResponse>(responsecontent);
                            if (response.Status == 1) //  success case 
                            {
                                // update recipt and issue

                                var request = System.Text.Json.JsonSerializer.Deserialize<IdxRequest>(log.RequestBody);


                                foreach (var a in request.MESSAGE)
                                {
                                    conn.Execute("update RECEIPT_MASTER set IDs_Posted_By = @IDs_Posted_By,IDs_Posted_Date = @IDs_Posted_Date,Is_IDs_Posted = @Is_IDs_Posted where Transaction_ID = @Transaction_ID", new { @IDs_Posted_By = "Service", @IDs_Posted_Date = a.DOCUMENTDATE, @Is_IDs_Posted = 1, Transaction_ID = a.DocumentNumber });
                                    conn.Execute("update Issue_Master set IDs_Posted_By = @IDs_Posted_By,IDs_Posted_Date = @IDs_Posted_Date,Is_IDs_Posted = @Is_IDs_Posted where Transaction_ID = @Transaction_ID", new { @IDs_Posted_By = "Service", @IDs_Posted_Date = a.DOCUMENTDATE, @Is_IDs_Posted = 1, Transaction_ID = a.DocumentNumber });
                                    //LogToFile("Successfully updated record in the RECEIPT_MASTER and Issue_Master. Posted_Date = " + a.DOCUMENTDATE + ", Transaction_ID = " + a.DocumentNumber);
                                }
                            }
                            else  //fail case
                            {
                                IDsLogs dsLogs = log;
                                dsLogs.Id = log.Id;
                                dsLogs.ResponseMessage = responsecontent;
                                dsLogs.LastProcess = DateTime.Now;
                                dsLogs.StatusCode = response.Status;
                                dsLogs.FailureAttempt += 1;
                                dsLogs.IsDirty = false;
                                if (dsLogs.FailureAttempt > 5)
                                {
                                    dsLogs.IsDirty = true;
                                }

                                // update record
                                conn.Execute("update FxFinanceLogs set logdate = @logdate,statuscode = @statuscode,requestbody = @requestbody,responsemessage = @responsemessage,lastprocess = @lastprocess,failureattempt = @failureattempt ,IsDirty = @IsDirty where Id = @id", new { @LogDate = dsLogs.LogDate, @statuscode = dsLogs.StatusCode, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, id = log.Id });
                                //LogToFile("Failure : Update fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", id = " + log.Id);
                            }

                        }
                        else
                        {
                            //Log Failure reason 

                            IDsLogs dsLogs = log;
                            dsLogs.ResponseMessage = await httpResponse.Content.ReadAsStringAsync();
                            dsLogs.LastProcess = DateTime.Now;
                            dsLogs.StatusCode = Convert.ToInt32(httpResponse.StatusCode);
                            dsLogs.FailureAttempt += 1;
                            dsLogs.IsDirty = false;
                            if (dsLogs.FailureAttempt > 5)
                            {
                                dsLogs.IsDirty = true;
                            }
                            // update record
                            conn.Execute("update FxFinanceLogs set logdate = @logdate,statuscode = @statuscode,requestbody = @requestbody,responsemessage = @responsemessage,lastprocess = @lastprocess,failureattempt = @failureattempt ,IsDirty = @IsDirty where Id = @id", new { @LogDate = dsLogs.LogDate, @statuscode = dsLogs.StatusCode, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, id = log.Id });
                            //LogToFile("Failure : Update fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", id = " + log.Id);
                        }
                    }


                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                IsLogProcessing = false;
                if (conn != null || conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                    conn = null;
                }
            }
        }

        //public async Task ProcessRepushRequest(Company company)
        //{
        //    //LogToFile("Start : ProcessFailureRequest for " + company.ToString() + " at " + DateTime.Now.ToLongDateString());
        //    if (IsLogProcessing) return;
        //    IsLogProcessing = true;


        //    var data = new List<IDsLogs>();

        //    IDbConnection conn = null;
        //    //PSL Data
        //    try
        //    {
        //        //LogToFile("Creating connection.......");

        //        conn = new PSLDapperContext().CreateConnection();


        //        conn.Open();
        //        //LogToFile("Connection created.");
        //        //Get Property List
        //        var logs = await conn.QueryAsync<IDsLogs>("select * from FxFinanceLogs where Repush = 1", commandType: CommandType.Text);

        //        foreach (var log in logs)
        //        {
        //            //LogToFile("Attempting to post fx finance.........");
        //            using (var client = new HttpClient())
        //            {

        //                var httpContent = new StringContent(
        //                     log.RequestBody
        //                    , Encoding.UTF8, "application/json");

        //                string URL = System.Configuration.ConfigurationManager.AppSettings["FxURL"];
        //                var httpResponse = await client.PostAsync(URL,
        //                    httpContent
        //                    );

        //                if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
        //                {
        //                    //Sent Successfully
        //                    string responsecontent = await httpResponse.Content.ReadAsStringAsync();
        //                    var response = System.Text.Json.JsonSerializer.Deserialize<IdxResponse>(responsecontent);
        //                    if (response.Status == 1) //  success case 
        //                    {
        //                        // update recipt and issue

        //                        var request = System.Text.Json.JsonSerializer.Deserialize<IdxRequest>(log.RequestBody);


        //                        foreach (var a in request.MESSAGE)
        //                        {
        //                            conn.Execute("update RECEIPT_MASTER set IDs_Posted_By = @IDs_Posted_By,IDs_Posted_Date = @IDs_Posted_Date,Is_IDs_Posted = @Is_IDs_Posted where Transaction_ID = @Transaction_ID", new { @IDs_Posted_By = "Service", @IDs_Posted_Date = a.DOCUMENTDATE, @Is_IDs_Posted = 1, Transaction_ID = a.DocumentNumber });
        //                            conn.Execute("update Issue_Master set IDs_Posted_By = @IDs_Posted_By,IDs_Posted_Date = @IDs_Posted_Date,Is_IDs_Posted = @Is_IDs_Posted where Transaction_ID = @Transaction_ID", new { @IDs_Posted_By = "Service", @IDs_Posted_Date = a.DOCUMENTDATE, @Is_IDs_Posted = 1, Transaction_ID = a.DocumentNumber });
        //                            //LogToFile("Successfully updated record in the RECEIPT_MASTER and Issue_Master. Posted_Date = " + a.DOCUMENTDATE + ", Transaction_ID = " + a.DocumentNumber);
        //                        }
        //                    }
        //                    else  //fail case
        //                    {
        //                        IDsLogs dsLogs = log;
        //                        dsLogs.Id = log.Id;
        //                        dsLogs.ResponseMessage = responsecontent;
        //                        dsLogs.LastProcess = DateTime.Now;
        //                        dsLogs.StatusCode = response.Status;
        //                        dsLogs.FailureAttempt = 0;
        //                        dsLogs.IsDirty = true;

        //                        // update record
        //                        conn.Execute("update FxFinanceLogs set logdate = @logdate,statuscode = @statuscode,requestbody = @requestbody,responsemessage = @responsemessage,lastprocess = @lastprocess,failureattempt = @failureattempt ,IsDirty = @IsDirty where Id = @id", new { @LogDate = dsLogs.LogDate, @statuscode = dsLogs.StatusCode, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, id = log.Id });
        //                        //LogToFile("Failure : Update fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", id = " + log.Id);
        //                    }
        //                }
        //                else
        //                {
        //                    //Log Failure reason 

        //                    IDsLogs dsLogs = log;
        //                    dsLogs.ResponseMessage = await httpResponse.Content.ReadAsStringAsync();
        //                    dsLogs.LastProcess = DateTime.Now;
        //                    dsLogs.StatusCode = Convert.ToInt32(httpResponse.StatusCode);
        //                    dsLogs.FailureAttempt += 1;
        //                    dsLogs.IsDirty = false;
        //                    // update record
        //                    conn.Execute("update FxFinanceLogs set logdate = @logdate,statuscode = @statuscode,requestbody = @requestbody,responsemessage = @responsemessage,lastprocess = @lastprocess,failureattempt = @failureattempt ,IsDirty = @IsDirty where Id = @id", new { @LogDate = dsLogs.LogDate, @statuscode = dsLogs.StatusCode, @RequestBody = dsLogs.RequestBody, @ResponseMessage = dsLogs.ResponseMessage, @LastProcess = dsLogs.LastProcess, @FailureAttempt = dsLogs.FailureAttempt, @IsDirty = dsLogs.IsDirty, id = log.Id });
        //                    //LogToFile("Failure : Update fx finance logs : LogDate = " + dsLogs.LogDate + ", statuscode = " + dsLogs.StatusCode + ", RequestBody = " + dsLogs.RequestBody + ", ResponseMessage = " + dsLogs.ResponseMessage + ", LastProcess = " + dsLogs.LastProcess + ", FailureAttempt = " + dsLogs.FailureAttempt + ", IsDirty = " + dsLogs.IsDirty + ", id = " + log.Id);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    finally
        //    {
        //        IsLogProcessing = false;
        //        if (conn != null || conn.State == ConnectionState.Open)
        //        {
        //            conn.Close();
        //            conn.Dispose();
        //            conn = null;
        //        }
        //    }
        //}

        private List<SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA> GetMonthEndClosing(IDbConnection con, long PropertyId, DateTime Month)
        {
            var sqlParams = new { CurrentDate = Month, PropertyId = PropertyId };

            var list = con.QueryAsync<SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA>("SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA", sqlParams, commandTimeout: 300, commandType: CommandType.StoredProcedure).GetAwaiter().GetResult();
            return list.ToList();
        }
        //private void LogToFile(string message)
        //{
        //    var path = System.Configuration.ConfigurationManager.AppSettings["LogFilePath"];

        //    using (StreamWriter writer = File.AppendText(path))
        //    {
        //        writer.WriteLine(message);
        //        writer.Close();

        //    }
        //}
        private void MonthEndTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //EventLog.WriteEntry($"Executed On: {DateTime.Now}", EventLogEntryType.Information);
            ProcessMonthEndClosing(Company.PSL).GetAwaiter().GetResult();
            ProcessFailureRequest(Company.PSL).GetAwaiter().GetResult();
            //ProcessMonthEndClosing(Company.HHL).GetAwaiter().GetResult();

            //ProcessFailureRequest(Company.HHL).GetAwaiter().GetResult();
        }
    }
}
