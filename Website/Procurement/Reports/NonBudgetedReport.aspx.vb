Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Collections.Generic
Imports System.Data
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports Procurement.ProcurementBOL
Imports System.IO
Partial Class Procurement_Reports_NonBudgetedReport
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private SOFormID As Integer = 272
    Private SOListID As Integer = 272
    Private ERBO As AdministrativeMaterialRequestBusinessObject
    Private pageSize As Integer = 30
#End Region

#Region "Procedure"

    Public Sub LoadStartupData()
        Dim rst As Result = ERBO.GetNonBudgetedReportStartUpData()

        If CBool(rst.IsSuccessful) Then
            Session("CRC_Code") = rst.ResultSet.Tables(0)
            Session("Item_ID") = rst.ResultSet.Tables(1)
            Me.lblError.Text = ""
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message.ToString()
            Return
        End If
    End Sub

    Public Property UserRights() As DataTable
        Get
            Return DirectCast(ViewState("UserRights"), DataTable)
        End Get
        Set(value As DataTable)
            ViewState("UserRights") = value
        End Set
    End Property
    'Private Sub LoadStartUpData()
    '    Dim rst As Result = ERBO.EmployeeReportStartUpData()
    '    HttpContext.Current.Session("CRC") = rst.ResultSet.Tables(0)
    'End Sub
    Private Sub fillGVList()
        Dim rst As Result = ERBO.GetNonBudgetedReport(
                                                        Convert.ToInt32(ViewState("startRowIndex").ToString()),
                                                        pageSize,
                                                        If(String.IsNullOrEmpty(txtPRID.Text) = True, "", txtPRID.Text),
                                                        txtItemID.Text,
                                                        txtCRCCode.Text
                                                      )
        If CBool(rst.IsSuccessful) Then
            If rst.ResultSet.Tables.Count = 0 Then
                Return
            End If
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0)
            rst.ResultSet.Tables(1).Rows.Clear()

            If Convert.ToInt32(ViewState("currentPageNumber")) = 0 Then
                ViewState("currentPageNumber") = 1
            End If
            setPages()

            Me.gvList.Visible = True
            Me.gvList.DataSource = rst.ResultSet.Tables(0)
            Me.gvList.DataBind()

            Me.LblError.Text = ""
        Else
            Me.LblError.Visible = True
            Me.LblError.Text = rst.Message.ToString()
        End If
    End Sub
    Private Function CalculateTotalPages(totalrows As Double) As Integer
        Return Convert.ToInt32(Math.Ceiling(totalrows / pageSize))
    End Function
    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState("TotalRows"))).ToString()
            lblCurrentPage.Text = (If(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString()))

            If Int32.Parse(lblCurrentPage.Text) = 0 Or Int32.Parse(lbltotalPages.Text) = 0 Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If Convert.ToInt32(ViewState("currentPageNumber")) = 1 Then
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

                If Convert.ToInt32(ViewState("currentPageNumber")) = Integer.Parse(lbltotalPages.Text) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If
            End If
        Catch ex As Exception
            LblError.Text = ex.ToString()
        End Try
    End Sub

#End Region

