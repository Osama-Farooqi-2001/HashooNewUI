using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InventoryData;
using InventoryData.BLL;
using Security.SecurityBOL;

public partial class Inventory_Setups_SetupTechnicalAssessmentRequired : System.Web.UI.Page
{
    #region declaration
    int FormID = 279;
        private SetupTechnicalAssessmentRequiredBO _objData;
    #endregion

    #region Methods
        public DataTable CreateParametersDetailTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Technical_Assessment_Parameter_ID");
            dt.Columns.Add("Parameter");
            dt.Columns.Add("Power_Load");
            return dt;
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
        public void LoadStartupData()
        {
            Result rst = _objData.GetStartUpData();
            ddlItem.DataSource = rst.ResultSet.Tables[0];
            ddlItem.DataValueField = "Item_ID";
            ddlItem.DataTextField = "Item_Name";
            ddlItem.DataBind();
            ddlItem.Items.Insert(0, new ListItem("--Select--", ""));

            ddlFindItem.DataSource = rst.ResultSet.Tables[0];
            ddlFindItem.DataValueField = "Item_ID";
            ddlFindItem.DataTextField = "Item_Name";
            ddlFindItem.DataBind();
            ddlFindItem.Items.Insert(0, new ListItem("--Select--", ""));

            
        }
        public void LoadNonBudgetedDetail(DataTable dtDetailTable)
        {
            this.gvList.Visible = true;
            if (dtDetailTable.Rows.Count == 0)
            {

                dtDetailTable.Rows.Add(dtDetailTable.NewRow()); // add empty row
                this.gvList.DataSource = dtDetailTable;
                this.gvList.ShowFooter = true;
                this.gvList.DataBind();
                this.gvList.Rows[0].Visible = false;
                this.gvList.Rows[0].Controls.Clear();
                this.gvList.Rows[0].Cells.Clear();
               // this.gvList.Columns[3].Visible = false;


                string Items = System.Configuration.ConfigurationManager.AppSettings["ACItemID"].ToString();
                string[] item = Items.Split(',');

                for (int i = 0; i < item.Length; i++)
                {
                    if (ddlItem.SelectedValue == item[i])
                    {
                        //this.gvList.Columns[2].Visible = true;
                        this.gvList.Columns[2].Visible = false;
                        break;
                    }
                    else 
                    {
                        this.gvList.Columns[2].Visible = true;
                        //this.gvList.Columns[2].Visible = false;
                    }
                }
                
            }
            else
            {
                string Items = System.Configuration.ConfigurationManager.AppSettings["ACItemID"].ToString();
                string[] item = Items.Split(',');

                for (int i = 0; i < item.Length; i++)
                {
                    if (dtDetailTable.Rows[0][1].ToString().Trim() == item[i])
                    {
                        //this.gvList.Columns[2].Visible = true;
                        this.gvList.Columns[2].Visible = false;
                        break;
                    }
                    else
                    {
                        this.gvList.Columns[2].Visible = true;
                        //this.gvList.Columns[2].Visible = false;
                    }
                }

                //if (ddlItem.SelectedValue == dtDetailTable.Rows[0][1].ToString().Trim())
                //{
                //    //this.gvList.Columns[2].Visible = true;
                //    this.gvList.Columns[2].Visible = false;
                    
                //}
                //else
                //{
                //    this.gvList.Columns[2].Visible = true;
                //    //this.gvList.Columns[2].Visible = false;
                //}
                
                this.gvList.DataSource = dtDetailTable;
                this.gvList.DataBind();
                
            }
            ViewState["Technical_Assessment_Parameter_ID"] = dtDetailTable.Rows[dtDetailTable.Rows.Count - 1]["Technical_Assessment_Parameter_ID"];

            if (ViewState["Technical_Assessment_Parameter_ID"].ToString() == "")
            {
                ViewState["Technical_Assessment_Parameter_ID"] = 0;
            }

        }

