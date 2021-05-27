<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupChangeRouting.aspx.cs" Inherits="Users_SetupChangeRouting" %>

<asp:Content ID="Content6" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style>
        .error {
            font-size: 11px;
        }

        .ah-table-cell-spacing td {
            padding: 0px 3px;
        }
    </style>
    <script type="text/javascript">
        function Check_Click(objRef) {
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode;
            var GridView = row.parentNode;

            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];
                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;

        }

        function checkAll(objRef) {
            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        inputList[i].checked = true;
                    }
                    else {
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            //row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            //row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }
    </script>
    <div class="content-header">
        <p>
            Change PR Routing
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                                <asp:Label ID="lblError" runat="server" Style="color: Red;"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight  " style="width: 100px">Route To Employee ID <span class="error">*</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtSentTo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtSentTo" ValidationGroup="Save"
                            ErrorMessage="Route To User ID is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                        </asp:RequiredFieldValidator>
                        <asp:AutoCompleteExtender ID="aceSentTo" runat="server" ServiceMethod="GetEmployeesList"
                            TargetControlID="txtSentTo" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedID">
                        </asp:AutoCompleteExtender>

                        <div id="Div3">
                        </div>
                    </td>

                    <td class="tdRight  " style="width: 100px">Pending Action <span class="error">*</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:DropDownList ID="ddlReason" runat="server"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlReason" runat="server" ControlToValidate="ddlReason" ValidationGroup="Save"
                            ErrorMessage="Reason is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;&nbsp;</td>
                </tr>
                <tr>
                    <td class="tdRight">Justification <span class="error">*</span>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtRoutingComments" runat="server" TextMode="MultiLine" Height="22px" Width="100%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtRoutingComments" runat="server" ControlToValidate="txtRoutingComments" ValidationGroup="Save"
                            ErrorMessage="Comment is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <%-- <tr>
                    <td colspan="8">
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
                                        <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="True"
                                            DataKeyNames="AMR_Attachment_Detail_ID" OnRowDeleting="gvAttachmentDetail_OnRowDeleting" OnRowCommand="gvAttachmentDetail_RowCommand" AutoGenerateColumns="False">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <FooterTemplate>
                                                        <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnAttachmentDel" CausesValidation="false" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID">
                                                    <ItemTemplate>
                                                        <%#Eval("AMR_Attachment_Detail_ID")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Attachment Type">
                                                    <FooterTemplate>
                                                        <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" SkinID="WithOutJquery" DataValueField="AMR_Attachment_Type_ID"
                                                            DataTextField="AMR_Attachment_Type_Name" DataSource='<%#fillddlAMRAttachmentType()%>' runat="server" />
                                                        <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                                            CssClass="error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                                            Display="Dynamic" ErrorMessage="Attachment Type is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <%# Eval("AMR_Attachment_Type_Name") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Attachment">
                                                    <FooterTemplate>
                                                        <asp:FileUpload ID="fuAttachmentAdd" runat="server" Width="250px" />
                                                        <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                                            CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../Procurement/AMRAttachment/"+Eval("Attachment")%>'
                                                            Target="_blank">View</asp:HyperLink>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                                <asp:TemplateField HeaderText="Attachment Ref No.">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtAttachmentRefNoEdit" runat="server" Text='<%# Eval("Attachment_Ref_No") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server"></asp:TextBox>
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
                    </td>
                </tr>--%>
            </table>

            <table class="ah-table-cell-spacing">
                <tr>
                    <td class="tdRight">Last Sent To Employee ID
                    </td>
                    <td>
                        <asp:TextBox ID="txtLastSentTo" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceLastSentTo" runat="server" ServiceMethod="GetEmployeesList"
                            TargetControlID="txtLastSentTo" CompletionListElementID="Div4" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedLastSentToID">
                        </asp:AutoCompleteExtender>

                        <div id="Div4">
                        </div>
                    </td>
                    <td class="tdRight">PR ID </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTransactionID" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                    <td class="tdRight">
                        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <caption>
                    <br />
                    <tr>
                        <td style="text-align: center">
                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" ValidationGroup="Save" />
                            <asp:Button ID="btnReset" runat="server" OnClick="btnReset_Click" Text="Reset" />
                        </td>
                    </tr>
                </caption>
            </table>
            <br />
            <div>
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowHeaderWhenEmpty="False"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="PR ID">
                            <ItemTemplate>
                                <asp:Literal ID="litPR_ID" runat="server" Visible="false" Text='<% #Eval("PR_ID")%>'></asp:Literal>
                                <a href='<%# "../../Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&AMRID=" + DataBinder.Eval(Container.DataItem,"AMRID").ToString() %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "PR_ID").ToString() %>);" target="_blank">
                                    <%# DataBinder.Eval(Container.DataItem, "PR_ID").ToString()%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="PR Date">
                            <ItemTemplate>
                                <asp:Literal ID="litPR_DATE" runat="server" Text='<% #Eval("PR_DATE", "{0:dd/MM/yyyy}")%>'> </asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Last Sent To Employee ID">
                            <ItemTemplate>
                                <asp:Literal ID="litSent_To" runat="server" Text='<% #Eval("LastSentTo")%>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pending Action">
                            <ItemTemplate>
                                <asp:Literal ID="litEReasonName" runat="server" Text='<% #Eval("Reason_Name")%>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee Name">
                            <ItemTemplate>
                                <asp:Literal ID="litESent_To" runat="server" Text='<% #Eval("Sent_To")%>'></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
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
    </asp:UpdatePanel>
    <script type="text/javascript">
        function SelectedID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSentTo.ClientID%>").val(name[0].trim())
        }

        function SelectedLastSentToID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtLastSentTo.ClientID%>").val(name[0].trim())
        }
    </script>
</asp:Content>
