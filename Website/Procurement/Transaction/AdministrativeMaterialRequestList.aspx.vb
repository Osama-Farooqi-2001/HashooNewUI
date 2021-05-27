Imports Modules.Common
Imports Security.SecurityBOL
Imports Procurement.ProcurementBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.IO

Partial Class AdministrativeMaterialRequestList
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim AMRFormID As Integer = 102
    Dim AMRListID As Integer = 103
    Private AMRBO As AdministrativeMaterialRequestBusinessObject
    Private MPRBO As MaterialProcurementRequestBusinessObject
    Private Const pageSize As Integer = 20
    Dim DualRouting As Boolean = False
    Dim RoutingReason As Integer
    Dim EmailRole As String = String.Empty
    Dim EmailSentToName As String = String.Empty
    Dim SendTo As String
    Dim Routing As String = String.Empty

#End Region

#Region "Procedure"

    Public Sub LoadData()
        Dim rst As Result = AMRBO.GetAMRListStartUpData(User.Identity.Name)

        If rst.IsSuccessful Then

            Me.ddlPurpose.DataSource = rst.ResultSet.Tables(0)
            Me.ddlPurpose.DataValueField = "Purpose_ID"
            Me.ddlPurpose.DataTextField = "Purpose_Name"
            Me.ddlPurpose.DataBind()
            Me.ddlPurpose.Items.Insert(0, New ListItem("All", ""))

            Me.ddlOutsourceService.DataSource = rst.ResultSet.Tables(1)
            Me.ddlOutsourceService.DataValueField = "Outsource_Service_ID"
            Me.ddlOutsourceService.DataTextField = "Outsource_Service_Name"
            Me.ddlOutsourceService.DataBind()
            Me.ddlOutsourceService.Items.Insert(0, New ListItem("All", ""))

            Me.ddlTransactionStatus.DataSource = rst.ResultSet.Tables(2)
            Me.ddlTransactionStatus.DataValueField = "Status_ID"
            Me.ddlTransactionStatus.DataTextField = "Status_Name"
            Me.ddlTransactionStatus.DataBind()
            Me.ddlTransactionStatus.Items.Insert(0, New ListItem("All", ""))

            Me.ddlExpenditureType.DataSource = rst.ResultSet.Tables(3)
            Me.ddlExpenditureType.DataValueField = "Expenditure_Type_ID"
            Me.ddlExpenditureType.DataTextField = "Expenditure_Type_Name"
            Me.ddlExpenditureType.DataBind()
            Me.ddlExpenditureType.Items.Insert(0, New ListItem("All", ""))

            Me.ddlProperty.DataSource = rst.ResultSet.Tables(8)
            Me.ddlProperty.DataValueField = "Branch_ID"
            Me.ddlProperty.DataTextField = "Branch_Name"
            Me.ddlProperty.DataBind()
            Me.ddlProperty.Items.Insert(0, New ListItem("All", ""))

            Me.ddlRFDepartment.DataSource = rst.ResultSet.Tables(9)
            Me.ddlRFDepartment.DataValueField = "Department_ID"
            Me.ddlRFDepartment.DataTextField = "Name"
            Me.ddlRFDepartment.DataBind()
            Me.ddlRFDepartment.Items.Insert(0, New ListItem("All", ""))

            HttpContext.Current.Session("PreparedBy") = rst.ResultSet.Tables(4)
            HttpContext.Current.Session("Order_For") = rst.ResultSet.Tables(5)
            HttpContext.Current.Session("Budget") = rst.ResultSet.Tables(7)
            HttpContext.Current.Session("Supplier") = rst.ResultSet.Tables(10)

            Me.lblerror.Visible = False
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub

    Public Sub fillGVList()
        Dim ItemID As String
        Dim sDate, eDate, rDate As String

        If (Request.QueryString("Status") = "Completed") Then '' Request.QueryString("PreparedBy") = 1 And 
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("PO Generated").Selected = True
            ddlStatus.Enabled = False
            If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                'ddlPreparedBy.SelectedValue = User.Identity.Name
            End If

        ElseIf Request.QueryString("Status") = "NextLevelAction" Then
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
            ddlStatus.Enabled = False
            If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                'ddlPreparedBy.SelectedValue = User.Identity.Name
            End If
        End If

        If Me.txtFromDate.Text.Trim() <> String.Empty Then
            Try
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text))

            Catch ex As Exception
                Me.lblerror.Text = "Invalid From Date format!"
                Me.lblerror.Visible = True
                Return

            End Try
        End If
        If Me.txtToDate.Text.Trim() <> String.Empty Then
            Try
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtToDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid To Date format!"
                Me.lblerror.Visible = True
                Return
            End Try
        End If


        If Me.txtRequiredDate.Text.Trim() <> String.Empty Then
            Try
                rDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtRequiredDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid Required Date format!"
                Me.lblerror.Visible = True
                Return
            End Try
        End If

        If Me.txtItem.Text.Length > 0 Then
            ItemID = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
        End If

        ''Dim rst As Result = AMRBO.GetAMRList(ViewState("startRowIndex"), pageSize, Me.ddlStatus.SelectedItem.ToString, Me.txtAMRTransactionID.Text.Trim, Me.txtSentTo.Text.Trim, sDate, eDate, Me.ddlPurpose.SelectedValue, Me.ddlOutsourceService.SelectedValue, User.Identity.Name, ItemID, Me.ddlPOStatus.SelectedValue, Me.txtPOTransactionID.Text.Trim, Me.ddlDepartment.SelectedValue, Me.txtEmployee.Text, Me.txtSupplier.Text, Me.txtInvoiceNo.Text.Trim, Me.ddlTransactionStatus.SelectedValue, Me.ddlAMRTotalAmtExpression.SelectedValue, Me.txtAMRTotalAmount.Text.Trim, Me.ddlApproved.SelectedValue, rDate, IIf(ddlExpenditureType.SelectedIndex = 0, "0", ddlExpenditureType.SelectedValue), Me.txtPHFID.Text.Trim)
        Dim rst As Result = AMRBO.GetAMRList(ViewState("startRowIndex"),
                                             pageSize,
                                             Me.ddlStatus.SelectedItem.ToString,
                                             Me.txtAMRTransactionID.Text.Trim,
                                             Me.txtSentTo.Text.Trim,
                                             sDate,
                                             eDate,
                                             Me.ddlPurpose.SelectedValue,
                                             Me.ddlOutsourceService.SelectedValue,
                                             User.Identity.Name,
                                             txtItem.Text.Trim.ToString,
                                             Nothing,
                                             Me.txtPOTransactionID.Text.Trim,
                                             Me.ddlRFDepartment.SelectedValue,
                                             0,
                                             Me.txtSupplier.Text,
                                             Me.ddlTransactionStatus.SelectedValue,
                                             Me.ddlAMRTotalAmtExpression.SelectedValue,
                                             Me.txtAMRTotalAmount.Text.Trim,
                                             Me.ddlApproved.SelectedValue,
                                             rDate,
                                             IIf(ddlExpenditureType.SelectedIndex = 0, "0", ddlExpenditureType.SelectedValue),
                                             hdnPreparedBy.Value,
                                            "",
                                             0,
                                             ddlProperty.SelectedValue)

        If rst.IsSuccessful Then

            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                ViewState("TotalRows") = rst.ResultSet.Tables(0).Rows(0)("SNO")
            End If

            'rst.ResultSet.Tables(0).Rows.Clear()

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If
            setPages()

            Dim dt As DataTable = rst.ResultSet.Tables(0)
             
            If (Request.QueryString("Reason") = "7") Then

               
                Dim query = _
                    From data In dt.AsEnumerable() _
                    Where data.Field(Of Long?)("Reason_ID") = 7
                    Select data

                Dim view As DataView = query.AsDataView()

                Me.gvList.Visible = True
                Me.gvList.DataSource = view
                Me.gvList.DataBind()
            Else
                Me.gvList.Visible = True
                Me.gvList.DataSource = dt
                Me.gvList.DataBind()
            End If

            Me.lblerror.Visible = False
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If
    End Sub

    Function LoadSignatories(ByVal dt As DataTable) As DataTable
        Dim dt1 As DataTable = dt.Clone()

        For Each dr As DataRow In dt.Rows
            If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove1") And dr("Reason_ID").ToString = "3" And (IsDBNull(dr("Approved1_By_ID")) Or dr("Approved1_By_ID").ToString() = String.Empty) Then ''Financial Approval Rigths Check
                If CType(dr("Amount"), Decimal) >= CType(dr("Total_Price"), Decimal) Then ''dr("Amount") = Financial Limit | dr("Total_Price") = PR Amount
                    dt1.Rows.Add(dr.ItemArray)
                End If
            ElseIf UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove4") And dr("Reason_ID").ToString = "4" And (IsDBNull(dr("Approved4_By_ID")) Or dr("Approved4_By_ID").ToString() = String.Empty) Then ''Non-Budget Approval Rigths Check
                dt1.Rows.Add(dr.ItemArray)
            ElseIf UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove2") And dr("Reason_ID").ToString = "5" And (IsDBNull(dr("Approved2_By_ID")) Or dr("Approved2_By_ID").ToString() = String.Empty) Then ''Deviation 1 Approval Rigths Check
                dt1.Rows.Add(dr.ItemArray)
            ElseIf UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove3") And dr("Reason_ID").ToString = "6" And (IsDBNull(dr("Approved3_By_ID")) Or dr("Approved3_By_ID").ToString() = String.Empty) Then ''Deviation 2 Approval Rigths Check
                dt1.Rows.Add(dr.ItemArray)
            End If
        Next
        Return dt1
    End Function

