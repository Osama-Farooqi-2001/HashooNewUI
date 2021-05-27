
Imports Modules.Common
Imports Security.SecurityBOL

Partial Class MasterCurrencySetup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As CurrencyBusinessObject
    Dim FormID As Integer = 10
#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            GridView1.DataSource = _objData.SelectAllRecord()
            GridView1.Columns(3).Visible = True
            GridView1.DataBind()
            GridView1.Columns(3).Visible = False

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlCountry()
        Try
            ddlCountry.DataSource = _objData.SelectCountryRecord()
            ddlCountry.DataTextField = "Country_Name"
            ddlCountry.DataValueField = "Country_ID"
            ddlCountry.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub ClearFields()
        Me.txtCurrencyID.Text = ""
        Me.txtCurrencyName.Text = ""
        Me.txtSymbol.Text = ""
        Me.ddlCountry.SelectedIndex = 0
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = True
        rfvCurrencyName.Enabled = False
        rfvSymbol.Enabled = False
        rfvCountry.Enabled = False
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
            _objData = New CurrencyBusinessObject
            rfvCurrencyName.Enabled = True
            rfvSymbol.Enabled = True
            rfvCountry.Enabled = False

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

                LoadData()
                fillddlCountry()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtCurrencyID.Text = "" Then
                rfvCurrencyName.Enabled = True
                rfvCountry.Enabled = True
                rfvSymbol.Enabled = True
                Page.Validate()

                If Page.IsValid = True Then
                    _objData.CurrencyName = Me.txtCurrencyName.Text
                    _objData.Symbol = Me.txtSymbol.Text
                    _objData.CountryID = Me.ddlCountry.SelectedValue
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.CreatedByID = User.Identity.Name
                    _objData.CreatedDate = DateTime.Now
                    _RetVal = _objData.InsertRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        ClearFields()
                        LoadData()
                        lblError.Text = "Record has been saved successfully."
                    End If
                End If

            ElseIf Not Me.txtCurrencyID.Text = "" Then
                rfvCurrencyName.Enabled = True
                rfvCountry.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then
                    _objData.CurrencyID = Me.txtCurrencyID.Text
                    _objData.CurrencyName = Me.txtCurrencyName.Text
                    _objData.Symbol = Me.txtSymbol.Text
                    _objData.CountryID = Me.ddlCountry.SelectedValue
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else

                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)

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
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtCurrencyID.Text = row.Cells(1).Text
            Me.txtCurrencyName.Text = row.Cells(2).Text
            Me.txtSymbol.Text = row.Cells(3).Text
            Me.ddlCountry.SelectedValue = row.Cells(4).Text
            Me.chkIsActive.Checked = IIf(row.Cells(10).Text = "Yes", True, False)
            btnSave.Text = "Update"
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

#End Region

End Class
