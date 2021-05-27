using Modules.Common;
using RFQ.BAL.Transaction;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RFQ_Transaction_RFQ : System.Web.UI.Page
{
    #region "Declaration"
        int FormID = 334;
        private RFQBO RFQBO;
       private SystemActivityBusinessObject saBO;
    #endregion

    private void loadstartupdate()
    {
        Result rst = new Result();
        rst = RFQBO.getStartUpdataRFQBasic();
        Session["Project"] = rst.ResultSet.Tables[0];
    }
    private void PopulateBusniessObjects()
    {
        RFQBO.RFQ_Title = txtRFQTitle.Text;
        RFQBO.Project_ID = Int64.Parse(hdnProjectID.Value);
        RFQBO.Created_By_ID = Int64.Parse(AppUtility.GetEmployeeID);
        RFQBO.Created_By_Date = DateTime.Now;
    }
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
    protected void Page_Load(object sender, EventArgs e)
    {
        RFQBO = new RFQBO();
        saBO = new SystemActivityBusinessObject();
        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();

                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare") == false)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    
                    }
                    loadstartupdate();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                 
                }
            }        
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        Result rst = new Result();
        try
        {
            if (hdnProjectID.Value != "") {
                if (Page.IsValid == true)
                {
                    PopulateBusniessObjects();

                    rst = RFQBO.InsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rst1 = saBO.InsertRecord(User.Identity.Name, rst.Identity.ToString(), FormID, "1", AppUtility.GetEmployeeID, "");
                        if ((bool)rst1.IsSuccessful)
                        {
                            Session["RFQ_ID"] = rst.Identity.ToString();


                            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx?RFQID=" + rst.Identity.ToString() + "'", true);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                        }
                    }
                }
          
            }
            else
            {
                lblError.Text = "Kindly Select the project.";
            }
           
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetProjectList(string prefixText, int count) 
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Project"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Project_Title like  '%" + prefixText + "%' ";
            dv.Sort = "Project_Title Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Project_Title"].ToString(), dvr["Project_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }


}
