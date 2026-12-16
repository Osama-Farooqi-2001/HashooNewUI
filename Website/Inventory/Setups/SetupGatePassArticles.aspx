<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupGatePassArticles.aspx.cs" Inherits="Inventory_Setups_Setup_GatePass_Articles" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        .hashoo-card .chzn-container,
        .hashoo-container .chzn-container {
            display: none !important;
        }

        html body form .hashoo-card select.hashoo-form-control {
            display: block !important;
            width: 100% !important;
            appearance: auto !important;
            -webkit-appearance: menulist !important;
            -moz-appearance: menulist !important;
        }

        .wf-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .wf-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .wf-search-row .wf-search-field {
            flex: 1 1 220px;
            max-width: 360px;
        }

        .wf-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .wf-switch input[type="checkbox"] {
            width: 42px !important;
            height: 22px !important;
            appearance: none !important;
            -webkit-appearance: none !important;
            background: #ced4da;
            border-radius: 999px;
            position: relative;
            cursor: pointer;
            transition: background 0.35s ease;
            outline: none;
            margin: 0;
            flex-shrink: 0;
        }

        .wf-switch input[type="checkbox"]::after {
            content: "";
            position: absolute;
            top: 2px;
            left: 2px;
            width: 18px;
            height: 18px;
            border-radius: 50%;
            background: #fff;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.25);
            transition: transform 0.35s ease;
        }

        .wf-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .wf-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .wf-grid-wrap,
        html body form .hashoo-table-wrapper.wf-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.wf-grid,
        html body form table.hashoo-table.wf-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.wf-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.wf-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.wf-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Gate Pass Articles</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtWarehouse" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <asp:HiddenField ID="hdnPropertyId" runat="server" />
                        <asp:HiddenField ID="hdnItemArticle" runat="server" />
                        <asp:HiddenField ID="hdnSubArticleId" runat="server" />

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtProperty.ClientID %>">Property</label>
                                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtProperty" ReadOnly="true" runat="server" CssClass="hashoo-form-control readonly"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtDepartment.ClientID %>">Department</label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtDepartment" ReadOnly="true" runat="server" CssClass="hashoo-form-control readonly"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlMajorGroup.ClientID %>">Major Group <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlMajorGroup" OnSelectedIndexChanged="ddlMajorGroup_SelectedIndexChanged" AutoPostBack="true"
                                            runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="qrfvMajorGroup" runat="server" ControlToValidate="ddlMajorGroup" InitialValue="0"
                                            ErrorMessage="Major Group is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false" ValidationGroup="Save">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlItemGroup.ClientID %>">Item Group <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlItemGroup" OnSelectedIndexChanged="ddlItemGroup_SelectedIndexChanged" AutoPostBack="true"
                                            Enabled="false" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvItemGroup" runat="server" ControlToValidate="ddlItemGroup" InitialValue="0"
                                            ErrorMessage="Item Group is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false" ValidationGroup="Save">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtItemArticle.ClientID %>">Item/Article Name <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtItemArticle" runat="server" OnTextChanged="txtItemArticle_TextChanged" AutoPostBack="true"
                                            Enabled="false" CssClass="hashoo-form-control"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="aceItems" runat="server" ServiceMethod="GetItemList"
                                            TargetControlID="txtItemArticle" CompletionListElementID="Div2" CompletionInterval="0"
                                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                                        </asp:AutoCompleteExtender>
                                        <div id="Div2">
                                        </div>
                                        <asp:RequiredFieldValidator ID="rfvItemArticle" runat="server" ControlToValidate="txtItemArticle" ValidationGroup="Save"
                                            ErrorMessage="Item/Article Name is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtSubItemArticleName.ClientID %>">Sub Item/Article Name <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSubItemArticleName" runat="server" Enabled="false" MaxLength="500" CssClass="hashoo-form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtSubItemArticleName" ValidationGroup="Save"
                                            ErrorMessage="Sub Item/Article Name is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtUoM.ClientID %>">Sub UoM <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtUoM" Enabled="false" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvUOM" runat="server" ControlToValidate="txtUoM" ValidationGroup="Save"
                                            ErrorMessage="Sub UoM is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsActive" runat="server" Checked="true" />
                                </div>
                            </div>
                        </div>

                        <%-- ValidationSummary kept commented as original --%>

                        <div id="divHideUP" runat="server" class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtUnitPrice.ClientID %>">Unit Price</label>
                                <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtUnitPrice" Enabled="false" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteUnitPrice" runat="server" TargetControlID="txtUnitPrice"
                                            FilterType="Custom" ValidChars=".0123456789">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button ID="btnSave" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnReset" runat="server" CssClass="hashoo-btn hashoo-btn-secondary" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="wf-search-row hashoo-mb-3">
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= txtFind.ClientID %>">Sub Item/Article Name</label>
                                <asp:TextBox ID="txtFind" runat="server" MaxLength="500" CssClass="hashoo-form-control"></asp:TextBox>
                            </div>
                            <div>
                                <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="View" OnClick="btnFind_Click"></asp:Button>
                            </div>
                        </div>

                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView SkinID="WithOutPaging" ID="gvGatePassArticles" AllowPaging="false" DataKeyNames="GatePassArticleId"
                                OnSelectedIndexChanged="gvGatePassArticles_SelectedIndexChanged" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField DataField="GatePassArticleId" HeaderText="GatePassArticleId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <%--1--%>
                                    <asp:BoundField DataField="Property" HeaderText="Property" HtmlEncode="false" />
                                    <%--2--%>
                                    <asp:BoundField DataField="PropertyId" HeaderText="PropertyId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <%--3--%>
                                    <asp:BoundField DataField="Major Group Category" HeaderText="Major Group" HtmlEncode="false" />
                                    <%--4--%>
                                    <asp:BoundField DataField="MajorGroupCategoryId" HeaderText="MajorGroupCategoryId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <%--5--%>
                                    <asp:BoundField DataField="Item Group Category" HeaderText="Item Group" HtmlEncode="false" />
                                    <%--6--%>
                                    <asp:BoundField DataField="ItemGroupCategoryId" HeaderText="ItemGroupCategoryId" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <%--7--%>
                                    <asp:BoundField DataField="Root Article Id" HeaderText="Article ID" HtmlEncode="false" />
                                    <%--8--%>
                                    <asp:BoundField DataField="Root Article Name" HeaderText="Article Name" HtmlEncode="false" />
                                    <%--9--%>
                                    <asp:BoundField DataField="Sub Article Id" HeaderText="Sub Article ID" />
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
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">

        function SelectedItemID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemArticle.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemArticle.ClientID%>").val(name[0].trim())
        }

    </script>
</asp:Content>
