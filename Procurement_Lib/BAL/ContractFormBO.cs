using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using Procurement_Lib.DAL;
using Procurement.ProcurementBOL;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace Procurement_Lib.BAL
{
   public class ContractFormBO
   {
       #region Declaration
       ContractFormDO SODO = new ContractFormDO(Connections.Procurement);
        private SystemActivityBusinessObject saBO = new SystemActivityBusinessObject();
         
        private Int64 _Contract_Management_ID;

        public Int64 Contract_Management_ID
            {
                get { return _Contract_Management_ID; }
                set { _Contract_Management_ID = value; }
            }
        private Int64 _Contract_ID;

       public Int64 Contract_ID
            {
                get { return _Contract_ID; }
                set { _Contract_ID = value; }
            }

       private string _Transaction_ID;

       public string Transaction_ID
       {
           get { return _Transaction_ID; }
           set { _Transaction_ID = value; }
       }
       private DateTime _Transaction_Date;

       public DateTime Transaction_Date
       {
           get { return _Transaction_Date; }
           set { _Transaction_Date = value; }
       }
       private string _Source_Ref_No;

       public string Source_Ref_No
       {
           get { return _Source_Ref_No; }
           set { _Source_Ref_No = value; }
       }

       private string _Previous_Contract_ID;

       public string Previous_Contract_ID
       {
           get { return _Previous_Contract_ID; }
           set { _Previous_Contract_ID = value; }
       }
       private Int64 _Supplier_Name;

       public Int64 Supplier_Name
       {
           get { return _Supplier_Name; }
           set { _Supplier_Name = value; }
       }
       private string _Contact_Person;

       public string Contact_Person
       {
           get { return _Contact_Person; }
           set { _Contact_Person = value; }
       }
       private string _Contact_No;

       public string Contact_No
       {
           get { return _Contact_No; }
           set { _Contact_No = value; }
       }
       private string _Email;

       public string Email
       {
           get { return _Email; }
           set { _Email = value; }
       }
       private DateTime _Start_Date;

       public DateTime Start_Date
       {
           get { return _Start_Date; }
           set { _Start_Date = value; }
       }
       private DateTime _End_Date;

       public DateTime End_Date
       {
           get { return _End_Date; }
           set { _End_Date = value; }
       }
       private string _Description;

       public string Description
       {
           get { return _Description; }
           set { _Description = value; }
       }
       private Int16 _Status;

       public Int16 Status
       {
           get { return _Status; }
           set { _Status = value; }
       }
       private Int64 _Prepared_By_ID;

       public Int64 Prepared_By_ID
       {
           get { return _Prepared_By_ID; }
           set { _Prepared_By_ID = value; }
       }
       private DateTime _Prepared_Date;

       public DateTime Prepared_Date
       {
           get { return _Prepared_Date; }
           set { _Prepared_Date = value; }
       }

       private string _ModifiedBy;
       private DateTime _ModifiedDate;
       private string _Approved1By;
       private DateTime _Approved1Date;
       private bool _IsApproved1Approved;
       private string _Approved2By;
       private DateTime _Approved2Date;
       private bool _IsApproved2Approved;
    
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
       public string Approved1By
       {
           get { return _Approved1By; }
           set { _Approved1By = value; }
       }
       public DateTime Approved1Date
       {
           get { return _Approved1Date; }
           set { _Approved1Date = value; }
       }
       public bool IsApproved1Approved
       {
           get { return _IsApproved1Approved; }
           set { _IsApproved1Approved = value; }
       }
       public string Approved2By
       {
           get { return _Approved2By; }
           set { _Approved2By = value; }
       }
       public DateTime Approved2Date
       {
           get { return _Approved2Date; }
           set { _Approved2Date = value; }
       }
       public bool IsApproved2Approved
       {
           get { return _IsApproved2Approved; }
           set { _IsApproved2Approved = value; }
       }
    
         //---Attachment
       private long _ContractAttachmentDetailID;
       private string _Attachment;
       
       #endregion

       #region Properties
                
       #endregion

       #region Contract_Attachment_Property
            public long ContractAttachmentDetailID
            {
                get { return _ContractAttachmentDetailID; }
                set { _ContractAttachmentDetailID = value; }
            }
            //public long ContractAttachmentDetailID
            //    {
            //        get { return _ContractAttachmentDetailID; }
            //        set { _ContractAttachmentDetailID = value; }
            //    }
           
          public string Attachment
                {
                    get { return _Attachment; }
                    set { _Attachment = value; }
                }
       #endregion

       #region Procedure

          public Result GetPurchaseOrderData(string PO_ID)
          {
              return SODO.GetPurchaseOrderData(PO_ID);
          }
          public Result GetContractID(string CF_ID)
          {
              return SODO.GetContractID(CF_ID);
          }
          public Result GetStartUpData()//long EmployeeID
          {
              return SODO.GetStartUpData();
          }
       
          public Result GetItemMasterData(string status)
          {
              return SODO.GetItemMasterData(status);
          }
          public Result GetItemData(string ItemID)
          {
              return SODO.GetItemData(ItemID);
          }
          public Result InsertRecord(DataTable dtSOItemDetail,  DataTable dtSOServiceDetail, string userID, int EmployeeID, int SOFormID, int sentTo, string sentComments)
          {
              ArrayList Params = new ArrayList();
              SqlConnection con = SODO.GetConnection();
              try
              {
                  if (Transaction_Date != null)
                  {
                      Params.Add(new SqlParameter("@Transaction_Date", Transaction_Date));
                  }

                  if (Source_Ref_No != null)
                  {
                      Params.Add(new SqlParameter("@Source_Ref_No", Source_Ref_No));
                  }
                  if (Previous_Contract_ID != null)
                  {
                      Params.Add(new SqlParameter("@Previous_Contract_ID", Previous_Contract_ID));
                  }
                  if (Supplier_Name != null)
                  {
                      Params.Add(new SqlParameter("@Supplier_Name", Supplier_Name));
                  }
                  if (Contact_Person != null)
                  {
                      Params.Add(new SqlParameter("@Contact_Person", Contact_Person));
                  }


                  if (Contact_No != null)
                  {
                      Params.Add(new SqlParameter("@Contact_No", Contact_No));
                  }

                  if (Email != null)
                  {
                      Params.Add(new SqlParameter("@Email", Email));
                  }

                  if (Start_Date != null)
                  {
                      Params.Add(new SqlParameter("@Start_Date", Start_Date));
                  }

                  if (End_Date != null)
                  {
                      Params.Add(new SqlParameter("@End_Date", End_Date));
                  }

                  if (Description != null)
                  {
                      Params.Add(new SqlParameter("@Description", Description));
                  }

                  if (Status != null)
                  {
                      Params.Add(new SqlParameter("@Status", Status));
                  }


                  if (Prepared_By_ID != null)
                  {
                      Params.Add(new SqlParameter("@Prepared_By_ID", Prepared_By_ID));
                  }

                  if (Prepared_Date != null)
                  {
                      Params.Add(new SqlParameter("@Prepared_Date", Prepared_Date));
                  }

                  con.Open();
                  SqlTransaction trans = con.BeginTransaction();
                  Result rst = SODO.InsertMasterRecord(Params, trans);
                  Result rst2 = default(Result);
                  ArrayList detailParams = null;
                  ArrayList detailParams1 = null;
                  if ((bool)rst.IsSuccessful)
                  {
                      foreach (DataRow dr in dtSOItemDetail.Rows)
                      {
                          detailParams = GetDetailParams(Convert.ToInt64(rst.Identity), dr);
                          rst2 = SODO.InsertItemDetailRecord(detailParams, trans);
                          if (!(bool)rst2.IsSuccessful)
                          {
                              trans.Rollback();
                              con.Close();
                              return rst2;
                          }
                      }
                     
                     
                      foreach (DataRow dr3 in dtSOServiceDetail.Rows)
                      {
                          if (dr3[0] != DBNull.Value)
                          {
                              detailParams1 = GetPOServiceDetailParams(Convert.ToInt64(rst.Identity), dr3);
                              rst2 = SODO.InsertSOServiceDetailRecord(detailParams1, trans);
                              if (!(bool)rst2.IsSuccessful)
                              {
                                  trans.Rollback();
                                  con.Close();
                                  return rst2;
                              }
                          }
                      }
                      Result rst1 = new Result();
                      rst1 = saBO.InsertRecord(userID, rst.Identity.ToString(), SOFormID, 1, sentTo, sentComments,"E", 0);
                      if (!(bool)rst1.IsSuccessful)
                      {
                          trans.Rollback();
                          con.Close();
                          return rst1;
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
          private ArrayList GetDetailParams(long SOID, DataRow dr)
          {

              ArrayList @params = new ArrayList();
              @params.Add(new SqlParameter("@Contract_ID", SOID));
              @params.Add(new SqlParameter("@Item_ID", dr["Item_ID"]));
              @params.Add(new SqlParameter("@Branch_ID", dr["Branch_ID"]));
              @params.Add(new SqlParameter("@Quantity", dr["Quantity"]));
              @params.Add(new SqlParameter("@Description", dr["Description"]));
             return @params;
          }
          private ArrayList GetPOServiceDetailParams(long SOID, DataRow dr)
          {

              ArrayList @params = new ArrayList();
              @params.Add(new SqlParameter("@Contract_ID", SOID));
              @params.Add(new SqlParameter("@Branch_ID", dr["Branch_ID"]));
              @params.Add(new SqlParameter("@Service_ID", dr["Service_ID"]));
              @params.Add(new SqlParameter("@Description", dr["Description"]));
              return @params;
          }
          public Result GetData(string Transaction_ID)
          {
              return SODO.GetData(Transaction_ID);
          }
          public Result GetData(long SOID)
          {
              return SODO.GetData(SOID);
          }
          public Result InsertForwardRecord(string userID, string TransID, int FormID, int sentTo, string sentComments)
          {
              return saBO.InsertRecord(userID, TransID, FormID, 17, sentTo, sentComments,"E");
          }
          public Result UpdateRecord(DataTable dtSOItemDetail, DataTable dtSOServiceDetail, string userID, int SOFormID, int sentTo, string sentComments)
          {
              ArrayList Params = new ArrayList();
              SqlConnection con = SODO.GetConnection();
              try
              {
                  if (Contract_Management_ID != null)
                  {
                      Params.Add(new SqlParameter("@Contract_Management_ID", Contract_Management_ID));
                  }
                  //if (Transaction_Date != null)
                  //{
                  //    Params.Add(new SqlParameter("@Transaction_Date", Transaction_Date));
                  //}

                  if (Source_Ref_No != null)
                  {
                      Params.Add(new SqlParameter("@Source_Ref_No", Source_Ref_No));
                  }
                  if (Previous_Contract_ID != null)
                  {
                      Params.Add(new SqlParameter("@Previous_Contract_ID", Previous_Contract_ID));
                  }
                  if (Supplier_Name != null)
                  {
                      Params.Add(new SqlParameter("@Supplier_Name", Supplier_Name));
                  }
                  if (Contact_Person != null)
                  {
                      Params.Add(new SqlParameter("@Contact_Person", Contact_Person));
                  }


                  if (Contact_No != null)
                  {
                      Params.Add(new SqlParameter("@Contact_No", Contact_No));
                  }

                  if (Email != null)
                  {
                      Params.Add(new SqlParameter("@Email", Email));
                  }

                  if (Start_Date != null)
                  {
                      Params.Add(new SqlParameter("@Start_Date", Start_Date));
                  }

                  if (End_Date != null)
                  {
                      Params.Add(new SqlParameter("@End_Date", End_Date));
                  }

                  if (Description != null)
                  {
                      Params.Add(new SqlParameter("@Description", Description));
                  }

                  if (Status != null)
                  {
                      Params.Add(new SqlParameter("@Status", Status));
                  }
                  if (!(this.ModifiedBy == null) & !string.IsNullOrEmpty(ModifiedBy))
                  {
                      Params.Add(new SqlParameter("@Modified_By_ID", ModifiedBy));
                      Params.Add(new SqlParameter("@Modified_Date", DateTime.Now));
                  }
                  if (IsApproved1Approved)
                  {
                      Params.Add(new SqlParameter("@Approved1_By_ID", Approved1By));
                      Params.Add(new SqlParameter("@Approved1_Date", Approved1Date));
                  }
                  if (IsApproved2Approved)
                  {
                      Params.Add(new SqlParameter("@Approved2_By_ID", Approved2By));
                      Params.Add(new SqlParameter("@Approved2_Date", Approved2Date));
                  }
                  //if (IsApproved3Approved)
                  //{
                  //    Params.Add(new SqlParameter("@Approved3_By_ID", Approved3By));
                  //    Params.Add(new SqlParameter("@Approved3_Date", Approved3Date));
                  //}
                  con.Open();
                  SqlTransaction trans = con.BeginTransaction();

                  Result rst = SODO.UpdateMasterRecord(Params, trans);

                  if ((bool)rst.IsSuccessful)
                  {

                      if (this.IsApproved1Approved == false)
                      {
                          Result rst2 = default(Result);
                          ArrayList detailParams = null;

                          ArrayList detailParams2 = null;
                          rst2 = SODO.DeleteSOItemDetail(Contract_Management_ID, trans);
                          if (!(bool)rst2.IsSuccessful)
                          {
                              trans.Rollback();
                              con.Close();
                              return rst2;
                          }
                          foreach (DataRow dr in dtSOItemDetail.Rows)
                          {
                              detailParams = this.GetDetailParams(Contract_Management_ID, dr);
                              rst2 = SODO.InsertItemDetailRecord(detailParams, trans);

                              if (!(bool)rst2.IsSuccessful)
                              {
                                  trans.Rollback();
                                  con.Close();
                                  return rst2;
                              }
                          }
                          rst2 = SODO.DeleteSOServiceDetail(Contract_Management_ID, trans);
                          if (!(bool)rst2.IsSuccessful)
                          {
                              trans.Rollback();
                              con.Close();
                              return rst2;
                          }
                          foreach (DataRow dr3 in dtSOServiceDetail.Rows)
                          {
                              if (dr3[0] != DBNull.Value)
                              {
                                  detailParams2 = GetPOServiceDetailParams(this.Contract_Management_ID, dr3);
                                  rst2 = SODO.InsertSOServiceDetailRecord(detailParams2, trans);
                                  if (!(bool)rst2.IsSuccessful)
                                  {
                                      trans.Rollback();
                                      con.Close();
                                      return rst2;
                                  }
                              }
                          }
                      }
                      rst = ForwardByUserSelection(userID, Contract_Management_ID, SOFormID, sentTo, sentComments);

                      if (!(bool)rst.IsSuccessful)
                      {
                          trans.Rollback();
                          con.Close();
                          return rst;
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
          private Result ForwardByUserSelection(string UserID, long SOID, int FormID, int sentTo, string sentComments)
          {
              if (this.IsApproved1Approved & Approved1By == UserID)
              {
                  return saBO.InsertRecord(Approved1By, Convert.ToString(SOID), FormID, 2, sentTo, sentComments, "E");
              }
              if (this.IsApproved2Approved & Approved2By == UserID)
              {
                  return saBO.InsertRecord(Approved2By, Convert.ToString(SOID), FormID, 3, sentTo, sentComments, "E");
              }
              return saBO.InsertRecord(UserID, Convert.ToString(SOID), FormID, 16, sentTo, sentComments, "E");
          }
          public Result GetAttachmentDetailData(int SOID)
          {
              return SODO.GetAttachmentDetailData(SOID);
          }
          public Result InsertAttachmentRecord()
          {
              ArrayList Params = new ArrayList();

              Params.Add(new SqlParameter("@Contract_ID", this.Contract_ID));
              Params.Add(new SqlParameter("@Attachment", this.Attachment));
              Params.Add(new SqlParameter("@Transaction_ID", this.Transaction_ID));

              return SODO.InsertAttachmentRecord(Params);

          }
          public Result UpdateAttachmentRecord()
          {
              ArrayList Params = new ArrayList();

              Params.Add(new SqlParameter("@Contract_Attachment_Detail_ID", this.ContractAttachmentDetailID));
              Params.Add(new SqlParameter("@Contract_ID", this.Contract_ID));
              return SODO.UpdateAttachmentRecord(Params);

          }
          public Result DeleteAttachmentRecord()
          {
              ArrayList @params = new ArrayList();
              @params.Add(new SqlParameter("@Contract_Attachment_Detail_ID", this.ContractAttachmentDetailID));
              return SODO.DeleteAttachmentRecord(@params);
          }
         
          public Result GetListStartUpData()
          {
              return SODO.GetListStartUpData();
          }
          public Result GetSOList(int _strRecord, int _maxRecord, string _Status, string _SOTransactionID, string _FromDate, string _ToDate, long _TransactionStatus, string _UserID, long Supplier_ID, long Service_ID, string Sorting, string SortingExpression,string Item_ID)
          {
              return SODO.GetSOList(_strRecord, _maxRecord, _Status, _SOTransactionID, _FromDate, _ToDate, _TransactionStatus, _UserID, Supplier_ID, Service_ID, Sorting, SortingExpression, Item_ID);
          }
      

          public Result GetItemDetailData(string sourceTransactionID)
          {
              return SODO.GetItemDetailData(sourceTransactionID);
          }

       #endregion
    }
}
