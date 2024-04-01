using Financial_Integration.BAL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Net;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Newtonsoft.Json;
using System.Text;
public partial class FinancialIntegration_Reports_FxJVRepush : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 412;
    private FinancialIntBAL objFIB;
    #endregion

    #region "Procedures"
    public DataTable UserRights
    {
        get
        {
            return (DataTable)ViewState["UserRights"];
        }
        set
        {
            ViewState["UserRights"] = value;
        }
    }

    private void SendJsonAsFile(DataTable jsonData, string fileName)
    {
        Response.Clear();
        Response.ContentType = "application/json";
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName + "");
        Response.Write(jsonData.Rows[0][0]);
        Response.End();
    }

    private void LoadStartUpData()
    {
        Result rst = objFIB.GetFxFinanceLogsStartupData(User.Identity.Name, Convert.ToInt32(AppUtility.SelectedCompanyID));

        ddlproperty.DataSource = rst.ResultSet.Tables[1];
        ddlproperty.DataValueField = "Branch_ID";
        ddlproperty.DataTextField = "Branch_Name";
        ddlproperty.DataBind();
        ddlproperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlproperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
        //setting current month dates
        txtToDate.Text = rst.ResultSet.Tables[2].Rows[0]["To_Date"].ToString();
    }
    private void fillGVList()
    {
        try
        {

            string eDate;
            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            Result rst = objFIB.GetFxFinanceLogsReportData(Convert.ToInt32(ddlproperty.SelectedValue), eDate, 0);

            if ((bool)rst.IsSuccessful)
            {

                if (rst.ResultSet.Tables.Count > 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    this.LblError.Text = "";
                }
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {

            ex.Message.ToString();
        }

    }

    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        objFIB = new FinancialIntBAL();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, Formid);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
            LoadStartUpData();

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.fillGVList();
    }
    protected void btnRepush_Click(object sender, EventArgs e)
    {
        string eDate;

        if ((this.txtToDate.Text.Trim() != String.Empty))
        {
            try
            {
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid To Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            eDate = string.Empty;
        }

        Result rst = objFIB.GetFxFinanceLogsReportDataWithNullParentId(Convert.ToInt32(ddlproperty.SelectedValue), eDate);

        var LogId = Convert.ToInt64(rst.ResultSet.Tables[0].Rows[0][1]);

        var MonthDate = Convert.ToString(rst.ResultSet.Tables[0].Rows[0][2]);

        var responseContent = rst.ResultSet.Tables[0].Rows[0][0].ToString();

        try
        {
            using (WebClient webClient = new WebClient())
            {
                string URL = System.Configuration.ConfigurationManager.AppSettings["FxURL"];

                webClient.Headers[HttpRequestHeader.ContentType] = "application/json";

                System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                // Make the POST request and get the response

                byte[] responseBytes = webClient.UploadData(URL, "POST", Encoding.UTF8.GetBytes(responseContent));

                // Convert the response to a string (if required)
                string responseString = Encoding.UTF8.GetString(responseBytes);

                Result rstInsertFxLogs = objFIB.InsertRecord(Convert.ToInt64(LogId), MonthDate, responseContent, responseString, User.Identity.Name, "1", Convert.ToInt64(ddlproperty.SelectedValue));

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The JV of the month date: " + (MonthDate.ToString() + (" has been re-pushed.\'); window.location.href=\'../FinancialIntegration/Reports/FXJVRepush.aspx\'"))), true);
            }
        }
        catch (WebException ex)
        {
            // If there's an error, handle it
            if (ex.Response != null)
            {
                HttpWebResponse errorResponse = (HttpWebResponse)ex.Response;
                HttpStatusCode errorCode = errorResponse.StatusCode;
                Result rstInsertFxLogs = objFIB.InsertRecord(Convert.ToInt64(LogId), MonthDate, responseContent, string.Empty, User.Identity.Name, errorResponse.StatusCode.ToString(), Convert.ToInt64(ddlproperty.SelectedValue));
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The JV of the month date: " + (MonthDate.ToString() + (" has not been re-pushed. Please check Fx Log Report.\'); window.location.href=\'../FinancialIntegration/Reports/FxFinanceLogsReport.aspx\'"))), true);
            }
        }
    }

    protected void btnExportJson_Click(object sender, EventArgs e)
    {
        try
        {
            string eDate;

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }


            Result rst = objFIB.GetFxFinanceLogsReportData(Convert.ToInt32(ddlproperty.SelectedValue), eDate, 1);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    SendJsonAsFile(rst.ResultSet.Tables[0], ddlproperty.SelectedItem.Text + "-" + txtToDate.Text.Trim() + " - JsonRequest.txt");
                }
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
        }
    }

    #endregion
}