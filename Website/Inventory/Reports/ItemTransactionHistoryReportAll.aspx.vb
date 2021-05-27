Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
'using Procurement_Lib.BLL;
Imports InventoryData.BLL

Imports System.IO
Imports iTextSharp.text.pdf
Imports iTextSharp.text.html.simpleparser
Imports iTextSharp.text.html

Partial Class WebInventory_ItemHistoryReportAll
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private Const pageSize As Integer = 30
    Dim FormID As Integer = 178
    Dim CBO As PurchaseRequestReportBAL
#End Region

#Region " Procedure "

    Private Sub fillDDL()
        Try
            'fillddlItem()
            fillddlWarehouse()
            AppUtility.setConfig()
            ''fillddlOriginType()
            ''fillddlOriginID("0")
            'Me.fillddlPurpose()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlItem()
    '    Dim _myTable As DataTable
    '    Try
    '        _myTable = _cls.QueryTable("select Item_ID ID,Name from inventory_setup_Item_master order by 2")

    '        ddlItemID.DataSource = _myTable
    '        ddlItemID.DataMember = _myTable.TableName
    '        ddlItemID.DataTextField = "Name"
    '        ddlItemID.DataValueField = "ID"
    '        ddlItemID.DataBind()

    '        Me.ddlItemID.Items.Insert(0, New ListItem("< All >", "0"))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub fillddlFormID(ByVal _myTable As DataTable)
        Try
            ddlFormID.Visible = True
            ddlFormID.Enabled = True
            ddlFormID.DataSource = _myTable
            ddlFormID.DataTextField = "Name"
            ddlFormID.DataValueField = "Form_ID"
            ddlFormID.DataBind()
            Me.ddlFormID.Items.Insert(0, New ListItem("All", "-1"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouse()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")

            ddlWarehouse.DataSource = _myTable
            ddlWarehouse.DataMember = _myTable.TableName
            ddlWarehouse.DataTextField = "Name"
            ddlWarehouse.DataValueField = "id"
            ddlWarehouse.DataBind()
            Me.ddlWarehouse.Items.Insert(0, New ListItem("< All >", 0))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    <WebMethod()> _
     <Script.Services.ScriptMethod()> _
  Public Shared Function GetItemList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()


        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("ItemsByCategory")
        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
            dv.Sort = "Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv


                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "    ---    " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    Function fillddlItemIDs() As DataTable
        ' calling in datagrid
        If Session("ItemsByCategory") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = CType(_objDataDetail.GetItemMasterData("ALL"), DataSet).Tables(0)
            Session("ItemsByCategory") = _myTable
        End If
        Return Session("ItemsByCategory")
    End Function

    Private Function getDSOriginType() As DataSet
        Dim _ds As New DataSet
        Try
            _ds.ReadXml(Request.PhysicalApplicationPath & "inventory\xml\OriginType.xml")
            Return _ds

        Catch ex As Exception
            Response.Write(ex.ToString)
            Return Nothing
        End Try
    End Function
    Private Sub setDSApplication()
        If Application("DSOriginType") Is Nothing Then
            Application("DSOriginType") = getDSOriginType()
        End If
        'If Application("DSFinancialDate") Is Nothing Then
        '    Application("DSFinancialDate") = getDSFinancialDate()
        'End If
    End Sub
    'Private Function getDSFinancialDate() As DataTable
    '    Dim _myTable As DataTable
    '    Try
    '        _myTable = _cls.QueryTable("select top 1 convert(varchar,Start_Date,101) 'Start_Date', convert(varchar,End_Date,101) 'End_Date'  from SETUP_FINANCIAL_YEAR_MASTER order by start_date desc")
    '        Return _myTable

    '    Catch ex As Exception
    '        Response.Write(ex.ToString)
    '        Return Nothing
    '    End Try
    'End Function

    'Private Sub fillddlOriginType()
    '    Dim _myTable As DataTable
    '    Try
    '        'lblOrigin.Visible = True
    '        ddlOriginType.Visible = True
    '        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

    '        ddlOriginType.DataSource = _myTable
    '        ddlOriginType.DataMember = _myTable.TableName
    '        ddlOriginType.DataTextField = "Name"
    '        ddlOriginType.DataValueField = "id"
    '        ddlOriginType.DataBind()
    '        Me.ddlOriginType.Items.Insert(0, New ListItem("< All >", "0"))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try

    'End Sub

    'Private Sub fillddlOriginID(ByVal _OriginTypeID As String)
    '    Dim _myTable As DataTable
    '    Try
    '        Select Case _OriginTypeID
    '            'Case "C"
    '            '    _myTable = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile order by 2")

    '            'Case "S"
    '            '    _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master order by 2")

    '            'Case "D"
    '            '    _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master order by 2")

    '            'Case "W"
    '            '    _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master  order by 2")

    '            Case "E"
    '                ' _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile  order by 2")
    '                _myTable = _cls.QueryTable(" SELECT EMP.Employee_ID id, CASE WHEN EMP.Middle_Name IS NULL  THEN EMP.First_Name +  ' ' + EMP.Last_Name ELSE EMP.First_Name +  ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name END AS name from SETUP_EMPLOYEE_PERSONAL_MASTER AS EMP  order by 2")

    '            Case "S"
    '                _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master  order by 2")

    '            Case "D"
    '                _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master  order by 2")

    '            Case "B"
    '                _myTable = _cls.QueryTable("select Branch_ID id,Branch_Name name from setup_Branch_master  order by 2")

    '            Case "W"
    '                _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")

    '        End Select

    '        If _OriginTypeID = "0" Then
    '            ddlOriginID.Items.Clear()
    '        Else
    '            ddlOriginID.DataSource = _myTable
    '            ddlOriginID.DataMember = _myTable.TableName
    '            ddlOriginID.DataTextField = "name"
    '            ddlOriginID.DataValueField = "ID"
    '            ddlOriginID.DataBind()
    '        End If
    '        Me.ddlOriginID.Items.Insert(0, New ListItem("< All >", "0"))

    '        ' ddlSite.Items.Clear()

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub fillddlTransaction()
        'Transaction Type : MRR, MD , Receipt , Issue
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("SELECT * FROM inventory_setup_form_master WHERE 1=1 AND (Type = 2 OR Type = 4) AND (Description = 'Issue' OR Description = 'Receipt' OR Description = 'Store Return') ORDER BY 2")  ' FormType=2=Transaction

            ddlTransaction.DataSource = _myTable
            ddlTransaction.DataMember = _myTable.TableName
            ddlTransaction.DataTextField = "Description"
            ddlTransaction.DataValueField = "Form_ID"
            ddlTransaction.DataBind()
            Me.ddlTransaction.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlSite()
    '    Dim _myTable As DataTable
    '    Try
    '        _myTable = _cls.QueryTable("select S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Main_Type='" & ddlOriginType.SelectedValue & "' and S.Main_ID='" & ddlOriginID.SelectedValue & "' order by Site_Name ")

    '        ddlSite.DataSource = _myTable
    '        ddlSite.DataMember = _myTable.TableName
    '        ddlSite.DataTextField = "Site_Name"
    '        ddlSite.DataValueField = "Site_ID"
    '        ddlSite.DataBind()
    '        Me.ddlSite.Items.Insert(0, New ListItem("< All >", "0"))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    'Private Sub fillddlPurpose()
    '    Dim _myTable As DataTable

    '    _myTable = _cls.QueryTable("select purpose_id 'ID',Name from setup_Purpose_master order by 2")

    '    Me.ddlPurpose.DataSource = _myTable
    '    Me.ddlPurpose.DataTextField = "Name"
    '    Me.ddlPurpose.DataValueField = "Id"
    '    Me.ddlPurpose.DataBind()
    '    Me.ddlPurpose.Items.Insert(0, New ListItem("< All >", "0"))

    'End Sub

    Private Sub fillddlRootCategoryID()
        Dim rst As Result = _objDataDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            Me.ddlRootCategoryID.Items.Clear()
            Me.ddlRootCategoryID.Items.Add(New ListItem("All", "-1"))

            For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)
                If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                End If
                Dim S As String = New String("-", CStr((dr.Item("Depth") - 1) * 6))
                Me.ddlRootCategoryID.Items.Add(New ListItem(String.Concat(S, Chr(187), " ", name), dr.Item("Category_ID")))

            Next
        Else
            Me.lblerror.Text = rst.Message
        End If
    End Sub

    Private Sub fillGridView1()
        Dim _myDs As DataSet
        'Dim _myTable As DataTable
        Dim _SqlWhereRec = "", _SqlWhereIss = "", _FromDate(), _ToDate(), _SerialNo, _IRID, _ItemID As String
        Dim _myDv As DataView
        Try
            btnFirst.Visible = False
            btnPrevious.Visible = False
            btnNext.Visible = False
            btnLast.Visible = False
            lblCurrentPage.Visible = False
            lbltotalPages.Visible = False
            lblPageText1.Visible = False
            lblPageText2.Visible = False


            Dim sDate As String = String.Empty
            Dim eDate As String = String.Empty


            If (Me.txtFromDate.Text.Trim() <> String.Empty) Then

                Try
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text)).ToString()
                Catch ex As Exception
                    Me.lblerror.Text = "Invalid From Date format!"
                    Me.lblerror.Visible = True
                    Return
                End Try
            Else
                sDate = String.Empty
            End If

            If (Me.txtToDate.Text.Trim() <> String.Empty) Then

                Try
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtToDate.Text)).ToString()
                Catch ex As Exception
                    Me.lblerror.Text = "Invalid To Date format!"
                    Me.lblerror.Visible = True
                    Return
                End Try
            Else
                eDate = String.Empty
            End If

            _SerialNo = IIf(Not String.IsNullOrEmpty(txtSerialNo.Text.Trim()), txtSerialNo.Text.Trim(), "-1")

            _ItemID = txtItem.Text.Substring(txtItem.Text.IndexOf("---") + 5)

            Dim rst As Result = CBO.getItemHistory(ddlTransaction.SelectedValue.ToString(), Me.ddlWarehouse.SelectedValue.ToString(), ddlFormID.SelectedValue, ddlSegment.SelectedValue, _ItemID.Trim(), _SerialNo, sDate, eDate, ddlRootCategoryID.SelectedValue, ddlProperty.SelectedValue)

            If CType(rst.IsSuccessful, Boolean) Then
                If (rst.ResultSet.Tables.Count > 0) Then
                    lblerror.Text = String.Empty
                    ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0)
                    'rst.ResultSet.Tables(0).Rows.Clear()
                    _myDv = rst.ResultSet.Tables(0).DefaultView
                    _myDv.Sort = "Date2"  ' seperate date2 is required to sort at original date format
                    ViewState("sumTotalPrice") = rst.ResultSet.Tables(0).Compute("Sum(Total_Price)", "")
                    ViewState("RecQtyTotal") = rst.ResultSet.Tables(0).Compute("Sum(Rec_Quantity)", "")
                    ViewState("IssQtyTotal") = rst.ResultSet.Tables(0).Compute("Sum(Iss_Quantity)", "")

                    GridView1.DataSource = _myDv
                    GridView1.DataBind()

                    'setPages()
                End If
            End If
           

            '_myDv = _myDs.Tables(0).DefaultView
            '_myDv.Sort = "Date2"  ' seperate date2 is required to sort at original date format
            'ViewState("sumTotalPrice") = _myDs.Tables(0).Compute("Sum(Total_Price)", "")

            'GridView1.DataSource = _myDv
            'GridView1.DataBind()

            'setPages()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub Loadstartupdata()
        Dim rst As Result = _objDataDetail.GetTransHistoryStartUpData(User.Identity.Name)

        ddlTransaction.DataSource = rst.ResultSet.Tables(0)
        ddlTransaction.DataTextField = "Description"
        ddlTransaction.DataValueField = "Form_ID"
        ddlTransaction.DataBind()
        Me.ddlTransaction.Items.Insert(0, New ListItem("All", "-1"))

        ddlWarehouse.DataSource = rst.ResultSet.Tables(1)
        ddlWarehouse.DataTextField = "Name"
        ddlWarehouse.DataValueField = "id"
        ddlWarehouse.DataBind()
        Me.ddlWarehouse.Items.Insert(0, New ListItem("All", "-1"))

        ddlSegment.DataSource = rst.ResultSet.Tables(3)
        ddlSegment.DataTextField = "Meal_Period"
        ddlSegment.DataValueField = "Meal_Period_ID"
        ddlSegment.DataBind()
        Me.ddlSegment.Items.Insert(0, New ListItem("All", "-1"))

        fillddlItemIDs()
        fillddlRootCategoryID()
        fillddlFormID(rst.ResultSet.Tables(2))

        ddlProperty.DataSource = rst.ResultSet.Tables(4)
        ddlProperty.DataValueField = "Branch_ID"
        ddlProperty.DataTextField = "Branch_Name"
        ddlProperty.DataBind()
        ddlProperty.Items.Insert(0, New ListItem("All", "-1"))
        ddlProperty.SelectedValue = rst.ResultSet.Tables(5).Rows(0)("Branch_ID").ToString()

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
        Dim i As Integer = 0
        _objDataDetail = New Issue_Detail
        _cls = New clsSetup
        CBO = New PurchaseRequestReportBAL
        Try
            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Common.Modules.Inventory)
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
                Loadstartupdata()
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0

            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try
            ViewState("startrowindex") = 0
            ViewState("currentpagenumber") = 0

            fillGridView1()
            Dim i As Int64
            i = GridView1.Rows.Count()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub ddlMRRRef_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMRRRef.SelectedIndexChanged
    '    Try
    '        If ddlMRRRef.SelectedValue = "-- More --" Then
    '            fillddlMRRRef()
    '        End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    'Private Sub ddlOriginType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginType.SelectedIndexChanged
    '    fillddlOriginID(ddlOriginType.SelectedValue)
    'End Sub

    ''Private Sub ddlOriginID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginID.SelectedIndexChanged
    ' fillddlSite()
    ''End Sub

    Private Sub ddlTransaction_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTransaction.SelectedIndexChanged
        If ddlTransaction.SelectedValue = "-1" Then
            ddlFormID.Items.Clear()
            Me.ddlFormID.Items.Insert(0, New ListItem("All", "-1"))
            chkUnIssueItem.Visible = False
            litUnIssueItem.Visible = False
        Else
            Dim rst As Result = _objDataDetail.GetTransHistoryStartUpData(ddlTransaction.SelectedItem.ToString())
            fillddlFormID(rst.ResultSet.Tables(2))
            If ddlTransaction.SelectedValue <> 35 Then
                chkUnIssueItem.Visible = False
                litUnIssueItem.Visible = False
            Else
                chkUnIssueItem.Visible = True
                litUnIssueItem.Visible = True
            End If

        End If
    End Sub

    'Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
    '    GridView1.PageIndex = e.NewPageIndex
    '    GridView1.DataSource = CType(ViewState("GVItemHistory"), DataTable)
    '    GridView1.DataBind()
    'End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(Session("GVItemHistory"), DataTable).DefaultView
            '   _myDv.Sort = "Date2"  ' seperate date2 is required to sort at original date format

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)

        'Select Case e.CommandName

        '    Case "First"
        '        ViewState("currentPageNumber") = 1
        '        ViewState("startRowIndex") = 0

        '    Case "Previous"
        '        ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
        '        ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

        '    Case "Next"
        '        ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
        '        ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

        '    Case "Last"
        '        ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
        '        ViewState("currentPageNumber") = lbltotalPages.Text

        'End Select

        'fillGridView1()
    End Sub

    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        '  Return (Math.Ceiling(totalrows / pageSize))
    End Function

    Private Sub setPages()
        'lbltotalPages.Text = ""
        'lblCurrentPage.Text = ""
        'Try
        '    lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
        '    lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

        '    If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
        '        Me.btnPrevious.Enabled = False
        '        Me.btnFirst.Enabled = False
        '        Me.btnNext.Enabled = False
        '        Me.btnLast.Enabled = False
        '    Else
        '        If ViewState("currentPageNumber") = 1 Then
        '            Me.btnPrevious.Enabled = False
        '            Me.btnFirst.Enabled = False

        '            If Integer.Parse(lbltotalPages.Text) > 0 Then
        '                Me.btnNext.Enabled = True
        '                Me.btnLast.Enabled = True
        '            Else
        '                Me.btnNext.Enabled = False
        '                Me.btnLast.Enabled = False
        '            End If
        '        Else
        '            btnPrevious.Enabled = True
        '            btnFirst.Enabled = True

        '        End If

        '        If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
        '            btnNext.Enabled = False
        '            btnLast.Enabled = False
        '        Else
        '            btnNext.Enabled = True
        '            btnLast.Enabled = True
        '        End If
        '    End If
        'Catch ex As Exception

        'End Try
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        GridViewExportUtil.Export("ItemTransactionHistoryReportAll.xls", Me.GridView1)
    End Sub

    Protected Sub ddlProperty_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim rstWarehouse As Result = CBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue))
        ddlWarehouse.DataSource = rstWarehouse.ResultSet.Tables(0)
        ddlWarehouse.DataTextField = "Warehouse_Name"
        ddlWarehouse.DataValueField = "Warehouse_ID"
        ddlWarehouse.DataBind()
        ddlWarehouse.Items.Insert(0, New ListItem(" All ", "-1"))

    End Sub

