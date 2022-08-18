Imports System.Web
Imports System.Data
Imports Modules.Common
Imports Invoicing.InvoicingBOL
Imports Security.SecurityBOL
Imports System.IO
Imports iTextSharp.text
Imports System.Xml
Imports System.Xml.Serialization
Imports InventoryData.BLL

Partial Class Invoicing_Reports_SalesTaxInvoiceReportEmployee
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _objDataDetail As SalesTaxInvoiceBusinessObject
    Private CBO As PurchaseRequestReportBAL
    Private pageSize As Integer = 30
    Dim FormID As Integer = 277
#End Region

#Region " Procedure "
    Public Property UserRights() As DataTable
        Get
            Return ViewState("UserRights")
        End Get
        Set(ByVal value As DataTable)
            ViewState("UserRights") = value
        End Set
    End Property
    Private Sub LoadStartUpData()
        Dim rst As Result = _objDataDetail.GetStartUpDataReport(User.Identity.Name.Trim())

        ddlProperty.DataSource = rst.ResultSet.Tables(0)
        ddlProperty.DataValueField = "Branch_ID"
        ddlProperty.DataTextField = "Branch_Name"
        ddlProperty.DataBind()
        ddlProperty.Items.Insert(0, New System.Web.UI.WebControls.ListItem("All", "-1"))
        ddlProperty.SelectedValue = rst.ResultSet.Tables(2).Rows(0)("Branch_ID").ToString()

        ddlItemGroup.DataSource = rst.ResultSet.Tables(3)
        ddlItemGroup.DataValueField = "Category_ID"
        ddlItemGroup.DataTextField = "Category_Name"
        ddlItemGroup.DataBind()
        ddlItemGroup.Items.Insert(0, New System.Web.UI.WebControls.ListItem("All", "-1"))

        ddlPendingAction.DataSource = rst.ResultSet.Tables(6)
        ddlPendingAction.DataValueField = "Reason_ID"
        ddlPendingAction.DataTextField = "Reason_Name"
        ddlPendingAction.DataBind()
        ddlPendingAction.Items.Insert(0, New System.Web.UI.WebControls.ListItem("All", "-1"))

        txtFromDate.Text = rst.ResultSet.Tables(5).Rows(0)("From_Date").ToString()

        txtToDate.Text = rst.ResultSet.Tables(5).Rows(0)("To_Date").ToString()

        Session("UserName") = rst.ResultSet.Tables(1)
        Session("ItemALL") = rst.ResultSet.Tables(4)
        Session("LastSentTo") = rst.ResultSet.Tables(8)

        ddlStore.DataSource = rst.ResultSet.Tables(7)
        ddlStore.DataValueField = "Warehouse_ID"
        ddlStore.DataTextField = "Warehouse_Name"
        ddlStore.DataBind()
        ddlStore.Items.Insert(0, New System.Web.UI.WebControls.ListItem("All", "-1"))

    End Sub
    Private Sub fillGVList()
        Dim sDate As String, eDate As String, FromDueDate As String, ToDueDate As String, InvID As String, POID As String, RecID As String, Item As String, Supplier As String, InvoiceNo As String = String.Empty
        Dim showItems As Integer = 0

        If (Me.txtFromDate.Text.Trim <> String.Empty) Then
            Try
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid From Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            sDate = String.Empty
        End If

        If (Me.txtFromDueDate.Text.Trim <> String.Empty) Then
            Try
                FromDueDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtFromDueDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid From Due Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            FromDueDate = String.Empty
        End If

        If (Me.txtToDate.Text.Trim <> String.Empty) Then
            Try
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtToDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid To Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            eDate = String.Empty
        End If

        If txtSentTo.Text = "" Then
            hdnSentTo.Value = ""
        End If


        If (Me.txtDueDate.Text.Trim <> String.Empty) Then
            Try
                ToDueDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtDueDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid To Due Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            ToDueDate = String.Empty
        End If

        InvID = IIf(Not String.IsNullOrEmpty(txtSalesTaxTransactionID.Text.Trim()), txtSalesTaxTransactionID.Text.Trim(), "-1")

        POID = IIf(Not String.IsNullOrEmpty(txtPOID.Text.Trim()), txtPOID.Text.Trim(), "-1")

        RecID = IIf(Not String.IsNullOrEmpty(txtReceiptID.Text.Trim()), txtReceiptID.Text.Trim(), "-1")

        Item = IIf(Not String.IsNullOrEmpty(txtItemID.Text.Trim()), txtItemID.Text.Trim(), "-1")

        Supplier = IIf(Not String.IsNullOrEmpty(txtSupplier.Text.Trim()), txtSupplier.Text.Trim(), "-1")

        InvoiceNo = IIf(Not String.IsNullOrEmpty(txtInvoiceNo.Text.Trim()), txtInvoiceNo.Text.Trim(), "-1")

        showItems = IIf(ChkShowArticles.Checked = True, 1, 0)

        Dim rst As Result = _objDataDetail.GetSalesTaxInvoiceReport(Convert.ToInt32(ViewState("startRowIndex").ToString()), InvID, POID, RecID, ddlProperty.SelectedValue, ddlItemGroup.SelectedValue, Item, Supplier, ddlPendingAction.SelectedValue, ddlLastApproved.SelectedValue, sDate, eDate, ViewState("Status"), User.Identity.Name, ddlStore.SelectedValue, showItems, FromDueDate, ToDueDate, InvoiceNo, hdnSentTo.Value)
        If CBool(rst.IsSuccessful) Then
            If rst.ResultSet.Tables.Count = 0 Or rst.ResultSet.Tables(0).Rows.Count = 0 Then
                gvList.DataSource = Nothing
                gvList.DataBind()
                Return
            End If
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            ViewState("TotalRows") = rst.ResultSet.Tables(0).Rows(0)("COUNT")
            'rst.ResultSet.Tables(1).Rows.Clear()

            If Convert.ToInt32(ViewState("currentPageNumber")) = 0 Then
                ViewState("currentPageNumber") = 1
            End If
            setPages()

            If ChkShowArticles.Checked = True Then
                Me.gvList.Columns(9).Visible = False
                Me.gvList.Columns(12).Visible = True
                Me.gvList.Columns(13).Visible = True
                Me.gvList.Columns(14).Visible = True
                Me.gvList.Columns(15).Visible = True
                Me.gvList.Columns(16).Visible = True
                Me.gvList.Columns(17).Visible = True
            Else
                Me.gvList.Columns(9).Visible = True
                Me.gvList.Columns(12).Visible = False
                Me.gvList.Columns(13).Visible = False
                Me.gvList.Columns(14).Visible = False
                Me.gvList.Columns(15).Visible = False
                Me.gvList.Columns(16).Visible = False
                Me.gvList.Columns(17).Visible = False
            End If

            Me.gvList.Visible = True
            Me.gvList.DataSource = rst.ResultSet.Tables(0)
            Me.gvList.DataBind()

            Me.LblError.Text = ""
        Else
            Me.LblError.Visible = True
            Me.LblError.Text = rst.Message.ToString()
        End If
    End Sub
    Private Function CalculateTotalPages(totalrows As Double) As Integer
        Return Convert.ToInt32(Math.Ceiling(totalrows / pageSize))
    End Function
    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState("TotalRows"))).ToString()
            lblCurrentPage.Text = (If(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString()))

            If Int32.Parse(lblCurrentPage.Text) = 0 Or Int32.Parse(lbltotalPages.Text) = 0 Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If Convert.ToInt32(ViewState("currentPageNumber")) = 1 Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False

                    If Integer.Parse(lbltotalPages.Text) > 0 Then
                        Me.btnNext.Enabled = True
                        Me.btnLast.Enabled = True
                    Else
                        Me.btnNext.Enabled = False
                        Me.btnLast.Enabled = False
                    End If
                Else
                    btnPrevious.Enabled = True

                    btnFirst.Enabled = True
                End If

                If Convert.ToInt32(ViewState("currentPageNumber")) = Integer.Parse(lbltotalPages.Text) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If
            End If
        Catch ex As Exception
            LblError.Text = ex.ToString()
        End Try
    End Sub
