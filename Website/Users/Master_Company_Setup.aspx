<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="Master_Company_Setup.aspx.cs" Inherits="HRM_Setup_Master_Company_Setup" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <div class="content-header">
        <p>Setup Hashoo Group of Companies</p>
    </div>
    <asp:UpdatePanel ID="udpEmpCompanyForm" runat="server">
        <ContentTemplate>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>

            <table class="tbl-content">
                <tr>
                    <tr>
                        <td colspan="4" class="tdCenter">
                            <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <td class="tdRight">
                        <asp:HiddenField ID="hdnID" runat="server" />
                        Company Name <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtCompanyName" runat="server" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="txtCompanyName"
                            ErrorMessage="Company Name is requried." ValidationGroup="ValidateCompany" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Trade Mark
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTradeMark" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Company Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCompanyType" runat="server">
                            <asp:ListItem Value="">--Select--</asp:ListItem>
                            <asp:ListItem>Private</asp:ListItem>
                            <asp:ListItem>Public</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Company Nature
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCompanyNature" runat="server">
                            <asp:ListItem Value="">--Select--</asp:ListItem>
                            <asp:ListItem>Manufacturer</asp:ListItem>
                            <asp:ListItem>Manufacturer & Services</asp:ListItem>
                            <asp:ListItem>Service</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">N.T. No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtNtNo" runat="server" MaxLength="50" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteEmployeeID" runat="server" TargetControlID="txtNtNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Sales Tax No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSalesTax" runat="server" MaxLength="50" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtSalesTax"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Registration No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRegistrationNo" runat="server" MaxLength="50" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRegistrationNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Registration Date <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRegistrationDate" runat="server" MaxLength="10" SkinID="small-textbox-disabled" Enabled="false"></asp:TextBox>
                        <asp:Image ID="imgEffectiveDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png"
                            ImageAlign="AbsMiddle" CausesValidation="false" />
                        <ajaxToolkit:CalendarExtender ID="ceEffectiveDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtRegistrationDate" Format="dd/MM/yyyy" PopupButtonID="imgEffectiveDate">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvRegistrationDate" runat="server" ErrorMessage="Registration Date is requried."
                            ValidationGroup="ValidateCompany" SetFocusOnError="true" ControlToValidate="txtRegistrationDate"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Website
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtWebSiteAddress" runat="server" MaxLength="50"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="reURL" runat="server" CssClass="error" ControlToValidate="txtWebSiteAddress"
                            Display="Dynamic" SetFocusOnError="true" ValidationExpression="([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"
                            ValidationGroup="ValidateCompany" ErrorMessage="Please enter Url as www.example.com"></asp:RegularExpressionValidator>
                    </td>
                    <td class="tdRight">Registered Address
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRegisteredAddress" runat="server" MaxLength="100"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" valign="top">Other Information
                    </td>
                    <td class="tdLeft">
                        <table cellpadding="0" cellspacing="0">
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtOtherInformation" runat="server" MaxLength="100" TextMode="MultiLine"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <div id="divLocation" style="display: none">
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <td style="text-align: center;">

                        <asp:Button ID="btnSave" AccessKey="S" ValidationGroup="ValidateCompany" runat="server"
                            Text="Save" OnClick="btnSave_Click"></asp:Button>

                        <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset"
                            OnClick="btnReset_Click"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="dgCompany" runat="server" AutoGenerateColumns="false" AutoGenerateSelectButton="true" EmptyDataText="Data Not Found!"
                    DataKeyNames="CompanyID" DataSourceID="odsCompany"
                    OnPageIndexChanging="dgCompany_PageIndexChanging" OnSelectedIndexChanged="dgCompany_SelectedIndexChanged">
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
                        <asp:BoundField DataField="NTNo" HeaderText="N.T. No." HeaderStyle-Wrap="false" ItemStyle-Wrap="false"
                            NullDisplayText="-" />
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
                               <asp:Label ID="lblActive" runat="server" Text=' <%# Convert.ToBoolean(Eval("IsActive")) == false ? "No" : "Yes" %>' ></asp:Label>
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
        </ContentTemplate>
    </asp:UpdatePanel>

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
