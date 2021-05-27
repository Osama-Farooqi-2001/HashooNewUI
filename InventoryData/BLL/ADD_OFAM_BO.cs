using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Collections;
using System.Data.SqlClient;

namespace InventoryData.BLL
{
    public class ADD_OFAM_BO
    {
        ADD_OFAM_DO ACDO = new ADD_OFAM_DO(Connections.INVENTORY);

        private String _TagNo;
        private String _Issue_Transaction_ID;
        private String _Issue_Detail_ID;
        private String _OFAMS_Status;
        private String _OFAMS_StatusDesc;
        private String _OFAMS_ID;
        private DateTime _Date;

        public String Issue_Transaction_ID
        {
            get { return _Issue_Transaction_ID; }
            set { _Issue_Transaction_ID = value; }
        }
        public String Issue_Detail_ID
        {
            get { return _Issue_Detail_ID; }
            set { _Issue_Detail_ID = value; }
        }
        public String OFAMS_Status
        {
            get { return _OFAMS_Status; }
            set { _OFAMS_Status = value; }
        }
        public String OFAMS_StatusDesc
        {
            get { return _OFAMS_StatusDesc; }
            set { _OFAMS_StatusDesc = value; }
        }
        public String OFAMS_ID
        {
            get { return _OFAMS_ID; }
            set { _OFAMS_ID = value; }
        }
        public String Tag_No
        {
            get { return _TagNo; }
            set { _TagNo = value; }
        }
        public DateTime Date
        {
            get { return _Date; }
            set { _Date = value; }
        }


        public Result GetOFAMData(string _User_ID,string SalesTaxInvoiceTransactionID )
        {
            return ACDO.GetOFAMData(_User_ID, SalesTaxInvoiceTransactionID);
        }
        public Result CheckEmployeeItemTaging(string _Item_ID)
        {
            return ACDO.CheckEmployeeItemTaging(_Item_ID);
        }
        public Result InsertRecord()
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                Params.Add(new SqlParameter("@Tag_Number", Tag_No));
                Params.Add(new SqlParameter("@Issue_Transaction_ID", _Issue_Transaction_ID));
                Params.Add(new SqlParameter("@Issue_Detail_ID", Issue_Detail_ID));
                Params.Add(new SqlParameter("@OFAMS_Status", OFAMS_Status));
                Params.Add(new SqlParameter("@OFAMS_StatusDesc", OFAMS_StatusDesc));
                Params.Add(new SqlParameter("@OFAMS_ID", OFAMS_ID));
                Params.Add(new SqlParameter("@Date", Date));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                // Result rst = ACDO.InsertRecord(Params, trans);
                Result rst = ACDO.Issue_OFAM_Status_Detail_Insert(Params, trans);
                if ((bool)rst.IsSuccessful)
                {

                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }
        public Result GetOFAMAdditionReportGetData(DateTime? _FromDate, DateTime? _TODate)
        {
            return ACDO.GetOFAMAdditionReportGetData(_FromDate, _TODate);
        }
        public Result GetOFAMInquiryReportGetData(DateTime? _FromDate, DateTime? _TODate)
        {
            return ACDO.GetOFAMInquiryReportGetData(_FromDate, _TODate);
        }

        public Result GetInvoicePaymentReportGetData(DateTime? _FromDate, DateTime? _TODate)
        {
            return ACDO.GetInvoicePaymentReportGetData(_FromDate, _TODate);
        }

        
        

    }
}
