Imports System.Data
Imports HumanResource.HumanResourceBOL
Imports Security.SecurityBOL
Imports Modules.Common

Partial Class MasterBranchSetup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As BranchBusinessObject
    Dim FormID As Integer = 3
#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            Dim rst As Result
            rst = _objData.SelectAllRecord(AppUtility.SelectedCompanyID, txtFindBranchName.Text.Trim())
            GridView1.DataSource = rst.ResultSet.Tables(0)
            GridView1.DataBind()
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub loadStartUpdata()

        Dim rst As Result
        Dim CompanyId As Integer
        CompanyId = AppUtility.SelectedCompanyID
        rst = _objData.GetStartUpData(CompanyId)
        ddlCompany.DataSource = rst.ResultSet.Tables(0)
        ddlCompany.DataTextField = "Company_Name"
        ddlCompany.DataValueField = "Company_ID"
        ddlCompany.DataBind()

        ddlCompanySearch.DataSource = rst.ResultSet.Tables(0)
        ddlCompanySearch.DataTextField = "Company_Name"
        ddlCompanySearch.DataValueField = "Company_ID"
        ddlCompanySearch.DataBind()

        ddlRootBranch.DataSource = rst.ResultSet.Tables(1)
        ddlRootBranch.DataTextField = "Branch_Name"
        ddlRootBranch.DataValueField = "Branch_ID"
        ddlRootBranch.DataBind()
        Me.ddlRootBranch.Items.Insert(0, New ListItem("< None >", "0"))

        ddlCity.DataSource = rst.ResultSet.Tables(2)
        ddlCity.DataTextField = "City_Name"
        ddlCity.DataValueField = "City_ID"
        ddlCity.DataBind()
        Me.ddlCity.Items.Insert(0, New ListItem("-- Select --", ""))

        HttpContext.Current.Session("Employee") = rst.ResultSet.Tables(3)

    End Sub

    Private Sub ClearFields()
        Me.txtBranchID.Text = ""
        Me.txtBranchName.Text = ""
        Me.ddlCompany.SelectedIndex = 0
        Me.ddlRootBranch.SelectedIndex = 0
        Me.ddlCity.SelectedIndex = 0
        Me.ddlBranchType.SelectedIndex = 0        
        Me.hdnContactPerson1.Value = ""
        Me.txtContactPerson1.Text = ""        
        Me.hdnContactPerson2.Value = ""
        Me.txtContactPerson2.Text = ""
        Me.txtAddress1.Text = ""
        Me.txtAddress2.Text = ""
        Me.txtPhoneNo.Text = ""
        Me.txtMobileNo.Text = ""
        Me.txtFaxNo.Text = ""
        Me.txtURL.Text = ""
        Me.txtEmail.Text = ""
        Me.txtPostalCode.Text = ""
        Me.txtAccountCode.Text = ""
        Me.lblError.Text = ""
        Me.txtBranchCode.Text = ""
        Me.chkIsActive.Checked = True
        Me.GridView1.SelectedIndex = -1
        rfvBranchID.Enabled = False
        revBranchID.Enabled = False
        rfvBranchName.Enabled = False
        rfvCompany.Enabled = False
        rfvCity.Enabled = False
        rfvBranchType.Enabled = False
        rfvContactPerson1.Enabled = False
        btnSave.Text = "Save"
    End Sub

