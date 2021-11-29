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
    public class CatalogBO
    {
        #region declaration
        CatalogDO ACDO = new CatalogDO(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        private long _Catalog_ID;

        public long CatalogID
        {
            get { return _Catalog_ID; }
            set { _Catalog_ID = value; }
        }

        private string _Catalog_Title;

        public string CatalogTitle
        {
            get { return _Catalog_Title; }
            set { _Catalog_Title = value; }
        }

        private long _Supplier_ID;

        public long SupplierID
        {
            get { return _Supplier_ID; }
            set { _Supplier_ID = value; }
        }

        private string _Quotation_ID;

        public string QuotationID
        {
            get { return _Quotation_ID; }
            set { _Quotation_ID = value; }
        }

        private bool _IsActive;

        public bool IsActive
        {
            get { return _IsActive; }
            set { _IsActive = value; }
        }


        private string _PreparedBy;
        private DateTime _PreparedDate;
        private string _ModifiedBy;
        private DateTime _ModifiedDate;
        private string _SelectedBranches;
        private string _Comments;
        private DateTime? _ValidityDate;
        private DateTime? _EffectiveDate;
        private string _DeactivationReason;
        public string SelectedBranches
        {
            get { return _SelectedBranches; }
            set { _SelectedBranches = value; }
        }

        public string Comments
        {
            get { return _Comments; }
            set { _Comments = value; }
        }

        public DateTime? ValidityDate
        {
            get { return _ValidityDate; }
            set { _ValidityDate = value; }
        }

        public DateTime? EffectiveDate
        {
            get { return _EffectiveDate; }
            set { _EffectiveDate = value; }
        }
        public string PreparedBy
        {
            get { return _PreparedBy; }
            set { _PreparedBy = value; }
        }
        public DateTime PreparedDate
        {
            get { return _PreparedDate; }
            set { _PreparedDate = value; }
        }
        public string ModifiedBy
        {
            get { return _ModifiedBy; }
            set { _ModifiedBy = value; }
        }
        public DateTime ModifiedDate
        {
            get { return _ModifiedDate; }
            set { _ModifiedDate = value; }
        }

        private long _Catalog_Item_Detail_ID;

        public long CatalogItemDetailID
        {
            get { return _Catalog_Item_Detail_ID; }
            set { _Catalog_Item_Detail_ID = value; }
        }

        private string _ItemID;

        public string ItemID
        {
            get { return _ItemID; }
            set { _ItemID = value; }
        }

        private string _ItemDescription;

        public string ItemDescription
        {
            get { return _ItemDescription; }
            set { _ItemDescription = value; }
        }

        private Double _UnitPrice;

        public Double UnitPrice
        {
            get { return _UnitPrice; }
            set { _UnitPrice = value; }
        }

        private int _days;

        public int Days
        {
            get { return _days; }
            set { _days = value; }
        }

        private bool _ItemisActive;
        public bool ItemIsActive
        {
            get { return _ItemisActive; }
            set { _ItemisActive = value; }
        }

        #endregion

        #region Procedure

        //public Result InsertRecord()
        //{
        //    ArrayList Params = new ArrayList();
        //    SqlConnection con = SODO.GetConnection();


        //}

        public Result InsertRecord(string UserName, DataTable AttachmentDetailTable, DataTable ItemDetailGrid)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                var Detail = new SqlParameter("@AttachmentDetail", AttachmentDetailTable);
                Detail.SqlDbType = SqlDbType.Structured;

                var ItemDetail = new SqlParameter("@ItemDetails", ItemDetailGrid);
                ItemDetail.SqlDbType = SqlDbType.Structured;

                Params.Add(new SqlParameter("@Catalog_Title", CatalogTitle));
                Params.Add(new SqlParameter("@Supplier_ID", SupplierID));
                Params.Add(new SqlParameter("@Quotation_ID", QuotationID));
                Params.Add(new SqlParameter("@Prepared_By_ID", PreparedBy));
                Params.Add(new SqlParameter("@Prepared_Date", PreparedDate));
                Params.Add(new SqlParameter("@Is_Active", IsActive));
                Params.Add(new SqlParameter("@Branches", SelectedBranches));
                Params.Add(new SqlParameter("@Comments", Comments));
                Params.Add(new SqlParameter("@ValidityDate", ValidityDate));
                Params.Add(new SqlParameter("@Effective_Date", EffectiveDate));
                Params.Add(new SqlParameter("@CreatedbyID", UserName));
                Params.Add(Detail);
                Params.Add(ItemDetail);
                con.Open();


                Result rst = ACDO.InsertRecord(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {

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

        //public string InsertRecord()
        //{
        //    ArrayList data = new ArrayList();
        //    string _RetVal = null;
        //    SqlCommand objCommand = new SqlCommand();
        //    try
        //    {
        //        data.Add(CatalogTitle);
        //        data.Add(SupplierID);
        //        data.Add(QuotationID);

        //        data.Add(PreparedBy);
        //        data.Add(PreparedDate);
        //        data.Add(IsActive);

        //        _RetVal = ACDO.InsertRecord(data);

        //        return _RetVal;

        //    }
        //    catch (Exception ex)
        //    {
        //     return ex.ToString();
        //    }
        //    finally
        //    {
        //        objCommand = null;
        //    }

        //}

        public string UpdateRecord(string UserName, DataTable AttachmentDetailTable, DataTable ItemDetails)
        {
            ArrayList data = new ArrayList();

            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();

            try
            {


                data.Add(CatalogID);
                data.Add(CatalogTitle);
                data.Add(SupplierID);
                data.Add(QuotationID);

                data.Add(ModifiedBy);
                data.Add(ModifiedDate);
                data.Add(IsActive);
                data.Add(SelectedBranches);
                data.Add(Comments);
                data.Add(ValidityDate);
                data.Add(EffectiveDate);
                _RetVal = ACDO.UpdateRecord(data, AttachmentDetailTable, ItemDetails);

                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result GetStartUpData()
        {
            return ACDO.GetStartUpData();
        }

        public Result GetddlBranches(int CompanyId)
        {
            return ACDO.GetddlBranches(CompanyId);
        }

        private Int64 _ModifiedByIDDetail;
        public Int64 ModifiedByIDDetail
        {
            get { return _ModifiedByIDDetail; }
            set { _ModifiedByIDDetail = value; }
        }

        private Int64 _PreparedByIDDetail;
        public Int64 PreparedByIDDetail
        {
            get { return _PreparedByIDDetail; }
            set { _PreparedByIDDetail = value; }
        }

        public string DeactivationReason
        {
            get { return _DeactivationReason; }
            set { _DeactivationReason = value; }
        }

        public Result InsertItemCatalogDetailRecord()
        {

            ArrayList Params = new ArrayList();
            Params.Add(new SqlParameter("@Catalog_ID", this.CatalogID));
            Params.Add(new SqlParameter("@Item_ID", this.ItemID));
            Params.Add(new SqlParameter("@Description", this.ItemDescription));
            Params.Add(new SqlParameter("@Unit_Price", this.UnitPrice));
            Params.Add(new SqlParameter("@Days", this.Days));
            Params.Add(new SqlParameter("@ItemIsActive", ItemIsActive));
            Params.Add(new SqlParameter("@PreparedByID", PreparedByIDDetail));
            Params.Add(new SqlParameter("@DeactivationReason", DeactivationReason));
            return ACDO.InsertItemCatalogDetailRecord(Params);
        }

        public Result DeleteCatalogItemDetailRecord()
        {
            ArrayList @params = new ArrayList();

            @params.Add(new SqlParameter("@Catalog_Item_Detail_ID", this.CatalogItemDetailID));

            return ACDO.DeleteCatalogItemDetailRecord(@params);

        }

        //public Result GetCatalogItemDetailData(long Catalog_ID)
        //{
        //    return ACDO.GetCatalogItemDetailData(Catalog_ID);
        //}

        public Result GetCatalogMasterData(string _CatalogTitle, int Employee_ID)
        {
            return ACDO.GetCatalogMasterData(_CatalogTitle, Employee_ID);
        }

        public Result GetCatalogItemDetailData(long Catalog_ID)
        {
            return ACDO.GetCatalogItemDetailData(Catalog_ID);
        }

        public Result GetValidDateValue(DateTime EffectiveDate, string ItemID, DateTime ValidityDate, string Branch_Id, int Supplier_ID)
        {
            return ACDO.GetValidDateValue(EffectiveDate, ItemID, ValidityDate, Branch_Id, Supplier_ID);
        }


        public Result GetCatalogMappingData(int Catalog_ID, int Company_ID)
        {
            return ACDO.GetCatalogMappingData(Catalog_ID, Company_ID);
        }

        public Result GetItemMasterData(string status)
        {
            return ACDO.GetItemMasterData(status);
        }

        public Result GetStartUpReportData(int Employee_ID)
        {
            return ACDO.GetStartUpReportData(Employee_ID);
        }

        public Result GetCatalogByBranch(string Property_ID)
        {
            return ACDO.GetCatalogByBranch(Property_ID);
        }

        public Result GetCBReport(string _Catalog, long _SupplierID, int Employee_ID, int Property_ID, string EffectiveDate_From, string EffectiveDate_To, string Validity_From, string Validity_To, string quoute_ref, string BPO_ID, string CatalogueActive, string Item_ID, string ExpiredValid, string ValidityDate)
        {
            return ACDO.GetCBReport(_Catalog, _SupplierID, Employee_ID, Property_ID, EffectiveDate_From, EffectiveDate_To, Validity_From, Validity_To, quoute_ref, BPO_ID, CatalogueActive, Item_ID, ExpiredValid, ValidityDate);
        }

        public Result UpdateCatalogItemDetailRecord()
        {
            ArrayList @params = new ArrayList();

            @params.Add(new SqlParameter("@Catalog_Item_Detail_ID", this.CatalogItemDetailID));
            @params.Add(new SqlParameter("@ItemIsActive", this.ItemIsActive));
            @params.Add(new SqlParameter("@Days", this.Days));
            @params.Add(new SqlParameter("@ModifiedByID", ModifiedByIDDetail));

            return ACDO.UpdateCatalogItemDetailRecord(@params);

        }

        #endregion
    }
}
