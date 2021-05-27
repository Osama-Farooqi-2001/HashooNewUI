Imports Modules.Common
Imports Security.SecurityBOL
Imports Invoicing.InvoicingBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.IO
Imports SecurityCS.BAL

Partial Class SalesTaxInvoiceList
    Inherits System.Web.UI.Page

#Region "Sales Tax Invoice List"
#Region "Declaration"
    Dim SalesTaxInvoiceFormID As Integer = 116
    Dim SalesTaxInvoiceListID As Integer = 117
    Dim SupplierID As Long
    Private SalesTaxInvoiceBO As SalesTaxInvoiceBusinessObject
    Dim SMIBO As SetupMarkInvoicesBO
    Private pageSize As Integer = 20
    Private markInvoicePageSize As Integer = 20
#End Region

#Region "Web Services"
    <WebMethod()> _
<Script.Services.ScriptMethod()> _
    Public Shared Function GetItemList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("ItemsByCategory")

        If dt Is Nothing Then
            Dim _obj As New SalesTaxInvoiceBusinessObject
            dt = _obj.GetItemMasterData("ALL").Tables(0)
            HttpContext.Current.Session("ItemsByCategory") = dt
        End If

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
#End Region

#Region "Procedure"

    'Public Sub LoadData()

    '    Dim rst As Result = SalesTaxInvoiceBO.GetSalesTaxInvoiceListStartUpData()

    '    If rst.IsSuccessful Then

    '        Me.ddlTransactionStatus.DataSource = rst.ResultSet.Tables(0)
    '        Me.ddlTransactionStatus.DataValueField = "Status_ID"
    '        Me.ddlTransactionStatus.DataTextField = "Status_Name"
    '        Me.ddlTransactionStatus.DataBind()
    '        Me.ddlTransactionStatus.Items.Insert(0, New ListItem("All", ""))


    '        Me.lblerror.Text = ""
    '    Else
    '        Me.lblerror.Visible = True
    '        Me.lblerror.Text = rst.Message
    '        Return
    '    End If
    'End Sub

    Public Sub fillGVList()
        Dim ItemID As String
        Dim sDate, eDate As String

        If (Request.QueryString("Status") = "Completed") Then ''Request.QueryString("PreparedBy") = 1 And 
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("Paid").Selected = True
            ddlStatus.Enabled = False

        ElseIf Request.QueryString("Status") = "NextLevelAction" Then
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
            ddlStatus.Enabled = False
        End If

        If Session("UserType").ToString().Trim() = "S" And String.IsNullOrEmpty(Request.QueryString("Status")) Then
            ddlStatus.Items.Clear()
            ddlStatus.Items.Add("Vendor Next Pending")
            ddlStatus.Enabled = False
            If Session("Supplier_ID") <> String.Empty Or Session("Supplier_ID") <> Nothing Then
                SupplierID = Convert.ToInt64(Session("Supplier_ID"))
            End If
        End If
        If Request.QueryString("Status") = "VendorNextResolved" Then
            ddlStatus.Items.Clear()
            ddlStatus.Items.Add("Vendor Resolved")
            ddlStatus.Enabled = False
            If Session("Supplier_ID") <> String.Empty Or Session("Supplier_ID") <> Nothing Then
                SupplierID = Convert.ToInt64(Session("Supplier_ID"))
            End If
        End If

        If Me.txtFromDate.Text.Trim() <> String.Empty Then
            Try
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text))

            Catch ex As Exception
                Me.lblerror.Text = "Invalid From Date format!"
                Me.lblerror.Visible = True '' temp
                Return

            End Try
        End If
        If Me.txtToDate.Text.Trim() <> String.Empty Then
            Try
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtToDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid To Date format!"
                Me.lblerror.Visible = True '' tmep
                Return
            End Try
        End If

        If Me.txtItem.Text.Length > 0 Then
            ItemID = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
        End If
        Dim rst As Result = SalesTaxInvoiceBO.GetSalesTaxInvoiceList(ViewState("startRowIndex"),
                                                                     pageSize,
                                                                     Me.ddlStatus.SelectedItem.ToString,
                                                                     Me.txtSalesTaxInvoiceTransactionID.Text.Trim,
                                                                     Me.txtSourceRefID.Text.Trim,
                                                                     sDate,
                                                                     eDate,
                                                                     Me.txtCustomer.Text,
                                                                     ItemID,
                                                                     User.Identity.Name,
                                                                     Session("Supplier_ID"),
                                                                     SupplierID)

        If rst.IsSuccessful Then
            'If rst.ResultSet.Tables.Count = 0 Then
            '    Exit Sub
            'End If
            ' Dim _rowCount As Integer

            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            'If Me.ddlInvoiceTypeID.SelectedValue = "" Then
            '    rst.ResultSet.Tables(0).Merge(rst.ResultSet.Tables(1))

            '    _rowCount = CType(rst.ResultSet.Tables(2).Rows(0)(0), Integer) + CType(rst.ResultSet.Tables(3).Rows(0)(0), Integer)
            'Else
            '    _rowCount = rst.ResultSet.Tables(1).Rows(0)(0)
            'End If

            'rst.ResultSet.Tables(0).Merge(rst.ResultSet.Tables(1))

            '_rowCount = CType(rst.ResultSet.Tables(2).Rows(0)(0), Integer) + CType(rst.ResultSet.Tables(3).Rows(0)(0), Integer)

            'rst.ResultSet.Tables(0).DefaultView.Sort = "Transaction_ID DESC"

            'ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0) ' rst.ResultSet.Tables(0).Rows.Count()

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                ViewState("TotalRows") = rst.ResultSet.Tables(0).Rows(0)("SNO") 'Changes by Owais
            Else
                ViewState("TotalRows") = 0
            End If

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If

            setPages()

            Me.gvList.Visible = True
            Me.gvList.DataSource = rst.ResultSet.Tables(0)
            Me.gvList.DataBind()

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True '' temp
            Me.lblerror.Text = rst.Message
        End If
    End Sub

