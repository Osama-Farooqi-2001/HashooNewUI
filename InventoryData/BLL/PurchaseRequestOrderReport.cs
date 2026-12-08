using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using InventoryData.DAL;
using System.IO;
using System.Globalization;
using System.Web;

namespace InventoryData.BLL
{
    public class PurchaseRequestReportBAL
    {
        #region Declaration

        PurchaseRequestReportDAL ACDO = new PurchaseRequestReportDAL(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        #endregion

        #region Procedure

        public Result GetStartUpReportData(int Employee_ID)
        {
            return ACDO.GetStartUpReportData(Employee_ID);
        }

        public Result GetStartUpPOReportData(int Employee_ID)
        {
            return ACDO.GetStartUpPOReportData(Employee_ID);
        }

        public Result GetCrrBranchPerparedBy(int SelectedBranch, int mode)
        {
            return ACDO.GetCrrBranchPerparedBy(SelectedBranch, mode);
        }

        public Result ItemPopup(string Item_ID, int Form_ID, int Row_Index, int Property_ID)
        {
            return ACDO.ItemPopup(Item_ID, Form_ID, Row_Index, Property_ID);
        }

        public Result ItemPopupPO(string Item_ID, int Form_ID, int Row_Index, int Property_ID)
        {
            return ACDO.ItemPopupPO(Item_ID, Form_ID, Row_Index, Property_ID);
        }

        public Result ItemPopupSearch(string Item_ID)
        {
            return ACDO.ItemPopupSearch(Item_ID);
        }

        public Result ItemPopupSearchPO(string Item_ID)
        {
            return ACDO.ItemPopupSearch(Item_ID);
        }

        public Result GetPRReport(string PreparedBy, string FromDate, string ToDate, string Department_ID, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string IsClosed, string Status_ID, string PRID, string POGenerated, int ShowItems, int startReceord, string OverGroup, string ItemGroup, int cerType = 0)
        {
            return ACDO.GetPRReport(PreparedBy, FromDate, ToDate, Department_ID, Property_ID, Budgeted, Catalogue, ExpenditureType, PRType, LastApproved, Item, SentTo, Category, PendingAction, IsClosed, Status_ID, PRID, POGenerated, ShowItems, startReceord, OverGroup, ItemGroup, cerType);
        }

        public Result GetPRReportExcel(string PreparedBy, string FromDate, string ToDate, string Department_ID, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string IsClosed, string Status_ID, string PRID, string POGenerated, int ShowItems, string OverGroup, string ItemGroup, int cerType = 0)
        {
            return ACDO.GetPRReportExcel(PreparedBy, FromDate, ToDate, Department_ID, Property_ID, Budgeted, Catalogue, ExpenditureType, PRType, LastApproved, Item, SentTo, Category, PendingAction, IsClosed, Status_ID, PRID, POGenerated, ShowItems, OverGroup, ItemGroup, cerType);
        }

        public Result GetPOReport(string PreparedBy, string FromDate, string ToDate, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string PendingAction, string Supplier, string IsClosed, string POID, string Status, int ShowItems, int startReceord, string OverGroup, string MajorGroup, string ItemGroup, string POPreparedFor, int SelectedEmployeeBranchId, int cerType = 0, string RfqNo = "", string RfqDate = "", string DeliveryTerm = "", string DeliveryDate = "", string RfqType = "", string CompetitiveBidding = "", string PaymentTerms = "", int IsMCPO = -1)
        {
            return ACDO.GetPOReport(PreparedBy, FromDate, ToDate, Property_ID, Budgeted, Catalogue, ExpenditureType, PRType, LastApproved, Item, SentTo, PendingAction, Supplier, IsClosed, POID, Status, ShowItems, startReceord, OverGroup, MajorGroup, ItemGroup, POPreparedFor, SelectedEmployeeBranchId, cerType, RfqNo, RfqDate, DeliveryTerm, DeliveryDate, RfqType, CompetitiveBidding, PaymentTerms, IsMCPO);
        }

        public Result GetPOReportExcel(string PreparedBy, string FromDate, string ToDate, string Property_ID, string Budgeted, string Catalogue, string ExpenditureType, string PRType, string LastApproved, string Item, string SentTo, string PendingAction, string Supplier, string IsClosed, string POID, string Status, int ShowItems, string OverGroup, string MajorGroup, string ItemGroup, string POPreparedFor, int SelectedEmployeeBranchId, int cerType = 0, string RfqNo = "", string RfqDate = "", string DeliveryTerm = "", string DeliveryDate = "", string RfqType = "", string CompetitiveBidding = "", string PaymentTerms = "", int IsMCPO = -1)
        {
            return ACDO.GetPOReportExcel(PreparedBy, FromDate, ToDate, Property_ID, Budgeted, Catalogue, ExpenditureType, PRType, LastApproved, Item, SentTo, PendingAction, Supplier, IsClosed, POID, Status, ShowItems, OverGroup, MajorGroup, ItemGroup, POPreparedFor, SelectedEmployeeBranchId, cerType, RfqNo, RfqDate, DeliveryTerm, DeliveryDate, RfqType, CompetitiveBidding, PaymentTerms, IsMCPO);
        }

        #endregion

        #region PRApprovalHistoryReport
        public Result GetStartUpPRApprovalHistoryReportData()
        {
            return ACDO.GetStartUpPRApprovalHistoryReportData();
        }
        public Result GetPRApprovalHistoryReport(string PreparedBy, string FromDate, string ToDate)
        {
            return ACDO.GetPRApprovalHistoryReport(PreparedBy, FromDate, ToDate);
        }

        #endregion

        #region POApprovalHistoryReport

        public Result GetStartUpPOApprovalHistoryReportData()
        {
            return ACDO.GetStartUpPOApprovalHistoryReportData();
        }
        public Result GetPOApprovalHistoryReport(string PreparedBy, string FromDate, string ToDate)
        {
            return ACDO.GetPOApprovalHistoryReport(PreparedBy, FromDate, ToDate);
        }
        #endregion

        #region Article Consumption

        public Result GetStartUpConsumptionReportData(string username)
        {
            return ACDO.GetStartUpConsumptionReportData(username);
        }

        public Result GetWarehouseByPropertyID(int Property_ID)
        {
            return ACDO.GetWarehouseByPropertyID(Property_ID);
        }

        public Result GetConsumptionReport(string FromDate, string ToDate, string Categoryid, string departmentid, string warehouseid, int _strRecord, int Property_ID)
        {
            return ACDO.GetConsumptionReport(FromDate, ToDate, Categoryid, departmentid, warehouseid, _strRecord, Property_ID);
        }

        public Result GetConsumptionExportExcelReport(string FromDate, string ToDate, string Categoryid, string departmentid, string warehouseid, int Property_ID)
        {
            return ACDO.GetConsumptionExportExcelReport(FromDate, ToDate, Categoryid, departmentid, warehouseid, Property_ID);
        }

        public Result GetConsumptionArticleExportExcelReport(string FromDate, string ToDate, string Warehouse_ID, string Department_IDs, string Segment_ID, string Sub_Segment, string MajorGroupCategory_ID, int ShowSegmentDetails, int Property_ID)
        {
            return ACDO.GetConsumptionArticleExportExcelReport(FromDate, ToDate, Warehouse_ID, Department_IDs, Segment_ID, Sub_Segment, MajorGroupCategory_ID, ShowSegmentDetails, Property_ID);
        }

        //public Result GetConsumptionArticleReport(string FromDate, string ToDate, string Warehouse_ID, string Department_IDs, string Segment_ID, string Sub_Segment, string MajorGroupCategory_ID, int _strRecord)
        //{
        //    return ACDO.GetConsumptionArticleReport(FromDate, ToDate, Warehouse_ID, Department_IDs, Segment_ID, Sub_Segment, MajorGroupCategory_ID, _strRecord);
        //}

        public Result GetConsumptionArticleReport(string FromDate, string ToDate, string Warehouse_ID, string Department_IDs, string Segment_ID, string Sub_Segment, string MajorGroupCategory_ID, int _strRecord, int ShowSegmentDetails, int Property_ID)
        {
            return ACDO.GetConsumptionArticleReport(FromDate, ToDate, Warehouse_ID, Department_IDs, Segment_ID, Sub_Segment, MajorGroupCategory_ID, _strRecord, ShowSegmentDetails, Property_ID);
        }


        #endregion

        #region Stock Report

        public Result GetStartUpStockDetailsReportData(string username)
        {
            return ACDO.GetStartUpStockDetailsReportData(username);
        }

        public Result GetCategoryitem(string categoryid)
        {
            return ACDO.GetCategoryitem(categoryid);
        }

        public Result GetSDReport(int _strRecord, int _maxRecord, string Categoryid, string itemid, string warehouseid, string FromDate, string ToDate)
        {
            return ACDO.GetSDReport(_strRecord, _maxRecord, Categoryid, itemid, warehouseid, FromDate, ToDate);
        }

        public Result GetSDExcelReport(string Categoryid, string itemid, string warehouseid, string FromDate, string ToDate)
        {
            return ACDO.GetSDExcelReport(Categoryid, itemid, warehouseid, FromDate, ToDate);
        }

        #endregion

        #region Transaction History Report

        public Result getItemHistory(string Transction, string WarehouseID, string DocumentTRID, string Segment, string itemid, string Serialno, string FromDate, string ToDate, string CategoryID, int Property_ID)
        {
            return ACDO.getItemHistory(Transction, WarehouseID, DocumentTRID, Segment, itemid, Serialno, FromDate, ToDate, CategoryID, Property_ID);
        }

        #endregion

        #region Department Stock/Transfer Report

        public Result GetStartUpDepartmentStockReportData(string username)
        {
            return ACDO.GetStartUpDepartmentStockReportData(username);
        }

        public Result GetDepartmentStockTransferReport(int Form_ID, string FromDate, string ToDate, int Property_ID, int Closed, int FromCostCentre_ID, int ToCostCentre_ID, int MajorGroupCategory_ID, int _strRecord, int Store_ID)
        {
            return ACDO.GetDepartmentStockTransferReport(Form_ID, FromDate, ToDate, Property_ID, Closed, FromCostCentre_ID, ToCostCentre_ID, MajorGroupCategory_ID, _strRecord, Store_ID);
        }

        public Result GetDepartmentStockTransferReportExcel(int Form_ID, string FromDate, string ToDate, int Property_ID, int Closed, int FromCostCentre_ID, int ToCostCentre_ID, int MajorGroupCategory_ID, int Store_ID)
        {
            return ACDO.GetDepartmentStockTransferReportExcel(Form_ID, FromDate, ToDate, Property_ID, Closed, FromCostCentre_ID, ToCostCentre_ID, MajorGroupCategory_ID, Store_ID);
        }

        public Result GetFoodBeveragesByPropertyID(int Property_ID)
        {
            return ACDO.GetFoodBeveragesByPropertyID(Property_ID);
        }

        #endregion

        #region Price Comparison
        public Result Loadstrtup(string User_ID)
        {
            return ACDO.Loadstrtup(User_ID);
        }
        public Result GetPriceComparisonReport(int categoryid, int Rowindex, int pagesize, string FromDate, string ToDate, int Property_ID)
        {
            return ACDO.GetPriceComparisonReport(categoryid, Rowindex, pagesize, FromDate, ToDate, Property_ID);
        }

        public Result GetPriceComparisonReportExcel(int categoryid, string FromDate, string ToDate, int Property_ID)
        {
            return ACDO.GetPriceComparisonReportExcel(categoryid, FromDate, ToDate, Property_ID);
        }
        #endregion

        #region Slow Moving
        public Result GetCategoryData(int Root_Category_ID)
        {
            return ACDO.GetCategoryData(Root_Category_ID);
        }

        public Result GetPropertyData(string User_ID)
        {
            return ACDO.GetPropertyData(User_ID);
        }

        public Result GetSlowMovingReport(int categoryid, int Rowindex, string FromDate, int Property_ID)
        {
            return ACDO.GetSlowMovingReport(categoryid, Rowindex, FromDate, Property_ID);
        }

        public Result GetSlowMovingReportExcel(int categoryid, string FromDate, int Property_ID)
        {
            return ACDO.GetSlowMovingReportExcel(categoryid, FromDate, Property_ID);
        }
        #endregion

        #region Pending INV
        public Result GetPendingINVReport(string Formid, int Rowindex, int Property_ID)
        {
            return ACDO.GetPendingINVReport(Formid, Rowindex, Property_ID);
        }
        public Result GetPendingINVReportExcel(string Formid, int Property_ID)
        {
            return ACDO.GetPendingINVReportExcel(Formid, Property_ID);
        }

        #endregion

        #region Articles Using By Properties
        public Result ArticlesUsingByPropertiesStartupData()
        {
            return ACDO.ArticlesUsingByPropertiesStartupData();
        }
        public Result GetArticleUsingByPropertiesReport(int _strRecord, int Warehouse_ID, int Property_ID, int Form_ID, int Is_ExcelDownload)
        {
            return ACDO.GetArticleUsingByPropertiesReport(_strRecord, Warehouse_ID, Property_ID, Form_ID, Is_ExcelDownload);
        }
        #endregion

        #region GetCerType
        public Result GetCerType(int ArmType = 8)
        {
            return ACDO.GetCerType(ArmType);
        }
        #endregion
    }
}
