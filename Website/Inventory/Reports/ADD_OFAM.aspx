<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="ADD_OFAM.aspx.cs" Inherits="ADD_OFAM" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
     <script type="text/javascript">
         function Check_Click(objRef) {
             //Get the Row based on checkbox
             var row = objRef.parentNode.parentNode;
             var GridView = row.parentNode;

             //Get all input elements in Gridview
             var inputList = GridView.getElementsByTagName("input");
             for (var i = 0; i < inputList.length; i++) {
                 //The First element is the Header Checkbox
                 var headerCheckBox = inputList[0];
                 //Based on all or none checkboxes
                 //are checked check/uncheck Header Checkbox
                 var checked = true;
                 if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                     if (!inputList[i].checked) {
                         checked = false;
                         break;
                     }
                 }
             }
             headerCheckBox.checked = checked;

         }

         function checkAll(objRef) {
             var GridView = objRef.parentNode.parentNode.parentNode;
             var inputList = GridView.getElementsByTagName("input");
             for (var i = 0; i < inputList.length; i++) {
                 //Get the Cell To find out ColumnIndex
                 var row = inputList[i].parentNode.parentNode;
                 if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                     if (objRef.checked) {
                         inputList[i].checked = true;
                     }
                     else
                     {
                         if (row.rowIndex % 2 == 0) {
                             //Alternating Row Color
                             //row.style.backgroundColor = "#C2D69B";
                         }
                         else {
                             //row.style.backgroundColor = "white";
                         }
                         inputList[i].checked = false;
                     }
                 }
             }
         }
    </script>
    <div class="content-header">
        <p>
            Add In OFAMS</p>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
            <tr>
            <td><asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label> </td>
            </tr>
                 <tr style="vertical-align: baseline;">
                     <td class="tdRight" style="width: 100px">Invoice ID &nbsp;</td>
                    <td class="tdLeft" style="width: 270px">
                        <asp:TextBox ID="txtInvoiceSearch" runat="server"></asp:TextBox>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnAddInOFAMS" runat="server" Text="Add in OFAMS" onclick="btnAddInOFAMS_Click" />

                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80" Height="23" Style="display:inline;float:right;" OnClick="btnExcel_Click" ToolTip="Export to Excel" />

                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" SkinID="WithOutPaging" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal" >
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Invoice ID">
                            <ItemTemplate>
                                <asp:Literal ID="litInvoiceID" runat="server" Text='<% #Eval("Transaction_ID")%>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Purchase Order ID">
                            <ItemTemplate>
                                <asp:Literal ID="litPOTransactionID"  runat="server" Text='<% #Eval("PO_Transaction_ID") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Supplier">
                            <ItemTemplate>
                                <asp:Literal ID="litSupplierName"  runat="server" Text='<% #Eval("Supplier_Name") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Issue ID">
                            <ItemTemplate>
                                <asp:Literal ID="litIssueTransactionID"  runat="server" Text='<% #Eval("Issue_Transaction_ID") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Issue Detail ID">
                            <ItemTemplate>
                                <asp:Literal ID="litIssueDetailID"  runat="server" Text='<% #Eval("Issue_Detail_ID") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Item ID">
                            <ItemTemplate>
                                <asp:Literal ID="litItemID"  runat="server" Text='<% #Eval("Item_ID") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Item Description">
                            <ItemTemplate>
                                <asp:Literal ID="litItemDescription"  runat="server" Text='<% #Eval("Item_Description") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Major">
                            <ItemTemplate>
                                <asp:Literal ID="litMajor"  runat="server" Text='<% #Eval("Major") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Minor">
                            <ItemTemplate>
                                <asp:Literal ID="litMinor"  runat="server" Text='<% #Eval("Minor") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sub Minor">
                            <ItemTemplate>
                                <asp:Literal ID="litSubMinor"  runat="server" Text='<% #Eval("Sub_Minor") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Unit Price">
                            <ItemTemplate>
                                <asp:Literal ID="litUnitPrice"  runat="server" Text='<% #Eval("Unit_Price","{0:###,###}") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delivery Date">
                            <ItemTemplate>
                                <asp:Literal ID="litDeliveryDate"  runat="server" Text='<% #Eval("Delivery_Date") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Branch Code">
                            <ItemTemplate>
                                <asp:Literal ID="litBranchCode"  runat="server" Text='<% #Eval("Branch_Code") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee ID">
                            <ItemTemplate>
                                <asp:Literal ID="litEmployeeID"  runat="server" Text='<% #Eval("Employee_ID") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CRC Region">
                            <ItemTemplate>
                                <asp:Literal ID="litCRCRegion"  runat="server" Text='<% #Eval("CRC_Region") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CRC Business">
                            <ItemTemplate>
                                <asp:Literal ID="litCRCBusiness"  runat="server" Text='<% #Eval("CRC_Business") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="CRC Department">
                            <ItemTemplate>
                                <asp:Literal ID="litCRCDepartment"  runat="server" Text='<% #Eval("CRC_Department") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity">
                            <ItemTemplate>
                                <asp:Literal ID="litQuantity"  runat="server" Text='<% #Eval("Quantity","{0:###,###}") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Serial No.">
                            <ItemTemplate>
                                <asp:Literal ID="litSerialNo" runat="server" Text='<% #Eval("Serial_No") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="User ID">
                            <ItemTemplate>
                                <asp:Literal ID="litUserID" runat="server" Text='<% #Eval("User_ID") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="User Name">
                            <ItemTemplate>
                                <asp:Literal ID="litUserName" runat="server" Text='<% #Eval("User_Name") %>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Error">
                            <ItemTemplate>
                                <asp:Literal ID="litError" runat="server" ></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>





                        <%--<asp:BoundField DataField="PO_Transaction_ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier Name"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Issue_Transaction_ID" HeaderText="Issue ID" ></asp:BoundField>--%>                        
                        <%--<asp:BoundField DataField="Issue_Detail_ID" HeaderText="Issue Detail ID"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Item_ID" HeaderText="Item ID"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Item_Description" HeaderText="Item Description"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Major" HeaderText="Major"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Minor" HeaderText="Minor"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Sub_Minor" HeaderText="Sub Minor"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" DataFormatString="{0:###,##0.##}"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Delivery_Date" HeaderText="Delivery Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Branch_Code" HeaderText="Branch Code"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Employee_ID" HeaderText="Employee ID"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="CRC_Region" HeaderText="CRC Region"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="CRC_Business" HeaderText="CRC Business"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="CRC_Department" HeaderText="CRC Department"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,###}" ></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Serial_No" HeaderText="Serial No."></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="User_Name" HeaderText="User Name"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Capex_Ref_No" HeaderText="Capex_Ref_No"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Capex_Ref_No" HeaderText="Capex Ref No"></asp:BoundFeild>
                    --%></Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>    
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
