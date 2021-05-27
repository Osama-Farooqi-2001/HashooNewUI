Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL


Partial Class WebInventory_SetupGroupType
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
#End Region

#Region " Procedure "
    Private Sub fillDGGroupType()
        Dim _myTable As DataTable
        Try

            _myTable = _cls.QueryTable("select Group_Type_id , Name ,Type from inventory_setup_Group_Type_master order by 1")
            Session("SetupGroupTypeMaster") = _myTable

            GridView1.DataSource = _myTable
            GridView1.DataMember = _myTable.TableName
            GridView1.DataBind()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

            '_myds = nothing
        End Try
    End Sub

    Private Sub fillddlType()
        Dim _ds As New DataSet
        Try
            If Session("DSGroupType") Is Nothing Then
                _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\GroupType.xml")
                Session("DSGroupType") = _ds
            End If
            _ds = CType(Session("DSGroupType"), DataSet)

            ddlType.DataSource = _ds.Tables(0)
            ddlType.DataMember = _ds.Tables(0).TableName
            ddlType.DataTextField = "Name"
            ddlType.DataValueField = "id"
            '       ddlType.SelectedIndex = 0
            ddlType.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub txtClear()
        txtGroupTypeID.ReadOnly = False
        txtGroupTypeID.Text = ""
        txtGroupTypeName.Text = ""
        ddlType.SelectedValue = "O"
        lblerror.Text = ""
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
            rfvGroupTypeName.Enabled = False
            rfvGroupTypeID.Enabled = False
            rfvType.Enabled = False
            revGroupTypeID.Enabled = False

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
                If Session("InventoryUserRightsAlternate") Is Nothing Then
                    'FROM Sales_Form_Automation
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                            blnLogin = True
                        Else
                            blnLogin = False
                        End If
                    End If
                Else
                    blnLogin = True
                End If
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                fillddlType()
                fillDGGroupType()
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvGroupTypeName.Enabled = True
            rfvType.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                ''_cls = New clsSetup

                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into inventory_Setup_Group_Type_master (name,Type,Make_ID,Make_Date) Values ('" & txtGroupTypeName.Text & "', '" & ddlType.SelectedValue & "', '" & User.Identity.Name & "', getdate())")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update inventory_Setup_Group_Type_master set name='" & txtGroupTypeName.Text & "', Type='" & ddlType.SelectedValue & "',Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Group_Type_ID='" & txtGroupTypeID.Text & "'")
                End If

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))
                    '   Response.Write("<Script Language=JavaScript>alert('" & _ReturnValue(1) & "') </Script>")
                    txtClear()
                    ViewState("RecFound") = ""
                    fillDGGroupType()
                End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    'Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

    'End Sub

    Private Sub fillData()
        Dim _myTable As DataTable
        Try
            revGroupTypeID.Enabled = True
            rfvGroupTypeID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then
                '                ''_cls = New clsSetup
                '               _myDs = _cls.Query("select name,type from setup_Group_Type_master where Group_Type_id='" & txtGroupTypeID.Text & "'")
                _myTable = CType(Session("SetupGroupTypeMaster"), DataTable)

                For i As Integer = 0 To _myTable.Rows.Count - 1
                    If _myTable.Rows(i)("Group_type_id") = txtGroupTypeID.Text Then
                        txtGroupTypeName.Text = _myTable.Rows(i)("Name")
                        ddlType.SelectedValue = IIf(_myTable.Rows(i).IsNull("Type"), "O", _myTable.Rows(i)("Type"))

                        ViewState("RecFound") = "1"
                        txtGroupTypeID.ReadOnly = True
                        Exit Sub
                    End If
                Next

                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('The record does not exist!')", True)
                'Response.Write("<Script Language=JavaScript>alert('The record does not exist!')</Script>")
                txtClear()
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

   
    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(Session("SetupGroupTypeMaster"), DataTable).DefaultView

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        txtGroupTypeID.Text = GridView1.SelectedDataKey.Value
        fillData()
    End Sub

#End Region

End Class

