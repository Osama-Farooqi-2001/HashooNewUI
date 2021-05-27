Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL

Partial Class WebInventory_SetupWarehouse
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Dim FormID As Integer = 171
#End Region

#Region " Procedure "

    Private Sub fillGridView1(ByVal _strFilter As String)
        Dim _myTable As DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " where Warehouse_name Like '" & _strFilter & "%'"
            End If

            _myTable = _cls.QueryTable("select Warehouse_id 'ID', Warehouse_Name ,Address1,Address2,Address3,Phone_No,Fax_No from setup_Warehouse_master " & _strFilter & " order by 2")

            GridView1.DataSource = _myTable
            GridView1.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub txtClear()
        txtWarehouseID.ReadOnly = True
        txtWarehouseID.Text = ""
        txtWarehouseName.Text = ""
        txtAddress1.Text = ""
        txtAddress2.Text = ""
        txtAddress3.Text = ""
        txtPhone.Text = ""
        txtFax.Text = ""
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
        _cls = New clsSetup
        rfvWarehouseName.Enabled = False
        rfvWarehouseID.Enabled = False
        revWarehouseID.Enabled = False
        rfvAddress1.Enabled = False
        Try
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
                '   fillDGWarehouse()
                '  setDSApplication()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvWarehouseName.Enabled = True
            rfvAddress1.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then

                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into setup_Warehouse_master (warehouse_name,Address1,Address2,Address3,Phone_No,Fax_No,Make_ID,Make_Date) Values ('" & txtWarehouseName.Text & "', '" & txtAddress1.Text & "', '" & txtAddress2.Text & "', '" & txtAddress3.Text & "', '" & txtPhone.Text & "', '" & txtFax.Text & "', '" & User.Identity.Name & "', getdate())")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update setup_Warehouse_master set warehouse_name='" & txtWarehouseName.Text & "',Address1='" & txtAddress1.Text & "',Address2='" & txtAddress2.Text & "',Address3='" & txtAddress3.Text & "',Phone_No='" & txtPhone.Text & "',Fax_No='" & txtFax.Text & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Warehouse_ID='" & txtWarehouseID.Text & "'")
                End If

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblError.Text = _ReturnValue(1)
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))
                    ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                    ' setDSApplication()
                    txtClear()
                    ViewState("RecFound") = ""
                    'fillDGWarehouse()

                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    'Private Sub fillData()
    '    Dim _myTable As DataTable
    '    Try
    '        revWarehouseID.Enabled = True
    '        rfvWarehouseID.Enabled = True
    '        Page.Validate()
    '        If Page.IsValid = True Then
    '            _myTable = _cls.QueryTable("select Warehouse_id 'ID', Warehouse_name 'Name',Address1,Address2,Address3,Phone_No,Fax_No from setup_Warehouse_master where Warehouse_id='" & txtWarehouseID.Text & "' order by 2")

    '            If _myTable.Rows.Count > 0 Then
    '                txtWarehouseName.Text = _myTable.Rows(0)("Name")
    '                txtAddress1.Text = _myTable.Rows(0)("Address1")
    '                txtAddress2.Text = _myTable.Rows(0)("Address2")
    '                txtAddress3.Text = _myTable.Rows(0)("Address3")
    '                txtPhone.Text = _myTable.Rows(0)("Phone_No")
    '                txtFax.Text = _myTable.Rows(0)("Fax_No")
    '                ViewState("RecFound") = "1"
    '                txtWarehouseID.ReadOnly = True
    '                Exit Sub
    '            End If

    '            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('The record does not exist!')", True)
    '            'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record does not exist!')", True)
    '            txtClear()
    '        End If

    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    End Try
    'End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFind.Click
        fillGridView1(txtFind.Text.Trim)
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Dim row As GridViewRow = GridView1.SelectedRow
        Me.txtWarehouseID.Text = row.Cells(1).Text
        Me.txtWarehouseName.Text = row.Cells(2).Text
        Me.txtAddress1.Text = row.Cells(3).Text
        Me.txtAddress2.Text = row.Cells(4).Text
        Me.txtAddress3.Text = row.Cells(5).Text
        Me.txtPhone.Text = row.Cells(6).Text
        Me.txtFax.Text = row.Cells(7).Text

        ViewState("RecFound") = "1"
        Me.lblError.Text = ""
    End Sub
#End Region

End Class
