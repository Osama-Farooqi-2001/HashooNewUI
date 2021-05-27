<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemTransactionHistoryReportAll.aspx.vb" Inherits="WebInventory_ItemHistoryReportAll" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            if (args.get_error() != undefined) {
                args.set_errorHandled(true);
            }
        }
    </script>

    <asp:UpdatePanel ID="updtItemTransactionHistory" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Item Transaction History Report</p>
            </div>

            <table class="tbl-content" style="padding-top: -26px;" border="0">
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lblerror" runat="server" CssClass="Error" ForeColor="Red"></asp:Label>
                    </td>
                </tr>

                <tr>

                    <td class="tdRight">Property <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Transaction
                    </td>
                    <td class="tdLeft" style="width: 160px">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTransaction" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    
                    <td class="tdRight">From Date <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" ValidationGroup="ItemTransHistory" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="error" ValidationGroup="ItemTransHistory"
                                    ErrorMessage="From date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtFromDate"
                                    EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvReceiveDate" runat="server" CssClass="error" ErrorMessage="From Date is required!" ValidationGroup="ItemTransHistory"
                                    SetFocusOnError="true" Display="Dynamic" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Trans Type
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlFormID" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlRootCategoryID" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    
                    
                    <td class="tdRight">To Date <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" ValidationGroup="ItemTransHistory" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RegularExpressionValidator ID="revReceiveDate" runat="server" CssClass="error" ValidationGroup="ItemTransHistory"
                                    ErrorMessage="To date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtToDate"
                                    EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="error" ErrorMessage="To Date is required!"
                                    ValidationGroup="ItemTransHistory" SetFocusOnError="true" Display="Dynamic" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <%--     <td class="tdRight">
                        Particular
                    </td>
                    <td class="tdLeft">
                        <table width="80px">
                            <tr>
                                <td>
                                     <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                     <ContentTemplate>
                                    <asp:DropDownList ID="ddlOriginType" runat="server" AutoPostBack="True">
                                    </asp:DropDownList>
                                       </ContentTemplate>
                                     </asp:UpdatePanel>
                                </td>
                                <td>
                                     <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                    <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="True">
                                    </asp:DropDownList>
                                       </ContentTemplate>
                                     </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                   
                    <td class="tdRight">
                        PHF ID
                    </td>
                    <td class="tdLeft">
                      <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPHFRef" runat="server" ></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    --%>

                    <td class="tdRight">Item / Article Name<span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItem" runat="server" ValidationGroup="ItemTransHistory"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" ServiceMethod="GetItemList"
                                    TargetControlID="txtItem" CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="True">
                                </asp:AutoCompleteExtender>
                                <asp:RequiredFieldValidator ID="rfvPHFRef" runat="server" CssClass="error" ErrorMessage="Item/Article Name is required." ValidationGroup="ItemTransHistory"
                                    ControlToValidate="txtItem" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div id="AutoCompleteMyElement">
                        </div>
                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                    </td>

                    <td class="tdRight">Serial No.
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSerialNo" runat="server" MaxLength="30"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>                    

                    <td class="tdRight">Store
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Segment
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSegment" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Literal ID="litUnIssueItem" runat="server" Visible="false" Text="Un Issue Item"></asp:Literal>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="chkUnIssueItem" Visible="false" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnView" AccessKey="S" runat="server" Text="View" ValidationGroup="ItemTransHistory"></asp:Button>
                            </ContentTemplate>

                        </asp:UpdatePanel>
                        <td>
                            <asp:ImageButton runat="server" ID="ibtnExport" CausesValidation="false"
                                OnClick="ibtnExport_Click" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80px" Height="23px" Style="margin-left: 15px;" AccessKey="E" />
                        </td>
                        <%--                        <asp:ImageButton ID="btnPDF" runat="server" CausesValidation="false"  OnClick="btnPDF_Click" ImageUrl="~/App_Themes/Main/img/pdf.png"  Style="width: 26px; height: 26px;" ToolTip="PDF"  />
                        --%>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">

                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" runat="server" ShowFooter="true" SkinID="WithOutPaging">
                    <Columns>


                        <%-- <asp:TemplateField HeaderText="Iss Trans ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                              
                                <a href="../transactions/issue.aspx?TransactionID=<%#Container.DataItem(1)%>&FormID=<%#Container.DataItem(3)%>"
                                    target="_blank">
                                    <!-- <%#Container.DataItem(1)%> 1 is Column Index of Issue Trans, due to problem in Design Mode, if use Column Name-->
                                    <%# Container.DataItem(1) %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Receipt ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <a href="../transactions/receipt.aspx?OperationMode=Edit&TransactionID=<%#Container.DataItem(0)%>&FormID=<%#Container.DataItem(3)%>"
                                    target="_blank">
                                    <!-- <%#Container.DataItem(0)%> 0 is Column Index of Receipt Trans, due to problem in Design Mode, if use Column Name-->
                                    <%# Container.DataItem(0) %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Issue ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>

                                <a href="../transactions/issue.aspx?OperationMode=Edit&TransactionID=<%#Container.DataItem(1)%>&FormID=<%#Container.DataItem(3)%>"
                                    target="_blank">
                                    <!-- <%#Container.DataItem(1)%> 1 is Column Index of Issue Trans, due to problem in Design Mode, if use Column Name-->
                                    <%# Container.DataItem(1) %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField ReadOnly="True" DataField="Branch_Name" HeaderText="Property" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />

                        <asp:BoundField ReadOnly="True" DataField="Date" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Document" HeaderText="Trans Name" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="ID" HeaderText="Origin" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Segment" HeaderText="Segment" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Meal_Type" HeaderText="Meal Type" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <%--  <asp:BoundField ReadOnly="True" DataField="From_Site_Name" HeaderText="Site" ItemStyle-Wrap="false"  HeaderStyle-Wrap="false" />--%>
                        <asp:BoundField ReadOnly="True" DataField="Item_Name" HeaderText="Item / Article Name" ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Serial_No" HeaderText="Serial No." ItemStyle-Wrap="false"
                            HeaderStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Rec Qty / Store Return Qty" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Rec_Quantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("RecQtyTotal"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iss Qty / Purchase Return Qty" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Iss_Quantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("IssQtyTotal"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ReadOnly="True" DataField="Unit_Price" HeaderText="Unit Price" HtmlEncode="False"
                            DataFormatString="{0:N2}" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />

                        <asp:TemplateField HeaderText="Total" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", Container.DataItem("Total_Price"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState("sumTotalPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

            </div>
            <div style="position: relative; top: 5px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Font-Size="X-Small"
                    Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Font-Size="X-Small"
                    Visible="False" BackColor="Transparent"></asp:Label>
                &nbsp;<asp:Label ID="lblPageText2" runat="server" CssClass="label" Font-Size="X-Small"
                    Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Font-Size="X-Small"
                    Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>


        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ibtnExport" />
            <%--           <asp:PostBackTrigger ControlID="btnPDF"  />
            --%>
        </Triggers>
    </asp:UpdatePanel>



</asp:Content>
