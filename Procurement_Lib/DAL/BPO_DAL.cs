using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;


namespace Procurement_Lib.DAL
{
    class BPO_DAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public BPO_DAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetBPOPopupSearchItem(string ItemID, int Overgroup_ID, int Form_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_ItemID", SqlDbType.NVarChar).Value = ItemID;
                objCommand.Parameters.Add("@p_Overgroup_ID", SqlDbType.Int).Value = Overgroup_ID;
                objCommand.Parameters.Add("@p_Form_ID", SqlDbType.Int).Value = Form_ID;
                rst = objDataBase.FillDataSet("SP_GET_BPO_SEARCH_FILTER_BY_ITEM", objCommand);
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

        public Result UpdateStatusForCancelBPO(ArrayList @params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (object param in @params)
                {
                    objCommand.Parameters.Add(param);
                }

                objCommand.CommandTimeout = 0;
                rst = objDataBase.ExecuteScalar("SP_BPO_UPDATE_STATUSCANCEL", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result UpdateSupplierStatusForCancelBPO(ArrayList @params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (object param in @params)
                {
                    objCommand.Parameters.Add(param);
                }

                objCommand.CommandTimeout = 0;
                rst = objDataBase.ExecuteScalar("SP_BPO_UPDATE_STATUSCANCEL", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result UpdateCancelBPO(ArrayList @params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (object param in @params)
                {
                    objCommand.Parameters.Add(param);
                }

                objCommand.CommandTimeout = 0;
                rst = objDataBase.ExecuteScalar("SP_BPO_CANCEL", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result GetBPOTransactionID(int BPO_ID, string Prefix)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@AMRID");
                param.Add("@Prefix");
                paramValues.Add(BPO_ID);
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

        public Result DualApprovalCheck(string Transaction_ID, int ApprovalSequence, int Branch_ID, int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence;
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_DUAL_APPROVAL_CHECK", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertRecordSentBack(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_REMOVE_APPROVAL_AND_SENT_CREATOR_BPO", objCommand, false);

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

        public Result GetBPOSpecialPaymentTermDetailData(int BPOID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@BPO_ID");
                paramValues.Add(BPOID);
                rst = objDataBase.FillDataSet("SP_GET_BPO_SPECIAL_PAYMENT_TERMS_DETAIL", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetExistsUserInApprovalWorkflowSetup(int Employee_ID, int BPO_ID, string Prepared_By_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@p_Prepared_By_ID", SqlDbType.NVarChar).Value = Prepared_By_ID;
                objCommand.Parameters.Add("@p_BPO_ID", SqlDbType.Int).Value = BPO_ID;
                rst = objDataBase.FillDataSet("SP_GET_CHECK_BPO_USER_IN_WORK_FLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result GetEmailtable(string Send_to, string Prepared_By, string User_ID, string Type, string Transaction_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;                
                objCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = Type;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID;
                rst = objDataBase.FillDataSet("SP_BPO_GET_EMAIL", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertEmailLogs(ArrayList @params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (object param in @params)
                {
                    objCommand.Parameters.Add(param);
                }

                rst = objDataBase.ExecuteScalar("SP_SYSTEM_EMAIL_BPO_ROUTING_LOGS_INSERT", objCommand, false);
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

        public Result GET_BPO_SELECTED_ITEM_LIST(string ItemIds, int AMRID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIds;
                objCommand.Parameters.Add("@p_BPO_ID", SqlDbType.Int).Value = AMRID;
                rst = objDataBase.FillDataSet("SP_BPO_GET_ITEM_DETAIL_ITEM_ID", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }



        public Result GETITEMBYCATEGORY(int OverGroup_ID, string ItemIDs, int Category_ID, int Form_ID, int Row_Index)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Overgroup_ID", SqlDbType.Int).Value = OverGroup_ID;
                objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIDs;
                objCommand.Parameters.Add("@p_Form_Id", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@p_Row_Index", SqlDbType.Int).Value = Row_Index;
                objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Int).Value = Category_ID;
                rst = objDataBase.FillDataSet("SP_BPO_GET_ITEM_BY_CATEGORY", objCommand);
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

        public Result GetCategory(int Overgroup_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Overgroup_ID", SqlDbType.Int).Value = Overgroup_ID;
                rst = objDataBase.FillDataSet("SP_GET_BPO_MAJOR_GROUP_CATEGORY", objCommand);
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

        public Result GetMappingData(int BPO_ID, int Company_ID, int Employee_ID, string User_Type)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@p_BPO_ID");
                paramValues.Add(BPO_ID);

                param.Add("@p_CompanyID");
                paramValues.Add(Company_ID);

                param.Add("@p_Employee_ID");
                paramValues.Add(Employee_ID);

                param.Add("@p_User_Type");
                paramValues.Add(User_Type);

                rst = objDataBase.FillDataSet("SP_BPO_GET_DATA_MAPPING", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetBPORequestData(int BPO_ID, string User_Type, string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.BigInt).Value = BPO_ID;
                objCommand.Parameters.Add("@User_Type", SqlDbType.VarChar).Value = User_Type;
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_BPO_FILL_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result BPOListData(string status, string BPO_ID, string UserName, int startRecord, string SupplierName)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_List_ID", SqlDbType.NVarChar).Value = BPO_ID;
                objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName;
                objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = status;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = startRecord;
                objCommand.Parameters.Add("@SupplierName", SqlDbType.NVarChar).Value = SupplierName;

                rst = objDataBase.FillDataSet("SP_GET_BPO_PENDING_LIST", objCommand);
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

        public Result GetBPOMostFrequentItems(int OvergroupCategoryID, string Itemids, int Form_Id, int Row_Index)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Overgroup_ID", SqlDbType.Int).Value = OvergroupCategoryID;
                objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = Itemids;
                objCommand.Parameters.Add("@p_Form_Id", SqlDbType.Int).Value = Form_Id;
                objCommand.Parameters.Add("@p_Row_Index", SqlDbType.Int).Value = Row_Index;
                rst = objDataBase.FillDataSet("SP_GET_BPO_MOST_FREQUENT_ITEMS_ARTICLE", objCommand);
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

        public Result InsertRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_BPO_INSERT", objCommand, false);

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

        public Result GetLastApproval(int BPO_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_BPO_ID", SqlDbType.Int).Value = BPO_ID;
                rst = objDataBase.FillDataSet("SP_GET_BPO_LAST_APPROVAL", objCommand);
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

        public Result UpdateRecordVersion(ArrayList Params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in Params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                rst = objDataBase.ExecuteScalar("SP_BPO_MASTER_UPDATE_VERSION", objCommand, false);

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

        public Result UpdateRecord(ArrayList Params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in Params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                rst = objDataBase.ExecuteScalar("SP_BPO_UPDATE", objCommand, false);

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

        public Result InsertItemCatalogDetailRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_INSERT", objCommand, true);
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

        public Result DeleteCatalogItemDetailRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_DELETE", objCommand, true);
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

        public Result GetCatalogMasterData(string _CatalogTitle, int Employee_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("Catalog_Title");
                paramValues.Add(_CatalogTitle);
                param.Add("@p_Employee_ID");
                paramValues.Add(Employee_ID);
                rst = objDataBase.FillDataSet("SP_CATALOG_MASTER_GET_DATA", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCatalogItemDetailData(long Catalog_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("Catalog_ID");
                paramValues.Add(Catalog_ID);
                rst = objDataBase.FillDataSet("SP_CATALOG_ITEM_DETAIL_DATA", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetValidDateValue(DateTime EffectiveDate, string ItemID, DateTime ValidityDate, string Branch_Id, int Supplier_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@VALIDITYDATE", SqlDbType.DateTime).Value = ValidityDate;
                objCommand.Parameters.Add("@ItemID", SqlDbType.NVarChar).Value = ItemID;
                objCommand.Parameters.Add("@EffectiveDate", SqlDbType.DateTime).Value = EffectiveDate;
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.NVarChar).Value = Branch_Id;
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Supplier_ID;
                rst = objDataBase.FillDataSet("SP_GET_VALIDITEMS", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetValidDateValueWithMultipleItems(DateTime EffectiveDate, string ItemID, DateTime ValidityDate, string Branch_Id, int Supplier_ID, string BPO_ID, bool One_Time)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@VALIDITYDATE", SqlDbType.DateTime).Value = ValidityDate;
                objCommand.Parameters.Add("@ItemID", SqlDbType.NVarChar).Value = ItemID;
                objCommand.Parameters.Add("@EffectiveDate", SqlDbType.DateTime).Value = EffectiveDate;
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.NVarChar).Value = Branch_Id;
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Supplier_ID;
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.NVarChar).Value = BPO_ID;
                objCommand.Parameters.Add("@One_Time", SqlDbType.NVarChar).Value = One_Time;
                rst = objDataBase.FillDataSet("SP_GET_BPO_VALIDITEMS", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCatalogMappingData(int Catalog_ID, int Company_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@p_CatalogID");
                paramValues.Add(Catalog_ID);

                param.Add("@CompanyID");
                paramValues.Add(Company_ID);

                rst = objDataBase.FillDataSet("SP_CATALOG_GET_DATA_MAPPING", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlFunctionalCode(int Branch_Id, bool IsHOAuthority)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.BigInt).Value = Branch_Id;
                objCommand.Parameters.Add("@IsHOAuthority", SqlDbType.Bit).Value = IsHOAuthority;
                rst = objDataBase.FillDataSet("SP_GET_PRAPPROVALHIERARCHYFCODE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPropertyData(int CompanyId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId;
                rst = objDataBase.FillDataSet("SP_GET_PROPERTY_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetData(int Property_ID, int DateRevsion,bool Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Date_Revision", SqlDbType.Int).Value = DateRevsion;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;
                rst = objDataBase.FillDataSet("SP_GET_BPO_WORKFLOW_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateWorkflowRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_BPO_WORKFLOW_MASTER_UPDATE", objCommand, false);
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

        public Result InsertWorkflowRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_BPO_WORKFLOW_MASTER_INSERT", objCommand, false);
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

        public Result Get2ndLevelMappingData(int PRCatgeoryApproval_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PRCatgeoryApproval_Id", SqlDbType.Int).Value = PRCatgeoryApproval_Id;
                rst = objDataBase.FillDataSet("SP_PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlCategoryCode()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_FILL_OVERGROUP_CATEGORY", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetStartUpData(int EmployeeID, string OperationMode, string MCTransactionId, string UserType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = EmployeeID;
                objCommand.Parameters.Add("@OperationMode", SqlDbType.VarChar).Value = OperationMode;
                objCommand.Parameters.Add("@MCTransactionId", SqlDbType.VarChar).Value = MCTransactionId;
                objCommand.Parameters.Add("@UserType", SqlDbType.VarChar).Value = UserType;
                rst = objDataBase.FillDataSet("SP_BPO_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetApprovalSequence(string User_ID, int Approval_Sequence, string BPO_ID, int Overgroup_ID, bool One_Time, bool Is_Last_Approved, bool DateRevision)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_User_ID", SqlDbType.NVarChar).Value = User_ID;
                objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@p_BPO_ID", SqlDbType.VarChar).Value = BPO_ID;
                objCommand.Parameters.Add("@p_Overgroup_ID", SqlDbType.Int).Value = Overgroup_ID;
                objCommand.Parameters.Add("@p_One_Time", SqlDbType.Bit).Value = One_Time;
                objCommand.Parameters.Add("@p_Is_Last_Approved", SqlDbType.Bit).Value = Is_Last_Approved;
                objCommand.Parameters.Add("@p_DateRevision", SqlDbType.Bit).Value = DateRevision;
                rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_BPO_APPROVAL", objCommand);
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

        public Result InsertProcurementActivities(string userID, int transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason)
        {
            Result rst = new Result();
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

        public Result GetItemsByOvergroupID(int Overgroup_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@OverGroup_ID", SqlDbType.BigInt).Value = Overgroup_ID;
                rst = objDataBase.FillDataSet("SP_GET_OVERGROUP_CATEGORY_ITEMS_BY_OVERGROUP_ID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetSupplierValidations(string BPO_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.NVarChar).Value = BPO_ID;
                rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_VALIDATIONS", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetRevisionValidations(string BPO_ID, string UserName)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.NVarChar).Value = BPO_ID;
                objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName;
                rst = objDataBase.FillDataSet("SP_GET_REVISION_VALIDATIONS", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetSupplierDetails(int Supplier_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Supplier_ID;
                rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_PROFILE_DETAILS", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetMCEmailPdfReport(string Transaction_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID;
                rst = objDataBase.FillDataSet("SP_BPO_PRINTABLE_MASTER_GET_REPORT", objCommand);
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

        public Result SupplierApproval(int BPO_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.BigInt).Value = BPO_ID;
                rst = objDataBase.ExecuteScalar("SP_BPO_SUPPLIER_APPROVAL", objCommand, true);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result SupplierApprovalRevision(int BPO_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.BigInt).Value = BPO_ID;
                rst = objDataBase.ExecuteScalar("SP_BPO_SUPPLIER_APPROVAL_REVISION", objCommand, true);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result SupplierApprovalCheck(int BPO_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.BigInt).Value = BPO_ID;
                rst = objDataBase.FillDataSet("SP_BPO_SUPPLIER_APPROVAL_CHECK", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result LoadBranches()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_BPO_GET_ALL_BRANCHES", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetddlBranches(int CompanyId, int Employee_ID, string User_Type)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@User_Type", SqlDbType.NVarChar).Value = User_Type;                
                rst = objDataBase.FillDataSet("SP_BPO_GET_BRANCHES", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetddlAddMoreBranches(string BPO_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.NVarChar).Value = BPO_ID;
                rst = objDataBase.FillDataSet("SP_BPO_GET_ADD_MORE_BRANCHES", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetBPOTemplateData(int OverGroup_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@OverGroup_ID", SqlDbType.Int).Value = OverGroup_ID;
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_TEMPLATE_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetBulkUploadStoreValidations(int OverGroup_ID, DataTable dtItems)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                var ItemDetail = new SqlParameter("@ItemDetails", dtItems);
                ItemDetail.SqlDbType = SqlDbType.Structured;

                objCommand.Parameters.Add("@OverGroup_ID", SqlDbType.Int).Value = OverGroup_ID;                
                objCommand.Parameters.Add(ItemDetail);

                rst = objDataBase.FillDataSet("SP_BPO_CHECK_ITEM_ID_VALIDATIONS", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetBPOSourceRefData(string BPORefID, int UserEmployee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BPORefID", SqlDbType.NVarChar).Value = BPORefID;
                objCommand.Parameters.Add("@UserEmployee_ID", SqlDbType.Int).Value = UserEmployee_ID;
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_PARENT_REF_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetItemMasterData(string Status)
        {
            Result rst = null;
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("Status");
                paramValues.Add(Status);
                rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetStartUpReportData(int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCrrBranchPerparedBy(int SelectedBranch)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = SelectedBranch;
                rst = objDataBase.FillDataSet("SP_GET_BPO_BY_BRANCH_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetChildData(string SelectedBranch)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = SelectedBranch;
                rst = objDataBase.FillDataSet("SP_GET_CHILD_REPEATER_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetBPOReportExcel(string PreparedBy, string FromDate, string ToDate, string EffectiveFrom, string EffectiveTo, string ValidityFrom, string ValidityTo, string Property_ID, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string Status_ID, string BPOID, string Supplier_ID, int ShowItems, int Form_ID, string BranchList)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.NVarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (ToDate);
                objCommand.Parameters.Add("@Effective_From", SqlDbType.VarChar).Value = (EffectiveFrom);
                objCommand.Parameters.Add("@Effective_To", SqlDbType.VarChar).Value = (EffectiveTo);
                objCommand.Parameters.Add("@Validity_From", SqlDbType.VarChar).Value = (ValidityFrom);
                objCommand.Parameters.Add("@Validity_To", SqlDbType.VarChar).Value = (ValidityTo);
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.NVarChar).Value = (Property_ID == "" ? "-1" : Property_ID);
                objCommand.Parameters.Add("@LastApproval", SqlDbType.NVarChar).Value = (LastApproved == "" ? "-1" : LastApproved);
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = (Item == "" ? "" : Item);
                objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.NVarChar).Value = (SentTo == "" ? "" : SentTo);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = (Category == "" ? "" : Category);
                objCommand.Parameters.Add("@Status_ID", SqlDbType.NVarChar).Value = (Status_ID == "" ? "-1" : Status_ID);
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.NVarChar).Value = (Supplier_ID == "" ? "-1" : Supplier_ID);
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.NVarChar).Value = (BPOID == "" ? "" : BPOID);
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowItems;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Branch_List", SqlDbType.NVarChar).Value = BranchList;
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetBPOReport(string PreparedBy, string FromDate, string ToDate, string EffectiveFrom, string EffectiveTo, string ValidityFrom, string ValidityTo, string Property_ID, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string Status_ID, string BPOID, string Supplier_ID, int ShowItems, int Form_ID, int startRecord, string BranchList)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.NVarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (ToDate);
                objCommand.Parameters.Add("@Effective_From", SqlDbType.VarChar).Value = (EffectiveFrom);
                objCommand.Parameters.Add("@Effective_To", SqlDbType.VarChar).Value = (EffectiveTo);
                objCommand.Parameters.Add("@Validity_From", SqlDbType.VarChar).Value = (ValidityFrom);
                objCommand.Parameters.Add("@Validity_To", SqlDbType.VarChar).Value = (ValidityTo);
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.NVarChar).Value = (Property_ID == "" ? "-1" : Property_ID);
                objCommand.Parameters.Add("@LastApproval", SqlDbType.NVarChar).Value = (LastApproved == "" ? "-1" : LastApproved);
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = (Item == "" ? "" : Item);
                objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.NVarChar).Value = (SentTo == "" ? "" : SentTo);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = (Category == "" ? "" : Category);
                objCommand.Parameters.Add("@Status_ID", SqlDbType.NVarChar).Value = (Status_ID == "" ? "-1" : Status_ID);
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.NVarChar).Value = (Supplier_ID == "" ? "-1" : Supplier_ID);
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.NVarChar).Value = (BPOID == "" ? "" : BPOID);
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowItems;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = startRecord;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Branch_List", SqlDbType.NVarChar).Value = BranchList;
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_MASTER_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCatalogByBranch(string CompanyID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CompanyID", SqlDbType.NVarChar).Value = CompanyID;
                rst = objDataBase.FillDataSet("SP_CATALOG_GET_DATA_BY_BRANCH", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCBReport(string _Catalog, long _SupplierID, int Employee_ID, int Property_ID, string EffectiveDate_From, string EffectiveDate_To, string Validity_From, string Validity_To, string quoute_ref)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = (_SupplierID == 0 ? 0 : _SupplierID);
                //objCommand.Parameters.Add("@Catalog", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_Catalog) ? null : _Catalog);
                objCommand.Parameters.Add("@Catalog", SqlDbType.VarChar).Value = (_Catalog);
                objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.VarChar).Value = Employee_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Quotation_Ref", SqlDbType.NVarChar).Value = quoute_ref;
                objCommand.Parameters.Add("@EffectiveDate_From", SqlDbType.VarChar).Value = EffectiveDate_From;
                objCommand.Parameters.Add("@EffectiveDate_To", SqlDbType.VarChar).Value = EffectiveDate_To;
                objCommand.Parameters.Add("@ValidityDate_From", SqlDbType.VarChar).Value = Validity_From;
                objCommand.Parameters.Add("@ValidityDate_To", SqlDbType.VarChar).Value = Validity_To;
                rst = objDataBase.FillDataSet("SP_CATALOG_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateCatalogItemDetailRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_UPDATE", objCommand, true);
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

        #region Printable Report

        public Result GetBPOPrintReport(string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID;
                rst = objDataBase.FillDataSet("SP_BPO_PRINTABLE_MASTER_GET_REPORT", objCommand);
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

        public Result Company_Footer(string Company_Name)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Company_Name", SqlDbType.VarChar).Value = Company_Name;
                rst = objDataBase.FillDataSet("SP_COMPANY_PROFILE_GET", objCommand);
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


        #region Master Catalogue Child Report

        public Result GetChildBPOReport(string MCTransaction_ID, string Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@MCTransaction_ID", SqlDbType.NVarChar).Value = (MCTransaction_ID == "" ? "-1" : MCTransaction_ID);
                objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = (Status == "" ? "-1" : Status);
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_CHILD_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetChildBPOReportExcel(string MCTransaction_ID, string Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@MCTransaction_ID", SqlDbType.NVarChar).Value = (MCTransaction_ID == "" ? "-1" : MCTransaction_ID);
                objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = (Status == "" ? "-1" : Status);
                rst = objDataBase.FillDataSet("SP_BLANKET_PURCHASE_ORDER_EXCEL_CHILD_DATA_REPORT", objCommand);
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


        #region MC CLONE
        public Result GetItemByMCClone(string brancId, Int32 supplierId, string OverGroup,string userID)
        {


            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_branch_Name", SqlDbType.VarChar).Value = brancId;
                objCommand.Parameters.Add("@p_OverGroup_Category_ID", SqlDbType.VarChar).Value = OverGroup;
                objCommand.Parameters.Add("@supplierId", SqlDbType.BigInt).Value = supplierId;
                objCommand.Parameters.Add("@userID", SqlDbType.VarChar).Value = userID;
                rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_MC_CLONE_BY_ITEM", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }


        public Result GetSearchItemGPClone(string MCTransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {


                objCommand.Parameters.Add("@MC_TransactionID", SqlDbType.VarChar).Value = MCTransactionID;
                rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_MasterCatalogue_CLONE_BY_ID", objCommand);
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

        #endregion MC CLONE
    }
}
