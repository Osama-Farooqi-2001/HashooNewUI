using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using InventoryData.DAL;
using System.Data;
using System.Collections;
using System.Data.SqlClient;

namespace InventoryData.BLL
{
    public class SetupWarehouseBO
    {
        SetupWarehouseDO ACDO = new SetupWarehouseDO(Connections.INVENTORY);

        #region Declaration
        //Declare Private variable's
        private long _ID;
        private string _Warehouse_Name;
        private long _Make_Id;
        private long _Frequency_Requests_Day;
        private char _Priority;
        private long _PreparedBy;
        private DateTime _PreparedDate;
        private long _ModifyBy;
        private DateTime _ModifyDate;
        #endregion


        #region Methods
        public Result GetCategory1Data()
        {
            return ACDO.GetCategory1Data();
        }
        public Result GetALLListData(string _strFilter)
        {
            return ACDO.GetALLListData(_strFilter);
        }
        public Result GetNonBudgetedGetData(long NonBudgetedID)
        {
            return ACDO.GetWarehouseGetData(NonBudgetedID);
        }

        //public Result InsertRecord(DataTable dtAMRItemDetail)
        //{

        //    ArrayList @params = new ArrayList();
        //    SqlConnection con = ACDO.GetConnection();
        //    try
        //    {
        //        @params.Add(new SqlParameter("@Approving_Authorities", Approving_Authorities));
        //        @params.Add(new SqlParameter("@Approval_Limit_From", Approval_Limit_From));
        //        @params.Add(new SqlParameter("@Approval_Limit_To", Approval_Limit_To));
        //        @params.Add(new SqlParameter("@Frequency_Requests_Day", Frequency_Requests_Day));
        //        @params.Add(new SqlParameter("@Priority", Priority));
        //        @params.Add(new SqlParameter("@PreparedBy", PreparedBy));
        //        @params.Add(new SqlParameter("@PreparedDate", PreparedDate));
        //        con.Open();
        //        SqlTransaction trans = con.BeginTransaction();
        //        Result rst = ACDO.InsertMasterRecord(@params, trans);

        //        if ((bool)rst.IsSuccessful)
        //        {
        //            Result rst2 = default(Result);
        //            ArrayList detailParams = null;
        //            DataRow dr = null;
        //            foreach (DataRow dr_loopVariable in dtAMRItemDetail.Rows)
        //            {
        //                dr = dr_loopVariable;
        //                //'If Not dr(1) Is System.DBNull.Value Then
        //                detailParams = this.GetDetailParams(Convert.ToInt64(rst.Identity), dr);
        //                rst2 = ACDO.InsertDetailRecord(detailParams, trans);

        //                if (!(bool)rst2.IsSuccessful)
        //                {
        //                    trans.Rollback();
        //                    con.Close();
        //                    return rst2;
        //                }
        //            }
        //            trans.Commit();
        //            con.Close();
        //            return rst;
        //        }
        //        else
        //        {
        //            trans.Rollback();
        //            con.Close();
        //            return rst;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Result rst = new Result();
        //        rst.IsSuccessful = false;
        //        rst.Message = ex.Message;
        //        con.Close();
        //        return rst;
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }
        //}

