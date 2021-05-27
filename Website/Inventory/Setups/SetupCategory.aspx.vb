Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.IO
Imports System.Data.OleDb
Imports System.Web.Services
Imports System.Data.SqlClient


Partial Class WebInventory_SetupCategory
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _myDs As DataSet
    Dim ICFormID As Integer = 167
    Dim objCategoryDetail As Category_Detail

#End Region

#Region " Procedure "


    Private Function CategoryCodeExists(ByVal _CategoryCode As String) As Boolean
        Dim _myTable As DataTable
        Try

            ''If ViewState("RecFound") = "1" Then If ViewState("CategoryID") = _CategoryCode Then Return False
            ''_myTable = _cls.QueryTable("select Count(*) Count from Inventory_setup_Item_master where Item_id='" & _ItemID & "'")
            _myTable = _cls.QueryTable("select Count(*) Count from SETUP_CATEGORY_MASTER where Category_Code='" & _CategoryCode & "'")
            ' and Item_ID <> '" & ViewState("ItemID") & "'
            If _myTable.Rows(0)(0) > 0 Then Return True Else Return False
            Return False

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Function


    Private Sub fillddlRootCategoryID()

        Dim rst As Result = objCategoryDetail.GetCategoryData(0)
        Dim rst_Main As Result = objCategoryDetail.GetCategoryDataMain(-1, 0)

        Dim FirstLevel As Result = objCategoryDetail.GetCategoryFirstLevel()

        FirstLevelCategory.DataSource = FirstLevel.ResultSet.Tables(0)
        FirstLevelCategory.DataValueField = "Category_ID"
        FirstLevelCategory.DataTextField = "Category_Name"
        FirstLevelCategory.DataBind()
        FirstLevelCategory.Items.Insert(0, New ListItem("--All--", ""))

        ViewState("cat_level") = 1
        If rst.IsSuccessful = True Then



            Session("setupcategorymaster") = rst_Main.ResultSet
            Me.ddlRootCategoryID.Items.Clear()
            Me.ddlRootCategoryID.Items.Add(New ListItem("-- Select --", ""))
            Me.ddlRootCategoryID.Items.Add(New ListItem("< None >", "0"))

            For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                '  viewstate("cat_level") = 1
                Dim name As String = dr.Item("categorydata").ToString.Split("|")(1)
                If dr.Item("categorydata").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("category_code"), "]")
                    ViewState("cat_level") += 0
                End If
                Dim s As String = New String("-", CStr((dr.Item("depth") - 1) * 6))
                Me.ddlRootCategoryID.Items.Add(New ListItem(String.Concat(s, Chr(187), " ", name) & " |" & dr.Item("depth"), dr.Item("category_id")))
                ViewState("cat_level") += 1
            Next
        Else
            Me.lblError.Text = rst.Message
        End If



    End Sub

    Private Sub fillDGCategory()
        GridView1.DataSource = CType(Session("SetupCategoryMaster"), DataSet).Tables(0)
        GridView1.DataBind()
    End Sub

    Private Sub txtClear()
        txtCategoryID.ReadOnly = True
        txtCategoryID.Text = ""
        txtCategoryName.Text = ""
        ' Me.txtCategoryCode.Text = ""
        ddlRootCategoryID.SelectedIndex = 0
        Me.txtCOAID.Text = ""
        lblError.Text = ""
    End Sub

    Private Function AddMultipleRows(ByVal val As Integer) As DataTable
        Dim rowsIndex As Integer = 0
        '  Dim dt As DataTable = CreateCategoryDT()

        Dim dt As DataTable = Session("dtCategory")
        Dim drCurrent As DataRow = Nothing
        'For i As Integer = val To dt.Rows.Count + 1 Step -1 

        For i As Integer = 1 To val Step +1

            Dim dr As DataRow = dt.NewRow()
            dr("Category_ID") = rowsIndex + i
            dr("Root_Category_ID") = ddlRootCategoryID.SelectedValue
            dr("Category_Name") = String.Empty

            dr("Action") = "N"

            dt.Rows.Add(dr)
            gvRows.DataSource = dt
            gvRows.DataBind()
            Me.gvRows.Rows(0).Visible = False
            Me.gvRows.Rows(0).Controls.Clear()
            Me.gvRows.Rows(0).Cells.Clear()

        Next
        If (ddlRootCategoryID.SelectedValue <> 0) Then
            Dim i As Integer = (ddlRootCategoryID.SelectedItem.Text.Split("|")(1))

        Else

        End If
        Session("dtCategory") = dt

        Return dt
    End Function

    Public Sub PopulateCategoryGrid(ByVal dt As DataTable)
        gvRows.DataSource = dt
        gvRows.DataBind()
    End Sub

    Public Property Category_DT() As DataTable
        Get
            Return DirectCast(ViewState("ReferenceAllowanceDeduction"), DataTable)
        End Get
        Set(ByVal value As DataTable)
            ViewState("ReferenceAllowanceDeduction") = value
        End Set
    End Property

    Public Function CreateCategoryDT() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Category_ID")
        dt.Columns.Add("Root_Category_ID")
        dt.Columns.Add("Category_Name")
        dt.Columns.Add("Action")
        dt.Columns.Add("COAEXPENSE_ID")
        Return dt
    End Function

    Protected Sub gvRows_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        If e.CommandName.Equals("Add") Then


            lblError.Text = String.Empty


            Dim txtCategoryNameFooter As TextBox = DirectCast(gvRows.FooterRow.FindControl("txtCategoryNameFooter"), TextBox)
            Dim txtCOAIDFooter As TextBox = DirectCast(gvRows.FooterRow.FindControl("txtCOAIDFooter"), TextBox)
            Dim txtCategoryCodeFooter As TextBox = DirectCast(gvRows.FooterRow.FindControl("txtCategoryCodeFooter"), TextBox)
            Dim txtCOAEXPENSEID As TextBox = DirectCast(gvRows.FooterRow.FindControl("txtCOAEXPENSEIDFooter"), TextBox)
            Dim dt As DataTable = Session("dtCategory")

            If dt.Rows(0).Item("Category_Name").ToString = String.Empty Then
                dt.Clear()
            End If


            Dim rows() As DataRow = dt.Select("Category_Name = '" & txtCategoryNameFooter.Text.Trim & "'")

            If rows.Count > 0 Then
                lblError.Text = "Category name must not be same!"
                Exit Sub
            End If



            If txtCategoryNameFooter.Text = "" Then
                lblError.Text = "Category Name must be enter!"
                Exit Sub
            End If



            If txtCategoryCodeFooter.Text.Length > 2 Then
                lblError.Text = "Only 2 digits of Category Code allowed!"
                Exit Sub
            End If

            Dim referenceId As Long = 0

            If Session("dtCategory").Rows.Count > 0 Then

                referenceId = Convert.ToInt64(Session("dtCategory").Compute("Max(Category_ID)", ""))
            End If
            Dim CategoryCode As String
            Dim rst As Result = objCategoryDetail.GetCategoryCode(ddlRootCategoryID.SelectedValue)
            For Each dd As DataRow In rst.ResultSet.Tables(0).Rows
                '  viewstate("cat_level") = 1
                Dim name As String = dd.Item("CategoryCode").ToString
                CategoryCode = name

            Next


            Dim count As Integer = dt.Rows.Count()

            Dim dr As DataRow = dt.NewRow()
            dr("Category_ID") = referenceId + 1
            dr("Root_Category_ID") = ddlRootCategoryID.SelectedValue
            dr("Category_Name") = txtCategoryNameFooter.Text.Trim()
            dr("COA_ID") = txtCOAIDFooter.Text.Trim()
            dr("COAEXPENSE_ID") = txtCOAEXPENSEID.Text.Trim()
            dr("Action") = "N"
            If (ddlRootCategoryID.SelectedValue = 0) Then
                dr("Category_Code") = "0" & (count + 1)
            ElseIf ((count + 1) > 9) Then

                dr("Category_Code") = CategoryCode & "-" & (count + 1)
            Else
                dr("Category_Code") = CategoryCode & "-" & "0" & (count + 1)
            End If
            'txtCategoryCodeFooter.Text.Trim()

            dt.Rows.Add(dr)

            Session("dtCategory") = dt

            PopulateCategoryGrid(dt)

        End If
    End Sub

    Protected Sub ddlRootCategoryID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRootCategoryID.SelectedIndexChanged

        lblError.Text = String.Empty

        Dim rst As Result = objCategoryDetail.GetCategoryRootData(ddlRootCategoryID.SelectedValue)
        If (rst.ResultSet.Tables(0).Rows.Count() = 0) Then

            Session("dtCategory") = rst.ResultSet.Tables(0)
            AddMultipleRows(1)
        Else
            gvRows.DataSource = rst.ResultSet.Tables(0)
            gvRows.DataMember = rst.ResultSet.Tables(0).TableName
            gvRows.DataBind()
            Session("dtCategory") = rst.ResultSet.Tables(0)
        End If

        If (ddlRootCategoryID.SelectedValue <> 0) Then
            Dim i As Integer = (ddlRootCategoryID.SelectedItem.Text.Split("|")(1))

        End If



    End Sub

    Function GetCode(ByVal CategoryCode As String) As String
        Dim str() As String = Me.ddlRootCategoryID.SelectedItem.Text.Split("[")
        If str.Length > 1 Then
            If Not String.IsNullOrEmpty(CategoryCode) Then

                Return String.Concat(str(1).Split(New Char() {"[", "]"}, StringSplitOptions.RemoveEmptyEntries)(0), "-", CategoryCode)
            Else
                Return ""
            End If
        Else
            Return CategoryCode
        End If
    End Function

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
            rfvCategoryName.Enabled = False
            rfvCategoryID.Enabled = False
            revCategoryID.Enabled = False

            If Not Page.IsPostBack Then

                'Category_DT = CreateCategoryDT()
                Session("dtCategory") = CreateCategoryDT()

                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    ''Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    Dim rst As Result = userBO.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    End If
                End If

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ICFormID, "CanPrepare") = False Then
                    Me.btnSave.Enabled = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ICFormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    Me.btnSave.Enabled = True
                End If
                fillddlRootCategoryID()
                fillDGCategory()



                'Dim conn As SqlConnection
                'conn = New SqlConnection()
                'conn.ConnectionString = ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString
                'conn.Open()

                'Dim strselect As String
                ''strselect = "select Category_Code,Category_Name from UBL_ERP.dbo.SETUP_CATEGORY_MASTER"
                'strselect = "select Category_Code,Category_Name from dbo.SETUP_CATEGORY_MASTER"

                ' ''Dim cmd As OleDbCommand = New OleDbCommand("SELECT *,'" & User.Identity.Name & "' as 'Make_ID',getdate() as 'Make_Date' FROM [Sheet1$]", oledbConn)
                'Dim cmd As SqlCommand = New SqlCommand(strselect, conn)
                'Dim oleda As SqlDataAdapter = New SqlDataAdapter()
                'oleda.SelectCommand = cmd
                'Dim ds As DataSet = New DataSet()
                'oleda.Fill(ds, "ManualCategory")

                'Session("ManualCategory") = ds.Tables(0)

                'conn.Close()

            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub
    Function FilterCode(ByVal DBCode As String) As String
        Dim str() As String = Me.ddlRootCategoryID.SelectedItem.Text.Split("[")
        If str.Length > 1 Then
            If DBCode <> String.Empty Then
                DBCode = DBCode.Replace(String.Concat(str(1).TrimEnd("]"), "-"), "")
            End If
        End If
        Return DBCode
    End Function
    Function CodeExists(ByVal Code As String, ByRef CategoryName As String) As Boolean

        If ViewState("RecFound") = "1" Then If ViewState("CatCode") = Code Then Return False

        _myDs = CType(Session("SetupCategoryMaster"), DataSet)
        For Each dr As DataRow In _myDs.Tables(0).Rows
            If dr.Item("Category_Code") = Code Then
                CategoryName = dr.Item("Category_Name")
                Return True
            End If
        Next
        Return False
    End Function
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click


        Dim _ReturnValue(), _RetVal As String
        Try
            If (ValidateDuplicateCategory(gvRows)) Then
                lblError.Text = "Category name/Category Code must be unique!"
                Exit Sub
            End If

            For Each row As GridViewRow In gvRows.Rows
                Dim a As String = ddlRootCategoryID.SelectedValue
                Dim CategoryName As TextBox = DirectCast(row.FindControl("txtCategoryName"), TextBox)
                Dim COAID As TextBox = DirectCast(row.FindControl("txtCOAID"), TextBox)
                Dim CategoryID As Label = DirectCast(row.FindControl("lblCategoryID"), Label)
                Dim CategoryCode As TextBox = DirectCast(row.FindControl("txtCategoryCode"), TextBox)
                Dim COAEXPENSEID As TextBox = DirectCast(row.FindControl("txtCOAEXPENSEID"), TextBox)
                'Dim Code As String = GetCode(CategoryCode.Text)


                Dim lblID As Label = DirectCast(row.FindControl("lblID"), Label)

                If CategoryName.Text.Length > 50 And CategoryCode.Text <> "" Then
                    lblError.Text = "Category Name must be less than or equal to 50"
                    Exit Sub
                End If

                If (lblID.Text = "U") Then

                    If (CategoryName.Text <> String.Empty) Then
                        Dim rst As String = objCategoryDetail.Insert_Category_Updated_Master(ddlRootCategoryID.SelectedValue, CategoryName.Text, User.Identity.Name, COAID.Text.Trim, CategoryID.Text.Trim, COAEXPENSEID.Text.Trim)
                        '_RetVal = _cls.Insert("update setup_category_master set root_category_id='" & ddlRootCategoryID.SelectedValue & "', category_name='" & CategoryName.Text & "',COA_ID='" & COAID.Text.Trim & "',Category_Code='" & CategoryCode.Text.Trim & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Category_ID='" & CategoryID.Text.Trim & "'")
                    End If
                ElseIf (lblID.Text = "N") Then
                    If (CategoryName.Text <> String.Empty Or COAID.Text <> String.Empty) Then


                        Dim rst As String = objCategoryDetail.Insert_Category_Master(ddlRootCategoryID.SelectedValue, CategoryName.Text, User.Identity.Name, COAID.Text.Trim, CategoryCode.Text.Trim, COAEXPENSEID.Text.Trim)
                        '_RetVal = _cls.Insert("Insert Into setup_category_master (root_category_id, category_name, Make_ID, Make_Date,COA_ID,Category_Code) Values ('" & ddlRootCategoryID.SelectedValue & "', '" & CategoryName.Text & "', '" & User.Identity.Name & "', getdate(),'" & COAID.Text.Trim & "','" & CategoryCode.Text.Trim & "')")

                    End If
                Else
                End If
            Next
            lblError.Text = "Record has been saved successfully."

            fillddlRootCategoryID()
            fillData()


            fillddlRootCategoryID()
            fillDGCategory()

            gvRows.DataSource = Nothing
            gvRows.DataBind()


        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub
    Public Function ValidateDuplicateCategory(ByVal Gv As GridView) As Boolean
        Dim DuplicateRecords As ArrayList = New ArrayList()

        For Each row As GridViewRow In gvRows.Rows
            Dim CategoryName As TextBox = DirectCast(row.FindControl("txtCategoryName"), TextBox)
            Dim CategoryCode As TextBox = DirectCast(row.FindControl("txtCategoryCode"), TextBox)
            Dim lblID As Label = DirectCast(row.FindControl("lblID"), Label)
            Dim strCategoryCode, strlblID As String
            strlblID = lblID.Text.Trim()




            If DuplicateRecords.Contains(CategoryName.Text) And CategoryName.Text.Trim <> String.Empty Then

                Return True
            ElseIf strlblID = "N" Then

                strCategoryCode = GetCode(CategoryCode.Text)

                If DuplicateRecords.Contains(strCategoryCode) Then

                    Return True

                End If
            Else
                DuplicateRecords.Add(CategoryName.Text)
                DuplicateRecords.Add(CategoryCode.Text)
            End If


        Next
        Return False
    End Function
    Private Sub fillData()
        Try
            revCategoryID.Enabled = True
            rfvCategoryID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                _myDs = CType(Session("SetupCategoryMaster"), DataSet)
                Dim dr() As DataRow = _myDs.Tables(0).Select("Category_ID = '" & Me.txtCategoryID.Text.Trim & "'")

                If dr.Length > 0 Then
                    Me.txtCategoryName.Text = dr(0)("Category_Name")
                    Me.ddlRootCategoryID.SelectedValue = IIf(dr(0).IsNull("Root_Category_ID"), "", dr(0)("Root_Category_ID"))
                    'Me.txtCOAID.Text = IIf(dr(0).IsNull("COA_ID"), "", dr(0)("COA_ID"))

                    Dim CatCode As String = IIf(dr(0).IsNull("Category_Code"), "", dr(0)("Category_Code"))
                    ViewState("CatCode") = CatCode
                    ' Me.txtCategoryCode.Text = FilterCode(CatCode)
                    ViewState("RecFound") = "1"
                    Me.txtCategoryID.ReadOnly = True
                Else
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('The record does not exist!')", True)
                    txtClear()
                End If

            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

            '_myds = nothing
        End Try
    End Sub
    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()

        fillddlRootCategoryID()
        fillDGCategory()

        gvRows.DataSource = Nothing
        gvRows.DataBind()

    End Sub
    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Me.txtCategoryID.Text = GridView1.SelectedDataKey.Value
        fillData()
    End Sub
    Protected Sub btnFilter_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim rst As Result = objCategoryDetail.GetCategoryData(Me.ddlRootCategoryID.SelectedItem.Value)
        If rst.IsSuccessful = True Then
            GridView1.DataSource = rst.ResultSet.Tables(0)
            GridView1.DataMember = rst.ResultSet.Tables(0).TableName
            GridView1.DataBind()
        Else
            Me.lblError.Text = rst.Message
        End If
    End Sub
    Protected Sub btnImport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnImport.Click

        Dim Flag As Boolean
        Flag = False

        Dim myPostedFile As HttpPostedFile = fuCategory.PostedFile
        Dim excelConnStr As String = ""
        Dim savepath As String = ""
        Dim msg As String = ""
        If (Not myPostedFile Is Nothing And myPostedFile.ContentLength > 0) Then
            Dim finfo As FileInfo = New FileInfo(myPostedFile.FileName)
            Dim ext As String = finfo.Extension.ToLower()
            Try
                If ext <> ".xls" And ext <> ".xlsx" Then
                    Me.lblError.Text = "Invalid file type, Import excel 2003/2007 file"
                    Exit Sub
                End If
                If Not Directory.Exists(Server.MapPath("~/inventory/InventoryCategoryDocs")) Then
                    Directory.CreateDirectory(Server.MapPath("~/inventory/InventoryCategoryDocs"))
                End If
                savepath = Server.MapPath(String.Concat("~/inventory/InventoryCategoryDocs/", UserProfileInfo.GetProfile.CompanyID, "-manualCategorydata", ext))
                fuCategory.SaveAs(savepath)
            Catch exo As IOException
                '' fuCategory = Nothing
                Me.lblError.Text = exo.Message
                Exit Sub
            Catch ex As Exception
                Me.lblError.Text = ex.Message
                Exit Sub
            End Try
            Select Case ext.ToLower
                Case ".xls"
                    excelConnStr = String.Concat("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""", savepath, """;Extended Properties=Excel 8.0")
                Case ".xlsx"
                    excelConnStr = String.Concat("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""", savepath, """;Extended Properties=Excel 12.0")
            End Select
            Dim oledbConn As OleDbConnection = New OleDbConnection(excelConnStr)
            oledbConn.Open()

            Dim strselect As String
            strselect = "SELECT *,'" & User.Identity.Name & "' as 'Make_ID','" & DateTime.Now.ToString() & "' as 'Make_Date' FROM [Sheet1$]"


            Dim cmd As OleDbCommand = New OleDbCommand(strselect, oledbConn)
            Dim oleda As OleDbDataAdapter = New OleDbDataAdapter()
            oleda.SelectCommand = cmd
            Dim ds As DataSet = New DataSet()
            oleda.Fill(ds, "ManualCategory")

            Dim _myDs As DataSet


            _myDs = DirectCast(Session("ManualCategory"), System.Data.DataTable).DataSet


            Dim conn As SqlConnection
            conn = New SqlConnection()
            conn.ConnectionString = ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString
            conn.Open()

            Dim strselect2 As String

            strselect2 = "select Category_Code,Category_Name from UBL_ERP.dbo.SETUP_CATEGORY_MASTER"


            Dim cmd2 As SqlCommand = New SqlCommand(strselect2, conn)
            Dim oleda2 As SqlDataAdapter = New SqlDataAdapter()
            oleda2.SelectCommand = cmd2
            Dim ds2 As DataSet = New DataSet()
            oleda2.Fill(ds2, "ManualCategory")

            Session("ManualCategory") = ds2.Tables(0)

            _myDs = DirectCast(Session("ManualCategory"), System.Data.DataTable).DataSet

            conn.Close()

            Dim myArrList As New ArrayList()
            For Each datarow As DataRow In _myDs.Tables(0).Rows
                myArrList.Add(datarow)
            Next

            Dim row As DataRow
            For i As Integer = 0 To myArrList.Count - 1

                For Each row In ds.Tables(0).Rows

                    If (myArrList(i).Item("Category_Code").ToString() = row.Item("Category_Code").ToString()) Or row.Item("Category_Name").ToString().Length > 50 Or row.Item("Category_Code").ToString().Length <> 8 Then

                        lblError.Text = "Duplicate Category Code, Category Name length is exceeding or Category Code is not equals to 8 digit in Excel File"
                        Flag = True
                        Exit Sub

                    End If
                Next
            Next

            myArrList = Nothing


            If Flag = False Then

                If objCategoryDetail.ImportManualAging(ds.Tables(0), msg) Then
                    ''BindGrid()
                    fillddlRootCategoryID()
                    fillDGCategory()

                    Alert.Show("Excel File Import Successfully")
                Else
                    Me.lblError.Text = msg
                    Exit Sub
                End If
            End If

            Me.lblError.Text = "select excel file to upload!"
        End If

    End Sub
    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click

        Dim conn As SqlConnection
        conn = New SqlConnection()
        conn.ConnectionString = ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString
        conn.Open()

        Dim strselect As String

        strselect = "select Root_Category_ID,Category_Code,Category_Name from UBL_ERP.dbo.SETUP_CATEGORY_MASTER"


        Dim cmd As SqlCommand = New SqlCommand(strselect, conn)
        Dim oleda As SqlDataAdapter = New SqlDataAdapter()
        oleda.SelectCommand = cmd
        Dim ds As DataSet = New DataSet()
        oleda.Fill(ds, "ManualCategory")

        conn.Close()

        Dim gvGrid As New GridView


        gvGrid.DataSource = ds.Tables(0)
        gvGrid.DataBind()



        GridViewExportUtil.Export("CategoryReport.xls", gvGrid)


    End Sub
    Protected Sub btnView_Click(sender As Object, e As EventArgs)
        Dim Category_ID As Integer = IIf(FirstLevelCategory.SelectedValue = "", -1, FirstLevelCategory.SelectedValue)
        Dim rst_Main As Result = objCategoryDetail.GetCategoryDataMain(0, Category_ID)
        If rst_Main.IsSuccessful = True Then
            GridView1.DataSource = rst_Main.ResultSet.Tables(0)
            GridView1.DataMember = rst_Main.ResultSet.Tables(0).TableName
            GridView1.DataBind()
        Else
            Me.lblError.Text = rst_Main.Message
        End If
    End Sub
#End Region

   
End Class
