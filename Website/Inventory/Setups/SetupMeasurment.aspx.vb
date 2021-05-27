
Imports System.Data
Imports Security.SecurityBOL
Imports Security.SecurityDAL

Partial Class Inventory_Setups_SetupMeasurment
    Inherits System.Web.UI.Page

#Region "Declaration"

    Private _cls As clsSetup
    Dim FormID As Integer = 190

#End Region

#Region "Procedure"

    Private Sub txtClear()
        Me.txtMeasurmentTypeID.ReadOnly = True
        Me.txtMeasurmentTypeID.Text = String.Empty
        Me.txtMeasurmentName.Text = String.Empty
        Me.ddlBaseUnits.SelectedIndex = 0
        Me.txtCOQ.Text = String.Empty
        Me.txtOrderName.Text = String.Empty
        lblError.Text = ""
    End Sub
    Private Sub fillGridView()
        Dim dt As DataTable
        dt = _cls.QueryTable("SELECT MT.Measurment_Type_ID ,MT.Measurment_Type_Name ,ISNULL(MT.Order_Name,'') AS Order_Name ,ISNULL(MT.Consists_of_Qty,0) AS Consists_of_Qty ,ISNULL(MT.Base_Unit,0) AS Base_Unit ,ISNULL(IMT.Measurment_Type_Name,'') Base_Unit_Name FROM SETUP_ITEM_MEASURMENT_TYPE MT LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE IMT ON IMT.Measurment_Type_ID = MT.Base_Unit ORDER BY 2")
        gvMeasurment.DataSource = dt
        gvMeasurment.DataBind()
    End Sub
    Private Sub DropDownBaseUnits()
        Dim dt As DataTable
        dt = _cls.QueryTable("SELECT Measurment_Type_Name, Measurment_Type_ID FROM SETUP_ITEM_MEASURMENT_TYPE ORDER BY 1")
        ddlBaseUnits.DataSource = dt
        ddlBaseUnits.DataTextField = "Measurment_Type_Name"
        ddlBaseUnits.DataValueField = "Measurment_Type_ID"
        ddlBaseUnits.DataBind()
        ddlBaseUnits.Items.Insert(0, New ListItem("-- Select --", "0"))
        ddlBaseUnits.SelectedIndex = 0
    End Sub

#End Region

#Region "Events"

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
                Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Common.Modules.Inventory)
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
            DropDownBaseUnits()
        End If
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            Page.Validate()
            If Page.IsValid = True Then
                If (txtMeasurmentName.Text = "") Then
                    lblError.Text = "Measurement Type is required."
                Else

                    If ViewState("RecFound") <> "1" Then
                        _RetVal = _cls.Insert("INSERT INTO SETUP_ITEM_MEASURMENT_TYPE (Measurment_Type_Name, Order_Name, Consists_of_Qty, Base_Unit) Values ('" & txtMeasurmentName.Text & "','" & txtOrderName.Text & "', '" & txtCOQ.Text & "', '" & ddlBaseUnits.SelectedValue & "')")
                    ElseIf ViewState("RecFound") = "1" Then
                        _RetVal = _cls.Insert("UPDATE SETUP_ITEM_MEASURMENT_TYPE SET Measurment_Type_Name ='" & txtMeasurmentName.Text.Trim & "', Order_Name = '" & txtOrderName.Text.Trim & "', Consists_of_Qty = '" & Convert.ToInt32(txtCOQ.Text.Trim) & "', Base_Unit = '" & ddlBaseUnits.SelectedValue & "' WHERE Measurment_Type_ID ='" & Me.txtMeasurmentTypeID.Text.Trim & "'")
                    End If

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        txtClear()
                        If ViewState("RecFound") <> "1" Then
                            lblError.Text = "Record has been saved successfully."
                        ElseIf ViewState("RecFound") = "1" Then
                            lblError.Text = "Record has been updated successfully."
                        End If

                        ViewState("RecFound") = ""
                        Me.fillGridView()

                    End If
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
        Me.txtOrderName.Text = row.Cells(3).Text
        If row.Cells(3).Text = "&nbsp;" Then
            Me.txtOrderName.Text = String.Empty
        End If
        Me.ddlBaseUnits.SelectedValue = row.Cells(4).Text
        Me.txtCOQ.Text = row.Cells(6).Text
        If row.Cells(6).Text = "&nbsp;" Then
            Me.txtCOQ.Text = String.Empty
        End If

        ViewState("RecFound") = "1"
        Me.lblError.Text = ""
    End Sub

#End Region

End Class