        //public Result UpdateRecord(DataTable dtAMRItemDetail)
        //{
        //    ArrayList @params = new ArrayList();
        //    SqlConnection con = ACDO.GetConnection();
        //    try
        //    {
        //        @params.Add(new SqlParameter("@Non_budgeted_ID", ID));
        //        @params.Add(new SqlParameter("@Approving_Authorities", Approving_Authorities));
        //        @params.Add(new SqlParameter("@Approval_Limit_From", Approval_Limit_From));
        //        @params.Add(new SqlParameter("@Approval_Limit_To", Approval_Limit_To));
        //        @params.Add(new SqlParameter("@Frequency_Requests_Day", Frequency_Requests_Day));
        //        @params.Add(new SqlParameter("@Priority", Priority));
        //        @params.Add(new SqlParameter("@Modified_By", ModifyBy));
        //        @params.Add(new SqlParameter("@ModifiedDate", ModifyDate));
        //        con.Open();
        //        SqlTransaction trans = con.BeginTransaction();
        //        Result rst = ACDO.updateMasterRecord(@params, trans);
        //        if ((bool)rst.IsSuccessful)
        //        {
        //            Result rst2 = default(Result);
        //            ArrayList detailParams = null;
        //            DataRow dr = null;
        //            rst2 = ACDO.deleteDetailRecord(this.ID, trans);
        //            if (!(bool)rst2.IsSuccessful)
        //            {
        //                trans.Rollback();
        //                con.Close();
        //                return rst2;
        //            }
        //            foreach (DataRow dr_loopVariable in dtAMRItemDetail.Rows)
        //            {
        //                dr = dr_loopVariable;
        //                //'If Not dr(1) Is System.DBNull.Value Then
        //                detailParams = this.GetDetailParams(Convert.ToInt64(ID), dr);
        //                rst2 = ACDO.InsertDetailRecord(detailParams, trans);

        //                if (!(bool)rst2.IsSuccessful)
        //                {
        //                    trans.Rollback();
        //                    con.Close();
        //                    return rst2;
        //                }
        //            }
        //            trans.Commit();
        //            con.Close();
        //            return rst;
        //        }
        //        else
        //        {
        //            trans.Rollback();
        //            con.Close();
        //            return rst;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Result rst = new Result();
        //        rst.IsSuccessful = false;
        //        rst.Message = ex.Message;
        //        con.Close();
        //        return rst;
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }
        //}

        private ArrayList GetDetailParams(long NB_ID, DataRow dr)
        {

            ArrayList @params = new ArrayList();
            @params.Add(new SqlParameter("@Non_budgeted_ID", NB_ID));
            @params.Add(new SqlParameter("@F_Code", dr["F_Code"]));
            return @params;
        }


        //public Result InsertRecord()
        //{
        //    ArrayList Params = new ArrayList();
        //    SqlConnection con = ACDO.GetConnection();
        //    try
        //    {

        //        Params.Add(new SqlParameter("@Exceptional_Item_ID", Approval_Limit_From));
        //        Params.Add(new SqlParameter("@Minimum_Grade_ID", Approval_Limit_To));
        //        Params.Add(new SqlParameter("@Approver1_F_Level", Frequency_Requests_Day));
        //        Params.Add(new SqlParameter("@Approver2_Designation", Priority));
        //        Params.Add(new SqlParameter("@PreparedBy", PreparedBy));
        //        Params.Add(new SqlParameter("@PreparedDate", PreparedDate));
        //        con.Open();
        //        SqlTransaction trans = con.BeginTransaction();
        //        Result rst = ACDO.InsertRecord(Params, trans);
        //        if ((bool)rst.IsSuccessful)
        //        {

        //            trans.Commit();
        //            con.Close();
        //            return rst;
        //        }
        //        else
        //        {
        //            trans.Rollback();
        //            con.Close();
        //            return rst;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Result rst = new Result();
        //        rst.IsSuccessful = false;
        //        rst.Message = ex.Message;
        //        con.Close();
        //        return rst;
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }
        //}
        //this function Update the values in database
        public Result UpdateRecord()
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();

            try
            {
                //Params.Add(new SqlParameter("@Deviation_Approval_ID", Deviation_Approval_ID));
                //Params.Add(new SqlParameter("@Exceptional_Item_ID", Exceptional_Item_ID));
                //Params.Add(new SqlParameter("@Minimum_Grade_ID", Minimum_Grade_Abbr));
                //Params.Add(new SqlParameter("@Approver1_F_Level", Approver1_F_Level));
                //Params.Add(new SqlParameter("@Approver2_Designation", Approver2_Designation));
                //Params.Add(new SqlParameter("@ModifyBy", ModifyBy));
                //Params.Add(new SqlParameter("@ModifyDate", ModifyDate));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = ACDO.Update(Params, trans);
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

        public Result GetMasterData()
        {
            return ACDO.GetMasterData();
        }
        #endregion
    }
}
