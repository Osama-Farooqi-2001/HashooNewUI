'Imports .EFinancial.GeneralLedger.GeneralLedgerBOL
Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data

Partial Class MasterCitySetup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As CityBusinessObject
    Dim FormID As Integer = 9
#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            GridView1.DataSource = _objData.SelectAllRecord(txtFind.Text.Trim)
            GridView1.DataBind()
            'GridView1.Columns(4).Visible = False
            'GridView1.Columns(2).Visible = False

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlRegion()
        Try
            ddlRegion.DataSource = _objData.SelectRegionRecord()
            ddlRegion.DataTextField = "Region_Name"
            ddlRegion.DataValueField = "Region_ID"
            ddlRegion.DataBind()
            ddlRegion.Items.Insert(0, New ListItem("--Select--", ""))

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlCountry()
        Try
            ddlCountryName.DataSource = _objData.SelectCountryRecord()
            ddlCountryName.DataTextField = "Country_Name"
            ddlCountryName.DataValueField = "Country_ID"
            ddlCountryName.DataBind()
            ddlCountryName.Items.Insert(0, New ListItem("--Select--", ""))

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub ClearFields()
        Me.txtCityID.Text = ""
        Me.txtCityName.Text = ""
        Me.ddlCountryName.SelectedIndex = 0
        Me.ddlRegion.SelectedIndex = 0
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = False
        rfvCityID.Enabled = False
        revCityID.Enabled = False
        rfvCityName.Enabled = False
        rfvRegion.Enabled = False
        rfvCountryName.Enabled = False
        GridView1.SelectedIndex = -1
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
            _objData = New CityBusinessObject
            rfvCityName.Enabled = False
            rfvCityID.Enabled = False
            revCityID.Enabled = False
            rfvRegion.Enabled = False
            rfvCountryName.Enabled = False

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

                '   LoadData()
                fillddlRegion()
                fillddlCountry()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtCityID.Text = "" Then
                Me.rfvCityID.Enabled = False
                rfvCityName.Enabled = True
                rfvRegion.Enabled = True
                rfvCountryName.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then


                    If (getCity(Me.txtCityName.Text) = False) Then
                        lblError.Text = "City already exists!"
                        Exit Sub
                    End If


                    _objData.CityName = Me.txtCityName.Text
                    _objData.CountryID = Me.ddlCountryName.SelectedValue

                    If Me.ddlRegion.SelectedIndex = 0 Then
                        _objData.RegionID = Nothing
                    Else
                        _objData.RegionID = Me.ddlRegion.SelectedValue
                    End If

                    '' _objData.RegionID = Me.ddlRegion.SelectedValue
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.CreatedByID = User.Identity.Name
                    _objData.CreatedDate = DateTime.Now
                    _RetVal = _objData.InsertRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        If (txtFind.Text = String.Empty) Then
                            txtFind.Text = Me.txtCityName.Text
                        End If
                        ClearFields()
                        LoadData()
                    End If
                End If

            ElseIf Not Me.txtCityID.Text = "" Then
                rfvCityID.Enabled = True
                revCityID.Enabled = True
                rfvCityName.Enabled = True
                rfvRegion.Enabled = True
                rfvCountryName.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then




                    _objData.CityID = Me.txtCityID.Text
                    _objData.CityName = Me.txtCityName.Text
                    _objData.CountryID = Me.ddlCountryName.SelectedValue

                    If Me.ddlRegion.SelectedIndex = 0 Then
                        _objData.RegionID = Nothing
                    Else
                        _objData.RegionID = Me.ddlRegion.SelectedValue
                    End If

                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        If (txtFind.Text = String.Empty) Then
                            txtFind.Text = Me.txtCityName.Text
                        End If
                        ClearFields()
                        LoadData()
                    End If
                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try

    End Sub

    Private Function getCity(ByVal _CityName As String) As Boolean
        Dim _myTable As DataTable

        Try

            _myTable = _objData.getCity(txtCityName.Text)
            If _myTable.Rows.Count > 0 Then
                Return False
            Else
                Return True
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Function



    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtCityID.Text = row.Cells(1).Text
            Me.txtCityName.Text = row.Cells(2).Text
            If row.Cells(3).Text = "" Then
                Me.ddlCountryName.SelectedIndex = 0
            Else
                Me.ddlCountryName.SelectedValue = ddlCountryName.Items.FindByText(row.Cells(3).Text).Value
            End If

            If row.Cells(4).Text.Trim = "&nbsp;" Then
                Me.ddlRegion.SelectedIndex = 0
            Else
                Me.ddlRegion.SelectedValue = ddlRegion.Items.FindByText(row.Cells(4).Text).Value
                'Me.ddlRegion.SelectedItem.Text = row.Cells(4).Text
            End If

            Me.chkIsActive.Checked = IIf(row.Cells(5).Text = "Yes", True, False)

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

    Protected Sub GridView1_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(3).Text.Equals("&nbsp;") Then
                e.Row.Cells(3).Text = String.Empty
            End If
            If e.Row.Cells(5).Text.Equals("&nbsp;") Then
                e.Row.Cells(5).Text = String.Empty
            End If
        End If

    End Sub

#End Region

    
End Class
