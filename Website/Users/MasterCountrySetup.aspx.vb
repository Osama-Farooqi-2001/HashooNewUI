'Imports .EFinancial.GeneralLedger.GeneralLedgerBOL
Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data

Partial Class MasterCountrySetup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As CountryBusinessObject
    Dim FormID As Integer = 7
#End Region

#Region " Procedure "

    Private Function getCountry(ByVal _Name As String) As Boolean
        Dim _myTable As DataTable

        Try

            _myTable = _objData.getCountry(_Name)
            If _myTable.Rows.Count > 0 Then
                Return False
            Else
                Return True
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Function




    Private Sub LoadData()
        Try
            GridView1.DataSource = _objData.SelectAllRecord()
            GridView1.DataBind()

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

    Private Sub ClearFields()
        Me.txtCountryID.Text = ""
        Me.txtCountryName.Text = ""
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = False
        rfvCountryID.Enabled = False
        revCountryID.Enabled = False
        rfvCountryName.Enabled = False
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
            _objData = New CountryBusinessObject
            rfvCountryName.Enabled = False
            rfvCountryID.Enabled = False
            revCountryID.Enabled = False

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
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtCountryID.Text = "" Then
                rfvCountryName.Enabled = True
                Page.Validate()

                If Page.IsValid = True Then

                    If (getCountry(Me.txtCountryName.Text.ToLower()) = False) Then
                        lblError.Text = "Country already exists!"
                        Exit Sub
                    End If


                    _objData.CountryName = Me.txtCountryName.Text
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
                        ClearFields()
                        LoadData()
                    End If
                End If

            ElseIf Not Me.txtCountryID.Text = "" Then
                rfvCountryID.Enabled = True
                revCountryID.Enabled = True
                rfvCountryName.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then
                    _objData.CountryID = Me.txtCountryID.Text
                    _objData.CountryName = Me.txtCountryName.Text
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
        Dim row As GridViewRow = GridView1.SelectedRow
        Me.txtCountryID.Text = row.Cells(1).Text
        Me.txtCountryName.Text = row.Cells(2).Text
        Me.chkIsActive.Checked = IIf(row.Cells(3).Text = "Yes", True, False)
    End Sub

#End Region

End Class
