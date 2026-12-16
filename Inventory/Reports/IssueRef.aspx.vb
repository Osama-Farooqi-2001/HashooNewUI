Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL

Partial Class WebInventory_IssueRef
    Inherits System.Web.UI.Page


#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Shared _IssueRef As String
    Dim FormID As Integer = 175
#End Region

#Region " Procedure "

    'Private Sub fillDDLIssueRef()
    '    Dim _dsTemp As DataSet
    '    Dim _tempRow As DataRow
    '    Dim _sRec As Integer
    '    Try
    '        If ddlIssueRef.SelectedValue = "-- More --" Then
    '            ' calling from selectedindex changed for more records
    '            _sRec = ViewState("IssRecCount") '+ 1
    '            ''_cls = New clsSetup
    '            _dsTemp = _cls.QueryPartial( "select i.Transaction_ID, (i.Transaction_ID+'-'+d.Description) Document_Name, convert(varchar,i.Issue_Date,103) 'Issue Date',i.Issue_Type,Cast(i.Issue_ID as CHAR) 'Issue ID' from issue_master i,setup_form_master d where i.Document_ID = d.Form_ID order by Transaction_ID desc", _sRec, 100, "Issue_Master")

    '            ViewState("IssRecCount") = CType(ViewState("IssRecCount"), Integer) + _dsTemp.Tables(0).Rows.Count
    '            _myDs = _dsTemp

    '            'CType(ViewState("DSRec"), DataSet).Tables(0).Merge(_dsTemp.Tables(0))
    '            '_myDs = CType(ViewState("DSRec"), DataSet)
    '        Else
    '            _myDs = CType(Application("DSIssueMaster"), DataSet).Copy
    '            ViewState("IssRecCount") = _myDs.Tables(0).Rows.Count
    '        End If

    '        ViewState("IssDSRec") = _myDs
    '        _tempRow = _myDs.Tables(0).NewRow
    '        _tempRow(0) = "-- More --"
    '        _tempRow(1) = "-- More --"
    '        _myDs.Tables(0).Rows.Add(_tempRow)

    '        _myDs = CreateDataSetRow(_myDs, "", "-- Select --")
    '        ddlIssueRef.DataSource = _myDs
    '        ddlIssueRef.DataMember = _myDs.Tables(0).TableName
    '        ddlIssueRef.DataTextField = "Document_Name"
    '        ddlIssueRef.DataValueField = "transaction_id"
    '        'ddlIssueRef.SelectedIndex = 0
    '        ddlIssueRef.DataBind()

    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    End Try
    'End Sub

    'Private Sub fillDGIssue()
    '    Dim _Form() As String
    '    Dim _dsTemp As DataSet
    '    Try
    '        dgIssue.Visible = True
    '        '_myDs = _cls.Query("select r.Transaction_ID 'Transaction ID',convert(varchar,r.Issue_Date,103) 'Issue Date' ,d.Description 'Document',r.Issue_Type 'Issue Type',Convert(r.Issue_ID,CHAR) 'Issue ID',s.Name 'Service',p.Name 'Purpose' from Issue_master r,setup_form_Master d,setup_service_master s,setup_purpose_master p Where r.Document_ID=d.Form_ID and r.Service_ID=s.Service_ID and r.Purpose_ID=p.Purpose_ID order by Issue_Date desc")

    '        _myDs = CType(Application("DSIssueMaster"), DataSet).Copy
    '        _myDs.Tables(0).Columns("Document_Name").ColumnName = "Transaction"
    '        _myDs.Tables(0).Columns("External_Ref_No1").ColumnName = "MRR Ref."

    '        For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
    '            _Form = CType(_myDs.Tables(0).Rows(i)("Transaction"), String).Split("-")
    '            _myDs.Tables(0).Rows(i)("Transaction") = _Form(1)

    '            Select Case _myDs.Tables(0).Rows(i)("Issue_Type")
    '                Case "C"
    '                    '_dsIssue = _cls.Query( "select CustomerName from formautomation.dbo.customerprofile where CustomerID=" & _id)
    '                    _myDs.Tables(0).Rows(i)("Issue_Type") = "Customer"
    '                    _dsTemp = CType(Application("DSCustomer"), DataSet)

    '                Case "S"
    '                    '_dsIssue = _cls.Query("select Supplier_Name from setup_supplier_master where Supplier_ID=" & _id)
    '                    _myDs.Tables(0).Rows(i)("Issue_Type") = "Supplier"
    '                    _dsTemp = CType(Application("DSSupplier"), DataSet)

    '                Case "D"
    '                    '_dsIssue = _cls.Query("select Name from setup_department_master where Department_ID=" & _id)
    '                    _myDs.Tables(0).Rows(i)("Issue_Type") = "Department"
    '                    _dsTemp = CType(Application("DSDepartment"), DataSet)

    '                Case "W"
    '                    '_dsIssue = _cls.Query("select Name from setup_department_master where Department_ID=" & _id)
    '                    _myDs.Tables(0).Rows(i)("Issue_Type") = "Warehouse"
    '                    _dsTemp = CType(Application("DSWarehouse"), DataSet)

    '            End Select

    '            For c As Integer = 0 To _dsTemp.Tables(0).Rows.Count - 1
    '                If IIf(_dsTemp.Tables(0).Rows(c).IsNull("ID"), 0, _dsTemp.Tables(0).Rows(c)("ID")) = _myDs.Tables(0).Rows(i)("Issue ID") Then
    '                    _myDs.Tables(0).Rows(i)("Issue ID") = _dsTemp.Tables(0).Rows(c)(1) ' ID to Name
    '                    Exit For
    '                End If
    '            Next
    '        Next

    '        ViewState("DGIssueMaster") = _myDs
    '        dgIssue.DataSource = _myDs
    '        dgIssue.DataMember = _myDs.Tables(0).TableName
    '        dgIssue.DataBind()

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    'Private Function CreateDataSetRow(ByVal _dataSet As DataSet, ByVal _dataValue As String, ByVal _dataText As String) As DataSet
    '    'Dim temprow As DataRow
    '    'Try
    '    '    'reate a new DataRow with the same schema as the DataTable
    '    '    temprow = _dataSet.Tables(0).NewRow
    '    '    'set the column values
    '    '    temprow(0) = IIf(_dataValue = "", DBNull.Value, _dataValue)
    '    '    temprow(1) = _dataText
    '    '    'Add the DataRow to the DataTable
    '    '    _dataSet.Tables(0).Rows.InsertAt(temprow, 0)

    '    '    Return _dataSet

    '    'Catch ex As Exception
    '    '    lblerror.Text = ex.ToString
    '    'End Try

    'End Function

