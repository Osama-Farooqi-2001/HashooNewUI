Imports System.Data
Imports Modules.Common
'Imports PMS.PMSBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class SetupExpenseType
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim _objData As ExpenseTypeBuisnessObject
    Private FormID As Integer = 191
#End Region

#Region "Procedure"

    Public Sub fillGV()
        Dim rst As Result = _objData.GetExpenseTypeData()

        If rst.IsSuccessful Then
            Me.GridView1.Visible = True
            Me.GridView1.DataSource = rst.ResultSet.Tables(0)
            Me.GridView1.DataBind()

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub ClearFields()
        Me.txtExpenseTypeID.Text = ""
        Me.txtExpenseTypeName.Text = ""
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = False
        Me.rfvExpenseTypeID.Enabled = False
        Me.revExpenseTypeID.Enabled = False
        Me.rfvExpenseTypeName.Enabled = False
        Me.txtDescription.Text = ""
        GridView1.SelectedIndex = -1
        Session("ExpenseCOADetailTable") = Nothing
        Session("ExpenseCOADetailTable") = CreateExpenseCOADetailTable()
        'LoadExpenseCOADetail(Session("ExpenseCOADetailTable"))
    End Sub

    Public Function fillddlDepartment() As DataTable
        Return CType(Session("Department"), DataTable)
    End Function

    'Public Sub LoadDetailStartupData()
    '    Dim rst As Result = _objData.GetDetailStartUpData()

    '    If rst.IsSuccessful Then
    '        Session("Department") = rst.ResultSet.Tables(0)
    '        Me.lblerror.Text = ""
    '    Else
    '        Me.lblerror.Visible = True
    '        Me.lblerror.Text = rst.Message
    '        Return
    '    End If
    'End Sub

    Public Function CreateExpenseCOADetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("Expense_Type_Detail_COA_ID")
        dt.Columns.Add("Department_ID")
        dt.Columns.Add("Department_Name")
        dt.Columns.Add("COA_ID")
        dt.Columns.Add("COA_Name")
        Return dt
    End Function

    'Public Sub LoadExpenseCOADetail(ByVal dtCOAs As DataTable)
    '    Me.gvCOADetail.Visible = True

    '    If dtCOAs.Rows.Count = 0 Then
    '        dtCOAs.Rows.Add(dtCOAs.NewRow()) '; // add empty row
    '        Me.gvCOADetail.DataSource = dtCOAs
    '        Me.gvCOADetail.DataBind()
    '        Me.gvCOADetail.Rows(0).Visible = False
    '        Me.gvCOADetail.Rows(0).Controls.Clear()
    '        Me.gvCOADetail.Rows(0).Cells.Clear()
    '    Else
    '        Me.gvCOADetail.DataSource = dtCOAs
    '        Me.gvCOADetail.DataBind()
    '    End If

    '    ViewState("COADetailID") = dtCOAs.Rows(dtCOAs.Rows.Count - 1)("Expense_Type_Detail_COA_ID")

    '    If ViewState("COADetailID").ToString() = "" Then
    '        ViewState("COADetailID") = 0
    '    End If
    'End Sub

