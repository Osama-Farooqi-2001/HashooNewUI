Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL

Partial Class WebInventory_SetupCategory
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _myDs As DataSet
    Dim ICFormID As Integer = 167
    Dim objCategoryDetail As Category_Detail
#End Region

#Region " Procedure "

    Private Sub fillddlRootCategoryID()
      
        Dim rst As Result = objCategoryDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            Session("SetupCategoryMaster") = rst.ResultSet
            Me.ddlRootCategoryID.Items.Clear()
            Me.ddlRootCategoryID.Items.Add(New ListItem("< None >", "0"))

            For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)
                If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                End If
                Dim S As String = New String("-", CStr((dr.Item("Depth") - 1) * 6))
                Me.ddlRootCategoryID.Items.Add(New ListItem(String.Concat(S, Chr(187), " ", name), dr.Item("Category_ID")))

            Next
        Else
            Me.lblError.Text = rst.Message
        End If
    End Sub

    Private Sub fillDGCategory()
        GridView1.DataSource = CType(Session("SetupCategoryMaster"), DataSet).Tables(0)
        GridView1.DataBind()
    End Sub

    Private Sub txtClear()
        txtCategoryID.ReadOnly = True
        txtCategoryID.Text = ""
        txtCategoryName.Text = ""
        Me.txtCategoryCode.Text = ""
        ddlRootCategoryID.SelectedValue = 0
        Me.txtCOAID.Text = ""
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
        Try
            _cls = New clsSetup
            objCategoryDetail = New Category_Detail
            rfvCategoryName.Enabled = False
            rfvCategoryID.Enabled = False
            revCategoryID.Enabled = False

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
                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    End If
                End If

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ICFormID, "CanPrepare") = False Then
                    Me.btnSave.Enabled = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ICFormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    Me.btnSave.Enabled = True
                End If
                fillddlRootCategoryID()
                fillDGCategory()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try

    End Sub

    Function GetCode() As String
        Dim str() As String = Me.ddlRootCategoryID.SelectedItem.Text.Split("[")
        If str.Length > 1 Then
            If Not String.IsNullOrEmpty(Me.txtCategoryCode.Text) Then
                Return String.Concat(str(1).TrimEnd("]"), "-", Me.txtCategoryCode.Text)
            Else
                Return ""
            End If
        Else
            Return Me.txtCategoryCode.Text
        End If
    End Function

    Function FilterCode(ByVal DBCode As String) As String
        Dim str() As String = Me.ddlRootCategoryID.SelectedItem.Text.Split("[")
        If str.Length > 1 Then
            If DBCode <> String.Empty Then
                DBCode = DBCode.Replace(String.Concat(str(1).TrimEnd("]"), "-"), "")
            End If
        End If
        Return DBCode
    End Function

    Function CodeExists(ByVal Code As String, ByRef CategoryName As String) As Boolean

        If ViewState("RecFound") = "1" Then If ViewState("CatCode") = Code Then Return False

        _myDs = CType(Session("SetupCategoryMaster"), DataSet)
        For Each dr As DataRow In _myDs.Tables(0).Rows
            If dr.Item("Category_Code") = Code Then
                CategoryName = dr.Item("Category_Name")
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            rfvCategoryName.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then
                Dim Code As String = GetCode()
                Dim DuplicateCategoryName As String = ""
                If Not String.IsNullOrEmpty(Me.txtCategoryCode.Text) Then
                    If CodeExists(Code, DuplicateCategoryName) Then
                        Me.lblError.Text = String.Concat("Category Code: ", Code, " is already assigned to category '", DuplicateCategoryName, "'!")
                        Exit Sub
                    End If
                End If

                'GetCode(Me.ddlRootCategoryID.SelectedValue)
                ''_cls = New clsSetup
                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into setup_category_master (root_category_id, category_name, Make_ID, Make_Date,Category_Code,COA_ID) Values ('" & ddlRootCategoryID.SelectedValue & "', '" & txtCategoryName.Text & "', '" & User.Identity.Name & "', getdate(),'" & Code & "','" & Me.txtCOAID.Text.Trim & "')")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update setup_category_master set root_category_id='" & ddlRootCategoryID.SelectedValue & "', category_name='" & txtCategoryName.Text & "',Category_Code='" & Code & "',COA_ID='" & Me.txtCOAID.Text.Trim & "', Edit_by='" & User.Identity.Name & "', Edit_Date= getdate() where Category_ID='" & txtCategoryID.Text.Trim & "'")
                End If

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblError.Text = _ReturnValue(1)
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))
                    ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                    txtClear()
                    ViewState("RecFound") = ""
                    fillddlRootCategoryID()
                    fillDGCategory()
                End If
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub fillData()
        Try
            revCategoryID.Enabled = True
            rfvCategoryID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                _myDs = CType(Session("SetupCategoryMaster"), DataSet)
                Dim dr() As DataRow = _myDs.Tables(0).Select("Category_ID = '" & Me.txtCategoryID.Text.Trim & "'")

                If dr.Length > 0 Then
                    Me.txtCategoryName.Text = dr(0)("Category_Name")
                    Me.ddlRootCategoryID.SelectedValue = IIf(dr(0).IsNull("Root_Category_ID"), "", dr(0)("Root_Category_ID"))
                    Me.txtCOAID.Text = IIf(dr(0).IsNull("COA_ID"), "", dr(0)("COA_ID"))

                    Dim CatCode As String = IIf(dr(0).IsNull("Category_Code"), "", dr(0)("Category_Code"))
                    ViewState("CatCode") = CatCode
                    Me.txtCategoryCode.Text = FilterCode(CatCode)
                    ViewState("RecFound") = "1"
                    Me.txtCategoryID.ReadOnly = True
                Else
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('The record does not exist!')", True)
                    txtClear()
                End If
                'For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
                '    If _myDs.Tables(0).Rows(i)("Category_ID") = txtCategoryID.Text Then
                '        txtCategoryName.Text = _myDs.Tables(0).Rows(i)("Category_Name")
                '        ddlRootCategoryID.SelectedValue = IIf(_myDs.Tables(0).Rows(i).IsNull("root_category_id"), "", _myDs.Tables(0).Rows(i)("root_category_id"))

                '        Dim CatCode As String = IIf(_myDs.Tables(0).Rows(i).IsNull("Category_Code"), "", _myDs.Tables(0).Rows(i)("Category_Code"))
                '        ViewState("CatCode") = CatCode
                '        Me.txtCategoryCode.Text = FilterCode(CatCode)
                '        ViewState("RecFound") = "1"
                '        txtCategoryID.ReadOnly = True
                '        Exit Sub
                '    End If
                'Next

            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

            '_myds = nothing
        End Try
    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Me.txtCategoryID.Text = GridView1.SelectedDataKey.Value
        fillData()
    End Sub

    Protected Sub btnFilter_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFilter.Click
        Dim rst As Result = objCategoryDetail.GetCategoryData(Me.ddlRootCategoryID.SelectedItem.Value)
        If rst.IsSuccessful = True Then
            GridView1.DataSource = rst.ResultSet.Tables(0)
            GridView1.DataMember = rst.ResultSet.Tables(0).TableName
            GridView1.DataBind()
        Else
            Me.lblError.Text = rst.Message
        End If
    End Sub

#End Region

End Class
