Imports Security.SecurityBOL
Imports System.Data
Imports Modules.Common
Imports SecurityCS.BAL


Partial Class Default4
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private LoginBO As LoginBusinessObject
    Dim rst As Result
    Private CVBO As CatalogViewBO
#End Region

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Response.Redirect(ConfigurationManager.AppSettings("DashboardNewLink").ToString())
        Try

            If Request.QueryString("p") IsNot Nothing And Not User.Identity.IsAuthenticated Then
                Dim username As String = AppUtility.Decrypt(Request.QueryString("p")).ToString().Trim
                logintejari(username)
            ElseIf Request.QueryString("p") Is Nothing And Not User.Identity.IsAuthenticated Then
                'Response.Redirect("invalidrequest.aspx")
                Response.Redirect("Login.aspx")
            End If


        Catch ex As Exception
            'Response.Redirect("invalidrequest.aspx")
            Response.Redirect("Login.aspx")
        End Try


    End Sub

    Private Sub LoadGV()
        Try
            Dim userBO As New LoginBusinessObject()

            If Session("UserType") = "S" Then
                rst = LoginBO.GetPendingCountVendor(User.Identity.Name)
            Else
                rst = LoginBO.GetPendingCount(User.Identity.Name)
            End If

            If rst.IsSuccessful Then
                Me.gv.Visible = True
                Dim dr() As DataRow
                Dim dtsource As New DataTable()
                dtsource.Columns.Add("Module")
                dr = rst.ResultSet.Tables(0).Select("Module='PROJECT MANAGEMENT SYSTEM'")
                If dr.Count > 0 Then
                    dtsource.Rows.Add("PROJECT MANAGEMENT SYSTEM")
                End If
                dr = rst.ResultSet.Tables(0).Select("Module='Transactions List'")
                If dr.Count > 0 Then
                    dtsource.Rows.Add("Transactions List")
                End If
                dr = rst.ResultSet.Tables(0).Select("Module='INVENTORY MANAGEMENT SYSTEM'")
                If dr.Count > 0 Then
                    dtsource.Rows.Add("INVENTORY MANAGEMENT SYSTEM")
                End If
                dr = rst.ResultSet.Tables(0).Select("Module='INVOICE MANAGEMENT SYSTEM'")
                If dr.Count > 0 Then
                    dtsource.Rows.Add("INVOICE MANAGEMENT SYSTEM")
                End If
                dr = rst.ResultSet.Tables(0).Select("Module='FINANCIAL MANAGEMENT SYSTEM'")
                If dr.Count > 0 Then
                    dtsource.Rows.Add("FINANCIAL MANAGEMENT SYSTEM")
                End If
                dr = rst.ResultSet.Tables(0).Select("Module='HUMAN RESOURCE MANAGEMENT SYSTEM'")
                If dr.Count > 0 Then
                    dtsource.Rows.Add("HUMAN RESOURCE MANAGEMENT SYSTEM")
                End If
                dtsource.AcceptChanges()

                'Me.MyAccordion.DataSource = rst.ResultSet.Tables(0).DefaultView
                Me.MyAccordion.DataSource = dtsource.DefaultView
                Me.MyAccordion.DataBind()
                Me.lblError.Text = ""
            Else
                Me.lblError.Text = rst.Message
            End If

        Catch ex As Exception
            Me.lblError.Text = ex.ToString
        End Try

    End Sub

 
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load




        LoginBO = New LoginBusinessObject
        CVBO = New CatalogViewBO()
        If Not Page.IsPostBack Then

            Session("UserName") = User.Identity.Name
            Dim userBO As New LoginBusinessObject()
            
            Dim blnLogin As Boolean = False
            ' Dim userBO As New LoginBusinessObject()

            Dim rst As Result
            ''rst = userBO.GetUserRights(User.Identity.Name, Modules.Security)
            rst = userBO.GetUserRightsNew(HttpContext.Current.User.Identity.Name)

            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    loadStatupdata()
                    Session("SecurityUserRights") = rst.ResultSet.Tables(0)

                    If rst.ResultSet.Tables(1).Rows(0)("UserType") = "S" Then
                        Session("UserType") = "S"
                        Session("Supplier_ID") = rst.ResultSet.Tables(1).Rows(0)("Supplier_ID").ToString()
                    End If

                    blnLogin = True
                Else
                    blnLogin = False
                End If
            End If
            If blnLogin = False Then
                Response.Write("<Script Language=JavaScript>alert('Access restricted or your session has expired!')</Script>")
                Exit Sub
            End If

            Me.LoadGV()


        End If
    End Sub

    Protected Sub MyAccordion_ItemDataBound(ByVal sender As Object, ByVal e As AjaxControlToolkit.AccordionItemEventArgs) Handles MyAccordion.ItemDataBound
        If (e.ItemType = AjaxControlToolkit.AccordionItemType.Content) Then
            Dim hdnModule As HiddenField
            Dim dv As DataView
            hdnModule = CType(e.AccordionItem.FindControl("hdnModuleName"), HiddenField)
            Dim grid As GridView = CType(e.AccordionItem.FindControl("gvTransactions"), GridView)
            If grid Is Nothing Then
                Return
            End If
            Dim tot As Integer = 0
            dv = rst.ResultSet.Tables(0).DefaultView
            dv.RowFilter = "Module='" & hdnModule.Value & "'"
            'tot = dv.Table.Compute("Sum([Count])", "Module='" & hdnModule.Value & "'")
            grid.DataSource = dv
            grid.DataBind()
            Dim pane As AjaxControlToolkit.AccordionPane
            pane = grid.Parent.Parent
            Dim lblheader As Label
            lblheader = CType(pane.FindControl("lblModule"), Label)

            Dim lblNotification As Label
            lblNotification = CType(pane.FindControl("lblNotification"), Label)

            If Not lblheader Is Nothing Then
                If tot > 0 Then
                    lblNotification.Text = tot
                End If

            End If
        End If

    End Sub

   

    Protected Sub gv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim hlnk As HyperLink
            hlnk = CType(e.Row.FindControl("hlnkURL"), HyperLink)

            Dim url As String = String.Empty
            url = CType(e.Row.DataItem, DataRowView)("URL")
            hlnk.NavigateUrl = url


            Dim Count As HyperLink
            Count = CType(e.Row.FindControl("hlnkTrans"), HyperLink)

            'Dim hlnkPreparedByTrans As HyperLink
            'hlnkPreparedByTrans = CType(e.Row.FindControl("hlnkPreparedByTrans"), HyperLink)

            Dim hlnkCompletedOnPreparedByTrans As HyperLink
            hlnkCompletedOnPreparedByTrans = CType(e.Row.FindControl("hlnkCompletedOnPreparedByTrans"), HyperLink)

            Dim hlnkNextLevelActionTrans As HyperLink
            hlnkNextLevelActionTrans = CType(e.Row.FindControl("hlnkNextLevelActionTrans"), HyperLink)


            If hlnk.Text = "Purchase Request" Then
                Count.NavigateUrl = "~/procurement/Transaction/AdministrativeMaterialRequestList.aspx"
                ' hlnkPreparedByTrans.NavigateUrl = "~/procurement/Transaction/AdministrativeMaterialRequestList.aspx?PreparedBy=1&Status=Ongoing"
                hlnkNextLevelActionTrans.NavigateUrl = "~/procurement/Transaction/AdministrativeMaterialRequestList.aspx?Status=NextLevelAction"
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/procurement/Transaction/AdministrativeMaterialRequestList.aspx?Status=Completed"

                ''Parameter1=" & ValueForParameter1 & "&Parameter2=" & ValueForParameter2
            End If


            If Session("UserType") = "S" Then
                If hlnk.Text = "Purchase Order" Then
                    Count.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx?Status=VendorPending"
                    hlnkNextLevelActionTrans.Visible = False
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx?Status=VendorResolved"
                    'hlnkNextLevelActionTrans.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx?Status=NextLevelAction"
                End If
            Else
                If hlnk.Text = "Purchase Order" Then
                    Count.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx"
                    'hlnkPreparedByTrans.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx?PreparedBy=1&Status=Ongoing"
                    hlnkNextLevelActionTrans.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx?Status=NextLevelAction" ''&PreparedByID=" & User.Identity.Name
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/procurement/Transaction/purchaseorderlist.aspx?Status=Completed" 'PreparedBy=1&


                End If
            End If

            If hlnk.Text = "Receipt" Then
                Count.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx"
                'hlnkPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx"
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx?Status=Completed"
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx?Status=NextLevelAction"
            End If

            If hlnk.Text = "Issue To End User" Then
                Count.NavigateUrl = "~/Inventory/Transactions/issuelist.aspx"
                ' hlnkPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/issuelist.aspx"
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/issuelist.aspx?Status=Completed"
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/issuelist.aspx?Status=NextLevelAction"

            End If

            If Session("UserType") = "S" Then
                If hlnk.Text = "Sales Tax Invoice" Then
                    Count.Visible = False
                    'Count.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=VendorPending"
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=VendorNextLevelAction"
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=VendorNextResolved"

                End If
            Else
                If hlnk.Text = "Sales Tax Invoice" Then
                    Count.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx"
                    ' hlnkPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/issuelist.aspx"
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=Completed"
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=NextLevelAction"
                End If

            End If
           
            Dim FormID As Integer
            ''If DataBinder.Eval(e.Row.DataItem, "Form_ID").ToString() Then

            FormID = DataBinder.Eval(e.Row.DataItem, "Form_ID").ToString()
            ''End If

            If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = False Then
                e.Row.Visible = False
            End If

        End If
    End Sub

    Protected Sub btnLoadData_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadData.Click
        'LOAD DATA HERE
        LoadGV()
        Me.btnLoadData.Visible = False
    End Sub

    Public Sub logintejari(ByVal strUserName As String)
       
        If (Membership.FindUsersByName(strUserName).Count > 0) Then

            UserProfileInfo.Reset()
            HttpContext.Current.Session("UserRights") = Nothing
            HttpContext.Current.Session("InvoicingUserRights") = Nothing
            HttpContext.Current.Session("PMSUserRights") = Nothing
            HttpContext.Current.Session("InventoryUserRights") = Nothing
            HttpContext.Current.Session("EFinancialUserRights") = Nothing
            HttpContext.Current.Session("HomeUserRights") = Nothing
            HttpContext.Current.Session("HRUserRights") = Nothing
           

            Dim PCIP As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
            Dim PublicIP As String = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")

           
            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(strUserName))
            LoginBO.UserID = strUserName
            LoginBO.IPAddress = IIf(PCIP Is Nothing, "127.0.0.1", PCIP)
            LoginBO.LogInDate = DateTime.Now
            Dim rst As Result = LoginBO.InsertUserLogDetailRecord()
            If Not rst.IsSuccessful Then
            End If

            'Allow Successfull login
            FormsAuthentication.SetAuthCookie(strUserName, False)
           
        Else
            Response.Redirect("login.aspx")
          
        End If

       

    End Sub



#Region "Methods"
    Private Sub loadStatupdata()
        Dim rst As New Result()
        rst = CVBO.CatalogViewStartUpData()

        ddllist.DataSource = rst.ResultSet.Tables(0)
        ddllist.DataTextField = "Category_Name"
        ddllist.DataValueField = "Category_ID"
        ddllist.DataBind()
        ddllist.Items.Insert(0, New ListItem("-- Select --", "0"))
    End Sub
#End Region
End Class
