using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace InventoryData.BLL
{
    public class SetupNonBudgetedApprovalBO
    {
        SetupNonBudgetedApprovalDO ACDO = new SetupNonBudgetedApprovalDO(Connections.INVENTORY);

        #region Declaration
        //Declare Private variable's
        private long _ID;
        private decimal _Approval_Limit_From;
        private decimal _Approval_Limit_To;
        private long _Frequency_Requests_Day;
        private char _Priority;
        private long _PreparedBy;
        private DateTime _PreparedDate;
        private long _ModifyBy;
        private DateTime _ModifyDate;
        #endregion

        #region Properties
        //Make property to set/get the value in Private variable's

        public long ID
        {
            get { return _ID; }
            set { _ID = value; }
        }
        private string _Approving_Authorities;

        public string Approving_Authorities
        {
            get { return _Approving_Authorities; }
            set { _Approving_Authorities = value; }
        }

        public decimal Approval_Limit_From
        {
            get { return _Approval_Limit_From; }
            set { _Approval_Limit_From = value; }
        }

        public decimal Approval_Limit_To
        {
            get { return _Approval_Limit_To; }
            set { _Approval_Limit_To = value; }
        }

        public long Frequency_Requests_Day
        {
            get { return _Frequency_Requests_Day; }
            set { _Frequency_Requests_Day = value; }
        }

        public char Priority
        {
            get { return _Priority; }
            set { _Priority = value; }
        }

        public long PreparedBy
        {
            get { return _PreparedBy; }
            set { _PreparedBy = value; }
        }

        public DateTime PreparedDate
        {
            get { return _PreparedDate; }
            set { _PreparedDate = value; }
        }

        public long ModifyBy
        {
            get { return _ModifyBy; }
            set { _ModifyBy = value; }
        }
        public DateTime ModifyDate
        {
            get { return _ModifyDate; }
            set { _ModifyDate = value; }
        }

        #endregion

        #region Methods
        public Result GetStartUpData()
        {
            return ACDO.GetStartUpData();
        }
        public Result GetALLListData(string Approving_Authorities)
        {
            return ACDO.GetALLListData(Approving_Authorities);
        }
        public Result GetNonBudgetedGetData(long NonBudgetedID) 
        {
            return ACDO.GetNonBudgetedGetData(NonBudgetedID);
        }

        public Result InsertRecord(DataTable dtAMRItemDetail)
        {

            ArrayList @params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                @params.Add(new SqlParameter("@Approving_Authorities", Approving_Authorities));
                @params.Add(new SqlParameter("@Approval_Limit_From", Approval_Limit_From));
                @params.Add(new SqlParameter("@Approval_Limit_To", Approval_Limit_To));
                @params.Add(new SqlParameter("@Frequency_Requests_Day", Frequency_Requests_Day));
                @params.Add(new SqlParameter("@Priority", Priority));
                @params.Add(new SqlParameter("@PreparedBy", PreparedBy));
                @params.Add(new SqlParameter("@PreparedDate", PreparedDate));
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = ACDO.InsertMasterRecord(@params, trans);

                if ((bool)rst.IsSuccessful)
                {
                    Result rst2 = default(Result);
                    ArrayList detailParams = null;
                    DataRow dr = null;
                    foreach (DataRow dr_loopVariable in dtAMRItemDetail.Rows)
                    {
                        dr = dr_loopVariable;
                        //'If Not dr(1) Is System.DBNull.Value Then
                        detailParams = this.GetDetailParams(Convert.ToInt64(rst.Identity), dr);
                        rst2 = ACDO.InsertDetailRecord(detailParams, trans);

                        if (!(bool)rst2.IsSuccessful)
                        {
                            trans.Rollback();
                            con.Close();
                            return rst2;
                        }
                    }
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

        public Result UpdateRecord(DataTable dtAMRItemDetail)
        {
            ArrayList @params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                @params.Add(new SqlParameter("@Non_budgeted_ID",ID));
                @params.Add(new SqlParameter("@Approving_Authorities", Approving_Authorities));
                @params.Add(new SqlParameter("@Approval_Limit_From", Approval_Limit_From));
                @params.Add(new SqlParameter("@Approval_Limit_To", Approval_Limit_To));
                @params.Add(new SqlParameter("@Frequency_Requests_Day", Frequency_Requests_Day));
                @params.Add(new SqlParameter("@Priority", Priority));
                @params.Add(new SqlParameter("@Modified_By", ModifyBy));
                @params.Add(new SqlParameter("@ModifiedDate", ModifyDate));
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = ACDO.updateMasterRecord(@params, trans);
                if ((bool)rst.IsSuccessful)
                {
                    Result rst2 = default(Result);
                    ArrayList detailParams = null;
                    DataRow dr = null;
                    rst2 = ACDO.deleteDetailRecord(this.ID, trans);
                    if (!(bool)rst2.IsSuccessful)
                    {
                        trans.Rollback();
                        con.Close();
                        return rst2;
                    }
                    foreach (DataRow dr_loopVariable in dtAMRItemDetail.Rows)
                    {
                        dr = dr_loopVariable;
                        //'If Not dr(1) Is System.DBNull.Value Then
                        detailParams = this.GetDetailParams(Convert.ToInt64(ID), dr);
                        rst2 = ACDO.InsertDetailRecord(detailParams, trans);

                        if (!(bool)rst2.IsSuccessful)
                        {
                            trans.Rollback();
                            con.Close();
                            return rst2;
                        }
                    }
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
                Params.Add(new SqlParameter("@ModifyDate", ModifyDate));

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
