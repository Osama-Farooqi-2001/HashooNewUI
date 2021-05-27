<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupExpenseType.aspx.vb" Inherits="SetupExpenseType" Theme="Main" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="BodyContentPlaceHolder">
    <div class="content-header">
        <p>
            Expense Type Setup (Expense Clearance Form)</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;" class="tbl-content-cms">
        <tr>
            <td>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                    <ProgressTemplate>
                        <div class="UpdateProgress1" id="Div1">
                            <asp:Image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />
                            Processing...
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
        <%--    <td class="tdRight">
                Expense Type ID
            </td>--%>
            <%--<td class="tdLeft">--%>
                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtExpenseTypeID" runat="server" CssClass="textBoxLeft" MaxLength="5" Visible ="false" 
                            Width="80px" ReadOnly="true"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revExpenseTypeID" runat="server" CssClass="error" Visible="false"  
                            ValidationExpression="\d+" ErrorMessage="Only Numeric values allowed!" Display="Dynamic"
                            ControlToValidate="txtExpenseTypeID" EnableClientScript="False" ValidationGroup="ExpenseType">*</asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfvExpenseTypeID" runat="server" CssClass="error" Visible="false"
                            ErrorMessage="Expense Type ID is required!" Display="Dynamic" ControlToValidate="txtExpenseTypeID"
                            EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            <%--</td>--%>
            <td class="tdRight">
                Expense Type Name
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtExpenseTypeName" runat="server" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvExpenseTypeName" runat="server" CssClass="error"
                            ErrorMessage="Name is required!" Display="Dynamic" ControlToValidate="txtExpenseTypeName"
                            EnableClientScript="False" ValidationGroup="ExpenseType">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">
                Description
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtDescription" runat="server" ></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <%-- <tr>
				    <td class="tdRight">COA_ID</td>
				    <td class="tdLeft">
				    <asp:UpdatePanel ID="UpdatePanel2" runat="server"><ContentTemplate>
				    <asp:textbox id="txtCOAID" runat="server" CssClass="textBoxLeft" Width="150px"></asp:textbox>
				    </ContentTemplate></asp:UpdatePanel> 
				    </td>
			    </tr>--%>
          <%--  <td class="tdRight">
                Active
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>--%>
        </tr>

        <tr> 

          <td class="tdRight">
                Active
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        
        </tr>
        <tr>
            <td class="tdCenter" colspan="2">
                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary ID="vsSetup" runat="server" CssClass="error" ShowMessageBox="True">
                        </asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%" id="tblButton">   
        <tr>
            <td class="tdCenter" colspan="2" align="center">
                <br>
                <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="button" Text="Save"
                            ValidationGroup="ExpenseType"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset">
                        </asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <br />
            </td>
        </tr>
    </table>
    <div class="bigscroll">
        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
            <ContentTemplate>
                <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="Expense_Type_id"
                    AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!"
                    runat="server" AllowPaging="false" AllowSorting="false">
                    <Columns>
                        <asp:BoundField HeaderText="ID" DataField="Expense_Type_ID" />
                        <asp:BoundField HeaderText="Expense Type Name" DataField="Expense_Type_Name" />
                        <asp:BoundField HeaderText="Description" DataField="Description" />
                        <asp:BoundField HeaderText="Active" DataField="Is_Active" />
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <script language="javascript" type="text/javascript">
        function IAmSelected(source, eventArgs) {
            //alert(source._element.value.substring(source._element.value.indexOf('|',0)+2));
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
            //alert(" Key : " + eventArgs.get_text() + "  Value :  " + eventArgs.get_value());
            document.getElementById('ctl00_BodyContentPlaceHolder_gvCOADetail_ctl03_hdnCOACode').value = eventArgs.get_value();
        }
        function IAmSelectedEdit(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
            document.getElementById('ctl00_BodyContentPlaceHolder_gvCOADetail_ctl02_hdnCOACode').value = eventArgs.get_value();
        }
    </script>

</asp:Content>


