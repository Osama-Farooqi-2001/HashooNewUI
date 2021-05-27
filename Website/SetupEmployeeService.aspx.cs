using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
using EMP_Service;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Security;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

public partial class SetupEmployeeService : System.Web.UI.Page
{
    #region Declaration
    //OpenConnection parameters
    private SqlConnection sqlConn;
    private SqlCommand sqlCom;
    private SqlDataAdapter sqlDa;
    SqlCommand sqlComInsert = new SqlCommand();
    SqlCommand sqlComUpdate = new SqlCommand();
    private SqlConnection sqlConn1;
    private SqlCommand sqlCom1;
    private SqlDataAdapter sqlDa1;
    SqlParameter param;
    DataSet ds = new DataSet();
    //Ahmer created variables started
    private Int64 countInsertRecords = 0;
    private Int64 countUpdatedRecords = 0;
    private Int64 countUnsuccessfullRecords = 0;
    private static Boolean IsinsertorUpdate;
    private static Boolean RecordsUnsuccessfull;

    private Int64 insertedEmployeeID = 0;
    private Int64 updatedEmployeeID = 0;
    private Int64 unsuccessfulEmployeeID = 0;
    private Int64 ubldomainEmployeeID = 0;
    private Int64 otherdomainEmployeeID = 0;
    private Int64 emailnotvalidEmployeeID = 0;
    private Int64 emailnotenteredEmployeeID = 0;

    private string FileName;
    public string FileNamewithDatenTime
    {
        get
        {
            return string.Format("U-ConnectServiceLogs-{0:yyyy-MM-dd}.txt", DateTime.Now);
        }
    }

    //Ahmer created variables ended

    static Int64 rows;

    private clsSetup _cls;
    public string DBConnection
    {
        get
        {
            if (System.Configuration.ConfigurationManager.AppSettings["ServiceConnectionString"] != null)
            {
                return System.Configuration.ConfigurationManager.AppSettings["ServiceConnectionString"].ToString();
            }
            else
            {
                return string.Empty;
            }

        }
    }

    string Employee_ID;
    string User_ID;
    string First_Name;
    string Middle_Name;
    string Last_Name;
    string Father_Name;
    DateTime Date_Of_Birth;
    string Address1;
    string Address2;
    string CNIC_No;
    string Gender;
    string Religion;
    string Phone_No;
    string Mobile_No;
    string Created_By_ID;
    DateTime Created_Date;
    string Modified_By_ID;
    DateTime Modified_Date;
    string Email;
    string IsActive;
    Boolean Is_External_Login_Allowed;
    Int64 Company_ID;
    string City;
    string Marital_Status;
    string Natioinality;
    string CRC_Code;
    string Branch_Code;
    ////Company
    string Company_Employee_ID;
    string Department_Detail_ID;
    string F_Code;
    string Root_Employee_ID;
    string Employment_Level_ID;
    //string Group_Level;
    string Employment_Status_ID;
    string Shift;
    DateTime Effective_Date;
    string Gross_Salary_Amount;
    string Company_Created_By_ID;
    DateTime Company_Created_Date;
    string Company_Modified_By_ID;
    DateTime Company_Modified_Date;
    string Company_IsActive;
    string Company_Company_ID;
    string Grade;


    #endregion

