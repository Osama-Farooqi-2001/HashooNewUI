<%@ Page Language="vb" AutoEventWireup="false" CodeFile="MaterialDispatch.aspx.vb" Inherits="WebInventory_MaterialDispatch" MasterPageFile="~/Inventory/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMaterialDispatch" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Material Dispatch Note</p>
            </div>
            <div class="tbl-content" style="padding: 0px;">
                <table class="tbl-content-cms">
                    <tbody>
                        <tr>
                            <td class="tdRight" style="width: 155px">Transaction ID</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtTransactionID" runat="server" SkinID="small-textbox" ReadOnly="true"></asp:TextBox><asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error" EnableClientScript="False"
                                            ControlToValidate="txtTransactionID" ErrorMessage="Transaction ID is required!">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator ID="revTransactionID" runat="server" CssClass="error" EnableClientScript="False"
                                                ControlToValidate="txtTransactionID" ErrorMessage="Only Numeric values allowed in Transaction ID!" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Dispatch Date</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMDDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                        <asp:Image ID="imgMDDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                        <ajaxToolkit:CalendarExtender ID="ceMDDate" CssClass="MyCalendar" runat="server" TargetControlID="txtMDDate" Format="dd/MM/yyyy" PopupButtonID="imgMDDate"></ajaxToolkit:CalendarExtender>

                                        <asp:RegularExpressionValidator ID="revMDDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtMDDate"
                                            ErrorMessage="Dispatch date is required as dd/mm/yyyy!" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ID="rfvMDDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtMDDate"
                                                ErrorMessage="Dispatch Date is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Origin Type</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlOriginTypeID" runat="server" CssClass="select" AutoPostBack="True"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvOriginTypeID" runat="server" CssClass="error" EnableClientScript="False"
                                            ControlToValidate="ddlOriginTypeID" ErrorMessage="Origin Type is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Origin ID</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlOriginID" runat="server" CssClass="select"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvOriginID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlOriginID"
                                            ErrorMessage="Origin ID is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Issue Type</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlIssueTypeID" runat="server" AutoPostBack="True"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvIssueTypeID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlIssueTypeID"
                                            ErrorMessage="Issue Type is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Issue ID</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlIssueID" runat="server"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvIssueID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlIssueID"
                                            ErrorMessage="Issue ID is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:LinkButton ID="lbtnIssueRef" runat="server">Issue Trans ID</asp:LinkButton>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                                    <ContentTemplate>
                                        <%--									<asp:dropdownlist id="ddlIssueRef" runat="server" CssClass="select" AutoPostBack=true Width="200px"></asp:dropdownlist>
                                        --%>
                                        <asp:TextBox ID="txtIssueRef" runat="server" SkinID="small-textbox" Text="0"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvIssueRef" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtIssueRef"
                                            ErrorMessage="Issue ID is required!">*</asp:RequiredFieldValidator>
                                        <%--                                        <asp:Label ID="lblIssueRefNote" runat="server" CssClass="label" Text="Enter 0 if not applicable."></asp:Label>
                                        --%>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Purpose
                            </td>
                            <td class="tdLeft">

                                <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlPurposeID" runat="server"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvPurposeID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlPurposeID"
                                            ErrorMessage="Purpose is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Transportation Type
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlTransportationType" runat="server"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvTransportationType" runat="server" CssClass="error" EnableClientScript="False"
                                            ControlToValidate="ddlTransportationType" ErrorMessage="Transportation Type is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Transportation Ref.</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtTransportationRef" runat="server" SkinID="small-textbox"></asp:TextBox><asp:RequiredFieldValidator ID="rfvTransportationRef" runat="server" CssClass="error" EnableClientScript="False"
                                            ControlToValidate="txtTransportationRef" ErrorMessage="Transportation Ref. is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Remarks</td>
                            <td class="tdLeft" colspan="3">
                                <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="textBoxLeft" Width="500px" TextMode="MultiLine" Height="30px"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div class="clear"></div>               
                <p class="collapsible-header" style="font-style: italic;">Source Detail</p>
                <div class="gridscroll">
                    <asp:GridView ID="gvPOSourceDetail" runat="server" ShowFooter="True" AutoGenerateColumns="false"
                        AutoGenerateSelectButton="false" DataKeyNames="Source_Detail_ID">
                        <Columns>
                            <asp:CommandField ShowEditButton="True"></asp:CommandField>
                            <asp:TemplateField>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnPurchaseOrderSourceDetailAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnPurchaseOrderSourceDetailDel" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("Source_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Source Transaction Type"><EditItemTemplate>
                           <asp:DropDownList CssClass="smallselect" runat="server" id="ddlSourceTransactionTypeEdit" DataValueField="PO_Source_Transaction_Type_ID" DataTextField="PO_Source_Transaction_Type_Name" DataSource='<%#fillddlSourceTransactionType()%>' SelectedValue=<%# Container.DataItem("PO_Source_Transaction_Type_ID")%>/>
						   <asp:requiredfieldvalidator id="rfvSourceTransactionTypeEdit" runat="server" EnableViewState="False" CssClass="error" EnableClientScript="False" ControlToValidate="ddlSourceTransactionTypeEdit"  ErrorMessage="Source Transaction Type is required!" Enabled="False">*</asp:requiredfieldvalidator>
