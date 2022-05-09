Imports Security.SecurityBOL
Imports System.Data.SqlTypes
Imports Modules.Common
Imports System.Data
Imports System.Web
Imports System.Linq
Imports System.Web.Services
Imports HRMS.Data.BLL
Imports HRMS.Data
Imports HumanResource.HumanResourceBOL
Imports System.IO

Partial Class MasterSupplierSetup
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim _objData As SupplierBusinessObject
    Dim objUser As MembershipUser
    Dim objProfile As ProfileCommon
    Dim objEmployee As New BOMembership

    Dim FormID As Integer = 25
#End Region

#Region "Procedure"

    <WebMethod()> _
    Public Shared Function checkusernameavailability(ByVal strUserName As String) As String
        Return System.Web.Security.Membership.GetUser(strUserName) Is Nothing
    End Function
    Private Sub LoadData()
        Try
            lblError.Text = String.Empty
            Dim rst As New Result
            rst = _objData.SelectAllRecord(Convert.ToInt32(ViewState("startRowIndex")), FormID, txtFind.Text.Trim, IIf(SearchFilterSupplierGroup.SelectedValue = "", -1, SearchFilterSupplierGroup.SelectedValue))
            If rst.IsSuccessful = True Then

                btnFirst.Visible = True
                btnPrevious.Visible = True
                btnNext.Visible = True
                btnLast.Visible = True
                lblCurrentPage.Visible = True
                lbltotalPages.Visible = True
                lblPageText1.Visible = True
                lblPageText2.Visible = True
                ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0)
                rst.ResultSet.Tables(1).Rows.Clear()
                ViewState("Page") = rst.ResultSet.Tables(2).Rows(0)(0)
                rst.ResultSet.Tables(2).Rows.Clear()
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                    ViewState("currentPageNumber") = 1
                End If

                setPages()
                GridView1.DataSource = rst.ResultSet.Tables(0)
                GridView1.DataBind()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub
    Private Sub loadStatupdata()
        Dim rst As New Result
        rst = _objData.GetStartupData()

        ddlResgistrationStatusID.DataSource = rst.ResultSet.Tables(0)
        ddlResgistrationStatusID.DataTextField = "Registration_Status_Name"
        ddlResgistrationStatusID.DataValueField = "Registration_Status_ID"
        ddlResgistrationStatusID.DataBind()
        ddlResgistrationStatusID.Items.Insert(0, New ListItem("-- Select --", ""))

        ddlVendorCategoryID.DataSource = rst.ResultSet.Tables(1)
        ddlVendorCategoryID.DataTextField = "Vendor_Category_Name"
        ddlVendorCategoryID.DataValueField = "Vendor_Category_ID"
        ddlVendorCategoryID.DataBind()
        ddlVendorCategoryID.Items.Insert(0, New ListItem("-- Select --", ""))

        ddlVendorTypeID.DataSource = rst.ResultSet.Tables(2)
        ddlVendorTypeID.DataTextField = "Vendor_Type_Name"
        ddlVendorTypeID.DataValueField = "Vendor_Type_ID"
        ddlVendorTypeID.DataBind()
        ddlVendorTypeID.Items.Insert(0, New ListItem("-- Select --", ""))

        Session("Provinces") = rst.ResultSet.Tables(3)

        imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"

        HttpContext.Current.Session("Distrubutors") = rst.ResultSet.Tables(4)
    End Sub
    Private Function UploadPictureInsert() As Boolean
        If FpEmployeePic.HasFile Then
            If FpEmployeePic.PostedFile.ContentLength <= 2000000000 Then

                Dim filename As String

                filename = User_IDTextBox.Text.Trim + Path.GetExtension(FpEmployeePic.PostedFile.FileName)
                _objData.SupplierLogo = filename
                Dim SaveLocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & filename)
                FpEmployeePic.PostedFile.SaveAs(SaveLocation)
                'imgImage.ImageUrl() = SaveLocation
                Return True
            Else
                lblError.Text = "Supplier logo image size exceeds the limit of 2MB!"
                Return False
            End If
        End If
        Return True
    End Function
    Private Function UploadPictureUpdate(OldImagePath As String) As Boolean


        If FpEmployeePic.HasFile Then
            If FpEmployeePic.PostedFile.ContentLength <= 2000000000 Then
                Dim filename As String
                filename = User_IDTextBox.Text.Trim + Path.GetExtension(FpEmployeePic.PostedFile.FileName)
                Dim savelocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString())
                savelocation = savelocation & filename
                If (File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & filename)) And filename <> "default.png") Then
                    File.Delete(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & (filename)))
                    _objData.SupplierLogo = filename
                    'Dim SaveLocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString()) & filename
                    FpEmployeePic.PostedFile.SaveAs(savelocation)
                    Return True
                ElseIf (Not File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & FpEmployeePic.PostedFile.FileName)) And filename <> "default.png") Then

                    _objData.SupplierLogo = filename
                    'Dim SaveLocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString()) & filename
                    FpEmployeePic.PostedFile.SaveAs(savelocation)
                    Return True

                ElseIf (filename = "default.png") Then
                    lblError.Visible = True
                    lblError.Text = "Default name is reserved for system use kindly rename the filename and try again."
                    Return False
                End If

            Else
                lblError.Text = "Supplier logo image size exceeds the limit of 2MB!"
            End If
        Else
            Dim parts As String() = OldImagePath.Split(New Char() {"/"c})
            _objData.SupplierLogo = parts.LastOrDefault()
            Return True
        End If
        Return False
    End Function
    Private Sub fillddlCity()
        Try
            ddlCity.DataSource = _objData.SelectCityRecord()
            ddlCity.DataTextField = "City_Name"
            ddlCity.DataValueField = "City_ID"
            ddlCity.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub
    Public Sub fillddlCompany(Mode As Integer, Users As String)
        Try

            Dim rst As New Result
            rst = _objData.SelectCompanyRecord(Mode, Users)

            cblCustomerList.DataSource = rst.ResultSet.Tables(0)
            cblCustomerList.DataTextField = "CompanyName"
            cblCustomerList.DataValueField = "CompanyID"
            cblCustomerList.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub
    Public Sub filldllCreditterm()
        Try

            Dim rst As New Result
            rst = _objData.SelectCreditTermRecord()

            CredittermList.DataSource = rst.ResultSet.Tables(0)
            CredittermList.DataTextField = "CreditDays"
            CredittermList.DataValueField = "CreditTermID"
            CredittermList.DataBind()
            CredittermList.Items.Insert(0, New ListItem("-- Select --", ""))
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub
    Public Sub filldllBusinessNature()
        Try

            Dim rst As New Result
            rst = _objData.GetSelectBusinessnatureSetup()

            DropDownListBusinessNature.DataSource = rst.ResultSet.Tables(0)
            DropDownListBusinessNature.DataTextField = "Business_Nature_Name"
            DropDownListBusinessNature.DataValueField = "Business_Nature_ID"
            DropDownListBusinessNature.DataBind()
            DropDownListBusinessNature.Items.Insert(0, New ListItem("-- Select --", ""))

            SearchFilterSupplierGroup.DataSource = rst.ResultSet.Tables(0)
            SearchFilterSupplierGroup.DataTextField = "Business_Nature_Name"
            SearchFilterSupplierGroup.DataValueField = "Business_Nature_ID"
            SearchFilterSupplierGroup.DataBind()
            SearchFilterSupplierGroup.Items.Insert(0, New ListItem("-- All --", ""))

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub
    Public Function GetDate(ByVal strDate As String) As String
        If Not strDate = "" Then
            Dim d1 As String() = strDate.Split("/")
            Dim realDate As String
            realDate = d1(1) & "/" & d1(0) & "/" & d1(2)
            Return realDate
        End If
    End Function
    Public Function fillddlProvince() As DataTable
        Dim dt = CType(Session("Provinces"), DataTable)
        Return dt
    End Function
    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Select Case (e.CommandName)
            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0
            Case "Previous"
                ViewState("currentPageNumber") = (Int32.Parse(lblCurrentPage.Text) - 1)
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("startRowIndex")) - Convert.ToInt32(ViewState("Page")))
            Case "Next"
                ViewState("currentPageNumber") = (Int32.Parse(lblCurrentPage.Text) + 1)
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("startRowIndex")) + Convert.ToInt32(ViewState("Page")))
            Case "Last"
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("Page")) _
                            * (Int32.Parse(lbltotalPages.Text) - 1))
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select

        LoadData()
    End Sub
    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return Convert.ToInt32(Math.Ceiling((totalrows / Convert.ToInt32(ViewState("Page")))))
    End Function
    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState("TotalRows"))).ToString
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") = Nothing, "0", ViewState("currentPageNumber").ToString())

            If ((Int32.Parse(lblCurrentPage.Text) = 0) _
                        Or (Int32.Parse(lbltotalPages.Text) = 0)) Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 1) Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False
                    If (Integer.Parse(lbltotalPages.Text) > 0) Then
                        Me.btnNext.Enabled = True
                        Me.btnLast.Enabled = True
                    Else
                        Me.btnNext.Enabled = False
                        Me.btnLast.Enabled = False
                    End If

                Else
                    btnPrevious.Enabled = True
                    btnFirst.Enabled = True
                End If

                If (Convert.ToInt32(ViewState("currentPageNumber")) = Integer.Parse(lbltotalPages.Text)) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If

            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub
    Private Sub ClearFields()
        Me.txtSupplierID.Text = ""
        Me.User_IDTextBox.Text = ""
        Me.txtSupplierName.Text = ""
        Me.ddlCity.SelectedIndex = 0
        Me.txtContactPerson1.Text = ""
        Me.txtContactPerson2.Text = ""
        Me.txtDesignation.Text = ""
        Me.txtAddress1.Text = ""
        Me.txtAddress2.Text = ""
        Me.txtAddress3.Text = ""
        Me.txtPhoneNo.Text = ""
        Me.txtMobileNo.Text = ""
        Me.txtFaxNo.Text = ""
        Me.txtURL.Text = ""
        Me.txtEmail.Text = ""
        Me.txtSalesTaxNo.Text = ""
        Me.txtNTRNo.Text = ""
        Me.txtEmail.Text = ""
        Me.ddlSupplierType.SelectedIndex = 2
        Me.txtCNICNo.Text = ""
        Me.chkTaxExempt.Checked = False
        Me.txtTECertificateNo.Text = ""
        Me.txtTEExpiryDate.Text = ""
        Me.txtPostalCode.Text = ""
        Me.txtAccountCode.Text = ""
        Me.txtFind.Text = String.Empty
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = True
        Me.ddlVendorTypeID.SelectedIndex = 0
        fillddlCompany(0, "")
        filldllBusinessNature()
        filldllCreditterm()
        ValidityDate.Text = ""
        imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
        Me.txtSupplierCode.Text = ""
        Me.FillgvDetails()
        Me.cpeSupplierDetails.Collapsed = True
        Me.cpeSupplierDetails.ClientState = "true"
        GridView1.DataSource = Nothing
        GridView1.DataBind()

        Session("DistributorDetailTable") = CreateDistributorDetailTable()
        LoadDistributorDetail(Session("DistributorDetailTable"))

        btnSave.Text = "Save"
    End Sub
    Private Sub EnableDisableFields(ByVal Status As Boolean)
        Me.txtSupplierID.Enabled = Status
        Me.txtCompany.Enabled = Status
        Me.txtSupplierCode.Enabled = Status
        Me.txtSupplierName.Enabled = Status
        Me.txtContactPerson1.Enabled = Status
        Me.txtContactPerson2.Enabled = Status
        Me.txtDesignation.Enabled = Status
        Me.txtCNICNo.Enabled = Status
        Me.txtAddress1.Enabled = Status
        Me.txtAddress2.Enabled = Status
        Me.txtAddress3.Enabled = Status
        Me.ddlCity.Enabled = Status
        Me.txtPhoneNo.Enabled = Status
        Me.txtFaxNo.Enabled = Status
        Me.txtMobileNo.Enabled = Status
        Me.txtEmail.Enabled = Status
        Me.txtPostalCode.Enabled = Status
        Me.txtURL.Enabled = Status
        Me.txtNTRNo.Enabled = Status
        Me.txtSalesTaxNo.Enabled = Status
        Me.DropDownListBusinessNature.Enabled = Status
        Me.ddlSupplierType.Enabled = Status
        Me.txtTECertificateNo.Enabled = Status
        Me.txtTEExpiryDate.Enabled = Status
        Me.chkTaxExempt.Enabled = Status
        Me.txtAccountCode.Enabled = Status
        Me.chkIsActive.Enabled = Status
        Me.ddlVendorCategoryID.Enabled = Status
        Me.ddlVendorTypeID.Enabled = Status
        Me.ddlResgistrationStatusID.Enabled = Status
        Me.ValidityDate.Enabled = Status
        Me.User_IDTextBox.Enabled = Status
        Me.CredittermList.Enabled = Status
        Me.txtPassword.Enabled = Status
        Me.txtConfirmPassword.Enabled = Status
        Me.btnSave.Visible = Status
        Me.btnReset.Visible = Status
    End Sub
    Public Function CreateSupplierDetailTable() As DataTable
        Dim dt As DataTable = New DataTable()
        dt.Columns.Add("Supplier_Details_ID")
        dt.Columns.Add("Supplier_ID")
        dt.Columns.Add("Address")
        dt.Columns.Add("Phone")
        dt.Columns.Add("City")
        dt.Columns.Add("Province_ID")
        dt.Columns.Add("Province_Name")
        dt.Columns.Add("FED_Percentage")
        dt.Columns.Add("Sales_Tax_No")
        dt.Columns.Add("Created_By_ID")
        dt.Columns.Add("Created_Date")
        dt.Columns.Add("Modified_By_ID")
        dt.Columns.Add("Modified_Date")
        dt.Columns.Add("Is_Active")
        Return dt
    End Function
    Public Function CreateDistributorDetailTable() As DataTable
        Dim dt As DataTable = New DataTable()
        dt.Columns.Add("Distributor_ID")
        dt.Columns.Add("Distributor_Name")
        dt.Columns.Add("Phone")
        dt.Columns.Add("Contact_Person")
        dt.Columns.Add("Address")
        dt.Columns.Add("Is_Active")
        Return dt
    End Function
    Public Sub FillgvDetails(Optional SupplierID As Long = 0)
        If SupplierID = 0 Then
            Session("SupplierDetailTable") = CreateSupplierDetailTable()
            LoadSupplierDetail(CType(Session("SupplierDetailTable"), DataTable))

        Else
            Dim rst As Result = _objData.GetSupplierDetail(SupplierID)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Session("SupplierDetailTable") = CreateSupplierDetailTable()
                    LoadSupplierDetail(CType(Session("SupplierDetailTable"), DataTable))
                Else
                    Me.gvSupplier.Visible = True
                    Session("SupplierDetailTable") = rst.ResultSet.Tables(0)
                    Me.gvSupplier.DataSource = CType(Session("SupplierDetailTable"), DataTable)
                    Me.gvSupplier.DataBind()
                End If
            Else
                lblError.Text = rst.Message
            End If
        End If
    End Sub

    Public Sub FillDistributorsDetails(Optional Supplier_ID As Long = 0)
        If Supplier_ID = 0 Then
            Session("DistributorDetailTable") = CreateDistributorDetailTable()
            LoadDistributorDetail(CType(Session("DistributorDetailTable"), DataTable))

        Else
            Dim rst As Result = _objData.GetDistributorDetail(Supplier_ID)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Session("DistributorDetailTable") = CreateDistributorDetailTable()
                    LoadDistributorDetail(CType(Session("DistributorDetailTable"), DataTable))
                Else
                    Me.gvSupplier.Visible = True
                    Session("DistributorDetailTable") = rst.ResultSet.Tables(0)
                    Me.gvDistributor.DataSource = CType(Session("DistributorDetailTable"), DataTable)
                    Me.gvDistributor.DataBind()
                End If
                HttpContext.Current.Session("Distrubutors") = rst.ResultSet.Tables(1)
                ViewState("DISTRIB") = rst.ResultSet.Tables(2).Rows(0)(0)
            Else
                lblError.Text = rst.Message
            End If
        End If
    End Sub

    Public Sub LoadDistributorDetail(ByVal dtDistributorDetail As DataTable)
        Me.gvDistributor.Visible = True
        If dtDistributorDetail.Rows.Count = 0 Then
            dtDistributorDetail.Rows.Add(dtDistributorDetail.NewRow())
            Me.gvDistributor.DataSource = dtDistributorDetail
            Me.gvDistributor.DataBind()
            Me.gvDistributor.Rows(0).Visible = False
            Me.gvDistributor.Rows(0).Controls.Clear()
            Me.gvDistributor.Rows(0).Cells.Clear()
        Else
            Me.gvDistributor.DataSource = dtDistributorDetail
            Me.gvDistributor.DataBind()
        End If

        ViewState("DistributorDetailID") = dtDistributorDetail.Rows(dtDistributorDetail.Rows.Count - 1)("Distributor_ID")
        If String.IsNullOrEmpty(ViewState("DistributorDetailID").ToString()) Then
            ViewState("DistributorDetailID") = 0
        End If
    End Sub

    Public Sub LoadSupplierDetail(ByVal dtLoadCatalogItemDetail As DataTable)
        Me.gvSupplier.Visible = True
        If dtLoadCatalogItemDetail.Rows.Count = 0 Then
            dtLoadCatalogItemDetail.Rows.Add(dtLoadCatalogItemDetail.NewRow())
            Me.gvSupplier.DataSource = dtLoadCatalogItemDetail
            Me.gvSupplier.DataBind()
            Me.gvSupplier.Rows(0).Visible = False
            Me.gvSupplier.Rows(0).Controls.Clear()
            Me.gvSupplier.Rows(0).Cells.Clear()
        Else
            Me.gvSupplier.DataSource = dtLoadCatalogItemDetail
            Me.gvSupplier.DataBind()
        End If

        ViewState("SupplierDetailID") = dtLoadCatalogItemDetail.Rows(dtLoadCatalogItemDetail.Rows.Count - 1)("Supplier_Details_ID")
        If String.IsNullOrEmpty(ViewState("SupplierDetailID").ToString()) Then
            ViewState("SupplierDetailID") = 0
        End If
    End Sub

