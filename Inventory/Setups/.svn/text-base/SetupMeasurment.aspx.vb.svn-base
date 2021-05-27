Imports Comstar.PMS.PMSBOL
Imports System.Data
Imports Comstar.Security.SecurityBOL

Partial Class Inventory_Setups_SetupMeasurment
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Dim FormID As Integer = 190
#End Region

#Region " Procedure "
    Private Sub txtClear()
        Me.txtMeasurmentTypeID.ReadOnly = True
        Me.txtMeasurmentTypeID.Text = ""
        Me.txtMeasurmentName.Text = ""
        lblError.Text = ""
    End Sub

    Private Sub fillGridView()
        Dim dt As DataTable
        dt = _cls.QueryTable("Select Measurment_Type_Name,Measurment_Type_ID from SETUP_ITEM_MEASURMENT_TYPE Order by 2")

        gvMeasurment.DataSource = dt
        gvMeasurment.DataBind()
    End Sub
#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        _cls = New clsSetup
        Me.rfvMeasurmentName.Enabled = False

        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name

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

            If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanPrepare") = False Then
                Me.btnSave.Enabled = False
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
            Else
                Me.btnSave.Enabled = True
            End If
            fillGridView()
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            Page.Validate()
            If Page.IsValid = True Then

                If ViewState("RecFound") <> "1" Then
                    _RetVal = _cls.Insert("Insert Into SETUP_ITEM_MEASURMENT_TYPE (Measurment_Type_Name) Values ('" & txtMeasurmentName.Text & "')")
                ElseIf ViewState("RecFound") = "1" Then
                    _RetVal = _cls.Insert("update SETUP_ITEM_MEASURMENT_TYPE set Measurment_Type_Name='" & txtMeasurmentName.Text & "' Where Measurment_Type_ID ='" & Me.txtMeasurmentTypeID.Text.Trim & "'")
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
                    Me.fillGridView()

                End If
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    Protected Sub gvMeasurment_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvMeasurment.SelectedIndexChanged
        Dim row As GridViewRow = Me.gvMeasurment.SelectedRow()
        Me.txtMeasurmentTypeID.Text = row.Cells(1).Text
        Me.txtMeasurmentName.Text = row.Cells(2).Text

        ViewState("RecFound") = "1"
        Me.lblError.Text = ""
    End Sub

#End Region

End Class