#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        pageSize = Convert.ToInt32(Me.txtPageSize.Text)
        SalesTaxInvoiceBO = New SalesTaxInvoiceBusinessObject
        SMIBO = New SetupMarkInvoicesBO
        If Not Page.IsPostBack Then
            'If (Session("UserName") Is Nothing Or Session("AuthToken") Is Nothing Or Request.Cookies("AuthToken") Is Nothing) Then
            '    Response.Redirect("/Default.aspx")
            'End If

            'If Not (Session("AuthToken").ToString().Equals(Request.Cookies("AuthToken").Value)) Then
            '    Response.Redirect("/Default.aspx")
            'End If

            Session("UserName") = User.Identity.Name
            If Session("InvoicingUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("InvoicingUserRights") = rst.ResultSet.Tables(0)
                        'Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                        If rst.ResultSet.Tables(1).Rows(0)("UserType") = "S" Then
                            Session("UserType") = "S"
                            Session("Supplier_ID") = rst.ResultSet.Tables(1).Rows(0)("Supplier_ID").ToString()
                        Else
                            Session("UserType") = rst.ResultSet.Tables(1).Rows(0)("UserType")
                            'ViewState("Supplier_User_ID") = rst.ResultSet.Tables(3).Rows(0)("User_ID").ToString()
                        End If
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If
            If Session("UserType") = "S" Then
                dvSearchList.Visible = False
                btnCreate.Visible = False
                btnSearch.Visible = False
                gvList.Columns(2).Visible = False
            End If

            'If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanApprove2") And Request.QueryString("Status") <> "Completed" And Request.QueryString("Status") <> "NextLevelAction" Then

            '    Me.Tabs.ActiveTabIndex = 1
            '    'Me.Tabs.ActiveTab = tabMarkInvoices
            '    Me.tabMarkInvoices.Visible = True
            '    ViewState("markInvoiceStartRowIndex") = 0
            '    ViewState("markInvoiceCurrentPageNumber") = 0
            '    Me.fillgvMarkInvoiceList()
            '    Me.btnMarkInvoiceSearch.Visible = True
            '    Me.btnMarkInvoices.Visible = True
            '    Me.btnMarkInvoiceSearch.Enabled = True
            'Else
            '    Me.Tabs.ActiveTabIndex = 0
            '    'Me.tabMarkInvoices.Visible = False
            '    Me.tabMarkInvoices.Visible = False
            '    Me.gvMarkInvoiceList.DataSource = Nothing
            '    Me.gvMarkInvoiceList.DataBind()
            '    Me.btnMarkInvoiceSearch.Visible = False
            '    Me.btnMarkInvoices.Visible = False
            '    Me.btnMarkInvoiceSearch.Enabled = False
            '    ViewState("startRowIndex") = 0
            '    ViewState("currentPageNumber") = 0
            '    Me.fillGVList()
            'End If

                Me.Tabs.ActiveTabIndex = 0
                'Me.tabMarkInvoices.Visible = False
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0
            Me.fillGVList()
            ''End If

            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceListID, "CanView") = False Then
                Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>")
            End If

            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanPrepare") Then
                Me.btnCreate.Enabled = True
            Else
                Me.btnCreate.Enabled = False
            End If

            'Dim rst1 As Result = SalesTaxInvoiceBO.GetValidSupplierID(User.Identity.Name)
            'If rst1.ResultSet.Tables(0).Rows.Count > 0 Then
            '    ViewState("Supplier_ID") = rst1.ResultSet.Tables(0).Rows(0)(0).ToString()
            'Else
            '    ViewState("Supplier_ID") = ""
            'End If

        End If
    End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)

        Select Case e.CommandName

            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0

            Case "Previous"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

            Case "Next"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

            Case "Last"
                ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select
        ''Changes by owais 24-01-2018
        Me.fillGVList()
        ''

    End Sub

    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return (Math.Ceiling(totalrows / pageSize))
    End Function

    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

            If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If ViewState("currentPageNumber") = 1 Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False

                    If Integer.Parse(lbltotalPages.Text) > 0 Then
                        Me.btnNext.Enabled = True
                        Me.btnLast.Enabled = True
                    Else
                        Me.btnNext.Enabled = False
                        Me.btnLast.Enabled = False
                    End If
                Else
                    btnPrevious.Enabled = True
                    btnFirst.Enabled = True

                End If

                If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0

        Me.fillGVList()

    End Sub

    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("SalesTaxInvoice.aspx?OperationMode=Add")
    End Sub

    Protected Sub btnExcel_Click(sender As Object, e As ImageClickEventArgs)
        Dim ItemID As String
        Dim sDate, eDate As String

        If Me.txtFromDate.Text.Trim() <> String.Empty Then
            Try
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text))

            Catch ex As Exception
                Me.lblerror.Text = "Invalid From Date format!"
                Me.lblerror.Visible = True '' temp
                Return

            End Try
        End If
        If Me.txtToDate.Text.Trim() <> String.Empty Then
            Try
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtToDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid To Date format!"
                Me.lblerror.Visible = True '' tmep
                Return
            End Try
        End If

        Dim dt As DataTable = New DataTable()

        If Me.txtItem.Text.Length > 0 Then
            ItemID = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
        End If
        Dim rst As Result = SalesTaxInvoiceBO.GetSalesTaxInvoiceListExcel(
                                                                     Me.ddlStatus.SelectedItem.ToString,
                                                                     Me.txtSalesTaxInvoiceTransactionID.Text.Trim,
                                                                     Me.txtSourceRefID.Text.Trim,
                                                                     sDate,
                                                                     eDate,
                                                                     Me.txtCustomer.Text,
                                                                     ItemID,
                                                                     User.Identity.Name,
                                                                     Session("Supplier_ID"),
                                                                     SupplierID)


        If CBool(rst.IsSuccessful) Then
            If rst.ResultSet.Tables.Count = 0 Then
                Return
            End If
            dt = rst.ResultSet.Tables(0)
            If dt.Rows.Count = 0 AndAlso dt IsNot Nothing Then
                Return
            End If
            ' if (gvList.Rows.Count == 0) return;

            Response.Clear()
            Response.ClearHeaders()
            Response.ClearContent()
            Response.Charset = Encoding.UTF8.WebName
            Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "Payment_Advice_Report.xls"))
            Response.AddHeader("Content-Type", "application/Excel")
            Response.ContentType = "application/vnd.xlsx"
            Using sw As New StringWriter()
                Using htw As New HtmlTextWriter(sw)
                    ' instantiate a datagrid
                    Dim dg As New DataGrid()
                    dg.DataSource = dt
                    dg.DataBind()
                    dg.RenderControl(htw)
                    Response.Write(sw.ToString())
                    dg.Dispose()
                    dt.Dispose()
                    Response.[End]()
                End Using
            End Using
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message.ToString()
        End If
        'If gvList.Rows.Count = 0 Then
        '    Return
        'End If
        'Response.ClearContent()
        'Response.Buffer = True
        'Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "SaleInvoiceList_Report.xls"))
        'Response.ContentType = "application/ms-excel"
        'Dim sw As New StringWriter()
        'Dim htw As New HtmlTextWriter(sw)
        ''Change the Header Row back to white color
        'gvList.HeaderRow.Style.Add("background-color", "#FFFFFF")
        ''Applying stlye to gridview header cells
        'For i As Integer = 0 To gvList.HeaderRow.Cells.Count - 1
        '    gvList.HeaderRow.Cells(i).Style.Add("background-color", "#7CB2D9")
        '    gvList.HeaderRow.Cells(i).Style.Add("color", "#FFFFFF")
        '    gvList.HeaderRow.Cells(i).Style.Add("border", "1px solid #619FCC")
        'Next
        'Dim j As Integer = 1
        ''This loop is used to apply stlye to cells based on particular row
        'For Each gvrow As GridViewRow In gvList.Rows
        '    gvrow.BackColor = System.Drawing.Color.White
        '    If j <= gvList.Rows.Count Then
        '        If j Mod 2 <> 0 Then
        '            For k As Integer = 0 To gvrow.Cells.Count - 1
        '                gvrow.Cells(k).Style.Add("background-color", "#FFFFFF")
        '                gvrow.Cells(k).Style.Add("border", "1px solid #999999")
        '            Next
        '        End If
        '    End If
        '    j += 1
        'Next
        'gvList.RenderControl(htw)
        'Response.Write(sw.ToString())
        'gvList.AllowPaging = False
        'gvList.DataBind()
        'Response.[End]()
    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(control As Control)
        ' Verifies that the control is rendered 

    End Sub
    Protected Sub lbtnInvoiceTransactionID_Command(sender As Object, e As CommandEventArgs)
        Dim commandArg = e.CommandArgument.ToString().Split("&")
        Session("RoutingInvTransactionID") = Convert.ToInt64((Regex.Match(commandArg(0), "\d+").Value))
        Session("sentToInvoiceRouting") = commandArg(1).Substring(7, commandArg(1).Length - 7)
        ScriptManager.RegisterClientScriptBlock(Me.Page, GetType(Page), "click", "window.open('SalesTaxInvoice.aspx?OperationMode=Edit' ,'_parent')", True)
    End Sub