#End Region

#Region "Events"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            _objData = New SupplierBusinessObject
            rfvSupplierID.Enabled = False
            revSupplierID.Enabled = False
            rfvSupplierName.Enabled = True
            rfvNTNo.Enabled = True
            rfPhoneNo.Enabled = True
            rfvCity.Enabled = False
            rfvContactPerson1.Enabled = True
            revTEExpiryDate.Enabled = False
            'rfvTEExpirtyDate.Enabled = False
            ' rfvUserID.Enabled = False

            'Page.ClientScript.RegisterStartupScript(GetType(Page), "test" & UniqueID, "setInterval(function () { start(), 3000);", True)

            If Not Page.IsPostBack Then

                Session("UserName") = User.Identity.Name
                If Session("SecurityUserRights") Is Nothing Then
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.GeneralLedger)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                            Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page.')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    End If
                End If

                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = True Then

                    If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanPrepare") = True Then
                        Me.btnSave.Enabled = True
                        Me.EnableDisableFields(True)
                    Else
                        Me.btnSave.Enabled = False
                        Me.EnableDisableFields(False)
                    End If
                Else
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0
                fillddlCity()
                fillddlCompany(0, "")
                Dim rstCompany As New Result
                rstCompany = _objData.SelectCompanyRecord(0, "")

                Dim values As List(Of String) = New List(Of String)()

                For Value As Integer = 0 To 1

                    values.Add(rstCompany.ResultSet.Tables(0).Rows(Value).Item(1))
                    cblCustomerList.Items(Value).Selected = True

                Next
                Dim str As String = String.Join(",", values.ToArray())
                txtCompany.Text = str
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0
                loadStatupdata()
                filldllCreditterm()
                filldllBusinessNature()
                Me.FillgvDetails()
                Me.FillDistributorsDetails()
                ViewState("DISTRIB") = String.Empty
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtSupplierID.Text = "" Then
                rfvSupplierName.Enabled = True
                rfvCity.Enabled = True
                rfvNTNo.Enabled = True
                rfPhoneNo.Enabled = True
                rfvContactPerson1.Enabled = True
                revTEExpiryDate.Enabled = True
                'rfvTEExpirtyDate.Enabled = True

                If (Me.User_IDTextBox.Text = String.Empty) Then
                    ' rfvUserID.Enabled = False
                    rePwd.Enabled = False
                    ' rfvConfirmPassword.Enabled = False
                    cvPWD.Enabled = False
                End If

                Page.Validate()

                If Page.IsValid = True Then

                    If (getSupplier(Me.txtSupplierName.Text) = False) Then
                        lblError.Text = "Supplier already exists."
                        Exit Sub
                    End If

                    If (Me.User_IDTextBox.Text <> String.Empty) Then
                        If Not Membership.GetUser(Me.User_IDTextBox.Text) Is Nothing Then
                            lblError.Text = "User ID already exists."
                            Exit Sub
                        End If
                    End If

                    _objData.SupplierName = Me.txtSupplierName.Text.Trim()
                    _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()
                    _objData.Designation = Me.txtDesignation.Text.Trim()
                    _objData.CNICNo = Me.txtCNICNo.Text.Trim()
                    _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
                    _objData.Address1 = Me.txtAddress1.Text.Trim()
                    _objData.Address2 = Me.txtAddress2.Text.Trim()
                    _objData.Address3 = Me.txtAddress3.Text.Trim()
                    _objData.CityID = Me.ddlCity.SelectedValue
                    _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
                    _objData.MobileNo = Me.txtMobileNo.Text.Trim()
                    _objData.FaxNo = Me.txtFaxNo.Text.Trim()
                    _objData.PostalCode = Me.txtPostalCode.Text.Trim()
                    _objData.Email = Me.txtEmail.Text.Trim()
                    _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()
                    _objData.NTRNo = Me.txtNTRNo.Text
                    _objData.SupplierType = IIf(ddlSupplierType.SelectedValue = "", 2, ddlSupplierType.SelectedValue)
                    _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
                    _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text

                    User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")

                    _objData.UserID = User_IDTextBox.Text.Trim

                    _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "", 0, ddlVendorCategoryID.SelectedValue)
                    _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "", 0, ddlVendorTypeID.SelectedValue)
                    _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "", 0, ddlResgistrationStatusID.SelectedValue)

                    If Me.txtTEExpiryDate.Text = "" Then
                        _objData.TaxExemptExpiryDate = Nothing  'SqlDateTime.Null
                    Else
                        _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
                    End If

                    _objData.URL = Me.txtURL.Text
                    _objData.COAID = Me.txtAccountCode.Text
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.CreatedByID = User.Identity.Name.Trim()
                    _objData.CreatedDate = DateTime.Now
                    _objData.SupplierCode = Me.txtSupplierCode.Text.Trim()
                    _objData.Companies = Me.txtCompany.Text
                    _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "", 0, DropDownListBusinessNature.SelectedValue)
                    If Me.ValidityDate.Text = "" Then
                        _objData.ValidityDate = Nothing
                        '_objData.TaxExemptExpiryDate = SqlDateTime.Null
                    Else
                        _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
                    End If

                    _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "", 0, Me.CredittermList.SelectedValue)
                    If Me.UploadPictureInsert() Then

                        _RetVal = _objData.InsertRecord(CType(Session("SupplierDetailTable"), DataTable), CType(Session("DistributorDetailTable"), DataTable))
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblError.Text = "The given Supplier Code, NT No. or CNIC No. is already exist."
                        Else
                            If User_IDTextBox.Text <> "" Then
                                Dim Membershipinsertrecord As Boolean = CreateUser(User_IDTextBox.Text, txtPassword.Text, txtSupplierName.Text, UserProfileInfo.GetProfile.CompanyID, chkIsActive.Checked, txtEmail.Text)
                            End If

                            If (txtFind.Text = String.Empty) Then
                                txtFind.Text = Me.txtSupplierName.Text
                            End If
                            ClearFields()
                            LoadData()
                            Session("DistributorDetailTable") = CreateDistributorDetailTable()
                            LoadDistributorDetail(Session("DistributorDetailTable"))
                            lblError.Text = "Record has been saved successfully."
                        End If
                    End If
                End If

            ElseIf Not Me.txtSupplierID.Text = "" Then
                rfvSupplierID.Enabled = True
                revSupplierID.Enabled = True
                rfvSupplierName.Enabled = True
                rfvNTNo.Enabled = True
                rfvCity.Enabled = True
                rfPhoneNo.Enabled = False
                rfvContactPerson1.Enabled = True
                revTEExpiryDate.Enabled = True

                If Not txtPassword.Text.Trim = String.Empty Then
                    cvPWD.Enabled = True
                    rePwd.Enabled = True
                    'rfvConfirmPassword.Enabled = True
                Else
                    ' rfvConfirmPassword.Enabled = False
                    cvPWD.Enabled = False
                    rePwd.Enabled = False
                End If

                Page.Validate()
                If Page.IsValid = True Then

                    _objData.SupplierID = Me.txtSupplierID.Text.Trim()
                    _objData.SupplierName = Me.txtSupplierName.Text.Trim()
                    _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()
                    _objData.Designation = Me.txtDesignation.Text.Trim()
                    _objData.CNICNo = Me.txtCNICNo.Text.Trim()
                    _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
                    _objData.Address1 = Me.txtAddress1.Text.Trim()
                    _objData.Address2 = Me.txtAddress2.Text.Trim()
                    _objData.Address3 = Me.txtAddress3.Text.Trim()
                    _objData.CityID = Me.ddlCity.SelectedValue
                    _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
                    _objData.MobileNo = Me.txtMobileNo.Text.Trim()
                    _objData.FaxNo = Me.txtFaxNo.Text.Trim()
                    _objData.PostalCode = Me.txtPostalCode.Text.Trim()
                    _objData.Email = Me.txtEmail.Text.Trim()
                    _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()
                    _objData.NTRNo = Me.txtNTRNo.Text.Trim()
                    _objData.SupplierType = Me.ddlSupplierType.SelectedValue
                    _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
                    _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text

                    _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "", 0, ddlVendorCategoryID.SelectedValue)
                    _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "", 0, ddlVendorTypeID.SelectedValue)
                    _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "", 0, ddlResgistrationStatusID.SelectedValue)
                    _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "", 0, DropDownListBusinessNature.SelectedValue)
                    If Me.ValidityDate.Text = "" Then
                        _objData.ValidityDate = Nothing
                        '_objData.TaxExemptExpiryDate = SqlDateTime.Null
                    Else
                        _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
                    End If

                    _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "", 0, Me.CredittermList.SelectedValue)
                    '_objData.TaxExemptExpiryDate = IIf(Me.txtTEExpiryDate.Text = "", Nothing, GetDate(Me.txtTEExpiryDate.Text))
                    If Me.txtTEExpiryDate.Text = "" Then
                        _objData.TaxExemptExpiryDate = Nothing
                        '_objData.TaxExemptExpiryDate = SqlDateTime.Null
                    Else
                        _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
                    End If

                    _objData.URL = Me.txtURL.Text
                    _objData.COAID = Me.txtAccountCode.Text
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)
                    User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")

                    _objData.UserID = User_IDTextBox.Text.Trim

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _objData.SupplierCode = txtSupplierCode.Text.Trim()
                    _objData.Companies = txtCompany.Text.Trim
                    If Me.UploadPictureUpdate(imgImage.ImageUrl()) Then
                        _RetVal = _objData.UpdateRecord(CType(Session("SupplierDetailTable"), DataTable), CType(Session("DistributorDetailTable"), DataTable))
                        _ReturnValue = _RetVal.Split(";")
                    Else
                        Exit Sub
                    End If

                    If _ReturnValue(0) = "0" Then
                        lblError.Text = "The given Supplier Code, NT No. or CNIC No. is already exist."
                    Else

                        If Me.UploadPictureUpdate(imgImage.ImageUrl()) Then
                            Dim Membershipinsertrecord As Boolean = CreateUser(User_IDTextBox.Text, txtPassword.Text, txtSupplierName.Text, UserProfileInfo.GetProfile.CompanyID, chkIsActive.Checked, txtEmail.Text)
                        Else
                            Exit Sub
                        End If

                        If (txtFind.Text = String.Empty) Then
                            txtFind.Text = Me.txtSupplierName.Text
                        End If

                        ClearFields()
                        LoadData()
                        Session("DistributorDetailTable") = CreateDistributorDetailTable()
                        LoadDistributorDetail(Session("DistributorDetailTable"))
                        lblError.Text = "Record has been updated successfully."
                    End If
                End If
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try

    End Sub
    Private Function getSupplier(ByVal _SupplierName As String) As Boolean
        Dim _myTable As Result
        Try
            _myTable = _objData.getSupplier(txtSupplierName.Text)
            If _myTable.ResultSet.Tables(0).Rows.Count > 0 Then
                Return False
            Else
                Return True
            End If
            Return False
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Function
    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub
    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0
        LoadData()
    End Sub
    Protected Sub gvDistributor_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dt As DataTable = CType(Session("DistributorDetailTable"), DataTable)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()
        Session("DistributorDetailTable") = dt
        Me.LoadDistributorDetail(dt)
    End Sub
    Protected Sub btnSearchItem_Click(sender As Object, e As EventArgs)

        If Not String.IsNullOrWhiteSpace(txtDistributorSearch.Text) Then

            lblError.Text = Nothing

            For Each gvr As GridViewRow In gvDistributor.Rows

                Dim lblDistributorID As Label = DirectCast(gvr.FindControl("lblDistributorID"), Label)

                If lblDistributorID.Text <> String.Empty Then
                    If ViewState("DISTRIB").ToString().Contains(hdnDistributorSearch.Value) Then
                        lblError.Text = "Distributor already exists."
                        Return
                    End If
                End If

                If Not String.IsNullOrWhiteSpace(lblDistributorID.Text) Then

                    ViewState("DISTRIB") += String.Concat(",", hdnDistributorSearch.Value)

                    Dim rst1 As Result = _objData.GET_SELECTED_DISTRIBUTOR_LIST(ViewState("DISTRIB"), txtSupplierID.Text)

                    txtDistributorSearch.Text = String.Empty
                    hdnDistributorSearch.Value = String.Empty

                    Session("DistributorDetailTable") = rst1.ResultSet.Tables(0)

                    LoadDistributorDetail(Session("DistributorDetailTable"))
                    Exit For
                Else

                    ViewState("DISTRIB") += String.Concat(",", hdnDistributorSearch.Value)

                    Dim rst1 As Result = _objData.GET_SELECTED_DISTRIBUTOR_LIST(ViewState("DISTRIB"), txtSupplierID.Text)
                    Session("DistributorDetailTable") = rst1.ResultSet.Tables(0)
                    txtDistributorSearch.Text = String.Empty
                    hdnDistributorSearch.Value = String.Empty

                    LoadDistributorDetail(Session("DistributorDetailTable"))

                    Exit For
                End If

            Next

        End If

    End Sub
    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged

        Dim rst As New Result

        btnSave.Text = "Update"
        Dim row As GridViewRow = GridView1.SelectedRow
        Me.txtSupplierID.Text = row.Cells(1).Text
        Me.txtSupplierCode.Text = row.Cells(2).Text.Trim
        Me.txtSupplierName.Text = row.Cells(3).Text

        Me.txtContactPerson1.Text = row.Cells(4).Text.Trim
        Me.txtContactPerson2.Text = row.Cells(5).Text.Trim
        Me.txtDesignation.Text = row.Cells(6).Text.Trim
        Me.txtCNICNo.Text = row.Cells(7).Text.Trim

        Me.txtAddress1.Text = row.Cells(8).Text.Trim
        Me.txtAddress2.Text = row.Cells(9).Text.Trim
        Me.txtAddress3.Text = row.Cells(10).Text.Trim
        Me.ddlCity.SelectedValue = row.Cells(37).Text.Trim

        Me.txtPhoneNo.Text = row.Cells(12).Text.Trim
        Me.txtFaxNo.Text = row.Cells(13).Text.Trim
        Me.txtMobileNo.Text = row.Cells(14).Text.Trim
        Me.txtEmail.Text = row.Cells(15).Text.Trim
        Me.txtPostalCode.Text = row.Cells(16).Text.Trim

        Me.txtURL.Text = row.Cells(17).Text.Trim
        Me.txtNTRNo.Text = row.Cells(18).Text.Trim
        Me.txtSalesTaxNo.Text = row.Cells(19).Text.Trim

        Me.DropDownListBusinessNature.SelectedValue = row.Cells(35).Text.Trim ''end me
        Me.ddlSupplierType.SelectedValue = row.Cells(38).Text

        Me.chkTaxExempt.Checked = IIf(row.Cells(24).Text = "Yes", True, False)
        Me.txtTECertificateNo.Text = row.Cells(22).Text.Trim
        Me.txtTEExpiryDate.Text = row.Cells(23).Text.Trim

        Me.txtAccountCode.Text = row.Cells(25).Text.Trim
        Me.chkIsActive.Checked = IIf(row.Cells(32).Text = "Yes", True, False)

        Me.ddlVendorCategoryID.SelectedValue = IIf(row.Cells(39).Text.Trim() <> "0", row.Cells(39).Text.Trim, "")
        Me.ddlVendorTypeID.SelectedValue = IIf(row.Cells(38).Text.Trim() <> "0", row.Cells(38).Text.Trim, "") ''row.Cells(29).Text.Trim
        Me.ddlResgistrationStatusID.SelectedValue = IIf(row.Cells(36).Text.Trim() <> "0", row.Cells(36).Text.Trim, "") '' row.Cells(31).Text.Trim
        Me.User_IDTextBox.Text = row.Cells(30).Text.Trim.ToLower()
        Me.CredittermList.SelectedValue = IIf(row.Cells(34).Text.Trim() <> "0", row.Cells(34).Text.Trim, "") 'row.Cells(34).Text.Trim
        Me.ValidityDate.Text = String.Format("{0:yyyy-MM-dd}", row.Cells(29).Text.Trim)

        If String.IsNullOrWhiteSpace(User_IDTextBox.Text.Trim.ToLower()) Then

            User_IDTextBox.Enabled = True

            lblPassword.Visible = True
            lblConfirmPassword.Visible = True
            txtPassword.Visible = True
            txtConfirmPassword.Visible = True
            rfvPassword.Enabled = True
            rfvConfirmPassword.Enabled = True
            spnlblpassword.Visible = True
            spnconfirmpassword.Visible = True
        Else

            User_IDTextBox.Enabled = False

            lblPassword.Visible = False
            lblConfirmPassword.Visible = False
            txtPassword.Visible = False
            txtConfirmPassword.Visible = False
            rfvPassword.Enabled = False
            rfvConfirmPassword.Enabled = False
            spnlblpassword.Visible = False
            spnconfirmpassword.Visible = False
        End If

        txtSupplierName.Enabled = False
        txtNTRNo.Enabled = False
        txtCompany.Enabled = False

        rst = _objData.SelectCompanyRecord(1, row.Cells(30).Text.Trim)

        Dim values As List(Of String) = New List(Of String)()

        For Value As Integer = 0 To 1

            Dim a = rst.ResultSet.Tables(0).Rows(Value).Item(2)
            If a = 1 Then
                values.Add(rst.ResultSet.Tables(0).Rows(Value).Item(1))
                cblCustomerList.Items(Value).Selected = True
            Else
                cblCustomerList.Items(Value).Selected = False
            End If
        Next
        Dim str As String = String.Join(",", values.ToArray())
        txtCompany.Text = str


        If row.Cells(33).Text IsNot Nothing And row.Cells(33).Text <> "" Then
            If (File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & row.Cells(33).Text))) Then
                imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & row.Cells(33).Text
            Else
                imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
            End If
        Else
            imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
        End If
        Me.FillgvDetails(txtSupplierID.Text)
        Me.FillDistributorsDetails(txtSupplierID.Text)

    End Sub
    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean) As Boolean
        Dim newUser As MembershipUser = Nothing
        Try
            Dim myProfile As ProfileCommon
            Dim Status As MembershipCreateStatus
            Dim strRole As String = String.Empty
            newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
            If newUser Is Nothing Then
                'Error Registering User
                Me.lblError.Text = GetErrorMessage(Status)
                Me.lblError.ForeColor = System.Drawing.Color.Red
                Return False
            Else
                Roles.AddUserToRole(newUser.UserName, "EFinancial")
                Roles.AddUserToRole(newUser.UserName, "Procurement")
                Roles.AddUserToRole(newUser.UserName, "PMS")
                Roles.AddUserToRole(newUser.UserName, "Inventory")
                Roles.AddUserToRole(newUser.UserName, "Invoicing")
                Roles.AddUserToRole(newUser.UserName, "HRM")
                'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
                myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
                'Default Membership Properties for All Users
                myProfile.Member.UserName = newUser.UserName
                myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
                myProfile.Member.IsActive = IsActive
                myProfile.Member.Email = Email
                myProfile.Member.User_Type = "E"
                'FOR ALL USERS
                myProfile.PersonalInfo.DisplayName = FullName
                myProfile.PersonalInfo.CompanyID = CompanyID
                myProfile.Save()
                Return True
            End If
        Catch exM As MembershipCreateUserException
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        Catch exP As Exception
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        End Try
    End Function
    Function CreateUserSupplier(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean) As Boolean
        Dim newUser As MembershipUser = Nothing
        Try
            Dim myProfile As ProfileCommon
            Dim Status As MembershipCreateStatus
            Dim strRole As String = String.Empty
            newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
            If newUser Is Nothing Then
                'Error Registering User
                Me.lblError.Text = GetErrorMessage(Status)
                Me.lblError.ForeColor = System.Drawing.Color.Red
                Return False
            Else
                Roles.AddUserToRole(newUser.UserName, "EFinancial")
                Roles.AddUserToRole(newUser.UserName, "Procurement")
                Roles.AddUserToRole(newUser.UserName, "PMS")
                Roles.AddUserToRole(newUser.UserName, "Inventory")
                Roles.AddUserToRole(newUser.UserName, "Invoicing")
                Roles.AddUserToRole(newUser.UserName, "HRM")
                'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
                myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
                'Default Membership Properties for All Users
                myProfile.Member.UserName = newUser.UserName
                myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
                myProfile.Member.IsActive = IsActive
                myProfile.Member.Email = Email
                myProfile.Member.User_Type = "S"
                'FOR ALL USERS
                myProfile.PersonalInfo.DisplayName = FullName
                myProfile.PersonalInfo.CompanyID = CompanyID
                myProfile.Save()
                Return True
            End If
        Catch exM As MembershipCreateUserException
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        Catch exP As Exception
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        End Try
    End Function
    Public Function GetErrorMessage(ByVal status As MembershipCreateStatus) As String
        Select Case status
            Case MembershipCreateStatus.DuplicateUserName
                Return "The User ID is already assigned, please enter a new User ID!"
            Case MembershipCreateStatus.DuplicateEmail
                Return "The Email Address is already assigned, please enter a new Email Address!"
            Case MembershipCreateStatus.InvalidPassword
                Return "The Password is invalid, please enter a valid password!"
            Case MembershipCreateStatus.InvalidEmail
                Return "The Email is invalid, please try again!"
            Case MembershipCreateStatus.InvalidAnswer
                Return "The password retrieval answer provided is invalid, please try again!"
            Case MembershipCreateStatus.InvalidQuestion
                Return "The password retrieval question provided is invalid, please try again!"
            Case MembershipCreateStatus.InvalidUserName
                Return "The User ID is invalid, please try again!"
            Case MembershipCreateStatus.ProviderError
                Return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case MembershipCreateStatus.UserRejected
                Return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case Else
                Return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator."
        End Select
    End Function
    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean, ByVal Email As String) As Boolean
        Dim newUser As MembershipUser = Nothing

        Dim myProfile As ProfileCommon
        Dim Status As MembershipCreateStatus
        Dim strRole As String = String.Empty

        newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
        If newUser Is Nothing Then
            'Error Registering User
            Me.lblError.Text = GetErrorMessage(Status)
            Me.lblError.ForeColor = System.Drawing.Color.Red
            Return False
        Else
            myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
            'Default Membership Properties for All Users
            myProfile.Member.UserName = newUser.UserName
            myProfile.Member.RoleName = "Supplier"
            myProfile.Member.IsActive = IsActive
            myProfile.Member.Email = Email
            'FOR ALL USERS
            myProfile.PersonalInfo.DisplayName = FullName
            myProfile.PersonalInfo.CompanyID = CompanyID
            myProfile.Member.User_Type = "S"
            myProfile.Save()
            Return True
        End If

    End Function
    Protected Sub cblCustomerList_TextChanged(sender As Object, e As EventArgs)
        Dim values As List(Of String) = New List(Of String)()
        For crt = 0 To cblCustomerList.Items.Count - 1
            If cblCustomerList.Items(crt).Selected Then
                values.Add(cblCustomerList.Items(crt).Text)

            End If
        Next
        Dim str As String = String.Join(",", values.ToArray())
        txtCompany.Text = str
    End Sub
    Protected Sub gvSupplier_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        lblError.Text = String.Empty
        If e.CommandName.Equals("Add") Then
            Dim rfvAddress As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvAddress"), RequiredFieldValidator)
            rfvAddress.Enabled = True
            Dim rfvPhone As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvPhone"), RequiredFieldValidator)
            rfvPhone.Enabled = True
            Dim rfvCity As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvCity"), RequiredFieldValidator)
            rfvCity.Enabled = True
            Dim rfvProvince As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvProvince"), RequiredFieldValidator)
            rfvProvince.Enabled = True
            Dim rfvSalesTaxNo As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvSalesTaxNo"), RequiredFieldValidator)
            rfvSalesTaxNo.Enabled = True
            Dim txtAddress As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtAddress"), TextBox)
            Dim txtPhone As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtPhone"), TextBox)
            Dim txtCity As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtCity"), TextBox)
            Dim ddlProvince As DropDownList = CType(Me.gvSupplier.FooterRow.FindControl("ddlProvince"), DropDownList)
            Dim txtSalesTaxNo As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtSalesTaxNumber"), TextBox)
            Dim chkIsActive As CheckBox = CType(Me.gvSupplier.FooterRow.FindControl("chkIsActive"), CheckBox)

            Page.Validate("AddDetail")

            If Page.IsValid Then
                If gvSupplier.Rows.Count > 0 Then
                    Dim dt As DataTable = CType(Session("SupplierDetailTable"), DataTable)
                    If Me.gvSupplier.Rows(0).Visible = False Then
                        dt.Rows.Clear()
                    End If
                    Dim dr As DataRow = dt.NewRow()
                    dr("Supplier_ID") = txtSupplierID.Text
                    dr("Address") = txtAddress.Text
                    dr("Phone") = txtPhone.Text
                    dr("City") = txtCity.Text
                    dr("Province_ID") = ddlProvince.SelectedValue
                    dr("Province_Name") = ddlProvince.SelectedItem
                    dr("FED_Percentage") = Convert.ToDecimal(0)
                    dr("Sales_Tax_No") = txtSalesTaxNo.Text.ToString()
                    dr("Created_By_ID") = Convert.ToInt64(AppUtility.GetEmployeeID)
                    dr("Is_Active") = chkIsActive.Checked
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    Session("SupplierDetailTable") = dt
                    gvSupplier.DataSource = dt
                    gvSupplier.DataBind()
                Else
                    lblError.Text = "Supplier delivery location details are required."
                End If
            End If
        End If
    End Sub
    Protected Sub gvSupplier_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        lblError.Text = String.Empty
        Dim editindex = e.RowIndex
        Dim rfvAddress As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(0).FindControl("rfvAddress2"), RequiredFieldValidator)
        rfvAddress.Enabled = True
        Dim rfvPhone As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(1).FindControl("rfvPhone2"), RequiredFieldValidator)
        rfvPhone.Enabled = True
        Dim rfvCity As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(2).FindControl("rfvCity2"), RequiredFieldValidator)
        rfvCity.Enabled = True
        Dim rfvProvince As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(3).FindControl("rfvProvince2"), RequiredFieldValidator)
        rfvProvince.Enabled = True
        Dim rfvSalesTaxNo2 As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(4).FindControl("rfvSalesTaxNo2"), RequiredFieldValidator)
        rfvSalesTaxNo2.Enabled = True

        Page.Validate("AddDetail")

        If Page.IsValid Then
            Dim updateindex = e.RowIndex
            Dim ddlProvince As DropDownList = TryCast(gvSupplier.Rows(updateindex).FindControl("ddlProvince"), DropDownList)
            Dim IsActive As Boolean = CType(Me.gvSupplier.Rows(updateindex).FindControl("chkIsActive2"), CheckBox).Checked
            If IsActive = False Then
                Dim rst As Result = _objData.CheckCatalogProvince(txtSupplierID.Text.ToString().Trim(), ddlProvince.SelectedValue.ToString().Trim())
                If rst.IsSuccessful And Not rst.ResultSet.Tables(0) Is Nothing And rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    lblError.Visible = True
                    lblError.Text = "Please first remove the Province from Item Catalogue."
                    Exit Sub
                End If
            End If
            Dim dt As DataTable = CType(Session("SupplierDetailTable"), DataTable)

            dt.Rows(updateindex)("Address") = CType(Me.gvSupplier.Rows(updateindex).FindControl("txtAddress2"), TextBox).Text
            dt.Rows(updateindex)("Phone") = CType(Me.gvSupplier.Rows(updateindex).FindControl("txtPhone2"), TextBox).Text
            dt.Rows(updateindex)("City") = CType(Me.gvSupplier.Rows(updateindex).FindControl("txtCity2"), TextBox).Text
            dt.Rows(updateindex)("Province_ID") = ddlProvince.SelectedValue
            dt.Rows(updateindex)("Province_Name") = ddlProvince.SelectedItem
            dt.Rows(updateindex)("FED_Percentage") = Convert.ToDecimal(0)
            dt.Rows(updateindex)("Sales_Tax_No") = Convert.ToDecimal(CType(Me.gvSupplier.Rows(updateindex).FindControl("txtSalesTaxNumber2"), TextBox).Text.ToString())
            dt.Rows(updateindex)("Modified_By_ID") = Convert.ToInt64(AppUtility.GetEmployeeID)
            dt.Rows(updateindex)("Is_Active") = IsActive
            dt.AcceptChanges()
            Session("SupplierDetailTable") = dt
            Me.gvSupplier.EditIndex = -1
            Me.gvSupplier.DataSource = dt
            Me.gvSupplier.DataBind()
        End If
    End Sub
    Protected Sub gvSupplier_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        lblError.Text = String.Empty
        Dim dt As DataTable = CType(Session("SupplierDetailTable"), DataTable)
        Me.gvSupplier.EditIndex = -1
        Me.gvSupplier.DataSource = dt
        Me.gvSupplier.DataBind()
        Me.gvSupplier.FooterRow.Visible = True
    End Sub
    Protected Sub gvSupplier_RowEditing(sender As Object, e As GridViewEditEventArgs)
        lblError.Text = String.Empty
        Dim dt As DataTable = CType(Session("SupplierDetailTable"), DataTable)
        Dim editindex As Int32 = e.NewEditIndex
        Me.gvSupplier.EditIndex = editindex
        Me.gvSupplier.DataSource = dt
        Me.gvSupplier.DataBind()
        Dim ddlProvince As DropDownList = TryCast(gvSupplier.Rows(editindex).FindControl("ddlProvince"), DropDownList)
        ddlProvince.SelectedValue = dt.Rows(editindex)("Province_ID").ToString()

        ddlProvince.Enabled = False
        Me.gvSupplier.FooterRow.Visible = False
    End Sub
#End Region

#Region "Web Method"

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetDistrubutorsName(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Distrubutors"), DataTable)

        If (Not (dt) Is Nothing) Then

            dv = dt.Copy().DefaultView
            dv.RowFilter = "Supplier_Name LIKE '%" + prefixText + "%' "
            dv.Sort = "Supplier_Name ASC"

            Dim c As String = prefixText
            Dim index As Integer = 0

            For Each dvr As DataRowView In dv

                If (index <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Supplier_ID").ToString + " | " + dvr("Supplier_Name").ToString, dvr("Supplier_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

#End Region

End Class
