using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Collections;
using System.Data;

namespace SecurityCS.DAL
{
    public class RecieptStatusNewReportDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public RecieptStatusNewReportDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        #region "Procedure"
            public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

            public Result GetRecieptStatusNewReportData(int RowIndex, int Pagesize, Boolean IsReceiptCreated, Boolean IsInvoiceAccepted)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                    objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                    objCommand.Parameters.AddWithValue("@IsReceiptCreated", IsReceiptCreated);
                    objCommand.Parameters.AddWithValue("@IsInvoiceAccepted", IsInvoiceAccepted);
                    rst = objDataBase.FillDataSet("SP_RECIEPT_STATUS_NEW_REPORT", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }

            public Result GetRecieptStatusNewReportExcel(Boolean IsReceiptCreated, Boolean IsInvoiceAccepted)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.AddWithValue("@IsReceiptCreated", IsReceiptCreated);
                    objCommand.Parameters.AddWithValue("@IsInvoiceAccepted", IsInvoiceAccepted);
                    rst = objDataBase.FillDataSet("SP_RECIEPT_STATUS_NEW_REPORT_EXCEL", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
        #endregion
    }
}
