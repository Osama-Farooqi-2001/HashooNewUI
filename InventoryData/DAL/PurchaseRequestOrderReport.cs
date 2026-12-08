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
    class PurchaseRequestReportDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public PurchaseRequestReportDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartUpReportData(int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_PURCHASE_REQUEST_MASTER_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetStartUpPOReportData(int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result ItemPopup(string Item_ID, int Form_ID, int Row_Index, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_POPUP_ITEMS_ARTICLE", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result ItemPopupPO(string Item_ID, int Form_ID, int Row_Index, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_POPUP_ITEMS_ARTICLE_PO", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result ItemPopupSearchPO(string Item_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                rst = objDataBase.FillDataSet("SP_GET_POPUP_SEARCH_ITEMS_ARTICLE_PO", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result ItemPopupSearch(string Item_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                rst = objDataBase.FillDataSet("SP_GET_POPUP_SEARCH_ITEMS_ARTICLE", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCrrBranchPerparedBy(int SelectedBranch, int mode)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BranchID", SqlDbType.Int).Value = SelectedBranch;
                objCommand.Parameters.Add("@mode", SqlDbType.Int).Value = mode;
                rst = objDataBase.FillDataSet("SP_GET_PO_PREPARED_LIST_BY_BRANCH_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPRReport(string PreparedBy, string FromDate, string ToDate, string Department_ID, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string IsClosed, string Status_ID, string PRID, string POGenerated, int ShowItems, int startRecord, string OverGroup, string ItemGroup, int CerType = 0)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.NVarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (ToDate);
                objCommand.Parameters.Add("@Department_ID", SqlDbType.NVarChar).Value = (Department_ID == "" ? "-1" : Department_ID);
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.NVarChar).Value = (Property_ID == "" ? "-1" : Property_ID);
                objCommand.Parameters.Add("@Budgeted", SqlDbType.NVarChar).Value = (Budgeted == "" ? "-1" : Budgeted);
                objCommand.Parameters.Add("@Catalogue", SqlDbType.NVarChar).Value = (Catalogue == "" ? "-1" : Catalogue);
                objCommand.Parameters.Add("@ExpenditureType_ID", SqlDbType.NVarChar).Value = (ExpenditureType == "" ? "-1" : ExpenditureType);
                objCommand.Parameters.Add("@AMR_Type_ID", SqlDbType.NVarChar).Value = (PRType == "" ? "-1" : PRType);
                objCommand.Parameters.Add("@LastApproval", SqlDbType.NVarChar).Value = (LastApproved == "" ? "0" : LastApproved);
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = (Item == "" ? "" : Item);
                objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.NVarChar).Value = (SentTo == "" ? "" : SentTo);
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = (Category == "" ? "" : Category);
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.NVarChar).Value = (IsClosed == "" ? "-1" : IsClosed);
                objCommand.Parameters.Add("@Status_ID", SqlDbType.NVarChar).Value = (Status_ID == "" ? "-1" : Status_ID);
                objCommand.Parameters.Add("@PR_ID", SqlDbType.NVarChar).Value = (PRID == "" ? "" : PRID);
                objCommand.Parameters.Add("@PO_GENERATED", SqlDbType.NVarChar).Value = (POGenerated == "" ? "-1" : POGenerated);
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowItems;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = startRecord;
                objCommand.Parameters.Add("@OverGroup", SqlDbType.NVarChar).Value = OverGroup;
                objCommand.Parameters.Add("@ItemGroup", SqlDbType.NVarChar).Value = ItemGroup;
                objCommand.Parameters.Add("@CerTypeId", SqlDbType.Int).Value = CerType; //hussain code for cer type Aug-22
                rst = objDataBase.FillDataSet("SP_PURCHASE_REQUEST_MASTER_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPRReportExcel(string PreparedBy, string FromDate, string ToDate, string Department_ID, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string IsClosed, string Status_ID, string PRID, string POGenerated, int ShowItems, string OverGroup, string ItemGroup, int cerType = 0)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.NVarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (ToDate);
                objCommand.Parameters.Add("@Department_ID", SqlDbType.NVarChar).Value = (Department_ID == "" ? "-1" : Department_ID);
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.NVarChar).Value = (Property_ID == "" ? "-1" : Property_ID);
                objCommand.Parameters.Add("@Budgeted", SqlDbType.NVarChar).Value = (Budgeted == "" ? "-1" : Budgeted);
                objCommand.Parameters.Add("@Catalogue", SqlDbType.NVarChar).Value = (Catalogue == "" ? "-1" : Catalogue);
                objCommand.Parameters.Add("@ExpenditureType_ID", SqlDbType.NVarChar).Value = (ExpenditureType == "" ? "-1" : ExpenditureType);
                objCommand.Parameters.Add("@AMR_Type_ID", SqlDbType.NVarChar).Value = (PRType == "" ? "-1" : PRType);
                objCommand.Parameters.Add("@LastApproval", SqlDbType.NVarChar).Value = (LastApproved == "" ? "0" : LastApproved);
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = (Item == "" ? "" : Item);
                objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.NVarChar).Value = (SentTo == "" ? "" : SentTo);
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = (Category == "" ? "" : Category);
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.NVarChar).Value = (IsClosed == "" ? "-1" : IsClosed);
                objCommand.Parameters.Add("@Status_ID", SqlDbType.NVarChar).Value = (Status_ID == "" ? "-1" : Status_ID);
                objCommand.Parameters.Add("@PR_ID", SqlDbType.NVarChar).Value = (PRID == "" ? "" : PRID);
                objCommand.Parameters.Add("@PO_GENERATED", SqlDbType.NVarChar).Value = (POGenerated == "" ? "-1" : POGenerated);
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowItems;
                objCommand.Parameters.Add("@OverGroup", SqlDbType.NVarChar).Value = OverGroup;
                objCommand.Parameters.Add("@ItemGroup", SqlDbType.NVarChar).Value = ItemGroup;
                objCommand.Parameters.Add("@CerTypeId", SqlDbType.Int).Value = cerType; //hussain code for cer type Aug-22
                rst = objDataBase.FillDataSet("SP_PURCHASE_REQUEST_EXCEL_MASTER_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }


        public Result GetPOReport(string PreparedBy, string FromDate, string ToDate, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string PendingAction, string Supplier, string IsClosed, string POID, string Status, int ShowItems, int startReceord, string OverGroup, string MajorGroup, string ItemGroup, string POPreparedFor, int SelectedEmployeeBranchId, int cerType
            , string RfqNo, string RfqDate, string DeliveryTerm, string DeliveryDate, string RfqType, string CompetitiveBidding, string PaymentTerms, int IsMCPO)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.VarChar).Value = (Property_ID == "" ? "-1" : Property_ID);
                objCommand.Parameters.Add("@Budgeted", SqlDbType.VarChar).Value = (Budgeted == "" ? "0" : Budgeted);
                objCommand.Parameters.Add("@Catalogue", SqlDbType.VarChar).Value = (Catalogue == "" ? "0" : Catalogue);
                objCommand.Parameters.Add("@ExpenditureType_ID", SqlDbType.VarChar).Value = (ExpenditureType == "" ? "-1" : ExpenditureType);
                objCommand.Parameters.Add("@AMR_Type_ID", SqlDbType.VarChar).Value = (PRType == "" ? "-1" : PRType);
                objCommand.Parameters.Add("@LastApproval", SqlDbType.VarChar).Value = (LastApproved == "" ? "0" : LastApproved);
                objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = (Item == "" ? "" : Item);
                objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = (SentTo == "" ? "" : SentTo);
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.VarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.VarChar).Value = (Supplier == "" ? "" : Supplier);
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.VarChar).Value = (IsClosed);
                objCommand.Parameters.Add("@POID", SqlDbType.VarChar).Value = (POID);
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = (Status);
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowItems;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = startReceord;
                objCommand.Parameters.Add("@OverGroup", SqlDbType.NVarChar).Value = OverGroup;
                objCommand.Parameters.Add("@MajorGroup", SqlDbType.NVarChar).Value = MajorGroup;
                objCommand.Parameters.Add("@ItemGroup", SqlDbType.NVarChar).Value = ItemGroup;
                objCommand.Parameters.Add("@CerTypeId", SqlDbType.Int).Value = cerType; //hussain code for cer type Aug-22
                //hussain code for terms 31-Aug-22
                objCommand.Parameters.Add("@RfqNo", SqlDbType.NVarChar).Value = RfqNo;
                objCommand.Parameters.Add("@RfqDate", SqlDbType.NVarChar).Value = RfqDate;
                objCommand.Parameters.Add("@DeliveryTerm", SqlDbType.NVarChar).Value = DeliveryTerm;
                objCommand.Parameters.Add("@DeliveryDate", SqlDbType.NVarChar).Value = DeliveryDate;
                objCommand.Parameters.Add("@RfqType", SqlDbType.NVarChar).Value = RfqType;
                objCommand.Parameters.Add("@CompetitiveBidding", SqlDbType.NVarChar).Value = CompetitiveBidding;
                objCommand.Parameters.Add("@PaymentTerms", SqlDbType.NVarChar).Value = PaymentTerms;
                objCommand.Parameters.Add("@POPreparedFor", SqlDbType.NVarChar).Value = POPreparedFor;
                objCommand.Parameters.Add("@SelectedEmployeeBranchId", SqlDbType.Int).Value = SelectedEmployeeBranchId;
                objCommand.Parameters.Add("@IsMCPO", SqlDbType.Int).Value = IsMCPO;
                rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPOReportExcel(string PreparedBy, string FromDate, string ToDate, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string PendingAction, string Supplier, string IsClosed, string POID, string Status, int ShowItems, string OverGroup, string MajorGroup, string ItemGroup, string POPreparedFor, int SelectedEmployeeBranchId, int cerType = 0
            , string RfqNo = "", string RfqDate = "", string DeliveryTerm = "", string DeliveryDate = "", string RfqType = "", string CompetitiveBidding = "", string PaymentTerms = "", int IsMCPO = -1)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.VarChar).Value = (Property_ID == "" ? "-1" : Property_ID);
                objCommand.Parameters.Add("@Budgeted", SqlDbType.VarChar).Value = (Budgeted == "" ? "0" : Budgeted);
                objCommand.Parameters.Add("@Catalogue", SqlDbType.VarChar).Value = (Catalogue == "" ? "0" : Catalogue);
                objCommand.Parameters.Add("@ExpenditureType_ID", SqlDbType.VarChar).Value = (ExpenditureType == "" ? "-1" : ExpenditureType);
                objCommand.Parameters.Add("@AMR_Type_ID", SqlDbType.VarChar).Value = (PRType == "" ? "-1" : PRType);
                objCommand.Parameters.Add("@LastApproval", SqlDbType.VarChar).Value = (LastApproved == "" ? "0" : LastApproved);
                objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = (Item == "" ? "" : Item);
                objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = (SentTo == "" ? "" : SentTo);
                objCommand.Parameters.Add("@Pending_Action", SqlDbType.VarChar).Value = (PendingAction == "" ? "-1" : PendingAction);
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.VarChar).Value = (Supplier == "" ? "" : Supplier);
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.VarChar).Value = (IsClosed);
                objCommand.Parameters.Add("@POID", SqlDbType.VarChar).Value = (POID);
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = (Status);
                objCommand.Parameters.Add("@Show_Articles", SqlDbType.Int).Value = ShowItems;
                objCommand.Parameters.Add("@OverGroup", SqlDbType.NVarChar).Value = OverGroup;
                objCommand.Parameters.Add("@MajorGroup", SqlDbType.NVarChar).Value = MajorGroup;
                objCommand.Parameters.Add("@ItemGroup", SqlDbType.NVarChar).Value = ItemGroup;
                objCommand.Parameters.Add("@CerTypeId", SqlDbType.Int).Value = cerType; //hussain code for cer type Aug-22
                //hussain code for terms 31-Aug-22
                objCommand.Parameters.Add("@RfqNo", SqlDbType.NVarChar).Value = RfqNo;
                objCommand.Parameters.Add("@RfqDate", SqlDbType.NVarChar).Value = RfqDate;
                objCommand.Parameters.Add("@DeliveryTerm", SqlDbType.NVarChar).Value = DeliveryTerm;
                objCommand.Parameters.Add("@DeliveryDate", SqlDbType.NVarChar).Value = DeliveryDate;
                objCommand.Parameters.Add("@RfqType", SqlDbType.NVarChar).Value = RfqType;
                objCommand.Parameters.Add("@CompetitiveBidding", SqlDbType.NVarChar).Value = CompetitiveBidding;
                objCommand.Parameters.Add("@PaymentTerms", SqlDbType.NVarChar).Value = PaymentTerms;
                objCommand.Parameters.Add("@POPreparedFor", SqlDbType.NVarChar).Value = POPreparedFor;
                objCommand.Parameters.Add("@SelectedEmployeeBranchId", SqlDbType.Int).Value = SelectedEmployeeBranchId;
                objCommand.Parameters.Add("@IsMCPO", SqlDbType.Int).Value = IsMCPO;
                rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_EXCEL_MASTER_DATA_REPORT", objCommand);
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

        #region PR APproval History Report
        public Result GetStartUpPRApprovalHistoryReportData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                //objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_PURCHASE_REQUEST_HISTORY_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPRApprovalHistoryReport(string PreparedBy, string FromDate, string ToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.NVarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (ToDate);
                //objCommand.Parameters.Add("@Branch_ID", SqlDbType.NVarChar).Value = (Property_ID == "" ? "-1" : Property_ID);

                rst = objDataBase.FillDataSet("SP_PURCHASE_REQUEST_HISTORY_DATA_REPORT", objCommand);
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

        #region  PO Approval History Report
        public Result GetStartUpPOApprovalHistoryReportData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_HISTORY_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPOApprovalHistoryReport(string PreparedBy, string FromDate, string ToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = (PreparedBy == "" ? "" : PreparedBy);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                //objCommand.Parameters.Add("@Branch_ID", SqlDbType.VarChar).Value = (Property_ID == "" ? "-1" : Property_ID);

                rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_HISTORY_DATA_REPORT", objCommand);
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

        #region Article Consumption


        public Result GetConsumptionArticleReport(string FromDate, string ToDate, string Warehouse_ID, string Department_IDs, string Segment_ID, string Sub_Segment, string MajorGroupCategory_ID, int _strRecord, int ShowSegmentDetails, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord;
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = Warehouse_ID;
                objCommand.Parameters.Add("@Department_IDs", SqlDbType.VarChar).Value = Department_IDs;
                objCommand.Parameters.Add("@Segment_ID", SqlDbType.VarChar).Value = Segment_ID;
                objCommand.Parameters.Add("@Sub_Segment", SqlDbType.VarChar).Value = Sub_Segment;
                objCommand.Parameters.Add("@MajorGroupCategory_ID", SqlDbType.VarChar).Value = MajorGroupCategory_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@ShowSegmentDetails", SqlDbType.Bit).Value = ShowSegmentDetails;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;

                rst = objDataBase.FillDataSet("SP_CONSUMPTION_ARTICLE_INVENTORY_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetConsumptionArticleExportExcelReport(string FromDate, string ToDate, string Warehouse_ID, string Department_IDs, string Segment_ID, string Sub_Segment, string MajorGroupCategory_ID, int ShowSegmentDetails, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = (Warehouse_ID);
                objCommand.Parameters.Add("@Department_IDs", SqlDbType.VarChar).Value = Department_IDs;
                objCommand.Parameters.Add("@Segment_ID", SqlDbType.VarChar).Value = Segment_ID;
                objCommand.Parameters.Add("@Sub_Segment", SqlDbType.VarChar).Value = Sub_Segment;
                objCommand.Parameters.Add("@MajorGroupCategory_ID", SqlDbType.VarChar).Value = MajorGroupCategory_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@ShowSegmentDetails", SqlDbType.Bit).Value = ShowSegmentDetails;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;

                rst = objDataBase.FillDataSet("SP_CONSUMPTION_EXPORT_EXCEL_ARTICLE_INVENTORY_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }



        public Result GetConsumptionExportExcelReport(string FromDate, string ToDate, string Categoryid, string departmentid, string warehouseid, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Department_ID", SqlDbType.VarChar).Value = (departmentid);
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = (warehouseid);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = (Categoryid);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_CONSUMPTION_EXPORT_EXCEL_INVENTORY_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetConsumptionReport(string FromDate, string ToDate, string Categoryid, string departmentid, string warehouseid, int _strRecord, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.VarChar).Value = (departmentid);
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = (warehouseid);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = (Categoryid);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_CONSUMPTION_INVENTORY_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetWarehouseByPropertyID(int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_WAREHOUSE_DATA_BY_PROPERTY_ID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetStartUpConsumptionReportData(string username)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Userid", username);
                rst = objDataBase.FillDataSet("SP_CONSUMPTION_MASTER_STARTUP_DATA_REPORT", objCommand);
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

        #region Stock Report

        public Result GetStartUpStockDetailsReportData(string username)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Userid", username);
                rst = objDataBase.FillDataSet("SP_STOCK_DETAILS_MASTER_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetCategoryitem(string categoryid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Category_ID", categoryid);
                rst = objDataBase.FillDataSet("SP_STOCK_DETAILS_CATEGORY_ITEM_GET_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetSDExcelReport(string Categoryid, string itemid, string warehouseid, string FromDate, string ToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = (itemid);
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = (warehouseid);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = (Categoryid);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);

                rst = objDataBase.FillDataSet("SP_STOCK_DETAIL_EXPORT_EXCEL_INVENTORY_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetSDReport(int _strRecord, int _maxRecord, string Categoryid, string itemid, string warehouseid, string FromDate, string ToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord;
                objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord;
                objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = (itemid);
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = (warehouseid);
                objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = (Categoryid);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);

                rst = objDataBase.FillDataSet("SP_STOCK_DETAIL_INVENTORY_DATA_REPORT", objCommand);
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

        #region Transaction History Report

        public Result getItemHistory(string Transction, string WarehouseID, string DocumentTRID, string Segment, string itemid, string Serialno, string FromDate, string ToDate, string CategoryID, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transction", SqlDbType.VarChar).Value = Transction;
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.VarChar).Value = WarehouseID;
                objCommand.Parameters.Add("@DocumentTRID", SqlDbType.VarChar).Value = DocumentTRID;
                objCommand.Parameters.Add("@Segment", SqlDbType.VarChar).Value = Segment;
                objCommand.Parameters.Add("@ItemID", SqlDbType.VarChar).Value = itemid;
                objCommand.Parameters.Add("@Serialno", SqlDbType.VarChar).Value = Serialno;
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@CategoryID", SqlDbType.VarChar).Value = CategoryID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;

                rst = objDataBase.FillDataSet("SP_ITEM_TRANSACTION_HISTORY_REPORT_ALL_DATA", objCommand);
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

        #region Department Stock/Transfer Report

        public Result GetStartUpDepartmentStockReportData(string username)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Userid", SqlDbType.VarChar).Value = (username);
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_STOCK_REPORT_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetDepartmentStockTransferReport(int Form_ID, string FromDate, string ToDate, int Property_ID, int Closed, int FromCostCentre_ID, int ToCostCentre_ID, int MajorGroupCategory_ID, int _strRecord, int Store_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Closed", SqlDbType.Int).Value = Closed;
                objCommand.Parameters.Add("@FromCostCentre_ID", SqlDbType.Int).Value = FromCostCentre_ID;
                objCommand.Parameters.Add("@ToCostCentre_ID", SqlDbType.Int).Value = ToCostCentre_ID;
                objCommand.Parameters.Add("@MajorGroupCategory_ID", SqlDbType.Int).Value = MajorGroupCategory_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Store_ID;
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_STOCK_TRANSFER_DATA_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetDepartmentStockTransferReportExcel(int Form_ID, string FromDate, string ToDate, int Property_ID, int Closed, int FromCostCentre_ID, int ToCostCentre_ID, int MajorGroupCategory_ID, int Store_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Closed", SqlDbType.Int).Value = Closed;
                objCommand.Parameters.Add("@FromCostCentre_ID", SqlDbType.Int).Value = FromCostCentre_ID;
                objCommand.Parameters.Add("@ToCostCentre_ID", SqlDbType.Int).Value = ToCostCentre_ID;
                objCommand.Parameters.Add("@MajorGroupCategory_ID", SqlDbType.Int).Value = MajorGroupCategory_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Store_ID;
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_STOCK_TRANSFER_DATA_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetFoodBeveragesByPropertyID(int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_WAREHOUSE_FOOD_BEVERAGES_DATA_BY_PROPERTY_ID", objCommand);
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

        #region Price Comparison
        public Result Loadstrtup(string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_PRICE_COMPARISON_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPriceComparisonReportExcel(int categoryid, string FromDate, string ToDate, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);

                objCommand.Parameters.AddWithValue("@CategoryID", categoryid);
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_PRICE_COMPARISON_DATA_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPriceComparisonReport(int categoryid, int Rowindex, int pagesize, string FromDate, string ToDate, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(ToDate) ? "" : ToDate);
                objCommand.Parameters.AddWithValue("@startRowIndex", Rowindex);
                objCommand.Parameters.AddWithValue("@CategoryID", categoryid);
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_PRICE_COMPARISON_DATA_REPORT", objCommand);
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

        #region Slow Moving
        public Result GetSlowMovingReportExcel(int categoryid, string FromDate, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);

                objCommand.Parameters.AddWithValue("@CategoryID", categoryid);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_SLOW_MOVING_DATA_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetSlowMovingReport(int categoryid, int Rowindex, string FromDate, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(FromDate) ? "" : FromDate);
                objCommand.Parameters.AddWithValue("@startRowIndex", Rowindex);
                objCommand.Parameters.AddWithValue("@CategoryID", categoryid);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_SLOW_MOVING_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetCategoryData(int Root_Category_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Root_Category_ID", Root_Category_ID);
                rst = objDataBase.FillDataSet("SP_SETUP_CATEGORY_MASTER_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPropertyData(string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                rst = objDataBase.FillDataSet("SP_SETUP_PROPERTY_MASTER_GET_BY_USER_ID", objCommand);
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

        #region Pending INV
        public Result GetPendingINVReportExcel(string Formid, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Formid", Formid);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_PENDING_INV_TRANSACTION_HISTORY_REPORT_Excel", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPendingINVReport(string Formid, int Rowindex, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Formid", Formid);
                objCommand.Parameters.AddWithValue("@startRowIndex", Rowindex);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_PENDING_INV_TRANSACTION_HISTORY_REPORT", objCommand);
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

        #region Articles Using By Properties

        public Result ArticlesUsingByPropertiesStartupData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_ARTICLES_USING_BY_PROPERTIES_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetArticleUsingByPropertiesReport(int _strRecord, int Warehouse_ID, int Property_ID, int Form_ID, int Is_ExcelDownload)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord;
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.Int).Value = Warehouse_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@Is_Excel_Download", SqlDbType.Int).Value = Is_ExcelDownload;

                rst = objDataBase.FillDataSet("SP_ARTICLES_USING_BY_PROPERTIES_REPORT", objCommand);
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

        public Result GetCerType(int ArmType = 8)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@AMRTypeID", ArmType);
                rst = objDataBase.FillDataSet("SP_AMR_SUB_TYPE_BY_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
    }
}
