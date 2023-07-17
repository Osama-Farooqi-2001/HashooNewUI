<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="InventoryMonthlyClosing.aspx.cs" Inherits="Inventory_Transactions_InventoryMonthlyClosing" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Stock Closing Month
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <table class="tbl-content">
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlproperty" runat="server" Enabled="false">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvProperty" ControlToValidate="ddlproperty" ErrorMessage="Property is required." Display="Dynamic" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Store <span class="error">*</span>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStore" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvddlStore" ControlToValidate="ddlStore" ErrorMessage="Store is required." Display="Dynamic" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Closing Date <span class="error">*</span>
                    </td>
                    <td class="tdLeft">

                        <asp:TextBox ID="txtClosingDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgClosingDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceClosingDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtClosingDate" Format="dd/MM/yyyy" PopupButtonID="imgClosingDate">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvClosingDate" ControlToValidate="txtClosingDate" ErrorMessage="Closing Date is required." Display="Dynamic" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>

                    </td>

                    <td class="tdRight">Close
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkClose" Checked="true" runat="server" />
                    </td>
                </tr>

            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>

                                <asp:Button ID="btnView" runat="server" Text="View Pending Transaction" OnClick="btnView_Click" ValidationGroup="Save" />
                                <asp:Button ID="btnUpdateDateTime" runat="server" Visible="false" Text="Update Date & Time" ValidationGroup="Save" OnClick="btnUpdateDateTime_Click" />
                                <asp:Button ID="btnSave" runat="server" Text="Month Close" Visible="true" ValidationGroup="Save" OnClick="btnSave_Click" />
                                <asp:ImageButton ID="btnExcel" runat="server" ValidationGroup="Save" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                    Width="90px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <div style="margin-bottom: 10px; height: 290px; overflow-y: scroll; overflow-x: scroll">
                    <asp:GridView ID="gvmonthlyClosing" SkinID="WithOutPaging" runat="server" AllowPaging="false" DataKeyNames="Transaction_ID" AutoGenerateColumns="False"
                        EmptyDataText="No Data Found!">
                        <Columns>
                            <asp:BoundField DataField="Property" HeaderText="Property" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                            <asp:BoundField DataField="Type" HeaderText="Transaction Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                            <%--<asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />--%>

                            <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Transaction ID">
                                <ItemTemplate>

                                    <a href='<%# DataBinder.Eval(Container.DataItem,"Link") %>'
                                        onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                        target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                    </a>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="TransDate" HeaderText="Transaction Date" DataFormatString="{0:dd/MM/yyyy}" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                            <asp:BoundField DataField="Supplier_Department" HeaderText="Supplier / Department" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                            <asp:BoundField DataField="Store" HeaderText="Store" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        </Columns>
                    </asp:GridView>
                </div>

            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>

    </asp:UpdatePanel>





</asp:Content>