#End Region

#Region " Events "
    Protected Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        pageSize = Convert.ToInt32(pageSize)
        _objDataDetail = New SalesTaxInvoiceBusinessObject()
        CBO = New PurchaseRequestReportBAL()
        If Not Page.IsPostBack Then

            If UserRights Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
                If CBool(rst.IsSuccessful) Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        UserRights = rst.ResultSet.Tables(0)
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("~/default.aspx", True)
                    End If
                End If
            End If

            'If UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") = False Then
            '    Response.Redirect("~/default.aspx", True)
            'End If

            If UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") = True Then
                ViewState("Status") = 1
            Else
                ViewState("Status") = 0
            End If

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0
            '  this.fillGVList();
            LoadStartUpData()
        End If
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As EventArgs)
        pageSize = Convert.ToInt32(pageSize)
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0
        Me.fillGVList()
    End Sub
    Protected Sub ChangePage(sender As Object, e As CommandEventArgs)
        Select Case e.CommandName
            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0

                Exit Select
            Case "Previous"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
                ViewState("startRowIndex") = Convert.ToInt32(ViewState("startRowIndex")) - pageSize

                Exit Select
            Case "Next"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
                ViewState("startRowIndex") = Convert.ToInt32(ViewState("startRowIndex")) + pageSize

                Exit Select
            Case "Last"
                ViewState("startRowIndex") = pageSize * (Int32.Parse(lbltotalPages.Text) - 1)
                ViewState("currentPageNumber") = lbltotalPages.Text
                Exit Select
        End Select

        Me.fillGVList()

    End Sub
    Protected Sub btnExcel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dt As New DataTable()
        Dim sDate As String, eDate As String, FromDueDate As String, ToDueDate As String, InvID As String, POID As String, RecID As String, Item As String, Supplier As String, InvoiceNo As String = String.Empty
        Dim showItems As Integer = 0

        If (Me.txtFromDate.Text.Trim <> String.Empty) Then
            Try
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid From Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            sDate = String.Empty
        End If

        If (Me.txtFromDueDate.Text.Trim <> String.Empty) Then
            Try
                FromDueDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtFromDueDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid From Due Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            FromDueDate = String.Empty
        End If

        If (Me.txtToDate.Text.Trim <> String.Empty) Then
            Try
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtToDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid To Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            eDate = String.Empty
        End If

        If (Me.txtDueDate.Text.Trim <> String.Empty) Then
            Try
                ToDueDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtDueDate.Text)).ToString
            Catch ex As Exception
                Me.LblError.Text = "Invalid To Due Date format!"
                Me.LblError.Visible = True
                Return
            End Try

        Else
            ToDueDate = String.Empty
        End If

        InvID = IIf(Not String.IsNullOrEmpty(txtSalesTaxTransactionID.Text.Trim()), txtSalesTaxTransactionID.Text.Trim(), "-1")

        POID = IIf(Not String.IsNullOrEmpty(txtPOID.Text.Trim()), txtPOID.Text.Trim(), "-1")

        RecID = IIf(Not String.IsNullOrEmpty(txtReceiptID.Text.Trim()), txtReceiptID.Text.Trim(), "-1")

        Item = IIf(Not String.IsNullOrEmpty(txtItemID.Text.Trim()), txtItemID.Text.Trim(), "-1")

        Supplier = IIf(Not String.IsNullOrEmpty(txtSupplier.Text.Trim()), txtSupplier.Text.Trim(), "-1")

        showItems = IIf(ChkShowArticles.Checked = True, 1, 0)

        InvoiceNo = IIf(Not String.IsNullOrEmpty(txtInvoiceNo.Text.Trim()), txtInvoiceNo.Text.Trim(), "-1")

        Dim rst As Result
        rst = _objDataDetail.GetSalesTaxInvoiceReportExcel(InvID, POID, RecID, ddlProperty.SelectedValue, ddlItemGroup.SelectedValue, Item, Supplier, ddlPendingAction.SelectedValue, ddlLastApproved.SelectedValue, sDate, eDate, ViewState("Status"), User.Identity.Name, showItems, ddlStore.SelectedValue, FromDueDate, ToDueDate, InvoiceNo, hdnSentTo.Value)
        If CBool(rst.IsSuccessful) Then
            If rst.ResultSet.Tables.Count = 0 Then
                Return
            End If
            dt = rst.ResultSet.Tables(0)
            If ChkShowArticles.Checked = True Then
                dt.Columns.Remove("Total Amount")
                dt.Columns.Remove("System_Activity_ID1")
                dt.Columns.Remove("System_Activity_ID")
                dt.Columns.Remove("Sent To")
            Else
                dt.Columns.Remove("Item / Article")
                dt.Columns.Remove("Quantity")
                dt.Columns.Remove("GST %")
                dt.Columns.Remove("Sent To")
                dt.Columns.Remove("GST Amount")
                dt.Columns.Remove("Unit Price")
                dt.Columns.Remove("Total Price")
                dt.Columns.Remove("System_Activity_ID1")
                dt.Columns.Remove("System_Activity_ID")
            End If

            If dt.Rows.Count = 0 AndAlso dt IsNot Nothing Then
                Return
            End If
            'if (gvList.Rows.Count == 0) return;
            Response.ClearContent()
            Response.Buffer = True
            Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "PaymentAdviceReport.xls"))
            Response.ContentType = "application/ms-excel"
            Dim sw As New StringWriter()
            Dim htw As New HtmlTextWriter(sw)
            'Change the Header Row back to white color
            Dim tab As String = ""
            For Each dc As DataColumn In dt.Columns
                Response.Write(tab + dc.ColumnName)
                tab = vbTab
            Next
            Response.Write(vbLf)
            Dim i As Integer
            For Each dr As DataRow In dt.Rows
                tab = String.Empty
                For i = 0 To dt.Columns.Count - 1
                    Response.Write(tab & dr(i).ToString())
                    tab = vbTab
                Next
                Response.Write(vbLf)
            Next
            Response.Write(sw.ToString())
            Response.[End]()

            Me.LblError.Text = ""
        Else
            Me.LblError.Visible = True
            Me.LblError.Text = rst.Message.ToString()
        End If
    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(control As Control)
        ' Verifies that the control is rendered 
    End Sub
    Protected Sub btnSendSupplierRep_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim rst As Result
        rst = New Result() '_objDataDetail.GetSalesTaxInvoiceReportExcel(txtSalesTaxTransactionID.Text, 0, 1, User.Identity.Name)
        Dim dt As DataTable
        If rst.ResultSet.Tables.Count > 0 Then
            dt = rst.ResultSet.Tables(0)
            dt.DefaultView.Sort = "Supplier_ID"
            dt = dt.DefaultView.ToTable()
            Dim LstSupplierID As List(Of Long) = (From u In dt.AsEnumerable()
                                                  Select u.Field(Of Long)("Supplier_ID")).Distinct().ToList()
            For Each Supplier_ID As Long In LstSupplierID
                Dim ascasv As Long = Supplier_ID
                ConvertDatatabletoExcel(Supplier_ID, dt)
            Next
        End If
        ''TransmitFile()
    End Sub
    Public Function Serialize(transformObject As Object) As XmlElement
        Dim serializedElement As XmlElement = Nothing
        Try
            Dim memStream As New MemoryStream()
            Dim ns As XmlSerializerNamespaces = New XmlSerializerNamespaces()
            ns.Add("", "")


            Dim serializer As New XmlSerializer(transformObject.[GetType]())
            serializer.Serialize(memStream, transformObject, ns)
            memStream.Position = 0
            Dim xmlDoc As New XmlDocument()
            xmlDoc.Load(memStream)
            serializedElement = xmlDoc.DocumentElement

        Catch SerializeException As Exception
        End Try
        Return serializedElement
    End Function
    Private Function ConvertDatatabletoExcel(ByVal SupplierID As Long, ByVal dt As DataTable) As String

        Dim results = From myRow In dt.AsEnumerable() Where myRow.Field(Of Long)("Supplier_ID") = SupplierID Select myRow
        Dim Newdt As DataTable = New DataTable()
        Newdt = results.CopyToDataTable()
        Newdt.TableName = "Table"
        Dim SupplierName As String = Regex.Replace(Newdt.Rows(0)("Supplier Name").ToString(), "[^A-Za-z0-9]", "")

        If Newdt.Rows.Count = 1 Then
            Newdt.Rows.Add(Newdt.NewRow())
        End If

        'Dim xDoc As XmlDocument = New XmlDocument()
        'xDoc.LoadXml(Newdt.WriteXml(SupplierName))
        'xDoc.Save(Server.MapPath("~/Invoicing/" + SupplierName + " .xls"))
        Dim FileNameAndPath As String = Server.MapPath("~/Invoicing/WeeklySupplierReport/" + SupplierName + " .xls")
        Newdt.WriteXml(FileNameAndPath)
        Dim SupplierEmail, Subject As String
        Dim MailBody(7) As String
        SupplierEmail = Newdt.Rows(0)("Supplier_Email").ToString()
        Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Weekly Sales Tax Invoice Report"
        MailBody(0) = "Dear Supplier"
        MailBody(1) = "Please Find the above attachment for weekly sales tax invoice Report."
        Dim EmailFormating As EmailFormating = New EmailFormating
        EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 6, "", "", SupplierName)
        If File.Exists(FileNameAndPath) Then
            File.Delete(FileNameAndPath)
        End If

        'SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), "E", "S")

        'Newdt.WriteXml("d:/ " + SupplierName + " .xml")



        'Dim ds As DataSet = New DataSet()
        'ds.Tables.Add(Newdt)

        'If ds.Tables(0).Rows.Count = 1 Then
        '    ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
        'End If

        'Dim xE As XmlElement = CType(Serialize(ds), XmlElement)
        'Dim strXml As String = xE.OuterXml.ToString()
        'Dim xDoc As XmlDocument = New XmlDocument()
        'xDoc.LoadXml(strXml)
        ''xDoc.Save(Server.MapPath("XML\\myFile.xml"))
        ''xDoc.Save(Server.MapPath("D:/ " + SupplierName + " .xls"))
        'xDoc.Save(Server.MapPath("~/Invoicing/" + SupplierName + " .xls"))
        ''xDoc.Save(Server.MapPath("D:/myFile.xml "))

        ''Dim str As New MemoryStream()
        ''Newdt.WriteXml(str, True)
        ''str.Seek(0, SeekOrigin.Begin)
        ''Dim sr As New StreamReader(str)
        ''Dim xmlstr As String
        ''xmlstr = sr.ReadToEnd()

        ''Dim xmlDataDoc As XmlDocument = New XmlDocument()
        ''Dim xmlDataDoc As XmlDataDocument = New XmlDataDocument()
        ''Dim xt As XslTransform = New XslTransform()

        'Dim sw As StringWriter = New StringWriter()
        'Newdt.WriteXml(sw)
        'Dim s As String = sw.ToString()
        'Dim byteArray As Byte() = Encoding.UTF8.GetBytes(s)
        'Dim stream As MemoryStream = New MemoryStream(byteArray)
        'Dim reader As StreamReader = New StreamReader(stream)
        'Dim xRdr As XmlTextReader = New XmlTextReader(reader)
        'xmlDataDoc.Load(xRdr)

        ''xt.Load(xRdr, Nothing, Nothing)
        'xt.Transform(xmlDataDoc, Nothing, sw, Nothing)
        'Dim myWriter As StreamWriter = New StreamWriter("D:\Report.xls")
        'myWriter.Write(sw.ToString())
        'myWriter.Close()


        'Dim xtwWriter As XmlTextWriter = New XmlTextWriter("Excel", Encoding.UTF8)

        'Response.Clear()
        'Response.ClearHeaders()
        'Response.ClearContent()
        'Response.Charset = Encoding.UTF8.WebName
        'Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "PRStatusReport.xls"))
        'Response.AddHeader("Content-Type", "application/Excel")
        'Response.ContentType = "application/vnd.xlsx"

        'Dim sw As StringWriter = New StringWriter()
        'Dim htw As HtmlTextWriter = New HtmlTextWriter(sw)

        'Dim dg As DataGrid = New DataGrid()
        'dg.DataSource = dt
        'dg.DataBind()
        'dg.RenderControl(htw)
        ''Response.Write(sw.ToString())
        'dg.Dispose()
        'dt.Dispose()
        'Dim SaveLocation As String = Server.MapPath("D:/")
        'Dim fileName As String = "excel.xls"
        'Dim testFile = Path.Combine(SaveLocation, fileName)
        'Response.End()



        'using (StringWriter sw = new StringWriter())
        '{
        '    using (HtmlTextWriter htw = new HtmlTextWriter(sw)) 
        '    {
        '        // instantiate a datagrid
        '        DataGrid dg = new DataGrid();
        '        dg.DataSource = dt;
        '        dg.DataBind();
        '        dg.RenderControl(htw);
        '        Response.Write(sw.ToString());
        '        dg.Dispose();
        '        dt.Dispose();
        '        Response.End();
        '    }
        '}

        Return "sd"

    End Function
    Protected Sub ddlProperty_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim rstWarehouse As Result = CBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue))
        ddlStore.DataSource = rstWarehouse.ResultSet.Tables(0)
        ddlStore.DataTextField = "Warehouse_Name"
        ddlStore.DataValueField = "Warehouse_ID"
        ddlStore.DataBind()
        ddlStore.Items.Insert(0, New System.Web.UI.WebControls.ListItem("All", "-1"))

    End Sub
