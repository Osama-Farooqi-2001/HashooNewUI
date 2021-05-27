<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    CodeFile="ArticleOpeningSetup.aspx.cs" Inherits="ArticleOpeningSetup" %>
<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
        #ctl00_BodyContentPlaceHolder_ctl00 div:nth-child(3) {
            height: auto !important;
        }
    </style>
    <div class="content-header" style="height: 100px">
        <p>
            Article Opening Request
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>

    <div class="tbl-content">

        <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender1" runat="server" CollapseControlID="pnlCollapsible_Item"
            ExpandControlID="pnlCollapsible_Item" TargetControlID="pnCpeTaxTypeSetup"
            ImageControlID="img_Collapsible_Item" Enabled="true" ExpandDirection="Vertical"
            ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
            CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_Item" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="img_Collapsible_Item" runat="server" ImageAlign="AbsMiddle" />
                Check Existing Article
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>

        <div id="dvCpeTaxTypeSetup" runat="server">

            <asp:Panel ID="pnCpeTaxTypeSetup" runat="server">
                <table>
                    <tr>
                        <td class="tdRight" style="width: 183px">Item Group
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlItemGroupSearch" runat="server"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight" style="width: 183px">Article Name
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtArticleSearch" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>
                        <table cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td align="center">

                                    <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="View" OnClick="btnFind_Click" CausesValidation="false"></asp:Button>

                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <br />

                        <div class="gridscroll">
                            <div style="margin-bottom: 10px; height: 290px; overflow-y: scroll; overflow-x: scroll">
                                <asp:GridView ID="gvItems" SkinID="WithOutPaging" runat="server" AllowPaging="false" DataKeyNames="Item ID" AutoGenerateColumns="False"
                                    EmptyDataText="No Data Found!">
                                    <Columns>
                                        <asp:BoundField DataField="Category" HeaderText="Item / Group" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                        <asp:BoundField DataField="Item Id" HeaderText="Article ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="Name" HeaderText="Item / Article Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                        <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                        <asp:BoundField DataField="Measurement Type" HeaderText="UoM" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="ExpenseName" HeaderText="Exp Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="Type" HeaderText="Item Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="Is_Serialized" HeaderText="Serialized" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="MostFrequentItems" HeaderText="Most Frequently Used" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="IsPerishable" HeaderText="Perishable" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                        <asp:BoundField DataField="Active" HeaderText="Active" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <asp:CollapsiblePanelExtender ID="CollapsiblePanelExtender2" runat="server" CollapseControlID="pnlCollapsible_request_main"
                    ExpandControlID="pnlCollapsible_request_main" TargetControlID="pnlCollapsible_request" Collapsed="true"
                    ImageControlID="img_Collapsible_request" Enabled="true" ExpandDirection="Vertical"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </asp:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_request_main" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="img_Collapsible_request" runat="server" ImageAlign="AbsMiddle" />
                        Add New Article Detail
                <p style="border-bottom: 1px dashed #CCCCCC; margin: auto 0; position: relative; top: 0px; width: 99.7%;" />
                    </p>
                </asp:Panel>

                <asp:Panel ID="pnlCollapsible_request" Style="margin: 60px 0;" runat="server">
                    <table>
                        <tr>
                            <td colspan="4">
                                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                                        <asp:HiddenField ID="hdnRoutingID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hdnRoutingSentTo" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hdnCategoryID" runat="server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>

                            <td class="tdRight" style="width: 118px">
                                <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="lblRequestID" Text="Request ID" runat="server" Visible="False"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdLeft" style="width: 301px">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtRequestID" runat="server"
                                            Enabled="false" Visible="false"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Request Date<span class="error"> *</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                    <ContentTemplate>

                                        <asp:TextBox ID="txtEffectiveDate" runat="server" Enabled="false" MaxLength="10" SkinID="small-textbox"
                                            ReadOnly="false"></asp:TextBox>
                                        </td>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                        </tr>
                        <tr>
                            <td class="tdRight" style="padding-right: 10px;">Property
                            </td>
                            <td class="tdLeft">
                                <div>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <asp:Label ID="lblProperty" runat="server"> </asp:Label>
                                            <div style="display: none">
                                                <asp:Label ID="lblPropertyID" runat="server"> </asp:Label>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </td>
                            <td class="tdRight" style="padding-right: 10px;">Department
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="lblDepartment" runat="server"> </asp:Label>
                                        <div style="display: none">
                                            <asp:Label ID="lblDepartmentID" runat="server"> </asp:Label>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Over Group <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlOverGroup" AutoPostBack="true" OnSelectedIndexChanged="ddlOverGroup_SelectedIndexChanged" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvOverGroup" Style="display: block" ControlToValidate="ddlOverGroup" ValidationGroup="Save"
                                            ErrorMessage="Over Group is required." InitialValue="-1" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Major Group <span class="error">*</span>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlMajorGroup" OnSelectedIndexChanged="ddlMajorGroup_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvMajorGroup" Style="display: block" ControlToValidate="ddlMajorGroup" ValidationGroup="Save"
                                            ErrorMessage="Major Group is required." InitialValue="-1" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Item Group <span class="error">*</span>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlItemGroup" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvItemGroup" Style="display: block" ControlToValidate="ddlItemGroup" ValidationGroup="Save"
                                            ErrorMessage="Item Group is required." InitialValue="-1" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Article Name <span class="error">*</span>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtArticle" runat="server" Visible="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvArticle" Style="display: block" ControlToValidate="txtArticle" ValidationGroup="Save"
                                            ErrorMessage="Article Name is required." runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>

                                </asp:UpdatePanel>


                            </td>

                            <td class="tdRight" style="padding-right: 10px;">Description
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtDescription" runat="server" Visible="true"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td style="width: 310px">
                                <asp:Label ID="lblNoun" Text="(Noun_Attribute_SKU_Packsize_Brand_Origin_Barcode)" runat="server" Visible="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="tdRight">UoM <span class="error">*</span>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlUoM" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvUoM" Style="display: block" ControlToValidate="ddlUoM" ValidationGroup="Save"
                                            ErrorMessage="Please select UoM." InitialValue="-1" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                            <td class="tdRight">Expenditure Type <span class="error">*</span>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlExpenseType" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvExpenseType" ControlToValidate="ddlExpenseType" ValidationGroup="Save"
                                            ErrorMessage="Expense Type is required." InitialValue="-1" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight" style="padding-right: 10px;">Item Type
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlItemType" runat="server">
                                            <asp:ListItem Text="Local" Value="L" />
                                            <asp:ListItem Text="Imported" Value="I" />
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight" style="padding-right: 10px;">Status
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlStatus" Enabled="false" runat="server">
                                            <asp:ListItem Text="Active" Value="1" />
                                            <asp:ListItem Text="Cancelled" Value="0" />
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight" style="padding-right: 10px;">Perishable
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkPerishable" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight" style="padding-right: 10px;">Most Frequently Used
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkMostFrequent" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight" style="padding-right: 10px;">Serialized
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkSerialized" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight" style="padding-right: 10px;">Stock Item
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="ChkStoreItem" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <%--<tr>
                            <td class="tdCenter" colspan="2">
                                <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                                    <ContentTemplate>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>--%>
                    </table>

                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnAdd" runat="server" ValidationGroup="Save1" Text="Add" CssClass="button" OnClick="btnAdd_Click"></asp:Button>
                                        <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="false"></asp:Button>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>

            </ContentTemplate>
        </asp:UpdatePanel>

    </div>
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:GridView
                ID="gvItemDetail"
                runat="server"
                Width="100%"
                AutoGenerateColumns="false"
                OnSelectedIndexChanged="gvItemDetail_SelectedIndexChanged"
                OnRowDeleting="gvItemDetail_RowDeleting"
                SkinID="WithOutPaging"
                DataKeyNames="UniqueID, Over_Group_ID, Major_Group_ID, Item_Group_ID, UoM_ID, Exp_Type_ID, Item_Type_ID">
                <Columns>
                    <asp:CommandField SelectText="Select" ShowSelectButton="true" />
                    <asp:CommandField SelectText="Delete" ShowDeleteButton="true" />
                    <asp:BoundField DataField="Over_Group" HeaderText="Over Group" />
                    <asp:BoundField DataField="Major_Group" HeaderText="Major Group" />
                    <asp:BoundField DataField="Item_Group" HeaderText="Item Group" />
                    <asp:BoundField DataField="Item_ID" HeaderText="Article ID" Visible="false" />
                    <asp:BoundField DataField="Article_Name" HeaderText="Article Name" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:BoundField DataField="UoM" HeaderText="UoM" />
                    <asp:BoundField DataField="Exp_Type" HeaderText="Exp Type" />
                    <asp:BoundField DataField="Item_Type" HeaderText="Item Type" />
                    <asp:BoundField DataField="Perishable" HeaderText="Perishable" />
                    <asp:BoundField DataField="Most_Frequent" HeaderText="Most Frequently Used" />
                    <asp:BoundField DataField="Serialized" HeaderText="Serialized" />
                    <asp:BoundField DataField="Is_Store_Item" HeaderText="Stock Item" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <div class="clear">
    </div>
    <br />
    <div class="clear">
    </div>
    <br />

    <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_Signatories"
        ExpandControlID="pnlCollapsible_Signatories" TargetControlID="pnlSignatories"
        ImageControlID="pnlCollapsible_Signatories_Image1" Enabled="true" ExpandDirection="Vertical"
        ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
        CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
    </ajaxToolkit:CollapsiblePanelExtender>
    <asp:Panel ID="pnlCollapsible_Signatories" runat="server" CssClass="collapsible-header">
        <p class="p" style="cursor: pointer;">
            <asp:Image ID="pnlCollapsible_Signatories_Image1" runat="server" ImageAlign="AbsMiddle" />
            Approval
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
        </p>
    </asp:Panel>
    <asp:Panel ID="pnlSignatories" runat="server">
        <table class="tbl-content-cms">
            <tr>
                <td class="tdRight" style="width: 250px">Prepared By
                </td>
                <td style="width: 100px">

                    <asp:DropDownList ID="ddlPreparedBy" Enabled="false" runat="server" EnableTheming="false"
                        CssClass="DropDown" Style="width: 200px !important">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" CssClass="error" ErrorMessage="Prepared By is required."
                        ControlToValidate="ddlPreparedBy" EnableClientScript="False">*</asp:RequiredFieldValidator>
                </td>

                <td class="tdLeft">
                    <asp:TextBox ID="txtPreparedDate" Enabled="false" runat="server" MaxLength="10"></asp:TextBox><asp:RegularExpressionValidator
                        ID="revPreparedDate" runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy"
                        ControlToValidate="txtPreparedDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                            ID="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required."
                            ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr style="display: none;">
                <td class="tdRight" style="width: 250px">
                    <asp:Label ID="lblModifiedBy" Text="Modified By" runat="server" Visible="False"></asp:Label>
                </td>
                <td style="width: 100px">
                    <asp:DropDownList ID="ddlModifiedBy" runat="server" EnableTheming="false"
                        CssClass="DropDown" Visible="false" Style="width: 200px !important">
                    </asp:DropDownList>
                </td>

                <td class="tdLeft">
                    <asp:TextBox ID="txtModifiedByDate" Visible="false" runat="server" MaxLength="10"></asp:TextBox><asp:RegularExpressionValidator
                        ID="revModifiedByDate" runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy"
                        ControlToValidate="txtModifiedByDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                            ID="rfvModifiedByDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required."
                            ControlToValidate="txtModifiedByDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>

                <td class="tdRight" style="width: 250px">
                    <asp:Label ID="lblApprovedBy1" runat="server" Visible="False"></asp:Label>
                </td>
                <td>

                    <asp:DropDownList ID="ddlApprovedBy1" Visible="false" Enabled="false" runat="server" SkinID="WithOutJquery" EnableTheming="false"
                        CssClass="DropDown" Style="width: 200px !important">
                    </asp:DropDownList>
                    <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                </td>

                <td>
                    <asp:TextBox ID="txtApprovedDate1" runat="server" Enabled="false" Visible="false" MaxLength="10"></asp:TextBox>&nbsp;
                    <asp:CheckBox ID="chkApproved1By" runat="server" Checked="true" Text="Approved" Enabled="false" Visible="false"></asp:CheckBox>
                </td>
            </tr>
            <tr>
                <td class="tdRight" style="width: 250px">
                    <asp:Label ID="lblApprovedBy2" runat="server" Visible="False"></asp:Label>
                </td>
                <td>

                    <asp:DropDownList ID="ddlApprovedBy2" Enabled="false" runat="server" Visible="false" SkinID="WithOutJquery" EnableTheming="false"
                        CssClass="DropDown" Style="width: 200px !important">
                    </asp:DropDownList>
                </td>

                <td>
                    <asp:TextBox ID="txtApprovedDate2" runat="server" MaxLength="10" Visible="false" Enabled="false"></asp:TextBox>&nbsp;
                    <asp:CheckBox ID="chkApprovedBy2" runat="server" Checked="true" Text="Approved" Enabled="false" Visible="false"></asp:CheckBox>
                </td>
            </tr>
            <tr>
                <td class="tdRight" style="width: 250px">
                    <asp:Label ID="lblApprovedBy3" runat="server" Visible="False"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlApprovedBy3" runat="server" CssClass="DropDown" Enabled="false" EnableTheming="false" SkinID="WithOutJquery" Style="width: 200px !important" Visible="false">
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:TextBox ID="txtApprovedDate3" runat="server" MaxLength="10" Enabled="false" Visible="false"></asp:TextBox>
                    &nbsp;<asp:CheckBox ID="chkArpprovedBy3" runat="server" Text="Approved" Checked="true" Enabled="false" Visible="false"></asp:CheckBox>
                </td>
            </tr>
            <tr>
                <td class="tdRight" style="width: 250px">
                    <asp:Label ID="lblApprovedBy4" runat="server" Visible="False"></asp:Label>
                </td>
                <td>

                    <asp:DropDownList ID="ddlApprovedBy4" runat="server" Visible="false" Enabled="false" SkinID="WithOutJquery" EnableTheming="false"
                        CssClass="DropDown" Style="width: 200px !important">
                    </asp:DropDownList>
                </td>

                <td>
                    <asp:TextBox ID="txtApprovedDate4" runat="server" MaxLength="10" Visible="false" Enabled="false"></asp:TextBox>&nbsp;
                    <asp:CheckBox ID="chkApprovedBy4" runat="server" Checked="true" Text="Approved" Enabled="false" Visible="false"></asp:CheckBox>
                </td>
            </tr>
        </table>

        <table class="tbl-content-cms">
            <tr>
                <td class="tdRight" style="width: 250px">Comments
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="Ajaxpanel19" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSendingReasonEdit" runat="server" Width="588px" TextMode="MultiLine"
                                Rows="1"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>

        <table class="tbl-content-cms">
            <tr>
                <td align="center" colspan="2">
                    <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save1" Text="Save" CssClass="button" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnDisApproved" runat="server" CssClass="button" Visible="false" Text="Disapprove" OnClick="btnSave_Click"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpeRouting" runat="server" CollapseControlID="pnlCollapsible_Routing"
                    ExpandControlID="pnlCollapsible_Routing" TargetControlID="pnlRouting" ImageControlID="img_pnl_routing"
                    Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_Routing" Visible="false" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="img_pnl_routing" runat="server" ImageAlign="AbsMiddle" />
                        Routing
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" /></p>
                </asp:Panel>
                <asp:Panel ID="pnlRouting" runat="server">
                    <br />
                    <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvForwardSummary" Width="100%" runat="server" AutoGenerateSelectButton="false"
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
                    <br />
                    </asp:Panel>
    <div class="clear">
    </div>
    <br />
    <div class="clear">
    </div>
    <br />
</asp:Content>