    #region Methods
    public void OpenConnection()
    {
        //sqlConn = new SqlConnection("Data Source=192.168.1.92;Initial Catalog=UBL_ERP;User ID=sa;Password=123;");
        sqlConn = new SqlConnection(DBConnection);
        sqlCom = new SqlCommand();
        sqlCom.Connection = sqlConn;
        sqlCom.CommandType = CommandType.Text;
        sqlConn.Open();
    }
    //Below connection is for inserting and updating User records in database
    public void Open_Connection()
    {
        //sqlConn = new SqlConnection("Data Source=192.168.1.62;Initial Catalog=PDC_ERP;User ID=sa;Password=123;");
        sqlConn1 = new SqlConnection(DBConnection);
        //  sqlConn = New SqlConnection(DBConnection)
        sqlCom1 = new SqlCommand();
        sqlCom1.Connection = sqlConn1;
        sqlCom1.CommandType = CommandType.StoredProcedure;
        sqlConn1.Open();
    }
    public void CreateParam()
    {
        sqlCom1.Parameters.Add(new SqlParameter("@Employee_ID", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@First_Name", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Middle_Name", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Last_Name", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Father_Name", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Date_Of_Birth", SqlDbType.DateTime));
        sqlCom1.Parameters.Add(new SqlParameter("@Address1", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Address2", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@CNIC_No", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Gender", SqlDbType.Char));
        sqlCom1.Parameters.Add(new SqlParameter("@Phone_No", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Mobile_No", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Created_By_ID", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Created_Date", SqlDbType.DateTime));
        sqlCom1.Parameters.Add(new SqlParameter("@Modified_By_ID", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Modified_Date", SqlDbType.DateTime));
        sqlCom1.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit));
        sqlCom1.Parameters.Add(new SqlParameter("@Is_External_Login_Allowed", SqlDbType.Bit));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_ID", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@City", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Marital_Status", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@PR_ID", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Natioinality", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@CRC_Code", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Branch_Code", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_Employee_ID", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@Department_Detail_ID", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@F_Code", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@Root_Employee_ID", SqlDbType.BigInt));
        //sqlCom1.Parameters.Add(new SqlParameter("@Group_Level", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Employment_Status_ID", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@Effective_Date", SqlDbType.DateTime));
        sqlCom1.Parameters.Add(new SqlParameter("@Gross_Salary_Amount", SqlDbType.Money));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_Created_By_ID", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_Created_Date", SqlDbType.DateTime));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_Modified_By_ID", SqlDbType.VarChar));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_Modified_Date", SqlDbType.DateTime));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_IsActive", SqlDbType.Bit));
        sqlCom1.Parameters.Add(new SqlParameter("@Company_Company_ID", SqlDbType.BigInt));
        sqlCom1.Parameters.Add(new SqlParameter("@Grade", SqlDbType.VarChar));
    }


    public void CloseConnection()
    {
        sqlConn.Close();
    }
    public void Close_Connection()
    {
        sqlConn1.Close();
    }

    public string InsertEmployee
    (
        Int64 EmployeeId,
        string FirstName,
        string MiddleName,
        string LastName,
        string FatherName,
        DateTime DateOfBirth,
        string Address1,
        string Address2,
        string CNIC,
        string Gender,
        string PhoneNo,
        string MobileNo,
        string CreateById,
        DateTime CreatedDate,
        string ModifiedById,
        DateTime ModifiedDate,
        string Email,
        Boolean IsActive,
        Boolean IsExternalLoginAllowed,
        Int64 CompanyId,
        string City,
        string MaritalStatus,
        string PR_ID,
        string Natioinality,
        string CRCCode,
        string BranchCode,
        Int64 CompanyEmployeeId,
        Int64 DepartmentDetailId,
        string FCode,
        string RootEmployeeId,
        //string GroupLevel,
        Int64 EmploymentStatusId,
        DateTime EffectiveDate,
        Decimal GrossSalaryAmount,
        string CompanyCreatedById,
        DateTime CompanyCreatedDate,
        string CompanyModifiedById,
        DateTime CompanyModifiedDate,
        Boolean CompanyIsActive,
        Int64 CompanyCompanyId,
        string Grade
    )
    {
        var str_return = string.Empty;
        bool valid = true;
        try
        {
            sqlCom1.Parameters["@Employee_ID"].Value = EmployeeId;
            sqlCom1.Parameters["@First_Name"].Value = FirstName;
            sqlCom1.Parameters["@Middle_Name"].Value = MiddleName;
            sqlCom1.Parameters["@Last_Name"].Value = LastName;
            sqlCom1.Parameters["@Father_Name"].Value = FatherName;
            sqlCom1.Parameters["@Date_Of_Birth"].Value = DateOfBirth;
            sqlCom1.Parameters["@Address1"].Value = Address1;
            sqlCom1.Parameters["@Address2"].Value = Address2;
            sqlCom1.Parameters["@CNIC_No"].Value = CNIC;
            sqlCom1.Parameters["@Gender"].Value = Gender;
            sqlCom1.Parameters["@Phone_No"].Value = PhoneNo;
            sqlCom1.Parameters["@Mobile_No"].Value = MobileNo;
            sqlCom1.Parameters["@Created_By_ID"].Value = CreateById;
            sqlCom1.Parameters["@Created_Date"].Value = CreatedDate;
            sqlCom1.Parameters["@Modified_By_ID"].Value = ModifiedById;
            sqlCom1.Parameters["@Modified_Date"].Value = ModifiedDate;
            sqlCom1.Parameters["@Email"].Value = Email;
            sqlCom1.Parameters["@IsActive"].Value = IsActive;
            sqlCom1.Parameters["@Is_External_Login_Allowed"].Value = IsExternalLoginAllowed;
            sqlCom1.Parameters["@Company_ID"].Value = CompanyId;
            sqlCom1.Parameters["@City"].Value = City;
            sqlCom1.Parameters["@Marital_Status"].Value = MaritalStatus;
            sqlCom1.Parameters["@PR_ID"].Value = PR_ID;
            sqlCom1.Parameters["@Natioinality"].Value = Natioinality;
            sqlCom1.Parameters["@CRC_Code"].Value = CRCCode;
            sqlCom1.Parameters["@Branch_Code"].Value = BranchCode;
            sqlCom1.Parameters["@Company_Employee_ID"].Value = CompanyEmployeeId;
            sqlCom1.Parameters["@Department_Detail_ID"].Value = DepartmentDetailId;
            sqlCom1.Parameters["@F_Code"].Value = FCode;
            sqlCom1.Parameters["@Root_Employee_ID"].Value = (object)RootEmployeeId ?? DBNull.Value;
            //sqlCom1.Parameters["@Group_Level"].Value = GroupLevel;
            sqlCom1.Parameters["@Employment_Status_ID"].Value = EmploymentStatusId;
            sqlCom1.Parameters["@Effective_Date"].Value = EffectiveDate;
            sqlCom1.Parameters["@Gross_Salary_Amount"].Value = GrossSalaryAmount;
            sqlCom1.Parameters["@Company_Created_By_ID"].Value = CompanyCreatedById;
            sqlCom1.Parameters["@Company_Created_Date"].Value = CompanyCreatedDate;
            sqlCom1.Parameters["@Company_Modified_By_ID"].Value = CompanyModifiedById;
            sqlCom1.Parameters["@Company_Modified_Date"].Value = CompanyModifiedDate;
            sqlCom1.Parameters["@Company_IsActive"].Value = CompanyIsActive;
            sqlCom1.Parameters["@Company_Company_ID"].Value = CompanyCompanyId;
            sqlCom1.Parameters["@Grade"].Value = Grade;
            Int64 val = Convert.ToInt32(sqlCom1.ExecuteScalar());
            valid = true;
            if (val == 1)
            {
                IsinsertorUpdate = true;
                insertedEmployeeID = EmployeeId;
                countUnsuccessfullRecords = 0;
            }
            else if (val == 2)
            {
                IsinsertorUpdate = true;
                insertedEmployeeID = EmployeeId;
                countUnsuccessfullRecords = 0;
                updatedEmployeeID = 0;
            }
            else
            {
                IsinsertorUpdate = false;
                updatedEmployeeID = EmployeeId;
                insertedEmployeeID = 0;
                countUnsuccessfullRecords = 0;
            }
        }
        catch (Exception ex)
        {
            valid = false;
        }
        if (valid == true)
        {
            if (insertedEmployeeID != 0)
            {
                return str_return = insertedEmployeeID + "|" + "ISSuccessfully Inserted" + "|" + DateTime.Now;
            }
            else if (updatedEmployeeID != 0)
            {
                return str_return = updatedEmployeeID + "|" + "ISSuccessfully Updated " + "|" + DateTime.Now;
            }
            return str_return;
        }
        else
        {
            RecordsUnsuccessfull = true;
            return str_return = EmployeeId + "|" + "ISUnSuccessful " + "|" + DateTime.Now;
        }

    }
    public bool CreateUser(string UserID, string Password, string FullName, int CompanyID, bool IsActive)
    {
        MembershipUser newUser = null;
        ProfileCommon myProfile = default(ProfileCommon);
        MembershipCreateStatus Status = default(MembershipCreateStatus);
        string strRole = string.Empty;
        //newUser = Membership.CreateUser(UserID, Password, null, null, null, IsActive, Status);
        newUser = Membership.CreateUser(UserID, Password, null, null, null, IsActive, out Status);

        if (newUser == null)
        {
            //Error Registering User
            this.lblError.Text = GetErrorMessage(Status);
            this.lblError.ForeColor = System.Drawing.Color.Red;
            return false;
        }
        else
        {
            myProfile = (ProfileCommon)ProfileCommon.Create(newUser.UserName, true);
            //Default Membership Properties for All Users
            myProfile.Member.UserName = newUser.UserName;
            myProfile.Member.RoleName = "Employee";
            myProfile.Member.IsActive = IsActive.ToString();
            myProfile.Member.Email = null;
            //FOR ALL USERS
            myProfile.PersonalInfo.DisplayName = FullName;
            myProfile.PersonalInfo.CompanyID = CompanyID.ToString();
            myProfile.Member.User_Type = "E";
            myProfile.Save();
            return true;
        }
    }
    public string GetErrorMessage(MembershipCreateStatus status)
    {
        switch (status)
        {
            case MembershipCreateStatus.DuplicateUserName:
                return "The User ID is already assigned, please enter a new User ID!";
            case MembershipCreateStatus.DuplicateEmail:
                return "The Email Address is already assigned, please enter a new Email Address!";
            case MembershipCreateStatus.InvalidPassword:
                return "The Password is invalid, please enter a valid password!";
            case MembershipCreateStatus.InvalidEmail:
                return "The Email is invalid, please try again!";
            case MembershipCreateStatus.InvalidAnswer:
                return "The password retrieval answer provided is invalid, please try again!";
            case MembershipCreateStatus.InvalidQuestion:
                return "The password retrieval question provided is invalid, please try again!";
            case MembershipCreateStatus.InvalidUserName:
                return "The User ID is invalid, please try again!";
            case MembershipCreateStatus.ProviderError:
                return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
            case MembershipCreateStatus.UserRejected:
                return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
            default:
                return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
        }
    }
    #endregion

    #region Events
    EMP_Service.EmployeeGenDetailsReqMsg reqMsg;
    EMP_Service.EmployeeGenDetailsRspMsg rspn;
    Boolean SameDomainEmail = false;
    Boolean otherDomainEmail = false;
    Boolean emailNotValid = false;
    Boolean emailIsEmpty = false;

    Int64 countSameDomainEmail = 0;
    Int64 countOtherDomainEmail = 0;
    Int64 countemailNotValid = 0;
    Int64 countemailIsEmpty = 0;
    Int64 totlLoopCount = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            this.FileName = FileNamewithDatenTime;
            EMP_Service.HRMSWebExHttpService clt = new EMP_Service.HRMSWebExHttpService();
            reqMsg = new EmployeeGenDetailsReqMsg();
            rspn = new EmployeeGenDetailsRspMsg();
            clt.Timeout = -1;
            EMP_Service.SOAHeader ReqHeader = new SOAHeader();
            ReqHeader.UserID = "principia.esb";
            ReqHeader.Password = "esbprincipia";
            ReqHeader.ChannelCode = "";
            reqMsg.Header = ReqHeader;
            //dt = _cls.Query("select max(Modified_Date) from SERVICES_TIMER_TABLE where Service_ID = 1");
            OpenConnection();
            SqlCommand sqlComSelect = new SqlCommand();
            sqlComSelect.Connection = sqlConn;
            sqlComSelect.CommandText = "SP_UConnect_Get_MAX_Modified_Date";
            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataSet dt = new DataSet();
            adapter.SelectCommand = sqlComSelect;
            adapter.Fill(dt);
            CloseConnection();
            if (dt.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dt.Tables[0].Rows[0][0].ToString()))
                {
                    char[] delimiters = new char[] { ' ', '/', ':' };
                    string[] parts = dt.Tables[0].Rows[0][0].ToString().Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

                    string strFromModifiedDate = Convert.ToInt16(parts[1]).ToString("00") + "-" + Convert.ToInt16(parts[0]).ToString("00") + "-" + Convert.ToInt16(parts[2]).ToString() + " " + Convert.ToInt16(parts[3]).ToString("00") + ":" + Convert.ToInt16(parts[4]).ToString("00") + ":" + Convert.ToInt16(parts[5]).ToString("00");
                    string strToModifiedDate = Convert.ToInt16(DateTime.Now.Day).ToString("00") + "-" + Convert.ToInt16(DateTime.Now.Month).ToString("00") + "-" + Convert.ToInt16(DateTime.Now.Year).ToString() + " " + Convert.ToInt16(DateTime.Now.Hour).ToString("00") + ":" + Convert.ToInt16(DateTime.Now.Minute).ToString("00") + ":" + Convert.ToInt16(DateTime.Now.Second).ToString("00");

                    reqMsg.FromModifiedDate = strFromModifiedDate;
                    reqMsg.ToModifiedDate = strToModifiedDate;
                    //reqMsg.FromModifiedDateSpecified = true;
                    //reqMsg.ToModifiedDateSpecified = true;
                    //reqMsg.EmployeeNumber = "467533";
                }
            }
            //BypassCertificateError();
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            rspn = clt.GetEmployeeGenDetails(reqMsg);
            int i = 0;
            rows = 0;
            int iif = 0;
            if (rspn.StatusDesc == "Success")
            {
                //Gets employee ids to which we ignore them on below loop
                //var empIds = System.Configuration.ConfigurationManager.AppSettings["EmployeeIds"];
                //string[] empId = empIds.Split(',');

                EMP_Service.Employee Employee = new Employee();
                //Below method was created by Ahmer
                //Create Once all parameters.
                Open_Connection();
                this.CreateParam();
                
                for (i = 0; i < rspn.Employee.Length; i++)
                {
                    //var getEmpId = Array.Find(empId, emp => emp.Equals(rspn.Employee[i].EmployeeNumber.ToString().Trim()));
                    //string IsEmpFind = getEmpId != null ? getEmpId : string.Empty;
                    //if (rspn.Employee[i].EmployeeNumber != null && rspn.Employee[i].EmployeeNumber != string.Empty && IsEmpFind == string.Empty)

                    if (rspn.Employee[i].EmployeeNumber != null && rspn.Employee[i].EmployeeNumber != string.Empty)
                    {
                        Employee_ID = rspn.Employee[i].EmployeeNumber.ToString().Trim();
                        First_Name = rspn.Employee[i].FirstName.Trim();
                        Middle_Name = rspn.Employee[i].MiddleName.Trim();
                        Last_Name = rspn.Employee[i].LastName.Trim();
                        Father_Name = rspn.Employee[i].FatherName.Trim();
                        Date_Of_Birth = DateTime.Now;
                        Address1 = string.IsNullOrEmpty(rspn.Employee[i].Address1) == true ? "0" : rspn.Employee[i].Address1.Trim();
                        Address2 = string.IsNullOrEmpty(rspn.Employee[i].Address2) == true ? "0" : rspn.Employee[i].Address2.Trim();
                        CNIC_No = "00000-000000-0";
                        Gender = "M";
                        Religion = "Islam";
                        Phone_No = string.IsNullOrEmpty(rspn.Employee[i].PhoneNo) == true ? "0" : rspn.Employee[i].PhoneNo.Trim();
                        Mobile_No = string.IsNullOrEmpty(rspn.Employee[i].MobileNo) == true ? "0" : rspn.Employee[i].MobileNo.Trim();
                        Created_By_ID = "ubladmin";
                        Created_Date = DateTime.Now;
                        Modified_By_ID = "ubladmin";
                        Modified_Date = DateTime.Now;
                        Email = rspn.Employee[i].EmployeeEmail;
                        IsActive = rspn.Employee[i].ISActive;
                        Is_External_Login_Allowed = true;
                        Company_ID = 5;
                        City = string.IsNullOrEmpty(rspn.Employee[i].City) == true ? "" : rspn.Employee[i].City.Trim();
                        Marital_Status = "Married";
                        Natioinality = "Pakistani";
                        CRC_Code = string.IsNullOrEmpty(rspn.Employee[i].CRCCode) == true && rspn.Employee[i].CRCCode.Length != 8 ? "" : rspn.Employee[i].CRCCode;
                        Branch_Code = string.IsNullOrEmpty(rspn.Employee[i].BranchCode) == true ? "" : Convert.ToInt64(rspn.Employee[i].BranchCode).ToString("0000");
                        ////Company
                        Company_Employee_ID = rspn.Employee[i].EmployeeNumber.ToString().Trim();
                        Department_Detail_ID = "1";
                        F_Code = string.IsNullOrEmpty(rspn.Employee[i].FunctionalCode) == true ? "" : rspn.Employee[i].FunctionalCode.Trim();
                        Root_Employee_ID = string.IsNullOrEmpty(rspn.Employee[i].SupervisorEmpID) == true ? "" : rspn.Employee[i].SupervisorEmpID.Trim();
                        //Group_Level = string.IsNullOrEmpty(rspn.Employee[i].FunctionalLevel) == true ? "" : rspn.Employee[i].FunctionalLevel.Trim();

                        Employment_Status_ID = "1";
                        Effective_Date = DateTime.Now;
                        Gross_Salary_Amount = "0";
                        Company_Created_By_ID = "ubladmin";
                        Company_Created_Date = DateTime.Now;
                        Company_Modified_By_ID = "ubladmin";
                        Company_Modified_Date = DateTime.Now;
                        Company_IsActive = rspn.Employee[i].ISActive;
                        Company_Company_ID = "5";
                        Grade = string.IsNullOrEmpty(rspn.Employee[i].Grade.ToString()) == true ? "" : rspn.Employee[i].Grade.ToString().Trim();
                        sqlCom1.CommandText = "sp_Emp_Service";

                        Employee_ID = rspn.Employee[i].EmployeeNumber.ToString().Trim();

                        char[] delimiters = new char[] { '@' };
                        var chkEmail = Email;

                        //var  a =chkEmail.Contains("@") == true ? 0 : 1;
                        if (chkEmail.Contains("@") == true)
                        {
                            string[] getEmail = chkEmail.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                            if (getEmail[1].Equals("ubl.com.pk") || getEmail[1].Equals("UBL.COM.PK"))
                            {
                                Email = rspn.Employee[i].EmployeeEmail.Trim();
                                otherDomainEmail = false;
                                SameDomainEmail = true;
                                countSameDomainEmail += 1;

                                ubldomainEmployeeID = Convert.ToInt64(Employee_ID);
                            }
                            else
                            {
                                Email = null;
                                otherDomainEmail = true;
                                countOtherDomainEmail += 1;
                                otherdomainEmployeeID = Convert.ToInt64(Employee_ID);
                            }
                        }
                        else
                        {
                            
                            if (Email.Equals(" "))
                            {
                                countemailIsEmpty += 1;
                                emailnotenteredEmployeeID = Convert.ToInt64(Employee_ID);
                            }
                            else
                            {
                                countemailNotValid += 1;
                                emailnotvalidEmployeeID = Convert.ToInt64(Employee_ID);
                            }
                            Email = null;
                        }

                        var result = this.InsertEmployee(
                                            Convert.ToInt64(Employee_ID),
                                            First_Name,
                                            Middle_Name,
                                            Last_Name,
                                            Father_Name,
                                            Date_Of_Birth,
                                            Address1,
                                            Address2,
                                            CNIC_No,
                                            Gender,
                                            Phone_No,
                                            Mobile_No,
                                            Created_By_ID,
                                            Created_Date,
                                            Modified_By_ID,
                                            Modified_Date,
                                            Email,
                                            IsActive == "Y" ? true : false,
                                            Is_External_Login_Allowed,
                                            Company_ID,
                                            string.IsNullOrEmpty(City) == true ? "N/A" : City,
                                            Marital_Status,
                                            null,
                                            Natioinality,
                                            CRC_Code,
                                            Branch_Code,
                                            Convert.ToInt64 (Company_Employee_ID),
                                            Convert.ToInt64 (Department_Detail_ID),
                                            F_Code,
                                            string.IsNullOrEmpty(Root_Employee_ID) == true ? null : Root_Employee_ID,
                                            //Group_Level,
                                            Convert.ToInt64(Employment_Status_ID),
                                            Effective_Date,
                                            Convert.ToDecimal(Gross_Salary_Amount),
                                            Company_Created_By_ID,
                                            Company_Created_Date,
                                            Company_Modified_By_ID,
                                            Company_Modified_Date,
                                            Company_IsActive == "Y" ? true : false,
                                            Convert.ToInt64(Company_Company_ID),
                                            Grade
                                            );
                        totlLoopCount += 1;

                        if (ubldomainEmployeeID != 0)
                        {
                            TraceService(totlLoopCount + "|" + "Employee Status" + "|" + ubldomainEmployeeID + "|" + "pertain to UBL Domain");
                            ubldomainEmployeeID = 0;
                        }
                        else if (otherdomainEmployeeID != 0)
                        {
                            TraceService(totlLoopCount + "|" + "Employee Status" + "|" + otherdomainEmployeeID + "|" + "pertain to Other Domain");
                            otherdomainEmployeeID = 0;
                        }
                        else if (emailnotvalidEmployeeID != 0)
                        {
                            TraceService(totlLoopCount + "|" + "Employee Status" + "|" + emailnotvalidEmployeeID + "|" + "Email not Valid");
                            emailnotvalidEmployeeID = 0;
                        }
                        else if (emailnotenteredEmployeeID != 0)
                        {
                            TraceService(totlLoopCount + "|" + "Employee Status" + "|" + emailnotenteredEmployeeID + "|" + "Email is not entered");
                            emailnotenteredEmployeeID = 0;
                        }
                        if (IsinsertorUpdate == true)
                        {
                            countInsertRecords += 1;
                        }
                        else if (IsinsertorUpdate == false)
                        {
                            countUpdatedRecords += 1;
                        }
                        else if (RecordsUnsuccessfull == true)
                        {
                            countUnsuccessfullRecords += 1;
                        }
                    }
                }
                object nline = Environment.NewLine;
                string hline = "-------------------";
                TraceService(nline + hline + nline + totlLoopCount + ": " + "Total Records Fetched" + nline + hline + nline + countInsertRecords + ": " + "Inserted" + nline + hline + nline + countUpdatedRecords + ": " + "Updated" + nline + hline + nline + countUnsuccessfullRecords + ": " + "Unsuccessfull" + nline + hline + nline + countSameDomainEmail + ": " + "Email pertain to UBL Domain." + nline + hline + nline + countOtherDomainEmail + ": " + "Email pertain to Other Domain." + nline + hline + nline + countemailNotValid + ": " + "Email not Valid." + nline + hline + nline + countemailIsEmpty + ": " + "Email is not entered.");
                OpenConnection();
                SqlCommand sqlComSelect3 = new SqlCommand();
                sqlComSelect3.Connection = sqlConn;
                //sqlComSelect3.CommandText = "insert into SERVICES_TIMER_TABLE (Modified_Date,Service_ID)values('" + DateTime.Now + "'," + 1 + ")";
                sqlComSelect3.CommandText = "SP_INSERT_INTO_SERVICE_TIMER_TABLE";
                sqlComSelect3.CommandType = CommandType.StoredProcedure;
                sqlComSelect3.Parameters.Add(new SqlParameter("@Modified_Date", SqlDbType.DateTime));
                sqlComSelect3.Parameters.Add(new SqlParameter("@Service_ID", SqlDbType.VarChar));
                sqlComSelect3.Parameters["@Modified_Date"].Value = DateTime.Now;
                sqlComSelect3.Parameters["@Service_ID"].Value = "1";
                if (sqlConn.State == ConnectionState.Closed)
                {
                    sqlConn.Open();
                }
                sqlComSelect3.ExecuteScalar();
                CloseConnection();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            TraceService(ex.Message + Employee_ID);
        }
    }
    private void TraceService(string content)
    {
        FileStream fs = new FileStream(@"C:\ServiceLogs\UConnect\" + FileName + "", FileMode.OpenOrCreate, FileAccess.Write);
        StreamWriter sw = new StreamWriter(fs);
        sw.BaseStream.Seek(0, SeekOrigin.End);
        sw.WriteLine(content);
        sw.Flush();
        sw.Close();
    }
    #endregion
}