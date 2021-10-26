Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports iTextSharp.text.pdf
Imports iTextSharp.text.html.simpleparser
Imports iTextSharp.text.html

Partial Class ItemCurrentBalanceStatusReportAllPrintNew
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Dim FormID As Integer = 179
    Dim summary As String
#End Region

#Region " Procedures "

    Private Sub fillGridView1()
        Dim _myDs As New DataSet
        Dim _dsStatus As New DataSet
        Dim _BalanceDate() As String = Nothing
        Dim status, statustext, nature, naturetext, warehouse, warehousetext, balancedate, item, itemtext, category, categorytext, showserialno, nonzero, unitpriceexp, unitprice, stock, stocktext, exptype, exptypetext, PropertyID, Property_Name As String
        Try

            status = Request("status")
            statustext = Request("statustext")
            nature = Request("nature")
            naturetext = Request("naturetext")
            warehouse = Request("warehouse")
            warehousetext = Request("warehousetext")
            balancedate = Request("balancedate")
            item = Request("item")
            itemtext = Request("itemtext")
            category = Request("category")
            categorytext = Request("categorytext")
            summary = Request("summary")
            nonzero = Request("nonzero")
            showserialno = Request("showserialno")
            unitpriceexp = Request("unitpriceexp")
            unitprice = Request("unitprice")
            stock = Request("stock")
            exptype = Request("exptype")
            stocktext = Request("stocktext")
            exptypetext = Request("exptypetext")
            PropertyID = Request("PropertyID")
            Property_Name = Request("Property")

            lblCategory.Text = categorytext
            lblItems.Text = IIf(String.IsNullOrEmpty(itemtext), "All", itemtext)
            lblWarehouse.Text = warehousetext
            lblNature.Text = naturetext
            lblStatus.Text = statustext
            lblStock.Text = stocktext
            lblExpType.Text = exptypetext
            lblProperty.Text = Property_Name

            If balancedate.Length = 10 Then
                lblBalanceDate.Text = balancedate
                _BalanceDate = balancedate.Split("/")
                _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0) & " 23:59:59"
                'AvgPriceDate = _BalanceDate(0)
            Else
                _BalanceDate = DateTime.Now.ToString.Split("*")
                lblBalanceDate.Text = DateTime.Now.ToString("dd/MM/yyyy")
                'AvgPriceDate = DateTime.Now
            End If

            Dim result As Result
            Dim param As New ArrayList
            Dim paramValues As New ArrayList

            param.Add("CategoryId")
            paramValues.Add(category)
            param.Add("ItemId")
            paramValues.Add(item)
            param.Add("NatureId")
            paramValues.Add(nature)
            param.Add("StatusId")
            paramValues.Add(status)
            param.Add("WarehouseId")
            paramValues.Add(warehouse)
            param.Add("BalanceDate")
            paramValues.Add(_BalanceDate(0))
            param.Add("Stock_Item")
            paramValues.Add(stock)
            param.Add("Exp_Type")
            paramValues.Add(exptype)
            param.Add("Property_ID")
            paramValues.Add(PropertyID)
            param.Add("Show_Non_Zero")
            paramValues.Add(nonzero)

            If showserialno.ToLower = "true" Then

                result = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_SERIALNO_REPORT", param, paramValues)

            Else

                result = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_REPORT", param, paramValues)

            End If

            If result.ResultSet.Tables(0).Rows.Count > 0 Then
                If nonzero.ToLower = True Then
                    result.ResultSet.Tables(0).DefaultView.RowFilter = " Balance_Quantity <> 0"
                End If
            End If

            ViewState("SumBalQty") = result.ResultSet.Tables(0).Compute("Sum(Balance_Quantity)", "")
            ViewState("SumQty") = result.ResultSet.Tables(0).Compute("Sum(Total_Price)", "")
            GridView1.DataSource = result.ResultSet.Tables(0)

            If showserialno.ToLower = "true" Then
                Me.GridView1.Columns.Cast(Of DataControlField)().First(Function(c) c.HeaderText = "Serial No.").Visible = True
            Else
                Me.GridView1.Columns.Cast(Of DataControlField)().First(Function(c) c.HeaderText = "Serial No.").Visible = False
            End If

            GridView1.DataBind()
            If AppUtility.SelectedCompanyID = 1 Then

                imgLogo1.ImageUrl = "~/Images/newImageAssets/layout_01.jpg"

            Else

                imgLogo1.ImageUrl = "~/Images/newImageAssets/header_01.jpg"

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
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
            If Not Page.IsPostBack Then

            End If
            btnPrint.Attributes.Add("onclick", "document.getElementById('btnPrint').style.visibility = 'hidden'; document.getElementById('btnClose').style.visibility = 'hidden'; window.print(); document.getElementById('btnPrint').style.visibility = 'visible'; document.getElementById('btnClose').style.visibility = 'visible'; return false; ")
            btnPrint.Attributes.Add("onclick", "window.print(); return false; ")
            btnClose.Attributes.Add("onclick", "window.close();")
            ''fillData(Session("IssueRef")) 'Request("IssueRefNo"))
            fillGridView1()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Sub LoadLogos()
        Dim rst As Result
        Dim objCompany As New HumanResource.HumanResourceBOL.CompanyBusinessObject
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
                ' Logo2 = dtFooter.Rows(0)("Logo2")
                If Not String.IsNullOrEmpty(Logo1) Then
                    imgLogo1.Visible = True
                    imgLogo1.ImageUrl = String.Concat("~/", Logo1)
                Else
                    imgLogo1.Visible = False
                End If


                Me.lblerror.Text = ""
            Else
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Company name in profile is mismatched"
                Exit Sub
            End If
        End If
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        If GridView1.Visible Then
            Me.GridView1.Columns.RemoveAt(3)
            Me.GridView1.Columns.RemoveAt(7)
            Me.GridView1.Columns.RemoveAt(7)
            Me.GridView1.DataBind()
            GridViewExportUtil.Export("StockinHandReport.xls", Me.GridView1)

        End If
    End Sub

#End Region

End Class
