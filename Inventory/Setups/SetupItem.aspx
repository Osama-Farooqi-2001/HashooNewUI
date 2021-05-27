<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Inventory/MasterPage.master" CodeFile="SetupItem.aspx.vb" Inherits="WebInventory_SetupItem" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtItem" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Item Setup</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">

                <tr>
                    <td class="tdRight">Category ID <span class="error">*</span></td>
                    <td class="tdLeft" colspan="3">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCategoryID" runat="server"
                                    AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCategoryID" runat="server" CssClass="error" ErrorMessage="Category ID is required!"
                                    ControlToValidate="ddlCategoryID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Item ID <span class="error">*</span></td>
                    <td class="tdleft" colspan="3">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItemID" runat="server" SkinID="small-textbox"></asp:TextBox>
                                <%--<asp:regularexpressionvalidator id="revItemID" runat="server" CssClass="error" ErrorMessage="Must enter 07 Alphanumeric values in Item ID."  ControlToValidate="txtItemID" EnableClientScript="False" ValidationExpression="[\d\w]{7}">*</asp:regularexpressionvalidator>--%>
                                <asp:RequiredFieldValidator ID="rfvItemID" runat="server" CssClass="error" ErrorMessage="Item ID is required!"
                                    ControlToValidate="txtItemID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                <%--										<asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtItemID" FilterType="Custom"  FilterMode="ValidChars" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789" />
                                --%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Item Name</td>
                    <td class="tdleft" colspan="3">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItemName" runat="server" CssClass="textBoxLeft" MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="rfvItemName" runat="server" CssClass="error" ErrorMessage="Item Name is required!"
                                    ControlToValidate="txtItemName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Description</td>
                    <td class="tdleft" colspan="3">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtDescription" runat="server" CssClass="textBoxLeft" MaxLength="255"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Part No.</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPartNo" runat="server" MaxLength="100" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Manufacturer ID</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlManufacturerID" runat="server" CssClass="select"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Item Mode</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlItemMode" runat="server" CssClass="select"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Measurement Type <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlMeasurementType" runat="server" CssClass="select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMeasurementType" runat="server" CssClass="error" ErrorMessage="Measurement Type is required!"
                                    ControlToValidate="ddlMeasurementType" EnableClientScript="False">*</asp:RequiredFieldValidator>

                                <%--								<asp:textbox id="txtMeasurementType" runat="server" CssClass="textBoxLeft" MaxLength="10" Width="96px"></asp:textbox>
                                --%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Item Type</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:RadioButton ID="rbLocal" runat="server" CssClass="radio" Checked="True" GroupName="rbType" Text="Local"></asp:RadioButton>&nbsp;&nbsp;
								<asp:RadioButton ID="rbImported" runat="server" CssClass="radio" GroupName="rbType" Text="Imported"></asp:RadioButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Minimum Level</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMinimumLevel" runat="server" CssClass="textBoxRight" MaxLength="5" SkinID="small-textbox">0</asp:TextBox><asp:RegularExpressionValidator ID="revMinimumLevel" runat="server" CssClass="error" ErrorMessage="Only Numeric values allowed!"
                                    ControlToValidate="txtMinimumLevel" EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Warehouse ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouseID" runat="server" CssClass="select"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvWarehouseID" runat="server" CssClass="error" ErrorMessage="Warehouse is required!"
                                    ControlToValidate="ddlWarehouseID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Maximum Level</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMaximumLevel" runat="server" MaxLength="5" SkinID="small-textbox">0</asp:TextBox><asp:RegularExpressionValidator ID="revMaximumLevel" runat="server" CssClass="error" ErrorMessage="Only Numeric values allowed!"
                                    ControlToValidate="txtMaximumLevel" EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Standard Price</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtStandardPrice" runat="server" CssClass="textBoxRight" MaxLength="10" SkinID="small-textbox">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftbeStandardPrice" runat="server" TargetControlID="txtStandardPrice" FilterType="Custom" ValidChars=".0123456789" />

                                <%--                                <asp:regularexpressionvalidator id="revStandardPrice" runat="server" CssClass="error" ErrorMessage="Only Numeric values allowed!"
										 ControlToValidate="txtStandardPrice" EnableClientScript="False" ValidationExpression="\d+">*</asp:regularexpressionvalidator>
                                --%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Reorder Level</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReorderLevel" runat="server" CssClass="textBoxRight" MaxLength="5" SkinID="small-textbox">0</asp:TextBox><asp:RegularExpressionValidator ID="revReorderLevel" runat="server" CssClass="error" ErrorMessage="Only Numeric values allowed!"
                                    ControlToValidate="txtReorderLevel" EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Last Price</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtLastPrice" runat="server" CssClass="textBoxRight" MaxLength="10" SkinID="small-textbox">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftbeLastPrice" runat="server" TargetControlID="txtLastPrice" FilterType="Custom" ValidChars=".0123456789" />
                                <%--                                <asp:regularexpressionvalidator id="revLastPrice" runat="server" CssClass="error" ErrorMessage="Only Numeric values allowed!"
										 ControlToValidate="txtLastPrice" EnableClientScript="False" ValidationExpression="\d+">*</asp:regularexpressionvalidator>
                                --%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Location</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtlocation" runat="server" MaxLength="100"></asp:TextBox>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Is Active</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="ckbIsActive" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="4">
                        <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupItem" runat="server" CssClass="error" Width="374px" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <table style="margin-left: 15px;">
                <tr>
                    <td class="tdRight">Category
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCategoryFind" runat="server"></asp:DropDownList>

                    </td>
                    <td class="tdRight">Item Name</td>
                    <td>
                        <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="Find"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">

                <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="Item ID" AutoGenerateColumns="true" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server" Width="100%" AllowPaging="false" AllowSorting="False">
                </asp:GridView>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