#End Region
#End Region

#Region "Setup Mark Invoices"

#Region "Procedure"

    'Private Function MarkInvoiceCalculateTotalPages(ByVal totalrows As Double) As Integer
    '    Return (Math.Ceiling(totalrows / markInvoicePageSize))
    'End Function

    'Private Sub MarkInvoiceSetPages()
    '    lbltotalPages2.Text = ""
    '    lblCurrentPage2.Text = ""
    '    Try
    '        lbltotalPages2.Text = MarkInvoiceCalculateTotalPages(ViewState("markInvoiceTotalRows")).ToString()
    '        lblCurrentPage2.Text = IIf(ViewState("markInvoiceCurrentPageNumber") Is Nothing, "0", ViewState("markInvoiceCurrentPageNumber").ToString())
    '        If lblCurrentPage2.Text = 0 Or lbltotalPages2.Text = 0 Then
    '            Me.btnPrevious2.Enabled = False
    '            Me.btnFirst2.Enabled = False
    '            Me.btnNext2.Enabled = False
    '            Me.btnLast2.Enabled = False
    '        Else
    '            If ViewState("markInvoiceCurrentPageNumber") = 1 Then
    '                Me.btnPrevious2.Enabled = False
    '                Me.btnFirst2.Enabled = False

    '                If Integer.Parse(lbltotalPages2.Text) > 0 Then
    '                    Me.btnNext2.Enabled = True
    '                    Me.btnLast2.Enabled = True
    '                Else
    '                    Me.btnNext2.Enabled = False
    '                    Me.btnLast2.Enabled = False
    '                End If
    '            Else
    '                btnPrevious2.Enabled = True
    '                btnFirst2.Enabled = True

    '            End If

    '            If ViewState("markInvoiceCurrentPageNumber") = Integer.Parse(lbltotalPages2.Text) Then
    '                btnNext2.Enabled = False
    '                btnLast2.Enabled = False
    '            Else
    '                btnNext2.Enabled = True
    '                btnLast2.Enabled = True
    '            End If
    '        End If
    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub
    'Protected Sub MarkInvoiceChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)

    '    Select Case e.CommandName

    '        Case "First"
    '            ViewState("markInvoiceCurrentPageNumber") = 1
    '            ViewState("markInvoiceStartRowIndex") = 0

    '        Case "Previous"
    '            ViewState("markInvoiceCurrentPageNumber") = Int32.Parse(lblCurrentPage2.Text) - 1
    '            ViewState("markInvoiceStartRowIndex") = CType(ViewState("markInvoiceStartRowIndex"), Integer) - markInvoicePageSize

    '        Case "Next"
    '            ViewState("markInvoiceCurrentPageNumber") = Int32.Parse(lblCurrentPage2.Text) + 1
    '            ViewState("markInvoiceStartRowIndex") = CType(ViewState("markInvoiceStartRowIndex"), Integer) + markInvoicePageSize

    '        Case "Last"
    '            ViewState("markInvoiceStartRowIndex") = markInvoicePageSize * (lbltotalPages2.Text - 1)
    '            ViewState("markInvoiceCurrentPageNumber") = lbltotalPages2.Text
    '    End Select

    '    Me.fillgvMarkInvoiceList()

    'End Sub
    'Private Sub fillgvMarkInvoiceList()
    '    Dim sDate As String = Nothing
    '    Dim eDate As String = Nothing

    '    If Me.txtMarkInvoiceFromDate.Text.Trim() <> String.Empty Then
    '        Try

    '            sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(txtMarkInvoiceFromDate.Text).ToString()).ToString()
    '        Catch ex As Exception
    '            Me.lblerror.Text = "Invalid From Date format!"
    '            Me.lblerror.Visible = True

    '            Return
    '        End Try
    '    End If
    '    If Me.txtMarkInvoiceToDate.Text.Trim() <> String.Empty Then
    '        Try
    '            eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtMarkInvoiceToDate.Text).ToString()).ToString()
    '        Catch ex As Exception
    '            Me.lblerror.Text = "Invalid To Date format!"
    '            Me.lblerror.Visible = True
    '            Return
    '        End Try
    '    End If

    '    Dim rst As Result = SMIBO.GetInvoices(ViewState("markInvoiceStartRowIndex"), markInvoicePageSize, User.Identity.Name, If(sDate Is Nothing, Nothing, sDate), If(eDate Is Nothing, Nothing, eDate), txtInvoiceFrom.Text.Trim(), txtInvoiceTo.Text.Trim())
    '    If CBool(rst.IsSuccessful) Then
    '        If rst.ResultSet.Tables.Count = 0 Then
    '            Return
    '        End If

    '        ''Code written by Owais

    '        btnFirst2.Visible = True
    '        btnPrevious2.Visible = True
    '        btnNext2.Visible = True
    '        btnLast2.Visible = True
    '        lblCurrentPage2.Visible = True
    '        lbltotalPages2.Visible = True
    '        lblFirst.Visible = True
    '        lblNext.Visible = True

    '        rst.ResultSet.Tables(0).DefaultView.Sort = "Transaction_ID DESC"

    '        ViewState("markInvoiceTotalRows") = rst.ResultSet.Tables(1).Rows(0)(0) ' rst.ResultSet.Tables(0).Rows.Count()

    '        If ViewState("markInvoiceCurrentPageNumber") = 0 Then
    '            ViewState("markInvoiceCurrentPageNumber") = 1
    '        End If

    '        MarkInvoiceSetPages()

    '        Me.gvMarkInvoiceList.Visible = True
    '        Me.gvMarkInvoiceList.DataSource = rst.ResultSet.Tables(0)
    '        Me.gvMarkInvoiceList.DataBind()
    '        Me.lblerror.Text = ""
    '    Else
    '        Me.lblerror.Visible = True
    '        Me.lblerror.Text = rst.Message.ToString()
    '    End If
    'End Sub
    'Private Sub sendMail(Transaction_ID As String)
    '    Try
    '        Dim rst As Result = SMIBO.GetInvoicesDetail(Transaction_ID)
    '        Dim _emailDomain As String = AppUtility.GetEmailDomain
    '        Dim SupplierEmail As String = Nothing
    '        Dim EmailTo As String = Nothing
    '        Dim Subject As String = Nothing
    '        'Result rst = this.SalesTaxInvoiceBO.Get_Employee_Email[this.txtSendTo.Text.Trim];
    '        Dim rst1 As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(rst.ResultSet.Tables(0).Rows(0)("Sent_To").ToString())
    '        'Result rstPRID_InitiatorEmail = this.SalesTaxInvoiceBO.GetPRIDByPOID(ViewState("POID"));
    '        Dim rstPRID_InitiatorEmail As Result = Me.SalesTaxInvoiceBO.GetPRIDByPOID(rst.ResultSet.Tables(0).Rows(0)("POID").ToString(), "")
    '        If rst1.ResultSet.Tables(0).Rows.Count > 0 Then
    '            EmailTo = rst1.ResultSet.Tables(0).Rows(0)("Email").ToString()
    '            Me.lblerror.Text = ""
    '        Else
    '            Me.lblerror.Text = "Employee email address is not defined in profile!"
    '            Return
    '        End If

    '        'Result rst2 = this.SalesTaxInvoiceBO.Get_Supplier_Email(this.ddlCustomer.SelectedValue);
    '        Dim rst2 As Result = Me.SalesTaxInvoiceBO.Get_Supplier_Email(Convert.ToInt16(rst.ResultSet.Tables(0).Rows(0)("Supplier_ID")))
    '        If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
    '            Dim PreparedEmail As String = ""
    '            'Result rst3 = this.SalesTaxInvoiceBO.Get_Employee_Email(this.ddlApproved1By.SelectedValue);
    '            Dim rst3 As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(rst.ResultSet.Tables(0).Rows(0)("Approved1ByID").ToString())
    '            If rst3.ResultSet.Tables(0).Rows.Count > 0 Then
    '                PreparedEmail = rst3.ResultSet.Tables(0).Rows(0)("Email").ToString()
    '                Me.lblerror.Text = ""
    '            Else
    '                Me.lblerror.Text = "Employee email address is not defined in profile!"
    '                Return
    '            End If

    '            Subject = Convert.ToString("UBL Procure-To-Pay ") & Transaction_ID
    '            Dim MailBody As String() = New String(15) {}
    '            MailBody(0) = "Respected User,"
    '            MailBody(1) = "Payment against your PR has been processed successfully. Details are as follows: "
    '            MailBody(2) = "Payment Advice No.: "
    '            MailBody(3) = Transaction_ID
    '            MailBody(4) = "PO No.: "
    '            MailBody(5) = rst.ResultSet.Tables(0).Rows(0)("POID").ToString()
    '            MailBody(6) = "PR No.: "
    '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
    '            MailBody(8) = "Item: "
    '            MailBody(9) = rst.ResultSet.Tables(0).Rows(0)("Item_Name").ToString()
    '            MailBody(10) = "Total Price (PKR): "
    '            MailBody(11) = rst.ResultSet.Tables(0).Rows(0)("Total_Sale_Amount").ToString()
    '            MailBody(12) = "Supplier: "
    '            MailBody(13) = rst.ResultSet.Tables(0).Rows(0)("Supplier_Name").ToString()
    '            MailBody(14) = "Please click following link to view details of Payment Advice: " + "<br>" + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "<br>"
    '            Dim EmailFormating As New EmailFormating()
    '            EmailFormating.SendEmail(PreparedEmail, Subject, MailBody, 4, rstPRID_InitiatorEmail.ResultSet.Tables(2).Rows(0)(0).ToString())
    '            SalesTaxInvoiceBO.InsertEmailLogs(Convert.ToInt16(rst.ResultSet.Tables(0).Rows(0)("Form_ID")), Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), EmailTo, "E"c, "E"c)

    '            SupplierEmail = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
    '            Subject = Convert.ToString("UBL Procure-To-Pay ") & Transaction_ID
    '            MailBody(0) = "Respected Supplier,"
    '            MailBody(1) = "Payment Advice on UBL P2P Portal has been paid. Details are as follows:"
    '            MailBody(2) = "Payment Advice No.: "
    '            MailBody(3) = Transaction_ID
    '            MailBody(4) = "PO No.: "
    '            MailBody(5) = rst.ResultSet.Tables(0).Rows(0)("POID").ToString()
    '            MailBody(6) = "PR No.: "
    '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
    '            MailBody(8) = "Item: "
    '            MailBody(9) = rst.ResultSet.Tables(0).Rows(0)("Item_Name").ToString()
    '            MailBody(10) = "Total Price (PKR): "
    '            MailBody(11) = rst.ResultSet.Tables(0).Rows(0)("Total_Sale_Amount").ToString()
    '            MailBody(12) = "Supplier: "
    '            MailBody(13) = rst.ResultSet.Tables(0).Rows(0)("Supplier_Name").ToString()
    '            MailBody(14) = ""
    '            EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4)
    '            SalesTaxInvoiceBO.InsertEmailLogs(Convert.ToInt16(rst.ResultSet.Tables(0).Rows(0)("Form_ID")), Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), "E"c, "S"c)
    '        End If
    '    Catch ex As Exception
    '        Me.lblerror.Text = "SMTP problem , email is not sent!"
    '    End Try
    'End Sub

    'Private Sub ClearFields()
    '    txtInvoiceFrom.Text = String.Empty
    '    txtInvoiceTo.Text = String.Empty
    '    txtMarkInvoiceFromDate.Text = String.Empty
    '    txtMarkInvoiceToDate.Text = String.Empty
    '    ViewState("markInvoiceStartRowIndex") = 0
    '    ViewState("markInvoiceCurrentPageNumber") = 0
    '    Me.lblSaveMsg.Text = ""
    '    Me.lblerror.Text = ""
    '    gvMarkInvoiceList.DataSource = Nothing
    '    gvMarkInvoiceList.DataBind()

    '    fillgvMarkInvoiceList()
    'End Sub
