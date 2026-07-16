using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MCExpiryService
{
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Logging.Log("Service Start " + DateTime.Now, "TRACE");

                MCExpiry();

                Logging.Log("Service End " + DateTime.Now, "TRACE");
            }
            catch (Exception ex)
            {
                Logging.Log(ex.Message + " -InnerException "+ex.InnerException, "Error");
            }

        }

        static void MCExpiry()
        {
            try
            {
                DataContext dataContext = new DataContext();

                Logging.Log("Get Data From Database Start " + DateTime.Now, "TRACE");

                var dtData = dataContext.GetMasterCatalgueEmail();

                Logging.Log("Get Data From Database End " + DateTime.Now, "TRACE");

                string EmailSubject = dtData.Rows[0]["EmailSubject"].ToString();
                string EmailBody = dtData.Rows[0]["EmailBody"].ToString();

                foreach (DataRow row in dtData.Rows)
                {
                    string ExpiryAlert = row["Expiry_Alert"].ToString();
                    string ExpiredAfter = row["Expiry_Days"].ToString();
                    string MCID = row["Transaction_ID"].ToString();
                    string PreparedFromProperty = row["Prepared_From_Property"].ToString();
                    string PreparedForProperty = row["Prepared_For_Property"].ToString();
                    string Subject = row["Subject"].ToString();
                    string OverGroup = row["OverGroup"].ToString();
                    string Supplier = row["Supplier_Name"].ToString();
                    string EffectiveDate = row["Effective_Date"].ToString();
                    string ExpiryDate = row["Validity_Date"].ToString();
                    string RFQ_QuotationRefNo = row["Quotation_ID"].ToString();
                    string PreparedBy = row["Prepared_By_Name"].ToString();
                    string PreparedDate = row["Prepared_Date"].ToString();
                    string MCDetailLink = row["MCDetailLink"].ToString();
                    string to = row["Maker_Email"].ToString();
                    //string to = "mazhar.ayoub@zahdangroup.com";


                    string htmlMessage = "Respected User,<br/><br/>" + EmailBody + "<br/><br/> Expiry Alert: " + ExpiryAlert + "<br/> Expired After: " + ExpiredAfter + " Days. <br/>  MC ID: "
                                          + MCID + "<br/> Prepared From Property: " + PreparedFromProperty + "<br/> Prepared For Property: " + PreparedForProperty + "<br/> Subject: " + Subject
                                          + "<br/>Over Group: " + OverGroup + "<br/>Supplier: " + Supplier + "<br/> Effective Date: " + EffectiveDate
                                          + "<br/>Expiry Date: " + ExpiryDate + "<br> RFQ/Quotation Ref. No. " + RFQ_QuotationRefNo + "<br/> Prepared By: " + PreparedBy
                                          + "<br/> Prepared Date: " + PreparedDate + "<br/><br/> Please click following link to view details of master catalogue:<br/> " + "URL: " + "<a href='https://p2p.hashoohotels.com/Procurement/Reports/MasterCatalogueReport.aspx'>View Master Calalogue Report</a>"
                                          + "<br/><br/> For further assistance, you may also contact us at below support numbers. <br/><br/> Tejari Helpline <br/> Lahore: +92 42 36311 848 <br/> Karachi: +92 21 32271 841–4 <br/> Islamabad: +92 51 4573 238-41 <br/> Email: support.tejari@zahdangroup.com"
                                          + "<br/><br/><i> This is a system generated notification please do not respond to this message. </i>";

                    Logging.Log("Send Email Start " + DateTime.Now, "TRACE");

                    SendEmail(to, EmailSubject, htmlMessage);

                    Logging.Log("Send Email End " + DateTime.Now, "TRACE");


                }
            }
            catch (Exception ex)
            {
                Logging.Log(ex.Message + " -InnerException " + ex.InnerException, "Error");
            }
        }


        //static void SendEmail(string toemail, string subject, string htmlMessage)
        //{
        //    string host = ConfigurationManager.AppSettings["SmtpServer"];
        //    int port = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
        //    bool enableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
        //    string from = ConfigurationManager.AppSettings["From"];
        //    string userName = ConfigurationManager.AppSettings["UserName"];
        //    string password = ConfigurationManager.AppSettings["Password"];


        //    var mail = new MailMessage(from, toemail, subject, htmlMessage);

        //    // Create a SmtpClient object
        //    SmtpClient client = new System.Net.Mail.SmtpClient(host, port);

        //    // Set SMTP credentials
        //    mail.IsBodyHtml = true;
        //    client.EnableSsl = true;
        //    client.UseDefaultCredentials = false;
          
        //    client.Credentials = new System.Net.NetworkCredential(userName, password);
        //    client.EnableSsl = enableSsl;

        //    try
        //    {
        //        // Send the email
        //        client.Send(mail);
        //        Console.WriteLine("Email sent successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Logging.Log(ex.Message + " -InnerException " + ex.InnerException, "Error");
        //        Console.WriteLine("Failed to send email. Error: " + ex.Message);
        //    }
        //    finally
        //    {
        //        // Dispose of objects
        //        mail.Dispose();
        //        client.Dispose();
        //    }

        //}


        static void SendEmail(string toemail, string subject, string htmlMessage)
        {
            using (MailMessage mailMessage = new MailMessage())
            {
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["From"], "P2P");
                 
                mailMessage.Subject = subject;
                mailMessage.Body = htmlMessage;
                mailMessage.IsBodyHtml = true;

                if (!String.IsNullOrEmpty(toemail))
                {
                    string[] CCId = toemail.Split(';');

                    foreach (string CCEmail in CCId)
                    {
                        mailMessage.To.Add(new MailAddress(CCEmail)); //Adding Multiple To email Id
                    }
                }
                 

             

                SmtpClient smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["SmtpServer"];
                smtp.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
                smtp.UseDefaultCredentials = false;
                NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
                NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
                smtp.Credentials = NetworkCred;
                smtp.Port = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
                 
                smtp.Send(mailMessage);
            }
        }

    }
}
