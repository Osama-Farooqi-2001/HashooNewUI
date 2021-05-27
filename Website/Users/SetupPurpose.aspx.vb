Imports System.Data
Imports Modules.Common
Imports Security.SecurityDAL
Imports Security.SecurityBOL

Partial Class WebInventory_SetupPurpose
    Inherits System.Web.UI.Page


#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Dim FormID As Integer = 66
#End Region

#Region " Procedure "

    Private Sub fillDGPurpose()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select purpose_id 'ID',Name from setup_Purpose_master order by 2")
            Session("SetupPurposeMaster") = _myTable

            GridView1.DataSource = _myTable
            GridView1.DataMember = _myTable.TableName
            GridView1.DataBind()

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

    Private Sub txtClear()
        txtPurposeID.ReadOnly = False
        txtPurposeID.Text = ""
        txtPurposeName.Text = ""
        lblError.Text = ""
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
        _cls = New clsSetup
        rfvPurposeName.Enabled = False
        rfvPurposeID.Enabled = False
        revPurposeID.Enabled = False
        Try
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
                fillDGPurpose()
                ' setDSApplication()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvPurposeName.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                ''_cls = New clsSetup
                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into setup_purpose_master (name) Values ('" & txtPurposeName.Text & "')")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update setup_purpose_master set name='" & txtPurposeName.Text & "' where Purpose_ID='" & txtPurposeID.Text & "'")
                End If

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblError.Text = _ReturnValue(1)
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))
                    'Response.Write("<Script Language=JavaScript>alert('" & _ReturnValue(1) & "')</Script>")
                    txtClear()
                    ViewState("RecFound") = ""
                    fillDGPurpose()
                    '  setDSApplication()
                End If
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    'Private Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    'End Sub

    Private Sub filldata()
        Dim _myTable As DataTable
        Try
            revPurposeID.Enabled = True
            rfvPurposeID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then
                '                ''_cls = New clsSetup
                '               _myDs = _cls.Query("select name from setup_purpose_master where Purpose_id='" & txtPurposeID.Text & "'")
                _myTable = CType(Session("SetupPurposeMaster"), DataTable)

                For i As Integer = 0 To _myTable.Rows.Count - 1
                    If _myTable.Rows(i)("ID") = txtPurposeID.Text Then
                        txtPurposeName.Text = _myTable.Rows(i)("Name")
                        ViewState("RecFound") = "1"
                        txtPurposeID.ReadOnly = True
                        Exit Sub
                    End If
                Next

                'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('The record does not exist!')", True)
                Alert.Show("The record does not exist!")
                'Response.Write("<Script Language=JavaScript>alert('The record does not exist.')</Script>")
                txtClear()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally
        End Try
    End Sub

    'Private Sub dgPurpose_SortCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridSortCommandEventArgs) Handles dgPurpose.SortCommand
    '    Try
    '        If Session("SetupPurposeMaster") Is Nothing Then
    '            ''_cls = New clsSetup
    '            _myDs = _cls.Query("select Purpose_id 'ID', Name from setup_purpose_master order by 2")
    '            Session("SetupPurposeMaster") = _myDs
    '        Else
    '            _myDs = CType(Session("SetupPurposeMaster"), DataSet)
    '        End If
    '        Dim _myDv As DataView = _myDs.Tables(0).DefaultView
    '        If _myDv.ApplyDefaultSort = False Then _myDv.Sort = e.SortExpression & " DESC" Else _myDv.Sort = e.SortExpression
    '        _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
    '        dgPurpose.DataSource = _myDv
    '        dgPurpose.DataBind()
    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    Finally
    '         
    '        '_myds = nothing
    '    End Try

    'End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(Session("SetupPurposeMaster"), DataTable).DefaultView

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        txtPurposeID.Text = GridView1.SelectedDataKey.Value
        filldata()
    End Sub
#End Region

End Class