        public void FillListGV() 
        {
            Result rst = new Result();
            rst = _objData.GetALLData(ddlFindItem.SelectedValue);
            if ((bool)rst.IsSuccessful)
            {
                gv.DataSource = rst.ResultSet.Tables[0];
                gv.DataBind();
            }

        }

    #endregion

    #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objData = new SetupTechnicalAssessmentRequiredBO();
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
                                Alert.Show("You aren't allowed to access the page!");
                                Response.Redirect("../default.aspx", true);
                            }
                        }
                    }
                    if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }

                    if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                    {
                        btnSave.Visible = false;
                        gvList.Columns[3].Visible = false;
                        gvList.Columns[4].Visible = false;
                        lblError.Text = "Your Dont have rigth to prepare!";
                    }
                    LoadStartupData();
                    Session["DetailTable"] = CreateParametersDetailTable();
                  //  FillListGV();
                  //  LoadNonBudgetedDetail((DataTable)Session["DetailTable"]);
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.ToString();
            }

        }
        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["DetailTable"] = null;
            Session["DetailTable"] = CreateParametersDetailTable();
            LoadNonBudgetedDetail((DataTable)Session["DetailTable"]);
        }

        protected void gvList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Add"))
            {
                TextBox txtParameters = (TextBox)this.gvList.FooterRow.FindControl("txtParameters");
                TextBox txtPowerLoad = (TextBox)this.gvList.FooterRow.FindControl("txtPowerLoad");
                RequiredFieldValidator rfvParameters = (RequiredFieldValidator)this.gvList.FooterRow.FindControl("rfvParameters");
                rfvParameters.Enabled = true;
                Page.Validate("Detail");
                if (Page.IsValid == true)
                {
                    DataTable dt = new DataTable();
                    dt = (DataTable)Session["DetailTable"];
                    if (this.gvList.Rows[0].Visible == false)
                    {
                        dt.Rows.Clear();
                    }
                    DataRow dr = dt.NewRow();
                    dr["Technical_Assessment_Parameter_ID"] = Convert.ToInt32(ViewState["Technical_Assessment_Parameter_ID"]) + 1;
                    dr["Parameter"] = txtParameters.Text;
                    dr["Power_Load"] = txtPowerLoad.Text == string.Empty ? Convert.ToDecimal("0").ToString() : txtPowerLoad.Text.Trim(); //txtPowerLoad.Text;
                    dt.Rows.Add(dr);
                    dt.AcceptChanges();
                    ViewState["Technical_Assessment_Parameter_ID"] = Convert.ToInt64(ViewState["Technical_Assessment_Parameter_ID"]) + 1;
                    Session["DetailTable"] = dt;
                    this.gvList.DataSource = dt;
                    this.gvList.DataBind();
                }
            }
        }
        protected void gvList_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DataTable dt = (DataTable)Session["DetailTable"];
            dt.Rows[e.RowIndex].Delete();
            dt.AcceptChanges();
            Session["DetailTable"] = dt;
            this.LoadNonBudgetedDetail(dt);

        }
        protected void gvList_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            this.gvList.ShowFooter = true;
            this.gvList.EditIndex = -1;
            this.gvList.DataSource = Session["DetailTable"];
            this.gvList.DataBind();
        }
        protected void gvList_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox txtParameters = (TextBox)this.gvList.Rows[e.RowIndex].FindControl("txtEditParameters");
            TextBox txtPowerLoad = (TextBox)this.gvList.Rows[e.RowIndex].FindControl("txtEditPowerLoad");
            RequiredFieldValidator rfvParameters = (RequiredFieldValidator)this.gvList.Rows[e.RowIndex].FindControl("rfvEditParameters");
            rfvParameters.Enabled = true;
            Page.Validate("Detail");
            if (Page.IsValid == true)
            {
                ViewState["Selected_Technical_Assessment_Parameter_ID"] = this.gvList.DataKeys[e.RowIndex].Values[0].ToString();
                DataTable dt = (DataTable)Session["DetailTable"];
                DataRow[] dr = dt.Select("Technical_Assessment_Parameter_ID =" + ViewState["Selected_Technical_Assessment_Parameter_ID"]);
                dr[0]["Technical_Assessment_Parameter_ID"] = ViewState["Selected_Technical_Assessment_Parameter_ID"];
                dr[0]["Parameter"] = txtParameters.Text.Trim();
                dr[0]["Power_Load"] = txtPowerLoad.Text == string.Empty ? Convert.ToDecimal("0").ToString() : txtPowerLoad.Text.Trim();
                dt.AcceptChanges();
                Session["DetailTable"] = dt;
                this.gvList.ShowFooter = true;
                this.gvList.EditIndex = -1;
                this.gvList.DataSource = dt;
                this.gvList.DataBind();
            }

        }
        protected void gvList_RowEditing(object sender, GridViewEditEventArgs e)
        {
            DataTable dt = (DataTable)Session["DetailTable"];
            this.gvList.ShowFooter = false;
            this.gvList.EditIndex = e.NewEditIndex;
            LoadNonBudgetedDetail(dt);

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnSave.Text == "Save")
                {
                    Result rst = new Result();
                    _objData.Item_ID = ddlItem.SelectedValue;
                    _objData.Is_Active = chkIsActive.Checked;
                    _objData.Prepared_By_ID = Convert.ToInt32(AppUtility.GetEmployeeID);
                    _objData.Prepared_Date = DateTime.Now;
                    rst = _objData.InsertRecord((DataTable)Session["DetailTable"]);
                    if ((bool)rst.IsSuccessful)
                    {
                        //Fill gv code 
                        gvList.SelectedIndex = -1;
                        ddlItem.SelectedValue = "";
                        Session["DetailTable"] = null;
                        Session["DetailTable"] = CreateParametersDetailTable();
                        LoadNonBudgetedDetail((DataTable)Session["DetailTable"]);
                        Session["DetailTable"] = null;
                    }
                    else
                    {
                        lblError.Text = rst.Message.ToString();
                    }
                }
                else if (btnSave.Text == "Update")
                {

                    Result rst = new Result();
                    _objData.Item_ID = ddlItem.SelectedValue;
                    _objData.Is_Active = chkIsActive.Checked;
                    _objData.Prepared_By_ID = Convert.ToInt32(AppUtility.GetEmployeeID);
                    _objData.Prepared_Date = DateTime.Now;
                    rst = _objData.updateRecord((DataTable)Session["DetailTable"]);
                    if ((bool)rst.IsSuccessful)
                    {
                        //Fill gv code 
                        gvList.SelectedIndex = -1;
                        ddlItem.SelectedValue = "";
                        ddlFindItem.SelectedIndex = -1;
                        Session["DetailTable"] = null;
                        Session["DetailTable"] = CreateParametersDetailTable();
                        LoadNonBudgetedDetail((DataTable)Session["DetailTable"]);
                        Session["DetailTable"] = null;
                    }
                    else
                    {
                        lblError.Text = rst.Message.ToString();
                    }

                }

            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message.ToString();
            }
        }
        protected void gv_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gv.SelectedRow;
            try
            {
                Result rst = new Result();
                ddlItem.SelectedValue = row.Cells[1].Text;
                chkIsActive.Checked = Convert.ToBoolean(row.Cells[3].Text);
                rst = _objData.GetALLDataByItemID(row.Cells[1].Text);
                gvList.ShowFooter = true;
                Session["DetailTable"] = rst.ResultSet.Tables[0];
                LoadNonBudgetedDetail(rst.ResultSet.Tables[0]);
                btnSave.Text = "Update";

            }
            catch (Exception ex)
            {
                lblError.Text = ex.ToString();
            }
        }
        protected void btnFind_Click(object sender, EventArgs e)
        {
            gv.DataSource = null;
            gv.DataBind();
            FillListGV();
        }
        
    #endregion
}