</EditItemTemplate>
<FooterTemplate>
                            <asp:DropDownList CssClass="smallselect" runat="server" id="ddlSourceTransactionTypeAdd" DataValueField="PO_Source_Transaction_Type_ID" DataTextField="PO_Source_Transaction_Type_Name" DataSource='<%#fillddlSourceTransactionType()%>'/> 
							<asp:requiredfieldvalidator id="rfvSourceTransactionTypeAdd" runat="server" EnableViewState="False" CssClass="error" EnableClientScript="False" ControlToValidate="ddlSourceTransactionTypeAdd"  ErrorMessage="Source Transaction Type is required!" Enabled="False">*</asp:requiredfieldvalidator>
</FooterTemplate>
</asp:TemplateField>
                            --%><asp:TemplateField HeaderText="Source Transaction ID">
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtSourceTransactionIDEdit" runat="server" SkinID="small-textbox" Text='<%#Container.DataItem("Source_Transaction_ID")%> '></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSourceTransactionIDEdit" runat="server" EnableViewState="False" CssClass="error" EnableClientScript="False" ControlToValidate="txtSourceTransactionIDEdit" ErrorMessage="Source Transaction ID is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtSourceTransactionIDAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSourceTransactionIDAdd" runat="server" EnableViewState="False" CssClass="error" EnableClientScript="False" ControlToValidate="txtSourceTransactionIDAdd" ErrorMessage="Source Transaction ID is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSourceRef" runat="server" Text='<%#Container.DataItem("Source_Transaction_ID")%>'></asp:LinkButton>

                                    <%--                  <asp:HyperLink id="lnkDetail" NavigateUrl='<%# "MaterialProcurementRequest.aspx?OperationMode=Edit&MPRTransactionID="&DataBinder.Eval(Container.DataItem,"Source_Transaction_ID") %>' Runat="server" target="_blank">
                	<%#Container.DataItem("Source_Transaction_ID")%>
				  </asp:HyperLink>
                                    --%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <br />

                <ajaxToolkit:CollapsiblePanelExtender ID="cpeMaterialDispatchdetail" runat="server"
                    CollapseControlID="pnlCollapsible_MaterialDispatchdetail" ExpandControlID="pnlCollapsible_MaterialDispatchdetail" TargetControlID="pnlMaterialDispatchdetail"
                    ImageControlID="imgMaterialDispatchdetail" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_MaterialDispatchdetail" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="imgMaterialDispatchdetail" runat="server" ImageAlign="AbsMiddle" />
                        Item Detail
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlMaterialDispatchdetail" runat="server" CssClass="tbl-content-cms">

                    <asp:Button ID="btnAddItem" AccessKey="I" runat="server" Text="Add Item"></asp:Button>
                    <div class="clear"></div>
                    <br />
                    <asp:DataGrid ID="dgMaterialDispatchDetail" runat="server" Width="100%"
                        PageSize="25" ShowFooter="True" AutoGenerateColumns="False" GridLines="None" DataKeyField="UniqueID">
                        <Columns>
                            <%--								<asp:EditCommandColumn UpdateText="Update" CancelText="Cancel" EditText="Edit">
									<ItemStyle Width="30px"></ItemStyle>
								</asp:EditCommandColumn>
                            --%>
                            <asp:TemplateColumn>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDel" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnAdd" Text="Add" runat="server" CommandName="Insert"></asp:LinkButton>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="S.No.">
                                <ItemTemplate>
                                    <%#Container.DataItem("SNo")%>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="MPR ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("MPR_Transaction_ID")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtMPR_Transaction_ID" SkinID="small-textbox" runat="server"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="PO ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("PO_Transaction_ID")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtPO_Transaction_ID" SkinID="small-textbox" runat="server"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Item ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("Item_ID")%>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Inventory Item">
                                <ItemTemplate>
                                    <%#Container.DataItem("Item_Name")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtitem" runat="server" Text="" SkinID="small-textbox" OnTextChanged="txtitem_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtitem"
                                                ServiceMethod="GetItemList"
                                                CompletionListElementID="AutoCompleteMyElement2"
                                                CompletionInterval="0" EnableCaching="True"
                                                MinimumPrefixLength="1" FirstRowSelected="true"
                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass"
                                                CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30"
                                                OnClientItemSelected="IAmSelected"
                                                runat="server" UseContextKey="True" />
                                            <asp:RequiredFieldValidator ID="rfvItem" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtitem" ErrorMessage="Item is required!" EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                            <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <div id="AutoCompleteMyElement2"></div>

                                </FooterTemplate>
                                <%--									<EditItemTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Edit_Item" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlItemID()%>' SelectedValue=<%# Container.DataItem("Item_ID")%>   Width="300px"/>
										<asp:requiredfieldvalidator id="rfvItemEdit" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Edit_Item"
											 ErrorMessage="Item is required" Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
                                --%>								</asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Item Description">
                                <ItemTemplate>
                                    <%#Container.DataItem("Item_Description")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="txtItem_Description" SkinID="small-textbox" runat="server"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Serial No.">
                                <ItemTemplate>
                                    <%#Container.DataItem("Serial_No")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox ID="Add_SerialNo" runat="server" SkinID="small-textbox"></asp:TextBox>
                                </FooterTemplate>
                                <%--									<EditItemTemplate>
										<asp:textbox id="Edit_SerialNo" Text='<%# Container.DataItem("Serial_No") %>' Width="110px" runat="server" CssClass="textBoxLeftSmall">
										</asp:textbox>
									</EditItemTemplate>
                                --%>								</asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Quantity">
                                <ItemTemplate>
                                    <%# String.Format("{0:0.##}", Container.DataItem("Quantity"))%>
                                    <%#Container.DataItem("Measurement_Type")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="Add_Quantity" SkinID="small-textbox" runat="server" Text="0"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblMeasurementUnit" runat="server" Text="" Font-Bold="true" />
                                            </td>
                                            <td>
                                                <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_Quantity"
                                                    ErrorMessage="Quantity is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                                <asp:FilteredTextBoxExtender ID="fteAdd_Quantity" runat="server" TargetControlID="Add_Quantity" FilterType="Custom" ValidChars=".0123456789" />

                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                                <%--									<EditItemTemplate>
										<asp:textbox id="Edit_Quantity"Text='<%# Container.DataItem("Quantity")%>' Width="40px" runat="server" CssClass="textBoxRightSmall">
										</asp:textbox>
										<asp:requiredfieldvalidator id="rfvQuantityEdit" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="Edit_Quantity"  ErrorMessage="Quantity is required." Enabled="False">*</asp:requiredfieldvalidator>
										<asp:regularexpressionvalidator id="revQuantityEdit" runat="server" CssClass="error" ErrorMessage="Quantity must be greater than 0."
											 ControlToValidate="Edit_Quantity" EnableClientScript="False" ValidationExpression="\d+">*</asp:regularexpressionvalidator>
									</EditItemTemplate>
                                --%>								</asp:TemplateColumn>

                            <asp:TemplateColumn HeaderText="Supplier">
                                <ItemTemplate>
                                    <%#Container.DataItem("Supplier_Name")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:DropDownList ID="ddlSupplierID" runat="server" DataValueField="Supplier_ID" DataTextField="Supplier_Name" DataSource='<%#fillddlSupplier()%>'></asp:DropDownList>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Department">
                                <ItemTemplate>
                                    <%#Container.DataItem("Department_Name")%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:DropDownList ID="ddlDepartmentID" runat="server" DataValueField="Department_ID" DataTextField="Name" DataSource='<%#fillddlDepartment()%>'></asp:DropDownList>
                                </FooterTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid>
                    <br />
                    <asp:Button ID="btnDeleteItem" AccessKey="I" runat="server" Text="Delete Item" Visible="false"></asp:Button>
                </asp:Panel>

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
                            <td class="tdRight" style="width: 155px">Prepared By</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtPreparedBy" runat="server" MaxLength="30"></asp:TextBox><asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtPreparedBy"
                                    ErrorMessage="Prepared By is required!">*</asp:RequiredFieldValidator></td>
                            <td class="tdRight">Prepared Date</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtPreparedDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox><asp:RegularExpressionValidator ID="revPreparedDate" runat="server" CssClass="error" EnableClientScript="False"
                                    ControlToValidate="txtPreparedDate" ErrorMessage="Date is required as dd/mm/yyyy!" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="txtPreparedDate" ErrorMessage="Prepared Date is required!">*</asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td class="tdRight">Checked By</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtCheckedBy" runat="server" MaxLength="30"
                                    ReadOnly="True"></asp:TextBox></td>
                            <td class="tdRight">Checked Date</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtCheckedDate" runat="server" MaxLength="10"
                                    ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
									<asp:CheckBox ID="chkCheckedByApproved" runat="server" Text="Approved"></asp:CheckBox></td>
                        </tr>
                        <tr>
                            <td class="tdRight">Received By</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtReceivedBy" runat="server" MaxLength="30"
                                    ReadOnly="True"></asp:TextBox></td>
                            <td class="tdRight">Received Date</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtReceivedDate" runat="server" MaxLength="10"
                                    ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
									<asp:CheckBox ID="chkReceivedByApproved" runat="server" Text="Approved"></asp:CheckBox></td>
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
                    <table class="tbl-content-cms">
                        <tr>
                            <td class="tdRight" style="width: 155px">Send to</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlSendTo" runat="server" CssClass="select"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvSendTo" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlSendTo"
                                            ErrorMessage="Send To is required!">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Sending Reason</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSendingReason" runat="server" CssClass="textBoxLeft" Width="588px" TextMode="MultiLine" Rows="1"
                                            ReadOnly="True"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Write here</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel20" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSendingReasonEdit" runat="server" CssClass="textBoxLeft" Width="588px" TextMode="MultiLine" Rows="1"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdCenter" colspan="2">
                                <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
                                    <ContentTemplate>
                                        <asp:ValidationSummary ID="vsMD" runat="server" ShowSummary="false" CssClass="error" Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>

                                <asp:UpdatePanel ID="Ajaxpanel19" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="button" Text="Submit"></asp:Button>&nbsp;
                                        <%--									<asp:button id="btnSearch" accessKey="E" runat="server" CssClass="button" Text="Search"></asp:button>&nbsp;
									<asp:button id="btnReset" accessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:button>&nbsp;<asp:button id="btnBack" runat="server" CssClass="Button" Text="Back"></asp:button>
                                        --%>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <br />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function NavigatePage() {
            window.location.href = 'javascript:history.go(-1)';
        }
        function IAmSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_dgMaterialDispatchDetail_ctl03_hdnItemCode').value = eventArgs.get_value();
        }
    </script>
</asp:Content>