#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            _objData = New BranchBusinessObject
            rfvBranchID.Enabled = False
            revBranchID.Enabled = False
            rfvBranchName.Enabled = False
            rfvCompany.Enabled = False
            ddlCompany.Enabled = False
            ddlCompanySearch.Enabled = False
            rfvBranchType.Enabled = False
            rfvCity.Enabled = False
            rfvContactPerson1.Enabled = False

            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                If Session("SecurityUserRights") Is Nothing Then
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                            Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    End If
                End If

                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanPrepare") = False Then
                    Me.btnSave.Enabled = False

                    If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    Me.btnSave.Enabled = True
                End If
                loadStartUpdata()
                ''fillDDL()
                ''LoadData()
            End If
            'Me.btnCOAID.Attributes.Add("onClick", "DisplayAccountWindow();")

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtBranchID.Text = "" Then
                rfvBranchName.Enabled = True
                rfvCompany.Enabled = True
                rfvCity.Enabled = True
                rfvBranchType.Enabled = True
                rfvContactPerson1.Enabled = True                

                Page.Validate()

                If Page.IsValid = True Then
                    _objData.BranchName = Me.txtBranchName.Text
                    _objData.CompanyID = Me.ddlCompany.SelectedValue
                    _objData.RootBranchID = Me.ddlRootBranch.SelectedValue
                    _objData.BranchType = Me.ddlBranchType.SelectedValue
                    _objData.ContactPerson1 = IIf(Me.hdnContactPerson2.Value = "", 0, Me.hdnContactPerson1.Value)
                    _objData.ContactPerson2 = IIf(Me.hdnContactPerson2.Value = "", 0, Me.hdnContactPerson2.Value)
                    _objData.Address1 = Me.txtAddress1.Text
                    _objData.Address2 = Me.txtAddress2.Text
                    _objData.CityID = Me.ddlCity.SelectedValue
                    _objData.PhoneNo = Me.txtPhoneNo.Text
                    _objData.MobileNo = Me.txtMobileNo.Text
                    _objData.FaxNo = Me.txtFaxNo.Text
                    _objData.PostalCode = Me.txtPostalCode.Text
                    _objData.Email = Me.txtEmail.Text
                    _objData.URL = Me.txtURL.Text
                    _objData.COAID = Me.txtAccountCode.Text
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)
                    _objData.BranchCode = txtBranchCode.Text.Trim
                    _objData.CreatedByID = User.Identity.Name
                    _objData.CreatedDate = DateTime.Now
                    _RetVal = _objData.InsertRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                                              
                        ClearFields()
                        LoadData()
                        lblError.Text = "Record has been saved successfully."
                    End If
                End If

            ElseIf Not Me.txtBranchID.Text = "" Then
                rfvBranchID.Enabled = True
                revBranchID.Enabled = True
                rfvBranchName.Enabled = True
                rfvCompany.Enabled = True
                rfvCity.Enabled = True
                rfvBranchType.Enabled = True
                rfvContactPerson1.Enabled = True                

                Page.Validate()
                If Page.IsValid = True Then
                    _objData.BranchID = Me.txtBranchID.Text
                    _objData.BranchName = Me.txtBranchName.Text
                    _objData.CompanyID = Me.ddlCompany.SelectedValue
                    _objData.RootBranchID = Me.ddlRootBranch.SelectedValue
                    _objData.BranchType = Me.ddlBranchType.SelectedValue
                    _objData.ContactPerson1 = Me.hdnContactPerson1.Value
                    _objData.ContactPerson2 = Me.hdnContactPerson2.Value
                    _objData.Address1 = Me.txtAddress1.Text
                    _objData.Address2 = Me.txtAddress2.Text
                    _objData.CityID = Me.ddlCity.SelectedValue
                    _objData.PhoneNo = Me.txtPhoneNo.Text
                    _objData.MobileNo = Me.txtMobileNo.Text
                    _objData.FaxNo = Me.txtFaxNo.Text
                    _objData.PostalCode = Me.txtPostalCode.Text
                    _objData.Email = Me.txtEmail.Text
                    _objData.URL = Me.txtURL.Text
                    _objData.COAID = Me.txtAccountCode.Text
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)
                    _objData.BranchCode = txtBranchCode.Text.Trim

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        'Alert.Show(_ReturnValue(1
                        ClearFields()
                        LoadData()
                        lblError.Text = "Record has been updated successfully."
                    End If
                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try

    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Me.lblError.Text = String.Empty
        Dim row As GridViewRow = GridView1.SelectedRow
        btnSave.Text = "Update"
        Me.txtBranchID.Text = row.Cells(1).Text
        Me.txtBranchName.Text = row.Cells(2).Text
        Me.ddlCompany.SelectedValue = row.Cells(3).Text
        Me.ddlRootBranch.SelectedValue = IIf(row.Cells(5).Text = "&nbsp;", "0", row.Cells(5).Text)
        Me.ddlBranchType.SelectedValue = row.Cells(6).Text
        Try
            Me.hdnContactPerson1.Value = row.Cells(7).Text
            Me.txtContactPerson1.Text = row.Cells(8).Text
        Catch ex As Exception
        End Try
        Try
            Me.hdnContactPerson2.Value = row.Cells(9).Text
            Me.txtContactPerson2.Text = row.Cells(10).Text
        Catch ex As Exception
        End Try
        Me.txtAddress1.Text = row.Cells(11).Text.Trim
        Me.txtAddress2.Text = row.Cells(12).Text.Trim
        Me.ddlCity.SelectedValue = row.Cells(13).Text
        Me.txtPhoneNo.Text = row.Cells(15).Text.Trim
        Me.txtMobileNo.Text = row.Cells(16).Text.Trim
        Me.txtFaxNo.Text = row.Cells(17).Text.Trim
        Me.txtPostalCode.Text = row.Cells(18).Text.Trim
        Me.txtEmail.Text = row.Cells(19).Text.Trim
        Me.txtURL.Text = row.Cells(20).Text.Trim
        Me.txtAccountCode.Text = row.Cells(21).Text.Trim
        Me.chkIsActive.Checked = IIf(row.Cells(22).Text = "Yes", True, False)
        Me.txtBranchCode.Text = IIf(row.Cells(23).Text = "&nbsp;", "", row.Cells(23).Text)

    End Sub

#End Region

    Protected Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        LoadData()
    End Sub


    <System.Web.Script.Services.ScriptMethod()>
    <System.Web.Services.WebMethod>
    Public Shared Function GetEmpList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("Employee"), DataTable)
        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "User_Name like  '%" & prefixText & "%' "
            dv.Sort = "User_Name Asc"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("User_Name").ToString() + "|" + dvr("Employee_ID").ToString(), dvr("Employee_ID").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function
End Class
