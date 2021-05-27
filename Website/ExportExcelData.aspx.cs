using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportExcelData : System.Web.UI.Page
{
    private SqlConnection sqlConn;
    private SqlCommand sqlCom;
    private SqlDataAdapter sqlDa;
    SqlCommand sqlComInsert = new SqlCommand();
    SqlCommand sqlComUpdate = new SqlCommand();
    private SqlConnection sqlConn1;
    private SqlCommand sqlCom1;
    private SqlDataAdapter sqlDa1;
    protected void Page_Load(object sender, EventArgs e)
    {
        try 
        {
            DataTable dt = new DataTable();
            sqlConn = new SqlConnection("Data Source=SQL2014AG1;Database=UBL_ERP;Integrated Security=SSPI;Persist Security Info=False;");
            //sqlConn = new SqlConnection("Data Source=localhost;Initial Catalog=UBL_ERP;User ID=sa;Password=123");
            //sqlConn = new SqlConnection(DBConnection);
            sqlCom = new SqlCommand();
            sqlCom.Connection = sqlConn;
            sqlCom.CommandType = CommandType.Text;
            sqlConn.Open();

            SqlCommand sqlComSelect = new SqlCommand();
            sqlComSelect.Connection = sqlConn;
            sqlComSelect.CommandText = "SP_BSU_REPORT";
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataSet ds = new DataSet();
            adapter.SelectCommand = sqlComSelect;
            adapter.Fill(ds);
            sqlConn.Close();

            if (ds.Tables.Count == 0)
            {
                return;
            }
            dt = ds.Tables[0];
            if (dt.Rows.Count == 0 && dt != null) return;
            // if (gvList.Rows.Count == 0) return;

            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.Charset = Encoding.UTF8.WebName;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Report.xls"));
            Response.AddHeader("Content-Type", "application/Excel");
            Response.ContentType = "application/vnd.xlsx";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    // instantiate a datagrid
                    GridView dg = new GridView();
                    dg.DataSource = dt;
                    dg.DataBind();
                    dg.RenderControl(htw);
                    Response.Write(sw.ToString());
                    dg.Dispose();
                    dt.Dispose();
                    Response.End();
                }
            }
            this.LblError.Text = "";
        
        }
        catch (Exception ex)
        {
            LblError.Text = ex.Message.ToString();
        }
        
    }
    //protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    //{
    //    DataTable dt = new DataTable();
    //    sqlConn = new SqlConnection("Data Source=10.1.111.98;Initial Catalog=UBL_ERP");
    //    //sqlConn = new SqlConnection(DBConnection);
    //    sqlCom = new SqlCommand();
    //    sqlCom.Connection = sqlConn;
    //    sqlCom.CommandType = CommandType.Text;
    //    sqlConn.Open();

    //    SqlCommand sqlComSelect = new SqlCommand();
    //    sqlComSelect.Connection = sqlConn;
    //    sqlComSelect.CommandText = "SP_BSU_REPORT";
    //    if (sqlConn.State == ConnectionState.Closed)
    //    {
    //        sqlConn.Open();
    //    }
    //    SqlDataAdapter adapter = new SqlDataAdapter();
    //    Result rst = new Result();
    //    adapter.SelectCommand = sqlComSelect;
    //    adapter.Fill(rst.ResultSet);
    //    sqlConn.Close();
       
    //    //rst = dt.Tables[0];
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count == 0)
    //        {
    //            return;
    //        }
    //        dt = rst.ResultSet.Tables[0];
    //        if (dt.Rows.Count == 0 && dt != null) return;
    //        // if (gvList.Rows.Count == 0) return;

    //        Response.Clear();
    //        Response.ClearHeaders();
    //        Response.ClearContent();
    //        Response.Charset = Encoding.UTF8.WebName;
    //        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Report.xls"));
    //        Response.AddHeader("Content-Type", "application/Excel");
    //        Response.ContentType = "application/vnd.xlsx";
    //        using (StringWriter sw = new StringWriter())
    //        {
    //            using (HtmlTextWriter htw = new HtmlTextWriter(sw))
    //            {
    //                // instantiate a datagrid
    //                DataGrid dg = new DataGrid();
    //                dg.DataSource = dt;
    //                dg.DataBind();
    //                dg.RenderControl(htw);
    //                Response.Write(sw.ToString());
    //                dg.Dispose();
    //                dt.Dispose();
    //                Response.End();
    //            }
    //        }
    //        this.LblError.Text = "";
    //    }
    //    else
    //    {
    //        this.LblError.Visible = true;
    //        this.LblError.Text = rst.Message.ToString();
    //    }
    //}
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
}