#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        _objData = New ExpenseTypeBuisnessObject
        Me.rfvExpenseTypeID.Enabled = False
        Me.revExpenseTypeID.Enabled = False
        Me.rfvExpenseTypeName.Enabled = False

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
                ' LoadDetailStartupData()
                'Session("ExpenseCOADetailTable") = CreateExpenseCOADetailTable()
                ''LoadExpenseCOADetail(Session("ExpenseCOADetailTable"))
                Me.btnSave.Enabled = True
            End If
            ClearFields()
            fillGV()
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim rst As Result
        Try
            If Me.txtExpenseTypeID.Text = "" Then
                Me.rfvExpenseTypeName.Enabled = True

                Page.Validate("ExpenseType")
                If Page.IsValid = True Then
                    _objData.ExpenseTypeName = Me.txtExpenseTypeName.Text
                    _objData.Is_Active = IIf(Me.chkIsActive.Checked = True, 1, 0)
                    '_objData.COA_ID = Me.txtCOAID.Text
                    _objData.Description = Me.txtDescription.Text
                    rst = _objData.InsertExpenseType(Session("ExpenseCOADetailTable"))

                    If rst.IsSuccessful Then
                        Web.UI.ScriptManager.RegisterStartupScript(Me.Ajaxpanel14, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)
                        Me.lblerror.Text = ""
                        Me.ClearFields()
                        Me.fillGV()
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                    End If
                End If

            ElseIf Not Me.txtExpenseTypeID.Text = "" Then
                rfvExpenseTypeID.Enabled = True
                revExpenseTypeID.Enabled = True
                rfvExpenseTypeName.Enabled = True

                Page.Validate("ExpenseType")
                If Page.IsValid = True Then
                    _objData.ExpenseTypeID = Me.txtExpenseTypeID.Text
                    _objData.ExpenseTypeName = Me.txtExpenseTypeName.Text
                    _objData.Is_Active = IIf(Me.chkIsActive.Checked = True, 1, 0)
                    '_objData.COA_ID = Me.txtCOAID.Text
                    _objData.Description = Me.txtDescription.Text
                    rst = _objData.UpdateExpenseType(Session("ExpenseCOADetailTable"))

                    If rst.IsSuccessful Then
                        Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel1, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)
                        Me.lblerror.Text = ""
                        Me.ClearFields()
                        Me.fillGV()
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                    End If
                End If
            End If

        Catch ex As Exception
            Me.lblerror.Visible = True
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtExpenseTypeID.Text = row.Cells(1).Text
            Me.txtExpenseTypeName.Text = row.Cells(2).Text.Replace("&nbsp;", "")
            Me.txtDescription.Text = row.Cells(3).Text.Replace("&nbsp;", "")
            'Me.chkIsActive.Checked = row.Cells(4).Text
            Me.chkIsActive.Checked = IIf(row.Cells(4).Text = "Yes", True, False)

            'Dim rst As Result
            'rst = _objData.GetExpenseTypeCOADetail(Me.txtExpenseTypeID.Text)
            'If rst.IsSuccessful Then
            '    Session("ExpenseCOADetailTable") = rst.ResultSet.Tables(0)
            '    'LoadExpenseCOADetail(Session("ExpenseCOADetailTable"))
            'End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

    Function IsCOAValid(ByVal COAID As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("COACodes")
        Dim foundRows As DataRow() = dt.Select("COA_ID='" & COAID & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Public Sub txtCOA_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim hdnItemCode As HiddenField
        'hdnItemCode = CType(Me.gvCOADetail.FooterRow.FindControl("hdnCOACode"), HiddenField)
        'Dim COAID As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("| ") + 2).Trim
        Dim COAID As String = CType(sender, TextBox).Text.ToString
        If COAID <> "" Then
            If IsCOAValid(COAID) Then
                hdnItemCode.Value = COAID.Trim.ToUpper
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Chart of Account Code does not exist!"
                Exit Sub
            End If
        End If
    End Sub

    Public Sub txtCOAEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim hdnItemCode As HiddenField
        Dim t As TextBox = sender
        Dim grv As GridViewRow = t.NamingContainer
        'hdnItemCode = CType(Me.gvCOADetail.Rows(grv.RowIndex).FindControl("hdnCOACode"), HiddenField)
        'Dim COAID As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("| ") + 2).Trim
        Dim COAID As String = CType(sender, TextBox).Text.ToString
        If COAID <> "" Then
            If IsCOAValid(COAID) Then
                hdnItemCode.Value = COAID.Trim.ToUpper
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Chart of Account Code does not exist!"
                Exit Sub
            End If
        End If
    End Sub

    <WebMethod()> _
       <Script.Services.ScriptMethod()> _
    Public Shared Function GetCOAList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("COACodes")

        If dt Is Nothing Then
            Dim _obj As New ExpenseTypeBuisnessObject
            dt = _obj.GetCOA.ResultSet.Tables(0)
            HttpContext.Current.Session("COACodes") = dt
        End If

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            'dv.RowFilter = "Name like  '%" & prefixText & "%'"
            dv.RowFilter = "COA_Name like  '%" & prefixText & "%' OR COA_ID Like '%" & prefixText & "%'"

            'dv.RowFilter = "Item_ID '" & prefixText & "%'"
            dv.Sort = "COA_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("COA_Name") + " | " + dvr.Item("COA_ID"), dvr.Item("COA_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    'Protected Sub gvCOADetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    If e.CommandName.Equals("Add") Then

    '        Dim txtCOA As TextBox = DirectCast(Me.gvCOADetail.FooterRow.FindControl("txtCOA"), TextBox)
    '        Dim hdnCOA As HiddenField = DirectCast(Me.gvCOADetail.FooterRow.FindControl("hdnCOACode"), HiddenField)

    '        If IsCOAValid(hdnCOA.Value) = False Then
    '            Me.lblerror.Text = "The COA does not exist in the inventory!"
    '            Exit Sub
    '        End If
    '        Dim ddlDepartmentAdd As DropDownList = DirectCast(Me.gvCOADetail.FooterRow.FindControl("ddlDepartmentAdd"), DropDownList)
    '        Dim dt As DataTable = Session("ExpenseCOADetailTable")

    '        If Me.gvCOADetail.Rows(0).Visible = False Then
    '            dt.Rows.Clear()
    '        End If

    '        Dim dr As DataRow = dt.NewRow()

    '        dr("Expense_Type_Detail_COA_ID") = ViewState("COADetailID") + 1
    '        dr("COA_ID") = hdnCOA.Value
    '        dr("COA_Name") = txtCOA.Text.Trim
    '        dr("Department_Name") = ddlDepartmentAdd.SelectedItem.Text
    '        dr("Department_ID") = ddlDepartmentAdd.SelectedValue

    '        dt.Rows.Add(dr)
    '        dt.AcceptChanges()

    '        ViewState("COADetailID") = ViewState("COADetailID") + 1
    '        Session("ExpenseCOADetailTable") = dt

    '        Me.gvCOADetail.DataSource = dt
    '        Me.gvCOADetail.DataBind()
    '    End If
    'End Sub

    'Protected Sub gvCOADetail_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
    '    Dim dt As DataTable = Session("ExpenseCOADetailTable")
    '    Me.gvCOADetail.ShowFooter = False
    '    Me.gvCOADetail.EditIndex = e.NewEditIndex
    '    LoadExpenseCOADetail(dt)
    '    CType(gvCOADetail.Rows(e.NewEditIndex).FindControl("btnCOADel"), LinkButton).Visible = False
    'End Sub

    'Protected Sub gvCOADetail_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
    '    Dim txtCOAEdit As TextBox = DirectCast(Me.gvCOADetail.Rows(e.RowIndex).FindControl("txtCOAEdit"), TextBox)
    '    Dim hdnCOAEdit As HiddenField = DirectCast(Me.gvCOADetail.Rows(e.RowIndex).FindControl("hdnCOACode"), HiddenField)

    '    'If IsCOAValid(hdnCOAEdit.Value) = False Then
    '    '    Me.lblerror.Text = "The COA does not exist in the inventory!"
    '    '    Exit Sub
    '    'End If

    '    Dim ddlDepartmentEdit As DropDownList = DirectCast(Me.gvCOADetail.Rows(e.RowIndex).FindControl("ddlDepartmentEdit"), DropDownList)

    '    If Page.IsValid Then
    '        ViewState("Selected_COADetailID") = Me.gvCOADetail.DataKeys(e.RowIndex).Values(0).ToString()

    '        Dim dt As DataTable = Session("ExpenseCOADetailTable")
    '        Dim dr() As DataRow = dt.Select("Expense_Type_Detail_COA_ID=" + ViewState("Selected_COADetailID"))

    '        dr(0)("Expense_Type_Detail_COA_ID") = ViewState("Selected_COADetailID")
    '        dr(0)("COA_ID") = hdnCOAEdit.Value
    '        'dr(0)("COA_Name") = txtCOAEdit.Text.Substring(0, txtCOAEdit.Text.IndexOf(" |")).Trim
    '        dr(0)("COA_Name") = txtCOAEdit.Text.Trim
    '        dr(0)("Department_Name") = ddlDepartmentEdit.SelectedItem.Text
    '        dr(0)("Department_ID") = ddlDepartmentEdit.SelectedValue

    '        dt.AcceptChanges()
    '        Session("ExpenseCOADetailTable") = dt
    '        Me.gvCOADetail.ShowFooter = True
    '        Me.gvCOADetail.EditIndex = -1
    '        Me.gvCOADetail.DataSource = dt
    '        Me.gvCOADetail.DataBind()
    '    End If
    'End Sub

    'Protected Sub gvCOADetail_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvCOADetail.RowCancelingEdit
    '    Me.gvCOADetail.ShowFooter = True
    '    Me.gvCOADetail.EditIndex = -1
    '    Me.gvCOADetail.DataSource = Session("ExpenseCOADetailTable")
    '    Me.gvCOADetail.DataBind()
    'End Sub

    'Protected Sub gvCOADetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvCOADetail.RowDeleting
    '    Dim dt As DataTable = Session("ExpenseCOADetailTable")

    '    dt.Rows(e.RowIndex).Delete()
    '    dt.AcceptChanges()

    '    Session("ExpenseCOADetailTable") = dt
    '    Me.LoadExpenseCOADetail(dt)
    'End Sub
#End Region
End Class
