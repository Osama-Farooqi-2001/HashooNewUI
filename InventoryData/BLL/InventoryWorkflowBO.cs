using InventoryData.DAL;
using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.BLL
{

    public class InventoryWorkflowBO
    {
        InventoryWorkflowDO GPDO = new InventoryWorkflowDO(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        #region Gate Pass Workflow Setup

        private int _GatePassWorkflow_Id;
        private int _Approval_Sequence;
        private int _F_Code;
        private int _Property_Id;
        private int _Form_ID;
        private string _Modified_By;
        private string _Created_By;
        private bool _Is_Active;
        private bool _Is_HOD;
        private bool _Is_LastApproved;
        private bool _Is_Returnable;
        private string _Issue_Type;
        private bool _CheckOut_User;
        private bool _FirstApprove_User;

        public int GatePassWorkflow_Id
        {
            get { return _GatePassWorkflow_Id; }
            set { _GatePassWorkflow_Id = value; }
        }

        public int Approval_Sequence
        {
            get { return _Approval_Sequence; }
            set { _Approval_Sequence = value; }
        }

        public int Functional_Code
        {
            get { return _F_Code; }
            set { _F_Code = value; }
        }

        public int Property_Id
        {
            get { return _Property_Id; }
            set { _Property_Id = value; }
        }

        public int Form_ID
        {
            get { return _Form_ID; }
            set { _Form_ID = value; }
        }

        public string Created_By
        {
            get { return _Created_By; }
            set { _Created_By = value; }
        }

        public string Modified_By
        {
            get { return _Modified_By; }
            set { _Modified_By = value; }
        }

        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }

        public bool Is_HOD
        {
            get { return _Is_HOD; }
            set { _Is_HOD = value; }
        }

        public bool Is_LastApproved
        {
            get { return _Is_LastApproved; }
            set { _Is_LastApproved = value; }
        }

        public bool Is_Returnable
        {
            get { return _Is_Returnable; }
            set { _Is_Returnable = value; }
        }

        public string Issue_Type
        {
            get { return _Issue_Type; }
            set { _Issue_Type = value; }
        }

        public bool IsCheckOutUser
        {
            get { return _CheckOut_User; }
            set { _CheckOut_User = value; }
        }

        public bool IsFirstApproveUser
        {
            get { return _FirstApprove_User; }
            set { _FirstApprove_User = value; }
        }

        public Result GetPropertyData(string UserId)
        {
            return GPDO.GetPropertyData(UserId);
        }

        public Result GetGatePassWorkflowData(int Property_ID, bool? Is_Returnable=null , string Issue_Type ="-1")
        {
            return GPDO.GetGatePassWorkflowData(Property_ID,Is_Returnable, Issue_Type);
        }

        public Result fillddlFunctionalCode(int Property_ID)
        {
            return GPDO.fillddlFunctionalCode(Property_ID);
        }

        public Result UpdateGatePassWorkflowMasterRecord()
        {
            return GPDO.UpdateGatePassWorkflowMasterRecord(GatePassWorkflow_Id, Modified_By, Form_ID, Property_Id, Functional_Code, Approval_Sequence, Is_HOD, Is_LastApproved, Is_Active, Is_Returnable, Issue_Type, IsCheckOutUser, IsFirstApproveUser);
        }

        public Result InsertGatePassWorkflowRecord()
        {
            return GPDO.InsertGatePassWorkflowRecord(Created_By, Form_ID, Property_Id, Functional_Code, Approval_Sequence, Is_HOD, Is_LastApproved, Is_Active, Is_Returnable, Issue_Type, IsCheckOutUser, IsFirstApproveUser);
        }

        #endregion

        #region Payment Advice Workflow Setup

        private int _PaymentAdviceWorkflow_Id;
        private int _PaymentAdvice_Approval_Sequence;
        private int _PaymentAdvice_F_Code;
        private int _PaymentAdvice_Property_Id;
        private int _PaymentAdvice_Form_ID;
        private string _PaymentAdvice_Modified_By;
        private string _PaymentAdvice_Created_By;
        private bool _PaymentAdvice_Is_Active;
        private bool _PaymentAdvice_Is_HOD;
        private bool _PaymentAdvice_Is_LastApproved;
        private bool _PaymentAdvice_Is_Supplier;
        private bool _PaymentAdvice_Is_Editable;

        public int PaymentAdvice_Id
        {
            get { return _PaymentAdviceWorkflow_Id; }
            set { _PaymentAdviceWorkflow_Id = value; }
        }

        public int PaymentAdvice_Approval_Sequence
        {
            get { return _PaymentAdvice_Approval_Sequence; }
            set { _PaymentAdvice_Approval_Sequence = value; }
        }

        public int PaymentAdvice_Functional_Code
        {
            get { return _PaymentAdvice_F_Code; }
            set { _PaymentAdvice_F_Code = value; }
        }

        public int PaymentAdvice_Property_Id
        {
            get { return _PaymentAdvice_Property_Id; }
            set { _PaymentAdvice_Property_Id = value; }
        }

        public int PaymentAdvice_Form_ID
        {
            get { return _PaymentAdvice_Form_ID; }
            set { _PaymentAdvice_Form_ID = value; }
        }

        public string PaymentAdvice_Created_By
        {
            get { return _PaymentAdvice_Created_By; }
            set { _PaymentAdvice_Created_By = value; }
        }

        public string PaymentAdvice_Modified_By
        {
            get { return _PaymentAdvice_Modified_By; }
            set { _PaymentAdvice_Modified_By = value; }
        }

        public bool PaymentAdvice_Is_Active
        {
            get { return _PaymentAdvice_Is_Active; }
            set { _PaymentAdvice_Is_Active = value; }
        }

        public bool PaymentAdvice_Is_HOD
        {
            get { return _PaymentAdvice_Is_HOD; }
            set { _PaymentAdvice_Is_HOD = value; }
        }

        public bool PaymentAdvice_Is_LastApproved
        {
            get { return _PaymentAdvice_Is_LastApproved; }
            set { _PaymentAdvice_Is_LastApproved = value; }
        }

        public bool PaymentAdvice_Is_Supplier
        {
            get { return _PaymentAdvice_Is_Supplier; }
            set { _PaymentAdvice_Is_Supplier = value; }
        }

        public bool PaymentAdvice_Is_Editable
        {
            get { return _PaymentAdvice_Is_Editable; }
            set { _PaymentAdvice_Is_Editable = value; }
        }

        public Result GetPaymentAdviceWorkflowData(int Payment_Advice_Property_ID)
        {
            return GPDO.GetPaymentAdviceWorkflowData(Payment_Advice_Property_ID);
        }

        public Result InsertPaymentAdviceWorkflowRecord()
        {
            return GPDO.InsertPaymentAdviceWorkflowRecord(PaymentAdvice_Created_By, PaymentAdvice_Form_ID, PaymentAdvice_Property_Id, PaymentAdvice_Functional_Code, PaymentAdvice_Approval_Sequence, PaymentAdvice_Is_HOD, PaymentAdvice_Is_LastApproved, PaymentAdvice_Is_Active, PaymentAdvice_Is_Supplier, PaymentAdvice_Is_Editable);
        }

        public Result UpdatePaymentAdviceWorkflowMasterRecord()
        {
            return GPDO.UpdatePaymentAdviceWorkflowMasterRecord(PaymentAdvice_Id, PaymentAdvice_Modified_By, PaymentAdvice_Form_ID, PaymentAdvice_Property_Id, PaymentAdvice_Functional_Code, PaymentAdvice_Approval_Sequence, PaymentAdvice_Is_HOD, PaymentAdvice_Is_LastApproved, PaymentAdvice_Is_Active, PaymentAdvice_Is_Supplier, PaymentAdvice_Is_Editable);
        }

        #endregion

        #region Article Opening Workflow Setup

        private int _ArticleWorkflow_Id;
        private int _Article_Approval_Sequence;
        private int _Article_Property_Id;
        private int _Article_Employee_ID;
        private int _Article_Category_ID;
        private string _Article_Modified_By;
        private string _Article_Created_By;
        private bool _Article_Is_Active;
        private bool _Article_Is_LastApproved;
        private bool _Article_Is_HO_Authority;
        private bool _Article_Is_Editable;

        public int ArticleWorkflow_Id
        {
            get { return _ArticleWorkflow_Id; }
            set { _ArticleWorkflow_Id = value; }
        }

        public int Article_Approval_Sequence
        {
            get { return _Article_Approval_Sequence; }
            set { _Article_Approval_Sequence = value; }
        }

        public int Article_Property_Id
        {
            get { return _Article_Property_Id; }
            set { _Article_Property_Id = value; }
        }

        public int Article_Employee_ID
        {
            get { return _Article_Employee_ID; }
            set { _Article_Employee_ID = value; }
        }

        public int Article_Category_ID
        {
            get { return _Article_Category_ID; }
            set { _Article_Category_ID = value; }
        }

        public string Article_Created_By
        {
            get { return _Article_Created_By; }
            set { _Article_Created_By = value; }
        }

        public string Article_Modified_By
        {
            get { return _Article_Modified_By; }
            set { _Article_Modified_By = value; }
        }

        public bool Article_Is_Active
        {
            get { return _Article_Is_Active; }
            set { _Article_Is_Active = value; }
        }

        public bool Article_Is_LastApproved
        {
            get { return _Article_Is_LastApproved; }
            set { _Article_Is_LastApproved = value; }
        }

        public bool Article_Is_HO_Authority
        {
            get { return _Article_Is_HO_Authority; }
            set { _Article_Is_HO_Authority = value; }
        }

        public bool Article_Is_Editable
        {
            get { return _Article_Is_Editable; }
            set { _Article_Is_Editable = value; }
        }

        public Result fillEmployeeData(bool IsHoAuthority, int Property_ID)
        {
            return GPDO.fillEmployeeData(IsHoAuthority, Property_ID);
        }

        public Result GetOverGroupCategoryData()
        {
            return GPDO.GetOverGroupCategoryData();
        }

        public Result GetArticleflowData(int ArticleOpeningProperty_ID, int Category_ID, int Employee_ID)
        {
            return GPDO.GetArticleflowData(ArticleOpeningProperty_ID, Category_ID, Employee_ID);
        }

        public Result InsertArticleWorkflowRecord()
        {
            return GPDO.InsertArticleWorkflowRecord(Article_Created_By, Article_Property_Id, Article_Employee_ID, Article_Approval_Sequence, Article_Is_LastApproved, Article_Is_Active, Article_Category_ID, Article_Is_Editable, Article_Is_HO_Authority);
        }

        public Result UpdateArticleWorkflowMasterRecord()
        {
            return GPDO.UpdateArticleWorkflowMasterRecord(ArticleWorkflow_Id, Article_Modified_By, Article_Property_Id, Article_Employee_ID, Article_Approval_Sequence, Article_Is_LastApproved, Article_Is_Active, Article_Category_ID, Article_Is_Editable, Article_Is_HO_Authority);
        }

        #endregion
    }
}
