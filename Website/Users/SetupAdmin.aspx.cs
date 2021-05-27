using Inventory.InventoryBOL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Users_SetupAdmin : System.Web.UI.Page
{  
    #region "Declaration"
        private DataTable dt;
        SqlConnection con;
        SqlCommand objSqlCommand;
    #endregion

    #region "Procedure"
        protected void ClearFeilds()
        {
            lblerror.Text = "";
            lblCount.Text = "";
            txtInsertQuery.Text = string.Empty;
            gvDisplayQueryResult.DataSource = null;
            gvDisplayQueryResult.DataBind();
        }
    #endregion
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (User.Identity.Name == "azhar.ayoub")
        {
            dt = new DataTable();
            con = new SqlConnection(UserProfileInfo.GetProfile.ConnectionString);
        }
        else
        {
            Response.Redirect("~/Default.aspx");
        }
        
    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        btnSave_Click(btnExcel, e);
        if (gvDisplayQueryResult.Rows.Count == 0) return;
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Query.xls"));
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        //Change the Header Row back to white color
        gvDisplayQueryResult.HeaderRow.Style.Add("background-color", "#FFFFFF");
        //Applying stlye to gridview header cells
        for (int i = 0; i < gvDisplayQueryResult.HeaderRow.Cells.Count; i++)
        {
            gvDisplayQueryResult.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
            gvDisplayQueryResult.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            gvDisplayQueryResult.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
        }
        int j = 1;
        //This loop is used to apply stlye to cells based on particular row
        foreach (GridViewRow gvrow in gvDisplayQueryResult.Rows)
        {
            gvrow.BackColor = System.Drawing.Color.White;
            if (j <= gvDisplayQueryResult.Rows.Count)
            {
                if (j % 2 != 0)
                {
                    for (int k = 0; k < gvrow.Cells.Count; k++)
                    {
                        gvrow.Cells[k].Style.Add("background-color", "#FFFFFF");
                        gvrow.Cells[k].Style.Add("border", "1px solid #999999");
                    }
                }
            }
            j++;
        }
        gvDisplayQueryResult.RenderControl(htw);
        Response.Write(sw.ToString());
        gvDisplayQueryResult.AllowPaging = false;
        gvDisplayQueryResult.DataBind();
        Response.End();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    public Result ExecuteNonQuery(string _Qurey, SqlCommand _objSqlCommand, bool closeConnection)
    {
        DataTable tempTable = new DataTable();
        SqlParameter sqlParam = new SqlParameter();
        Result rst = new Result();
        try
        {
            objSqlCommand = _objSqlCommand;
            objSqlCommand.CommandType = CommandType.Text;
            objSqlCommand.CommandText = _Qurey;
            objSqlCommand.Connection = con;
            object val = null;

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            val = objSqlCommand.ExecuteNonQuery();
            if (closeConnection)
            {
                con.Close();
            }
            rst.IsSuccessful = true;
            rst.Identity = val;
            rst.Message = "The record has been saved successfully!";
            return rst;

        }
        catch (Exception ex)
        {
            rst.IsSuccessful = 0;
            rst.Message = ex.Message.ToString();
            return rst;

        }
        finally
        {
            if (closeConnection)
            {
                con.Close();
            }
        }
    }


    protected void btndelete_Click(object sender, EventArgs e)
    {
        var query = txtInsertQuery.Text.ToString().Trim();
        var error = string.Empty;
        try
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand(query, con);
            if (txtInsertQuery.Text == "" && txtInsertQuery.Text == string.Empty)
            {
                lblerror.Text = "Please fill textbox with some query";
                con.Close();
            }
            else
            {
                Result Result = ExecuteNonQuery(txtInsertQuery.Text, cmd, true);
                if (!(bool)Result.IsSuccessful)
                {
                    lblerror.Text = Result.Message.ToString();
                }
                else
                {
                    //lblCount.Text = Result.ToString();
                    lblerror.Text = Result.Identity.ToString();
                }
                //Result Result =  cmd.ExecuteNonQuery();
            }

            gvDisplayQueryResult.DataSource = dt;
            gvDisplayQueryResult.DataBind();
            con.Close();
        }
        catch (SqlException ex)
        {
            for (int i = 0; i < ex.Errors.Count; i++)
            {
                lblerror.Text = "Index #" + i + "\n" +
                    "Message: " + ex.Errors[i].Message + "\n" +
                    "LineNumber: " + ex.Errors[i].LineNumber + "\n" +
                    "Source: " + ex.Errors[i].Source + "\n" +
                    "Procedure: " + ex.Errors[i].Procedure + "\n";
            }
        }
    }
    
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        var query = txtInsertQuery.Text.ToString().Trim();
        var error = string.Empty;
        try
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand(query, con);
            if (txtInsertQuery.Text == "" && txtInsertQuery.Text == string.Empty)
            {
                lblerror.Text = "Please fill textbox with some query";
                con.Close();
            }
            else
            {
                Result Result = ExecuteNonQuery(txtInsertQuery.Text, cmd, true);
                if (!(bool)Result.IsSuccessful)
                {
                    lblerror.Text = Result.Message.ToString();
                }
                else
                {
                    //lblCount.Text = Result.ToString();
                    lblerror.Text = Result.Identity.ToString();
                }
            }

            gvDisplayQueryResult.DataSource = dt;
            gvDisplayQueryResult.DataBind();
            con.Close();
        }
        catch (SqlException ex)
        {
            for (int i = 0; i < ex.Errors.Count; i++)
            {
                lblerror.Text = "Index #" + i + "\n" +
                    "Message: " + ex.Errors[i].Message + "\n" +
                    "LineNumber: " + ex.Errors[i].LineNumber + "\n" +
                    "Source: " + ex.Errors[i].Source + "\n" +
                    "Procedure: " + ex.Errors[i].Procedure + "\n";
            }
        }
    }

    protected void btnInsert_Click(object sender, EventArgs e)
    {
        var query = txtInsertQuery.Text.ToString().Trim();
        var error = string.Empty;
        try
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand(query, con);
            if (txtInsertQuery.Text == "" && txtInsertQuery.Text == string.Empty)
            {
                lblerror.Text = "Please fill textbox with some query";
                con.Close();
            }
            else
            {
                Result Result = ExecuteNonQuery(txtInsertQuery.Text, cmd, true);
                if (!(bool)Result.IsSuccessful)
                {
                    lblerror.Text = Result.Message.ToString();
                }
                else
                {
                    //lblCount.Text = Result.ToString();
                    lblerror.Text = Result.Identity.ToString(); 
                }
                //Result Result =  cmd.ExecuteNonQuery();


            }

            gvDisplayQueryResult.DataSource = dt;
            gvDisplayQueryResult.DataBind();
            con.Close();
        }
        catch (SqlException ex)
        {
            for (int i = 0; i < ex.Errors.Count; i++)
            {
                lblerror.Text = "Index #" + i + "\n" +
                    "Message: " + ex.Errors[i].Message + "\n" +
                    "LineNumber: " + ex.Errors[i].LineNumber + "\n" +
                    "Source: " + ex.Errors[i].Source + "\n" +
                    "Procedure: " + ex.Errors[i].Procedure + "\n";
            }
        }
    }
      
    protected void btnSave_Click(object sender, EventArgs e)
    {
        var query = txtInsertQuery.Text.ToString().Trim();
        var error = string.Empty;
        try
        {

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand(query, con);
            if (txtInsertQuery.Text == "" && txtInsertQuery.Text == string.Empty)
            {
                lblerror.Text = "Please fill textbox with some query";
                con.Close();
            }
            else 
            {
                dt.Load(cmd.ExecuteReader());
                lblCount.Text = dt.Rows.Count.ToString();
                lblerror.Text = "";
            }
            
            gvDisplayQueryResult.DataSource = dt;
            gvDisplayQueryResult.DataBind();
            con.Close();
            
        }
        catch (SqlException ex)
        {
            for (int i = 0; i < ex.Errors.Count; i++)
            {
                lblerror.Text = "Index #" + i + "\n" +
                    "Message: " + ex.Errors[i].Message + "\n" +
                    "LineNumber: " + ex.Errors[i].LineNumber + "\n" +
                    "Source: " + ex.Errors[i].Source + "\n" +
                    "Procedure: " + ex.Errors[i].Procedure + "\n";
            }
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFeilds();
    }
}