#End Region

#Region "Events"
    'Protected Sub btnMarkInvoiceSearch_Click(sender As Object, e As EventArgs)
    '    ViewState("markInvoiceStartRowIndex") = 0
    '    ViewState("markInvoiceCurrentPageNumber") = 0
    '    Me.lblSaveMsg.Text = String.Empty
    '    Me.lblerror.Text = String.Empty
    '    Me.fillgvMarkInvoiceList()
    'End Sub
    'Protected Sub btnMarkInvoices_Click(sender As Object, e As EventArgs)
    '    Me.lblerror.Visible = True
    '    Me.lblerror.Text = String.Empty
    '    Me.lblSaveMsg.Text = String.Empty
    '    If gvMarkInvoiceList.Rows.Count > 0 Then
    '        Dim rst1 As New Result()
    '        Dim rst2 As New Result()

    '        Dim a = From msgRow In gvMarkInvoiceList.Rows
    '                Where DirectCast(msgRow.FindControl("CheckBox1"), CheckBox).Checked
    '        If a.Count > 0 Then
    '            For Each row As GridViewRow In a
    '                Dim STInvoiceID As LinkButton = DirectCast(row.FindControl("lbtnInvoiceTransactionID3"), LinkButton)
    '                Dim txtVendorInvoiceNo As TextBox = DirectCast(row.FindControl("txtVendorInvoiceNo"), TextBox)
    '                Dim rfvVendorInvoiceNo As RequiredFieldValidator = DirectCast(row.FindControl("rfvVendorInvoiceNo"), RequiredFieldValidator)
    '                rfvVendorInvoiceNo.Enabled = True
    '                Page.Validate()
    '                If Page.IsValid Then
    '                    rst1 = SMIBO.MarkPaidToMultipleInvoices(STInvoiceID.Text.Trim(), txtVendorInvoiceNo.Text.Trim, User.Identity.Name)
    '                    rst2 = SMIBO.InsertRecord(User.Identity.Name, gvMarkInvoiceList.DataKeys(row.RowIndex)("Sales_Tax_Invoice_ID").ToString(), 116, ActivityTypes.UPDATED, gvMarkInvoiceList.DataKeys(row.RowIndex)("Sent_To_ID").ToString(), "Your routing has been changed.")
    '                    Me.sendMail(gvMarkInvoiceList.DataKeys(row.RowIndex)("Transaction_ID").ToString())
    '                Else

    '                    Alert.Show("Vendor Invoice No is required!")
    '                    'rfvVendorInvoiceNo.IsValid = True
    '                    Exit Sub
    '                End If
    '                'rst1 = SMIBO.MarkPaidToMultipleInvoices(STInvoiceID.Text.Trim(), User.Identity.Name)
    '                'Me.sendMail(gvMarkInvoiceList.DataKeys(row.RowIndex)("Sales_Tax_Invoice_ID").ToString())

    '            Next
    '            If CBool(rst1.IsSuccessful) Then
    '                Me.lblSaveMsg.Text = "The selected Payment Advice(s) have been marked paid."
    '                ViewState("markInvoiceStartRowIndex") = 0
    '                ViewState("markInvoiceCurrentPageNumber") = 0
    '                Me.fillgvMarkInvoiceList()
    '            Else
    '                Me.lblerror.Text = rst1.Message.ToString()
    '            End If
    '        Else
    '            lblerror.Text = "Please select the Payment Advice(s)."
    '        End If

    '    End If
    'End Sub
    'Protected Sub btnReset_Click(sender As Object, e As EventArgs)
    '    ClearFields()
    'End Sub
#End Region
#End Region

End Class
