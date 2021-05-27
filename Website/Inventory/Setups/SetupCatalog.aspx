<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="SetupCatalog.aspx.cs" Inherits="SetupCatalog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
    <div class="content-header">
        <p>
            Setup Item Catalogue
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>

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

            <td class="tdRight" style="width: 118px">ID<span class="error"> *</span>
            </td>
            <td class="tdLeft" style="width: 301px">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtCatalogID" runat="server" SkinID="small-textboxNumeric" MaxLength="5"
                            ReadOnly="True"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Property<span class="error"> *</span>
            </td>
            <td class="tdLeft">
                <div>
                    <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <asp:TextBox ID="txtBranch" runat="server" CssClass="txtbox"
                                Height="100px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtBranch"
                                ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                            <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                <asp:CheckBoxList ID="cblBranch" runat="server" DataTextField="Branch_Name" DataValueField="Branch_ID" AutoPostBack="true" OnTextChanged="cblBranch_TextChanged">
                                </asp:CheckBoxList>

                            </asp:Panel>

                            <br />
                            <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtBranch"
                                PopupControlID="PnlCust" Position="Bottom">
                            </asp:PopupControlExtender>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Catalogue Title<span class="error"> * </span>
            </td>
            <td class="tdLeft" style="width: 415px">
                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtCatalogTitle" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCatalogTitle" ControlToValidate="txtCatalogTitle"
                            ValidationGroup="Save1" ErrorMessage="Catalogue Title is required." runat="server"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Quotation Ref. <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtQuotationID" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvQuotationID" ControlToValidate="txtQuotationID"
                            ValidationGroup="Save1" ErrorMessage="Quotation Ref is required." Display="Dynamic" runat="server"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>

            <td class="tdRight">Effective Date<span class="error"> *</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                    <ContentTemplate>

                        <asp:TextBox ID="EffectiveDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="Image2" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                            TargetControlID="EffectiveDate" Format="dd/MM/yyyy" PopupButtonID="Image2">
                        </ajaxToolkit:CalendarExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="EffectiveDate"
                            ErrorMessage="Effective Date is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>

                        </td>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <td class="tdRight">Validity Date<span class="error"> *</span>
                </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="ValidityTextBox" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="ValidityTextBox" Format="dd/MM/yyyy" PopupButtonID="Image1">
                        </ajaxToolkit:CalendarExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ValidityTextBox"
                            ErrorMessage="Validity Date is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>


        </tr>
        <tr>
            <td class="tdRight">Supplier <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlSupplier" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvSupplier" ControlToValidate="ddlSupplier" ValidationGroup="Save1"
                            ErrorMessage="Supplier is required." InitialValue="" runat="server"></asp:RequiredFieldValidator>
                        <%-- <asp:RequiredFieldValidator ID="rfvBankShortName" runat="server" ControlToValidate="txtBankShortName" ErrorMessage="Short Name is required." CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>--%>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Active
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>

            <td class="tdRight">
                <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblComments" Text="Comment" runat="server" Visible="true"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </td>
            <td>
                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtComments" runat="server" Width="255%" Visible="true"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </td>
        </tr>
        <tr>
            <td class="tdCenter" colspan="2">
                <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                    <ContentTemplate>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:GridView
                ID="gvCatalogItemDetail"
                runat="server"
                Width="100%"
                AutoGenerateSelectButton="false"
                AutoGenerateColumns="false"
                DataKeyNames="Catalog_Item_Detail_ID"
                ShowFooter="True"
                SkinID="WithOutPaging"
                AllowPaging="false"
                OnRowCommand="gvCatalogItemDetail_RowCommand"
                OnRowDeleting="gvCatalogItemDetail_RowDeleting"
                OnRowCancelingEdit="gvCatalogItemDetail_RowCancelingEdit"
                OnRowEditing="gvCatalogItemDetail_RowEditing"
                OnRowUpdating="gvCatalogItemDetail_RowUpdating">
                <Columns>
                    <asp:CommandField ShowEditButton="True"></asp:CommandField>
                    <asp:TemplateField>
                        <FooterTemplate>
                            <asp:LinkButton ID="btnAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnDel" runat="server" Text="Delete" CommandName="Delete"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item / Article Name">
                        <FooterTemplate>
                            <asp:TextBox ID="txtitem" runat="server" AutoPostBack="true"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtitem" ServiceMethod="GetItemList"
                                CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                CompletionSetCount="30" OnClientItemSelected="IAmSelectedItemDetail" runat="server"
                                UseContextKey="True" />
                            <asp:RequiredFieldValidator ID="rfvItemAdd" runat="server" CssClass="error" EnableClientScript="True"
                                ControlToValidate="txtitem" Display="Dynamic" ErrorMessage="Item is required!"
                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                            <div id="AutoCompleteMyElement">
                            </div>
                            <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                        </FooterTemplate>
                        <ItemTemplate>
                            <%#Eval("Item_Name")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Description">
                        <FooterTemplate>
                            <asp:TextBox ID="txtDescription" ClientIDMode="Static" MaxLength="2000" TextMode="MultiLine"
                                Rows="1" runat="server"></asp:TextBox>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Description" runat="server" Width="200px" Style="word-wrap: normal; word-break: break-all;" Text='<%#Eval("Description")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Unit Price">
                        <FooterTemplate>
                            <asp:TextBox ID="txtUnitPrice" SkinID="small-textboxNumeric" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbUnitPrice" runat="server" ValidChars="0123456789."
                                FilterMode="ValidChars" TargetControlID="txtUnitPrice" />
                            <asp:RequiredFieldValidator ID="rfvUnitAdd" runat="server" CssClass="error" EnableClientScript="False"
                                ControlToValidate="txtUnitPrice" Display="Dynamic" ErrorMessage="Unit Price is required!"
                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                        </FooterTemplate>
                        <ItemTemplate>
                            <itemtemplate>
                                        <%#String.Format("{0:N}", Eval("Unit_Price"))%>
                         </itemtemplate>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery Lead Time (Days)">
                        <FooterTemplate>
                            <asp:TextBox ID="txtDays" SkinID="small-textboxNumeric" MaxLength="3" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbDays" runat="server" ValidChars="0123456789"
                                FilterMode="ValidChars" TargetControlID="txtDays" />
                            <asp:RequiredFieldValidator ID="rfvDaysAdd" runat="server" CssClass="error" EnableClientScript="False"
                                ControlToValidate="txtDays" Display="Dynamic" ErrorMessage="Days is required!"
                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                        </FooterTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edittxtDays" SkinID="small-textboxNumeric" MaxLength="3" runat="server" Text='<%#String.Format("{0:###}", Eval("Days"))%>'></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbDays" runat="server" ValidChars="0123456789"
                                FilterMode="ValidChars" TargetControlID="edittxtDays" />
                            <asp:RequiredFieldValidator ID="rfvDaysAdd" runat="server" CssClass="error" EnableClientScript="False"
                                ControlToValidate="edittxtDays" Display="Dynamic" ErrorMessage="Days is required!"
                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <itemtemplate>
                                        <%#String.Format("{0:###}", Eval("Days"))%>
                         </itemtemplate>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Deactivation Reason">
                        <FooterTemplate>
                            <asp:TextBox ID="DeactivationReason" Checked="true" runat="server"></asp:TextBox>
                        </FooterTemplate>

                        <EditItemTemplate>
                            <asp:TextBox ID="DeactivationReasons" runat="server" Text='<%#Eval("DEACTIVATIONREASON")%>'></asp:TextBox>

                        </EditItemTemplate>


                        <ItemTemplate>

                            <itemtemplate>
                                    <%#Eval("DEACTIVATIONREASON")%>
                                </itemtemplate>

                        </ItemTemplate>
                    </asp:TemplateField>



                    <asp:TemplateField HeaderText="Active">
                        <FooterTemplate>
                            <asp:CheckBox ID="ItemIsActive" Checked="true" SkinID="small-textboxNumeric" MaxLength="3" runat="server" OnCheckedChanged="ItemIsActive_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                        </FooterTemplate>

                        <EditItemTemplate>
                            <asp:CheckBox ID="chkItemIsActive" CommandName="Edit" Checked="true" MaxLength="3" runat="server" OnCheckedChanged="chkItemIsActive_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                        </EditItemTemplate>

                        <ItemTemplate>
                            <itemtemplate>
                                        <%#Eval("ItemIsActive")%>
                         </itemtemplate>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <div class="clear">
    </div>
    <br />
    <div id="Div1">

        <asp:CollapsiblePanelExtender ID="cepAttachmentDetail" runat="server"
            CollapseControlID="pnlCollapsible_AttachmentDetailsHeader"
            Collapsed="True"
            CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
            ExpandControlID="pnlCollapsible_AttachmentDetailsHeader"
            ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            ImageControlID="AttachmentImg"
            TargetControlID="pnlCollapsible_AttachmentDetails">
        </asp:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_AttachmentDetailsHeader" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="AttachmentImg" runat="server" ImageAlign="AbsMiddle" />
                Attachment
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlCollapsible_AttachmentDetails" runat="server" CssClass="tbl-content-cms">
            <asp:UpdatePanel ID="asdf" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="True" SkinID="WithOutPaging" AllowPaging="false" AutoGenerateColumns="False"
                        DataKeyNames="CAT_Attachment_Detail_ID" OnRowDeleting="gvAttachmentDetail_OnRowDeleting" OnRowCommand="gvAttachmentDetail_RowCommand">
                        <Columns>
                            <asp:TemplateField>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="Attachment"></asp:LinkButton>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnAttachmentDel" CausesValidation="false" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <%#Eval("CAT_Attachment_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Attachment Type">
                                <FooterTemplate>
                                    <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" SkinID="WithOutJquery" ValidationGroup="Attachment" DataValueField="CAT_Attachment_Type_ID"
                                        DataTextField="CAT_Attachment_Type_Name" DataSource='<%#fillddlAMRAttachmentType()%>' runat="server" />
                                    <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                        CssClass="error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                        Display="Dynamic" ErrorMessage="Attachment Type is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%# Eval("CAT_Attachment_Type_Name") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Attachment">
                                <FooterTemplate>
                                    <asp:FileUpload ID="fuAttachmentAdd" runat="server" ValidationGroup="Attachment" Width="250px" />
                                    <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                        CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                        Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../CatalogAttachment/"+Eval("Attachment")%>'
                                        Target="_blank">View</asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                            <asp:TemplateField HeaderText="Description">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtAttachmentRefNoEdit" ValidationGroup="Attachment" runat="server" Text='<%# Eval("Attachment_Ref_No") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server" ValidationGroup="Attachment"></asp:TextBox>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Attachment_Ref_No")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="gvAttachmentDetail" />
                </Triggers>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <div class="clear">
    </div>
    <br />
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">

                <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save1" Text="Save"
                    CssClass="button" OnClick="btnSave_Click"></asp:Button>
                &nbsp;
                <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="false"></asp:Button>

            </td>
        </tr>
    </table>

    <div class="clear">
    </div>
    <br />
    <div id="dvCpeTaxTypeSetup" runat="server">

        <asp:Panel ID="pnCpeTaxTypeSetup" runat="server">
            <table>
                <tr>
                    <td class="tdRight" style="width: 183px">Catalogue Title
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCatalogTitleSearch" runat="server"></asp:TextBox>
                                <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="View" OnClick="btnFind_Click" CausesValidation="false"></asp:Button>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />

            <div class="gridscroll">
                <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvCatalog" SkinID="WithOutPaging" runat="server" AllowPaging="false" DataKeyNames="Catalog_ID" AutoGenerateColumns="False"
                            AutoGenerateSelectButton="true" EmptyDataText="No Data Found!" OnSelectedIndexChanged="gvCatalog_SelectedIndexChanged"
                            OnRowDataBound="gvCatalog_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="ID" DataField="Catalog_ID" />
                                <asp:BoundField HeaderText="Property" DataField="PropertyName" />
                                <asp:BoundField HeaderText="Catalogue Title" DataField="Catalog_Title" HtmlEncode="false" />
                                <asp:BoundField HeaderText="Quotation Ref." DataField="Quotation_ID" HtmlEncode="false" />
                                <asp:BoundField HeaderText="Supplier ID" DataField="Supplier_ID" />
                                <asp:BoundField HeaderText="Supplier" DataField="Supplier_Name" HtmlEncode="false" />
                                <asp:BoundField HeaderText="Effective Date" DataField="Effective_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField HeaderText="Validity Date" DataField="Validity_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField HeaderText="Comment" DataField="Comments" />
                                <asp:BoundField HeaderText="Active" DataField="IsActive" />
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </asp:Panel>

    </div>

    <div class="clear">
    </div>


    <br />
    <script language="javascript" type="text/javascript">

        function IAmSelected(source, eventArgs) {
            //ctl00_BodyContentPlaceHolder_txtCOAName
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }

        function IAmSelectedItemDetail(source, eventArgs) {
            //            source._element.value = name[1].trim();
            //source._element.value = source._element.value
            //source._element.value = source._element.value.substring(0, source._element.value.indexOf('--', 0) - 1);
            //source._element.value = source._element.value.substring(source._element.value.indexOf('--', 0) + 3);

            var evalue = eventArgs.get_value();
            var name = source._element.value.split('  ---  ');
            source._element.value = name[1].trim();
            $("#txtDescription").val(name[2].trim());
        }

        <%--   function onclick1(s, e) {
                    var checked_checkboxes = $("[id*=cblBranch] input:checked");
                    var PropertyName = "";
                    checked_checkboxes.each(function () {
                         
                        var text = $(this).closest("td").find("label").html();
                        PropertyName += text + ',';
                         
                    });
                    $("#<%=txtBranch.ClientID%>").val(PropertyName)
                   
                    return false;

                    
                }--%>
    </script>

</asp:Content>
