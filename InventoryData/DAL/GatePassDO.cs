using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.DAL
{
    public class GatePassDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public GatePassDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartUpData(string UserId, string OperationMode)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserId;
                objCommand.Parameters.Add("@OperationMode", SqlDbType.VarChar).Value = OperationMode;
                rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result UpdateClosedReturnableGatePass(long Gatepass_ID, string Is_Closed_By, string Approval1, DateTime? Approval1Date, string Approval2, DateTime? Approval2Date, string Approval3, DateTime? Approval3Date, string Approval4, DateTime? Approval4Date, string Approval5, DateTime? Approval5Date, string Approval6, DateTime? Approval6Date, string Approval7, DateTime? Approval7Date, string Approval8, DateTime? Approval8Date, string Approval9, DateTime? Approval9Date, string Approval10, DateTime? Approval10Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@Closed_By_ID", SqlDbType.VarChar).Value = Is_Closed_By;

                objCommand.Parameters.Add("@Approval1", SqlDbType.VarChar).Value = Approval1;
                objCommand.Parameters.Add("@Approval1Date", SqlDbType.DateTime).Value = Approval1Date;
                objCommand.Parameters.Add("@Approval2", SqlDbType.VarChar).Value = Approval2;
                objCommand.Parameters.Add("@Approval2Date", SqlDbType.DateTime).Value = Approval2Date;
                objCommand.Parameters.Add("@Approval3", SqlDbType.VarChar).Value = Approval3;
                objCommand.Parameters.Add("@Approval3Date", SqlDbType.DateTime).Value = Approval3Date;
                objCommand.Parameters.Add("@Approval4", SqlDbType.VarChar).Value = Approval4;
                objCommand.Parameters.Add("@Approval4Date", SqlDbType.DateTime).Value = Approval4Date;
                objCommand.Parameters.Add("@Approval5", SqlDbType.VarChar).Value = Approval5;
                objCommand.Parameters.Add("@Approval5Date", SqlDbType.DateTime).Value = Approval5Date;
                objCommand.Parameters.Add("@Approval6", SqlDbType.VarChar).Value = Approval6;
                objCommand.Parameters.Add("@Approval6Date", SqlDbType.DateTime).Value = Approval6Date;
                objCommand.Parameters.Add("@Approval7", SqlDbType.VarChar).Value = Approval7;
                objCommand.Parameters.Add("@Approval7Date", SqlDbType.DateTime).Value = Approval7Date;
                objCommand.Parameters.Add("@Approval8", SqlDbType.VarChar).Value = Approval8;
                objCommand.Parameters.Add("@Approval8Date", SqlDbType.DateTime).Value = Approval8Date;
                objCommand.Parameters.Add("@Approval9", SqlDbType.VarChar).Value = Approval9;
                objCommand.Parameters.Add("@Approval9Date", SqlDbType.DateTime).Value = Approval9Date;
                objCommand.Parameters.Add("@Approval10", SqlDbType.VarChar).Value = Approval10;
                objCommand.Parameters.Add("@Approval10Date", SqlDbType.DateTime).Value = Approval10Date;

                rst = objDataBase.FillDataSet("SP_UPDATE_GATE_PASS_IS_CLOSED_RETURNABLE", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result UpdateClosedGatePass(long Gatepass_ID, string Is_Closed_By, DateTime ExpectedReturndate, DateTime ActualReturnDate, DataTable dtonClose, int RoutingReason, string TotalAmount)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@Closed_By_ID", SqlDbType.VarChar).Value = Is_Closed_By;
                objCommand.Parameters.Add("@ExpectedReturndate", SqlDbType.DateTime).Value = ExpectedReturndate;
                objCommand.Parameters.Add("@ActualReturnDate", SqlDbType.DateTime).Value = ActualReturnDate;
                objCommand.Parameters.Add("@ReasonId", SqlDbType.Int).Value = RoutingReason;
                objCommand.Parameters.Add("@Gatepass_Item_Detail", SqlDbType.Structured).Value = dtonClose;
                objCommand.Parameters.Add("@TotalAmount", SqlDbType.VarChar).Value = TotalAmount;
                rst = objDataBase.FillDataSet("SP_UPDATE_GATE_PASS_IS_CLOSED", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result CloseManualGatePass(long Gatepass_ID, string Is_Closed_By, string Comments)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@Closed_By_ID", SqlDbType.VarChar).Value = Is_Closed_By;
                objCommand.Parameters.Add("@Comments", SqlDbType.NVarChar).Value = Comments;
                rst = objDataBase.FillDataSet("SP_MANUAL_GATE_PASS_IS_CLOSED", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGatePassSourceDetailData(string Issue_Type, string ID, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@Issue_ID", SqlDbType.VarChar).Value = ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_SOURCE_DETAIL_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetItemByGPClone(int PropertyId, int DepartmentId, string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_PropertyId", SqlDbType.Int).Value = PropertyId;
                objCommand.Parameters.Add("@p_DepartmentId", SqlDbType.Int).Value = DepartmentId;
                objCommand.Parameters.Add("@p_UserId", SqlDbType.NVarChar).Value = UserId;
                rst = objDataBase.FillDataSet("SP_GET_ITEM_BY_PRCLONE_GATEPASS", objCommand);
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

        public Result PRCloneByGPID(int GPID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@GPID", SqlDbType.Int).Value = GPID;
                rst = objDataBase.FillDataSet("SP_GET_PRCLONE_GATEPASS_BY_ITEM", objCommand);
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

        public Result GetSearchItemGPClone(int PropertyId, string GPTItemName, string ItemId, string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_User_ID", SqlDbType.NVarChar).Value = UserId;
                objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = PropertyId;
                objCommand.Parameters.Add("@p_Item_Name", SqlDbType.NVarChar).Value = GPTItemName;
                objCommand.Parameters.Add("@p_Item_ID", SqlDbType.NVarChar).Value = ItemId;
                rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_GATEPASS_CLONE_BY_ITEM", objCommand);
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

        public Result GetGatePassListData(int StartRow_Index, int Page_Size, int Form_ID, string Transaction_ID, string Status, string From_Date, string To_Date, string User_ID, string Return_Type, string Issue_Type, string Issue_To, string Item_ID, string PreparedBy_ID, int CheckInCheckOut)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = StartRow_Index;
                objCommand.Parameters.Add("@Page_Size", SqlDbType.Int).Value = Page_Size;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID;
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status;
                objCommand.Parameters.Add("@To_Date", SqlDbType.DateTime).Value = To_Date;
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = User_ID;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.VarChar).Value = Return_Type;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = Issue_To;
                objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID;
                objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedBy_ID;
                objCommand.Parameters.Add("@CheckInCheckOut", SqlDbType.Int).Value = CheckInCheckOut;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_LIST_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result MarkApprovals(long transactionID, string requiredType, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason, string Approval1, DateTime? Approval1Date, string Approval2, DateTime? Approval2Date, string Approval3, DateTime? Approval3Date, string Approval4, DateTime? Approval4Date, string Approval5, DateTime? Approval5Date, string Approval6, DateTime? Approval6Date, string Approval7, DateTime? Approval7Date, string Approval8, DateTime? Approval8Date, string Approval9, DateTime? Approval9Date, string Approval10, DateTime? Approval10Date, bool IsLastApproval, string ApprovarList, bool IsItemCheckOut, string ItemOutValue)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID;
                objCommand.Parameters.Add("@Approval1", SqlDbType.VarChar).Value = Approval1;
                objCommand.Parameters.Add("@Approval1Date", SqlDbType.DateTime).Value = Approval1Date;
                objCommand.Parameters.Add("@Approval2", SqlDbType.VarChar).Value = Approval2;
                objCommand.Parameters.Add("@Approval2Date", SqlDbType.DateTime).Value = Approval2Date;
                objCommand.Parameters.Add("@Approval3", SqlDbType.VarChar).Value = Approval3;
                objCommand.Parameters.Add("@Approval3Date", SqlDbType.DateTime).Value = Approval3Date;
                objCommand.Parameters.Add("@Approval4", SqlDbType.VarChar).Value = Approval4;
                objCommand.Parameters.Add("@Approval4Date", SqlDbType.DateTime).Value = Approval4Date;
                objCommand.Parameters.Add("@Approval5", SqlDbType.VarChar).Value = Approval5;
                objCommand.Parameters.Add("@Approval5Date", SqlDbType.DateTime).Value = Approval5Date;
                objCommand.Parameters.Add("@Approval6", SqlDbType.VarChar).Value = Approval6;
                objCommand.Parameters.Add("@Approval6Date", SqlDbType.DateTime).Value = Approval6Date;
                objCommand.Parameters.Add("@Approval7", SqlDbType.VarChar).Value = Approval7;
                objCommand.Parameters.Add("@Approval7Date", SqlDbType.DateTime).Value = Approval7Date;
                objCommand.Parameters.Add("@Approval8", SqlDbType.VarChar).Value = Approval8;
                objCommand.Parameters.Add("@Approval8Date", SqlDbType.DateTime).Value = Approval8Date;
                objCommand.Parameters.Add("@Approval9", SqlDbType.VarChar).Value = Approval9;
                objCommand.Parameters.Add("@Approval9Date", SqlDbType.DateTime).Value = Approval9Date;
                objCommand.Parameters.Add("@Approval10", SqlDbType.VarChar).Value = Approval10;
                objCommand.Parameters.Add("@Approval10Date", SqlDbType.DateTime).Value = Approval10Date;
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Last_Approval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsItemCheckOut", SqlDbType.Bit).Value = IsItemCheckOut;
                objCommand.Parameters.Add("@ItemOutValue", SqlDbType.VarChar).Value = ItemOutValue;
                rst = objDataBase.ExecuteNonQuery("SP_GATE_PASS_UPDATE_MARK_APPROVALS_DATA", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    if (!string.IsNullOrEmpty(ApprovarList) && !IsLastApproval)
                    {
                        var listApp = ApprovarList.Split(',').ToList();
                        if (listApp.Count > 0)
                        {
                            Result rst1;
                            foreach (var item in listApp)
                            {
                                rst1 = InsertRecord(userID.ToString(), transactionID.ToString(), FormID, Activity_Type_ID, Convert.ToInt32(item), sentComments, requiredType, RoutingReason);
                            }
                            return rst;
                        }
                    }
                    else
                    {
                        //if (IsLastApproval)
                        //{
                        //    Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.LastApproved;
                        //    RoutingReason = (int)AMR_ROUTING_REASONS.Created;
                        //}
                        Result rst1;
                        rst1 = InsertRecord(userID.ToString(), transactionID.ToString(), FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason);
                        if (!Convert.ToBoolean(rst1.IsSuccessful))
                        {
                            return rst;
                        }
                    }
                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertMasterRecord(long Property_ID, DateTime GatePassDate, long Department_ID, bool IsReturnable, long requiredForID, string requiredType, long makeID, long Reason_ID, int Company_ID, DataTable SourceDetail, DataTable ItemDetail, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason, DateTime? ExpectedReturndate, DateTime? ActualReturnDate, string Gatepass_Instructions, string ApprovarList, DataTable AttachmentDetailTable, string TotalAmount, string RequestForDepartmentId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = Department_ID;
                objCommand.Parameters.Add("@Gatepass_Date", SqlDbType.DateTime).Value = GatePassDate;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.Bit).Value = IsReturnable;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = requiredType;
                objCommand.Parameters.Add("@Issue_To_ID", SqlDbType.VarChar).Value = requiredForID;
                objCommand.Parameters.Add("@Company_ID", SqlDbType.BigInt).Value = Company_ID;
                objCommand.Parameters.Add("@Reason_ID", SqlDbType.BigInt).Value = Reason_ID;
                objCommand.Parameters.Add("@Created_ID", SqlDbType.BigInt).Value = makeID;

                objCommand.Parameters.Add("@ActualReturnDate", SqlDbType.DateTime).Value = ActualReturnDate;
                objCommand.Parameters.Add("@ExpectedReturndate", SqlDbType.DateTime).Value = ExpectedReturndate;
                objCommand.Parameters.Add("@Gatepass_Instructions", SqlDbType.NVarChar).Value = Gatepass_Instructions;

                objCommand.Parameters.Add("@TotalAmount", SqlDbType.NVarChar).Value = TotalAmount;

                objCommand.Parameters.Add("@RequestForDepartmentId", SqlDbType.NVarChar).Value = RequestForDepartmentId;

                objCommand.Parameters.Add("@Gatepass_Source_Detail", SqlDbType.Structured).Value = SourceDetail;
                objCommand.Parameters.Add("@Gatepass_Item_Detail", SqlDbType.Structured).Value = ItemDetail;

                objCommand.Parameters.Add("@AttachmentDetail", SqlDbType.Structured).Value = AttachmentDetailTable;

                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_MASTER_INSERT", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    if (!string.IsNullOrEmpty(ApprovarList))
                    {
                        var listApp = ApprovarList.Split(',').ToList();
                        if (listApp.Count > 0)
                        {
                            Result rst1;
                            foreach (var item in listApp)
                            {
                                rst1 = InsertRecord(userID.ToString(), rst.Identity.ToString(), FormID, Activity_Type_ID, Convert.ToInt32(item), sentComments, requiredType, RoutingReason);
                            }
                            return rst;
                        }
                    }
                    else
                    {
                        Result rst1;
                        rst1 = InsertRecord(userID.ToString(), rst.Identity.ToString(), FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason);
                        if (!Convert.ToBoolean(rst1.IsSuccessful))
                        {
                            return rst;
                        }
                    }
                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result UpdateGPMasterRecord(long Gatepass_ID, bool IsReturnable, long requiredForID, string requiredType, long modifiedID, long Reason_ID, DataTable SourceDetail, DataTable ItemDetail, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason, DateTime? ExpectedReturndate, DateTime? ActualReturnDate, string Gatepass_Instructions, string ApprovarList, bool isHODUpdate, DataTable AttachmentDetailTable, bool IsItemCheckedOut, string TotalAmount, string RequestForDepartmentId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.Bit).Value = IsReturnable;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = requiredType;
                objCommand.Parameters.Add("@Issue_To_ID", SqlDbType.VarChar).Value = requiredForID;
                objCommand.Parameters.Add("@Reason_ID", SqlDbType.BigInt).Value = Reason_ID;
                objCommand.Parameters.Add("@Modified_BY_ID", SqlDbType.BigInt).Value = modifiedID;

                objCommand.Parameters.Add("@ActualReturnDate", SqlDbType.DateTime).Value = ActualReturnDate;
                objCommand.Parameters.Add("@ExpectedReturndate", SqlDbType.DateTime).Value = ExpectedReturndate;
                objCommand.Parameters.Add("@Gatepass_Instructions", SqlDbType.NVarChar).Value = Gatepass_Instructions;
                objCommand.Parameters.Add("@isHODUpdate", SqlDbType.Bit).Value = isHODUpdate;
                objCommand.Parameters.Add("@IsItemCheckedOut", SqlDbType.Bit).Value = IsItemCheckedOut;

                objCommand.Parameters.Add("@TotalAmount", SqlDbType.NVarChar).Value = TotalAmount;
                objCommand.Parameters.Add("@RequestForDepartmentId", SqlDbType.NVarChar).Value = RequestForDepartmentId;

                objCommand.Parameters.Add("@Gatepass_Source_Detail", SqlDbType.Structured).Value = SourceDetail;
                objCommand.Parameters.Add("@Gatepass_Item_Detail", SqlDbType.Structured).Value = ItemDetail;

                objCommand.Parameters.Add("@AttachmentDetail", SqlDbType.Structured).Value = AttachmentDetailTable;

                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_MASTER_UPDATE", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result UpdateGPMasterRecordOnReturnable(long Gatepass_ID, long modifiedByID, DataTable ItemDetail, DateTime? ActualReturnDate, string ReasonId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@ActualReturnDate", SqlDbType.DateTime).Value = ActualReturnDate;
                objCommand.Parameters.Add("@Modified_BY_ID", SqlDbType.BigInt).Value = modifiedByID;
                objCommand.Parameters.Add("@Gatepass_Item_Detail", SqlDbType.Structured).Value = ItemDetail;
                objCommand.Parameters.Add("@ReasonId", SqlDbType.NVarChar).Value = ReasonId;
                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_MASTER_UPDATE_RETURNABLE", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetItemDetailData(string Transaction_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_IDs", SqlDbType.VarChar).Value = Transaction_ID;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_ITEM_DETAIL_SOURCE_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetTransactionIDWebMethod(string OriginType, string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType;
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_LIST_FILTERS_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetOriginType(string OriginType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Origin_Type", SqlDbType.VarChar).Value = OriginType;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_ORIGIN_TYPE_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGatePassRequestData(long Gatepass_ID, int UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = UserId;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_GET_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetHistoryGatePassData(long Gatepass_ID, int UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = Gatepass_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = UserId;
                rst = objDataBase.FillDataSet("SP_HISTORY_GATE_PASS_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetItemAllData(string Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Convert.ToInt32(Property_ID);
                rst = objDataBase.FillDataSet("SP_ITEM_DETAIL_DATA_GATE_PASS", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetDepartmentAllData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_DETAIL_DATA_GATE_PASS", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGatePassReport(int GatePass_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@GatePass_ID", SqlDbType.Int).Value = GatePass_ID;
                rst = objDataBase.FillDataSet("SP_GET_GATEPASS_MASTER_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetApprovalSequence(int Form_ID, int Branch_ID, int Approval_Sequence, string GatePassID, bool Is_Returnable, string Issue_Type, string userId = "")
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@GatePassID", SqlDbType.VarChar).Value = GatePassID;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.Bit).Value = Is_Returnable;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.Char).Value = Issue_Type;
                objCommand.Parameters.Add("@EmployeeID", SqlDbType.NVarChar).Value = userId;
                rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_GATEPASS_APPROVAL", objCommand);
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

        public Result GetLastApprovalSequence(int Approval_Sequence, string GatePassID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@GatePassID", SqlDbType.VarChar).Value = GatePassID;
                rst = objDataBase.FillDataSet("SP_GET_LAST_SEQUENCE_FOR_GATEPASS_APPROVAL", objCommand);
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

        public Result GetSupervisor(string Emp_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.NVarChar).Value = Emp_ID;
                rst = objDataBase.FillDataSet("SP_AMR_INITIAL_ROUTING_TO_SUPERVISOR", objCommand);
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

        public Result GetIRTransactionID(int AMRID, string Prefix)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@AMRID");
                param.Add("@Prefix");
                paramValues.Add(AMRID);
                paramValues.Add(Prefix);
                rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result UpdateMasterRecord(string MRRID, long branchID, DateTime materialRequiredDate, long requestDepartmentID, long requiredForID, string requiredType, string editID, long storeID, DataTable itemDetails, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@MRRID", SqlDbType.BigInt).Value = MRRID;
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = branchID;
                objCommand.Parameters.Add("@Material_Required_Date", SqlDbType.DateTime).Value = materialRequiredDate;
                objCommand.Parameters.Add("@Request_By_Department", SqlDbType.BigInt).Value = requestDepartmentID;
                objCommand.Parameters.Add("@Required_For_ID", SqlDbType.BigInt).Value = requiredForID;
                objCommand.Parameters.Add("@Required_For_Type", SqlDbType.VarChar).Value = requiredType;
                objCommand.Parameters.Add("@Edit_ID", SqlDbType.VarChar).Value = editID;
                objCommand.Parameters.Add("@Store_ID", SqlDbType.BigInt).Value = storeID;
                if (itemDetails.Columns.Contains("SNO"))
                {
                    itemDetails.Columns.Remove("SNO");
                }

                itemDetails.Columns.Remove("Measurement_Type");
                itemDetails.Columns.Remove("Item_Name");
                itemDetails.AcceptChanges();
                objCommand.Parameters.Add("@ItemDetails", SqlDbType.Structured).Value = itemDetails;
                rst = objDataBase.ExecuteScalar("SP_ISSUE_REQUEST_UPDATE_MASTER_DATA", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    Result rst1;
                    rst1 = InsertRecord(userID, MRRID, FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason);
                    if (!Convert.ToBoolean(rst1.IsSuccessful))
                    {
                        return rst;
                    }

                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertRecord(string userID, string transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason)
        {
            Result rst = new Result();
            // Warning!!! Optional parameters not supported
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID;
                objCommand.Parameters.Add("@Activity_Type_ID", SqlDbType.Int).Value = activityType;
                objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = sentTo;
                objCommand.Parameters.Add("@Sent_Comments", SqlDbType.Text).Value = sentComments;
                objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = DateTime.Now;
                objCommand.Parameters.Add("@Send_Date", SqlDbType.DateTime).Value = DateTime.Now;
                objCommand.Parameters.Add("@RoutingReason", SqlDbType.Int).Value = RoutingReason;
                objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = sentToType;
                rst = objDataBase.ExecuteScalar("SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, true);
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

        public Result UpdateStatusForCancel(long GatePass_ID, string User_To)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_Id", SqlDbType.VarChar).Value = User_To;
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = GatePass_ID;
                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_UPDATE_STATUS_CANCEL", objCommand, true);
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

        public Result DualApprovalCheck(string GatePass_ID, int Approval_Sequence, int Branch_Id, int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = GatePass_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.BigInt).Value = Approval_Sequence;
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = Branch_Id;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = Employee_ID;
                //rst = objDataBase.FillDataSet("SP_DUAL_APPROVAL_CHECK", objCommand);
                rst = objDataBase.FillDataSet("SP_DUAL_APPROVAL_CHECK_GP", objCommand);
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

        public Result GetLastApproval(long GatePass_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = GatePass_ID;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_GET_LAST_APPROVAL", objCommand);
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

        public Result SentBackToInitiator(long MRRID, string User_To, string sentTo, string sentComments, string sentType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_MRRequisitionID", SqlDbType.BigInt).Value = MRRID;
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_To;
                objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = sentTo;
                objCommand.Parameters.Add("@Sent_Comments", SqlDbType.NVarChar).Value = sentComments;
                objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.NVarChar).Value = sentType;
                rst = objDataBase.ExecuteScalar("SP_SEND_BACK_TO_INITIATOR", objCommand, true);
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

        #endregion

        #region Gate Pass Report

        public Result GetStartUpDataGatePassReport(string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserId;
                rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetPropertySuppliersGatePassReport(string Required_Type, string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Required_Type", SqlDbType.VarChar).Value = Required_Type;
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_REPORT_PROPERTY_SUPPLIERS_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGatePassAutoBind(string Required_Type, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Required_Type", SqlDbType.VarChar).Value = Required_Type;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_REPORT_PROPERTY_SUPPLIERS_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGatePassReportData(int Form_ID, int Property_ID, string GatePassID, string Department_ID, string Issue_Type, string Issue_To, string Item_ID, string From_Date, string To_Date, int Start_Row_Index, int ShowArticles, string Closed, string Reason_ID, string Status, string Returnable, string PendingAction, string LastApproved, string ExpectedReturnDate, string ExpectedReturnToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = GatePassID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.Int).Value = Department_ID;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = Issue_To;
                objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = From_Date;
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = To_Date;
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = Start_Row_Index;
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowArticles;
                objCommand.Parameters.Add("@Closed", SqlDbType.VarChar).Value = Closed;
                objCommand.Parameters.Add("@Reason", SqlDbType.VarChar).Value = Reason_ID;
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.VarChar).Value = Returnable;
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@LastApproved", SqlDbType.NVarChar).Value = (LastApproved == "" ? "-1" : LastApproved);
                objCommand.Parameters.Add("@ExpectedReturnDate", SqlDbType.VarChar).Value = ExpectedReturnDate;
                objCommand.Parameters.Add("@ExpectedReturnToDate", SqlDbType.VarChar).Value = ExpectedReturnToDate;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_GATE_PASS_LIST", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }


        public Result GetGatePassReportDataExcel(int Form_ID, int Property_ID, string GatePassID, string Department_ID, string Issue_Type, string Issue_To, string Item_ID, string From_Date, string To_Date, int ShowArticles, string Closed, string Reason_ID, string Status, string Returnable, string PendingAction, string LastApproved, string ExpectedReturnDate, string ExpectedReturnToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = GatePassID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.Int).Value = Department_ID;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = Issue_To;
                objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.DateTime).Value = From_Date;
                objCommand.Parameters.Add("@To_Date", SqlDbType.DateTime).Value = To_Date;
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Bit).Value = ShowArticles;
                objCommand.Parameters.Add("@Closed", SqlDbType.VarChar).Value = Closed;
                objCommand.Parameters.Add("@Reason", SqlDbType.VarChar).Value = Reason_ID;
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.VarChar).Value = Returnable;
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@LastApproved", SqlDbType.NVarChar).Value = (LastApproved == "" ? "-1" : LastApproved);
                objCommand.Parameters.Add("@ExpectedReturnDate", SqlDbType.VarChar).Value = ExpectedReturnDate;
                objCommand.Parameters.Add("@ExpectedReturnToDate", SqlDbType.VarChar).Value = ExpectedReturnToDate;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_GATE_PASS_LIST_EXCEL", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGPReasonMasterData(int Property_ID, string Issue_Type, string Gatepass_Reason = "", int Active = -1)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.NVarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@Gatepass_Reason", SqlDbType.NVarChar).Value = Gatepass_Reason;
                objCommand.Parameters.Add("@isActive", SqlDbType.Int).Value = Active;
                rst = objDataBase.FillDataSet("SP_GET_GP_REASON_MASTER_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUserData(string userId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = userId;
                rst = objDataBase.FillDataSet("SP_Get_EmployeeID_By_UserID", objCommand);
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

        #region Setup Gatepass Articles

        public Result GetSetupStartUpData(string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserId;
                rst = objDataBase.FillDataSet("SP_GET_GATEPASS_ARTICLE_SETUP_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetALLListData(int PropertyId, string ItemName, [System.Runtime.InteropServices.Optional] int MajorGroupId, [System.Runtime.InteropServices.Optional] int ItemGroupId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@ItemName", SqlDbType.NVarChar).Value = ItemName;
                objCommand.Parameters.Add("@MajorGroupId", SqlDbType.Int).Value = MajorGroupId;
                objCommand.Parameters.Add("@ItemGroupId", SqlDbType.Int).Value = ItemGroupId;
                objCommand.Parameters.Add("@PropertyId", SqlDbType.Int).Value = PropertyId;
                rst = objDataBase.FillDataSet("SP_GET_GATEPASS_ARTICLE_SETUP_GRIDVIEW_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetItemGroupData(int MajorGroupId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@MajorGroupId", SqlDbType.Int).Value = MajorGroupId;
                rst = objDataBase.FillDataSet("SP_GET_ITEMGROUPBY_MAJORGROUPID", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetItemsData(int ItemGroupId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@ItemGroupId", SqlDbType.Int).Value = ItemGroupId;
                rst = objDataBase.FillDataSet("SP_GET_ITEMS_BY_ITEMGROUPID", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertArticleRecord(int PropertyId, int MajorGroupId, int ItemGroupId, string RootArticleId, string SubArticleName, string SubUOM, string UnitPrice, int CreatedBy, bool Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PropertyId", SqlDbType.BigInt).Value = PropertyId;
                objCommand.Parameters.Add("@MajorGroupId", SqlDbType.Int).Value = MajorGroupId;
                objCommand.Parameters.Add("@ItemGroupId", SqlDbType.Int).Value = ItemGroupId;
                objCommand.Parameters.Add("@RootArticleId", SqlDbType.NVarChar).Value = RootArticleId;
                objCommand.Parameters.Add("@SubArticleName", SqlDbType.NVarChar).Value = SubArticleName;
                objCommand.Parameters.Add("@SubUOM", SqlDbType.NVarChar).Value = SubUOM;
                objCommand.Parameters.Add("@UnitPrice", SqlDbType.NVarChar).Value = UnitPrice;
                objCommand.Parameters.Add("@CreatedBy", SqlDbType.BigInt).Value = CreatedBy;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;

                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_ARTICLE_INSERT", objCommand, false);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateArticleRecord(string SubArticleId, int PropertyId, int MajorGroupId, int ItemGroupId, string RootArticleId, string SubArticleName, string SubUOM, string UnitPrice, int ModifiedBy, bool Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@SubArticleId", SqlDbType.NVarChar).Value = SubArticleId;
                objCommand.Parameters.Add("@PropertyId", SqlDbType.BigInt).Value = PropertyId;
                objCommand.Parameters.Add("@MajorGroupId", SqlDbType.Int).Value = MajorGroupId;
                objCommand.Parameters.Add("@ItemGroupId", SqlDbType.Int).Value = ItemGroupId;
                objCommand.Parameters.Add("@RootArticleId", SqlDbType.NVarChar).Value = RootArticleId;
                objCommand.Parameters.Add("@SubArticleName", SqlDbType.NVarChar).Value = SubArticleName;
                objCommand.Parameters.Add("@SubUOM", SqlDbType.NVarChar).Value = SubUOM;
                objCommand.Parameters.Add("@UnitPrice", SqlDbType.NVarChar).Value = UnitPrice;
                objCommand.Parameters.Add("@ModifiedBy", SqlDbType.BigInt).Value = ModifiedBy;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;

                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_ARTICLE_UPDATE", objCommand, false);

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

        #region Gate Pass Child Report

        public Result GetChildGPReport(string TransactionId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@TransactionId", SqlDbType.NVarChar).Value = TransactionId;
                rst = objDataBase.FillDataSet("SP_GATEPASS_VERSIONING_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetChildGPReportExcel(string TransactionId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@TransactionId", SqlDbType.NVarChar).Value = TransactionId;
                rst = objDataBase.FillDataSet("SP_GATEPASS_VERSIONING_DATA_REPORT", objCommand);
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
