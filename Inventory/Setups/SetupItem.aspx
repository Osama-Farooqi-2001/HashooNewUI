<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" EnableEventValidation="true" ValidateRequest="true" ViewStateMode="Enabled"
    CodeFile="SetupItem.aspx.cs" Inherits="Inventory_Setups_SetupItem" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder,
        html body form .hashoo-card textarea.hashoo-form-control::placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            opacity: 1 !important;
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

        html body form .hashoo-card input.item-numeric-input,
        html body form .hashoo-card input.item-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .item-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .item-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .item-search-row .item-search-field {
            flex: 1 1 200px;
            max-width: 320px;
        }

        .item-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .item-switch input[type="checkbox"] {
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

        .item-switch input[type="checkbox"]::after {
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

        .item-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .item-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .item-switch label {
            margin: 0 !important;
            font-weight: 600;
            color: #212529;
            cursor: pointer;
        }

        .item-radio-row {
            display: flex;
            align-items: center;
            gap: 16px;
            min-height: 36px;
        }

        .item-image-box {
            text-align: center;
        }

        .item-image-box img {
            height: 120px;
            width: 120px;
            border: 1px solid #dee2e6;
            border-radius: 6px;
            object-fit: cover;
            background: #fff;
        }

        .item-upload-wrap {
            position: relative;
            width: 120px;
            margin: 10px auto 0;
            height: 32px;
        }

        .item-upload-wrap input[type="file"] {
            position: absolute;
            width: 120px;
            height: 32px;
            opacity: 0;
            z-index: 2;
            cursor: pointer;
            left: 0;
            top: 0;
        }

        .item-upload-wrap .item-choose-btn {
            position: absolute;
            width: 120px;
            left: 0;
            top: 0;
            z-index: 0;
            height: 32px;
        }

        .item-grid-wrap,
        html body form .hashoo-table-wrapper.item-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.item-grid,
        html body form table.hashoo-table.item-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.item-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.item-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.item-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        .item-unused-fields {
            display: none !important;
        }

        .item-pager {
            margin-top: 20px;
            margin-bottom: 40px;
            text-align: center;
        }
    </style>

    <script type="text/javascript">
        function preview(input) {
            if (input.files && input.files[0]) {
                let reader = new FileReader();

                reader.onload = function (e) {
                    $('#imgItem').attr('src', e.target.result);
                    console.log(e.target.result);

                }

                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Item / Article</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtItem" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblerror" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-8">
                                <div class="row hashoo-mb-4">
                                    <div class="col-md-6">
                                        <label class="hashoo-form-label" for="<%= ddlCategoryID.ClientID %>">
                                            Item Group Category <span class="hashoo-text-danger">*</span>
                                        </label>
                                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlCategoryID" runat="server"
                                                    OnSelectedIndexChanged="ddlCategoryID_SelectedIndexChanged"
                                                    AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvCategoryID" runat="server" CssClass="hashoo-validation-error"
                                                    ValidationGroup="master" InitialValue="" ErrorMessage="Item Group Category is required."
                                                    ControlToValidate="ddlCategoryID" EnableClientScript="False" Display="Dynamic"></asp:RequiredFieldValidator>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="hashoo-form-label" for="<%= txtAssetCode.ClientID %>">Fixed Asset Code</label>
                                        <asp:TextBox ID="txtAssetCode" runat="server" CssClass="hashoo-form-control"
                                            placeholder="Enter fixed asset code"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row hashoo-mb-4">
                                    <div class="col-md-6">
                                        <label class="hashoo-form-label" for="<%= txtItemID.ClientID %>">
                                            Item ID <span class="hashoo-text-danger">*</span>
                                        </label>
                                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtItemID" runat="server" MaxLength="50"
                                                    CssClass="hashoo-form-control" placeholder="Enter item ID"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvItemID" runat="server" CssClass="hashoo-validation-error"
                                                    ErrorMessage="Item ID is required." ControlToValidate="txtItemID"
                                                    EnableClientScript="False" ValidationGroup="master" Display="Dynamic">
                                                </asp:RequiredFieldValidator>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="hashoo-form-label" for="<%= txtItemName.ClientID %>">
                                            Item / Article Name <span class="hashoo-text-danger">*</span>
                                        </label>
                                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtItemName" runat="server" MaxLength="100"
                                                    CssClass="hashoo-form-control" placeholder="Enter item / article name"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvItemName" runat="server" ValidationGroup="master"
                                                    CssClass="hashoo-validation-error" ErrorMessage="Item / Article Name is required."
                                                    ControlToValidate="txtItemName" EnableClientScript="False" Display="Dynamic">
                                                </asp:RequiredFieldValidator>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>

                                <div class="row hashoo-mb-4">
                                    <div class="col-md-6">
                                        <label class="hashoo-form-label" for="<%= txtDescription.ClientID %>">Description</label>
                                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtDescription" runat="server" MaxLength="255"
                                                    CssClass="hashoo-form-control" placeholder="Enter description"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="hashoo-form-label" for="<%= txtPartNo.ClientID %>">Part No.</label>
                                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtPartNo" runat="server" MaxLength="100"
                                                    CssClass="hashoo-form-control" placeholder="Enter part number"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-4">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <div class="item-image-box">
                                            <asp:HyperLink ID="hypImgEmployee" runat="server" ToolTip="Blank user"
                                                Style="display: inline-block; border-radius: 3px; overflow: hidden;">
                                                <asp:Image ID="imgItem" ClientIDMode="Static"
                                                    ImageUrl="~/Images/CatalogImgs/default.png"
                                                    OnClick="imbClearImage_Click"
                                                    Style="height: 120px; width: 120px; border-width: 0px;"
                                                    runat="server" />
                                            </asp:HyperLink>
                                            <asp:Panel ID="PnPOPUPMain" runat="server" CssClass="item-upload-wrap">
                                                <asp:FileUpload ID="FpEmployeePic" ToolTip="Provide JPG or PNG format." runat="server"
                                                    onchange="preview(this);" />
                                                <input type="button" value="Choose Image" class="item-choose-btn hashoo-btn hashoo-btn-secondary" />
                                                <asp:RegularExpressionValidator ID="revEmployeePic" runat="server"
                                                    ViewStateMode="Disabled" ErrorMessage="Upload jpg and png files only."
                                                    ValidationExpression="^.+(.jpg|.png)$"
                                                    CssClass="hashoo-validation-error"
                                                    ControlToValidate="FpEmployeePic"
                                                    ValidationGroup="master" Display="Dynamic"> </asp:RegularExpressionValidator>
                                            </asp:Panel>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnSave" />
                                    </Triggers>
                                </asp:UpdatePanel>

                                <asp:Button Visible="false" ID="LnkBtnUploadPicture" runat="server" Style="outline: none;" Text="Upload Image"></asp:Button>
                                <asp:HiddenField ID="UploadImagePath" runat="server" />
                                <%--<asp:HiddenField ID="UploadImagePathEdit" runat="server" />--%>
                                <ajaxToolkit:ModalPopupExtender ID="MdPopupUploadPicture" BackgroundCssClass="modalBackground"
                                    DropShadow="false" TargetControlID="LnkBtnUploadPicture" PopupControlID="PnPOPUPMain"
                                    runat="server" CancelControlID="ImgClose">
                                </ajaxToolkit:ModalPopupExtender>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlMeasurementType.ClientID %>">
                                    UOM <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlMeasurementType" runat="server" EnableTheming="false"
                                            CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvMeasurementType" ValidationGroup="master" Display="Dynamic"
                                            runat="server" SetFocusOnError="true" CssClass="hashoo-validation-error"
                                            ErrorMessage="Measurement Type is required." ControlToValidate="ddlMeasurementType"
                                            EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlExpenditureType.ClientID %>">
                                    Expenditure Type <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="UpdatePanel355" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlExpenditureType" runat="server" EnableTheming="false"
                                            CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvExpenseType" runat="server" ControlToValidate="ddlExpenditureType"
                                            ErrorMessage="Expenditure Type is required." CssClass="hashoo-validation-error"
                                            Display="Dynamic" ValidationGroup="master" EnableClientScript="False">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtlocation.ClientID %>">Location</label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtlocation" runat="server" MaxLength="100"
                                            CssClass="hashoo-form-control" placeholder="Enter location"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtMinimumLevel.ClientID %>">Minimum Level</label>
                                <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMinimumLevel" runat="server" SkinID="small-textboxNumeric" MaxLength="5"
                                            CssClass="hashoo-form-control item-numeric-input" Text="0" placeholder="0"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtMinimumLevel"
                                            FilterType="Custom" ValidChars=".0123456789" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= COA_Code.ClientID %>">COA Code</label>
                                <asp:TextBox ID="COA_Code" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter COA code"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtMaximumLevel.ClientID %>">Maximum Level</label>
                                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMaximumLevel" runat="server" MaxLength="5" SkinID="small-textboxNumeric"
                                            CssClass="hashoo-form-control item-numeric-input" Text="0" placeholder="0"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revMaximumLevel" runat="server" ControlToValidate="txtMaximumLevel"
                                            CssClass="hashoo-validation-error" EnableClientScript="False" ErrorMessage="Only Numeric values allowed!"
                                            ValidationExpression="\d+" Display="Dynamic">*</asp:RegularExpressionValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom"
                                            TargetControlID="txtMaximumLevel" ValidChars=".0123456789" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtReorderLevel.ClientID %>">Reorder Level</label>
                                <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtReorderLevel" runat="server" MaxLength="5" SkinID="small-textboxNumeric"
                                            CssClass="hashoo-form-control item-numeric-input" Text="0" placeholder="0"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revReorderLevel" runat="server" ControlToValidate="txtReorderLevel"
                                            CssClass="hashoo-validation-error" EnableClientScript="False" ErrorMessage="Only Numeric values allowed!"
                                            ValidationExpression="\d+" Display="Dynamic">*</asp:RegularExpressionValidator>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom"
                                            TargetControlID="txtReorderLevel" ValidChars=".0123456789" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Item Type</label>
                                <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                                    <ContentTemplate>
                                        <div class="item-radio-row">
                                            <asp:RadioButton ID="rbLocal" runat="server" Checked="True" GroupName="rbType" Text="Local" />
                                            <asp:RadioButton ID="rbImported" runat="server" GroupName="rbType" Text="Imported" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-4">
                                <div class="item-switch">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="ckbIsActive" Checked="true" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= ckbIsActive.ClientID %>">Active</label>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="item-switch">
                                    <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkIsSerialized" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= chkIsSerialized.ClientID %>">Serialized</label>
                                </div>
                            </div>
                            <div class="col-md-4 item-unused-fields" aria-hidden="true">
                                <label class="hashoo-form-label">Employee Tagging</label>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkEmployeeTagging" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-4">
                                <div class="item-switch">
                                    <asp:UpdatePanel ID="upTAR" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkTar" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= chkTar.ClientID %>">Technical Assessment Required</label>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="item-switch">
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkbx_mostfrequentitem" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= chkbx_mostfrequentitem.ClientID %>">Most Frequently Used</label>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="item-switch">
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkbx_IsPerishable" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= chkbx_IsPerishable.ClientID %>">Perishable</label>
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-4">
                                <div class="item-switch">
                                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkStoreItem" Checked="true" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= chkStoreItem.ClientID %>">Stock Item</label>
                                </div>
                            </div>
                        </div>

                        <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupItem" runat="server" CssClass="hashoo-validation-error"
                                    ShowMessageBox="True" ShowSummary="false" />
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <div class="item-actions hashoo-mb-3">
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="master"
                                OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary" Text="Save"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="hashoo-btn hashoo-btn-secondary"
                                OnClick="btnReset_Click" Text="Reset" CausesValidation="false"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="item-search-row">
                            <div class="item-search-field">
                                <label class="hashoo-form-label" for="<%= ddlCategoryFind.ClientID %>">Item Group Category</label>
                                <asp:DropDownList ID="ddlCategoryFind" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="item-search-field">
                                <label class="hashoo-form-label" for="<%= txtItem.ClientID %>">Item Name</label>
                                <asp:TextBox ID="txtItem" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Search item name"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click"
                                CssClass="hashoo-btn hashoo-btn-primary" Text="View"></asp:Button>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <div class="item-unused-fields" aria-hidden="true">
            <asp:Button ID="btnExport" Visible="false" runat="server" Text="Export"></asp:Button>
            <asp:Button ID="btnImport" Visible="false" runat="server" Text="Import"></asp:Button>
            <asp:FileUpload ID="fuCategory" Visible="false" runat="server" />
            <asp:HyperLink ID="HyperLink1" Visible="false" NavigateUrl="../InventoryCategoryDocs/ExcelFormatItem.xlsx"
                Style="width: 25px; height: auto;" runat="server">Import Excel Template</asp:HyperLink>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <div class="hashoo-table-wrapper item-grid-wrap">
                            <asp:GridView ID="GridView1" DataKeyNames="Item ID" AutoGenerateColumns="false"
                                OnDataBound="OnDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server"
                                Width="100%" AllowPaging="false" AllowSorting="False" EnableTheming="false"
                                CssClass="hashoo-table table table-hover item-grid" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="Category" HeaderText="Category" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                    <asp:BoundField DataField="AssetCode" HeaderText="Fixed Asset Code" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Item Id" HeaderText="Item ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Name" HeaderText="Item / Article Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                    <asp:BoundField DataField="Part No." HeaderText="Part No." HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Measurement Type" HeaderText="Units of Measurement" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="ExpenseName" HeaderText="Expenditure Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Min Level" HeaderText="Minimum Level" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Max Level" HeaderText="Maximum Level" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Reorder Level" HeaderText="Reorder Level" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Type" HeaderText="Item Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Is_Serialized" HeaderText="Serialized" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="MostFrequentItems" HeaderText="Most Frequently Used" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="IsPerishable" HeaderText="Perishable" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Store_Item" HeaderText="Stock Item" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Active" HeaderText="Active" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                </Columns>
                                <EmptyDataRowStyle CssClass="emptyrow" />
                                <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                            </asp:GridView>
                        </div>

                        <div class="item-pager">
                            <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                                Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                                OnCommand="ChangePage" Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                                Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                                Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                            <br />
                            <br />
                            <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                            <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                            <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                            <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</asp:Content>
