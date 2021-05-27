Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_SetupItem
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Dim ItemFormID As Integer = 168
    Dim objCategoryDetail As Category_Detail
#End Region

#Region " Procedure "

    Private Function ItemIDExists(ByVal _ItemID As String) As Boolean
        Dim _myTable As DataTable
        Try

            If ViewState("RecFound") = "1" Then If ViewState("ItemID") = _ItemID Then Return False

            _myTable = _cls.QueryTable("select Count(*) Count from Inventory_setup_Item_master where Item_id='" & _ItemID & "'")
            ' and Item_ID <> '" & ViewState("ItemID") & "'
            If _myTable.Rows(0)(0) > 0 Then Return True Else Return False
            Return False

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Private Sub fillddlItemMode()
        Dim _myTable As DataTable
        _myTable = _cls.QueryTable("select Item_Mode_ID, Item_Mode_Name from Inventory_setup_item_mode_master")

        Me.ddlItemMode.DataSource = _myTable
        Me.ddlItemMode.DataTextField = "Item_Mode_Name"
        Me.ddlItemMode.DataValueField = "Item_Mode_Name"
        Me.ddlItemMode.DataBind()

    End Sub

    Private Sub fillddlCategoryID()
        Dim rst As Result = objCategoryDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            Me.ddlCategoryID.Items.Clear()
            Dim index As Integer = 0

            For Each dr As DataRow In rst.ResultSet.Tables(1).Rows
                Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)

                If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                    Me.ddlCategoryID.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                    Me.ddlCategoryFind.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                    'Me.ddlCategoryID.Items(index).Attributes.Add("Style", "background-color:#DCECF9;Border-bottom:solid 1px #000;")
                Else
                    Me.ddlCategoryID.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                    Me.ddlCategoryFind.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                End If
                index += 1
            Next

            Me.ddlCategoryID.Items.Insert(0, New ListItem(" --Select-- ", ""))
            Me.ddlCategoryFind.Items.Insert(0, New ListItem("-- All --", ""))

            'ddlCategoryID.DataSource = rst.ResultSet.Tables(1)
            'ddlCategoryID.DataMember = rst.ResultSet.Tables(1).TableName
            'ddlCategoryID.DataTextField = "Category_Name"
            'ddlCategoryID.DataValueField = "Category_ID"
            'ddlCategoryID.DataBind()

            'ddlCategoryFind.DataSource = rst.ResultSet.Tables(1)
            'ddlCategoryFind.DataTextField = "Category_Name"
            'ddlCategoryFind.DataValueField = "Category_ID"
            'ddlCategoryFind.DataBind()
            'ddlCategoryFind.Items.Insert(0, New ListItem("-- All --", ""))
        Else
            lblerror.Text = rst.Message
        End If
        'Dim _myTable As DataTable
        'Try
        '    _myTable = _cls.QueryTable("select convert(varchar,category_id) 'ID',category_name 'Name' from setup_category_master order by 2")

        '    'If Session("SetupCategoryMaster") Is Nothing Then
        '    '    _myDs = _cls.Query("select '' ID ;select '' id,'-- All --' name  union select convert(varchar,category_id) 'ID',category_name 'Name' from setup_category_master order by 2")
        '    '    Session("SetupCategoryMaster") = _myDs
        '    'Else
        '    '    _myDs = CType(Session("SetupCategoryMaster"), DataSet).Copy
        '    '    _myDs.Tables(1).Rows(0)(0) = ""
        '    '    _myDs.Tables(1).Rows(0)(1) = "-- All --"
        '    'End If

        '    'Table 1 is due to dataset table 1 in SetupCategory
        '    ddlCategoryID.DataSource = _myTable
        '    ddlCategoryID.DataMember = _myTable.TableName
        '    ddlCategoryID.DataTextField = "name"
        '    ddlCategoryID.DataValueField = "id"
        '    ddlCategoryID.DataBind()

        '    ddlCategoryFind.DataSource = _myTable
        '    ddlCategoryFind.DataMember = _myTable.TableName
        '    ddlCategoryFind.DataTextField = "name"
        '    ddlCategoryFind.DataValueField = "id"
        '    ddlCategoryFind.DataBind()
        '    ddlCategoryFind.Items.Insert(0, New ListItem("-- All --", ""))
        'Catch ex As Exception
        '    lblerror.Text = ex.ToString
        'End Try
    End Sub

    Private Sub fillddlManufacturerID()
        Dim _myTable As DataTable
        _myTable = _cls.QueryTable("select manufacturer_id 'ID', Name  from setup_manufacturer_master order by 2")

        ddlManufacturerID.DataSource = _myTable
        ddlManufacturerID.DataTextField = "Name"
        ddlManufacturerID.DataValueField = "ID"
        ddlManufacturerID.DataBind()
        'ddlManufacturerID.Items.Insert(0, New ListItem("-- Select --", "0"))

    End Sub

    Private Sub fillddlMeasurment()
        Dim _myTable As DataTable
        _myTable = _cls.QueryTable("select MEASURMENT_TYPE_ID,MEASURMENT_TYPE_Name from SETUP_ITEM_MEASURMENT_TYPE order by 2")

        Me.ddlMeasurementType.DataSource = _myTable
        Me.ddlMeasurementType.DataTextField = "MEASURMENT_TYPE_Name"
        Me.ddlMeasurementType.DataValueField = "MEASURMENT_TYPE_Name"
        Me.ddlMeasurementType.DataBind()

    End Sub

    Private Sub fillddlWarehouseid()
        Dim _myTable As DataTable

        _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")

        ddlWarehouseID.DataSource = _myTable
        ddlWarehouseID.DataTextField = "Name"
        ddlWarehouseID.DataValueField = "id"
        ddlWarehouseID.DataBind()

    End Sub

    Private Function fillGridView1(ByVal _strddlFilter As String, ByVal _strTxtFilter As String) As DataTable
        Dim _myTable As DataTable
        Try
            If _strTxtFilter.Trim.Length > 0 Then _strTxtFilter = " And I.Name Like '%" & _strTxtFilter & "%'"
            If _strddlFilter <> "" Then _strddlFilter = " And I.Category_ID ='" & _strddlFilter & "'"

            _myTable = _cls.QueryTable("select I.Category_ID 'Category ID',C.Category_Name 'Category',I.Item_Id 'Item ID', I.name 'Name' ,I.Description,I.Part_No 'Part No.' ,M.Name 'Manufacturer', I.Measurement_Type [Measurement Type],I.Item_Location 'Location',I.Item_Type 'Type',I.Item_Mode 'Mode',I.Minimum_Level [Min Level],I.Maximum_Level [Max Level],I.Reorder_Level [Reorder Level] ,Convert(varchar,I.Last_Price,102) [Last Price],Convert(varchar,I.Standard_Price,102) [Standard Price],W.Warehouse_Name 'Warehouse',I.Is_Active 'Active' from inventory_setup_Item_master I,setup_category_master C,setup_warehouse_master W, setup_manufacturer_master M where M.Manufacturer_ID=I.Manufacturer_ID and I.Category_ID=C.Category_ID and I.Warehouse_ID=W.warehouse_ID " & _strTxtFilter & _strddlFilter & " order by Item_ID")
            '_myTable = _cls.QueryTable("select I.Category_ID 'Category ID',C.Category_Name 'Category',I.Item_Id 'ID', I.name 'Name' ,I.Description,I.Part_No 'Part No.' ,I.Manufacturer_ID,M.Name 'Manufactuer',I.Item_Location 'Location',I.Item_Type 'Type',I.Minimum_Level [Min Level],I.Maximum_Level [Max Level],I.Reorder_Level [Reorder Level], I.Measurement_Type [Measurement Type] ,I.Last_Price [Last Price],I.Standard_Price [Standard Price],I.Item_Mode 'Mode',I.Warehouse_ID,W.Warehouse_Name 'Warehouse',I.Is_Active 'Active' from inventory_setup_Item_master I,setup_category_master C,setup_warehouse_master W, setup_manufacturer_master M where M.Manufacturer_ID=I.Manufacturer_ID and I.Category_ID=C.Category_ID and I.Warehouse_ID=W.warehouse_ID and I.Is_Active='true' " & _strTxtFilter & _strddlFilter & " order by Item_ID")

            ' _myTable.Columns.RemoveAt(0) '' remove Category ID
            '_myTable.Columns.RemoveAt(6) '' remove Manufacturer ID
            '_myTable.Columns.RemoveAt(15) '' remove Supplier ID

            GridView1.DataSource = _myTable
            GridView1.DataBind()

            Return _myTable

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Function

    'Function fillddlItemIDs() As DataTable
    '    ' calling in datagrid
    '    If Session("Items") Is Nothing Or Session("ItemsByCategory") Is Nothing Then
    '        Dim _myTable As DataTable
    '        _myTable = CType(MPRBO.GetItemMasterData.ResultSet, DataSet).Tables(0)
    '        Session("Items") = _myTable
    '        Session("ItemsByCategory") = _myTable
    '    End If
    '    Return Session("Items")
    'End Function

    '  <WebMethod()> _
    '   <Script.Services.ScriptMethod()> _
    'Public Shared Function GetItemList( _
    'ByVal prefixText As String, _
    'ByVal count As Integer) As String()

    '      Dim dt As DataTable
    '      Dim dv As DataView
    '      Dim suggestions As List(Of String) = New List(Of String)
    '      dt = HttpContext.Current.Session("ItemsByCategory")
    '      If Not dt Is Nothing Then
    '          dv = dt.Copy.DefaultView
    '          dv.RowFilter = "Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
    '          dv.Sort = "Name Asc"

    '          Dim c As String = prefixText.First()
    '          Dim Num As Double
    '          Dim isNum As Boolean = Double.TryParse(c, Num)
    '          Dim indx As Integer = 0
    '          For Each dvr As DataRowView In dv


    '              If indx <= count Then
    '                  suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "    ---    " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
    '                  indx += 1
    '              End If

    '          Next
    '      End If
    '      Return suggestions.ToArray()
    '  End Function

    'Private Sub setDSApplication()
    '    Try
    '        _myDs = CType(Application("DSItem"), DataSet).Copy

    '        If ViewState("RecFound") <> "1" Then
    '            ''_cls = New clsSetup
    '            _myDs = _cls.Query("select '' id,'-- Select --' name  union select Item_ID ID,Name from setup_Item_master order by 2")

    '        ElseIf ViewState("RecFound") = "1" Then
    '            For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
    '                If _myDs.Tables(0).Rows(i)(0) = txtItemID.Text.Trim Then
    '                    _myDs.Tables(0).Rows(i)(1) = txtItemName.Text
    '                    Exit For
    '                End If
    '            Next
    '        End If

    '        Application("DSItem") = _myDs

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    Finally

    '        _myDs = Nothing
    '    End Try
    'End Sub

    Private Sub txtClear()
        ViewState("RecFound") = ""
        txtItemID.Text = ""
        Me.txtItemID.ReadOnly = False
        txtItemName.Text = ""
        txtDescription.Text = ""
        txtPartNo.Text = ""
        ddlCategoryID.SelectedIndex = 0
        ddlManufacturerID.SelectedIndex = 0
        ddlWarehouseID.SelectedIndex = 0
        Me.ddlItemMode.SelectedIndex = 0
        Me.ddlMeasurementType.SelectedIndex = 0
        Me.txtlocation.Text = ""
        Me.ckbIsActive.Checked = True
        rbLocal.Checked = True
        rbImported.Checked = False
        txtMinimumLevel.Text = "0"
        txtMaximumLevel.Text = "0"
        txtReorderLevel.Text = "0"
        txtLastPrice.Text = "0"
        txtStandardPrice.Text = "0"
        lblerror.Text = ""
    End Sub

    'Function IsItemValid(ByVal ItemName As String, Optional ByRef ItemID As String = "") As Boolean
    '    Dim dt As DataTable
    '    dt = HttpContext.Current.Session("ItemsByCategory")
    '    'If dt Is Nothing Then
    '    '    'If Me.ddlCategoryAdd.SelectedValue = "" Then
    '    '    '    dt = fillddlItemID()
    '    '    'Else

    '    '    Dim rst As Result = FillddlCategoryItem(Me.ddlCategoryAdd.SelectedValue)
    '    '    dt = rst.ResultSet.Tables(0)
    '    'End If
    '    Session("ItemsByCategory") = dt
    '    'End If
    '    Dim foundRows As DataRow() = _
    '     dt.Select("Item_ID='" & ItemName & "'", "", DataViewRowState.OriginalRows)
    '    Dim dr As DataRow
    '    If foundRows.Length <= 0 Then
    '        Return False
    '    Else
    '        dr = foundRows(0)
    '        ItemID = dr.Item("Item_ID")
    '        Return True
    '    End If
    'End Function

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

            objCategoryDetail = New Category_Detail
            rfvItemName.Enabled = False
            rfvItemID.Enabled = False
            rfvCategoryID.Enabled = False
            revMinimumLevel.Enabled = False
            revMaximumLevel.Enabled = False
            revReorderLevel.Enabled = False
            'revStandardPrice.Enabled = False
            'revLastPrice.Enabled = False
            rfvWarehouseID.Enabled = False
            Me.rfvMeasurementType.Enabled = False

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
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ItemFormID, "CanPrepare") = False Then
                    Me.btnSave.Enabled = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ItemFormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    Me.btnSave.Enabled = True
                End If

                fillddlCategoryID()
                fillddlItemMode()
                fillddlManufacturerID()
                fillddlWarehouseid()
                fillddlMeasurment()
                Me.txtItemID.ReadOnly = False
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Function GetCode() As String
    '    Dim str() As String = Me.ddlCategoryID.SelectedItem.Text.Split("[")
    '    If str.Length > 1 Then
    '        If Not String.IsNullOrEmpty(Me.txtItemID.Text) Then
    '            Return String.Concat(str(1).TrimEnd("]"), "-", Me.txtItemID.Text)
    '        Else
    '            Return ""
    '        End If
    '    Else
    '        Return Me.txtItemID.Text
    '    End If
    'End Function

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvCategoryID.Enabled = True
            rfvItemID.Enabled = True
            Me.rfvItemName.Enabled = True
            revMinimumLevel.Enabled = True
            revMaximumLevel.Enabled = True
            revReorderLevel.Enabled = True
            'revStandardPrice.Enabled = True
            'revLastPrice.Enabled = True
            rfvWarehouseID.Enabled = True
            Me.rfvMeasurementType.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                Dim ItemCode As String = Me.txtItemID.Text.Trim 'GetCode()
                '_expDate = txtExpiryDate.Text.Split("/")
                '_expDate(0) = _expDate(2) & "-" & _expDate(1) & "-" & _expDate(0)

                If ViewState("RecFound") <> "1" Then
                    If ItemIDExists(ItemCode) Then
                        lblerror.Text = "Item ID already exists!"
                        Exit Sub
                    Else
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("Insert Into Inventory_setup_Item_master (Item_Mode,Item_Location,Is_Active,category_id,Item_ID,name,Description,Part_No,Manufacturer_ID, Item_Type, Make_ID, Make_Date,Minimum_Level,Maximum_Level,Reorder_Level,Measurement_Type,Last_Price,Standard_Price,Warehouse_ID) Values ('" & ddlItemMode.SelectedItem.Text & "','" & txtlocation.Text.Trim & "','" & ckbIsActive.Checked & "','" & ddlCategoryID.SelectedValue & "', '" & ItemCode.ToUpper & "', '" & txtItemName.Text.Trim & "', '" & txtDescription.Text.Trim & "', '" & txtPartNo.Text.Trim & "', '" & ddlManufacturerID.SelectedValue & "', '" & IIf(rbLocal.Checked = True, "L", "I") & "', '" & User.Identity.Name & "', getdate(),'" & txtMinimumLevel.Text & "','" & txtMaximumLevel.Text & "','" & txtReorderLevel.Text & "','" & Me.ddlMeasurementType.SelectedItem.Text & "','" & txtLastPrice.Text & "','" & txtStandardPrice.Text & "','" & ddlWarehouseID.SelectedValue & "')")
                    End If

                ElseIf ViewState("RecFound") = "1" Then
                    If ItemIDExists(ItemCode) Then
                        lblerror.Text = "Item ID already exists!"
                        Exit Sub
                    Else
                        ''_cls = New clsSetup
                        _RetVal = _cls.Insert("update Inventory_setup_Item_master set Item_Mode='" & ddlItemMode.SelectedItem.Text & "',Item_Location='" & txtlocation.Text.Trim & "',Is_Active='" & ckbIsActive.Checked & "' ,category_id='" & ddlCategoryID.SelectedValue & "',Item_ID='" & ItemCode.ToUpper & "',name='" & Me.txtItemName.Text.Trim & "',Description='" & txtDescription.Text & "',Part_No='" & txtPartNo.Text & "',Manufacturer_ID='" & ddlManufacturerID.SelectedValue & "', Item_Type='" & IIf(rbLocal.Checked = True, "L", "I") & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate(), Minimum_Level='" & txtMinimumLevel.Text & "',Maximum_Level='" & txtMaximumLevel.Text & "',Reorder_Level='" & txtReorderLevel.Text & "',Measurement_Type='" & Me.ddlMeasurementType.SelectedItem.Text & "',Last_Price='" & txtLastPrice.Text & "',Standard_Price='" & txtStandardPrice.Text & "',Warehouse_ID='" & ddlWarehouseID.SelectedValue & "' where Item_ID='" & ViewState("ItemID") & "'")
                    End If
                End If

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))
                    '          Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                    'setDSApplication()
                    txtClear()
                    btnFind_Click(sender, e)
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub fillData()
        Dim _myTable As DataTable
        Try
            '    revItemID.Enabled = True
            rfvItemID.Enabled = True
            Page.Validate()

            If Page.IsValid = True Then

                _myTable = _cls.QueryTable("select I.Item_Mode,Is_Active,I.Item_Location,I.Category_ID,I.Item_Id 'ID', I.name 'Name' ,I.Description,I.Part_No ,I.Manufacturer_ID, I.Item_Type,I.Minimum_Level,I.Maximum_Level,I.Reorder_Level, I.Measurement_Type ,I.Last_Price,I.Standard_Price ,I.Warehouse_ID from Inventory_setup_Item_master I where Item_ID='" & Me.txtItemID.Text.Trim & "'")

                If _myTable.Rows.Count > 0 Then
                    'Me.txtItemID.Text = FilterCode(Me.txtItemID.Text.Trim)
                    ViewState("ItemID") = txtItemID.Text.Trim
                    ddlCategoryID.SelectedValue = IIf(_myTable.Rows(0).IsNull("category_id"), "", _myTable.Rows(0)("category_id"))
                    txtItemName.Text = _myTable.Rows(0)("name")
                    txtDescription.Text = _myTable.Rows(0)("Description")
                    txtPartNo.Text = _myTable.Rows(0)("Part_No")
                    ddlManufacturerID.SelectedValue = IIf(_myTable.Rows(0).IsNull("manufacturer_id"), 1, _myTable.Rows(0)("manufacturer_id"))
                    ddlWarehouseID.SelectedValue = IIf(_myTable.Rows(0).IsNull("warehouse_id"), 1, _myTable.Rows(0)("warehouse_id"))
                    txtMaximumLevel.Text = _myTable.Rows(0)("Maximum_Level")
                    txtMinimumLevel.Text = _myTable.Rows(0)("Minimum_Level")
                    txtReorderLevel.Text = _myTable.Rows(0)("Reorder_Level")
                    ckbIsActive.Checked = _myTable.Rows(0)("Is_Active")
                    Me.ddlMeasurementType.SelectedValue = _myTable.Rows(0)("Measurement_Type")
                    txtStandardPrice.Text = String.Format("{0:F}", _myTable.Rows(0)("Standard_Price"))
                    txtLastPrice.Text = String.Format("{0:F}", _myTable.Rows(0)("Last_Price"))
                    Me.txtlocation.Text = IIf(_myTable.Rows(0).IsNull("Item_Location"), "", _myTable.Rows(0)("Item_Location"))

                    If _myTable.Rows(0).IsNull("Item_Mode") = True Then
                        Me.ddlItemMode.SelectedIndex = 0
                    Else
                        Me.ddlItemMode.SelectedValue = _myTable.Rows(0)("Item_Mode")
                    End If

                    If _myTable.Rows(0)("Item_Type") = "L" Then
                        rbLocal.Checked = True
                        rbImported.Checked = False
                    Else
                        rbImported.Checked = True
                        rbLocal.Checked = False
                    End If
                    ViewState("RecFound") = "1"
                    Exit Sub
                End If

                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('The record does not exist!')", True)
                '                   Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "alert", "alert('The record does not exist!')", True)
                txtClear()
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFind.Click
        fillGridView1(ddlCategoryFind.SelectedValue, Me.txtItem.Text.Trim)
        '.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim)
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        txtItemID.Text = GridView1.SelectedDataKey.Value
        Me.txtItemID.ReadOnly = True
        fillData()
    End Sub

    'Protected Sub txtItem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItem.TextChanged
    '    Dim price As Double = 0
    '    Dim Item As String = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim

    '    Dim ItemID As String = ""
    '    If Item <> "" Then
    '        If IsItemValid(Item, ItemID) Then
    '            'txtItem.Text = ItemID
    '            Me.lblerror.Text = ""
    '            Me.btnFind.Enabled = True
    '        Else
    '            Me.lblerror.Text = "The item does not exist in the inventory!"
    '            Me.btnFind.Enabled = False
    '            Exit Sub
    '        End If
    '    End If
    'End Sub

    Function FilterCode(ByVal DBCode As String) As String
        If DBCode <> String.Empty Then
            Dim str() As String = DBCode.Split("[")

            If str.Length > 1 Then
                DBCode = str(1).TrimEnd("]")
                'DBCode = DBCode.Replace(String.Concat(str(1).TrimEnd("]"), "-"), "")
                Return DBCode
            Else
                Return ""
            End If
        End If

        Return ""
    End Function

    Protected Sub ddlCategoryID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCategoryID.SelectedIndexChanged
        Dim CategoryCode As String = FilterCode(Me.ddlCategoryID.SelectedItem.Text)
        Dim dtItem As DataTable

        If CategoryCode = "" Then
            Me.txtItemID.ReadOnly = False
        Else
            dtItem = _cls.QueryTable("select ISNULL(Max(Item_ID),'-0') 'Item_ID' from INVENTORY_setup_item_master where Category_ID = '" & Me.ddlCategoryID.SelectedValue & "'")
            'tblItem = _cls.QueryTable("select Max(Item_ID) from INVENTORY_setup_item_master where (Item_ID Like '" & str2 & "%')")

            If dtItem.Rows.Count > 0 Then
                Dim itemID As String = dtItem.Rows(0)("Item_ID")
                itemID = (itemID.Substring(itemID.LastIndexOf("-") + 1)) + 1

                Me.txtItemID.Text = CategoryCode + "-" + itemID.ToString.PadLeft(4, "0"c)
            End If
            'Me.txtItemID.ReadOnly = True
        End If
    End Sub
#End Region

End Class