#End Region

#Region " Event "
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        _cls = New clsSetup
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

        End If
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Page.Validate()

        If Page.IsValid Then
            'ViewState("Click") = IIf(ViewState("Click") = "", "0", ViewState("Click") + 1)
            ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('deliveryNote.aspx?IssueType=" & ViewState("IssueType") & "&IssueID=" & ViewState("IssueID") & "&IssueDate=" & ViewState("IssueDate") & "&IssueRefNo=" & _IssueRef & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If txtIssueRef.Text.Trim.Length > 0 Then
            AddListItem(txtIssueRef.Text.Trim)
        End If
    End Sub

    Private Sub AddListItem(ByVal _IssueID As String)
        Dim _myTable As DataTable = Nothing
        rfvSelectedIssueRef.Enabled = False
        Try
            If _IssueID <> "" Then
                For i As Integer = 0 To lstIssueRef.Items.Count - 1
                    If _IssueID = lstIssueRef.Items(i).Value Then
                        'error
                        Me.lblError.Text = "Error: Issue Ref. " & _IssueID & " is already selected!"
                        Exit Sub
                    Else
                        Me.lblError.Text = ""
                    End If
                Next

                If txtIssueRef.Text.Trim.Length > 0 Then
                    _myTable = _cls.QueryTable("select transaction_id, convert(varchar,i.Issue_Date,103) 'Issue Date',Issue_Type,Cast(Issue_ID as VARCHAR) 'Issue ID' from issue_master i where Transaction_ID='" & _IssueID & "'")
                End If

                If _myTable.Rows.Count = 0 Then
                    'error
                    Me.lblError.Text = "Error: No record found!"
                    Exit Sub
                Else
                    Me.lblError.Text = ""
                End If

                For i As Integer = 0 To _myTable.Rows.Count - 1
                    If IIf(_myTable.Rows(i).IsNull("Transaction_ID"), "", _myTable.Rows(i)("Transaction_ID")) = _IssueID Then
                        If lstIssueRef.Items.Count = 0 Then
                            ViewState("IssueType") = _myTable.Rows(i)("Issue_Type")
                            ViewState("IssueID") = Replace(_myTable.Rows(i)("Issue ID"), "  ", "")
                            ViewState("IssueDate") = _myTable.Rows(i)("Issue Date")
                            lstIssueRef.Items.Add(_IssueID)
                            Session("IssueRef") = "'" & _IssueID & "'"
                            _IssueRef = _IssueID
                            Me.lblError.Text = ""
                            Exit For
                        Else
                            If _myTable.Rows(i)("Issue_Type") = ViewState("IssueType") And _myTable.Rows(i)("Issue ID") = ViewState("IssueID") Then
                                lstIssueRef.Items.Add(_IssueID)
                                Session("IssueRef") = Session("IssueRef") & ",'" & _IssueID & "'"
                                _IssueRef = _IssueRef & "," & _IssueID
                                Me.lblError.Text = ""
                                Exit For
                            Else
                                'error
                                'ClientScript.RegisterStartupScript(Me.GetType, "alert2", "alert('Error: Customer ID (issue id) does not match with the already selected one!')", True)
                                'Response.Write("<Script Language=JavaScript>alert('Error: Customer ID (issue id) does not match with the already selected one!')</Script>")
                                Me.lblError.Text = "Error: Customer ID (issue id) does not match with the already selected one!"
                                Exit Sub
                            End If
                        End If
                    End If
                Next
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        lstIssueRef.Items.Clear()
        txtIssueRef.Text = ""
        _IssueRef = ""
        ViewState("IssueType") = ""
        ViewState("IssueID") = ""
        ViewState("IssueDate") = ""
    End Sub

#End Region

End Class
