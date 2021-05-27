<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    CodeFile="InspectionReport.aspx.vb" Inherits="WebInventory_InspectionReport" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>
            Inspection Report
        </p>
    </div>
    <div class="tbl-content" style="padding: 0px; width: auto;">
        <table style="width: 100%; position: relative; top: -18px;">
            <tr>
                <td class="req-msg" colspan="10" align="right">
                    <span>Fields marked with * are mandatory</span>
                    <%--<span class="error">*</span> --%>
                </td>
            </tr>
        </table>

        <table class="tbl-content-cms" align="center">

            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight" style="width: 190px">
                    <asp:HiddenField ID="hdn_Inspection_ID" runat="server" />
                    <asp:Literal ID="litINID" Text="Inspection Report ID" runat="server" />
                </td>
                <td class="tdLeft" style="width: 400px">
                    <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="true"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error"
                                    ErrorMessage="Transaction ID is required!" ControlToValidate="txtTransactionID">*</asp:RequiredFieldValidator>--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Inspection Date
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hdnInspectionDate" runat="server" Value="" />
                            <asp:TextBox ID="txtInspectionDate" ReadOnly="true" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                            <asp:Image ID="imgInspectionDate" Visible="false" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <%--                                <ajaxToolkit:CalendarExtender ID="ceInspectionDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtInspectionDate" Format="dd/MM/yyyy" PopupButtonID="imgInspectionDate">
                                </ajaxToolkit:CalendarExtender>--%>
                            <asp:RegularExpressionValidator ID="revInspectionDate" runat="server" CssClass="error"
                                ErrorMessage="Inspection date is required as dd/mm/yyyy!" ControlToValidate="txtInspectionDate"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvInspectionDate" runat="server" CssClass="error"
                                ErrorMessage="Inspection Date is required!" ControlToValidate="txtInspectionDate">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight" style="width: 190px">HO / Property </td>
                <td class="tdLeft" style="width: 400px">
                    <asp:Label ID="lblPropertyName" runat="server"></asp:Label>
                    <asp:HiddenField ID="hdnPropertyID" runat="server" />
                </td>
                <td class="tdRight">Department</td>
                <td class="tdLeft">
                    <asp:Label ID="lblDeptName" runat="server"></asp:Label>
                    <asp:HiddenField ID="hdnDeptID" runat="server" />
                </td>
            </tr>
            <tr>
                <td class="tdRight">
                    <asp:UpdatePanel ID="Ajaxpanel21" runat="server">
                        <ContentTemplate>
                            <asp:LinkButton ID="lbtnPORef" Font-Underline="true" runat="server">PO ID</asp:LinkButton>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPORef" runat="server" AutoPostBack="true"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPORef" runat="server" CssClass="error" ErrorMessage="PO ID is required!"
                                ControlToValidate="txtPORef">*</asp:RequiredFieldValidator>
                            <asp:AutoCompleteExtender ID="acePORef" runat="server" ServiceMethod="GetPOList"
                                TargetControlID="txtPORef" CompletionListElementID="Div" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedValue">
                            </asp:AutoCompleteExtender>
                            <div id="Div">
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Supplier
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="false">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvOriginID" runat="server" CssClass="error"
                                ControlToValidate="ddlOriginID" Display="Dynamic" ErrorMessage="Origin ID is required!" Enabled="false">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>
            <tr>
                <td class="tdRight">
                    <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <%--<asp:Label ID="lblStatus" runat="server" SkinID="small-textbox"></asp:Label>--%>
                            <asp:DropDownList ID="ddlStatus" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" CssClass="error" ErrorMessage="Status is required!"
                                ControlToValidate="ddlStatus" EnableViewState="False">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">
                    <%--Origin Type--%>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlOriginTypeID" Visible="false" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvOriginTypeID" runat="server" CssClass="error"
                                ControlToValidate="ddlOriginTypeID" Display="Dynamic"
                                ErrorMessage="Origin Type is required!" Enabled="false">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="Center" style="margin-right: 15px;" >
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnAddItem" AccessKey="I" runat="server" Text="Add Item"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

        </table>
        <div class="clear">
        </div>
        <br />
        <%--<asp:GridView ID="gv" runat="server"></asp:GridView>--%>
        <asp:UpdatePanel ID="UpdatePanel10" runat="server">
            <ContentTemplate>
                <asp:TabContainer ID="TabInspection" runat="server" ActiveTabIndex="1" Width="100%"
                    CssClass="Tab" ScrollBars="Auto">
                    <asp:TabPanel ID="tabInspecionDetail" runat="server" HeaderText="Item Detail" Style="position: relative; top: -8px;">
                        <ContentTemplate>
                            <asp:GridView ID="gvInspectionDetail" runat="server" Width="99%" DataKeyNames="Inspection_Report_Detail_ID"
                                AutoGenerateColumns="false"  OnRowDeleting="gvInspectionDetail_RowDeleting"> <%--OnRowCommand="gvInspectionDetail_RowCommand"--%>
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandArgument='<%# Eval("Inspection_Report_Detail_ID")%>'
                                                CommandName="Delete" Text="Delete" OnClientClick="return confirm('Are you sure, want to delete this record?');"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                                    <asp:BoundField DataField="Name" HeaderText="Item / Article Name" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                    <asp:BoundField DataField="Serial_No" HeaderText="Serial No." />
                                    <asp:TemplateField HeaderText="Quantity">
                                        <ItemTemplate>
                                            <%# String.Format("{0:0.##}", Container.DataItem("Quantity"))%>
                                            <%#Container.DataItem("Measurement_Type")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="Status" HeaderText="Status" />--%>
                                    <asp:BoundField DataField="StatusName" HeaderText="Status" />
                                </Columns>
                            </asp:GridView>
                            <br />
                            <table class="tbl-content-cms">
                                <tr>
                                    <td class="tdRight" style="width: 155px;">Reason for Rejection
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRejectionReason" runat="server" Text="" TextMode="MultiLine" CssClass="textBoxLeft" Rows="1" Width="800px"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel ID="tabPOMPRItems" runat="server" HeaderText="PO Detail" Style="position: relative; top: -10px;">
                        <ContentTemplate>
                            <asp:ListView ID="lvTemplate" runat="server">
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" cellspacing="0" width="100%">
                                                    <tr id="Tr2" runat="server" class="Header-Class">
                                                        <th></th>
                                                        <th style="width: 150px">Item ID
                                                        </th>
                                                        <th style="width: 100px">Item / Article Name
                                                        </th>
                                                        <th>Description
                                                        </th>
                                                        <th>Serial No.
                                                        </th>
                                                        <th>Order Quantity
                                                        </th>
                                                        <th>Rec. Quantity
                                                        </th>
                                                        <th>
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
                                    <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"Row-Class","Alternet-Row-Class") %>'>
                                        <td>
                                            <asp:Button ID="btnAdd" runat="server" CommandName="AddItem" Text="Add" CommandArgument='<%# eval("Item_ID") %>'
                                                ValidationGroup="template" />
                                            <%--                                                        <asp:HiddenField ID="hdnFEDRate" runat="server" Value='<%# eval("FED_Rate") %>' />
                                                        <asp:HiddenField ID="hdnTaxRate" runat="server" Value='<%# eval("Tax_Rate") %>' />
                                                        <asp:HiddenField ID="hdnUnitPrice" runat="server" Value='<%# eval("Unit_Price") %>' />
                                            --%>
                                        </td>
                                        <td>
                                            <%#Eval("Item_ID")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblItemName"  Text='<%#Eval("Name")%>' runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtDescription"  ReadOnly="true" TextMode="MultiLine" Rows="1" runat="server" Text='<%# Eval("Item_Description")%>'></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSerialNo" runat="server" Text=""></asp:TextBox>
                                            <asp:HiddenField ID="hdnIsSerialzied" Value='<%# Eval("Is_Serialized")%>' runat="server"></asp:HiddenField>
                                        </td>
 
                                        <td align="right">
                                            <asp:Label ID="lblOrderedQuantity" runat="server" Text='<%# String.Format("{0:0.##}", Eval("Ordered_Quantity"))%> '></asp:Label>
                                            <%--<asp:hiddenfield id="hdnmeasurementtype" runat="server" value='<%#Eval("Measurement_Type")%>'></asp:hiddenfield>--%>
                                        </td>
                                        <td  >
                                            <asp:TextBox ID="txtReceiveQuantity" ValidationGroup="template" SkinID="small-textboxNumeric" Width="100px" runat="server" Text="0"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteReceiveQuantity" runat="server" TargetControlID="txtReceiveQuantity"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                            <asp:RequiredFieldValidator ID="rfvQuantity" ValidationGroup="template" runat="server"
                                                ControlToValidate="txtReceiveQuantity" ErrorMessage="Quantity is required!" Text="*"></asp:RequiredFieldValidator>
                                           
                                        </td>
                                        <td>
                                             <asp:Label ID="lblMeasumenetType" runat="server" Text='<%#Eval("Measurement_Type")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList CssClass="select" SkinID="WithOutJquery" runat="server" ID="ddlStatus"
                                                DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlItemStatus()%>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:ListView>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
        <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_Signatories"
            ExpandControlID="pnlCollapsible_Signatories" TargetControlID="pnlSignatories"
            ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_Signatories" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                Approval
                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlSignatories" runat="server">
            <table class="tbl-content-cms">
                 <tr>
                    <td class="tdRight"><%--Modified By--%>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnModifiedByID" Visible="false" runat="server" />
                                <asp:TextBox ID="txtModifiedBy"  Visible="false" runat="server" MaxLength="30" ReadOnly="True"></asp:TextBox>
                                <asp:TextBox ID="txtModifiedDate" Visible="false" runat="server" MaxLength="10" ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 155px">Prepared By
                    </td>
                    <td class="tdLeft" style="width: 256px; !important">
                        <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPreparedBy" runat="server" MaxLength="30"></asp:TextBox><asp:RequiredFieldValidator
                                    ID="rfvPreparedBy" runat="server" CssClass="error" ErrorMessage="Prepared By is required!"
                                    ControlToValidate="txtPreparedBy" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                <asp:TextBox ID="txtPreparedDate" runat="server" MaxLength="10"></asp:TextBox>
                                <asp:RegularExpressionValidator
                                    ID="revPreparedDate" Enabled="false" runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy!"
                                    ControlToValidate="txtPreparedDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator Enabled="false" ID="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required!"
                                    ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Checked By
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnApproveByID" runat="server" />
                                <asp:TextBox ID="txtApproveBy" runat="server" MaxLength="30" ReadOnly="True"></asp:TextBox>
                                <asp:TextBox ID="txtApproveDate" runat="server" MaxLength="10" ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                                <asp:CheckBox ID="chkApproveByApproved" runat="server" Text="Approved"></asp:CheckBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Comments
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtComments" runat="server" CssClass="textBoxLeft" Width="588px"
                                    Rows="1" TextMode="MultiLine"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter">
                        <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsReceipt" runat="server" ShowSummary="false" CssClass="error"
                                    Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="Center" style="margin-right: 15px;">
                        <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="button" Text="  Save  " />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <div>
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvForwardSummary" runat="server" Width="100%" AutoGenerateSelectButton="false"
                            AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:ss}" DataField="Sent_Date"
                                    HeaderText="Sent Date"></asp:BoundField>
                                <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </asp:Panel>


    </div>


    <script type="text/javascript">
        //function IAmSelectedSendTo(source, eventArgs) {
        //    //ctl00_BodyContentPlaceHolder_txtCOAName
        //    //            document.getElementById('ctl00_BodyContentPlaceHolder_txtPreSalesBy').value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
        //    source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        //}
        function SelectedValue(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var PORef = document.getElementById('<% = txtPORef.ClientID%>');
            PORef.value = evalue;
            var name = source._element.value.split(' | ');
            PORef.value = name[0].trim();
            //source._element.value = name[1].trim();
        }

    </script>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
