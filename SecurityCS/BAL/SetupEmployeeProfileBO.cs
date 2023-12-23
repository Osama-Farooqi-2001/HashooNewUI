using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Data.SqlClient;

namespace SecurityCS.BAL
{
    public class SetupEmployeeProfileBO
    {
        #region Declaration
        private Int64 _Employee_ID;
        private string _First_Name;
        private string _Middle_Name;
        private string _Last_Name;
        private string _Father_Name;
        private string _Address1;
        private string _Address2;
        private string _Phone_No;
        private string _Mobile_No;
        private string _Created_By_ID;
        private DateTime _Created_Date;
        private string _Modified_By_ID;
        private DateTime _Modified_Date;
        private string _Email;
        private Byte _IsActive;
        private Byte _IsLocked;
        private string _City;
        private string _CRC_Code;
        private long _Branch_Id;
        private Int64 _Department_Detail_ID = 1;
        private string _Designation;
        private Int64 _Root_Employee_ID;
        private Int64 _Secondary_Root_Employee_ID;
        private string _Group_Level;
        private string _Grade;
        private Int64 _Employment_Status_ID = 5;
        private Int64 _Company_ID;
        private Int64 _FCode;
        private Int64 _Department_Id;
        private string _Catalog_Property;
        private Boolean _Is_HOD;
        private int _Role_ID;
        #endregion

        #region Properties
        public Boolean Is_HOD
        {
            get { return _Is_HOD; }
            set { _Is_HOD = value; }
        }
        public string Catalog_Property
        {
            get { return _Catalog_Property; }
            set { _Catalog_Property = value; }
        }
        public Int64 Employee_ID
        {
            get { return _Employee_ID; }
            set { _Employee_ID = value; }
        }

        public int Role_ID
        {
            get { return _Role_ID; }
            set { _Role_ID = value; }
        }

        public string First_Name
        {
            get { return _First_Name; }
            set { _First_Name = value; }
        }
        public string Middle_Name
        {
            get { return _Middle_Name; }
            set { _Middle_Name = value; }
        }
        public string Last_Name
        {
            get { return _Last_Name; }
            set { _Last_Name = value; }
        }
        public string Father_Name
        {
            get { return _Father_Name; }
            set { _Father_Name = value; }
        }
        public string Address1
        {
            get { return _Address1; }
            set { _Address1 = value; }
        }
        public string Address2
        {
            get { return _Address2; }
            set { _Address2 = value; }
        }
        public string Phone_No
        {
            get { return _Phone_No; }
            set { _Phone_No = value; }
        }
        public string Mobile_No
        {
            get { return _Mobile_No; }
            set { _Mobile_No = value; }
        }
        public string Created_By_ID
        {
            get { return _Created_By_ID; }
            set { _Created_By_ID = value; }
        }
        public DateTime Created_Date
        {
            get { return _Created_Date; }
            set { _Created_Date = value; }
        }
        public string Modified_By_ID
        {
            get { return _Modified_By_ID; }
            set { _Modified_By_ID = value; }
        }
        public DateTime Modified_Date
        {
            get { return _Modified_Date; }
            set { _Modified_Date = value; }
        }
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        public Byte IsActive
        {
            get { return _IsActive; }
            set { _IsActive = value; }
        }
        public Byte IsLocked
        {
            get { return _IsLocked; }
            set { _IsLocked = value; }
        }
        public string City
        {
            get { return _City; }
            set { _City = value; }
        }
        public string CRC_Code
        {
            get { return _CRC_Code; }
            set { _CRC_Code = value; }
        }
        public long Branch_Id
        {
            get { return _Branch_Id; }
            set { _Branch_Id = value; }
        }
        public Int64 Department_Detail_ID
        {
            get { return _Department_Detail_ID; }
            set { _Department_Detail_ID = value; }
        }
        public string Designation
        {
            get { return _Designation; }
            set { _Designation = value; }
        }
        public Int64 Root_Employee_ID
        {
            get { return _Root_Employee_ID; }
            set { _Root_Employee_ID = value; }        
        }

        public Int64 Secondary_Root_Employee_ID
        {
            get { return _Secondary_Root_Employee_ID; }
            set { _Secondary_Root_Employee_ID = value; }
        }

