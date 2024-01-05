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
    public class InventoryWorkflowDO
    {
        #region Declaration

        private SqlDataAccessLayer objDataBase;
        public InventoryWorkflowDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        #endregion

        #region Gate Pass Workflow Setup

        public Result GetPropertyData(string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserId;
                rst = objDataBase.FillDataSet("SP_GET_PROPERTY", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetGatePassWorkflowData(int Property_ID, bool? Is_Returnable = null,bool Active=true, string Issue_Type = "-1")
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.Bit).Value = Is_Returnable;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.Char).Value = Issue_Type;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;
                rst = objDataBase.FillDataSet("SP_GET_GV_GATE_PASS_WORKFLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result fillddlFunctionalCode(int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_DDL_FUNCTIONAL_CODE_BY_PROPERTY_ID", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result UpdateGatePassWorkflowMasterRecord(int GatePassWorkflow_ID, string userID, int formID, int Property_ID, int F_Code, int Approval_Sequence, bool IsHOD, bool IsLastApproval, bool IsActive, bool Is_Returnable, string Issue_Type, bool IsFinalApproveUser)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@GatePassWorkflow_ID", SqlDbType.Int).Value = GatePassWorkflow_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID;
                objCommand.Parameters.Add("@F_Code", SqlDbType.Int).Value = F_Code;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@IsHOD", SqlDbType.Bit).Value = IsHOD;
                objCommand.Parameters.Add("@IsLastApproval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Modified_By", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.Bit).Value = Is_Returnable;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@IsFinalApproveUser", SqlDbType.Bit).Value = IsFinalApproveUser;

                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_WORKFLOW_SETUP_UPDATE", objCommand, true);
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

        public Result InsertGatePassWorkflowRecord(string userID, int formID, int Property_ID, int F_Code, int Approval_Sequence, bool IsHOD, bool IsLastApproval, bool IsActive, bool Is_Returnable, string Issue_Type, bool IsFirstApproveUser)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID;
                objCommand.Parameters.Add("@F_Code", SqlDbType.Int).Value = F_Code;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@IsHOD", SqlDbType.Bit).Value = IsHOD;
                objCommand.Parameters.Add("@IsLastApproval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Created_By", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Is_Returnable", SqlDbType.Bit).Value = Is_Returnable;
                objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Issue_Type;
                objCommand.Parameters.Add("@IsFirstApproveUser", SqlDbType.Bit).Value = IsFirstApproveUser;
                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_WORKFLOW_SETUP_INSERT", objCommand, true);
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

        #region Payment Advice Workflow Setup

        public Result GetPaymentAdviceWorkflowData(int Payment_Advice_Property_ID,bool Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Payment_Advice_Property_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Bit).Value = Active;
                rst = objDataBase.FillDataSet("SP_GET_GV_PAYMENT_ADVICE_WORKFLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result InsertPaymentAdviceWorkflowRecord(string userID, int formID, int Property_ID, int F_Code, int Approval_Sequence, bool IsHOD, bool IsLastApproval, bool IsActive, bool Is_Supplier, bool Is_Editable)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID;
                objCommand.Parameters.Add("@F_Code", SqlDbType.Int).Value = F_Code;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@IsHOD", SqlDbType.Bit).Value = IsHOD;
                objCommand.Parameters.Add("@IsLastApproval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Is_Supplier", SqlDbType.Bit).Value = Is_Supplier;
                objCommand.Parameters.Add("@Is_Editable", SqlDbType.Bit).Value = Is_Editable;
                objCommand.Parameters.Add("@Created_By", SqlDbType.VarChar).Value = userID;
                rst = objDataBase.ExecuteScalar("SP_PAYMENT_ADVICE_WORKFLOW_SETUP_INSERT", objCommand, true);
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

        public Result UpdatePaymentAdviceWorkflowMasterRecord(int PaymentAdviceWorkflow_ID, string userID, int formID, int Property_ID, int F_Code, int Approval_Sequence, bool IsHOD, bool IsLastApproval, bool IsActive, bool Is_Supplier, bool Is_Editable)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PaymentAdviceWorkflow_ID", SqlDbType.Int).Value = PaymentAdviceWorkflow_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID;
                objCommand.Parameters.Add("@F_Code", SqlDbType.Int).Value = F_Code;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@IsHOD", SqlDbType.Bit).Value = IsHOD;
                objCommand.Parameters.Add("@IsLastApproval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Is_Supplier", SqlDbType.Bit).Value = Is_Supplier;
                objCommand.Parameters.Add("@Is_Editable", SqlDbType.Bit).Value = Is_Editable;
                objCommand.Parameters.Add("@Modified_By", SqlDbType.VarChar).Value = userID;
                rst = objDataBase.ExecuteScalar("SP_PAYMENT_ADVICE_WORKFLOW_SETUP_UPDATE", objCommand, true);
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

        #region Article Opening Workflow Setup

        public Result fillEmployeeData(bool IsHoAuthority, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@IsHoAuthority", SqlDbType.Bit).Value = IsHoAuthority;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_HOAUTHORITY_ARTICLE_OPENING_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetOverGroupCategoryData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_OVER_GROUP_CATEGORY_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetArticleflowData(int ArticleOpeningProperty_ID, int Category_ID, int Employee_ID,bool Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = ArticleOpeningProperty_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = Employee_ID;
                objCommand.Parameters.Add("@Category_ID", SqlDbType.BigInt).Value = Category_ID;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;
                rst = objDataBase.FillDataSet("SP_GET_GV_ARTICLE_WORKFLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result InsertArticleWorkflowRecord(string userID, int Property_ID, int Employee_ID, int Approval_Sequence, bool IsLastApproval, bool IsActive, int Category_ID, bool Is_Editable, bool Is_Ho_Authority)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@IsLastApproval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Category_ID", SqlDbType.Int).Value = Category_ID;
                objCommand.Parameters.Add("@Is_Editable", SqlDbType.Bit).Value = Is_Editable;
                objCommand.Parameters.Add("@Created_By", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Is_HO_Authority", SqlDbType.Bit).Value = Is_Ho_Authority;
                rst = objDataBase.ExecuteScalar("SP_ARTICLE_WORKFLOW_SETUP_INSERT", objCommand, true);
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

        public Result UpdateArticleWorkflowMasterRecord(int Article_Workflow_ID, string userID, int Property_ID, int Employee_ID, int Approval_Sequence, bool IsLastApproval, bool IsActive, int Category_ID, bool Is_Editable, bool Is_Ho_Authority)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Article_Workflow_ID", SqlDbType.Int).Value = Article_Workflow_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@IsLastApproval", SqlDbType.Bit).Value = IsLastApproval;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Category_ID", SqlDbType.Int).Value = Category_ID;
                objCommand.Parameters.Add("@Is_Editable", SqlDbType.Bit).Value = Is_Editable;
                objCommand.Parameters.Add("@Modified_By", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Is_HO_Authority", SqlDbType.Bit).Value = Is_Ho_Authority;
                rst = objDataBase.ExecuteScalar("SP_ARTICLE_WORKFLOW_SETUP_UPDATE", objCommand, true);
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
    }
}
