<%@ Page Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false"
    CodeFile="InspectionReport.aspx.vb" Inherits="WebInventory_InspectionReport" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtInspectionReport" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Inspection Report</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>
            <div class="tbl-content" style="padding: 0px;">
                <table class="tbl-content-cms">
                    <tbody>
                        <tr>
                            <td class="tdRight" style="width: 155px;">Transaction ID</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtTransactionID" runat="server" SkinID="small-textbox" ReadOnly="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server"
                                            CssClass="error" ErrorMessage="Transaction ID is required!"
                                            ControlToValidate="txtTransactionID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Inspection Date
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hdnInspectionDate" runat="server" Value="" />
                                        <asp:TextBox ID="txtInspectionDate" runat="server" SkinID="small-textbox"
                                            MaxLength="10"></asp:TextBox>
                                        <asp:Image ID="imgInspectionDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                        <ajaxToolkit:CalendarExtender ID="ceInspectionDate" CssClass="MyCalendar" runat="server"
                                            TargetControlID="txtInspectionDate" Format="dd/MM/yyyy" PopupButtonID="imgInspectionDate">
                                        </ajaxToolkit:CalendarExtender>
                                        <asp:RegularExpressionValidator ID="revInspectionDate" runat="server" CssClass="error"
                                            ErrorMessage="Inspection date is required as dd/mm/yyyy!" ControlToValidate="txtInspectionDate"
                                            EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator
                                            ID="rfvInspectionDate" runat="server" CssClass="error" ErrorMessage="Inspection Date is required!"
                                            ControlToValidate="txtInspectionDate" EnableClientScript="False">*</asp:RequiredFieldValidator>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                <asp:UpdatePanel ID="Ajaxpanel21" runat="server">
                                    <ContentTemplate>
                                        <asp:LinkButton ID="lbtnPORef" runat="server">PO ID</asp:LinkButton>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtPORef" runat="server" AutoPostBack="True" SkinID="small-textbox"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvPORef"
                                            runat="server" CssClass="error" ErrorMessage="PO ID is required!"
                                            ControlToValidate="txtPORef" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">
                                <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                                    <ContentTemplate>
                                        <asp:LinkButton ID="lbtnMPRRef" runat="server">MPR ID</asp:LinkButton>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMPRRef" runat="server" SkinID="small-textbox"
                                            AutoPostBack="True"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvMPRRef"
                                            runat="server" CssClass="error" ErrorMessage="MPR ID is required!"
                                            ControlToValidate="txtMPRRef" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        IGP No
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtIGPNo" runat="server" AutoPostBack="True" SkinID="small-textbox" MaxLength="25"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        DC No
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtDCNo" runat="server" AutoPostBack="True" MaxLength="25"
                                            SkinID="small-textbox"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>
                                        Vehicle No
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtVehicleNo" runat="server" AutoPostBack="True" SkinID="small-textbox" MaxLength="25"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight"></td>
                            <td class="tdRight" colspan="2">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <table id="supplierrow" visible="false" runat="server">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSupplier" runat="server" Text="" ForeColor="Black"></asp:Label>
                                                    <%--                                    <i>(Supplier)</i>
                                                    --%>                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <table style="float: right; margin-right: 15px;">
                    <tr>
                        <td>
                            <asp:Button ID="btnAddItem" AccessKey="I" runat="server" Text="Add Item"></asp:Button></td>
                    </tr>
                </table>
                <div class="clear"></div>
                <br />
                <asp:GridView ID="gv" runat="server"></asp:GridView>

                <asp:TabContainer ID="TabInspection" runat="server" ActiveTabIndex="0" Width="100%"
                    CssClass="Tab" ScrollBars="Auto">
                    <asp:TabPanel ID="tabInspecionDetail" runat="server" HeaderText="Inspection Detail">
                        <ContentTemplate>
                            <asp:GridView ID="gvInspectionDetail" runat="server" Width="99%" DataKeyNames="ID" AutoGenerateColumns="false" OnRowCommand="gvInspectionDetail_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandArgument='<%# Eval("ID") %>' CommandName="remove" Text="Delete" OnClientClick="return confirm('Are you the sure to continue?');"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                                    <asp:BoundField DataField="Name" HeaderText="Item Name" />
                                    <asp:BoundField DataField="Serial_No" HeaderText="Serial No." />
                                    <asp:TemplateField HeaderText="Quantity">
                                        <ItemTemplate>
                                            <%# String.Format("{0:0.##}", Container.DataItem("Quantity"))%>
                                            <%#Container.DataItem("Measurement_Type")%>
                                            <%--                                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                                            --%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                </Columns>
                            </asp:GridView>
                            <br />
                            <table class="tbl-content-cms">
                                <tr>
                                    <td class="tdRight" style="width: 155px;">Reason for Rejection:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRejectionReason" runat="server" Text="" TextMode="MultiLine" CssClass="textBoxLeft"
                                            Rows="1" Width="800px"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="tabPOMPRItems" runat="server" HeaderText="PO/MPR Detail">
                        <ContentTemplate>
                            <asp:ListView ID="lvTemplate" runat="server">
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" class="tablestyle" cellspacing="0" width="100%">
                                                    <tr id="Tr2" runat="server" class="headerstyle2">
                                                        <th></th>
                                                        <th style="width: 150px">Item ID
                                                        </th>
                                                        <th style="width: 100px">Item Name
                                                        </th>
                                                        <th>Serial No.</th>
                                                        <th>Ordered Quantity
                                                        </th>
                                                        <th>Rec. Quantity
                                                        </th>
                                                        <th>Status
                                                        </th>
                                                    </tr>
                                                    <tr id="itemPlaceholder" runat="server">
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"rowstyle","altrowstyle") %>'>
                                        <td>
                                            <asp:Button ID="btnAdd" runat="server" CommandName="AddItem" Text="Add" CommandArgument='<%# eval("Item_ID") %>'
                                                ValidationGroup="template" />
                                            <%--                                                        <asp:HiddenField ID="hdnFEDRate" runat="server" Value='<%# eval("FED_Rate") %>' />
                                                        <asp:HiddenField ID="hdnTaxRate" runat="server" Value='<%# eval("Tax_Rate") %>' />
                                                        <asp:HiddenField ID="hdnUnitPrice" runat="server" Value='<%# eval("Unit_Price") %>' />
                                            --%>                                                    </td>
                                        <td>
                                            <%#Eval("Item_ID")%>
                                        </td>
                                        <td><%#Eval("Name")%></td>
                                        <td>
                                            <asp:TextBox ID="txtSerialNo" SkinID="small-textbox" runat="server" Text=""></asp:TextBox></td>
                                        <td align="right">
                                            <asp:Label ID="lblOrderedQuantity" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Ordered_Quantity")) %> '></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtReceiveQuantity" ValidationGroup="template" SkinID="small-textbox" runat="server" Text="0"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteReceiveQuantity" runat="server" TargetControlID="txtReceiveQuantity" FilterType="Custom" ValidChars=".0123456789" />
                                            <asp:RequiredFieldValidator ID="rfvQuantity" ValidationGroup="template" runat="server" ControlToValidate="txtReceiveQuantity"
                                                ErrorMessage="Quantity is required!" Text="*"></asp:RequiredFieldValidator>
                                        </td>
                                        <td>
                                            <asp:DropDownList CssClass="select" runat="server" ID="ddlStatus" DataValueField="ID"
                                                DataTextField="Name" DataSource='<%#fillddlItemStatus()%>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:ListView>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>

                <br />
                <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server"
                    CollapseControlID="pnlCollapsible_Signatories" ExpandControlID="pnlCollapsible_Signatories" TargetControlID="pnlSignatories"
                    ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_Signatories" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                        Approvals Information
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlSignatories" runat="server">
                    <table class="tbl-content-cms">
                        <tr>
                            <td class="tdRight" style="width: 155px">Prepared By
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtPreparedBy" runat="server"
                                            MaxLength="30"></asp:TextBox><asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server"
                                                CssClass="error" ErrorMessage="Prepared By is required!" ControlToValidate="txtPreparedBy"
                                                EnableClientScript="False">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Prepared Date
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtPreparedDate" runat="server"
                                    MaxLength="10"></asp:TextBox><asp:RegularExpressionValidator ID="revPreparedDate"
                                        runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy!"
                                        ControlToValidate="txtPreparedDate" EnableClientScript="False"
                                        ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                            ID="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required!"
                                            ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Checked By
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtCheckedBy" runat="server"
                                    MaxLength="30" ReadOnly="True"></asp:TextBox>
                            </td>
                            <td class="tdRight">Checked Date
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtCheckedDate" runat="server"
                                    MaxLength="10" ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                        <asp:CheckBox ID="chkCheckedByApproved" runat="server" Text="Approved"></asp:CheckBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Approved By
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtApproveBy" runat="server"
                                    MaxLength="30" ReadOnly="True"></asp:TextBox>
                            </td>
                            <td class="tdRight">Approved Date
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtApproveDate" runat="server"
                                    MaxLength="10" ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                        <asp:CheckBox ID="chkApproveByApproved" runat="server" Text="Approved"></asp:CheckBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>

                <br />
                <ajaxToolkit:CollapsiblePanelExtender ID="cpeApprovals" runat="server"
                    CollapseControlID="pnlCollapsible_Approvals" ExpandControlID="pnlCollapsible_Approvals" TargetControlID="pnlApprovals"
                    ImageControlID="imgApprovals" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="imgApprovals" runat="server" ImageAlign="AbsMiddle" />
                        Routing Information
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlApprovals" runat="server">
                    <div class="scroll">
                        <table class="tbl-content-cms">
                            <tr>
                                <td class="tdRight" style="width: 155px">Send to
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlSendTo" runat="server" CssClass="select">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvSendTo" runat="server" CssClass="error" ErrorMessage="Send To is required!"
                                                ControlToValidate="ddlSendTo" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Sending Reasons
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="Ajaxpanel19" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtSendingReason" runat="server" CssClass="textBoxLeft" Width="588px" Rows="1" TextMode="MultiLine" ReadOnly="True"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Write here
                                </td>
                                <td class="tdLeft" style="height: 11px">
                                    <asp:UpdatePanel ID="Ajaxpanel20" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtSendingReasonEdit" runat="server" CssClass="textBoxLeft" Width="588px"
                                                TextMode="MultiLine" Rows="1"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdCenter">
                                    <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                                        <ContentTemplate>
                                            <asp:ValidationSummary ID="vsReceipt" runat="server" ShowSummary="false" CssClass="error" Width="473px"
                                                ShowMessageBox="True"></asp:ValidationSummary>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                                <td>

                                    <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
                                        <ContentTemplate>
                                            <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="button" Text="Submit" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </div>
                </asp:Panel>
                <br />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
