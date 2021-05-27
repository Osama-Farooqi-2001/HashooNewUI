Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL


Partial Class WebInventory_SetupGroup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    '  'Private _myDs As DataSet
#End Region

#Region " Procedure "
    Function fillddlFormID() As DataTable
        ' calling in datagrid
        Try
            If ViewState("Forms") Is Nothing Then
                Dim _myTable As DataTable
                _myTable = _cls.QueryTable("select f.Form_id , (f.name+'-'+ft.Type_Name) 'Name' from inventory_setup_Form_master f,inventory_setup_Form_Type_Master ft where ft.Form_Type_ID=f.Type order by 2")
                ViewState("Forms") = _myTable
            End If

            Return ViewState("Forms")

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Function fillddlGroupTypeID() As DataTable
        ' calling in datagrid
        Try
            If ViewState("SetupGroupTypeMaster") Is Nothing Then
                Dim _myTable As DataTable
                _myTable = _cls.QueryTable("select Group_Type_ID,Name from inventory_setup_Group_Type_Master order by Name desc")
                ViewState("SetupGroupTypeMaster") = _myTable
            End If

            Return ViewState("SetupGroupTypeMaster")

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Function fillddlUserID() As DataTable
        ' calling in datagrid
        'Dim _dsTemp, _dsUpdated, _dsUserGroup As DataSet
        'Dim _temprow As DataRow
        'Dim i, c As Integer
        Try
            If ViewState("Users") Is Nothing Then
                Dim _myTable As DataTable
                _myTable = _cls.QueryTable("select Lower(User_ID) 'User_ID' from setup_employee_personal_master WHERE IsActive = 1 order by 1")
                ViewState("Users") = _myTable
            End If

            Return ViewState("Users")
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Private Sub fillDGGroupDetail()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select T.Group_Type_ID, F.Form_ID,D.ID,(F.Name+' - '+ft.Type_Name) 'FormName',T.Name 'GroupTypeName' from inventory_setup_Group_Detail D,inventory_setup_Form_Master F, inventory_setup_group_type_master T,inventory_setup_Form_Type_Master ft where ft.Form_Type_ID=f.Type And D.Form_ID = F.Form_ID and D.Group_Type_ID = T.Group_Type_ID and D.Group_ID = '" & txtGroupID.Text & "' order by FormName")

            dgGroupDetail.DataSource = _myTable
            dgGroupDetail.DataMember = _myTable.TableName
            dgGroupDetail.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

  

    Private Function filldgAssignUserGroup() As DataTable
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select D.User_ID,D.Group_ID from inventory_setup_Assign_User_Group D Where D.Group_ID = '" & txtGroupID.Text & "' order by 1")

            dgAssignUserGroup.DataSource = _myTable
            dgAssignUserGroup.DataMember = _myTable.TableName
            dgAssignUserGroup.DataBind()

            Return _myTable

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Private Sub filldgGroupMaster()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Group_ID 'ID',Name from inventory_setup_Group_Master order by 1 ")

            GridView1.DataSource = _myTable
            GridView1.DataMember = _myTable.TableName
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

 
    Private Sub txtClear()
        txtGroupID.ReadOnly = False
        txtGroupID.Text = ""
        txtGroupName.Text = ""
        lblerror.Text = ""
        dgGroupDetail.ShowFooter = True
        dgGroupDetail.EditItemIndex = -1
        dgGroupDetail.DataSource = Nothing
        dgGroupDetail.DataBind()

        dgAssignUserGroup.ShowFooter = True
        dgAssignUserGroup.EditItemIndex = -1
        dgAssignUserGroup.DataSource = Nothing
        dgAssignUserGroup.DataBind()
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
            rfvGroupName.Enabled = False
            rfvGroupID.Enabled = False
            revGroupID.Enabled = False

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
                If Session("InventoryUserRightsAlternate") Is Nothing Then
                    'FROM Sales_Form_Automation
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                            blnLogin = True
                        Else
                            blnLogin = False
                        End If
                    End If
                Else
                    blnLogin = True
                End If
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
               
                filldgGroupMaster()
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Dim _myTable As DataTable
        Try
            rfvGroupName.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into inventory_setup_Group_master (name, Make_ID, Make_Date) Values ('" & txtGroupName.Text & "', '" & User.Identity.Name & "', getdate())")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update inventory_setup_Group_master set name='" & txtGroupName.Text & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Group_ID='" & txtGroupID.Text & "'")
                End If
                _ReturnValue = _RetVal.Split(";")

                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                Else
                    If ViewState("RecFound") <> "1" Then
                        _myTable = _cls.QueryTable("select max(Group_ID) Group_ID from inventory_setup_Group_master")

                        If _myTable.Rows.Count > 0 Then
                            txtGroupID.Text = _myTable.Rows(0)("Group_ID")
                            txtGroupID.ReadOnly = True
                            ViewState("RecFound") = "1"
                            fillDGGroupDetail()
                            filldgAssignUserGroup()
                        End If
                    Else
                        Application("DTMRRAuthorities") = Nothing
                        Application("DTReceiptAuthorities") = Nothing
                        Application("DTIssueAuthorities") = Nothing
                        Application("DTMDAuthorities") = Nothing
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        txtClear()
                        ViewState("RecFound") = ""
                    End If

                    'setDSApplicationGroupDetail()
                    'setDSApplicationUserGroup()
                    filldgGroupMaster()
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

   
    Private Sub dgGroupDetail_ItemCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgGroupDetail.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlForm, ddlGroupType As DropDownList
        Try
            Select Case e.CommandName
                Case "Insert"
                    ddlForm = e.Item.FindControl("Add_Form")
                    ddlGroupType = e.Item.FindControl("Add_Group_Type")

                    Page.Validate()
                    If Page.IsValid = True Then
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("INSERT INTO inventory_Setup_Group_Detail ( Group_ID, Form_ID,Group_Type_ID) VALUES ('" & txtGroupID.Text & "', '" & ddlForm.SelectedValue & "', '" & ddlGroupType.SelectedValue & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            '     Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If
                        'Rebind the DataGrid
                        dgGroupDetail.EditItemIndex = -1
                        fillDGGroupDetail() 'BindData()
                    End If

                Case "Update"
                    ddlForm = e.Item.FindControl("Edit_Form")
                    ddlGroupType = e.Item.FindControl("Edit_Group_Type")

                    Page.Validate()
                    If Page.IsValid = True Then
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("update inventory_setup_Group_detail set Form_ID = '" & ddlForm.SelectedValue & "',Group_Type_ID='" & ddlGroupType.SelectedValue & "' where ID='" & ViewState("UniqueID") & "'")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If

                        ViewState("UniqueID") = 0
                        'Rebind the DataGrid
                        dgGroupDetail.ShowFooter = True
                        dgGroupDetail.EditItemIndex = -1
                        fillDGGroupDetail() 'BindData()
                    End If

                Case "Cancel"
                    ViewState("UniqueID") = 0
                    dgGroupDetail.ShowFooter = True
                    dgGroupDetail.EditItemIndex = -1
                    fillDGGroupDetail()

                Case "Edit"
                    ViewState("UniqueID") = CType(dgGroupDetail.DataKeys(e.Item.ItemIndex), String)
                    dgGroupDetail.ShowFooter = False
                    dgGroupDetail.EditItemIndex = e.Item.ItemIndex
                    fillDGGroupDetail()

                Case "Delete"
                    ViewState("UniqueID") = CType(dgGroupDetail.DataKeys(e.Item.ItemIndex), String)
                    ''_cls = New clsSetup
                    _RetVal = _cls.Insert("Delete From inventory_setup_Group_detail where ID = '" & ViewState("UniqueID") & "'")
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('The record has been deleted successfully!')", True)
                        Alert.Show("The record has been deleted successfully!")
                        '   Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record has been deleted successfully.')", True)
                    End If
                    ViewState("UniqueID") = 0
                    dgGroupDetail.ShowFooter = True
                    dgGroupDetail.EditItemIndex = -1
                    fillDGGroupDetail()
            End Select
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

   
    Private Sub dgAssignUserGroup_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgAssignUserGroup.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlUserID As DropDownList
        Try
            Select Case e.CommandName
                Case "Insert"
                    'Read in the values of the TextBoxes
                    ddlUserID = e.Item.FindControl("Add_User_ID")

                    Page.Validate()
                    If Page.IsValid = True Then
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("INSERT INTO inventory_Setup_assign_User_Group (Group_ID, User_ID,Make_ID,Make_Date) VALUES ('" & txtGroupID.Text & "', '" & ddlUserID.SelectedValue & "', '" & User.Identity.Name & "', getdate())")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            '     Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If
                        'Rebind the DataGrid
                        dgAssignUserGroup.EditItemIndex = -1
                        filldgAssignUserGroup() 'BindData()
                    End If

                Case "Update"
                    ddlUserID = e.Item.FindControl("Edit_User_ID")

                    Page.Validate()
                    If Page.IsValid = True Then
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("update inventory_Setup_assign_User_Group set User_ID = '" & ddlUserID.SelectedValue & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Group_ID = '" & txtGroupID.Text & "' and User_ID = '" & ViewState("UserID") & "'")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If

                        ViewState("UserID") = "0"
                        'Rebind the DataGrid
                        dgAssignUserGroup.ShowFooter = True
                        dgAssignUserGroup.EditItemIndex = -1
                        filldgAssignUserGroup() 'BindData()
                    End If

                Case "Cancel"
                    ViewState("UserID") = "0"
                    dgAssignUserGroup.ShowFooter = True
                    dgAssignUserGroup.EditItemIndex = -1
                    filldgAssignUserGroup()

                Case "Edit"
                    ViewState("UserID") = CType(dgAssignUserGroup.DataKeys(e.Item.ItemIndex), String)
                    dgAssignUserGroup.ShowFooter = False
                    dgAssignUserGroup.EditItemIndex = e.Item.ItemIndex
                    filldgAssignUserGroup()

                Case "Delete"
                    ViewState("UserID") = CType(dgAssignUserGroup.DataKeys(e.Item.ItemIndex), String)
                    ''_cls = New clsSetup
                    _RetVal = _cls.Insert("Delete From inventory_Setup_assign_User_Group where Group_ID = '" & txtGroupID.Text & "' and User_ID = '" & ViewState("UserID") & "'")
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert3", "alert('The record has been deleted successfully!')", True)
                        Alert.Show("The record has been deleted successfully!")
                        ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record has been deleted successfully.')", True)
                    End If

                    ViewState("UserID") = "0"
                    dgAssignUserGroup.ShowFooter = True
                    dgAssignUserGroup.EditItemIndex = -1
                    filldgAssignUserGroup()
            End Select
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(Session("SetupGroupMaster"), DataSet).Tables(0).DefaultView

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtGroupID.Text = row.Cells(1).Text
            Me.txtGroupName.Text = row.Cells(2).Text
            ViewState("RecFound") = "1"
            txtGroupID.ReadOnly = True
            fillDGGroupDetail()
            filldgAssignUserGroup()

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try

    End Sub

#End Region
End Class