<%--    <div style="margin-left:500px">
    <p>
        <b>Chart of Account Detail</b></p>
        </div>
    <div class="bigscroll" >
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvCOADetail" runat="server" Width="100%" OnRowUpdating="gvCOADetail_RowUpdating"
                    OnRowEditing="gvCOADetail_RowEditing" EmptyDataText="No COA Data Found!" ShowFooter="True"
                    AutoGenerateColumns="False" OnRowCommand="gvCOADetail_RowCommand" DataKeyNames="Expense_Type_Detail_COA_ID"
                    EnableTheming="true" Visible="false">
                    <Columns>
                        <asp:CommandField ShowEditButton="True" ValidationGroup="COA"></asp:CommandField>
                        <asp:TemplateField>
                            <FooterTemplate>
                                <asp:LinkButton ID="btnCOAAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="COA"></asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnCOADel" ValidationGroup="COA" Text="Delete" runat="server"
                                    CommandName="Delete" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%-- <asp:TemplateField HeaderText="ID">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Expense_Type_Detail_COA_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                        <asp:TemplateField HeaderText="Department">
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlDepartmentEdit" runat="server" CssClass="smallselect" DataSource="<%#fillddlDepartment()%>"
                                    DataTextField="Name" DataValueField="Department_ID" SelectedValue='<%#Container.DataItem("Department_ID")%>'
                                    ValidationGroup="COA" />
                                <asp:RequiredFieldValidator ID="rfvDepartmentEdit" runat="server" ControlToValidate="ddlDepartmentEdit"
                                    CssClass="error" Display="Dynamic" ErrorMessage="Department is required!" ValidationGroup="COA"
                                    InitialValue="">*</asp:RequiredFieldValidator>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:DropDownList ID="ddlDepartmentAdd" runat="server" CssClass="smallselect" DataSource="<%#fillddlDepartment()%>"
                                    DataTextField="Name" DataValueField="Department_ID" ValidationGroup="COA" />
                                <asp:RequiredFieldValidator ID="rfvDepartmentAdd" runat="server" ControlToValidate="ddlDepartmentAdd"
                                    CssClass="error" Display="Dynamic" ErrorMessage="Department is required!" InitialValue=""
                                    ValidationGroup="COA">*</asp:RequiredFieldValidator>
                            </FooterTemplate>
                            <ItemTemplate>
                                <%#Container.DataItem("Department_Name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="COA Code">
                            <FooterTemplate>
                                <asp:TextBox ID="txtCOA" runat="server" Text="" Width="150px" CssClass="textBoxLeftSmall"
                                    OnTextChanged="txtCOA_TextChanged" AutoPostBack="true"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="ace" TargetControlID="txtCOA" ServiceMethod="GetCOAList"
                                    CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="AutoCompleteListhighlight"
                                    CompletionListItemCssClass="AutoCompleteListCss" CompletionSetCount="1000" OnClientItemSelected="IAmSelected"
                                    runat="server" UseContextKey="True" />
                                <div id="AutoCompleteMyElement">
                                </div>
                                <asp:RequiredFieldValidator ID="rfvCOAAdd" runat="server" CssClass="error" ControlToValidate="txtCOA"
                                    Display="Dynamic" ErrorMessage="COA is required." ValidationGroup="COA">*</asp:RequiredFieldValidator>
                                <asp:HiddenField ID="hdnCOACode" runat="server" Value="" />
                            </FooterTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtCOAEdit" runat="server" Width="150px" CssClass="textBoxLeftSmall"
                                    OnTextChanged="txtCOAEdit_TextChanged" AutoPostBack="true" Text='<%# Eval("COA_ID") %>'></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceEdit" TargetControlID="txtCOAEdit" ServiceMethod="GetCOAList"
                                    CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="AutoCompleteListhighlight"
                                    CompletionListItemCssClass="AutoCompleteListCss" CompletionSetCount="1000" OnClientItemSelected="IAmSelected"
                                    runat="server" UseContextKey="True" />
                                <div id="AutoCompleteMyElement">
                                </div>
                                <asp:RequiredFieldValidator ID="rfvCOAEdit" runat="server" CssClass="error" ControlToValidate="txtCOAEdit"
                                    Display="Dynamic" ErrorMessage="COA is required." ValidationGroup="COA">*</asp:RequiredFieldValidator>
                                <asp:HiddenField ID="hdnCOACode" runat="server" Value='<%# Eval("COA_ID") %>' />
                            </EditItemTemplate>
                            <ItemTemplate>
                                <%#Container.DataItem("COA_ID")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="COA_Name" HeaderText="COA Name" ItemStyle-Width="280px" />
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>--%>