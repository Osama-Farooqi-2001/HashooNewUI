<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="Master_Company_Setup.aspx.cs" Inherits="HRM_Setup_Master_Company_Setup" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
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

        html body form .hashoo-card input.company-numeric-input,
        html body form .hashoo-card input.company-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .company-date-wrap {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .company-date-wrap .hashoo-form-control {
            flex: 1 1 auto;
        }

        .company-cal-icon {
            cursor: pointer;
            flex-shrink: 0;
        }

        .company-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .company-switch input[type="checkbox"] {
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

        .company-switch input[type="checkbox"]::after {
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

        .company-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .company-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .company-switch label {
            margin: 0 !important;
            font-weight: 600;
            color: #212529;
            cursor: pointer;
        }

        .company-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .company-grid-wrap {
            overflow-x: auto;
        }

        .company-grid-wrap .hashoo-table {
            margin-bottom: 0;
            width: 100%;
        }

        .company-grid-wrap .hashoo-table th,
        .company-grid-wrap .hashoo-table td {
            white-space: nowrap;
            vertical-align: middle;
        }

        html body form .company-grid-wrap table.hashoo-table tr.company-empty-row td,
        html body form .company-grid-wrap .company-empty-row td,
        .company-grid-wrap .company-empty-row td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 16px !important;
            border: none !important;
            background: transparent !important;
            white-space: normal !important;
        }
        .company-empty-msg {
            display: inline-block !important;
            padding: 8px 16px !important;
            background-color: #f8d7da !important;
            color: #842029 !important;
            font-size: 14px !important;
            font-weight: 600 !important;
            border-radius: 6px !important;
            line-height: 1.3 !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Hashoo Group of Companies</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="udpEmpCompanyForm" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <asp:HiddenField ID="hdnID" runat="server" />
                                <label class="hashoo-form-label" for="<%= txtCompanyName.ClientID %>">
                                    Company Name <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtCompanyName" runat="server" MaxLength="100"
                                    CssClass="hashoo-form-control" placeholder="Enter company name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="txtCompanyName"
                                    ErrorMessage="Company Name is requried." ValidationGroup="ValidateCompany"
                                    SetFocusOnError="true" Display="Dynamic" CssClass="hashoo-validation-error"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtTradeMark.ClientID %>">Trade Mark</label>
                                <asp:TextBox ID="txtTradeMark" runat="server" MaxLength="50"
                                    CssClass="hashoo-form-control" placeholder="Enter trade mark"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlCompanyType.ClientID %>">Company Type</label>
                                <asp:DropDownList ID="ddlCompanyType" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                    <asp:ListItem Value="">--Select--</asp:ListItem>
                                    <asp:ListItem>Private</asp:ListItem>
                                    <asp:ListItem>Public</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlCompanyNature.ClientID %>">Company Nature</label>
                                <asp:DropDownList ID="ddlCompanyNature" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                    <asp:ListItem Value="">--Select--</asp:ListItem>
                                    <asp:ListItem>Manufacturer</asp:ListItem>
                                    <asp:ListItem>Manufacturer & Services</asp:ListItem>
                                    <asp:ListItem>Service</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtNtNo.ClientID %>">N.T. No.</label>
                                <asp:TextBox ID="txtNtNo" runat="server" MaxLength="50" SkinID="small-textboxNumeric"
                                    CssClass="hashoo-form-control company-numeric-input" placeholder="Enter NT number"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="fteEmployeeID" runat="server" TargetControlID="txtNtNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtSalesTax.ClientID %>">Sales Tax No.</label>
                                <asp:TextBox ID="txtSalesTax" runat="server" MaxLength="50" SkinID="small-textboxNumeric"
                                    CssClass="hashoo-form-control company-numeric-input" placeholder="Enter sales tax number"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtSalesTax"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtRegistrationNo.ClientID %>">Registration No.</label>
                                <asp:TextBox ID="txtRegistrationNo" runat="server" MaxLength="50" SkinID="small-textboxNumeric"
                                    CssClass="hashoo-form-control company-numeric-input" placeholder="Enter registration number"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRegistrationNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtRegistrationDate.ClientID %>">
                                    Registration Date <span class="hashoo-text-danger">*</span>
                                </label>
                                <div class="company-date-wrap">
                                    <asp:TextBox ID="txtRegistrationDate" runat="server" MaxLength="10"
                                        SkinID="small-textbox-disabled" Enabled="false"
                                        CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                    <asp:Image ID="imgEffectiveDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png"
                                        ImageAlign="AbsMiddle" CausesValidation="false" CssClass="company-cal-icon" />
                                    <ajaxToolkit:CalendarExtender ID="ceEffectiveDate" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtRegistrationDate" Format="dd/MM/yyyy" PopupButtonID="imgEffectiveDate">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvRegistrationDate" runat="server"
                                    ErrorMessage="Registration Date is requried." ValidationGroup="ValidateCompany"
                                    SetFocusOnError="true" ControlToValidate="txtRegistrationDate"
                                    Display="Dynamic" CssClass="hashoo-validation-error"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtWebSiteAddress.ClientID %>">Website</label>
                                <asp:TextBox ID="txtWebSiteAddress" runat="server" MaxLength="50"
                                    CssClass="hashoo-form-control" placeholder="www.example.com"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="reURL" runat="server" CssClass="hashoo-validation-error"
                                    ControlToValidate="txtWebSiteAddress" Display="Dynamic" SetFocusOnError="true"
                                    ValidationExpression="([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"
                                    ValidationGroup="ValidateCompany" ErrorMessage="Please enter Url as www.example.com"></asp:RegularExpressionValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtRegisteredAddress.ClientID %>">Registered Address</label>
                                <asp:TextBox ID="txtRegisteredAddress" runat="server" MaxLength="100"
                                    CssClass="hashoo-form-control" placeholder="Enter registered address"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtOtherInformation.ClientID %>">Other Information</label>
                                <asp:TextBox ID="txtOtherInformation" runat="server" MaxLength="100" TextMode="MultiLine"
                                    Rows="3" CssClass="hashoo-form-control" placeholder="Enter other information"></asp:TextBox>
                                <div id="divLocation" style="display: none"></div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">&nbsp;</label>
                                <div class="company-switch">
                                    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                    <label for="<%= chkIsActive.ClientID %>">Active</label>
                                </div>
                            </div>
                        </div>

                        <div class="company-actions hashoo-mb-2">
                            <asp:Button ID="btnSave" AccessKey="S" ValidationGroup="ValidateCompany" runat="server"
                                Text="Save" OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset"
                                OnClick="btnReset_Click" CssClass="hashoo-btn hashoo-btn-secondary"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="company-grid-wrap">
                            <asp:GridView ID="dgCompany" runat="server" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="true"
                                DataKeyNames="CompanyID" DataSourceID="odsCompany" Width="100%"
                                EnableTheming="false" CssClass="hashoo-table table table-hover"
                                OnPageIndexChanging="dgCompany_PageIndexChanging"
                                OnSelectedIndexChanged="dgCompany_SelectedIndexChanged">
                                <EmptyDataRowStyle CssClass="company-empty-row" />
                                <EmptyDataTemplate>
                                    <span class="company-empty-msg">Data Not Found!</span>
                                </EmptyDataTemplate>
                                <Columns>
                                    <%--                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="imbSelect" runat="server" CommandName="Select" CommandArgument='<%# Eval("CompanyID") %>'
                                    ImageUrl="~/App_Themes/Main/img/select.png" CausesValidation="false" ToolTip="Edit" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                    <asp:BoundField DataField="CompanyID" HeaderText="Company ID" />
                                    <asp:BoundField DataField="CompanyName" HeaderText="Company" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="TradeMark" HeaderText="Trade Mark" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="CompanyType" HeaderText="Company Type" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="CompanyNature" HeaderText="Company Nature" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="NTNo" HeaderText="N.T. No." HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="SalesTaxNo" HeaderText="Sales Tax No." HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="RegistrationNo" HeaderText="Registration No." HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="RegistrationDate" HeaderText="Registration Date" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-" />
                                    <asp:TemplateField HeaderText="Website" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <a href='<%# string.Concat( "http://" +  DataBinder.Eval(Container.DataItem, "URL"))%>'
                                                target="_blank">
                                                <%# DataBinder.Eval(Container.DataItem, "URL")%>
                                            </a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="RegisteredAddress" HeaderText="Registered Address" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="OtherInformation" HeaderText="Other Information" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />

                                    <asp:TemplateField HeaderText="Active" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblActive" runat="server" Text=' <%# Convert.ToBoolean(Eval("IsActive")) == false ? "No" : "Yes" %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:ObjectDataSource ID="odsCompany" runat="server" SelectMethod="fillCompanyDataInGrid"
                                EnablePaging="true" SelectCountMethod="CountCompanyDataInGrid" TypeName="HRMS.Data.BLL.MasterCompanySetupBO">
                                <SelectParameters>
                                    <asp:Parameter Name="startRowIndex" Type="Int32" />
                                    <asp:Parameter Name="maximumRows" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            $('[id$=txtOtherInformation]').live("contextmenu", function (e) {
                e.preventDefault();
            });
            prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                $("[id$=txtOtherInformation]").keyup(function () {
                    limitChars("txtOtherInformation", 100, 'divLocation');
                })
            });
            $("[id$=txtOtherInformation]").keyup(function () {
                limitChars("txtOtherInformation", 100, 'divLocation');
            });
        });
        function limitChars(textid, limit, infodiv) {
            var text = $('[id$=' + textid + ']').val();
            var textlength = text.length;
            if (textlength > limit) {

                $('#' + infodiv).html('You cannot write more then ' + limit + ' characters!');
                $('#[id$=' + textid + ']').val(text.substr(0, limit));
                $('#' + infodiv).css('display', 'block');
                return false;
            }
            else if (textlength == 0) {
                $('#' + infodiv).html('');
                $('#' + infodiv).css('display', 'none');
            }
            else {
                $('#' + infodiv).css('display', 'block');
                $('#' + infodiv).html('You have ' + (limit - textlength) + ' characters left.');
                return true;
            }
        }
    </script>
</asp:Content>
