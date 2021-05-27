using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;

namespace InventoryData.DAL
{
    class ADD_OFAM_DO
    {
         #region declaration
            private SqlDataAccessLayer objDataBase;
            public ADD_OFAM_DO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        #region Procedure
            public SqlConnection GetConnection()
            {
                return objDataBase.Connection;
            }
            public Result GetOFAMData(string _User_ID, string SalesTaxInvoiceTransactionID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = _User_ID;
                    objCommand.Parameters.Add("@InvoiceID", SqlDbType.VarChar).Value = SalesTaxInvoiceTransactionID;
                    rst = objDataBase.FillDataSet("SP_ADD_OFAM_GET_DATA", objCommand);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result CheckEmployeeItemTaging(string _Item_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = _Item_ID;
                    rst = objDataBase.FillDataSet("SP_Check_Employee_Item_Taging", objCommand);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result Issue_OFAM_Status_Detail_Insert(ArrayList @params, SqlTransaction trans)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();

                try
                {
                    object param = null;
                    foreach (object param_loopVariable in @params)
                    {
                        param = param_loopVariable;
                        objCommand.Parameters.Add(param);
                    }
                    objCommand.Transaction = trans;
                    rst = objDataBase.ExecuteScalar("SP_ISSUE_OFAM_STATUS_DETAIL_INSERT", objCommand, false);
                    return rst;

                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;

                }
                finally
                {
                    objCommand = null;
                }

            }
            public Result GetOFAMAdditionReportGetData(DateTime? _FromDate, DateTime? _TODate)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = _FromDate;
                    objCommand.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = _TODate;
                    rst = objDataBase.FillDataSet("SP_OFAM_ADDITION_REPORT_GET_DATA", objCommand);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }

            public Result GetOFAMInquiryReportGetData(DateTime? _FromDate, DateTime? _TODate)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = _FromDate;
                    objCommand.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = _TODate;
                    rst = objDataBase.FillDataSet("SP_OFAM_INQUIRY_REPORT_GET_DATA", objCommand);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }

            public Result GetInvoicePaymentReportGetData(DateTime? _FromDate, DateTime? _TODate)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate;
                    objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _TODate;
                    rst = objDataBase.FillDataSet("SP_INVOICE_PAYMENT_REPORT_GET_DATA", objCommand);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
        #endregion

    }
}
