<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQSupplierResponse.aspx.cs" Inherits="RFQ_Transaction_RFQSupplierResponse" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
 
    <table>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel15" runat="server">
        <ContentTemplate>
            <%--<a id="BackButton" href='RFQ.aspx?RFQID=<%hdnRFQID.Value.ToString();%>' >Back</a>--%>
           
            <br />
            <br />
            <asp:HiddenField ID="hdnRFQID" runat="server" />
            <asp:HiddenField ID="hdnEnvelopID" runat="server" />
            <div id="divSupplierResponse" runat="server">
                <table align="Center">
                    <tr>
                        <td> 
                             <asp:Button ID="BtnSupplierSubmitResponse" style="width: 90px;" OnClick="BtnSupplierSubmitResponse_Click" runat="server" Text="Save"></asp:Button>
                        </td>
                        <td>
                             <asp:Button ID="likBackButton" style="width: 90px;"  runat="server" Text="Back"></asp:Button>
                        </td>
                    </tr>

                </table>
               
                <br />
                <br />
                <asp:Repeater ID="repSupplierResponse" runat="server">
                    <ItemTemplate>
                        <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                        <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value='<%# Eval("IsPriceSection").ToString() %>' />
                        <%--<asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                        <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                             <asp:Literal ID="Literal1" runat="server" Text='<%# Eval("Section_Type").ToString() %>'></asp:Literal>--%>
                        <p class="p" style="cursor: pointer;">
                                                        <asp:Image ID="imgCommercialResponse" runat="server" ImageAlign="AbsMiddle" />
                                                        <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                                      
                                                    </p>
                        <asp:GridView ID="gvSupplierResponse" runat="server" Width="100%"  DataKeyNames="RFQ_Supplier_Question_Response_Detail_ID,RFQ_Question_Detail_ID"
                            AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                            <Columns>
                                <asp:BoundField DataField="Question" HeaderText="Question" />
                                <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                <asp:TemplateField HeaderText="Response" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSupplierResponse" Style="width:70%;"  Text='<%# Eval("Response").ToString() %>' TextMode="MultiLine" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:GridView ID="gvSupplierItemResponse" ShowFooter="true" OnRowDataBound="gvSupplierItemResponse_RowDataBound" OnRowCommand="gvSupplierItemResponse_RowCommand"  DataKeyNames="RFQ_Supplier_Item_Response_Detail_ID,RFQ_ITEM_DETAIL_ID" Visible="false" runat="server" Width="100%" EmptyDataText="No Data Found!"
                            AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                            <Columns>
                                <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                                <asp:BoundField DataField="Item_Description" HeaderText="Item Description" ItemStyle-Width="35%" />
                                   <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,##0.##}"  />
                                <asp:BoundField DataField="Units_Of_Measurement" HeaderText="UoM" />
                             
                                <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence No" />--%>
                                <asp:TemplateField HeaderText="Quantity1" Visible="false">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtquantity" style="width: 49%; text-align:right;"  CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Unitprice"   Text='<%#   Eval("Unit_Price") != DBNull.Value ? Convert.ToDecimal(Eval("Unit_Price")).ToString("###,##0.##") : "" %>' runat="server"></asp:TextBox>
                                       
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Unit Price">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtUnitPrice" OnTextChanged="txtUnitPrice_TextChanged" style="width: 49%; text-align:right;" AutoPostBack="true" CausesValidation="true" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Unitprice"   Text='<%#   Eval("Unit_Price") != DBNull.Value ? Convert.ToDecimal(Eval("Unit_Price")).ToString("###,##0.##") : "" %>' runat="server"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftbUnitPrice"  runat="server" ValidChars="1234567890" TargetControlID="txtUnitPrice">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Unit Price"  ItemStyle-Width="5%">
                                            <ItemTemplate>
                                                 <asp:UpdatePanel runat="server" ID="UpId" UpdateMode="Conditional" ChildrenAsTriggers="true">
                                                     <ContentTemplate>
                                                         <asp:TextBox ID="txtUnitPrice" runat="server"  style="width: 100%; text-align:right;" Text='<%#   Eval("Unit_Price") != DBNull.Value ? Convert.ToDecimal(Eval("Unit_Price")).ToString("###,##0.00") : "" %>' OnTextChanged="txtUnitPrice_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                     <asp:FilteredTextBoxExtender ID="ftbUnitPrice" runat="server" ValidChars="1234567890." TargetControlID="txtUnitPrice"></asp:FilteredTextBoxExtender>
                                                            </ContentTemplate>
    
                                                     </asp:UpdatePanel>
    

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="Alternate Price" ItemStyle-Width="10%">
                                            <ItemTemplate>
                                                 <asp:UpdatePanel runat="server" ID="UpIdAlternate" UpdateMode="Conditional" ChildrenAsTriggers="true">
                                                     <ContentTemplate>
                                                         <asp:TextBox ID="txtalternateprice" runat="server"  style="width: 80%; text-align:right;" Text='<%#   Eval("Alternate_price") != DBNull.Value ? Convert.ToDecimal(Eval("Alternate_price")).ToString("###,##0.00") : "" %>'  AutoPostBack="true"></asp:TextBox>
                                                     <asp:FilteredTextBoxExtender ID="ftbalternateprice" runat="server" ValidChars="1234567890." TargetControlID="txtalternateprice"></asp:FilteredTextBoxExtender>
                                                            </ContentTemplate>
    
                                                     </asp:UpdatePanel>
    

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="Additional Cost" ItemStyle-Width="10%" >
                                            <ItemTemplate>
                                                 <asp:UpdatePanel runat="server" ID="UpIdAdditional" UpdateMode="Conditional" ChildrenAsTriggers="true">
                                                     <ContentTemplate>
                                                         <asp:TextBox ID="txtadditionalcost" runat="server"  style="width: 100%; text-align:right;" Text='<%#   Eval("Additional_Cost") != DBNull.Value ? Convert.ToDecimal(Eval("Additional_Cost")).ToString("###,##0.00") : "" %>' OnTextChanged="txtadditionalcost_TextChanged"  AutoPostBack="true"></asp:TextBox>
                                                     <asp:FilteredTextBoxExtender ID="ftbadditionalcost" runat="server" ValidChars="1234567890." TargetControlID="txtadditionalcost"></asp:FilteredTextBoxExtender>
                                                            </ContentTemplate>
    
                                                     </asp:UpdatePanel>
    

                                                </ItemTemplate>
                                            </asp:TemplateField>












                                <asp:TemplateField HeaderText="Total Price"   ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTotal" style="width: 100%; text-align:right;"  Enabled="false" Text='<%#   Eval("totalPrice") != DBNull.Value ? Convert.ToDecimal(Eval("totalPrice")).ToString("###,##0.00") : "" %>'  runat="server"></asp:TextBox>
                                       
                                    </ItemTemplate>

                                    <FooterTemplate>
				                    <div style="text-align: center;">
                                        <asp:Label ID="Label1" runat="server" Text="Grand Total"  Font-Bold=true  />
			                        	<asp:Label ID="lblTotalqty" runat="server"   Font-Bold=true  />
				                    </div>
			                        </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Comments" ItemStyle-Width="20%">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRemarks" Style="width: 100%;"  TextMode="MultiLine" Text='<%# Eval("Remarks").ToString() %>' runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <div id="Attachment">
                <asp:GridView ID="gvSupplierAttachment" runat="server" Width="100%" EmptyDataText="" 
                            ShowFooter="true" DataKeyNames="RFQ_Supplier_Attachment_Detail_ID" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" OnRowCommand="gvAttachmentDetail_RowCommand"
                            OnRowDeleting="gvAttachmentDetail_RowDeleting">
                            <Columns>
                                <asp:TemplateField>
                                    <FooterTemplate>
                                        <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add"
                                            ValidationGroup="Attachment"></asp:LinkButton>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnAttachmentDel" Text="Delete" runat="server" CommandName="Delete"
                                            ValidationGroup="Attachment"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ID" Visible="false">
                                    <ItemTemplate>
                                        <%#Eval("RFQ_Supplier_Attachment_Detail_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Attachment">
                                    <FooterTemplate>
                                        <asp:FileUpload ID="fuAttachmentAdd" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                            CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"/RFQAttachment/SupplierAttachment/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                            Target="_blank">View</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>

                                <asp:TemplateField HeaderText="Attachment Comments">
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtAttachmentCommentsAdd"  runat="server" />
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <%#Eval("Comments")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
            </div>
    
</asp:Content>

