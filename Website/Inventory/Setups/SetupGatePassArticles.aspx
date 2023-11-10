<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupGatePassArticles.aspx.cs" Inherits="Inventory_Setups_Setup_GatePass_Articles" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="server">
    <asp:UpdatePanel ID="updtWarehouse" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Setup Gate Pass Articles</p>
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
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                        <asp:HiddenField ID="hdnPropertyId" runat="server" />
                        <asp:HiddenField ID="hdnItemArticle" runat="server" />
                        <asp:HiddenField ID="hdnSubArticleId" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtProperty" ReadOnly="true" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Department </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtDepartment" ReadOnly="true" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Major Group <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">

                            <ContentTemplate>

                                <asp:DropDownList ID="ddlMajorGroup" OnSelectedIndexChanged="ddlMajorGroup_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="qrfvMajorGroup" runat="server" ControlToValidate="ddlMajorGroup" InitialValue="0"
                                    ErrorMessage="Major Group is required." CssClass="error" Display="Dynamic" EnableClientScript="false" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Item Group <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>

                                <asp:DropDownList ID="ddlItemGroup" OnSelectedIndexChanged="ddlItemGroup_SelectedIndexChanged" AutoPostBack="true" Enabled="false" runat="server">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="rfvItemGroup" runat="server" ControlToValidate="ddlItemGroup" InitialValue="0"
                                    ErrorMessage="Item Group is required." CssClass="error" Display="Dynamic" EnableClientScript="false" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Item/Article Name <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItemArticle" runat="server" OnTextChanged="txtItemArticle_TextChanged" AutoPostBack="true" Enabled="false"></asp:TextBox>

                                <asp:AutoCompleteExtender ID="aceItems" runat="server" ServiceMethod="GetItemList"
                                    TargetControlID="txtItemArticle" CompletionListElementID="Div2" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                                </asp:AutoCompleteExtender>
                                <div id="Div2">
                                </div>

                                <asp:RequiredFieldValidator ID="rfvItemArticle" runat="server" ControlToValidate="txtItemArticle" ValidationGroup="Save"
                                    ErrorMessage="Item/Article Name is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Sub Item/Article Name <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSubItemArticleName" runat="server" Enabled="false" MaxLength="500"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtSubItemArticleName" ValidationGroup="Save"
                                    ErrorMessage="Sub Item/Article Name is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Sub UoM <span class="error">*</span></td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtUoM" Enabled="false" runat="server"></asp:TextBox>

                                <asp:RequiredFieldValidator ID="rfvUOM" runat="server" ControlToValidate="txtUoM" ValidationGroup="Save"
                                    ErrorMessage="Sub UoM is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">
                        <label for="chkIsActive">Active</label>
                    </td>
                    <td class="tdleft">
                        <asp:CheckBox ID="chkbx_IsActive" runat="server" Style="position: relative; top: 2px; left: 4px;" Checked="true" />
                    </td>


                </tr>

                <%--                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupWarehouse" runat="server" CssClass="error" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>--%>

                <tr>
                    <td></td>
                    <td></td>


                    <div id="divHideUP" runat="server">
                        <td class="tdRight">Unit Price </td>
                        <td class="tdleft">
                            <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtUnitPrice" Enabled="false" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteUnitPrice" runat="server" TargetControlID="txtUnitPrice"
                                        FilterType="Custom" ValidChars=".0123456789">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </div>
                </tr>

            </table>

            <table style="margin-right: 15px; margin-left: 670px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                        <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                    </td>
                </tr>
            </table>

            <table>
                <tr>
                    <td class="tdRight">Sub Item/Article Name</td>
                    <td class="tdleft">
                        <asp:TextBox ID="txtFind" runat="server" MaxLength="500" Width="200px"></asp:TextBox>
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View" OnClick="btnFind_Click"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="gvGatePassArticles" AllowPaging="false" DataKeyNames="GatePassArticleId" Width="130%" OnSelectedIndexChanged="gvGatePassArticles_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                    <Columns>
                        <asp:BoundField DataField="GatePassArticleId" HeaderText="GatePassArticleId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <%--1--%>
                        <asp:BoundField DataField="Property" HeaderText="Property" HtmlEncode="false" />
                        <%--2--%>
                        <asp:BoundField DataField="PropertyId" HeaderText="PropertyId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <%--3--%>

                        <asp:BoundField DataField="Major Group Category" HeaderText="Major Group Category" HtmlEncode="false" />
                        <%--4--%>
                        <asp:BoundField DataField="MajorGroupCategoryId" HeaderText="MajorGroupCategoryId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <%--5--%>

                        <asp:BoundField DataField="Item Group Category" HeaderText="Item Group Category" HtmlEncode="false" />
                        <%--6--%>
                        <asp:BoundField DataField="ItemGroupCategoryId" HeaderText="ItemGroupCategoryId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <%--7--%>

                        <asp:BoundField DataField="Root Article Id" HeaderText="Root Article Id" HtmlEncode="false" />
                        <%--8--%>
                        <asp:BoundField DataField="Root Article Name" HeaderText="Root Article Name" HtmlEncode="false" />
                        <%--9--%>

                        <asp:BoundField DataField="Sub Article Id" HeaderText="Sub Article Id" />
                        <%--10--%>
                        <asp:BoundField DataField="Sub Article Name" HeaderText="Sub Article Name" />
                        <%--11--%>

                        <asp:BoundField DataField="Sub UOM" HeaderText="Sub UOM" />
                        <%--12--%>
                        <asp:BoundField DataField="Unit Price" HeaderText="Unit Price" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <%--13--%>

                        <asp:BoundField DataField="Created By" HeaderText="Created By" />
                        <%--14--%>
                        <asp:BoundField DataField="Created Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <%--15--%>

                        <asp:BoundField DataField="Modified By" HeaderText="Modified By" />
                        <%--16--%>
                        <asp:BoundField DataField="Modified Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <%--17--%>

                        <asp:BoundField DataField="Active" HeaderText="Active" />
                        <%--18--%>
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">

        function SelectedItemID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemArticle.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemArticle.ClientID%>").val(name[0].trim())
        }

    </script>
</asp:Content>
