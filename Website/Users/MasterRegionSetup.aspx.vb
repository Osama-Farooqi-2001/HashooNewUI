'Imports .EFinancial.GeneralLedger.GeneralLedgerBOL
Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data


Partial Class MasterRegionSetup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As RegionBusinessObject
    Dim FormID As Integer = 8
#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            GridView1.DataSource = _objData.SelectAllRecord()
            ''GridView1.Columns(2).Visible = True
            GridView1.DataBind()
            ''GridView1.Columns(2).Visible = False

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
        Me.txtRegionID.Text = ""
        Me.txtRegionName.Text = ""
        Me.ddlCountry.SelectedIndex = 0
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = False
        rfvRegionID.Enabled = False
        revRegionID.Enabled = False
        rfvRegionName.Enabled = False
        rfvCountry.Enabled = False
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
            _objData = New RegionBusinessObject
            rfvRegionName.Enabled = False
            rfvRegionID.Enabled = False
            revRegionID.Enabled = False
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
            If Me.txtRegionID.Text = "" Then
                rfvRegionName.Enabled = True
                rfvCountry.Enabled = True
                Page.Validate()

                If Page.IsValid = True Then
                    Dim _dt As DataTable
                    _dt = _objData.Getregion(txtRegionName.Text.ToLower())
                    If (_dt.Rows.Count > 0) Then
                        lblError.Text = "Region already exists!"
                        Exit Sub
                    End If


                    _objData.RegionName = Me.txtRegionName.Text
                    _objData.CountryID = Me.ddlCountry.SelectedValue
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.CreatedByID = User.Identity.Name
                    _objData.CreatedDate = DateTime.Now
                    _objData.RegionCode = txtRegionCode.Text
                    _RetVal = _objData.InsertRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        ClearFields()
                        LoadData()
                    End If
                End If

            ElseIf Not Me.txtRegionID.Text = "" Then
                rfvRegionID.Enabled = True
                revRegionID.Enabled = True
                rfvRegionName.Enabled = True
                rfvCountry.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then
                    _objData.RegionID = Me.txtRegionID.Text
                    _objData.RegionName = Me.txtRegionName.Text
                    _objData.CountryID = Me.ddlCountry.SelectedValue
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _objData.RegionCode = txtRegionCode.Text
                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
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

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtRegionID.Text = row.Cells(1).Text
            Me.txtRegionName.Text = row.Cells(2).Text
            Me.ddlCountry.SelectedValue = row.Cells(3).Text
            Me.txtRegionCode.Text = Server.HtmlDecode(row.Cells(5).Text.Trim)  '' use Server.HtmlDecode to avoid &nbsp for null values in gridview
            Me.chkIsActive.Checked = IIf(row.Cells(6).Text = "Yes", True, False)

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

#End Region

End Class
