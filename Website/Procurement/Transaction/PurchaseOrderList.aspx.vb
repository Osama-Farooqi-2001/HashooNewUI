Imports Modules.Common
Imports Security.SecurityBOL
Imports Procurement.ProcurementBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.IO

Partial Class PurchaseOrderList
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim POFormID As Integer = 82
    Dim POListID As Integer = 83
    Dim SupplierID As Long
    Private POBO As PurchaseOrderBusinessObject
    Private Const pageSize As Integer = 20
#End Region

#Region "Procedures"

    Public Sub LoadData()
        Dim rst As Result = POBO.GetPOListStartUpData(User.Identity.Name)

        If rst.IsSuccessful Then

            Me.ddlTransactionStatus.DataSource = rst.ResultSet.Tables(1)
            Me.ddlTransactionStatus.DataValueField = "Status_ID"
            Me.ddlTransactionStatus.DataTextField = "Status_Name"
            Me.ddlTransactionStatus.DataBind()
            Me.ddlTransactionStatus.Items.Insert(0, New ListItem("All", ""))

            Me.ddlExpenditureType.DataSource = rst.ResultSet.Tables(2)
            Me.ddlExpenditureType.DataValueField = "Expenditure_Type_ID"
            Me.ddlExpenditureType.DataTextField = "Expenditure_Type_Name"
            Me.ddlExpenditureType.DataBind()
            Me.ddlExpenditureType.Items.Insert(0, New ListItem("All", ""))

            HttpContext.Current.Session("PreparedBy") = rst.ResultSet.Tables(3)

            Me.ddlProperty.DataSource = rst.ResultSet.Tables(4)
            Me.ddlProperty.DataValueField = "Branch_ID"
            Me.ddlProperty.DataTextField = "Branch_Name"
            Me.ddlProperty.DataBind()
            Me.ddlProperty.Items.Insert(0, New ListItem("All", ""))

            HttpContext.Current.Session("Supplier") = rst.ResultSet.Tables(5)

            Me.lblerror.Visible = False
            Me.dvError.Visible = False
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.dvError.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub

    Public Sub fillGVList()
        Dim ItemID As String
        Dim sDate, eDate, deliverydate As String

        If (Request.QueryString("Status") = "Completed") Then
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("Delivered").Selected = True
            ddlStatus.Enabled = False
            If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                txtPreparedBy.Text = User.Identity.Name
            End If

        ElseIf Request.QueryString("Status") = "NextLevelAction" Then
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
            ddlStatus.Enabled = False
            If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                txtPreparedBy.Text = User.Identity.Name
            End If

        ElseIf Request.QueryString("Status") = "Cancelled" Then
            ddlStatus.SelectedItem.Selected = False
            ddlStatus.Items.FindByText("Cancelled").Selected = True
            ddlStatus.Enabled = False
            If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                txtPreparedBy.Text = User.Identity.Name
            End If
        End If


        If Request.QueryString("Status") = "VendorPending" Then
            ddlStatus.Items.Clear()
            ddlStatus.Items.Add("VendorPending")
            If Session("Supplier_ID") <> String.Empty Or Session("Supplier_ID") <> Nothing Then
                SupplierID = Convert.ToInt64(Session("Supplier_ID"))
            End If
        End If

        If Request.QueryString("Status") = "VendorResolved" Then
            ddlStatus.Items.Clear()
            ddlStatus.Items.Add("VendorResolved")
            If Session("Supplier_ID") <> String.Empty Or Session("Supplier_ID") <> Nothing Then
                SupplierID = Convert.ToInt64(Session("Supplier_ID"))
            End If
        End If

        If Me.txtFromDate.Text.Trim() <> String.Empty Then
            Try
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid From Date format!"
                Me.dvError.Visible = True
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
                Me.dvError.Visible = True
                Return
            End Try
        End If
        Me.lblerror.Visible = True

        If Me.txtDeliveryDate.Text.Trim() <> String.Empty Then
            Try
                deliverydate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtDeliveryDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid Delivery Date format!"
                Me.dvError.Visible = True
                Me.lblerror.Visible = True
                Return
            End Try
        End If

        If Me.txtItem.Text.Length > 0 Then
            ItemID = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
        End If

        Dim rst As Result = POBO.GetPOList(
                                            ViewState("startRowIndex"),
                                            pageSize,
                                            Me.ddlStatus.SelectedItem.ToString,
                                            Me.txtPOTransactionID.Text.Trim,
                                            Me.txtMPRTransactionID.Text.Trim,
                                            Me.txtSentTo.Text.Trim,
                                            sDate,
                                            eDate,
                                            Me.ddlTransactionStatus.SelectedValue,
                                            Me.txtSupplier.Text.Trim,
                                            deliverydate,
                                            User.Identity.Name,
                                            txtItem.Text.Trim,
                                            Me.ddlPOTotalAmtExpression.SelectedValue,
                                            Me.txtPOTotalAmount.Text,
                                            txtPreparedBy.Text.Trim,
                                            ddlExpenditureType.SelectedValue,
                                            ddlProperty.SelectedValue
                                            )

        If rst.IsSuccessful Then
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Exit Sub
            End If
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            'ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0)
            ViewState("TotalRows") = rst.ResultSet.Tables(0).Rows(0)("SNO")
            ''rst.ResultSet.Tables(1).Rows.Clear()

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If
            setPages()

            If rst.ResultSet.Tables(0).Rows.Count > 1 Then
                ViewState("TotalAmount") = rst.ResultSet.Tables(0).Compute("Sum(Total_Amount)", "")
                ViewState("Paid_Amount") = rst.ResultSet.Tables(0).Compute("Sum(PaidAmount)", "")
                ViewState("Outstanding_Amount") = ViewState("TotalAmount") - ViewState("Paid_Amount")
            End If

            If Session("UserType") = "S" Then
                gvList.Columns(1).Visible = True
                gvList.Columns(9).Visible = True
            End If

            Me.gvList.Visible = True
            Me.gvList.DataSource = rst.ResultSet.Tables(0)
            Me.gvList.DataBind()

            Me.lblerror.Visible = False
            Me.dvError.Visible = False
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.dvError.Visible = True
            Me.lblerror.Text = rst.Message
        End If
    End Sub

    Private Sub CalculateTotalAmount(ByVal dt As DataTable)
        Dim ta, pa, osa As Double

        For index As Integer = 0 To dt.Rows.Count - 1
            ta = ta + dt.Rows(index)("Total_Amount")
            pa = pa + dt.Rows(index)("PaidAmount")
        Next
        osa = (ta - pa)

        ViewState("TotalAmount") = ta
        ViewState("Paid_Amount") = pa
        ViewState("Outstanding_Amount") = osa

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
            Dim _obj As New PurchaseOrderBusinessObject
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name"), dvr.Item("Item_ID")))
                    indx += 1
                End If
            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
    <Script.Services.ScriptMethod()> _
    Public Shared Function GetCRCList( _
        ByVal prefixText As String, _
        ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("CRC_No")

        'If dt Is Nothing Then
        '    Dim _obj As New PurchaseOrderBusinessObject
        '    dt = _obj.GetItemMasterData("ALL").Tables(0)
        '    HttpContext.Current.Session("ItemsByCategory") = dt
        'End If

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "CRC_No  like  '%" & prefixText & "%' "
            dv.Sort = "CRC_No Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("CRC_No"), dvr.Item("CRC_No")))
                    indx += 1
                End If
            Next
        End If
        Return suggestions.ToArray()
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
        POBO = New PurchaseOrderBusinessObject

        Master.FindControl("MenuPlaceHolder").Visible = True
        If Not Page.IsPostBack Then

            Session("UserName") = User.Identity.Name

            If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()

                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)

                        If rst.ResultSet.Tables(1).Rows(0)("UserType") = "S" Then
                            Session("UserType") = "S"
                            Session("Supplier_ID") = rst.ResultSet.Tables(1).Rows(0)("Supplier_ID").ToString()
                        Else
                            Session("UserType") = "E"
                            'ViewState("Supplier_User_ID") = rst.ResultSet.Tables(3).Rows(0)("User_ID").ToString()
                        End If

                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If

            If Session("UserType") = "S" Then
                dvPOSearchList.Visible = False
                btnCreate.Visible = False
                btnSearch.Visible = False

            End If


            If UtilityMethods.IsRightAllowed(Session("UserRights"), POListID, "CanView") = False Then
                Alert.Show("You aren't allowed to access the page!")
                Response.Redirect("../default.aspx", True)
            End If

            If UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanPrepare") Then

                Me.btnCreate.Enabled = True
                Me.btnCreate.Visible = True
            Else
                Me.btnCreate.Enabled = False
            End If

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            Me.LoadData()
            Me.fillGVList()

        End If

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0

        Me.fillGVList()

    End Sub

    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Session("UserType") = "E"
        Response.Redirect("PurchaseOrder.aspx?OperationMode=Add")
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

#End Region

End Class
