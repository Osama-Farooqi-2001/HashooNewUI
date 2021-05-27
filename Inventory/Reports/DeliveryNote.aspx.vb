Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL

Partial Class WebInventory_DeliveryNote
    Inherits System.Web.UI.Page


#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Dim FormID As Integer = 175
#End Region

#Region " Procedures "

    Private Sub fillData(ByVal _value As String)
        Dim _id As String
        Dim _dsIssue As DataSet
        Try

            lblIssueRef.Text = Request("IssueRefNo")
            lblIssueDate.Text = Request("IssueDate")
            _id = Request("IssueID")

            Select Case Request("IssueType")
                Case "C"
                    _dsIssue = _cls.Query("select CustomerName,Address from customerprofile where CustomerID='" & _id & "'")
                    lblDeliverName.Text = _dsIssue.Tables(0).Rows(0)(0)
                    lblDeliverAddress.Text = _dsIssue.Tables(0).Rows(0)(1)

                Case "S"
                    _dsIssue = _cls.Query("select Supplier_Name,(Address1+' '+Address2) Address from setup_supplier_master where Supplier_ID=" & _id)
                    lblDeliverName.Text = _dsIssue.Tables(0).Rows(0)(0)
                    lblDeliverAddress.Text = _dsIssue.Tables(0).Rows(0)(1)

                Case "D"
                    _dsIssue = _cls.Query("select Name,Address from setup_department_master where Department_ID=" & _id)
                    lblDeliverName.Text = _dsIssue.Tables(0).Rows(0)(0)
                    lblDeliverAddress.Text = _dsIssue.Tables(0).Rows(0)(1)

                Case "W"
                    _dsIssue = _cls.Query("select Warehouse_Name name from setup_warehouse_master where Warehouse_ID=" & _id)
                    lblDeliverName.Text = _dsIssue.Tables(0).Rows(0)(0)
                    'lblDeliverAddress.Text = _dsIssue.Tables(0).Rows(0)(1)
            End Select

            lblOriginName.Text = "Comstar ISA Ltd."
            lblOriginAddress.Text = "6th Floor Ilaco House Abdullah Haroon Road Karachi Pakistan."

            fillDGIssueDetail(_value)
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillDGIssueDetail(ByVal value As String)
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select I.Name 'Item',S.Serial_No 'Serial No.',S.Quantity,I.Measurement_Type ,(s1.Site_Name+' '+c1.City_Name) 'Site',(s2.Site_Name+' '+c2.City_Name) 'Link' from INVENTORY_setup_Item_master I,Issue_Detail S,setup_site_master s1,setup_site_master s2, setup_City_Master C1,setup_City_Master C2 where s1.City_ID=c1.City_ID and s2.City_ID=c2.City_ID and (s.From_Site_ID=s1.Site_ID and s.To_Site_ID=s2.Site_ID) and I.Item_ID=S.Item_ID and S.Transaction_ID IN (" & value & ") order by I.Name")

            If _myTable.Rows.Count > 0 Then
                'to generate Serial No to view in grid 
                _myTable.Columns.Add("SNo")
                For a As Integer = 0 To _myTable.Rows.Count - 1
                    _myTable.Rows(a)("SNo") = a + 1
                Next
            End If

            GridView1.DataSource = _myTable
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

#End Region
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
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
                If blnLogin = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                LoadLogos()
            End If

            btnPrint.Attributes.Add("onclick", "document.getElementById('btnPrint').style.visibility = 'hidden'; document.getElementById('btnClose').style.visibility = 'hidden'; window.print(); document.getElementById('btnPrint').style.visibility = 'visible'; document.getElementById('btnClose').style.visibility = 'visible'; return false; ")
            btnClose.Attributes.Add("onclick", "window.close();")
            fillData(Session("IssueRef")) 'Request("IssueRefNo"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub


    Sub LoadLogos()
        Dim rst As Result
        Dim objCompany As New Comstar.HumanResource.HumanResourceBOL.CompanyBusinessObject
        rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName)
        Dim dtFooter As System.Data.DataTable
        Dim Logo1 = "", Logo2 As String = ""
        If rst.IsSuccessful Then
            dtFooter = rst.ResultSet.Tables(0)
            If dtFooter.Rows.Count > 0 Then
                'FooterText = dtFooter.Rows(0)("FooterText")
                Me.lblFooter.Text = dtFooter.Rows(0)("FooterText").ToString.Replace(Chr(13), "<br/>")
                Me.lblCompany.Text = UserProfileInfo.GetProfile.CompanyName
                Logo1 = dtFooter.Rows(0)("Logo1")
                Logo2 = dtFooter.Rows(0)("Logo2")
                If Not String.IsNullOrEmpty(Logo1) Then
                    imgLogo1.Visible = True
                    imgLogo1.ImageUrl = String.Concat("~/", Logo1)
                Else
                    imgLogo1.Visible = False
                End If
                If Not String.IsNullOrEmpty(Logo2) Then
                    imgLogo2.Visible = True
                    imgLogo2.ImageUrl = String.Concat("~/", Logo2)
                Else
                    imgLogo2.Visible = False
                End If
                
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Company name in profile is mismatched"
                Exit Sub
            End If
        End If
    End Sub
End Class

