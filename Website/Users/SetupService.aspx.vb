Imports System.Data
Imports Modules.Common
'Imports .Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports Security.SecurityDAL

Partial Class WebInventory_SetupService
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Dim FormID As Integer = 66
#End Region

#Region " Procedure "

    Private Sub fillDGService()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Service_ID [ID],Cost_Centre_Code ,Name ,Description, COA_ID,COA_Name from setup_Service_master order by Name")
            Session("SetupServiceMaster") = _myTable

            GridView1.DataSource = _myTable
            GridView1.DataMember = _myTable.TableName
            GridView1.DataBind()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub txtClear()
        txtServiceID.ReadOnly = False
        txtServiceID.Text = ""
        txtServiceName.Text = ""
        txtServiceDescription.Text = ""
        lblError.Text = ""
        ' Me.txtCostCentreCode.Text = ""
        '  Me.txtCOAID.Text = ""
        '  Me.txtCOAName.Text = ""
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
        Try
            _cls = New clsSetup
            rfvServiceName.Enabled = False
            rfvServiceID.Enabled = False
            revServiceID.Enabled = False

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
                fillDGService()
                ' setDSApplication()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub
    
    Function CodeExists(ByVal Code As String, ByVal ID As Integer) As Boolean

        Dim dt As DataTable = CType(Session("SetupServiceMaster"), DataTable)
        Dim dr() As DataRow = dt.Select("Cost_Centre_Code= '" & Code & "' And ID <> '" & ID & "'")

        If dr.Length > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        ' Dim Flag As Boolean = False
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvServiceName.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                'If Me.txtCostCentreCode.Text.Trim.Length > 0 Then
                '    If CodeExists(Me.txtCostCentreCode.Text.Trim, IIf(Me.txtServiceID.Text.Trim = "", 0, Me.txtServiceID.Text.Trim)) Then
                '        lblError.Text = "The Cost Centre Code is already assigned!"
                '        Exit Sub
                '    End If
                'End If
                If ViewState("RecFound") <> "1" Then
                    Dim _dt As DataTable
                    _dt = _cls.QueryTable("select name from setup_Service_master where lower(name) = '" & Me.txtServiceName.Text & "'")
                    If (_dt.Rows.Count > 0) Then
                        lblError.Text = "Service already exists!"
                        Exit Sub
                    End If

                    ' _RetVal = _cls.Insert("Insert Into setup_Service_master (Cost_Centre_Code,name,Description,COA_Name, Make_ID, Make_Date,COA_ID) Values ( '" & txtCostCentreCode.Text.Trim & "' ,'" & txtServiceName.Text & "', '" & txtServiceDescription.Text & "', '" & txtCOAName.Text & "', '" & User.Identity.Name & "', getdate(),'" & txtCOAID.Text.Trim & "')")
                    _RetVal = _cls.Insert("Insert Into setup_Service_master (Cost_Centre_Code,name,Description,COA_Name, Make_ID, Make_Date,COA_ID,Company_Id) Values ( '0' ,'" & txtServiceName.Text & "', '" & txtServiceDescription.Text & "', '', '" & User.Identity.Name & "', getdate(),'','1')")
                ElseIf ViewState("RecFound") = "1" Then
                    ' _RetVal = _cls.Insert("update setup_Service_master set Cost_Centre_Code='" & Me.txtCostCentreCode.Text.Trim & "',COA_ID='" & Me.txtCOAID.Text.Trim & "',Name='" & Me.txtServiceName.Text & "',description='" & Me.txtServiceDescription.Text & "',COA_Name='" & Me.txtCOAName.Text & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Service_ID='" & Me.txtServiceID.Text.Trim & "'")
                    _RetVal = _cls.Insert("update setup_Service_master set Cost_Centre_Code='0',COA_ID='',Name='" & Me.txtServiceName.Text & "',description='" & Me.txtServiceDescription.Text & "',COA_Name='', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Service_ID='" & Me.txtServiceID.Text.Trim & "'")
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
                    fillDGService()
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

    'Private Sub fillData()
    '    Dim _myTable As DataTable
    '    Try
    '        revServiceID.Enabled = True
    '        rfvServiceID.Enabled = True
    '        Page.Validate()
    '        If Page.IsValid = True Then
    '            '_myDs = _cls.Query("select name,description from setup_Service_master where Service_id='" & txtServiceID.Text & "'")

    '            _myTable = CType(Session("SetupServiceMaster"), DataTable)

    '            For i As Integer = 0 To _myTable.Rows.Count - 1
    '                If _myTable.Rows(i)("ID") = Me.txtServiceID.Text.Trim Then
    '                    Me.txtCostCentreCode.Text = IIf(_myTable.Rows(i).IsNull("Cost_Centre_Code"), "", _myTable.Rows(i)("Cost_Centre_Code"))
    '                    Me.txtCOAID.Text = IIf(_myTable.Rows(i).IsNull("COA_ID"), "", _myTable.Rows(i)("COA_ID"))
    '                    Me.txtServiceName.Text = _myTable.Rows(i)("name")
    '                    Me.txtServiceDescription.Text = _myTable.Rows(i)("description")
    '                    ViewState("RecFound") = "1"
    '                    Me.txtServiceID.ReadOnly = True
    '                    Exit Sub
    '                End If
    '            Next

    '            'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('The record does not exist!')", True)
    '            Alert.Show("The record does not exist!")
    '            'Response.Write("<Script Language=JavaScript>alert('The record does not exist.')</Script>")
    '            txtClear()

    '        End If
    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    Finally
    '    End Try

    'End Sub

    'Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
    '    Try
    '        Dim _myDv As DataView = CType(Session("SetupServiceMaster"), DataTable).DefaultView

    '        If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
    '        _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
    '        GridView1.DataSource = _myDv
    '        GridView1.DataBind()

    '    Catch ex As Exception
    '        lblError.Text = ex.ToString
    '    Finally

    '    End Try
    'End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged

        Dim row As GridViewRow = GridView1.SelectedRow
        Me.txtServiceID.Text = row.Cells(1).Text
        ' Me.txtCostCentreCode.Text = row.Cells(2).Text.Replace("&nbsp;", "")
        Me.txtServiceName.Text = row.Cells(3).Text.Replace("&nbsp;", "")
        Me.txtServiceDescription.Text = row.Cells(4).Text.Replace("&nbsp;", "")
        ' Me.txtCOAID.Text = row.Cells(5).Text.Replace("&nbsp;", "")
        ' Me.txtCOAName.Text = row.Cells(6).Text.Replace("&nbsp;", "")
        ViewState("RecFound") = "1"

        Me.lblError.Text = ""
    End Sub

#End Region

End Class