#End Region

    Protected Sub btnPDF_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Try
            'link button column is excluded from the list
            Dim colCount As Integer = GridView1.Columns.Count - 1

            'Create a table
            Dim table As New PdfPTable(colCount - 1)
            table.HorizontalAlignment = 0
            table.WidthPercentage = 100
            'create an array to store column widths
            Dim colWidths As Integer() = New Integer(GridView1.Columns.Count - 1) {}

            Dim cell As PdfPCell
            Dim cellText As String

            cell = New PdfPCell(New iTextSharp.text.Phrase("ITEM TRANSACTION HISTORY REPORT"))
            cell.Colspan = 7
            cell.Border = 0
            table.AddCell(cell)

            'create the header row
            For colIndex As Integer = 1 To colCount - 1
                'set the column width
                colWidths(colIndex) = CInt(GridView1.Columns(colIndex).ItemStyle.Width.Value)

                'fetch the header text
                cellText = Server.HtmlDecode(GridView1.HeaderRow.Cells(colIndex).Text)
                Dim phrase As New iTextSharp.text.Phrase(cellText)
                phrase.Font.Size = 7
                'create a new cell with header text
                cell = New PdfPCell(phrase)

                'set the background color for the header cell
                'cell.BackgroundColor = New iTextSharp.text.Color(System.Drawing.ColorTranslator.FromHtml("#00AEEE"))
                cell.BackgroundColor = New iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#00AEEE"))


                'add the cell to the table. we dont need to create a row and add cells to the row
                'since we set the column count of the table to 4, it will automatically create row for
                'every 4 cells


                table.AddCell(cell)
            Next

            'export rows from GridView to table
            For rowIndex As Integer = 0 To GridView1.Rows.Count - 1
                If GridView1.Rows(rowIndex).RowType = DataControlRowType.DataRow Then
                    For j As Integer = 1 To GridView1.Columns.Count - 2
                        'fetch the column value of the current row
                        cellText = Server.HtmlDecode(GridView1.Rows(rowIndex).Cells(j).Text)

                        'create a new cell with column value
                        Dim phrase As New iTextSharp.text.Phrase(cellText)
                        phrase.Font.Size = 7
                        cell = New PdfPCell(phrase)

                        'Set Color of Alternating row
                        If rowIndex Mod 2 <> 0 Then

                            cell.BackgroundColor = New iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#F6F6F6"))
                            'cell.BackgroundColor = new iTextSharp.text.Color(System.Drawing.ColorTranslator.FromHtml("#f1f5f6"));
                        Else
                        End If
                        'add the cell to the table


                        table.AddCell(cell)
                    Next
                End If
            Next

            'Create the PDF Document        

            Dim pdfDoc As New iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 5.0F, 5.0F, 5.0F, 0.0F)



            '  iTextSharp.text.Font font10 = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 10);
            ' iTextSharp.text.Font font = iTextSharp.text.FontFactory.GetFont("Times-Roman",12);
            '  pdfDoc.Add(font10);

            PdfWriter.GetInstance(pdfDoc, Response.OutputStream)

            'open the stream
            pdfDoc.Open()


            'add the table to the document
            pdfDoc.Add(table)

            'close the document stream
            pdfDoc.Close()

            Response.ContentType = "application/pdf"
            Response.AddHeader("content-disposition", "attachment;" & "filename=ItemTransactionHistoryReport.pdf")
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.Write(pdfDoc)
            Response.End()

        Catch ex As Exception
            lblerror.Text = "Data Not Found!"
        End Try


    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
        ' Verifies that the control is rendered 

    End Sub



End Class
