using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Configuration;
using System.Net.Mail;
using System.Web;
using Modules.Common;
using System.Net;

/// <summary>
/// Summary description for EmailFormating
/// </summary>
public class EmailFormating
{

    bool IDCreation = false;
    public EmailFormating()
    {

    }
    private string PopulateBody(string[] statments, int FormIndex, bool IsRerouting)
    {
        string body = string.Empty;
        if (FormIndex == 0) // True if email is generating from Forget Password
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/ForgotPassword.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
        }
        if (FormIndex == 1)//PR
        {
            string Path = IsRerouting == true ? "../EmailPage/PREmail.html" : "../../EmailPage/PREmail.html";
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath(Path.Trim())))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
            body = body.Replace("{Statement_19}", statments[19] == string.Empty ? "" : statments[19]);
            body = body.Replace("{Statement_20}", statments[20] == string.Empty ? "" : statments[20]);
            body = body.Replace("{Statement_21}", statments[21] == string.Empty ? "" : statments[21]);
            body = body.Replace("{Statement_22}", statments[22] == string.Empty ? "" : statments[22]);
            body = body.Replace("{Statement_23}", statments[23] == string.Empty ? "" : statments[23]);
            body = body.Replace("{Statement_24}", statments[24] == string.Empty ? "" : statments[24]);
            body = body.Replace("{Statement_25}", statments[25] == string.Empty ? "" : statments[25]);
            body = body.Replace("{Statement_26}", statments[26] == string.Empty ? "" : statments[26]);
            body = body.Replace("{Statement_27}", statments[27] == string.Empty ? "" : statments[27]);
            body = body.Replace("{Statement_28}", statments[28] == string.Empty ? "" : statments[28]);
            body = body.Replace("{Statement_29}", statments[29] == string.Empty ? "" : statments[29]);
            body = body.Replace("{Statement_30}", statments[30] == string.Empty ? "" : statments[30]);
        }
        if (FormIndex == 2)//PO
        {
            string Path = IsRerouting == true ? "../EmailPage/POEmail.html" : "../../EmailPage/POEmail.html";
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath(Path)))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
            body = body.Replace("{Statement_19}", statments[19] == string.Empty ? "" : statments[19]);
            body = body.Replace("{Statement_20}", statments[20] == string.Empty ? "" : statments[20]);
            body = body.Replace("{Statement_21}", statments[21] == string.Empty ? "" : statments[21]);
            body = body.Replace("{Statement_22}", statments[22] == string.Empty ? "" : statments[22]);
            body = body.Replace("{Statement_23}", statments[23] == string.Empty ? "" : statments[23]);
            body = body.Replace("{Statement_24}", statments[24] == string.Empty ? "" : statments[24]);
            body = body.Replace("{Statement_25}", statments[25] == string.Empty ? "Respected User" : statments[25]);
            body = body.Replace("{Statement_26}", statments[26] == string.Empty ? "" : statments[26]);
            body = body.Replace("{Statement_27}", statments[27] == string.Empty ? "" : statments[27]);
            body = body.Replace("{Statement_28}", statments[28] == string.Empty ? "" : statments[28]);
            body = body.Replace("{Statement_29}", statments[29] == string.Empty ? "" : statments[29]);
            body = body.Replace("{Statement_30}", statments[30] == string.Empty ? "" : statments[30]);
        }
        if (FormIndex == 3)//Receipt
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("../../EmailPage/POEmail.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
        }
        if (FormIndex == 4) //SalesTaxInvoice
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("../../EmailPage/InvoiceEmail.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
        }
        if (FormIndex == 5) // True if email is generating from User Management
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/UserManagement.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
        }
        if (FormIndex == 6) // True if email is generating from ID Creation
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/UserManagement.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            IDCreation = true;
        }
        if (FormIndex == 7) // True if email is generating from User Management
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/IssueRequestEmail.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
        }

        if (FormIndex == 8) // True if email is generating from User Management
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/ReceiptNoteEmail.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
            body = body.Replace("{Statement_19}", statments[19] == string.Empty ? "" : statments[19]);
            body = body.Replace("{Statement_20}", statments[20] == string.Empty ? "" : statments[20]);
            body = body.Replace("{Statement_21}", statments[21] == string.Empty ? "" : statments[21]);
            body = body.Replace("{Statement_22}", statments[22] == string.Empty ? "" : statments[22]);
        }
        if (FormIndex == 9) // For article opening request
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/ArticleOpeningRequest.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
        }

        if (FormIndex == 10) // True if email is generating from User Management
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/IssueNote.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
        }

        if (FormIndex == 11) // For GatePass
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/GatePass.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[9] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);

        }

        if (FormIndex == 12) // For BPO
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/BPO.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[9] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
            body = body.Replace("{Statement_19}", statments[19] == string.Empty ? "" : statments[19]);
            body = body.Replace("{Statement_20}", statments[20] == string.Empty ? "" : statments[20]);

        }

        if (FormIndex == 13)//Supplier
        {

            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/SupplierEmail.html")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
        }

        if (FormIndex == 14)
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/SupplierCredentials.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
        }

        return body;
    }

    private void SendHtmlFormattedEmail(string ToEmail, string subject, string body, string CcEmail = "", string attachmentTransaction_ID = "", string SupplierInvoiceattachment = "", string Prefix = "")
    {
        using (MailMessage mailMessage = new MailMessage())
        {
            mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"].ToString(), "P2P");
            // mailMessage.From = new MailAddress("no-reply@ubl.com.pk","P2P");
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;

            if (!String.IsNullOrEmpty(ToEmail))
            {
                string[] CCId = ToEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.To.Add(new MailAddress(CCEmail)); //Adding Multiple To email Id
                }
            }

            //mailMessage.To.Add(new MailAddress(ToEmail));

            if (!String.IsNullOrEmpty(CcEmail))
            {
                string[] CCId = CcEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                }
                //mailMessage.CC.Add(new MailAddress(CcEmail));
            }

            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"];
            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            smtp.UseDefaultCredentials = false;
            NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
            NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
            smtp.Credentials = NetworkCred;
            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
            System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            smtp.Send(mailMessage);
        }
    }

    public void SendEmail(string ToEmail, string subject, string[] statments, int FormIndex, string CcEmail = "", string attachmentTransaction_ID = "", string SupplierInvoiceattachment = "", string Prefix = "", bool IsRerouting = false)
    {
        string body = this.PopulateBody(statments, FormIndex, IsRerouting);
        SendHtmlFormattedEmail(ToEmail, subject, body, CcEmail, attachmentTransaction_ID, SupplierInvoiceattachment, Prefix);
    }

    public void SendSupplierEmailWithAttachment(string ToEmail, string subject, string[] statments, int FormIndex, string CcEmail = "", string attachmentTransaction_ID = "", string SupplierInvoiceattachment = "", string Prefix = "", bool IsRerouting = false)
    {
        string body = this.PopulateBody(statments, FormIndex, IsRerouting);
        SendHtmlFormattedEmailSupplierWithAttachment(ToEmail, subject, body);
    }

    private void SendHtmlFormattedEmailSupplierWithAttachment(string ToEmail, string subject, string body)
    {

        using (MailMessage mailMessage = new MailMessage())
        {
            mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"].ToString(), "P2P");
            // mailMessage.From = new MailAddress("no-reply@ubl.com.pk","P2P");            
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;
            // mailMessage.Attachments.Add(new Attachment("~/Invoicing/InvoicePDF/" + attachmentTransaction_ID + ".pdf"));
            mailMessage.To.Add(new MailAddress(ToEmail));

            string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
            int companyid = Convert.ToInt32(UserProfileInfo.GetProfile.CompanyID.ToString());
            path += (companyid == 1 ? "PSL/SupplierUserGuideAttachment/" : "HHL/SupplierUserGuideAttachment/");

            Byte[] bytes = File.ReadAllBytes((path + "Supplier Guide for PO & Master Catalogue.pdf"));
            mailMessage.Attachments.Add(new Attachment(new MemoryStream(bytes), "Supplier Guide for PO & Master Catalogue.pdf"));

            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"];
            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            smtp.UseDefaultCredentials = false;
            NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
            NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
            smtp.Credentials = NetworkCred;
            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);

            smtp.Send(mailMessage);
        }
    }

    private void SendHtmlFormattedEmailPOWithAttachment(string ToEmail, string subject, string body, string CcEmail = "", string PO_Transaction_ID = "")
    {

        using (MailMessage mailMessage = new MailMessage())
        {
            mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"].ToString(), "P2P");
            // mailMessage.From = new MailAddress("no-reply@ubl.com.pk","P2P");            
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;
            // mailMessage.Attachments.Add(new Attachment("~/Invoicing/InvoicePDF/" + attachmentTransaction_ID + ".pdf"));

            if (!String.IsNullOrEmpty(ToEmail))
            {
                string[] CCId = ToEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.To.Add(new MailAddress(CCEmail)); //Adding Multiple To email Id
                }
            }

            //mailMessage.To.Add(new MailAddress(ToEmail));
            if (!String.IsNullOrEmpty(CcEmail))
            {
                string[] CCId = CcEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                }
                //mailMessage.CC.Add(new MailAddress(CcEmail));
            }

            if (!String.IsNullOrEmpty(PO_Transaction_ID.Trim()))
            {
                string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                int companyid = Convert.ToInt32(UserProfileInfo.GetProfile.CompanyID.ToString());
                path += (companyid == 1 ? "PSL/PurchaseOrderPdfReport/" : "HHL/PurchaseOrderPdfReport/");

                Byte[] bytes = File.ReadAllBytes((path + "P2P_PO_" + PO_Transaction_ID.ToString().Trim() + ".pdf"));
                mailMessage.Attachments.Add(new Attachment(new MemoryStream(bytes), "P2P_PO_" + PO_Transaction_ID.ToString().Trim() + ".pdf"));
            }

            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"];
            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            smtp.UseDefaultCredentials = false;
            NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
            NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
            smtp.Credentials = NetworkCred;
            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
            System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            smtp.Send(mailMessage);
        }
    }

    private void SendHtmlFormattedEmailMCWithAttachment(string ToEmail, string subject, string body, string CcEmail = "", string MC_Transaction_ID = "")
    {
        using (MailMessage mailMessage = new MailMessage())
        {
            mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"].ToString(), "P2P");
            // mailMessage.From = new MailAddress("no-reply@ubl.com.pk","P2P");           
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;
            // mailMessage.Attachments.Add(new Attachment("~/Invoicing/InvoicePDF/" + attachmentTransaction_ID + ".pdf"));

            if (!String.IsNullOrEmpty(ToEmail))
            {
                string[] CCId = ToEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.To.Add(new MailAddress(CCEmail)); //Adding Multiple To email Id
                }
            }

            //mailMessage.To.Add(new MailAddress(ToEmail));

            if (!String.IsNullOrEmpty(CcEmail))
            {
                string[] CCId = CcEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                }
                //mailMessage.CC.Add(new MailAddress(CcEmail));
            }

            if (!String.IsNullOrEmpty(MC_Transaction_ID.Trim()))
            {
                string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                int companyid = Convert.ToInt32(UserProfileInfo.GetProfile.CompanyID.ToString());
                path += (companyid == 1 ? "PSL/MasterCataloguePDFReport/" : "HHL/MasterCataloguePDFReport/");

                Byte[] bytes = File.ReadAllBytes((path + "P2P_MC_" + MC_Transaction_ID.ToString().Trim() + ".pdf"));
                mailMessage.Attachments.Add(new Attachment(new MemoryStream(bytes), "P2P_MC_" + MC_Transaction_ID.ToString().Trim() + ".pdf"));
            }

            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"];
            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            smtp.UseDefaultCredentials = false;
            NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
            NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
            smtp.Credentials = NetworkCred;
            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
            System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            smtp.Send(mailMessage);
        }
    }

    private void SendHtmlFormattedEmailAward(byte[] SupplierInvoiceattachment, string ToEmail, string subject, string body, string CcEmail = "", string attachmentTransaction_ID = "", string Prefix = "")
    {
        using (MailMessage mailMessage = new MailMessage())
        {
            mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"].ToString(), "P2P");
            // mailMessage.From = new MailAddress("no-reply@ubl.com.pk","P2P");

            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;
            // mailMessage.Attachments.Add(new Attachment("~/Invoicing/InvoicePDF/" + attachmentTransaction_ID + ".pdf"));
            mailMessage.Attachments.Add(new Attachment(new MemoryStream(SupplierInvoiceattachment), (attachmentTransaction_ID + ".pdf")));
            mailMessage.To.Add(new MailAddress(ToEmail));
            if (!String.IsNullOrEmpty(CcEmail))
            {
                string[] CCId = CcEmail.Split(';');

                foreach (string CCEmail in CCId)
                {
                    mailMessage.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                }
                //mailMessage.CC.Add(new MailAddress(CcEmail));
            }

            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Host"];
            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            smtp.UseDefaultCredentials = false;
            NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
            NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
            smtp.Credentials = NetworkCred;
            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
            System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            smtp.Send(mailMessage);
        }
    }
    public void SendEmailRFQ(string ToEmail, string subject, string[] statments, int FormIndex, string CcEmail = "", string attachmentTransaction_ID = "", string SupplierInvoiceattachment = "", string Prefix = "")
    {
        string body = this.PopulateBodyRFQ(statments, FormIndex);
        SendHtmlFormattedEmail(ToEmail, subject, body, CcEmail, attachmentTransaction_ID, SupplierInvoiceattachment, Prefix);
    }
    public void SendEmailAward(byte[] SupplierInvoiceattachment, string ToEmail, string subject, string[] statments, int FormIndex, string CcEmail = "", string attachmentTransaction_ID = "", string Prefix = "")
    {
        string body = this.PopulateBodyRFQ(statments, FormIndex);
        SendHtmlFormattedEmailAward(SupplierInvoiceattachment, ToEmail, subject, body, CcEmail, attachmentTransaction_ID, Prefix);
    }

    public void SendSupplierMCEmail(string ToEmail, string subject, string[] statments, int FormIndex, string CcEmail = "", string MC_Transaction_ID = "", bool IsRerouting = false)
    {
        string body = this.PopulateBody(statments, FormIndex, IsRerouting);
        SendHtmlFormattedEmailMCWithAttachment(ToEmail, subject, body, CcEmail, MC_Transaction_ID);
    }

    public void SendSupplierPOEmail(string ToEmail, string subject, string[] statments, int FormIndex, string CcEmail = "", string PO_Transaction_ID = "", bool IsRerouting = false)
    {
        string body = this.PopulateBody(statments, FormIndex, IsRerouting);
        SendHtmlFormattedEmailPOWithAttachment(ToEmail, subject, body, CcEmail, PO_Transaction_ID);
    }

    private string PopulateBodyRFQ(string[] statments, int FormIndex)
    {
        string body = string.Empty;

        if (FormIndex == 10) // True if email is generating from RFQ Comparative
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/ComparativeEmail.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
            body = body.Replace("{Statement_16}", statments[16] == string.Empty ? "" : statments[16]);
            body = body.Replace("{Statement_17}", statments[17] == string.Empty ? "" : statments[17]);
            body = body.Replace("{Statement_18}", statments[18] == string.Empty ? "" : statments[18]);
            body = body.Replace("{Statement_19}", statments[19] == string.Empty ? "" : statments[19]);
            body = body.Replace("{Statement_20}", statments[20] == string.Empty ? "" : statments[20]);
            body = body.Replace("{Statement_21}", statments[21] == string.Empty ? "" : statments[21]);
            body = body.Replace("{Statement_22}", statments[22] == string.Empty ? "" : statments[22]);
            body = body.Replace("{Statement_23}", statments[23] == string.Empty ? "" : statments[23]);
            body = body.Replace("{Statement_24}", statments[24] == string.Empty ? "" : statments[24]);

        }
        if (FormIndex == 11) // True if email is generating from RFQ Comparative
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/RFQSupplierbidSubmitEmail.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);

        }
        if (FormIndex == 12) // True if email is generating from RFQ Comparative
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/RFQPublish.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
        }
        if (FormIndex == 13) // True if email is generating from RFQ Comparative
        {
            using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailPage/RFQAward.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Statement_0}", statments[0] == string.Empty ? "" : statments[0]);
            body = body.Replace("{Statement_1}", statments[1] == string.Empty ? "" : statments[1]);
            body = body.Replace("{Statement_2}", statments[2] == string.Empty ? "" : statments[2]);
            body = body.Replace("{Statement_3}", statments[3] == string.Empty ? "" : statments[3]);
            body = body.Replace("{Statement_4}", statments[4] == string.Empty ? "" : statments[4]);
            body = body.Replace("{Statement_5}", statments[5] == string.Empty ? "" : statments[5]);
            body = body.Replace("{Statement_6}", statments[6] == string.Empty ? "" : statments[6]);
            body = body.Replace("{Statement_7}", statments[7] == string.Empty ? "" : statments[7]);
            body = body.Replace("{Statement_8}", statments[8] == string.Empty ? "" : statments[8]);
            body = body.Replace("{Statement_9}", statments[9] == string.Empty ? "" : statments[9]);
            body = body.Replace("{Statement_10}", statments[10] == string.Empty ? "" : statments[10]);
            body = body.Replace("{Statement_11}", statments[11] == string.Empty ? "" : statments[11]);
            body = body.Replace("{Statement_12}", statments[12] == string.Empty ? "" : statments[12]);
            body = body.Replace("{Statement_13}", statments[13] == string.Empty ? "" : statments[13]);
            body = body.Replace("{Statement_14}", statments[14] == string.Empty ? "" : statments[14]);
            body = body.Replace("{Statement_15}", statments[15] == string.Empty ? "" : statments[15]);
        }
        return body;
    }

}
