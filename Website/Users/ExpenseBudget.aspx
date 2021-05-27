<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="ExpenseBudget.aspx.cs" Inherits="ExpenseBudget" %>
    

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Expense Budget
        </p>
    </div>
    <div class="tbl-content" style="padding: 0px; width: auto;">
        <asp:UpdatePanel ID="Upd" runat="server">
            <ContentTemplate>
                <table id="ErrorLine" style="width: 100%; position: relative; top: 0px;" >
                    <tr>
                        <td class="req-msg" colspan="10" align="right">
                            <span>Fields marked with * are mandatory</span>
                        </td>
                    </tr>
                </table>
                  
                <table id="MasterInformation" align="center" class="tbl-content-cms">
                    <tr>
                        <td colspan="4" class="tdCenter">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                          <tr style="display: none;">
                        <td class="tdRight">CRC
                        </td>
                        <td>
                            <asp:Label ID="lblCRCCode" runat="server" Text="" ForeColor="Black"></asp:Label>
                        </td>
                        <td style="text-align: right; display: none;">
                            <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lblRegion" runat="server" Text="Region"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                        <td class="tdRight" style="width: 155px;">Expense Budget ID <span class="error">*</span>
                        </td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="true"></asp:TextBox>
                        </td>
                        <td class="tdRight" style="width: 155px;">Budget Date <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtBudgetDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbBudgetDate" runat="server" TargetControlID="txtBudgetDate"
                                ValidChars="1234567890/">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="revBudgetDate" runat="server" CssClass="error"
                                ControlToValidate="txtBudgetDate" ErrorMessage="Budget Date is required as dd/mm/yyyy!"
                                Display="Dynamic" EnableViewState="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvBudgetDate" runat="server" CssClass="error" ValidationGroup="MasterSave"
                                ControlToValidate="txtBudgetDate" ErrorMessage="Budget Date is required!" Display="Dynamic"
                                SetFocusOnError="true" EnableViewState="False">*</asp:RequiredFieldValidator>
                            <asp:ImageButton ID="imgBudgetDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                            <ajaxToolkit:CalendarExtender ID="ceBudgetDate" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtBudgetDate" Format="dd/MM/yyyy" PopupButtonID="imgBudgetDate">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                        
                        <td  align="left">
                            <div id="dvregion" runat="server">
                                <table style="width: 100%;" cellpadding="0" cellspacing="0" align="left">
                                    <tr>
                                        <td align="left" style="padding: 0px; display: none;">
                                            <asp:DropDownList ID="ddlRegion" AutoPostBack="true" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged"
                                                runat="server">
                                            </asp:DropDownList>
                                        </td>
                                        <td align="left" style="display: none;">
                                            <asp:Label ID="lblBusinessUnit" runat="server" Text="Group"></asp:Label>
                                            <asp:DropDownList ID="ddlBusinessUnit" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlBusinessUnit_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                       
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                
                    <tr>
                        <td class="tdRight">Department <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlDepartmentID" runat="server">
                            </asp:DropDownList>
                            <asp:CustomValidator ID="cvDepartmentID" runat="server"
                                ClientValidationFunction="Validation" ValidationGroup="MasterSave"></asp:CustomValidator>
                        </td>
                        <td class="tdRight">Property 
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlBranchID" runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Item Group Category
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlCategory" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">Project
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtProjectID" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Start Date <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtStartDate" runat="server" SkinID="small-textbox" MaxLength="10"
                                Enabled="false"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbtxtStartDate" runat="server" TargetControlID="txtStartDate"
                                ValidChars="1234567890/">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="revStartDate" runat="server" CssClass="error"
                                ControlToValidate="txtStartDate" ErrorMessage="Start Date is required as dd/mm/yyyy!"
                                Display="Dynamic" EnableViewState="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvStartDate" runat="server" CssClass="error" ValidationGroup="MasterSave"
                                ControlToValidate="txtStartDate" ErrorMessage="Start Date is required!" Display="Dynamic"
                                SetFocusOnError="true" EnableViewState="False">*</asp:RequiredFieldValidator>
                            <asp:ImageButton ID="imgStartDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Height="20px" Width="20px" />
                            <ajaxToolkit:CalendarExtender ID="ceStartDate" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtStartDate" Format="dd/MM/yyyy" PopupButtonID="imgStartDate">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                        <td class="tdRight">End Date <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtEndDate" runat="server" SkinID="small-textbox" Enabled="false"
                                MaxLength="10"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbEndDate" runat="server" TargetControlID="txtEndDate"
                                ValidChars="1234567890/">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="revEndDate" runat="server" CssClass="error" ControlToValidate="txtEndDate"
                                ErrorMessage="End Date is required as dd/mm/yyyy!" Display="Dynamic" EnableViewState="False"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvEndDate" runat="server" CssClass="error" ValidationGroup="MasterSave"
                                ControlToValidate="txtEndDate" ErrorMessage="End Date is required!" Display="Dynamic"
                                SetFocusOnError="true" EnableViewState="False">*</asp:RequiredFieldValidator>
                            <asp:ImageButton ID="imgEndDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Height="20px" Width="20px" />
                            <ajaxToolkit:CalendarExtender ID="ceDeliveryDate" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtEndDate" Format="dd/MM/yyyy" PopupButtonID="imgEndDate">
                            </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" colspan="1">Description
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtDescription" runat="server" Width="500" MaxLength="250" Height="30px"
                                Rows="1" TextMode="MultiLine"></asp:TextBox>
                        </td>
                        <td class="tdRight">Budget Type
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlBudgetType" runat="server">
                                <asp:ListItem Text="CAPEX" Value="1" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="OPEX" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsActive">
                                Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkIsActive" runat="server" Enabled="false" Style="position: relative; top: 2px; left: 4px;"
                                Checked="true" />
                        </td>
                    </tr>
                </table>
                <div id="dvPaymentTerms" runat="server">
                    <asp:UpdatePanel ID="UpdatePanel2001" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hdnExpenseBudget" runat="server"></asp:HiddenField>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <ajaxToolkit:CollapsiblePanelExtender ID="cpePaymentTerms" runat="server" CollapseControlID="pncpePaymentTermsHeader"
                        ExpandControlID="pncpePaymentTermsHeader" TargetControlID="pnCpePaymentTerms"
                        ImageControlID="imgPaymentTerms" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pncpePaymentTermsHeader" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgPaymentTerms" runat="server" ImageAlign="AbsMiddle" />
                            Expense Budget Detail
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnCpePaymentTerms" runat="server">
                        <table align="center" class="tbl-content-cms">
                            <tr>
                                <td>
                                    <asp:GridView ID="gvBudgetExpenseDetail" runat="server" Width="100%" EmptyDataText="No Payment Term Found!"
                                        ShowFooter="true" AutoGenerateColumns="false" AutoGenerateSelectButton="false"
                                        OnRowCommand="gvBudgetExpenseDetail_RowCommand" OnRowCancelingEdit="gvBudgetExpenseDetail_RowCancelingEdit"
                                        OnRowDeleting="gvBudgetExpenseDetail_RowDeleting" OnRowEditing="gvBudgetExpenseDetail_RowEditing"
                                        OnRowUpdating="gvBudgetExpenseDetail_RowUpdating"
                                        DataKeyNames="Expense_Budget_Detail_ID">
                                        <Columns>
                                            <asp:CommandField ShowEditButton="True" ValidationGroup="ExpenseBudget"></asp:CommandField>
                                            <asp:TemplateField>
                                                <FooterTemplate>
                                                    <asp:LinkButton ID="btnBudgetExpenseDetailAdd" Text="Add" runat="server" CommandName="Add"
                                                        ValidationGroup="ExpenseBudget"></asp:LinkButton>
                                                </FooterTemplate>
                                               
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ID">
                                                <ItemTemplate>
                                                    <%#Eval("Expense_Budget_Detail_ID")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                            <asp:TemplateField HeaderText="Budget Head Description">
                                                <EditItemTemplate>
                                                   
                                                    <asp:Label ID="txtDescriptionEdit" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                </EditItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtDescriptionAdd" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfBudgetAdd" runat="server" EnableViewState="False"
                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtDescriptionAdd"
                                                        Display="Dynamic" ErrorMessage="Budget Head Description is required!" Enabled="False" ValidationGroup="ExpenseBudget">*

                                                    </asp:RequiredFieldValidator>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("Description")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="COA Code">
                                                
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtSLCodeAdd" ValidationGroup="items" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvSLCodeAdd" runat="server" EnableViewState="False"
                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtSLCodeAdd"
                                                        Display="Dynamic" ErrorMessage="SL Code is required!" Enabled="False" ValidationGroup="ExpenseBudget">*

                                                    </asp:RequiredFieldValidator>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%#Eval("SL_Code")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <EditItemTemplate>
                                                    <asp:HiddenField ID="hdnAmount" Value='<%# String.Format("{0:0.##}",Eval("OrignalAmount")) %>' runat="server" />
                                                    <asp:TextBox ID="txtAmountEdit" SkinID="small-textboxNumeric" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Amount")) %>'></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="ftbtxtAmountEdit" runat="server" TargetControlID="txtAmountEdit"
                                                        ValidChars="1234567890.">
                                                    </asp:FilteredTextBoxExtender>
                                                    <asp:RequiredFieldValidator ID="rfvAmountEdit" runat="server" EnableViewState="False"
                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtAmountEdit"
                                                        Display="Dynamic" ErrorMessage="Amount is required!" Enabled="False" ValidationGroup="ExpenseBudget">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="revAmountEdit" runat="server" CssClass="error"
                                                        ErrorMessage="Only numeric value is allowed in Payment Percentage!" Display="Dynamic"
                                                        ControlToValidate="txtAmountEdit" Enabled="False" EnableClientScript="False"
                                                        ValidationExpression="^[-+]?\d+(\.\d+)?$" ValidationGroup="ExpenseBudget">*</asp:RegularExpressionValidator>
                                                </EditItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtAmountAdd" SkinID="small-textboxNumeric" runat="server"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="ftbAmountAdd" runat="server" TargetControlID="txtAmountAdd"
                                                        ValidChars="1234567890.">
                                                    </asp:FilteredTextBoxExtender>
                                                    <asp:RequiredFieldValidator ID="rfvAmountAdd" runat="server" EnableViewState="False"
                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtAmountAdd"
                                                        Display="Dynamic" ErrorMessage="Amount is required!" Enabled="False" ValidationGroup="ExpenseBudget">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="revAmountAdd" runat="server" CssClass="error"
                                                        ErrorMessage="Only numeric value is allowed in Payment Percentage!" Display="Dynamic"
                                                        ControlToValidate="txtAmountAdd" Enabled="False" EnableClientScript="False" ValidationExpression="^[-+]?\d+(\.\d+)?$"
                                                        ValidationGroup="ExpenseBudget">*</asp:RegularExpressionValidator>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%--   <asp:HiddenField ID="hdnAmountedit" runat="server" />--%>
                                                    <asp:Label ID="lblAmountAdd" runat="server" Text='<%# String.Format("{0:##,##0.##}",Eval("Amount"))%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Modified By">
                                                <EditItemTemplate>
                                                    <asp:Label ID="lbl_LastModifiedBy" runat="server" Text='<%# Eval("Last_Modified_By")%>'></asp:Label>
                                                    <asp:HiddenField ID="hdn_lastModifiedByID" runat="server" Value='<%# Eval("Last_Modified_By_ID")%>' />
                                                </EditItemTemplate>
                                                <FooterTemplate>
                                                   
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("Last_Modified_By")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Modified Date">
                                                <EditItemTemplate>
                                                    <asp:Label ID="lbl_lastModifiedDate" runat="server" Text='<%# String.Format("{0:dd/MM/yyyy hh:mm}",Eval("last_Modified_Date"))%>'></asp:Label>
                                                </EditItemTemplate>
                                                <FooterTemplate>
                                                   
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%# String.Format("{0:dd/MM/yyyy hh:mm}", Eval("last_Modified_Date"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>

                <div id="dvHistory" runat="server">
                    <ajaxToolkit:CollapsiblePanelExtender ID="cpeHistory" runat="server" CollapseControlID="pncpeHistoryHeader"
                        ExpandControlID="pncpeHistoryHeader" TargetControlID="pncpeHistory"
                        ImageControlID="imgHistory" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pncpeHistoryHeader" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgHistory" runat="server" ImageAlign="AbsMiddle" />
                            Expense Budget History
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pncpeHistory" runat="server">
                        <table align="center" class="tbl-content-cms">
                            <tr>
                                <td>
                                    <asp:GridView ID="gvExpenseBudgetHistory" runat="server" ShowFooter="false">
                                        <Columns>
                                           
                                            <asp:BoundField DataField="Description" HeaderText="Description" />
                                            <asp:BoundField DataField="OLD_Amount" HeaderText="Previous Amount" DataFormatString="{0:###,###.##}" />
                                            <asp:BoundField DataField="Modified_EMP_Name" HeaderText="Last Modified By " />
                                            <asp:BoundField DataField="Modified_Date" HeaderText="Last Modified Date" DataFormatString="{0:dd/MM/yyyy hh:mm }" />
                                            <asp:BoundField DataField="Last_Approved_ID_Name" HeaderText="Last Approved By" />
                                            <asp:BoundField DataField="Last_Approved_By_Date" HeaderText="Last Approved Date" DataFormatString="{0:dd/MM/yyyy hh:mm}" />

                                        </Columns>
                                    </asp:GridView>

                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>

                <div id="dvCpeApproval" runat="server">
                    <ajaxToolkit:CollapsiblePanelExtender ID="CpeApproval" runat="server" CollapseControlID="pnCpeApprovalHeader"
                        ExpandControlID="pnCpeApprovalHeader" TargetControlID="pnCpeApproval" ImageControlID="imgAdditional2"
                        Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pnCpeApprovalHeader" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgAdditional2" runat="server" ImageAlign="AbsMiddle" />
                            Approval
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnCpeApproval" runat="server">
                        <table id="tblApproved" style="width: auto; margin-top: 10px;" runat="server" class="tbl-content-cms">
                            <tr>
                                <td class="tdRight" style="width: 155px;">Prepared By
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtPreparedBy" runat="server" ReadOnly="true"></asp:TextBox>
                                    <asp:TextBox ID="txtPreparedDate" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Modified By
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtModifiedBy" runat="server" ReadOnly="true"></asp:TextBox>
                                    <asp:TextBox ID="txtModifiedDate" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Approved By
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtApproved1" runat="server" ReadOnly="true"></asp:TextBox>
                                    <asp:TextBox ID="txtApproved1Date" runat="server" Enabled="false"></asp:TextBox>
                                    &nbsp; &nbsp;<asp:CheckBox ID="chkApproved1" runat="server" Style="position: relative; top: 3px;"
                                        Text=" Approved" Enabled="false" />
                                    <asp:HiddenField ID="hdnApproved" runat="server" />
                                    <asp:HiddenField ID="hdnLastApprovel" runat="server" />
                                    <asp:HiddenField ID="hdnLastApprove1Date" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
                <div id="dvCpeRouting" runat="server">
                    <ajaxToolkit:CollapsiblePanelExtender ID="CpeRouting" runat="server" CollapseControlID="pnCpeRoutingHeader"
                        ExpandControlID="pnCpeRoutingHeader" TargetControlID="pnCpeRouting" ImageControlID="imgAdditional3"
                        Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pnCpeRoutingHeader" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgAdditional3" runat="server" ImageAlign="AbsMiddle" />
                            Routing
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnCpeRouting" runat="server">
                        <div id="dvSendTo" runat="server" style="margin-top: 10px;">
                            <table class="tbl-content-cms" cellpadding="0" cellspacing="3px" width="100%">
                                <tr>
                                    <td class="tdRight" style="width: 155px;">Send To <span class="error">*</span>
                                    </td>
                                    <td class="tdLeft">
                                        <asp:HiddenField id="hdnSendToId" runat="server"/>
                                        <asp:TextBox ID="txtSendTo" runat="server"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="aceSampleRequest" runat="server" CompletionInterval="20"
                                            CompletionSetCount="20" EnableCaching="true" MinimumPrefixLength="0" ServiceMethod="GetEmployee"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            TargetControlID="txtSendTo" UseContextKey="true" OnClientItemSelected="IAmSelectedSendTo"
                                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                        </asp:AutoCompleteExtender>
                                        <asp:RequiredFieldValidator ID="rfvSendTo" runat="server" CssClass="error" ErrorMessage="Status is required!"
                                            Display="Dynamic" ControlToValidate="txtSendTo" ValidationGroup="MasterSave"
                                            EnableViewState="False" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight" style="width: 120px;">Comment
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtSendingReason" runat="server" TextMode="MultiLine" Rows="1" Width="600"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" colspan="2">
                                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" ValidationGroup="MasterSave"
                                            OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnCancel" AccessKey="R" runat="server" Text="Cancel" CausesValidation="false"
                                            OnClick="btnCancel_Click" Visible="false"></asp:Button>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div class="clear">
                        </div>
                        <asp:GridView ID="gvForwardSummary" runat="server" AutoGenerateColumns="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:BoundField DataField="User_ID" HeaderText="Sent By" HeaderStyle-Wrap="false"
                                    ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="Sent_To" HeaderText="Sent To" HeaderStyle-Wrap="false"
                                    ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="Sent_Date" HeaderText="Sent Date" HeaderStyle-Wrap="false"
                                    ItemStyle-Wrap="false" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" HeaderStyle-Wrap="false" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
                <div class="clear">
                </div>
                <br />
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <script type="text/javascript">

        function IAmSelectedSendTo(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var SendToId = document.getElementById('<% = hdnSendToId.ClientID%>');
            SendToId.value = evalue;
            var name = source._element.value.split(' | ');
            $("#hdnSendToId").val(name[1].trim());
            SendToId.value = name[1].trim();
            source._element.value = name[0].trim();
            //console.log(SendToId);
            //source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }

        function Validation(Sender, args) {
            var DepartmentID = $("[id$=ddlDepartmentID]").val();
            var BranchID = $("[id$=ddlBranchID]").val();
            var ProjectID = $("[id$=txtProjectID]").val();
            if (DepartmentID == "" && BranchID == "" && ProjectID == "") {
                args.IsValid = false;
                alert("please Enter or Select Dep/Branch or Project");
            }
            else {
                args.IsValid = true;
            }
        }
    </script>
</asp:Content>
