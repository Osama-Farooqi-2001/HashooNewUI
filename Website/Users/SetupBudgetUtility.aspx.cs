using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data.Common;
using System.Data;
using Security.SecurityBOL;
using SecurityCS.BAL;
using Modules.Common;
using System.IO;
using System.Configuration;
using System.Activities.Statements;




public partial class Users_SetupBudgetUtility : System.Web.UI.Page
{
    #region "Declarations"
    private int ReportFormID = 198;
    private SetupBudgetUtilityBO SBUBO;
    public int cnt;
    //Below variables added by ahmer when creating excel to sql mechanism
    OleDbConnectionStringBuilder excelSqlConBld = default(OleDbConnectionStringBuilder);
    OleDbConnection excelSqlCon = default(OleDbConnection);
    OleDbCommand excelSqlCmd = default(OleDbCommand);
    //Dim excelSqlDR As OleDbDataReader
    OleDbDataAdapter excelSqlAdp = default(OleDbDataAdapter);
    string excelQuery = null;


    #endregion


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
        SBUBO = new SetupBudgetUtilityBO();
        if (!Page.IsPostBack)
        {
            //Session["UserName"] = User.Identity.Name;
            if (UserRights == null)
            {
                //if ((Session["UserName"] == null | Session["AuthToken"] == null | Request.Cookies["AuthToken"] == null))
                //{
                //    Response.Redirect("/Default.aspx");
                //}

                //if (!(Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value)))
                //{
                //    Response.Redirect("/Default.aspx");
                //}

                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, 25);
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

            if (UtilityMethods.IsRightAllowed(UserRights, 25, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            // LoadStartUpData();
        }

    }

    protected void btnImport_Click(object sender, EventArgs e)
    {
        const int PROJECT_NAME_COLUMN = 6;
        const int CRC_COLUMN = 12;
        const int START_DATE_COLUMN = 14;
        const int DESCRIPTION_COLUMN = 2;
        const int SL_CODE_COLUMN = 5;
        const int AMOUNT_COLUMN = 13;

        if (fuAttachmentAdd.HasFile)
        {
            Result rst = new Result();
            Random rndNumber = new Random();
            int number = rndNumber.Next();
            // string excelConnStr = "";

            string fileName = string.Concat(number);
            string Extension = Path.GetExtension(fuAttachmentAdd.PostedFile.FileName);
            ViewState["RandomfileName"] = fileName + Extension;
            string SaveLocation = Server.MapPath("~/Users/BudgetAttachment") + fileName + Extension;
            fuAttachmentAdd.PostedFile.SaveAs(SaveLocation);
            try
            {
                DataTable dt1;
                DataTable dt2 = new DataTable();
                String excelSqlConProp = string.Empty;
                excelSqlConBld = new OleDbConnectionStringBuilder();
                excelSqlConBld.DataSource = SaveLocation;

                if (Path.GetExtension(fuAttachmentAdd.FileName).Equals(".xls"))
                {
                    excelSqlConBld.Provider = "Microsoft.Jet.OLEDB.4.0";
                    excelSqlConProp = "Excel 8.0;HDR=Yes;IMEX=1";
                }
                else if (Path.GetExtension(fuAttachmentAdd.FileName).Equals(".xlsx"))
                {
                    excelSqlConBld.Provider = "Microsoft.ACE.OLEDB.12.0";
                    excelSqlConProp = "Excel 12.0;HDR=Yes;IMEX=1";
                }

                excelSqlConBld.Add("Extended Properties", excelSqlConProp);
                excelSqlCon = new OleDbConnection(excelSqlConBld.ToString());

                //Get the name of First Sheet
                excelSqlCon.Open();
                dt1 = excelSqlCon.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                string tableName = dt1.Rows[0]["TABLE_NAME"].ToString();
                excelSqlCon.Close();

                //Read Data from First Sheet
                excelSqlCon.Open();
                excelQuery = "SELECT * From [" + tableName + "]";
                excelSqlCmd = new OleDbCommand(excelQuery, excelSqlCon);
                excelSqlAdp = new OleDbDataAdapter(excelSqlCmd);
                excelSqlAdp.Fill(dt2);
                excelSqlCon.Close();

                //using (bulkCopy == new SqlBulkCopy(coreSqlCon))
                //{
                //    coreSqlCon.Open();
                //    bulkCopy.DestinationTableName = "Table_1";
                //    bulkCopy.WriteToServer(dt2);
                //    coreSqlCon.Close();

                //}

                //Bind Data to GridView

                if (dt2.Columns.Count != 20)
                {
                    lblerror.Text = "error file format is not correct columns count is not matching!";
                    return;
                }
                if (dt2.Columns[PROJECT_NAME_COLUMN].DataType != typeof(string)
                    && dt2.Columns[CRC_COLUMN].DataType != typeof(string)
                    && dt2.Columns[START_DATE_COLUMN].DataType != typeof(DateTime)
                    && dt2.Columns[DESCRIPTION_COLUMN].DataType != typeof(string)
                    && dt2.Columns[SL_CODE_COLUMN].DataType != typeof(string)
                    && dt2.Columns[AMOUNT_COLUMN].DataType != typeof(double))
                {
                    lblerror.Text = "Error file format is not correct --- Columns data type is not matching!";
                }

                if (
                    (dt2.Columns[PROJECT_NAME_COLUMN].ToString() == string.Empty)
                    && (dt2.Columns[CRC_COLUMN].ToString() == string.Empty)
                    && (dt2.Columns[START_DATE_COLUMN].ToString() == string.Empty)
                    && (dt2.Columns[DESCRIPTION_COLUMN].ToString() == string.Empty)
                    && (dt2.Columns[SL_CODE_COLUMN].ToString() == string.Empty)
                    && (dt2.Columns[AMOUNT_COLUMN].ToString() == string.Empty))
                {
                    lblerror.Text = "Error file format is not correct --- Columns header Empty!";
                }
                //DataRow dr1 = dt2.Rows[dt2.Rows.Count - 1];
                //dr1.Delete();
                //dt2.AcceptChanges();

                rst = SBUBO.checkRecord(dt2);
                if (rst.Message.ToString().Trim() == "")
                {
                    Result rst1 = new Result();
                    rst1 = SBUBO.InsertRecord(dt2, User.Identity.Name, Convert.ToInt32(AppUtility.GetEmployeeID), 198, Convert.ToInt32(AppUtility.GetEmployeeID), string.Empty);
                    lblerror.ForeColor = System.Drawing.Color.Green;
                    lblerror.Text = rst1.Message.ToString();

                    if (dt2.Rows.Count > 0)
                    {
                        DataRow dr = dt2.Rows[dt2.Rows.Count - 1];
                        dr.Delete();
                        dt2.AcceptChanges();
                    }
                    dt2.DefaultView.Sort = "[CRC Combination] ASC,[PRJ_PRJNAM] ASC,[Full Figure] ASC";
                    dt2.AcceptChanges();
                    gvlist.DataSource = dt2;
                    gvlist.DataBind();

                }
                else
                {
                    lblerror.Text = rst.Message.ToString();
                }

            }
            catch (Exception ex)
            {
                lblerror.Text = "The file type is not valid. Please provide only .xls file!";
            }
        }
    }

    protected void gvlist_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
}