#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Master.FindControl("MenuPlaceHolder").Visible = True
        MPRBO = New MaterialProcurementRequestBusinessObject
        AMRBO = New AdministrativeMaterialRequestBusinessObject

        If Not Page.IsPostBack Then

            If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                    Else
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If
            If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRListID, "CanView") = False Then
                Response.Redirect("../default.aspx", True)
            End If

            If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanPrepare") Then
                Me.btnCreate.Enabled = True
            Else
                Me.btnCreate.Enabled = False
            End If

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            Me.LoadData()
            Me.fillGVList()

        End If

    End Sub
    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("~/Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Add")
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

        Me.fillGVList()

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
        lblAppOrDisApp.Text = ""
        Me.fillGVList()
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

        If dt Is Nothing Then
            Dim _obj As New MaterialProcurementRequestBusinessObject
            dt = _obj.GetItemMasterData("ALL").Tables(0)
            HttpContext.Current.Session("ItemsByCategory") = dt
        End If

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Name LIKE '%" & prefixText & "%' OR Item_ID LIKE '%" & prefixText & "%'"
            dv.Sort = "Name ASC"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    'suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "    ---    " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
            Return suggestions.ToArray()
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
   <Script.Services.ScriptMethod()> _
    Public Shared Function GetOrderForList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("Order_For")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "EMP_Name like  '%" & prefixText & "%' "
            dv.Sort = "EMP_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("EMP_Name"), dvr.Item("EMP_Name"))) '+ "    ---    " + dvr.Item("EMP_Name")
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
  <Script.Services.ScriptMethod()> _
    Public Shared Function GetPreparedBy( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("PreparedBy")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "EMP_Name like  '%" & prefixText & "%' "
            dv.Sort = "EMP_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("EMP_Name"), dvr.Item("EMP_Name"))) '+ "    ---    " + dvr.Item("EMP_Name")
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
  <Script.Services.ScriptMethod()> _
    Public Shared Function GetBudget( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("Budget")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "BudgetHead_Name like  '%" & prefixText & "%' "
            dv.Sort = "BudgetHead_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("BudgetHead_Name"), dvr.Item("BudgetHead_Name")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
 <Script.Services.ScriptMethod()> _
    Public Shared Function GetSupplier( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("Supplier")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Supplier_Name LIKE  '%" & prefixText & "%' "
            dv.Sort = "Supplier_Name ASC"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Supplier_Name"), dvr.Item("Supplier_Name")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    'Function fillddlItemID() As DataTable
    ''     calling in datagrid
    '    If Session("ItemsByCategory") Is Nothing Then
    '        Dim _myTable As DataTable
    '        _myTable = CType(MPRBO.GetItemMasterData.ResultSet, DataSet).Tables(0)
    '        Session("ItemsByCategory") = _myTable
    '    End If
    '    Return Session("Items")
    'End Function

    Protected Sub gvList_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvList.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            If (e.Row.Cells(4).Text = "No") Then

                e.Row.Cells(4).ForeColor = System.Drawing.Color.Red

            End If
        End If
    End Sub

#End Region

End Class
