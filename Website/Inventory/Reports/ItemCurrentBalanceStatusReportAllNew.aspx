<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ItemCurrentBalanceStatusReportAllNew.aspx.vb" Inherits="ItemCurrentBalanceStatusReportAllNew" %>


<asp:Content ID="Content5" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" language="javascript">
        function SummaryChecked() {
            var chkSummaryOnly = document.getElementById('<%=chkSummaryOnly.ClientID%>');

        }
        function SerialNoChecked() {
            var chkShowSerialNo = document.getElementById('<%=chkShowSerialNo.ClientID%>');

        }
    </script>
    <style type="text/css">
        .auto-style1 {
            width: 288px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>Stock in Hand Report</p>
    </div>

    <table class="tbl-content" cellpadding="2" cellspacing="0" width="100%">
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr>
            
            <td class="tdRight">Property <span class="error">*  </span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upd_pnlProperty" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            
            <td class="tdRight">Group/Category</td>
            <td class="tdLeft" colspan="0" valign="middle">
                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlRootCategoryID" runat="server">
                            <%--<asp:ListItem Text="< None >" Value="0"></asp:ListItem>--%>
                        </asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight" style="display: none">Status </td>
            <td class="tdLeft" style="display: none">
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight" style="display: none">Nature </td>
            <td class="tdLeft" style="display: none">
                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlNature" runat="server"></asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">Store</td>
            <td class="auto-style1">
                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <%--<td class="tdRight">Date</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtBalanceDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgBalanceDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID="txtBalanceDate" Format="dd/MM/yyyy" PopupButtonID="imgBalanceDate"></ajaxToolkit:CalendarExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>--%>

            <%--								<td class="tdCenter">Rec. Trans
					              <asp:UpdatePanel ID="Ajaxpanel6" runat="server">		    
								      <asp:TextBox ID="txtTransactionID" runat="server" CssClass="textBoxRight" Width="102px"></asp:TextBox>
									</asp:UpdatePanel> 
								</td>
            --%>
        </tr>
        <tr>
            <%--<td class="tdRight">Item</td>
            <td class="tdLeft" valign="middle">
                <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>

                        <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtItem" ServiceMethod="GetItemList"
                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionSetCount="30"
                            CompletionListCssClass="CompletionListCssClass"
                            runat="server" UseContextKey="True" />

                        </asp:AutoCompleteExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div id="AutoCompleteMyElement"></div>
                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
            </td>--%>
            <%--<td class="tdRight">Category</td>
            <td class="tdLeft" colspan="0" valign="middle">
                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlRootCategoryID" runat="server">
                            <asp:ListItem Text="< None >" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>--%>
            <%-- <td class="tdRight">Priority</td>
								<td class="tdleft">
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server"><ContentTemplate>
                                        <asp:dropdownlist id="ddlPriority" runat="server" CssClass="select" >
                                        </asp:dropdownlist>
                                    </ContentTemplate></asp:UpdatePanel>
                                </td>--%>
            <td class="tdRight">Unit Price</td>

            <td class="auto-style1">
                <asp:UpdatePanel ID="UpdatePanel23650" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlUnitPriceExpression" runat="server">
                            <asp:ListItem Text="All" Value=""></asp:ListItem>
                            <asp:ListItem Text="=" Value="="></asp:ListItem>
                            <asp:ListItem Text=">" Value=">"></asp:ListItem>
                            <asp:ListItem Text="<" Value="<"></asp:ListItem>
                            <asp:ListItem Text=">=" Value=">="></asp:ListItem>
                            <asp:ListItem Text="<=" Value="<="></asp:ListItem>
                            <asp:ListItem Text="<>" Value="<>"></asp:ListItem>
                        </asp:DropDownList>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">Date</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtBalanceDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgBalanceDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID="txtBalanceDate" Format="dd/MM/yyyy" PopupButtonID="imgBalanceDate"></ajaxToolkit:CalendarExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">View Articles
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlStoreItems" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Stock" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Stock" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                <asp:TextBox ID="txtUnitPrice" SkinID="small-textboxNumeric" runat="server" Style="margin: 3px 0;"></asp:TextBox>
                <asp:FilteredTextBoxExtender ID="fteAdd_Quantity" runat="server" TargetControlID="txtUnitPrice"
                    FilterType="Custom" ValidChars=".0123456789" />
            </td>
            <td class="tdRight">Expenditure Type</td>
            <td class="auto-style1">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlExpType" runat="server"></asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Item/Article</td>
            <td class="tdLeft" valign="middle">
                <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>

                        <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtItem" ServiceMethod="GetItemList"
                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionSetCount="30"
                            CompletionListCssClass="CompletionListCssClass"
                            runat="server" UseContextKey="True">
                        </asp:AutoCompleteExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div id="AutoCompleteMyElement"></div>
                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
            </td>

        </tr>
        <tr>
            <td></td>
            <td class="tdLeft" colspan="4" valign="middle">
                <asp:CheckBox ID="chkSummaryOnly" runat="server" Text="Show Summary Only"
                    onClick="SummaryChecked();" Visible="False" />
                <asp:CheckBox ID="chkShowSerialNo" runat="server" Text="Show Serial No." onClick="SerialNoChecked();" />
                <asp:CheckBox ID="chkNonZeroQuantity" Checked="true" runat="server" Text="Show Non-Zero Balance Only" />
            </td>
            <td class="tdLeft" valign="top">
                <%--                                                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="../../Images/excel-logo.jpg"
                                                    Height="21px" Width="21px" AccessKey="E" Visible="false" />
                --%>                                            </td>
        </tr>

        <tr>
            <td valign="top" colspan="20" align="center">
                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Visible="false" Text="View" CssClass="button" target="_blank" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnPrintView" AccessKey="V" runat="server" Text="View" CssClass="button" target="_blank" />&nbsp;&nbsp;&nbsp;
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

    </table>
    <%--</div>--%>

    <td class="tdLeft">
        <br />
        <div class="bigscroll">
            <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                <ContentTemplate>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </td>
    </tr>
               <%--<tr>
                 <td align="center">
                    <asp:UpdatePanel ID="Ajaxpanel9" runat="server"><ContentTemplate>
                   Total Quantity: <asp:Label ID="lblTotalQuantity" CssClass="label" runat="server" ></asp:Label>
                  </ContentTemplate> </asp:UpdatePanel> 
                 </td>
               </tr>--%>
               	
				
			</table>

             <script type="text/javascript">
                 function IAmSelected(source, eventArgs) {
                     source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
                 }
             </script>

</asp:Content>

