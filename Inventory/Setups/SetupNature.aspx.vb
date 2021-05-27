Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Partial Class WebInventory_SetupNature
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Dim FormID As Integer = 170
#End Region

#Region " Procedure "

    Private Sub fillDGNature()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Nature_id,Nature from setup_Nature_master order by 1")
            Session("SetupNatureMaster") = _myTable

            GridView1.DataSource = _myTable
            GridView1.DataMember = _myTable.TableName
            GridView1.DataBind()
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub txtClear()
        txtNatureID.ReadOnly = False
        txtNatureID.Text = ""
        txtNatureName.Text = ""
        lblError.Text = ""
    End Sub

#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            _cls = New clsSetup
            rfvNatureName.Enabled = False
            rfvNatureID.Enabled = False
            revNatureID.Enabled = False

            If Not Page.IsPostBack Then

                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                            blnLogin = True
                        Else
                            blnLogin = False
                        End If
                    End If
                Else
                    blnLogin = True
                End If
                'If Session("InventoryUserRightsAlternate") Is Nothing Then
                '    'FROM Sales_Form_Automation
                '    Dim userBO As New LoginBusinessObject()
                '    Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                '    If rst.IsSuccessful Then
                '        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                '            Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                '            blnLogin = True
                '        Else
                '            blnLogin = False
                '        End If
                '    End If
                'Else
                '    blnLogin = True
                'End If
                If blnLogin = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanPrepare") = False Then
                    Me.btnSave.Enabled = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    Me.btnSave.Enabled = True
                End If
                fillDGNature()
                ' setDSApplication()
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvNatureName.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then

                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into setup_Nature_master (Nature) Values ('" & txtNatureName.Text & "')")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update setup_Nature_master set Nature='" & txtNatureName.Text & "' where Nature_ID='" & txtNatureID.Text & "'")
                End If

                _ReturnValue = _RetVal.Split(";")

                If _ReturnValue(0) = "0" Then
                    lblError.Text = _ReturnValue(1)
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))
                    '   Response.Write("<Script Language=JavaScript>alert('" & _ReturnValue(1) & "')</Script>")
                    txtClear()
                    ViewState("RecFound") = ""
                    fillDGNature()
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    'Private Sub fillData()
    '    Dim _myTable As DataTable
    '    Try
    '        revNatureID.Enabled = True
    '        rfvNatureID.Enabled = True
    '        Page.Validate()
    '        If Page.IsValid = True Then
    '            '                ''_cls = New clsSetup
    '            '               _myDs = _cls.Query("select Nature from setup_Nature_master where Nature_id='" & txtNatureID.Text & "'")
    '            _myTable = CType(Session("SetupNatureMaster"), DataTable)

    '            For i As Integer = 0 To _myTable.Rows.Count - 1
    '                If _myTable.Rows(i)("Nature_id") = txtNatureID.Text Then
    '                    txtNatureName.Text = _myTable.Rows(i)("Nature")
    '                    ViewState("RecFound") = "1"
    '                    txtNatureID.ReadOnly = True
    '                    Exit Sub
    '                End If
    '            Next

    '            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('The record does not exist!')", True)
    '            'Response.Write("<Script Language=JavaScript>alert('The record does not exist.')</Script>")
    '            txtClear()
    '        End If
    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    End Try
    'End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Dim row As GridViewRow = GridView1.SelectedRow
        Me.txtNatureID.Text = row.Cells(1).Text
        Me.txtNatureName.Text = row.Cells(2).Text

        ViewState("RecFound") = "1"
        Me.lblError.Text = ""
    End Sub

#End Region
End Class
