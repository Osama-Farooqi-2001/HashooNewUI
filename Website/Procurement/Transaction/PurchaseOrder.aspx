<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    Inherits="PurchaseOrder" CodeFile="PurchaseOrder.aspx.vb" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .web_dialog_overlay {
            position: fixed;
            top: 0;
            right: 0;
            bottom: 0;
            left: 0;
            height: 100%;
            width: 100%;
            margin: 0;
            padding: 0;
            background: #000000;
            opacity: .15;
            filter: alpha(opacity=15);
            -moz-opacity: .15;
            z-index: 101;
            display: none;
        }

        .web_dialog {
            display: none;
            position: fixed;
            background-color: #FFF;
            border: 2px solid #336699;
            font-family: Verdana;
            font-size: 10pt;
            height: 50px;
            left: 50%;
            margin-left: -100px;
            margin-top: -50px;
            padding: 10;
            top: 50%;
            width: 230px;
            z-index: 102;
            -moz-box-shadow: 0 0 010px#333;
            -webkit-box-shadow: 0 0 010px#333;
            box-shadow: 0 0 010px#333;
        }

        .web_dialog_title {
            border-bottom: solid 2px #336699;
            background-color: #336699;
            padding: 4px;
            color: White;
            font-weight: bold;
        }

            .web_dialog_title a {
                color: White;
                text-decoration: none;
            }

        .align_right {
            text-align: right;
        }
    </style>
    <div id="overlay" class="web_dialog_overlay">
    </div>
    <div id="dialog" class="web_dialog">
        <div id="dvText" style="position: relative; top: 16px;">
        </div>
    </div>
    <div class="content-header">
        <p>
            Purchase Order
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -20px;">
        <tr>

            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <div class="tbl-content2" style="padding: 0px;">
        <asp:UpdatePanel ID="UpdatePanel52" runat="server">
            <ContentTemplate>
                <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanel53" runat="server">
            <ContentTemplate>
                <div style="display: none">
                    <asp:TextBox ID="txtTransaction_ID" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtDepartment_ID" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtExpenseType" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtBudgeted" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtCatalogue" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtPRType" runat="server"></asp:TextBox>
                    <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPaymentTerm" runat="server"></asp:TextBox>
                            <asp:TextBox ID="txtSpecialPaymentTerms" runat="server"></asp:TextBox>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:RadioButton ID="IsthislastApproval" runat="server"></asp:RadioButton>
                    <asp:TextBox ID="txtBranch_ID" runat="server"></asp:TextBox>
                    <asp:TextBox ID="lblOwn_Branch_ID" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txthdnApprovalSequence" runat="server"></asp:TextBox>
                    <asp:TextBox ID="Prepare_By_Employee_ID" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtBranch_name" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtApprovals" runat="server" Style="display: none;"></asp:TextBox>
                    <asp:TextBox ID="txtOverGroupCategory" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtOvergroupcategory_ID" runat="server"></asp:TextBox>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
        <table class="tbl-content-cms">
            <tr>

                <td colspan="4">
                    <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                        <ContentTemplate>
                            <asp:LinkButton ID="lbtnRef" runat="server" Visible="false">Print </asp:LinkButton>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hdnPOSD" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hdnPOPTD" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hdnSupplierId" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>

                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel64" runat="server">
                        <ContentTemplate>
                            <asp:LinkButton ID="lbtnPrintSupplier" runat="server" Visible="false">Print</asp:LinkButton>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>


            <tr>
                <td class="tdRight" style="width: 400px;">
                    <asp:Label ID="lblPOiD" runat="server" Text="PO ID" Visible="false"></asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblError12" Visible="true" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                            <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="True" Visible="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error"
                                ErrorMessage="Transaction ID is required!" ControlToValidate="txtTransactionID"
                                Enabled="False">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">
                    <asp:Label ID="lblVersion" Text="Version" runat="server" Visible="false"></asp:Label>
                    &nbsp
                </td>
                <td>
                    <asp:Label ID="txtVersion" runat="server" Visible="false"> </asp:Label>

                </td>

            </tr>


            <tr>
                <td></td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel56" runat="server">
                        <ContentTemplate>
                            <asp:CheckBox ID="chkShowNonCataloguePR" runat="server" Text="Show Non-Catalogue PR(s)." Width="300px" AutoPostBack="true" OnCheckedChanged="chkShowNonCataloguePR_CheckedChanged"></asp:CheckBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr>
                <td></td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel83" runat="server">
                        <ContentTemplate>
                            <asp:CheckBox ID="chkIsOneTimeSupplier" Enabled="false" runat="server" Text="One Time Supplier" Width="200px" AutoPostBack="true" OnCheckedChanged="chkIsOneTimeSupplier_CheckedChanged"></asp:CheckBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Supplier <span class="error">*</span>
                </td>

                <td class="tdLeft">
                    <div id="divOneTimeSupplier" runat="server">
                        <asp:UpdatePanel ID="UpdatePanel84" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtOneTimeSupplier" Visible="false" runat="server" AutoPostBack="true" MaxLength="50"></asp:TextBox>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div id="divSupplier" runat="server">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSupplier" runat="server" AutoPostBack="true" OnTextChanged="txtSupplier_TextChanged" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSupplier" runat="server" ControlToValidate="txtSupplier"
                                    ErrorMessage="Supplier is required." CssClass="error" Display="Dynamic" EnableClientScript="True">
                                </asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetSupplierList"
                                    TargetControlID="txtSupplier" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplierID">
                                </asp:AutoCompleteExtender>
                                <div id="Div3">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </td>
                <td class="tdRight" style="width: 1560px;">PO Date <span class="error">*</span>
                </td>
                <td class="tdLeft" style="width: 357px;">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTransactionDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                            <asp:Image ID="imgTransactionDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:CalendarExtender ID="txtTransactionDate_CalendarExtender" runat="server" Format="dd/MM/yyyy"
                                CssClass="MyCalendar" Enabled="True" TargetControlID="txtTransactionDate" PopupButtonID="imgTransactionDate">
                            </asp:CalendarExtender>
                            <asp:RegularExpressionValidator ID="revTransactionDate" runat="server" CssClass="error"
                                ErrorMessage="Transaction Date is required as dd/mm/yyyy!" EnableViewState="False"
                                ControlToValidate="txtTransactionDate" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvTransactionDate" runat="server" CssClass="error"
                                ErrorMessage="Transaction Date is required!" EnableViewState="False" ControlToValidate="txtTransactionDate">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Contact Person <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtContactPerson" Enabled="false" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Address <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtAddress" Enabled="false" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Contact No. <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtContactNo" Enabled="false" runat="server"></asp:TextBox>
                            <asp:RegularExpressionValidator
                                ID="revContactNo"
                                runat="server"
                                ControlToValidate="txtContactNo"
                                ErrorMessage="Only numbers allowed."
                                ValidationExpression="^\d+$"
                                Display="Dynamic"
                                ForeColor="Red">
                            </asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Email <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtEmail" Enabled="false" runat="server"></asp:TextBox>
                           <%--<asp:RegularExpressionValidator
                                ID="revEmail"
                                runat="server"
                                ControlToValidate="txtEmail"
                                ErrorMessage="Please enter a valid email address."
                                ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}(\\.[a-zA-Z]{2,})*$"
                                Display="Dynamic"
                                ForeColor="Red">
                            </asp:RegularExpressionValidator>--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Sales Tax No. <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSalesTaxNo" Enabled="false" runat="server"></asp:TextBox>
                            <asp:RegularExpressionValidator
                                ID="revtxtSalesTaxNo"
                                runat="server"
                                ControlToValidate="txtSalesTaxNo"
                                ErrorMessage="Only numbers allowed."
                                ValidationExpression="^\d+$"
                                Display="Dynamic"
                                ForeColor="Red">
                            </asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">NTN <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtNTNNo" runat="server" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hdnSupplierUserID" runat="server"></asp:HiddenField>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </tr>
            <tr>
                <td class="tdRight">Delivery Date <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel44" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtDeliveryDate" runat="server" SkinID="small-textbox" />
                            <asp:Image ID="imgtxtDeliveryDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:CalendarExtender ID="txtDeliveryDate_CalendarExtender" Format="dd/MM/yyyy"
                                runat="server" Enabled="True" TargetControlID="txtDeliveryDate" PopupButtonID="imgtxtDeliveryDate">
                            </asp:CalendarExtender>
                            <asp:RequiredFieldValidator ID="rfvDeliveryDate" runat="server" ControlToValidate="txtDeliveryDate"
                                CssClass="error" EnableViewState="False" ErrorMessage="Delivery Date is required." ValidationGroup="valSUpplier" EnableClientScript="true"> </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revDeliveryDate" EnableClientScript="true" runat="server" ControlToValidate="txtDeliveryDate"
                                CssClass="error" EnableViewState="False" ErrorMessage="Delivery Date is required as dd/mm/yyyy!"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            <asp:TextBox ID="txtPOTime" Width="68px" runat="server" SkinID="small-textbox" meta:resourcekey="txtTimeFromResource1" ValidationGroup="vgrpUpdateTask"></asp:TextBox>
                            <ajaxToolkit:MaskedEditExtender ID="TimeEditExtender" TargetControlID="txtPOTime" Mask="99:99" MaskType="Time" AcceptAMPM="true" CultureAMPMPlaceholder="" CultureName="en-us" MessageValidatorTip="true" runat="server">
                            </ajaxToolkit:MaskedEditExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">RFQ No. <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:TextBox ID="txtImportRefNo" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvImportRefNo" runat="server" ControlToValidate="txtImportRefNo"
                        CssClass="error" ErrorMessage="RFQ No. is required." ValidationGroup="valSUpplier" EnableClientScript="true"> </asp:RequiredFieldValidator>
                </td>

            </tr>

            <tr>

                <td class="tdRight">RFQ Date <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel57" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtRFQDate" runat="server" SkinID="small-textbox" />
                            <asp:Image ID="imgRFQDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:CalendarExtender ID="txtRFQDate_CalendarExtender1" Format="dd/MM/yyyy"
                                runat="server" Enabled="True" TargetControlID="txtRFQDate" PopupButtonID="imgRFQDate">
                            </asp:CalendarExtender>
                            <asp:RequiredFieldValidator ID="rfvRFQDAte" runat="server" ControlToValidate="txtRFQDate"
                                CssClass="error" ErrorMessage="RFQ Date is required." ValidationGroup="valSUpplier" EnableClientScript="true"> </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="retxtDate" EnableClientScript="true" runat="server" ControlToValidate="txtRFQDate"
                                CssClass="error" EnableViewState="False" ErrorMessage="RFQ Date is required as dd/mm/yyyy!"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">
                    <asp:Label ID="lblRFQType" runat="server"> RFQ Type <span class="error">*</span>  </asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel61" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlRFQType" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvRFQType" runat="server" ControlToValidate="ddlRFQType" InitialValue="0"
                                ErrorMessage="RFQ Type is required." CssClass="error" ValidationGroup="valSUpplier" EnableClientScript="true"></asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>

            <tr>

                <td class="tdRight">Delivery Terms <span class="error">*</span>
                </td>
                <td class="tdLeft" style="width: 411px;">
                    <asp:UpdatePanel ID="UpdatePanel59" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlDeliveryTerms" runat="server">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rfvDeliveryTerms" runat="server" ControlToValidate="ddlDeliveryTerms" InitialValue="0"
                                ErrorMessage="Delivery Terms is required." CssClass="error" EnableClientScript="true" ValidationGroup="valSUpplier"></asp:RequiredFieldValidator>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">
                    <asp:Label ID="lblCompetitiveBidding" runat="server">Bidding Type <span class="error">*</span>  </asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel60" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlCompetitiveBidding" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvCompetitiveBidding" runat="server" ControlToValidate="ddlCompetitiveBidding" InitialValue="0"
                                ErrorMessage="Bidding Type is required." CssClass="error" EnableClientScript="true" ValidationGroup="valSUpplier"></asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>
            <tr>
                <td class="tdRight">MC Purchase Order <span class="error">*</span> 
                </td>
                <td class="tdLeft" style="width: 411px;">
                    <asp:UpdatePanel ID="UpdatePanel85" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlMCPO" runat="server">
                                <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvMCPO" runat="server" ControlToValidate="ddlMCPO" InitialValue=""
                                ErrorMessage="MC PO is required." CssClass="error" EnableClientScript="true"></asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">
                    <asp:UpdatePanel ID="UpdatePanel81" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblCReduction" Text="Cost Reduction" runat="server"></asp:Label>
                            &nbsp;
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel82" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtCReduction" runat="server" placeholder="Cost Reduction"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td colspan="2"></td>
                <td class="tdRight">
                    <asp:UpdatePanel ID="UpdatePanel79" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblCAvoidance" Text="Cost Avoidance" runat="server" Visible="true"></asp:Label>
                            &nbsp;
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel80" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtCAvoidance" runat="server" placeholder="Cost Avoidance" Visible="true"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </td>
            </tr>
            <tr>

                <td class="tdRight">
                    <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblIscatalogue" Text="Catalogue" runat="server" Visible="false">   </asp:Label>&nbsp;
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                        <ContentTemplate>
                            <asp:RadioButton ID="rdbListedItems1" Text="Yes" runat="server" GroupName="A"
                                Visible="false" Enabled="false" />
                            <asp:RadioButton ID="rdbUnListedItems2" Text="No" runat="server" GroupName="A"
                                Visible="false" Enabled="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">
                    <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblExpenditureType" Text="Expenditure Type" runat="server" Visible="false">   </asp:Label>&nbsp; 
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="ExpenditureTypeName" runat="server" ReadOnly="true" Visible="false">
                            </asp:TextBox>
                            <div style="display: none">
                                <asp:TextBox ID="ItemTypeID" runat="server" ReadOnly="true">
                                </asp:TextBox>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>


            </tr>
            <tr>

                <td class="tdRight">
                    <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblPoType" Text="PO Type" runat="server" Visible="false">   </asp:Label>&nbsp; 
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td>
                    <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlPRType" runat="server" Enabled="false" Visible="false">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlCERType" AutoPostBack="True" runat="server" Visible="false">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddlCERType" runat="server" ControlToValidate="ddlCERType"
                                ErrorMessage="CER Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">
                    <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblBudgeted" runat="server" Text="Budgeted" Visible="false"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdleft">
                    <asp:UpdatePanel ID="UpdatePanel51" runat="server">
                        <ContentTemplate>
                            <asp:CheckBox ID="Budgeted" runat="server" Enabled="false" Visible="false"></asp:CheckBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Subject
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtComment" runat="server" Enabled="True" Width="500px" TextMode="SingleLine"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">Payment Terms <span class="error">*</span>
                </td>
                <td class="tdLeft" style="width: 625px;">
                    <asp:UpdatePanel ID="UpdatePanel58" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlPaymentTerms" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentTerms_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:TextBox ID="txtPaymentTerms" MaxLength="500" placeholder="Payment Terms" runat="server" Visible="false"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="rfvPaymentTerms" runat="server" ControlToValidate="ddlPaymentTerms" InitialValue="0"
                                ErrorMessage="Payment Terms is required." CssClass="error" EnableClientScript="true" ValidationGroup="valSUpplier"></asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>

            <%--hussain code for cer type Aug-22--%>
            <%--<tr>
                        <td class="tdRight">
                <asp:UpdatePanel runat="server">
                    <ContentTemplate>
                            <asp:Label ID="lblCERType" runat="server" Visible="false"> CER Type <span class="error">*</span> </asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
                        </td>
                        <td>
                             <asp:UpdatePanel runat="server">
                    <ContentTemplate>
                            <asp:DropDownList ID="ddlCERType" AutoPostBack="True" runat="server" Visible="false">  
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddlCERType" runat="server" ControlToValidate="ddlCERType"
                                ErrorMessage="CER Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
                        </td>
                    </tr>--%>
            <tr>
                <td class="tdRight">
                    <asp:Label ID="lblStatus" runat="server" Font-Size="11px"> Status <span class="error">*</span> </asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlStatus" runat="server" Enabled="false" AutoPostBack="true">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" CssClass="error" ErrorMessage="Status is required!"
                                EnableViewState="False" ControlToValidate="ddlStatus">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">
                    <asp:Label ID="isClosed" runat="server" Text="Closed" Visible="false"> </asp:Label>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel988" runat="server">
                        <ContentTemplate>
                            <asp:CheckBox ID="chkIsClosed" runat="server" Enabled="false" Visible="false" AutoPostBack="true" OnCheckedChanged="chkIsClosed_CheckedChanged"></asp:CheckBox>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>

        </table>

        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
            <ContentTemplate>
                <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender1" runat="server"
                    CollapseControlID="pnlCollapsible_SourceDetail" ExpandControlID="pnlCollapsible_SourceDetail"
                    TargetControlID="pnlSourceDetail" ImageControlID="ImgSourceDetail" Enabled="true"
                    ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_SourceDetail" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="ImgSourceDetail" runat="server" ImageAlign="AbsMiddle" />
                        <span style="position: relative; left: 5px;">PR Detail</span>
                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
                    </p>

                </asp:Panel>
                <asp:Panel ID="pnlSourceDetail" runat="server">

                    <div style="margin-bottom: 10px; height: 150px; overflow-y: scroll; overflow-x: hidden">
                        <asp:GridView ID="gvPOSourceDetail" runat="server" ShowFooter="True" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" DataKeyNames="Source_Transaction_ID" AllowPaging="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkselect" runat="server" UseContextKey="True" Checked='<%# (Eval("Checked")) %>' onclick="onclickChkTrunsactionID(this)" OnCheckedChanged="chkselect_CheckedChanged" AutoPostBack="true"></asp:CheckBox>

                                        <div style="display: none;">
                                            <table>
                                                <asp:Label ID="ID" Text='<%# Eval("Source_Transaction_ID")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblExpenseType" Text='<%# Eval("Expenditure_Type_Name")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblBudgeted" Text='<%# Eval("Budgeted")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblCatalogue" Text='<%# Eval("Catalogue")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblPRType" Text='<%# Eval("PRType")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblBranch_ID" Text='<%# Eval("Branch_ID")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblFristlevelCategory" Text='<%# Eval("Frist_level_Category")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblDepartmentID" Text='<%# Eval("Department_ID")%>' runat="server"></asp:Label>
                                            </table>
                                        </div>

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PR ID">
                                    <ItemTemplate>
                                        <a href='<%# "../../Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&AMRID=" + DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID").ToString %>'
                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Source_Transaction_ID").ToString %>);" target="_blank">
                                            <%# DataBinder.Eval(Container.DataItem, "Source_Transaction_ID").ToString%>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Property">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Branch_Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Article Name" ItemStyle-Wrap="true">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Item_Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Department">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Expenditure Type">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Expenditure_Type_Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PR Type">
                                    <ItemTemplate>
                                        <%#Container.DataItem("PRType")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Budget Status">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Budgeted")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Catalogue Status">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Catalogue")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Supplier">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Supplier_Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Over Group Category">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Frist_level_Category")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                    <ContentTemplate>

                                        <asp:Button ID="btnLoadItems" runat="server" Width="100px" CssClass="button" Text="Add Item"
                                            Visible="false"></asp:Button>


                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>


                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>



        <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemServices" runat="server" CollapseControlID="pnlCollapsible_ItemServices"
            ExpandControlID="pnlCollapsible_ItemServices" TargetControlID="pnlItemServices"
            ImageControlID="imgItemServices" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="False" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>

        <asp:Panel ID="pnlCollapsible_ItemServices" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgItemServices" runat="server" ImageAlign="AbsMiddle" />
                Item / Article Detail
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlItemServices" runat="server">
            <div class="clear">
            </div>

            <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvPOItemDetail" runat="server" ShowFooter="True" AutoGenerateColumns="false"
                        AutoGenerateSelectButton="false" Width="100%" DataKeyNames="SNO"
                        SkinID="WithOutPaging">
                        <Columns>

                            <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
                            <asp:TemplateField HeaderText="ID" Visible="false">
                                <ItemTemplate>
                                    <%#Container.DataItem("PO_Item_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PR ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("Source_Transaction_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Category">
                                <ItemTemplate>
                                    <%#Container.DataItem("Category_Name")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Item ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("Item_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Item / Article Name">
                                <ItemTemplate>
                                    <%#Container.DataItem("Item_Name")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Description / Specifications">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtItemDescriptionEdit" runat="server" Enabled="true" TextMode="MultiLine"
                                        Text='<%# Container.DataItem("Item_Description") %>' Rows="2" Height="10px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Requested Qty">
                                <ItemTemplate>
                                    <%#String.Format("{0:0.##}",Container.DataItem("Requested_Quantity"))%>
                                    <div style="display: none">
                                        <asp:TextBox ID="txtOrderedQuantity" runat="server" Text='<%#Container.DataItem("Requested_Quantity")%> '></asp:TextBox>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Balance Qty">
                                <ItemTemplate>
                                    <%#String.Format("{0:0.##}",Container.DataItem("Unordered_Quantity"))%>
                                    <asp:HiddenField ID="hdnUnorderedQuantity" runat="Server" Value='<%#Container.DataItem("Unordered_Quantity")+Container.DataItem("Ordered_Quantity")%> ' />
                                    <div style="display: none">
                                        <asp:TextBox ID="txtUnorderedQuantity" runat="server" Text='<%#Container.DataItem("Unordered_Quantity")%> '></asp:TextBox>
                                    </div>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Order Qty">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtItemQuantityEdit" ReadOnly="false" runat="server" Style="width: 60px"
                                        SkinID="small-textboxNumeric" Text='<%# Convert.ToDecimal(Container.DataItem("Ordered_Quantity")).ToString("###,##0")%> '></asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvItemQuantityEdit" runat="server" CssClass="error"
                                        EnableClientScript="False" ControlToValidate="txtItemQuantityEdit" ErrorMessage="Quantity is required."
                                        EnableViewState="False" Enabled="true">*</asp:RequiredFieldValidator>

                                    <asp:FilteredTextBoxExtender ID="ftbtxtItemQuantityEdit" runat="server"
                                        TargetControlID="txtItemQuantityEdit" FilterType="Numbers" />

                                    <asp:RegularExpressionValidator ID="revItemQuantityEdit" runat="server" CssClass="error"
                                        ErrorMessage="Only numeric value is allowed in Quantity!" ControlToValidate="txtItemQuantityEdit"
                                        Enabled="true" EnableClientScript="False" ValidationExpression="^[-+]?\d+(\.\d+)?$">*</asp:RegularExpressionValidator>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="UoM">
                                <ItemTemplate>
                                    <%#Container.DataItem("Measurment_Type_Name")%>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Unit Price">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtItemUnitPriceEdit" Enabled="false" runat="server" SkinID="small-textboxNumeric"
                                        Text='<%# String.Format("{0:##,##0.##}",Container.DataItem("Unit_Price"))%> ' Width="60px"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbtxtItemUnitPriceEdit" runat="server" ValidChars="0123456789."
                                        FilterMode="ValidChars" TargetControlID="txtItemUnitPriceEdit" />
                                    <asp:RequiredFieldValidator ID="rfvItemUnitPriceEdit" runat="server" CssClass="error"
                                        EnableClientScript="False" ControlToValidate="txtItemUnitPriceEdit" ErrorMessage="Unit Price is required!"
                                        EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revItemUnitPriceEdit" runat="server" CssClass="error"
                                        ErrorMessage="Only numeric value is allowed in Unit Price!" ControlToValidate="txtItemUnitPriceEdit"
                                        Enabled="False" EnableClientScript="False" ValidationExpression="^[-+]?\d+(\.\d+)?$">*</asp:RegularExpressionValidator>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Gross Purchase Value" Visible="false">
                                <ItemTemplate>
                                    <%#String.Format("{0:##,##0.##}", Container.DataItem("Total_Amount"))%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Price (Excl. GST)">
                                <ItemTemplate>
                                    <%#String.Format("{0:##,##0.##}", Container.DataItem("Net_Amount"))%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="GST %" Visible="true">

                                <ItemTemplate>

                                    <asp:DropDownList ID="ddlgsttax" runat="server" AppendDataBoundItems="true"
                                        DataSource='<%#fillddlGst()%>' DataTextField="GstTax" DataValueField="GstTax" SelectedValue='<%# Bind("GstTax")%>'>
                                        <asp:ListItem Value="0.00" Text="N/A"></asp:ListItem>
                                    </asp:DropDownList>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="GST Amount">
                                <ItemTemplate>
                                    <asp:TextBox ID="txttotalamount" Enabled="false" Text='<%#String.Format("{0:##,##0.##}", Container.DataItem("TotalPer"))%>' runat="server" SkinID="small-textboxNumeric"
                                        MaxLength="10" Width="80px"></asp:TextBox>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Amount (Incl. GST)">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTaxValue" Enabled="false" Text='<%#String.Format("{0:##,##0.##}", Container.DataItem("TotalTaxValue"))%>' runat="server" SkinID="small-textboxNumeric"
                                        MaxLength="10" Width="100px"></asp:TextBox>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Delivery Location">
                                <ItemTemplate>
                                    <%#Container.DataItem("Branch_Name")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Phone No.">
                                <ItemTemplate>
                                    <%#Container.DataItem("Phone_No")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PO Price History">
                                <ItemTemplate>
                                    <a href='<%# "../../Procurement/Reports/POItemCostDetailReport.aspx?Item_ID=" & DataBinder.Eval(Container.DataItem, "Item_ID")%>'
                                        onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Item_ID")%>);"
                                        target="_blank">View </a>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField Visible="false">
                                <ItemTemplate>
                                    <%#Container.DataItem("MPR_Item_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField Visible="false">
                                <ItemTemplate>
                                    <%#Container.DataItem("AMR_Item_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PO ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("PO_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
            <div class="clear">
            </div>
            <table class="tbl-content-cms">
                <tr>
                    <td colspan="8" align="center">
                        <asp:UpdatePanel ID="updpnlCalculate" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnCalculate" runat="server" Text="Calculate Price" Visible="false" />
                                <div class="clear">
                                </div>
                                <br />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight"></td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTotalValue" runat="server" SkinID="small-textboxNumeric" ReadOnly="True" Visible="false"
                                    Text="0"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <asp:UpdatePanel ID="UpdatePanel43" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtGrossValue" runat="server" SkinID="small-textboxNumeric" ReadOnly="True" Visible="false"
                                    Text="0"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>

                    <%--                    <td class="tdRight">Currency
                    </td>--%>
                    <td style="display: none;">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCurrency" runat="server" SkinID="WithOutJquery">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCurrency" Enabled="false" runat="server" CssClass="error" ErrorMessage="Currency is required!"
                                    EnableViewState="False" ControlToValidate="ddlCurrency">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

            </table>
        </asp:Panel>

        <asp:UpdatePanel ID="updpnl_ClosureAttachment" runat="server">

            <ContentTemplate>

                <asp:CollapsiblePanelExtender ID="pnl_ClosureAttachment" runat="server"
                    CollapseControlID="pnlCollapsible_AttachmentClosureHeader"
                    Collapsed="False"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                    ExpandControlID="pnlCollapsible_AttachmentClosureHeader"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    ImageControlID="ImageClosureAttachment"
                    TargetControlID="pnlCollapsible_AttachmentClosure">
                </asp:CollapsiblePanelExtender>

                <asp:Panel ID="pnlCollapsible_AttachmentClosureHeader" runat="server" CssClass="collapsible-header" Visible="false">

                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="ImageClosureAttachment" runat="server" ImageAlign="AbsMiddle" />
                        Closure Attachment
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
                    </p>

                </asp:Panel>

                <asp:Panel ID="pnlCollapsible_AttachmentClosure" runat="server" CssClass="tbl-content-cms" Visible="false">

                    <asp:UpdatePanel ID="UpdatePanel63" runat="server">
                        <ContentTemplate>

                            <asp:GridView ID="gvClosureAttachment" runat="server" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="false" DataKeyNames="PO_Attachment_Detail_ID"
                                OnRowDeleting="gvClosureAttachment_RowDeleting"
                                ShowFooter="true" Width="100%" AllowPaging="false"
                                SkinID="WithOutPaging">
                                <Columns>

                                    <asp:TemplateField>
                                        <FooterTemplate>
                                            <asp:LinkButton ID="btnAttachmentAdd" runat="server" CommandName="Add" Text="Add"></asp:LinkButton>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnAttachmentDel" runat="server" CommandName="Delete" Text="Delete"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ID">
                                        <ItemTemplate>
                                            <%#Container.DataItem("PO_Attachment_Detail_ID")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Attachment Type">
                                        <FooterTemplate>
                                            <asp:DropDownList ID="ddlPOAttachmentTypeAdd" runat="server" DataSource='<%#fillddlPOAttachmentType()%>'
                                                DataTextField="PO_Attachment_Type_Name" SkinID="WithOutJquery" DataValueField="PO_Attachment_Type_ID">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvPOAttachmentTypeAdd" runat="server" ControlToValidate="ddlPOAttachmentTypeAdd"
                                                CssClass="error" EnableClientScript="False" Enabled="False" EnableViewState="False"
                                                ErrorMessage="Attachment Type is required!">*</asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <%#Container.DataItem("PO_Attachment_Type_Name")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Attachment">
                                        <FooterTemplate>
                                            <asp:FileUpload ID="fuAttachmentAdd" runat="server" CssClass="textBoxLeftSmall" Width="250px" />
                                            <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" ControlToValidate="fuAttachmentAdd"
                                                CssClass="error" EnableClientScript="False" Enabled="False" EnableViewState="False"
                                                ErrorMessage="Attachment is required.">*</asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="hlAttachmentView" runat="server" CommandArgument='<%# IIf(UserProfileInfo.GetProfile.CompanyID.ToString() = "1", System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "PSL/POAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString(), System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "HHL/POAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click">View</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="Attachment" HeaderText="File" />

                                    <asp:TemplateField HeaderText="Attachment Ref No.">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtAttachmentRefNoEdit" runat="server" Text='<%# Container.DataItem("Attachment_Ref_No") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server"></asp:TextBox>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <%#Container.DataItem("Attachment_Ref_No")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>

                        <Triggers>
                            <asp:PostBackTrigger ControlID="gvClosureAttachment" />
                        </Triggers>

                    </asp:UpdatePanel>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>

        <ajaxToolkit:CollapsiblePanelExtender ID="cpegvAttachmentDetail" runat="server" CollapseControlID="pnlgvAttachmentDetail"
            ExpandControlID="pnlgvAttachmentDetail" TargetControlID="mainPanel"
            ImageControlID="imgAttachmentDetail" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>

        <asp:Panel ID="pnlgvAttachmentDetail" runat="server" CssClass="collapsible-header">

            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgAttachmentDetail" runat="server" ImageAlign="AbsMiddle" />
                Attachment
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="mainPanel" runat="server" CssClass="tbl-content-cms">
            <%-- Note: Please exclude special characters from file name.
                       <br />
                       <br />--%>
            <div class="clear">
            </div>

            <asp:GridView ID="gvAttachmentDetail" runat="server" AutoGenerateColumns="false"
                AutoGenerateSelectButton="false" DataKeyNames="PO_Attachment_Detail_ID"
                OnRowDeleting="gvAttachmentDetail_RowDeleting"
                ShowFooter="true" Width="100%" AllowPaging="false"
                SkinID="WithOutPaging">
                <Columns>

                    <asp:TemplateField>
                        <FooterTemplate>
                            <asp:LinkButton ID="btnAttachmentAdd" runat="server" CommandName="Add" Text="Add"></asp:LinkButton>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnAttachmentDel" runat="server" CommandName="Delete" Text="Delete"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ID">
                        <ItemTemplate>
                            <%#Container.DataItem("PO_Attachment_Detail_ID")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Attachment Type">
                        <FooterTemplate>
                            <asp:DropDownList ID="ddlPOAttachmentTypeAdd" runat="server" DataSource='<%#fillddlPOAttachmentType()%>'
                                DataTextField="PO_Attachment_Type_Name" SkinID="WithOutJquery" DataValueField="PO_Attachment_Type_ID">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvPOAttachmentTypeAdd" runat="server" ControlToValidate="ddlPOAttachmentTypeAdd"
                                CssClass="error" EnableClientScript="False" Enabled="False" EnableViewState="False"
                                ErrorMessage="Attachment Type is required!">*</asp:RequiredFieldValidator>
                        </FooterTemplate>
                        <ItemTemplate>
                            <%#Container.DataItem("PO_Attachment_Type_Name")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Attachment">
                        <FooterTemplate>
                            <asp:FileUpload ID="fuAttachmentAdd" runat="server" CssClass="textBoxLeftSmall" Width="250px" />
                            <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" ControlToValidate="fuAttachmentAdd"
                                CssClass="error" EnableClientScript="False" Enabled="False" EnableViewState="False"
                                ErrorMessage="Attachment is required.">*</asp:RequiredFieldValidator>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="hlAttachmentView" runat="server" CommandArgument='<%# IIf(UserProfileInfo.GetProfile.CompanyID.ToString() = "1", System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "PSL/POAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString(), System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "HHL/POAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click">View</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="Attachment" HeaderText="File" />
                    <asp:TemplateField HeaderText="Attachment Ref No.">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAttachmentRefNoEdit" runat="server" Text='<%# Container.DataItem("Attachment_Ref_No") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <%#Container.DataItem("Attachment_Ref_No")%>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Visible To Supplier">
                        <ItemTemplate>
                            <asp:Label ID="txtSupplier_Show" runat="server" UseContextKey="True" Text='<%# Container.DataItem("Is_Supplier_Show")%>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:CheckBox ID="txtSupplier_Show" runat="server"></asp:CheckBox>
                        </FooterTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </asp:Panel>

        <ajaxToolkit:CollapsiblePanelExtender ID="cpegvSpecialTerms" runat="server" CollapseControlID="pnlCollapsible_SpecialTerms"
            ExpandControlID="pnlCollapsible_SpecialTerms" TargetControlID="pnl_SpecialTC" Collapsed="true"
            ImageControlID="imgSpecialTermsDetail" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>

        <asp:Panel ID="pnlCollapsible_SpecialTerms" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgSpecialTermsDetail" runat="server" ImageAlign="AbsMiddle" />
                Special Terms & Conditions 
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnl_SpecialTC" runat="server">

            <asp:UpdatePanel ID="UpdatePanel62" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvSpecialTerms" ShowFooter="true" runat="server" OnRowCommand="gvSpecialTerms_RowCommand" AutoGenerateColumns="false"
                        AutoGenerateSelectButton="false" Width="100%" DataKeyNames="Special_Terms_ID"
                        SkinID="WithOutPaging">
                        <Columns>

                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <%#Eval("Special_Terms_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkPaymentDetail" CssClass="hiddencol" runat="server" Enabled="false" UseContextKey="True" Checked='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "Checked")) %>' AutoPostBack="true" />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnPaymentDetailAdd" runat="server" CommandName="Add" CommandArgument="<%# Container.DataItemIndex%>" Text="Add"></asp:LinkButton>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Special Terms & Conditions" ItemStyle-Width="2000px">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSpecialPayment_Term" Width="1230px" placeholder="Special Terms & Conditions" Height="150px" TextMode="MultiLine" MaxLength="4000" runat="server" Enabled="true" UseContextKey="True" Text='<%# Eval("Special_Terms")%>'></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtSpecialPayment_Term" Width="1230px" placeholder="Special Terms & Conditions" Height="150px" TextMode="MultiLine" MaxLength="4000" runat="server"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>

        <br />

        <ajaxToolkit:CollapsiblePanelExtender ID="PaymentDetail" runat="server" CollapseControlID="pnlCollapsible_PayDetail"
            ExpandControlID="pnlCollapsible_PayDetail" TargetControlID="pnlPayDetail"
            ImageControlID="imgPayDetail" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>

        <asp:Panel ID="pnlCollapsible_PayDetail" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgPayDetail" runat="server" ImageAlign="AbsMiddle" />
                Terms & Conditions
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlPayDetail" runat="server">


            <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvpaymentTerm" runat="server" ShowFooter="False" AutoGenerateColumns="false"
                        AutoGenerateSelectButton="false" Width="100%" DataKeyNames="GeneralTermID"
                        SkinID="WithOutPaging">
                        <Columns>

                            <asp:TemplateField HeaderText="ID" Visible="false">
                                <ItemTemplate>
                                    <%#Container.DataItem("GeneralTermID")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkPaymentDetail" runat="server" UseContextKey="True" Checked='<%# Container.DataItem("Checked")%>' AutoPostBack="true" OnCheckedChanged="chkPaymentDetail_CheckedChanged" />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnPaymentDetailAdd" runat="server" CommandName="Add" CommandArgument="<%# Container.DataItemIndex%>" Text="Add"></asp:LinkButton>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Terms & Conditions">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtPayment_Term" Width="900px" TextMode="MultiLine" runat="server" Enabled='<%# Container.DataItem("tEnabled")%>' UseContextKey="True" Text='<%# Container.DataItem("PO_Payment_Term_Description")%>'></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtPayment_Term" Width="900px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>



                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>



        <ajaxToolkit:CollapsiblePanelExtender ID="cpeApprovals" runat="server" CollapseControlID="pnlCollapsible_Approvals"
            ExpandControlID="pnlCollapsible_Approvals" TargetControlID="pnlApprovals" ImageControlID="imgApprovals"
            Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="False" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>

        <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgApprovals" runat="server" ImageAlign="AbsMiddle" />
                Approval
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
            </p>
        </asp:Panel>

        <asp:Panel ID="pnlApprovals" runat="server">
            <table class="tbl-content-cms">
                <tr>
                    <td class="tdRight" style="width: 240px">Prepared By
                    </td>
                    <td class="tdLeft" style="width: 200px">
                        <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPreparedBy" runat="server" EnableTheming="false" CssClass="DropDown"
                                    Style="width: 200px !important">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" EnableViewState="False"
                                    CssClass="error" ErrorMessage="Prepared By is required!" ControlToValidate="ddlPreparedBy">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <asp:HiddenField ID="hdnEmployeeEmail" runat="server" />
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPreparedDate" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error"
                                    ErrorMessage="Prepared date is required as dd/mm/yyyy!" ControlToValidate="txtPreparedDate"
                                    EnableViewState="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <%--  <td class="tdRight" style="width: 240px" >Email
                    </td>--%>
                    <%--  <td class="tdLeft" style="width: 200px" > --%>
                    <asp:UpdatePanel ID="UpdatePanel55" runat="server" Visible="false">
                        <ContentTemplate>
                            <asp:Label ID="lblInitiatorEmail" runat="server"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <%--</td>--%>
                    <%-- <td class="tdRight">Contact No.
                    </td>--%>
                    <%--<td class="tdLeft">--%>
                    <asp:UpdatePanel ID="UpdatePanel54" runat="server" Visible="false">
                        <ContentTemplate>
                            <asp:Label ID="lblInitiatorPhoneNo" runat="server"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <%--  </td>--%>
                </tr>
                <tr style="display: none;">
                    <td class="tdRight">Modified By
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlModifiedBy" runat="server" EnableTheming="false" CssClass="DropDown"
                                    Style="width: 200px !important">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtModifiedDate" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td class="tdRight">Status Changed By
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel38" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatusChangedBy" runat="server" EnableTheming="false" CssClass="DropDown"
                                    Style="width: 200px !important">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel39" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtStatusChangedDate" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApprovedBy1PM" runat="server" Text="Approval 1 PM" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved1By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel29" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved1Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                                <asp:DropDownList ID="ddlIsApproved1" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval1')" SkinID="WithOutJquery" Visible="False">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval2HOD" runat="server" Text="Approval 2 HOD" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved2By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel45" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved2Date" runat="server" Visible="False"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval2" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval2')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval3DF" runat="server" Text="Approval 3 DF" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel47" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved3By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel48" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved3Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval3" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval3')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval4GM" runat="server" Text="Approval 3 GM" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel49" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved4By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel50" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved4Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval4" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval4')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval5" runat="server" Text="Approval 5 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved5By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel42" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved5Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval5" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval5')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval6" runat="server" Text="Approval 6 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel65" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved6By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel66" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved6Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval6" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval6')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval7" runat="server" Text="Approval 7 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel67" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved7By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel68" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved7Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval7" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval7')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval8" runat="server" Text="Approval 8 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel69" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved8By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel70" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved8Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval8" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval8')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval9" runat="server" Text="Approval 9 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel71" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved9By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel72" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved9Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval9" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval9')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval10" runat="server" Text="Approval 10 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel73" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved10By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel74" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved10Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval10" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval10')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval11" runat="server" Text="Approval 11 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel75" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved11By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel76" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved11Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval11" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval11')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblApproval12" runat="server" Text="Approval 12 PO" Visible="False"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel77" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlApproved12By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel78" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApproved12Date" runat="server" Visible="False" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlIsApproval12" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval12')" SkinID="WithOutJquery" Visible="False" Enabled="false">
                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Sent back for initiator" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblSuppAck" runat="server" Visible="false" Text="Supplier Acknowledgement"></asp:Label>
                    </td>
                    <td class="tdLeft" style="padding-bottom: 8px;">
                        <asp:UpdatePanel ID="UpdatePanel46" runat="server">
                            <ContentTemplate>

                                <asp:RadioButtonList ID="rbIsApprovedBySupplier" runat="server" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="rbIsApprovedBySupplier_SelectedIndexChanged" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="True" Text="Accept"></asp:ListItem>
                                    <asp:ListItem Value="False" Text="Decline"></asp:ListItem>
                                </asp:RadioButtonList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:Label ID="lblAcceptanceDate" runat="server" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" Visible="false"></asp:Label>
                    </td>
                </tr>

            </table>

            <table width="100%" class="tbl-content-cms" border="0">

                <tr>
                    <%--<td class="tdRight">Comment / Justification <span class="error">*</span>--%>
                    <td class="tdRight">
                        <asp:Label ID="lblComment" runat="server">Comment / Justification</asp:Label>
                        <span class="error"></span>
                    </td>
                    <td class="tdLeft" colspan="2">
                        <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendingReason" runat="server" TextMode="MultiLine" Width="600px"
                                    Rows="1"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvComment" runat="server" CssClass="error" ErrorMessage="Comments / Justification is required." Enabled="false" SetFocusOnError="true"
                                    EnableViewState="False" ControlToValidate="txtSendingReason"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="UpdatePanel338" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsError" CssClass="error" runat="server" ShowSummary="false"
                                    ShowMessageBox="True" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                            <ContentTemplate>

                                <div id="DisplaySaveButtons" runat="server" style="display: inline-block">

                                    <asp:Button ID="btnSubmit" runat="server" Text="Save" ValidationGroup="valSUpplier" OnClientClick="SelectedValuesDisabale()"></asp:Button>
                                    <asp:Button ID="btnSaveasDraft" runat="server" Text="Save as Draft" ValidationGroup="valSUpplier" OnClientClick="SelectedValuesDisabale()" OnClick="btnSaveasDraft_Click"></asp:Button>

                                </div>

                                <div id="DisplayApprovalButtons" runat="server" style="display: inline-block">
                                    <asp:Button ID="btnApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Approve" OnClientClick="SelectedApprovalSequence('Approve')" ValidationGroup="Save" OnClick="btnSubmit_Click"></asp:Button>
                                    <asp:Button ID="btnDisApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Disapprove" OnClientClick="SelectedApprovalSequence('Disapprove')" ValidationGroup="Save" OnClick="btnSubmit_Click"></asp:Button>
                                    <asp:Button ID="btnSentBack" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Send Back To Initiator" OnClientClick="SelectedApprovalSequence('Send Back To Initiator')" ValidationGroup="Save" OnClick="btnSubmit_Click"></asp:Button>
                                    <asp:Button ID="btnSendBackSupplier" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Send Back To Initiator" OnClick="btnSendBackSupplier_Click"></asp:Button>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 240px;"></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendTo" runat="server" CausesValidation="False" AutoPostBack="False"></asp:TextBox>
                                <asp:CheckBox ID="chkSendToVendor" Text="Ok To Send To Supplier" AutoPostBack="false" Checked="true" Enabled="false" Visible="false" runat="server" />
                                <asp:AutoCompleteExtender ID="aceAB" TargetControlID="txtSendTo" ServiceMethod="GetEmployeeList"
                                    CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionSetCount="1000" OnClientItemSelected="IAmSelectedSendTo" runat="server"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>
                                <div id="AutoCompleteMyElement2">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>

        </asp:Panel>


        <ajaxToolkit:CollapsiblePanelExtender ID="cpeRouting" runat="server" CollapseControlID="pnlRouting"
            ExpandControlID="pnlRouting" TargetControlID="pnlRoutingComment" ImageControlID="imgRouting"
            Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>

        <asp:Panel ID="pnlRouting" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="imgRouting" runat="server" ImageAlign="AbsMiddle" />
                Routing
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlRoutingComment" runat="server">

            <div class="clear">
            </div>
            <br />
            <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvForwardSummary" runat="server" AutoGenerateSelectButton="false"
                        AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                        <Columns>
                            <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                            <asp:BoundField DataField="Routing_Sent_To" HeaderText="Sent To"></asp:BoundField>
                            <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Sent_Date"
                                HeaderText="Sent Date"></asp:BoundField>
                            <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <br />
    </div>
    <script type="text/javascript">
        function IAmSelected(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 0);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">

    <style type="text/css">
        .select {
        }
    </style>

    <script type="text/javascript">
        function IAmSelectedSendTo(source, eventArgs) {
            var name = source._element.value.split('|');
            source._element.value = name[3].trim();
        }

        function SelectedSupplierID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSupplier.ClientID%>").val(name[1].trim())
            $("#<%=hdnSupplierId.ClientID%>").val(name[0].trim())
        }

        function SetContextKey() {
            $find('<%=aceAB.ClientID%>').set_contextKey($get("<%=txtSupplier.ClientID%>").value);
            alert($get("<%=txtSupplier.ClientID %>").value)

        }

        function onclickChkTrunsactionID(s, e) {

            debugger;

            var Transaction_ID = $("#<%=txtTransaction_ID.ClientID%>").val();
            var ExpenseType = $("#<%=txtExpenseType.ClientID%>").val();
            var Budgeted = $("#<%=txtBudgeted.ClientID%>").val();
            var Catalogue = $("#<%=txtCatalogue.ClientID%>").val();
            var PRType = $("#<%=txtPRType.ClientID%>").val();
            var Branch_ID = $("#<%=txtBranch_ID.ClientID%>").val();
            var OverGroupCategory = $("#<%=txtOverGroupCategory.ClientID%>").val();
            var Department_ID = $("#<%=txtDepartment_ID.ClientID%>").val();

            var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
            var txtExpenseType = s.parentNode.parentNode.getElementsByTagName("span")[2].innerHTML;
            var txtBudgeted = s.parentNode.parentNode.getElementsByTagName("span")[3].innerHTML;
            var txtCatalogue = s.parentNode.parentNode.getElementsByTagName("span")[4].innerHTML;
            var txtPRType = s.parentNode.parentNode.getElementsByTagName("span")[5].innerHTML;
            var txtBranchID = s.parentNode.parentNode.getElementsByTagName("span")[6].innerHTML;
            var txtBranchIoverGrpCat = s.parentNode.parentNode.getElementsByTagName("span")[7].innerHTML;
            var txtDepartmentID = s.parentNode.parentNode.getElementsByTagName("span")[8].innerHTML;

            if (s.checked == true) {

                if (Transaction_ID != "" || ExpenseType != "" || Budgeted != "" || Catalogue != "" || PRType != "") {

                    $("#<%=txtTransaction_ID.ClientID%>").val(Transaction_ID + "," + GetSelectedValue);
                    $("#<%=txtExpenseType.ClientID%>").val(ExpenseType + "," + txtExpenseType);
                    $("#<%=txtDepartment_ID.ClientID%>").val(Department_ID + "," + txtDepartmentID);
                    $("#<%=txtBudgeted.ClientID%>").val(Budgeted + "," + txtBudgeted);
                    $("#<%=txtCatalogue.ClientID%>").val(Catalogue + "," + txtCatalogue);
                    $("#<%=txtPRType.ClientID%>").val(PRType + "," + txtPRType);
                    $("#<%=txtBranch_ID.ClientID%>").val(Branch_ID + "," + txtBranchID);
                    $("#<%=txtOverGroupCategory.ClientID%>").val(OverGroupCategory + "," + txtBranchIoverGrpCat);
                }

                else {
                    $("#<%=txtTransaction_ID.ClientID%>").val(GetSelectedValue)
                    $("#<%=txtExpenseType.ClientID%>").val(txtExpenseType);
                    $("#<%=txtDepartment_ID.ClientID%>").val(txtDepartmentID);
                    $("#<%=txtBudgeted.ClientID%>").val(txtBudgeted);
                    $("#<%=txtCatalogue.ClientID%>").val(txtCatalogue);
                    $("#<%=txtPRType.ClientID%>").val(txtPRType);
                    $("#<%=txtBranch_ID.ClientID%>").val(txtBranchID);
                    $("#<%=txtOverGroupCategory.ClientID%>").val(txtBranchIoverGrpCat);

                }
            }
            else {

                var RemoveTransaction_ID = Transaction_ID.replace(GetSelectedValue, '');
                $("#<%=txtTransaction_ID.ClientID%>").val(RemoveTransaction_ID)

                var RemoveExpenseType = ExpenseType.replace(txtExpenseType, '');
                $("#<%=txtExpenseType.ClientID%>").val(RemoveExpenseType)

                var RemoveBudgeted = Budgeted.replace(txtBudgeted, '');
                $("#<%=txtBudgeted.ClientID%>").val(RemoveBudgeted)

                var RemoveCatalogue = Catalogue.replace(txtCatalogue, '');
                $("#<%=txtCatalogue.ClientID%>").val(RemoveCatalogue)

                var RemovePRType = PRType.replace(txtPRType, '');
                $("#<%=txtPRType.ClientID%>").val(RemovePRType)

                var RemoveBranch_ID = Branch_ID.replace(txtBranchID, '');
                $("#<%=txtBranch_ID.ClientID%>").val(RemoveBranch_ID)

                var OverGroupCategory_ID = OverGroupCategory.replace(txtBranchIoverGrpCat, '');
                $("#<%=txtOverGroupCategory.ClientID%>").val(OverGroupCategory_ID)

                var Department_ID = Department_ID.replace(txtDepartmentID, '');
                $("#<%=txtDepartment_ID.ClientID%>").val(Department_ID)

            }

        }

        function SelectedApprovalSequence(selected) {


            $("#<%=txtApprovals.ClientID%>").val(selected);
        }
        function SelectedValuesDisabale() {
            $("#Display").hide();
            //$("#btnSubmit").attr("visibility", "visible");
        }

        function allowAlphaNumeric(e) {
            var charCode = e.which ? e.which : e.keyCode;
            // allow A-Z, a-z, 0-9, backspace
            if ((charCode >= 48 && charCode <= 57) || // 0-9
                (charCode >= 65 && charCode <= 90) || // A-Z
                (charCode >= 97 && charCode <= 122) || // a-z
                charCode == 8) { // backspace
                return true;
            }
            return false;
        }

    </script>
</asp:Content>
