<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQResponseView.aspx.cs" Inherits="RFQ_Transaction_RFQSupplierResponse" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style>
           #headerdata {
            border-radius: 1.4rem;
            background: none repeat scroll 0 0 #eff0f1;
           
            border-radius: 2.4%;
            padding:0.2% 1.5%;
            /* width: 100%; */
            margin-bottom: 2.5%;
               margin-top: 1%;
            width: max-content;
           
        }



    </style>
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
            <%--<asp:LinkButton ID="likBackButton" Text="Back" runat="server" />--%>
             <asp:LinkButton ID="likBackButton" style="color: #007dc5;" Text="Back"   runat="server" />
            <asp:HiddenField ID="hdnRFQID" runat="server" />
            <asp:HiddenField ID="hdnSupplierID" runat="server" />
            <asp:HiddenField ID="hdnEnvelopID" runat="server" />
            
             <div id="headerdata">
                    <asp:UpdatePanel runat="server">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td class="tdRight" style="padding-top: 1%">Property:
                                      <%--  <asp:Label ID="Label6" runat="server" Text="Property:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>
                                    </td>
                                    <%-- <td  >
                 
                  
                 </td>--%>
                                    <td class="tdLeft" style="padding-top: 1%">
                                        <asp:Label ID="lbproperty" runat="server" Text="PC KARACHI" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                                    </td>
                                       <td class="tdRight" style="padding-top: 2%;padding-left: 20%;">Project:
                                  <%--      <asp:Label ID="Label7" runat="server" Text="Project:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>


                                    </td>
                                    <td class="tdLeft" style="padding-top: 2%;">
                                        <asp:Label ID="lbproject" runat="server" Text="" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight" style="padding-top: 1%;">RFQ ID:
                                       <%-- <asp:Label ID="Label3" runat="server" Text="RFQ ID:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                                    </td>
                                    <td class="tdLeft" style="padding-top: 1%;">
                                        <asp:Label ID="lbrfqid" runat="server" Text="HHL0000000555115" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>

                                    </td>
                                 

                                      <td class="tdRight" style="padding-top: 2%; ">Status:
                                      <%--  <asp:Label ID="Label9" runat="server" Text="Status:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                                    </td>
                                    <td class="tdLeft" style="padding-top: 2%;">
                                        <asp:Label ID="lblStatus" runat="server" Text="Running" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>

                                        <asp:HiddenField ID="hdnStatus" runat="server" />
                                    </td>



                                </tr>

                                <tr>
                                    <td class="tdRight" style="padding-top: 1%;">RFQ Title:
                                  <%--      <asp:Label ID="Label4" runat="server" Text="RFQ Title:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>


                                    </td>
                                    <td class="tdLeft" style="padding-top: 1%;">
                                        <asp:Label ID="lbrfqtitle" runat="server" Text="Chair" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                                    </td>
                                  

                                     <td class="tdRight" style="padding-top: 2%;">Supplier Name:
                                      <%--  <asp:Label ID="Label9" runat="server" Text="Status:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                                    </td>
                                    <td class="tdLeft" style="padding-top:2%;">
                                        <asp:Label ID="lblsuppliername" runat="server" Text="everfine" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>

                                 
                                    </td>
                                </tr>

                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>



                </div>
            <div id="divSupplierResponse" runat="server">
                <%--<div id="divQualificationResponse" visible="false" runat="server">
                    <ajaxToolkit:CollapsiblePanelExtender ID="cpeQualificationResponse" runat="server" CollapseControlID="pnAddtionalHeaderQualificationResponse"
                        ExpandControlID="pnAddtionalHeaderQualificationResponse" TargetControlID="pnAdditional1QualificationResponse"
                        ImageControlID="imgAdditional1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pnAddtionalHeaderQualificationResponse" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgAdditional1" runat="server" ImageAlign="AbsMiddle" />
                            <b><u>Qualification
                            </u></b>
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnAdditional1QualificationResponse" runat="server">
                        <asp:Button ID="btnQualificationEditResponse" OnClick="btnQualificationEditResponse_Click" runat="server" Text="Edit Response"></asp:Button>
                        <br />
                        <br />
                        <asp:Repeater ID="repSupplierQualificationResponse" runat="server">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value="False" />
                                <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                <asp:GridView ID="gvSupplierQualificationResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                    <Columns>
                                        <asp:BoundField DataField="Question" HeaderText="Question" />
                                        <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                        <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />
                                        <asp:BoundField DataField="Response" HeaderText="Response" />
                                    </Columns>
                                </asp:GridView>
                            </ItemTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </div>
                <div id="divTechnicalResponse" visible="false" runat="server">
                    <ajaxToolkit:CollapsiblePanelExtender ID="cpeTechnicalResponse" runat="server" CollapseControlID="pnAddtionalHeaderTechnicalResponse"
                        ExpandControlID="pnAddtionalHeaderTechnicalResponse" TargetControlID="pnAdditional1TechnicalResponse"
                        ImageControlID="imgAdditional2" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pnAddtionalHeaderTechnicalResponse" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgAdditional2" runat="server" ImageAlign="AbsMiddle" />
                            <b><u>Technical
                            </u></b>
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnAdditional1TechnicalResponse" runat="server">
                        <asp:Button ID="btnTechnicalEditResponse" OnClick="btnTechnicalEditResponse_Click" runat="server" Text="Edit Response"></asp:Button>
                        <br />
                        <br />
                        <asp:Repeater ID="repSupplierTechnicalResponse" runat="server">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value="False" />
                                <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                <asp:GridView ID="gvSupplierTechnicalResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                    <Columns>
                                        <asp:BoundField DataField="Question" HeaderText="Question" />
                                        <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                        <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />
                                        <asp:BoundField DataField="Response" HeaderText="Response" />
                                    </Columns>
                                </asp:GridView>
                            </ItemTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </div>--%>
                
                <div id="divTechanicalResponse" runat="server">
                     <ajaxToolkit:CollapsiblePanelExtender ID="cpeTechanicalResponse" runat="server" CollapseControlID="pnAddtionalHeaderTechanicalResponse"
                        ExpandControlID="pnAddtionalHeaderTechanicalResponse" TargetControlID="pnAdditional1Techanicalesponse"
                        ImageControlID="imgTechanicalResponse" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>

                     <asp:Panel ID="pnAddtionalHeaderTechanicalResponse" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgTechanicalResponse" runat="server" ImageAlign="AbsMiddle" />
                            <b><u>Technical Envelope
                            </u></b>
                        </p>
                    </asp:Panel>
                     <asp:Panel ID="pnAdditional1Techanicalesponse" runat="server">
                           <br />
                           <br />
                           <asp:Repeater ID="repSupplierTechanicalResponse" runat="server">
                                 <ItemTemplate>
                                        <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                      <%-- <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                .
                                <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>--%>
                                         <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                     <br />
                           <br />
                            
                                          <asp:GridView ID="gvSupplierTechanicalResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                    <Columns>
                                        <asp:BoundField DataField="Question" HeaderText="Question" />
                                        <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                        <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                        <asp:BoundField DataField="Response" HeaderText="Response" />
                                    </Columns>
                                </asp:GridView>
                                              <br />
                           <br />
                                     </ItemTemplate>

                               </asp:Repeater>
                         </asp:Panel>
                    </div>

                <div id="divCommercialResponse" runat="server">
                    <ajaxToolkit:CollapsiblePanelExtender ID="cpeCommercialResponse" runat="server" CollapseControlID="pnAddtionalHeaderCommercialResponse"
                        ExpandControlID="pnAddtionalHeaderCommercialResponse" TargetControlID="pnAdditional1CommercialResponse"
                        ImageControlID="imgCommercialResponse" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pnAddtionalHeaderCommercialResponse" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgCommercialResponse" runat="server" ImageAlign="AbsMiddle" />
                            <b><u>Commercial Envelope
                            </u></b>
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnAdditional1CommercialResponse" runat="server">
                        <asp:Repeater ID="repSupplierCommercialResponse" runat="server">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value='<%# Eval("IsPriceSection").ToString() %>' />
                               <%-- <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                .
                                <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>--%>
                                        <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                         <br />
                          
                                <asp:GridView ID="gvSupplierCommercialResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                    <Columns>
                                        <asp:BoundField DataField="Question" HeaderText="Question" />
                                        <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                        <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                        <asp:BoundField DataField="Response" HeaderText="Response" />
                                    </Columns>
                                </asp:GridView>
                          
                                <asp:GridView ID="gvSupplierCommercialItemResponse" Visible="false" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                    <Columns>
                                         <asp:BoundField DataField="Sequence_No" HeaderText="Sr No." />
                                        <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                                        <asp:BoundField DataField="Item_Description" HeaderText="Item Description" />
                                        <asp:BoundField DataField="Units_Of_Measurement" HeaderText="UoM" />
                                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,##0.##}" />
                               
                                        <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" DataFormatString="{0:###,##0.00}" />
                                          <asp:BoundField DataField="Alternate_price" HeaderText="Alternate Price" DataFormatString="{0:###,##0.00}" />
                                         <asp:BoundField DataField="Additional_Cost" HeaderText="Additional Cost" DataFormatString="{0:###,##0.00}" />
                                       
                                       <asp:BoundField DataField="totalPrice" HeaderText="Total Price" DataFormatString="{0:###,##0.00}" />
                                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                    </Columns>
                                </asp:GridView>
                                               <br />
                           <br />
                            </ItemTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

