<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="MasterCatalogueChildReport.aspx.cs" Inherits="MasterCatalogueChildReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Master Catalogue Child Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>

                <tr>

                    <td class="tdRight">Master Catalogue ID<span class="error"> *</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBPOID" Enabled="false" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBPOID" runat="server" ControlToValidate="txtBPOID" CssClass="error" EnableClientScript="True" ErrorMessage="Master Catalogue ID is Required.">
                        </asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 720px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">

                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="200%" EmptyDataText="No Data Found."
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Master Catalogue ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/CreateMasterCatalogue.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"Sent_To_UserName") +"&BPOID="+ DataBinder.Eval(Container.DataItem,"BPO_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "BPO_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Versionn" HeaderText="Version"></asp:BoundField>
                        <asp:BoundField DataField="Parent BPO Ref No." HeaderText="Parent Ref No."></asp:BoundField>

                        <asp:BoundField DataField="Prepared For" HeaderText="Prepared For"></asp:BoundField>
                        <asp:BoundField DataField="Effective_Date" HeaderText="Effective Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Validity_Date" HeaderText="Expiry Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="Distributor" HeaderText="Distributor"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Created_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Category_Name" HeaderText="Over Group"></asp:BoundField>
                        <asp:BoundField DataField="Article_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Item" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>

                        <asp:BoundField DataField="Quantity" DataFormatString="{0:N2}" HeaderText="Quantity"></asp:BoundField>
                        <asp:BoundField DataField="Unit_Price" DataFormatString="{0:N2}" HeaderText="Unit Price"></asp:BoundField>
                        <asp:BoundField DataField="Total_Price" DataFormatString="{0:N2}" HeaderText="Total Price"></asp:BoundField>

                        <asp:BoundField DataField="Measurement_Type" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="TAT_Days" HeaderText="Delivery Lead Time (Days)"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Last Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Comments/Justification" HeaderText="Comments/Justification"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To_Date" HeaderText="Sent To Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>
                        <asp:BoundField DataField="Is_last_Approval" HeaderText="Final Approval"></asp:BoundField>
                        <asp:BoundField DataField="Status_ID" HeaderText="Status"></asp:BoundField>

                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
<%--            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>--%>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>

</asp:Content>
