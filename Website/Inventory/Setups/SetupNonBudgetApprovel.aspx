
<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupNonBudgetApprovel.aspx.cs" Inherits="Inventory_Setups_SetupNonBudgetApprovel" %>


<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>
            Non-Budgeted Approval Treatment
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
                <asp:UpdatePanel ID="upLabel" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 250px">ID 
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upNonBudgetedApprovalID" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtNonBudgetedApprovalID" runat="server" SkinID="small-textboxNumeric"
                            Enabled="false"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 250px">Approving Authorities <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upApprovingAuthorities" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtApprovingAuthorities" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvApprovingAuthorities" runat="server" ControlToValidate="txtApprovingAuthorities"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">Approval Limit From <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upApprovalLimitFrom" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtApprovalLimitFrom" runat="server" Text="0" SkinID="small-textboxNumeric"> </asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbApprovalLimitFrom" runat="server" TargetControlID="txtApprovalLimitFrom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="rfvApprovalLimitFrom" runat="server" ControlToValidate="txtApprovalLimitFrom"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revApprovalLimitFrom" runat="server" ValidationExpression="^[0-9]+(\.\d{1,2})?"
                            ErrorMessage="*" ControlToValidate="txtApprovalLimitFrom" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Frequency of Requests per Day <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upFrequency" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtFrequencyPerDay" runat="server" MaxLength="2"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbFrequencyPerDay" runat="server" TargetControlID="txtFrequencyPerDay" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="rfvFrequencyPerDay" runat="server" ControlToValidate="txtFrequencyPerDay"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">Approval Limit To <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upApprovalLimitTo" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtApprovalLimitTo" runat="server" Text="0" SkinID="small-textboxNumeric">  </asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbApprovalLimitTo" runat="server" TargetControlID="txtApprovalLimitTo" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="rfvApprovalLimitTo" runat="server" ControlToValidate="txtApprovalLimitTo"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revApprovalLimitTo" runat="server" ValidationExpression="^[0-9]+(\.\d{1,2})?"
                            ErrorMessage="*" ControlToValidate="txtApprovalLimitTo" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

        </tr>

        <tr>

            <td class="tdRight">Priority <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upPriority" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlPriority" runat="server">
                            <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                            <asp:ListItem Text="Low" Value="L"></asp:ListItem>
                            <asp:ListItem Text="High" Value="H"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvPriority" runat="server" ControlToValidate="ddlPriority"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upFuntionalTitleDetail" runat="server">
                    <ContentTemplate>

                        <asp:GridView ID="gvNonBudgetedDetail" SkinID="WithOutPaging" runat="server" Width="100%" AutoGenerateColumns="False"
                            DataKeyNames="Non_budgeted_ID" OnRowCommand="gvNonBudgetedDetail_RowCommand" OnRowDeleting="gvNonBudgetedDetail_RowDeleting">
                            <Columns>
                                <asp:CommandField ShowEditButton="false"></asp:CommandField>
                                <asp:TemplateField HeaderText="S.No." Visible="false">
                                    <ItemTemplate>
                                        <%#Eval("Non_budgeted_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Functional Code">
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtF_Code" runat="server" ValidationGroup="F_Code" Text=""
                                            AutoPostBack="true" OnTextChanged="txtF_Code_TextChanged"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="aceF_Code" BehaviorID="aceA" TargetControlID="txtF_Code" ServiceMethod="GetFunctionalTittleList"
                                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfvF_CodeAdd" ValidationGroup="F_Code" runat="server"
                                            CssClass="error" EnableClientScript="False" ControlToValidate="txtF_Code" Display="Dynamic"
                                            ErrorMessage="Item is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                        <asp:HiddenField ID="hdnItemCode" runat="server" Value="" />
                                        <div id="AutoCompleteMyElement">
                                        </div>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <%#Eval("F_Code")%>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Functional Title">
                                    <FooterTemplate>
                                        <%--<asp:TextBox ID="txtFunctionalTitle" runat="server" ValidationGroup="F_Code" Text=""></asp:TextBox>--%>
                                        <asp:Label ID="txtFunctionalTitle" runat="server" ValidationGroup="F_Code" Text=""></asp:Label>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <%#Eval("Functional_Title")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <FooterTemplate>
                                        <asp:ValidationSummary ID="vsgrid1" CssClass="error" runat="server" ShowMessageBox="True"
                                            ValidationGroup="F_Code" ShowSummary="true" />
                                        <asp:LinkButton ID="btnItemAdd" ValidationGroup="F_Code" Text="Add" runat="server"
                                            CommandName="Add"></asp:LinkButton>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnItemDel" Text="Delete" runat="server" CommandName="Delete"
                                            CausesValidation="false"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <br />
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                        <%--OnClick="btnSave_Click"--%>
                        &nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                        <%--OnClick="btnReset_Click"--%>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />

    <table>
        <tr>
            <td class="tdRight">Approving Authorities
            </td>
            <td class="tdLeft">
                <asp:TextBox ID="txtApprovalAuthoritiesFromSearch" runat="server"> </asp:TextBox>
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnFind" runat="server" OnClick="btnFind_Click" Text="Find"></asp:Button>
            </td>
        </tr>
    </table>

    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvDeviationApprovalTreatment" runat="server" EmptyDataText="No Data Found!"
                AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvDeviationApprovalTreatment_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField HeaderText="ID" DataField="Non_budgeted_ID" />
                    <asp:BoundField HeaderText="Approving Authorities" DataField="Approving_Authorities" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript">
        $("#<%=txtApprovalLimitFrom.ClientID%>").keyup(function (event) {
            updateLabel();
        })
        $("#<%=txtApprovalLimitTo.ClientID%>").keyup(function (event) {
            updateLabel();
        })
        function updateLabel() {
            var valfrom = $("#<%=txtApprovalLimitFrom.ClientID%>").val();
            var valto = $("#<%=txtApprovalLimitTo.ClientID%>").val();
            if (!isNaN(valfrom) && !isNaN(valto)) {
                if (valfrom != 0 && valto != 0) {
                    if (parseInt(valto) <= parseInt(valfrom)) {
                        alert("limit from is greater then limit to!")
                    }
                    else {
                        return;
                    }
                }
            }
        }
    </script>

</asp:Content>

