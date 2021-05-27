<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    CodeFile="ItemLedgerReportAll.aspx.vb" Inherits="ItemLedgerReportAll" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Items Ledger Report</p>
    </div>
    <table id="Table1" class="tbl-content" cellspacing="0" cellpadding="0" width="100%"
        border="0">
        <tr>
            <td class="tdcenter">
                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                    <ProgressTemplate>
                        <div class="UpdateProgress1" id="Div1">
                            <%--   <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...--%>
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td align="center">
                <div class="bigscroll">
                    <table class="Table" id="tblItemStatus" cellspacing="1" cellpadding="1" width="100%"
                        align="center" border="0">
                        <tr>
                            <td class="tdHeader" colspan="8">
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                Status
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="select" Width="100px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="ddlStatus"
                                            InitialValue="">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight" style="display:none">
                                Nature
                            </td>
                            <td class="tdLeft" style="display:none">
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlNature" runat="server" CssClass="select" Width="100px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlNature"
                                            InitialValue="">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">
                                Store
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlWarehouse" runat="server" CssClass="select" Width="100px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlWarehouse"
                                            InitialValue="">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">
                                From Date
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="textBoxLeft" Width="100px"
                                            MaxLength="10"></asp:TextBox>
                                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                        <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate"
                                            Format="dd/MM/yyyy" PopupButtonID="imgFromDate">
                                        </ajaxToolkit:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">
                                To Date
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="udpToDate" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtToDate" runat="server" CssClass="textBoxLeft" Width="100px" MaxLength="10"></asp:TextBox>
                                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                                        </ajaxToolkit:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                Item From
                            </td>
                            <td class="tdLeft" colspan="3">
                                <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtItem" runat="server" CssClass="textBoxLeft" Width="360px"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="acetxtitemFrom" TargetControlID="txtItem" ServiceMethod="GetItemList"
                                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionSetCount="30"
                                            CompletionListCssClass="CompletionListCssClass" runat="server" UseContextKey="True" />
                                        <%--  <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" 
                                            ServiceMethod="GetItemList" TargetControlID="txtItem"  
                                             CompletionListElementID="AutoCompleteMyElement"
                                            CompletionInterval="0" EnableCaching="True" 
                                            MinimumPrefixLength="1" FirstRowSelected="true"  
                                            CompletionListHighlightedItemCssClass="AutoCompleteListhighlight"
                                              CompletionListItemCssClass="AutoCompleteListCss"
                                            CompletionSetCount="30"
                                            UseContextKey="True">
                                        </asp:AutoCompleteExtender>--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtItem">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div id="AutoCompleteMyElement">
                                </div>
                                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <%--<td class="tdRight">
                                To Date
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="udpToDate" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtToDate" runat="server" CssClass="textBoxLeft" Width="100px" MaxLength="10"></asp:TextBox>
                                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                                        </ajaxToolkit:CalendarExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>--%>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                Item To
                            </td>
                            <td class="tdLeft" colspan="3">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtItemTo" runat="server" CssClass="textBoxLeft" Width="360px"></asp:TextBox>
                                        <%--  <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" 
                                            ServiceMethod="GetItemList" TargetControlID="txtItemTo"  
                                             CompletionListElementID="AutoCompleteMyElementTo"
                                            CompletionInterval="0" EnableCaching="True" 
                                            MinimumPrefixLength="1" FirstRowSelected="true"  
                                            CompletionListHighlightedItemCssClass="AutoCompleteListhighlight"
                                              CompletionListItemCssClass="AutoCompleteListCss"
                                            CompletionSetCount="30"
                                            UseContextKey="True">
                                        </asp:AutoCompleteExtender>--%>
                                        <asp:AutoCompleteExtender ID="acetxtItemTo" TargetControlID="txtItemTo" ServiceMethod="GetItemList"
                                            CompletionListElementID="AutoCompleteMyElementTo" CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionSetCount="30"
                                            CompletionListCssClass="CompletionListCssClass" runat="server" UseContextKey="True" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div id="AutoCompleteMyElementTo">
                                </div>
                                <asp:HiddenField ID="hdnitemCodeTo" runat="server" Value="" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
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
    </table>
    <table id="tblbutton" style="float: left;">
        <tr>
            <td class="tdRight" style="padding-right: 10px">
                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text=" Search " CssClass="button"
                            target="_blank" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdLeft">
                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="../../Images/excel-logo.jpg"
                    Height="21px" Width="21px" AccessKey="E" Visible="false" />
            </td>
        </tr>
    </table>
</asp:Content>
