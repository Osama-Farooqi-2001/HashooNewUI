<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SetupCurrentBalance.aspx.vb"
    Inherits="WebInventory_SetupCurrentBalance" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtCurrentBalance" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Opening Balance Setup</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tbody>
                    <tr>
                        <td class="tdHeader" colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtCurrentBalanceID" Visible="false" SkinID="small-textboxNumeric" runat="server"
                                MaxLength="5" ReadOnly="true"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revCurrentBalanceID" runat="server" CssClass="error"
                                ControlToValidate="txtCurrentBalanceID" ErrorMessage="Only Numeric values allowed."
                                EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvCurrentBalanceID" runat="server" CssClass="error"
                                ControlToValidate="txtCurrentBalanceID" ErrorMessage="Current Balance ID is required"
                                EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                        <td class="tdRight">
                            Balance Date <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtBalanceDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                            <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                            <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtBalanceDate"
                                Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                            </asp:CalendarExtender>
                            <asp:RequiredFieldValidator ID="rfvBalanceDate" runat="server" ErrorMessage="Balance Date is required."
                                CssClass="error" ControlToValidate="txtBalanceDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            Category <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlItemCategory" runat="server" AutoPostBack="True">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvItemCategory" runat="server" ErrorMessage="Item Category is required."
                                CssClass="error" ControlToValidate="ddlItemCategory" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                        <td class="tdRight">
                            Warehouse <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlWarehouse" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvWarehouse" runat="server" ErrorMessage="Warehouse is required."
                                CssClass="error" ControlToValidate="ddlWarehouse" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            Item <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlItem" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvItem" runat="server" ErrorMessage="Item is required."
                                CssClass="error" ControlToValidate="ddlItem" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                        <td class="tdRight">
                            Nature <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlNature" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvNature" runat="server" ErrorMessage="Nature is required."
                                CssClass="error" ControlToValidate="ddlNature" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            Balance Quantity <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtBalanceQuantity" runat="server" SkinID="small-textboxNumeric"
                                MaxLength="10">0</asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbeBalanceQuantity" runat="server" TargetControlID="txtBalanceQuantity"
                                FilterType="Custom" ValidChars=".0123456789" />
                            <asp:RequiredFieldValidator ID="rfvBalanceQuantity" runat="server" CssClass="error"
                                ControlToValidate="txtBalanceQuantity" ErrorMessage="Balance Quantity is required."
                                EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                        <td class="tdRight">
                            Status <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlStatus" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ErrorMessage="Status is required."
                                CssClass="error" ControlToValidate="ddlStatus" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr> 

                    <td class="tdRight">
                        Unit Price
                    </td>
                    
                    <td class="tdLeft">
                    <asp:TextBox ID="txtUnitPrice" runat="server" SkinID="small-textboxNumeric"
                        MaxLength="10">0</asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbUnitPrice" runat="server" TargetControlID="txtUnitPrice"
                                FilterType="Custom" ValidChars=".0123456789" />
                     </td>
                    
                    </tr>
                    <tr>
                        <td>
                            <asp:ValidationSummary ID="vsBalance" runat="server" CssClass="error" ShowSummary="false"
                                Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                        </td>
                    </tr>
                </tbody>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Reset" CausesValidation="false"></asp:Button>
                    </td>
                </tr>
            </table>
            <asp:Button ID="btnAddSerialNo" AccessKey="A" runat="server" Text="Add Serial No."
                Visible="False"></asp:Button>&nbsp;
            <br />
            <asp:DataGrid ID="DataGrid1" runat="server" PageSize="25" ShowFooter="True" DataKeyField="Financial_Year_Balance_Detail1_ID">
                <Columns>
                    <asp:EditCommandColumn UpdateText="Update" CancelText="Cancel" EditText="Edit">
                        <ItemStyle Width="30px"></ItemStyle>
                    </asp:EditCommandColumn>
                    <asp:TemplateColumn>
                        <FooterTemplate>
                            <asp:LinkButton Width="5" ID="btnAdd" Text="Add" runat="server" CommandName="Insert"></asp:LinkButton>
                        </FooterTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="S. No.">
                        <ItemTemplate>
                            <%#Container.DataItem("SNo")%>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="ID">
                        <ItemTemplate>
                            <%#Container.DataItem("Financial_Year_Balance_Detail1_ID")%>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Serial No.">
                        <ItemTemplate>
                            <%#Container.DataItem("Serial_No")%>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="Add_SerialNo" MaxLength="50" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="Edit_SerialNo" MaxLength="50" Text='<%# Container.DataItem("Serial_No") %>'
                                runat="server" ReadOnly="true">
                            </asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateColumn>
                </Columns>
            </asp:DataGrid>
            <br />
            <br />
            <table style="margin-left: 15px;">
                <tr>
                    <td class="tdRight">
                        Category
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCategoryFind" runat="server" AutoPostBack="true">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">
                        Item
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddlItemFind" runat="server">
                        </asp:DropDownList>
                        &nbsp;
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="View" OnClick="btnFind_Click"
                            Style="position: relative; top: 2px; right: 5px;"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="GridView1" GridLines="None" runat="server"
                    DataKeyNames="Financial_Year_Balance_ID" AutoGenerateColumns="false" 
                    EmptyDataText="No Data Found!">
                    <Columns>
                         <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="ID" DataField="Financial_Year_Balance_ID" />
                        <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                        <asp:BoundField HeaderText="Item Name" DataField="Item_Name" HtmlEncode="false" />
                        <asp:BoundField HeaderText="Balance Quantity" DataField="Balance_Quantity" HtmlEncode="False"
                            DataFormatString="{0:F}" />
                        <asp:BoundField HeaderText="Balance Date" DataField="Balance_Date" HtmlEncode="False"
                            DataFormatString="{0:dd/MM/yyy}" />
                        <asp:BoundField HeaderText="Warehouse ID" DataField="Warehouse_ID" />
                        <asp:BoundField HeaderText="Warehouse" DataField="Warehouse_Name" />
                        <asp:BoundField HeaderText="Nature ID" DataField="Item_Nature_ID" />
                        <asp:BoundField HeaderText="Nature" DataField="Item_Nature" />
                        <asp:BoundField HeaderText="Status" DataField="Status_ID" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
