<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false"
    CodeFile="CatalogReport.aspx.cs" Inherits="CatalogReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Catalogue Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:HiddenField ID="hdnMCID" runat="server" />
                        <asp:HiddenField ID="hdnItemID" runat="server" />
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight " style="width: 100px">Catalogue Title
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtCatalog" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acCatalog" runat="server" ServiceMethod="GetCRCCodeList"
                            TargetControlID="txtCatalog" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>
                    <td class="tdRight">Supplier
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlSupplierID" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Effective Date From
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEffectiveFrom" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgEffecctiveFrom" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceEffecctiveFrom" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtEffectiveFrom" Format="dd/MM/yyyy" PopupButtonID="imgEffecctiveFrom">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate = "txtFromDate">*</asp:RequiredFieldValidator>--%>
                    </td>
                    <td class="tdRight">Validity Date From
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtValidityFrom" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgValidityFrom" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceValidityFrom" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtValidityFrom" Format="dd/MM/yyyy" PopupButtonID="imgValidityFrom">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate = "txtFromDate">*</asp:RequiredFieldValidator>--%>
                    </td>
                    <td class="tdRight ">Quotation Ref.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtQuotationRef" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Effective Date To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEffectiveTo" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgEffecctiveTo" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalEffecctiveTo" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtEffectiveTo" Format="dd/MM/yyyy" PopupButtonID="imgEffecctiveTo">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate = "txtFromDate">*</asp:RequiredFieldValidator>--%>
                    </td>
                    <td class="tdRight">Validity Date To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtValidityTo" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgValidityTo" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceValidityTo" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtValidityTo" Format="dd/MM/yyyy" PopupButtonID="imgValidityTo">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                    <%--<asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate = "txtFromDate">*</asp:RequiredFieldValidator>--%>
                    <td class="tdRight">Master Catalogue ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBPOID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItems" runat="server" ServiceMethod="GetMCIDList"
                            TargetControlID="txtBPOID" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedMCID">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight ">Catalogue Active
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCatalogueActive" runat="server">
                            <asp:ListItem Text="--All--" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Item/Article Name
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemArticle" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItemArticle" runat="server" ServiceMethod="GetItemsList"
                            TargetControlID="txtItemArticle" CompletionListElementID="DivItemArticle" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                        </asp:AutoCompleteExtender>
                        <div id="DivItemArticle">
                        </div>
                    </td>

                    <td class="tdRight ">Expired/Valid
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlExpiredValid" runat="server">
                            <asp:ListItem Text="--All--"></asp:ListItem>
                            <asp:ListItem Text="Expired"></asp:ListItem>
                            <asp:ListItem Text="Valid" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtValidityDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="img_ValidityDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtValidityDate" Format="dd/MM/yyyy" PopupButtonID="img_ValidityDate">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px">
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
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" HeaderStyle-Width="15%"></asp:BoundField>
                        <asp:BoundField DataField="Catalog_Title" HeaderText="Catalogue Title"></asp:BoundField>
                        <asp:BoundField DataField="BPO ID" HeaderText="Master Catalogue ID"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="Quotation Ref" HeaderText="Quotation Ref"></asp:BoundField>
                        <asp:BoundField DataField="Effective_Date" HeaderText="Effective Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Validity_Date" HeaderText="Validity Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Expiry" HeaderText="Expired/Valid"></asp:BoundField>
                        <asp:BoundField DataField="ItemID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Item / Article"></asp:BoundField>
                        <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                        <asp:BoundField DataField="Measurement_type" HeaderText="UOM"></asp:BoundField>
                        <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" DataFormatString="{0:###,###.##}"></asp:BoundField>
                        <asp:BoundField DataField="CatalogActive" HeaderText="Catalogue Active"></asp:BoundField>
                        <asp:BoundField DataField="Active" HeaderText="Item Acitve"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_type_Name" HeaderText="Expenditure Type"></asp:BoundField>
                        <asp:BoundField DataField="Is_Store_Item" HeaderText="Stock Item"></asp:BoundField>
                        <asp:BoundField DataField="Is_Perishable" HeaderText="Is Perishable"></asp:BoundField>
                        <asp:BoundField DataField="Is_Serialized" HeaderText="Is Serialized"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By_ID" HeaderText="Prepared by"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified by"></asp:BoundField>
                        <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function SelectedMCID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnMCID.ClientID%>');
            DepCode.value = evalue;

            var name = source._element.value.split(' - ');
            $("#hdnMCID").val(DepCode.value);
            source._element.value = name[1].trim();
        }

        function SelectedItemID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnItemID.ClientID%>');
            DepCode.value = evalue;

            var name = source._element.value.split(' - ');
            $("#hdnItemID").val(DepCode.value);
            source._element.value = name[1].trim();
        }

    </script>
</asp:Content>
