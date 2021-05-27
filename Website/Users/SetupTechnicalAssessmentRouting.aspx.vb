Imports System.Security.Cryptography
Imports Security.SecurityBOL
Imports System.Data

Partial Class SetupResetPassword
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim STARB As SetupTechnicalAssessmentRoutingBO
    Dim FormID As Integer = 299
#End Region

#Region "Procedure"
    Sub LoadStartupData()
        Dim rst As Result
        rst = STARB.GetStartupData()
        If rst.ResultSet.Tables.Count > 0 Then
            HttpContext.Current.Session("ItemID") = rst.ResultSet.Tables(0)
            ddlItemID.DataSource = rst.ResultSet.Tables(0)
            ddlItemID.DataTextField = "Name"
            ddlItemID.DataValueField = "Item_ID"
            ddlItemID.DataBind()
            ddlItemID.Items.Insert(0, New ListItem("-- Select --", ""))

            ddlUserID.DataSource = rst.ResultSet.Tables(1)
            ddlUserID.DataTextField = "Employee_Name"
            ddlUserID.DataValueField = "User_ID"
            ddlUserID.DataBind()
            ddlUserID.Items.Insert(0, New ListItem("-- Select --", ""))
            'HttpContext.Current.Session("UserID") = rst.ResultSet.Tables(1)
        End If

    End Sub
    Sub GetSetupAMRTechnicalAssessmentRoutingData()
        Dim rst As Result
        rst = STARB.GetSetupAMRTechnicalAssessmentRoutingData()
        If rst.ResultSet.Tables.Count > 0 Then
            GridView1.DataSource = rst.ResultSet.Tables(0)
            GridView1.DataBind()
        End If
    End Sub
    Sub ClearFeilds()
        'txtItemID.Text = String.Empty
        ddlItemID.SelectedValue = ""
        ddlUserID.SelectedValue = ""
        btnSave.Text = "Save"
        GridView1.SelectedIndex = -1
        ddlItemID.Enabled = True

        'Me.txtItemID.Enabled = True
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
        STARB = New SetupTechnicalAssessmentRoutingBO
        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            If Session("SecurityUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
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
                LoadStartupData()
                GetSetupAMRTechnicalAssessmentRoutingData()
            End If
        End If
    End Sub
    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        ClearFeilds()
        lblError.Text = ""
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim rst As Result
            If btnSave.Text = "Save" Then
                rst = STARB.InsertData(ddlItemID.SelectedValue, ddlUserID.SelectedValue)
                If Not rst.IsSuccessful Then
                    lblError.Text = rst.Message.ToString()
                End If

                GetSetupAMRTechnicalAssessmentRoutingData()
                ClearFeilds()
            ElseIf btnSave.Text = "Update" Then
                rst = STARB.UpdateData(ddlItemID.SelectedValue, ddlUserID.SelectedValue)
                GetSetupAMRTechnicalAssessmentRoutingData()
                ClearFeilds()
            End If

        Catch ex As Exception
            lblError.Text = ex.Message
        End Try
    End Sub
#End Region

#Region "Web Methods"
    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetListItemID(prefixText As String, count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As New List(Of String)()
        dt = DirectCast(HttpContext.Current.Session("ItemID"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Name Like  '%" & prefixText & "%'"
            dv.Sort = "Name Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv
                If indx <= count Then
                    'suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("CRC").ToString(), dvr("CRC").ToString()))
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item_ID") + " | " + dvr.Item("Name"), dvr.Item("Item_ID")))
                    indx += 1
                End If
            Next
        End If
        Return suggestions.ToArray()
    End Function
    '<System.Web.Script.Services.ScriptMethod>
    '<System.Web.Services.WebMethod>
    'Public Shared Function GetListUserID(prefixText As String, count As Integer) As String()
    '    Dim dt As DataTable = Nothing
    '    Dim dv As DataView = Nothing
    '    Dim suggestions As New List(Of String)()
    '    dt = DirectCast(HttpContext.Current.Session("UserID"), DataTable)

    '    If (dt IsNot Nothing) Then
    '        dv = dt.Copy().DefaultView
    '        dv.RowFilter = "User_ID Like  '%" & prefixText & "%'"
    '        'dv.RowFilter = "CRC like  '%" & prefixText & "%' "
    '        dv.Sort = "User_ID Asc"

    '        Dim c As String = prefixText
    '        Dim Num As Double = 0
    '        Dim isNum As Boolean = Double.TryParse(c, Num)
    '        Dim indx As Integer = 0

    '        For Each dvr As DataRowView In dv
    '            If indx <= count Then
    '                'suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("CRC").ToString(), dvr("CRC").ToString()))
    '                'suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Employee_ID") + "  |  " + dvr.Item("User_ID") + " | " + dvr.Item("Full_Name").ToString(), dvr.Item("User_ID")))
    '                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("User_ID").ToString(), dvr.Item("User_ID").ToString()))
    '                indx += 1
    '            End If
    '        Next
    '    End If
    '    Return suggestions.ToArray()
    'End Function
#End Region

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Dim row As GridViewRow = GridView1.SelectedRow
        'Me.txtItemID.Text = row.Cells(1).Text
        Me.ddlItemID.SelectedValue = row.Cells(1).Text
        Me.ddlUserID.SelectedValue = row.Cells(3).Text
        Me.btnSave.Text = "Update"
        Me.ddlItemID.Enabled = False
        'Me.txtItemID.Enabled = False
    End Sub
End Class
