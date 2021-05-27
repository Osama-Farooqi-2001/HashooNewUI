Imports System.Data
Imports Modules.Common
Imports Security.SecurityBOL
Imports Security.SecurityDAL


Partial Class WebInventory_SetupSite
    Inherits System.Web.UI.Page



#Region " Declaration "
    Private _cls As clsSetup
    ''Private _myDs As DataSet
    Dim FormID As Integer = 26
#End Region

#Region " Procedure "

    Private Sub fillddlMainType()
        Dim ds As New DataSet
        Try
            AppUtility.setConfig()
            ds = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Copy

            '   ds = CreateDataSetRow(ds, "", "-- Select --")
            ddlMainType.DataSource = ds.Tables(0)
            ddlMainType.DataMember = ds.Tables(0).TableName
            ddlMainType.DataTextField = "Name"
            ddlMainType.DataValueField = "id"
            '     ddlMainType.SelectedIndex = 0
            ddlMainType.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    'Private Function CreateDataSetRow(ByVal _dataSet As DataSet, ByVal _dataValue As String, ByVal _dataText As String) As DataSet
    '    Dim temprow As DataRow
    '    Try
    '        'reate a new DataRow with the same schema as the DataTable
    '        temprow = _dataSet.Tables(0).NewRow
    '        'set the column values
    '        temprow(0) = IIf(_dataValue = "", DBNull.Value, _dataValue)
    '        temprow(1) = _dataText
    '        'Add the DataRow to the DataTable
    '        _dataSet.Tables(0).Rows.InsertAt(temprow, 0)

    '        Return _dataSet

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try

    'End Function

    Private Sub fillddlMainID(ByVal OriginType As String)
        Dim _myTable As DataTable
        Try
            Select Case OriginType
                Case "C"
                    _myTable = _cls.QueryTable("Select CustomerID id,CustomerName Name from customerprofile order by 2")

                Case "S"
                    _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master order by 2")

                Case "D"
                    _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master order by 2")

                Case "W"
                    _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")

            End Select

            ddlMainID.DataSource = _myTable
            ddlMainID.DataMember = _myTable.TableName
            ddlMainID.DataTextField = "name"
            ddlMainID.DataValueField = "ID"
            ddlMainID.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillGridView1()
        Dim _myTable As DataTable
        Dim _show As Boolean
        Try
            _myTable = _cls.QueryTable("select s.Main_Type,s.Main_ID,s.Site_ID,s.Site_Name,c.City_ID,c.City_Name,s.Address1,s.Contact_Person,s.Phone_No from setup_site_master s,setup_city_master c Where s.City_ID = c.City_ID and s.Main_Type = '" & ddlMainType.SelectedValue & "' And s.Main_ID='" & ddlMainID.SelectedValue & "' order by s.Site_Name")
            ViewState("dsSiteDetail") = _myTable
            _show = True

            If _myTable.Rows.Count = 0 Then
                ' this is required due to GridView deosn't show footer when Row Count=0
                _myTable = _cls.QueryTable("select '' Main_Type, '' Main_ID, '' Site_ID,'' Site_Name, '' City_ID,'' City_Name,'' Address1, '' Contact_Person,'' Phone_No ")
                _show = False
            End If

            GridView1.DataSource = _myTable
            GridView1.DataBind()
            GridView1.Rows(0).Visible = _show

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub


    Function fillddlCityID() As DataTable
        Try
            If ViewState("City") Is Nothing Then
                Dim _myTable As DataTable
                _myTable = _cls.QueryTable("select City_id 'ID', city_name 'Name',country 'Country' from setup_City_master where IsActive=1 ORDER by 2")
                ViewState("City") = _myTable
            End If

            Return ViewState("City")

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Function

    'Function getSelectedIndex(ByVal _Ref As String) As Integer
    '    Dim _ds As DataSet = CType(Application("DSCity"), DataSet)
    '    Try
    '        For f As Integer = 0 To _ds.Tables(0).Rows.Count - 1
    '            If _Ref = _ds.Tables(0).Rows(f)(0) Then
    '                Return f
    '            End If
    '        Next f
    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    Finally
    '        _ds = Nothing
    '    End Try
    'End Function

    Private Sub txtClear()
        ddlMainType.Enabled = True
        ddlMainID.Enabled = True
        'ddlMainType.SelectedIndex = 0
        'ddlMainID.Items.Clear()
        lblError.Text = ""
        GridView1.EditIndex = -1
        GridView1.DataSource = Nothing
        GridView1.DataBind()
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
            rfvMainType.Enabled = False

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
                
                fillddlMainType()
                fillddlMainID(ddlMainType.SelectedValue)
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            rfvMainType.Enabled = True
            Page.Validate()

            'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Before entering a new site, please ensure it does not already exist, to avoid duplication. Otherwise it may cause of a serious failure!')", True)
            Alert.Show("Before entering a new site, please ensure it does not already exist, to avoid duplication. Otherwise it may cause of a serious failure!")
            'Response.Write("<Script Language=JavaScript>alert('Before entering a new site, please ensure it does not already exist, to avoid duplication. Otherwise it may cause of a serious failure!')</Script>")

            If Page.IsValid = True Then
                ddlMainType.Enabled = False
                ddlMainID.Enabled = False
                fillGridView1()
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        'setDSApplicationSiteDetail()
        txtClear()
    End Sub

    'Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
    '    GridView1.PageIndex = e.NewPageIndex
    '    GridView1.DataSource = (CType(ViewState("dsSiteDetail"), DataSet).Tables(0))
    '    GridView1.DataBind()
    'End Sub

    Protected Sub GridView1_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView1.RowCancelingEdit
        Try
            ViewState("SiteID") = 0
            lblError.Text = ""
            GridView1.ShowFooter = True
            GridView1.EditIndex = -1
            fillGridView1()
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GridView1.RowCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlCity As DropDownList
        Dim txtSite, txtAddress1, txtPhoneNo, txtContactPerson As TextBox
        Dim rfvCity, rfvSite, rfvAddress1, rfvPhoneNo, rfvContactPerson As RequiredFieldValidator
        Try

            Select Case e.CommandName
                Case "Insert"
                    'Read in the values of the TextBoxes
                    ddlCity = GridView1.FooterRow.FindControl("Add_City")
                    txtSite = GridView1.FooterRow.FindControl("Add_Site")
                    txtAddress1 = GridView1.FooterRow.FindControl("Add_Address1")
                    txtPhoneNo = GridView1.FooterRow.FindControl("Add_Phone_No")
                    txtContactPerson = GridView1.FooterRow.FindControl("Add_Contact_Person")
                    rfvCity = GridView1.FooterRow.FindControl("rfvCity")
                    rfvCity.Enabled = True
                    rfvSite = GridView1.FooterRow.FindControl("rfvSite")
                    rfvSite.Enabled = True
                    rfvAddress1 = GridView1.FooterRow.FindControl("rfvAddress1")
                    rfvAddress1.Enabled = True
                    rfvPhoneNo = GridView1.FooterRow.FindControl("rfvPhoneNo")
                    rfvPhoneNo.Enabled = True
                    rfvContactPerson = GridView1.FooterRow.FindControl("rfvContactPerson")
                    rfvContactPerson.Enabled = True

                    Page.Validate()
                    If Page.IsValid = True Then
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("INSERT INTO Setup_site_master (Site_Name, City_ID,Main_Type,Main_ID,Address1,Phone_No,Contact_Person,Make_ID,Make_Date) VALUES ('" & txtSite.Text.Trim & "', '" & ddlCity.SelectedValue & "', '" & ddlMainType.SelectedValue & "', '" & ddlMainID.SelectedValue & "', '" & txtAddress1.Text & "', '" & txtPhoneNo.Text & "', '" & txtContactPerson.Text & "', '" & User.Identity.Name & "', getdate())")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblError.Text = _ReturnValue(1)
                        Else
                            '     Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If

                        'Rebind the DataGrid
                        GridView1.EditIndex = -1
                        fillGridView1()
                    End If
            End Select

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GridView1.RowDeleting
        'Dim _RetVal, _ReturnValue() As String
        'Try
        '    ViewState("SiteID") = GridView1.DataKeys(e.RowIndex).Value
        '    '                Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "alert", "confirm('Delete this record?')", True)

        '    ''_cls = New clsSetup
        '    _RetVal = _cls.Insert("Delete From InventoryAutomation.setup_site_master where Site_ID = '" & ViewState("SiteID") & "'")
        '    _ReturnValue = _RetVal.Split(";")

        '    If _ReturnValue(0) = "0" Then
        '        lblError.Text = _ReturnValue(1)
        '    Else
        '        Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "alert", "alert('The record has been deleted successfully.')", True)
        '    End If

        '    ViewState("SiteID") = 0
        '    GridView1.ShowFooter = True
        '    GridView1.EditIndex = -1
        '    fillGridView1()

        'Catch ex As Exception
        '    lblError.Text = ex.ToString
        'Finally
        '     
        'End Try
    End Sub

    Protected Sub GridView1_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GridView1.RowEditing
        Try
            ViewState("SiteID") = GridView1.DataKeys(e.NewEditIndex).Value
            GridView1.ShowFooter = False
            GridView1.EditIndex = e.NewEditIndex
            fillGridView1()

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles GridView1.RowUpdating
        Dim _RetVal, _ReturnValue() As String
        Dim ddlCity As DropDownList
        Dim txtSite, txtAddress1, txtPhoneNo, txtContactPerson As TextBox
        Dim rfvCity, rfvSite, rfvAddress1, rfvPhoneNo, rfvContactPerson As RequiredFieldValidator
        Try
            ddlCity = GridView1.Rows(e.RowIndex).FindControl("Edit_City")
            txtSite = GridView1.Rows(e.RowIndex).FindControl("Edit_Site")
            txtAddress1 = GridView1.Rows(e.RowIndex).FindControl("Edit_Address1")
            txtPhoneNo = GridView1.Rows(e.RowIndex).FindControl("Edit_Phone_No")
            txtContactPerson = GridView1.Rows(e.RowIndex).FindControl("Edit_Contact_Person")
            rfvCity = GridView1.Rows(e.RowIndex).FindControl("rfvCityEdit")
            rfvCity.Enabled = True
            rfvSite = GridView1.Rows(e.RowIndex).FindControl("rfvSiteEdit")
            rfvSite.Enabled = True
            rfvAddress1 = GridView1.Rows(e.RowIndex).FindControl("rfvAddress1Edit")
            rfvAddress1.Enabled = True
            rfvPhoneNo = GridView1.Rows(e.RowIndex).FindControl("rfvPhoneNoEdit")
            rfvPhoneNo.Enabled = True
            rfvContactPerson = GridView1.Rows(e.RowIndex).FindControl("rfvContactPersonEdit")
            rfvContactPerson.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                ''_cls = New clsSetup
                _RetVal = _cls.Insert("update setup_site_master set City_ID = '" & ddlCity.SelectedValue & "', Site_Name='" & txtSite.Text.Trim & "',Address1='" & txtAddress1.Text & "',Phone_No='" & txtPhoneNo.Text & "',Contact_Person='" & txtContactPerson.Text & "' where Site_ID = '" & ViewState("SiteID") & "'")
                _ReturnValue = _RetVal.Split(";")

                If _ReturnValue(0) = "0" Then
                    lblError.Text = _ReturnValue(1)
                Else
                    '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                    lblError.Text = ""
                    ViewState("SiteID") = 0
                    'Rebind the DataGrid
                    GridView1.ShowFooter = True
                    GridView1.EditIndex = -1
                    fillGridView1()
                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = (CType(ViewState("dsSiteDetail"), DataTable)).DefaultView

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub ddlMainType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMainType.SelectedIndexChanged
        fillddlMainID(ddlMainType.SelectedValue)
    End Sub

#End Region

End Class