        public string Group_Level
        {
            get { return _Group_Level; }
            set { _Group_Level = value; }
        }
        public string Grade
        {
            get { return _Grade; }
            set { _Grade = value; }
        }
        public Int64 Employment_Status_ID
        {
            get { return _Employment_Status_ID; }
            set { _Employment_Status_ID = value; }
        }
        public Int64 Company_ID
        {
            get { return _Company_ID; }
            set { _Company_ID = value; }
        }
        public Int64 FCode
        {
            get { return _FCode; }
            set { _FCode = value; }
        }
        public Int64 Department_Id
        {
            get { return _Department_Id; }
            set { _Department_Id = value; }
        }
        #endregion

        SetupEmployeeProfileDO SEP = new SetupEmployeeProfileDO(Connections.SECURITY);

        #region Procedure
        public Result GetStartupData(int CompanyId)
        {
            return SEP.SEPStartUpData(CompanyId);
        }

        public Result FillddlProperty()
        {
            return SEP.FillddlProperty();
        }

        public Result GetDesignation(Int64 Fcode)
        {
            return SEP.GetDesignation(Fcode);
        }

        public string InsertRecord()
        {
            ArrayList data = new ArrayList();
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                data.Add(Employee_ID);
                data.Add(First_Name);
                data.Add(Middle_Name);
                data.Add(Last_Name);
                data.Add(Father_Name);
                data.Add(Address1);
                data.Add(Address2);
                data.Add(Phone_No);
                data.Add(Mobile_No);
                data.Add(Created_By_ID);
                data.Add(Created_Date);
                data.Add(Email);
                data.Add(IsActive);                
                data.Add(City);
                data.Add(CRC_Code);
                data.Add(Branch_Id);
                data.Add(Department_Detail_ID);
                data.Add(Designation);
                data.Add(Root_Employee_ID);
                data.Add(Secondary_Root_Employee_ID);
                data.Add(Group_Level);
                data.Add(Grade);
                data.Add(Employment_Status_ID);
                data.Add(Company_ID);
                data.Add(FCode);
                data.Add(Department_Id);
                data.Add(Catalog_Property);
                data.Add(Is_HOD);
                _RetVal = SEP.InsertEmployeeProfileRecord(data);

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

        public string UpdateRecord()
        {
            ArrayList data = new ArrayList();
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                data.Add(Employee_ID);
                data.Add(First_Name);
                data.Add(Middle_Name);
                data.Add(Last_Name);
                data.Add(Father_Name);
                data.Add(Address1);
                data.Add(Address2);
                data.Add(Phone_No);
                data.Add(Mobile_No);
                data.Add(Modified_By_ID);
                data.Add(Modified_Date);
                data.Add(Email);
                data.Add(IsActive);
                data.Add(IsLocked);
                data.Add(City);
                data.Add(CRC_Code);
                data.Add(Branch_Id);
                data.Add(Designation);
                data.Add(Root_Employee_ID);
                data.Add(Secondary_Root_Employee_ID);
                data.Add(Group_Level);
                data.Add(Grade);
                data.Add(FCode);
                data.Add(Department_Id);
                data.Add(Catalog_Property);
                data.Add(Is_HOD);
                _RetVal = SEP.UpdateEmployeeProfileRecord(data);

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

        public Result SelectViewOnlyRecords(Int64 _Employee_ID)
        {
            return SEP.SelectViewOnlyRecord(_Employee_ID);
        }

        public Result SelectAllRecords(Int32 StartRowIndex, Int32 Form_Id, Int64 _FilterText, String EmployeeEmail, String EmployeeName, String Username, Int32 SupervisorID)
        {
            return SEP.SelectAllRecord(StartRowIndex, Form_Id,_FilterText, EmployeeEmail, EmployeeName, Username, SupervisorID);
        }
        public Result Employe_Catalog_Get_Mapping_Data(string _Employee_ID)
        {
            return SEP.Employe_Catalog_Get_Mapping_Data(_Employee_ID);
        }
        
        //UserCreationLogReport
        public Result GetUserCreationLogReportStartupData()
        {
            return SEP.GetUserCreationLogReportStartupData();
        }

        public Result GetUserCreationLogReport(int RowIndex, int Pagesize, string Created_By)
        {
            return SEP.GetUserCreationLogReport(RowIndex, Pagesize, Created_By);
        }

        public Result GetUserCreationLogReportExcel(string Created_By)
        {
            return SEP.GetUserCreationLogReportExcel(Created_By);
        }
        #endregion
    }
}
