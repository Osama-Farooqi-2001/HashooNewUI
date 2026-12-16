Imports System.Data
Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL

Partial Class WebInventory_SetupForm
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Dim FormID As Integer = 172
    '  'Private _myDs As DataSet
    'Private Const pageSize As Integer = 10
#End Region

#Region " Procedure "

    Private Sub fillddlFormType()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Form_Type_id 'ID', Type_name 'Name'  from Inventory_setup_Form_Type_master ")

            ddlType.DataSource = _myTable
            ddlType.DataMember = _myTable.TableName
            ddlType.DataTextField = "Name"
            ddlType.DataValueField = "id"
            ddlType.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Function fillddlNatureID() As DataTable
        ' calling in datagrid
        Dim _myTable As DataTable
        Try
            If ViewState("Nature") Is Nothing Then
                _myTable = _cls.QueryTable("select Nature_id ,Nature from setup_Nature_master order by 2")
                ViewState("Nature") = _myTable
            Else
                _myTable = ViewState("Nature")
            End If

            Return _myTable

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Function

    Private Sub filldgFormNature()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select N.Nature_ID, N.Nature 'Nature',D.Form_ID  from setup_Form_Detail D,setup_Nature_Master N Where D.Nature_ID = N.Nature_ID and D.Form_ID = '" & txtFormID.Text & "' order by 2")

            dgFormNature.DataSource = _myTable
            dgFormNature.DataMember = _myTable.TableName
            dgFormNature.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

  
    Private Sub fillDGForm()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select f.Form_id 'Form_ID', f.name 'Name',f.Description,ft.Type_Name 'Type',ft.Form_Type_ID,f.Is_Active from inventory_setup_Form_master f,inventory_setup_Form_Type_Master ft where ft.Form_Type_ID=f.Type order by 1")

            GridView1.DataSource = _myTable
            GridView1.DataMember = _myTable.TableName
            GridView1.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    'Function getSelectedIndex(ByVal _Ref As String) As Integer
    '    Dim _ds As DataSet = CType(Session("DSDetail"), DataSet)
    '    Try
    '        For f As Integer = 0 To _ds.Tables(0).Rows.Count - 1
    '            If _Ref = _ds.Tables(0).Rows(f)(0) Then
    '                Return f
    '            End If
    '        Next f
    '    Catch ex As Exception

    '    Finally
    '        _ds = Nothing
    '        Session("dsdetail") = Nothing
    '    End Try
    'End Function

    'Private Sub setDSApplication()
    '    'Application("DSFormWI") = CType(Session("SetupFormMaster"), DataSet)
    '    Application("DSTransactionFormWI") = Nothing ' used in TransactionStatus.aspx.vb
    '    Application("DSFormReceipt") = Nothing  ' Application("DSForm"& _type) used in TransactionStatus.aspx.vb
    '    Application("DSFormIssue") = Nothing   ' Application("DSForm"& _type) used in TransactionStatus.aspx.vb
    'End Sub

    Private Sub txtClear()
        txtFormID.ReadOnly = False
        txtFormID.Text = ""
        txtFormName.Text = ""
        txtDescription.Text = ""
        ddlType.SelectedValue = 1
        lblError.Text = ""
        dgFormNature.ShowFooter = True
        dgFormNature.EditItemIndex = -1
        dgFormNature.DataSource = Nothing
        dgFormNature.DataBind()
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
            rfvFormName.Enabled = False
            rfvFormID.Enabled = False
            revFormID.Enabled = False
            rfvDescription.Enabled = False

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
                fillddlFormType()
                '    filldgFormNature()
                'ViewState("startRowIndex") = 0
                'ViewState("currentPageNumber") = 1
                fillDGForm()
                'setDSApplication()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Dim _myTable As DataTable
        Try
            rfvFormName.Enabled = True
            rfvDescription.Enabled = True
            Page.Validate()

            If Page.IsValid = True Then

                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into Inventory_Setup_Form_master (name,description,type, Make_ID, Make_Date,Is_Active) Values ('" & txtFormName.Text & "','" & txtDescription.Text & "','" & ddlType.SelectedValue & "', '" & User.Identity.Name & "', getdate(),'" & Me.ckbIsActive.Checked & "')")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update inventory_setup_Form_master set name='" & txtFormName.Text & "',description='" & txtDescription.Text & "',type='" & ddlType.SelectedValue & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate(),Is_Active='" & Me.ckbIsActive.Checked & "' where Form_ID='" & txtFormID.Text & "'")
                End If

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblError.Text = _ReturnValue(1)
                Else
                    '                    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                    If (ddlType.SelectedValue = 4 Or ddlType.SelectedValue = 5) And ViewState("RecFound") <> "1" Then
                        ' to add nature data only when type = Issue or Receipt
                        _myTable = _cls.QueryTable("select max(Form_ID) Form_ID from inventory_setup_Form_master")
                        If _myTable.Rows.Count > 0 Then
                            txtFormID.Text = _myTable.Rows(0)("Form_ID")
                            txtFormID.ReadOnly = True
                            ViewState("RecFound") = "1"
                            filldgFormNature()
                        End If
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))

                        '  Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        txtClear()
                    End If

                    ' Application("DSFormWI") = Nothing
                    fillDGForm()
                    'setDSApplication()
                    'setDSApplicationNatureDetail()
                End If
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    Private Sub dgFormNature_ItemCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgFormNature.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlNature As DropDownList
        Try
            Select Case e.CommandName
                Case "Insert"
                    'Read in the values of the TextBoxes
                    ddlNature = e.Item.FindControl("Add_Nature")

                    Page.Validate()
                    If Page.IsValid = True Then

                        _RetVal = _cls.Insert("INSERT INTO Setup_Form_Detail (Form_ID, Nature_ID) VALUES (" & CInt(txtFormID.Text) & ", '" & ddlNature.SelectedValue & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblError.Text = _ReturnValue(1)
                        Else
                            '     Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If
                        'Rebind the DataGrid
                        dgFormNature.EditItemIndex = -1
                        filldgFormNature() 'BindData()
                    End If

                Case "Update"
                    'Read in the values of the TextBoxes
                    ddlNature = e.Item.FindControl("Edit_Nature")
                    '                ViewState("NatureID") = CType(dgFormNature.DataKeys(e.Item.ItemIndex), String)
                    Page.Validate()
                    If Page.IsValid = True Then

                        _RetVal = _cls.Insert("update setup_form_detail set Nature_ID = '" & ddlNature.SelectedValue & "' where Form_ID = '" & txtFormID.Text & "' and Nature_ID = '" & ViewState("NatureID") & "'")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblError.Text = _ReturnValue(1)
                        Else
                            '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If

                        'Rebind the DataGrid
                        ViewState("NatureID") = 0
                        dgFormNature.ShowFooter = True
                        dgFormNature.EditItemIndex = -1
                        filldgFormNature() 'BindData()
                    End If

                Case "Cancel"
                    ViewState("NatureID") = 0
                    dgFormNature.ShowFooter = True
                    dgFormNature.EditItemIndex = -1
                    filldgFormNature()

                Case "Edit"
                    ViewState("NatureID") = CType(dgFormNature.DataKeys(e.Item.ItemIndex), String)
                    dgFormNature.ShowFooter = False
                    dgFormNature.EditItemIndex = e.Item.ItemIndex
                    filldgFormNature()

                Case "Delete"
                    ViewState("NatureID") = CType(dgFormNature.DataKeys(e.Item.ItemIndex), String)
                    ''_cls = New clsSetup
                    _RetVal = _cls.Insert("Delete From setup_Form_detail where Form_ID = '" & txtFormID.Text & "' and Nature_ID = '" & ViewState("NatureID") & "'")
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert2", "alert('The record has been deleted successfully!')", True)
                        Alert.Show("The record has been deleted successfully!")
                        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record has been deleted successfully.')", True)
                    End If

                    dgFormNature.ShowFooter = True
                    dgFormNature.EditItemIndex = -1
                    filldgFormNature()
            End Select
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtFormID.Text = row.Cells(1).Text
            Me.txtFormName.Text = row.Cells(2).Text
            Me.txtDescription.Text = row.Cells(3).Text
            Me.ddlType.SelectedValue = row.Cells(4).Text
            Me.ckbIsActive.Checked = IIf(row.Cells(6).Text.Trim.ToLower = "true", True, False)
            ViewState("RecFound") = "1"

            txtFormID.ReadOnly = True

            If Me.ddlType.SelectedItem.ToString = "Transaction" Or ddlType.SelectedItem.ToString = "Receipt" Or ddlType.SelectedItem.ToString = "Issue" Then
                filldgFormNature()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

#End Region
End Class
