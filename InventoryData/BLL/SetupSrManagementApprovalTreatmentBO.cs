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
    public class SetupSrManagementApprovalTreatmentBO
    {
        SetupSrManagementApprovalTreatmentDO ACDO = new SetupSrManagementApprovalTreatmentDO(Connections.INVENTORY);

        #region Declaration
        //Declare Private variable's
        private long _ID; 
        private String _Order_For_Designation;
        private String _Approver_Designation;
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
        public String Order_For_Designation
        {
            get { return _Order_For_Designation; }
            set { _Order_For_Designation = value; }
        }
        public String Approver_Designation
        {
            get { return _Approver_Designation; }
            set { _Approver_Designation = value; }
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

                Params.Add(new SqlParameter("@Order_For_Designation", Order_For_Designation));
                Params.Add(new SqlParameter("@Approver_Designation", Approver_Designation));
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
                Params.Add(new SqlParameter("@ID", ID));
                Params.Add(new SqlParameter("@Order_For_Designation", Order_For_Designation));
                Params.Add(new SqlParameter("@Approver_Designation", Approver_Designation));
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
