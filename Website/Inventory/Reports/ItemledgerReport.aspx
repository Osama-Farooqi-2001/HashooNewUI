<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ItemledgerReport.aspx.vb" Inherits="ItemledgerReport" %>


<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">


    <div class="content-header">
        <p>Item Ledger Report</p>
    </div>

    <table class="tbl-content">
        <tr>

            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>

            <td class="tdRight">Property <span class="error">*  </span>
            </td>

            <td class="tdLeft">
                <asp:UpdatePanel ID="upnlProperty" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <%--<td class="tdRight">Nature </td>--%>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlNature" runat="server" Visible="false"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlNature" InitialValue="">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">Store</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlWarehouse" InitialValue="">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>

            <td class="tdRight">Status </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="ddlStatus" InitialValue="">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </td>

            <td></td>
            <%--<td></td>--%>
            <td class="tdRight">From Date <span class="error">*  </span></td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Item From <span class="error">*  </span></td>
            <td class="tdLeft" colspan="2">
                <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                            ServiceMethod="GetItemList" TargetControlID="txtItem"
                            CompletionListElementID="AutoCompleteMyElement"
                            CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass"
                            CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30"
                            UseContextKey="True">
                        </asp:AutoCompleteExtender>
                        <asp:RequiredFieldValidator ID="rfvItem" runat="server" ErrorMessage="Item From is required." ControlToValidate="txtItem"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div id="AutoCompleteMyElement"></div>
                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
            </td>

            <td class="tdRight">To Date  <span class="error">*  </span></td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="udpToDate" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

        </tr>
        <tr>
            <td class="tdRight">Item To</td>
            <td class="tdLeft" colspan="2">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtItemTo" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server"
                            ServiceMethod="GetItemList" TargetControlID="txtItemTo"
                            CompletionListElementID="AutoCompleteMyElementTo"
                            CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass"
                            CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30"
                            UseContextKey="True">
                        </asp:AutoCompleteExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div id="AutoCompleteMyElementTo"></div>
                <asp:HiddenField ID="hdnitemCodeTo" runat="server" Value="" />
            </td>


        </tr>
        <tr>
            <td colspan="20" align="center">
                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text="View" CssClass="button" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                    Width="80" Height="23" Style="display: inline; float: right;" AccessKey="E" Visible="false" />

            </td>
        </tr>
    </table>
</asp:Content>
