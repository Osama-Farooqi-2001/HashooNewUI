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
    public class SetupDeviationApprovalTreatmentBO
    {
        SetupDeviationApprovalTreatmentDO ACDO = new SetupDeviationApprovalTreatmentDO(Connections.INVENTORY);

        #region Declaration
        //Declare Private variable's
        private long _Deviation_Approval_ID;
        private string _Exceptional_Item_ID;
        private string _Minimum_Grade_Abbr;
        private string _Approver1_F_Level;
        private String _Approver2_Designation;
        private long _PreparedBy;
        private DateTime _PreparedDate;
        private long _ModifyBy;
        private DateTime _ModifyDate;


        #endregion

        #region Properties
        //Make property to set/get the value in Private variable's
        public long Deviation_Approval_ID
        {
            get { return _Deviation_Approval_ID; }
            set { _Deviation_Approval_ID = value; }
        }

        public string Exceptional_Item_ID
        {
            get { return _Exceptional_Item_ID; }
            set { _Exceptional_Item_ID = value; }
        }

        public string Minimum_Grade_Abbr
        {
            get { return _Minimum_Grade_Abbr; }
            set { _Minimum_Grade_Abbr = value; }
        }

        public string Approver1_F_Level
        {
            get { return _Approver1_F_Level; }
            set { _Approver1_F_Level = value; }
        }


        public String Approver2_Designation
        {
            get { return _Approver2_Designation; }
            set { _Approver2_Designation = value; }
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
        //this function get all page start up data  like fill drops and etc
        public Result GetStartUpData()
        {
            return ACDO.GetStartUpData();
        }
        //this function insert the values in database
        public Result InsertRecord()
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {

                Params.Add(new SqlParameter("@Exceptional_Item_ID", Exceptional_Item_ID));
                Params.Add(new SqlParameter("@Minimum_Grade_ID", Minimum_Grade_Abbr));
                Params.Add(new SqlParameter("@Approver1_F_Level", Approver1_F_Level));
                Params.Add(new SqlParameter("@Approver2_Designation", Approver2_Designation));
                Params.Add(new SqlParameter("@PreparedBy", PreparedBy));
                Params.Add(new SqlParameter("@PreparedDate", PreparedDate));
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = ACDO.InsertRecord(Params, trans);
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
        //this function Update the values in database
        public Result UpdateRecord()
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();

            try
            {
                Params.Add(new SqlParameter("@Deviation_Approval_ID", Deviation_Approval_ID));
                Params.Add(new SqlParameter("@Exceptional_Item_ID", Exceptional_Item_ID));
                Params.Add(new SqlParameter("@Minimum_Grade_ID", Minimum_Grade_Abbr));
                Params.Add(new SqlParameter("@Approver1_F_Level", Approver1_F_Level));
                Params.Add(new SqlParameter("@Approver2_Designation", Approver2_Designation));
                Params.Add(new SqlParameter("@ModifyBy", ModifyBy));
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
