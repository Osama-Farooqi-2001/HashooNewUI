using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Configuration;
using Modules.Common;


/// <summary>
/// Summary description for GetEmployeeByRights2
/// </summary>
public class GetEmployeeByRights2
{
    
        public string[] GetEmployee(string prefixText, int count, string contextKey)
        {
            SqlConnection con = new SqlConnection(UserProfileInfo.GetProfile.ConnectionString);
            DataTable dt = null;
            DataView dv = null;
            List<string> suggestions = new List<string>();
            dt = (DataTable)HttpContext.Current.Session["EmployeeList"];
            if (dt == null)
            {
                SqlCommand cmd = new SqlCommand("SP_GET_EMPLOYEE_BY_RIGHTS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@NAME", SqlDbType.VarChar).Value = prefixText;
                cmd.Parameters.Add("@FORM_ID", SqlDbType.Int).Value = Convert.ToInt32(contextKey);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    dt = ds.Tables[0];
                    HttpContext.Current.Session["EmployeeList"] = dt;
                }
            }
            if ((dt != null))
            {
                dv = dt.Copy().DefaultView;
                dv.RowFilter = "EMP_NAME like  '%" + prefixText + "%' OR USER_ID Like '%" + prefixText + "%'";
                dv.Sort = "EMP_NAME Asc";

                string c = prefixText;
                int indx = 0;
                foreach (DataRowView dvr in dv)
                {
                    if (indx <= count)
                    {
                        suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["EMP_Name"] + " | " + dvr["Designation"] + " | " + dvr["Department_Name"] + " | " + dvr["USER_ID"], dvr["USER_ID"].ToString()));
                        //suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["EMP_NAME"] + " | " + dvr["USER_ID"], dvr["USER_ID"].ToString()));
                        indx += 1;
                    }
                }
            }
            return suggestions.ToArray();
        }



        public string GetPOValue(DateTime POTransactionDate )
        {
            SqlConnection con = new SqlConnection(UserProfileInfo.GetProfile.ConnectionString);
            //double c=5000;

            //return c;

            //DataView dv = null;
            //List<string> suggestions = new List<string>();
            //dt = (DataTable)HttpContext.Current.Session["EmployeeList"];
            //if (dt == null)
            //{
            SqlCommand cmd = new SqlCommand("SP_PURCHASE_ORDER_CURRENTFISCALYEAR_TOTALAMOUNT_GET_DATA ", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@PO_Transaction_Date", SqlDbType.DateTime).Value = POTransactionDate;
                //cmd.Parameters.Add("@FORM_ID", SqlDbType.Int).Value = Convert.ToInt32(contextKey);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

               // return ds.Tables[0].Rows[0][0].ToString();  

            string input,output; 
            double temp; 
            input =ds.Tables[0].Rows[0][0].ToString(); 
           
            temp = double.Parse(input); 

            if (temp != 0)
            {
            output=temp.ToString("#,#.####");
            return output; 
            
            }
            else 
            {
            return input; 
            }


                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    dt = ds.Tables[0];
                //    HttpContext.Current.Session["EmployeeList"] = dt;
                //}
            //}
            
        
        
        }



    }