#End Region

#Region "WebServices"
    <System.Web.Script.Services.ScriptMethod(), _
     System.Web.Services.WebMethod()> _
    Public Shared Function GetUserList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)
        dt = CType(HttpContext.Current.Session("UserName"), DataTable)
        If (Not (dt) Is Nothing) Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = ("Supplier_Name LIKE  '%" _
                        + (prefixText + "%' "))
            dv.Sort = "Supplier_Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If (indx <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Supplier_Name").ToString, dvr("Supplier_ID").ToString))
                    indx = (indx + 1)
                End If

            Next
        End If

        Return suggestions.ToArray
    End Function

    <System.Web.Script.Services.ScriptMethod(), _
     System.Web.Services.WebMethod()> _
    Public Shared Function GetAllItemList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)
        dt = CType(HttpContext.Current.Session("ItemALL"), DataTable)
        If (Not (dt) Is Nothing) Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = ("Name like  '%" _
                        + (prefixText + ("%' OR Item_ID Like '%" _
                        + (prefixText + "%'"))))
            dv.Sort = "Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If (indx <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString() + " | " + dvr("Name").ToString(), dvr("Item_ID").ToString()))
                    indx = (indx + 1)
                End If

            Next
        End If

        Return suggestions.ToArray
    End Function
    'Added for Last Sent to filter (HA)
    <System.Web.Script.Services.ScriptMethod(), _
     System.Web.Services.WebMethod()> _
    Public Shared Function GetSentToList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)
        dt = CType(HttpContext.Current.Session("LastSentTo"), DataTable)
        If (Not (dt) Is Nothing) Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = ("Employee_Name like  '%" _
                        + (prefixText + ("%'")))
            dv.Sort = "Employee_Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If (indx <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Employee_ID").ToString() + " | " + dvr("Employee_Name").ToString(), dvr("Employee_Name").ToString()))
                    indx = (indx + 1)
                End If

            Next
        End If

        Return suggestions.ToArray
    End Function
#End Region

End Class
