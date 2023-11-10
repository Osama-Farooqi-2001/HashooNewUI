Imports Microsoft.VisualBasic
Imports Modules.Common
'Imports Inventory.InventoryBOL
Imports Security.SecurityDAL
Imports Security.SecurityBOL
Imports System.Data
Imports System
Imports System.Web
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Globalization
Imports System.Text

'Imports Security.SecurityDAL



Public Class AppUtility

    'Public Shared Property GetEmployeeID() As String
    '    Get
    '        If HttpContext.Current.Session("EmployeeID") IsNot Nothing Then
    '            Return HttpContext.Current.Session("EmployeeID")
    '        Else
    '            Return String.Empty
    '        End If
    '    End Get
    '    Set(value As String)
    '        HttpContext.Current.Session("EmployeeID") = value
    '    End Set
    'End Property
    Public Shared Property SelectedCompanyID() As String
        Get
            If HttpContext.Current.Session("CompanyID") IsNot Nothing Then
                Return HttpContext.Current.Session("CompanyID")
            Else
                Return String.Empty
            End If
        End Get
        Set(value As String)
            HttpContext.Current.Session("CompanyID") = value
        End Set
    End Property
    Public Shared ReadOnly Property GetSupplierID() As String
        Get
            If HttpContext.Current.Session("SupplierID") IsNot Nothing Then
                Return HttpContext.Current.Session("SupplierID")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetSupplierIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("SupplierID") = rstID.ResultSet.Tables(0).Rows(0)(0)
                Return rstID.ResultSet.Tables(0).Rows(0)(0)
            End If
        End Get
    End Property
    Public Shared ReadOnly Property GetEmployeeID() As String
        Get
            If HttpContext.Current.Session("EmployeeID") IsNot Nothing Then
                Return HttpContext.Current.Session("EmployeeID")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetEmployeeIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("EmployeeID") = rstID.ResultSet.Tables(0).Rows(0)(0)
                Return rstID.ResultSet.Tables(0).Rows(0)(0)
            End If
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeFCode() As String
        Get
            If HttpContext.Current.Session("FCode") IsNot Nothing Then
                Return HttpContext.Current.Session("FCode")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetEmployeeIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("FCode") = rstID.ResultSet.Tables(0).Rows(0)("FCode")
                Return rstID.ResultSet.Tables(0).Rows(0)("FCode")
            End If
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeEmailAddress() As String
        Get
            If HttpContext.Current.Session("GetEmployeeEmailAddress") IsNot Nothing Then
                Return HttpContext.Current.Session("GetEmployeeEmailAddress")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetEmployeeIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("GetEmployeeEmailAddress") = rstID.ResultSet.Tables(0).Rows(0)("Email")
                Return rstID.ResultSet.Tables(0).Rows(0)(0)
            End If
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeBranchID() As String
        Get
            If HttpContext.Current.Session("GetEmployeeBranchID") IsNot Nothing Then
                Return HttpContext.Current.Session("GetEmployeeBranchID")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetEmployeeIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("GetEmployeeBranchID") = rstID.ResultSet.Tables(0).Rows(0)("Branch_Id")
                Return rstID.ResultSet.Tables(0).Rows(0)("Branch_Id")
            End If
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeDesignation() As String
        Get
            If HttpContext.Current.Session("EmployeeDesignation") IsNot Nothing Then
                Return HttpContext.Current.Session("EmployeeDesignation")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetEmployeeIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("EmployeeDesignation") = rstID.ResultSet.Tables(0).Rows(0)("Designation")
                Return rstID.ResultSet.Tables(0).Rows(0)("Designation")
            End If
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeName() As String
        Get
            If HttpContext.Current.Session("FullName") IsNot Nothing Then
                Return HttpContext.Current.Session("FullName")
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rstID As Result = userBO.GetEmployeeIDbyUserID(HttpContext.Current.User.Identity.Name)
                HttpContext.Current.Session("FullName") = rstID.ResultSet.Tables(0).Rows(0)(1)
                Return rstID.ResultSet.Tables(0).Rows(0)(1)
                Return String.Empty
            End If
        End Get
    End Property

    Public Shared ReadOnly Property GetEmailSales() As String
        Get
            If ConfigurationManager.AppSettings("EmailSales") IsNot Nothing Then
                Return ConfigurationManager.AppSettings("EmailSales")
            Else
                Return ""
            End If
        End Get
    End Property
    Public Shared ReadOnly Property GetEmailCS() As String
        Get
            If ConfigurationManager.AppSettings("EmailCustomerService") IsNot Nothing Then
                Return ConfigurationManager.AppSettings("EmailCustomerService")
            Else
                Return ""
            End If
        End Get
    End Property
    Public Shared ReadOnly Property GetCompanyCode() As String
        Get
            Dim SelectedCompanyID As String = HttpContext.Current.Session("CompanyID")
            If SelectedCompanyID = ConfigurationManager.AppSettings("HHL").ToString() Then
                Return "HHL"
            Else
                Return "PSL"
            End If
        End Get
    End Property
    Public Shared ReadOnly Property GetWebsiteAddressSecure() As String
        Get
            If ConfigurationManager.AppSettings("WebsiteAddressSecure") IsNot Nothing Then
                Return ConfigurationManager.AppSettings("WebsiteAddressSecure")
            Else
                Return ""
            End If
        End Get
    End Property
    Public Shared ReadOnly Property GetEmailDomain() As String
        Get
            If ConfigurationManager.AppSettings("EmailDomain") IsNot Nothing Then
                Return ConfigurationManager.AppSettings("EmailDomain")
            Else
                Return ""
            End If
        End Get
    End Property

    Private Shared Function getDSFinancialDate() As DataTable
        Dim _myTable As DataTable
        Try
            Dim _cls As New clsSetup
            _myTable = _cls.QueryTable("select top 1 convert(varchar,Start_Date,101) 'Start_Date', convert(varchar,End_Date,101) 'End_Date'  from SETUP_FINANCIAL_YEAR_MASTER order by start_date desc")
            Return _myTable
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Private Shared Function getDSOriginType() As DataSet
        Dim _ds As New DataSet
        Try
            _ds.ReadXml(HttpContext.Current.Request.PhysicalApplicationPath & "Configxml\OriginType.xml")
            Return _ds
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Shared Sub setConfig()
        'If HttpContext.Current.Session("DSOriginType") Is Nothing Then
        '    HttpContext.Current.Session("DSOriginType") = getDSOriginType()
        'End If
        HttpContext.Current.Session("DSOriginType") = getDSOriginType()
        If HttpContext.Current.Session("DSFinancialDate") Is Nothing Then
            HttpContext.Current.Session("DSFinancialDate") = getDSFinancialDate()
        End If
    End Sub


    Public Shared Function Decrypt(ByVal input As String) As String
        Dim tripleDes As TripleDES = tripleDes.Create

        tripleDes.IV = Encoding.ASCII.GetBytes("ABrFCAIS")
        tripleDes.Key = Encoding.ASCII.GetBytes("Hex@pass5858KforeeLbcaM0")

        'tripleDes.IV = Encoding.ASCII.GetBytes("password")
        'tripleDes.Key = Encoding.ASCII.GetBytes("passwordDR0wSS@P6660juht")

        tripleDes.Mode = CipherMode.CBC
        tripleDes.Padding = PaddingMode.Zeros
        Dim crypto As ICryptoTransform = tripleDes.CreateDecryptor
        Dim decodedInput() As Byte = Decoder(input)
        Dim decryptedBytes() As Byte = crypto.TransformFinalBlock(decodedInput, 0, decodedInput.Length)
        Return Encoding.ASCII.GetString(decryptedBytes).Replace(Chr(0), "")
    End Function

    Private Shared Function Decoder(ByVal input As String) As Byte()
        Dim bytes() As Byte = New Byte(((input.Length / 2)) - 1) {}
        Dim targetPosition As Integer = 0
        Dim sourcePosition As Integer = 0
        Do While (sourcePosition < input.Length)
            Dim hexCode As String = input.Substring(sourcePosition, 2)
            'bytes(targetPosition++) = Byte.Parse(hexCode, NumberStyles.AllowHexSpecifier)
            bytes(targetPosition) = Byte.Parse(hexCode, NumberStyles.AllowHexSpecifier)
            targetPosition = targetPosition + 1
            sourcePosition = (sourcePosition + 2)

        Loop
        Return bytes
    End Function



End Class
Public Class ActionType
    Public Const InsertActionText As String = "Save"
    Public Const UpdateActionText As String = "Update"
    Public Const RemoveActionText As String = "Remove"
    Public Const DefaultOptionalTextddl As String = "-None-"
    Public Const DefaultMandatoryTextddl As String = "-Select-"
    Public Const DefaultTitleAccount As String = "Account"
    Public Const DefaultTitleContact As String = "Contact"
    Public Const DefaultTitleSalesLead As String = "Sales Lead"
    Public Const DefaultTitleUser As String = "User"
    Public Const DefaultErrorMsgInsert As String = "Error: Try Again Later"
    Public Const DefaultErrorMsgUpdate As String = "Error: Try Again Later"
    Public Const DefaultErrorMsgGeneral As String = "Error: Try Again Later"

    Public Shared ReadOnly Property Insert As String
        Get
            Return "I"
        End Get
    End Property
    Public Shared ReadOnly Property Update As String
        Get
            Return "U"
        End Get
    End Property
    Public Shared ReadOnly Property View As String
        Get
            Return "V"
        End Get
    End Property
End Class