#Region "Events"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        pageSize = Convert.ToInt32(pageSize)
        ERBO = New AdministrativeMaterialRequestBusinessObject()
        If Not Page.IsPostBack Then

            If UserRights Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightByForm(User.Identity.Name, SOListID)
                If CBool(rst.IsSuccessful) Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        UserRights = rst.ResultSet.Tables(0)
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("~/default.aspx", True)
                    End If
                End If
            End If

            If UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") = False Then
                Response.Redirect("~/default.aspx", True)
            End If

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0
            Me.LoadStartupData()
            Me.fillGVList()
        End If
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        pageSize = Convert.ToInt32(pageSize)
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0
        Me.fillGVList()
    End Sub
    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Select Case e.CommandName

            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0

                Exit Select
            Case "Previous"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
                ViewState("startRowIndex") = Convert.ToInt32(ViewState("startRowIndex")) - pageSize

                Exit Select
            Case "Next"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
                ViewState("startRowIndex") = Convert.ToInt32(ViewState("startRowIndex")) + pageSize

                Exit Select
            Case "Last"
                ViewState("startRowIndex") = pageSize * (Int32.Parse(lbltotalPages.Text) - 1)
                ViewState("currentPageNumber") = lbltotalPages.Text
                Exit Select
        End Select

        Me.fillGVList()

    End Sub
    Protected Sub btnExcel_Click(ByVal sender As Object, ByVal e As ImageClickEventArgs)
        Dim dt As New DataTable()

        Dim rst As Result = ERBO.GetNonBudgetedReportExcel(txtPRID.Text, txtItemID.Text, txtCRCCode.Text)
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
            Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "Non_Budgeted_Report.xls"))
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
            Me.LblError.Text = ""
        Else
            Me.LblError.Visible = True
            Me.LblError.Text = rst.Message.ToString()
        End If

        '''''''''''''''''''''''''''''''''''''''''''''''''''''
        'If CBool(rst.IsSuccessful) Then
        '    If rst.ResultSet.Tables.Count = 0 Then
        '        Return
        '    End If

        '    dt = rst.ResultSet.Tables(0)
        '    If dt.Rows.Count = 0 AndAlso dt IsNot Nothing Then
        '        Return
        '    End If
        '    'if (gvList.Rows.Count == 0) return;
        '    Response.ClearContent()
        '    Response.Buffer = True
        '    Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "Non_Budgeted_Report.xls"))
        '    Response.ContentType = "application/ms-excel"
        '    Dim sw As New StringWriter()
        '    Dim htw As New HtmlTextWriter(sw)
        '    'Change the Header Row back to white color
        '    Dim tab As String = ""
        '    For Each dc As DataColumn In dt.Columns
        '        Response.Write(tab & dc.ColumnName)
        '        tab = vbTab
        '    Next
        '    Response.Write(vbLf)
        '    Dim i As Integer
        '    For Each dr As DataRow In dt.Rows
        '        tab = String.Empty
        '        For i = 0 To dt.Columns.Count - 1
        '            Response.Write(tab & dr(i).ToString())
        '            tab = vbTab
        '        Next
        '        Response.Write(vbLf)
        '    Next
        '    Response.Write(sw.ToString())

        '    Response.[End]()
        'Else
        '    Me.LblError.Visible = True
        '    Me.LblError.Text = rst.Message.ToString()
        'End If


        'gvList.HeaderRow.Style.Add("background-color", "#FFFFFF");
        '''/Applying stlye to gridview header cells
        'for (int i = 0; i < gvList.HeaderRow.Cells.Count; i++)
        '{
        '    gvList.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
        '    gvList.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
        '    gvList.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
        '}
        'int j = 1;
        '''/This loop is used to apply stlye to cells based on particular row
        'foreach (GridViewRow gvrow in gvList.Rows)
        '{
        '    gvrow.BackColor = System.Drawing.Color.White;
        '    if (j <= gvList.Rows.Count)
        '    {
        '        if (j % 2 != 0)
        '        {
        '            for (int k = 0; k < gvrow.Cells.Count; k++)
        '            {
        '                gvrow.Cells[k].Style.Add("background-color", "#FFFFFF");
        '                gvrow.Cells[k].Style.Add("border", "1px solid #999999");
        '            }
        '        }
        '    }
        '    j++;
        '}
        'gvList.RenderControl(htw);
        '        Response.Write(sw.ToString());
        '       // gvList.AllowPaging = false;
        '''/gvList.DataBind();
        '        Response.End();
    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
        ' Verifies that the control is rendered 

    End Sub

#End Region

#Region "WebMethods"
    <System.Web.Script.Services.ScriptMethod> _
    <System.Web.Services.WebMethod> _
    Public Shared Function GetCRCCodeList(prefixText As String, count As Integer) As String()

        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As New List(Of String)()
        dt = DirectCast(HttpContext.Current.Session("CRC_Code"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "CRC_Code like  '%" & prefixText & "%' "
            dv.Sort = "CRC_Code Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("CRC_Code").ToString(), dvr("CRC_Code").ToString()))
                    indx += 1

                End If
            Next
        End If
        Return suggestions.ToArray()
    End Function

    <System.Web.Script.Services.ScriptMethod> _
    <System.Web.Services.WebMethod> _
    Public Shared Function GetItemList(prefixText As String, count As Integer) As String()

        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As New List(Of String)()
        dt = DirectCast(HttpContext.Current.Session("Item_ID"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Name like  '%" & prefixText & "%' "
            dv.Sort = "Name Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString() & "|" & dvr("Name").ToString(), dvr("Item_ID").ToString()))
                    indx += 1

                End If
            Next
        End If
        Return suggestions.ToArray()
    End Function






#End Region

End Class
