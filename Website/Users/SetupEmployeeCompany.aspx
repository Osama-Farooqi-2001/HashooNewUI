<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupEmployeeCompany.aspx.vb" Inherits="SetupEmployeeCompanies" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .align {
            text-align: left !important;
            padding: 9px !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>Setup Company Assign To User</p>
    </div>
    <asp:UpdatePanel ID="upCompanyAssignment" runat="server">
        <ContentTemplate>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
            </table>
            <br />
            <table class="tbl-content">

                <tr>

                    <td>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div style="display: none">
                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                </div>

                                <div style="display: none">
                                    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>


                    <td class="tdRight" style="width: 155px;">Company <span class="error">*</span></td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCompany" runat="server" CssClass="select" AutoPostBack="true">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Type </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlUserType" runat="server" AutoPostBack="True" CssClass="select">
                                    <asp:ListItem Text="--Select--" Value="0" />
                                    <asp:ListItem Text="Employee" Value="E" />
                                    <asp:ListItem Text="Supplier" Value="S" />
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td colspan="2"></td>
                </tr>
            </table>

            <div class="clear"></div>
            <br />
            <div id="Employee" runat="server" style="font-family: Arial,Helvetica,sans-serif !important; font-size: 12px !important;" visible="false" cellpadding="20%" cellspacing="20%" width="60%">
                <tr>
                    <td class="tdRight">User ID &nbsp;&nbsp;
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtUser" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetEmployeeList"
                            TargetControlID="txtUser" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeID">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>
                    </td>
                    <td>&nbsp;&nbsp;
                    </td>
                    <td class="tdRight">Department &nbsp;&nbsp;
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlDepartment" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td>&nbsp;&nbsp;&nbsp;
                    </td>
                    <td class="tdRight">Property &nbsp;&nbsp;
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td>&nbsp;&nbsp;&nbsp;
                    </td>

                    <td class="tdLeft">
                        <asp:Button ID="btnSearch" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                </tr>
            </div>
            <div class="clear"></div>
            <br />

            <div id="divAssign" runat="server" visible="false">
                <div style="margin-bottom: 10px; height: 300px; overflow-y: scroll; overflow-x: hidden">
                    <asp:GridView ID="gvUserName" runat="server" EmptyDataText="No Records Found." AutoGenerateColumns="False" AllowPaging="false" SkinID="WithOutPaging" DataKeyNames="Username">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <input type="checkbox" id="ChkSelectUsersAll" runat="server" class="ChkAll" onchange="Call(this)" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkUserName" runat="server" Checked='<%# Container.DataItem("Status") %>' CssClass="ChkSingle" onclick="OnselectedValueDisplayintextbox(this)" />
                                    <div style="display: none">
                                        <table>
                                            <asp:Label ID="ID" Text='<%# Eval("UserName")%>' runat="server"></asp:Label>
                                        </table>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="UserName" HeaderText="User ID" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="EMP_NAME" HeaderText="Employee" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="Dep_Name" HeaderText="Department" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="Branch_name" HeaderText="Property" ItemStyle-Width="20%"></asp:BoundField>

                        </Columns>
                    </asp:GridView>

                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="center">
                                <asp:Button AccessKey="V" ID="btnView" runat="server" Visible="false" CssClass="button" Text="View"></asp:Button>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                    </table>

                    <asp:GridView ID="gvSupplier" SkinID="WithOutPaging" runat="server" DataKeyNames="User_ID" AutoGenerateSelectButton="false" AutoGenerateColumns="False">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkUserName" runat="server" Checked='<%# Container.DataItem("Status") %>' onclick="OnselectedValueDisplayintextbox(this)" />
                                    <div style="display: none">
                                        <table>
                                            <asp:Label ID="ID" Text='<%# Eval("User_ID")%>' runat="server"></asp:Label>
                                        </table>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="User_ID" HeaderText="User ID" ItemStyle-Width="10%"></asp:BoundField>
                            <asp:BoundField DataField="EMP_NAME" HeaderText="Supplier" ItemStyle-Width="20%"></asp:BoundField>
                            <asp:BoundField DataField="Address1" HeaderText="Address 1" ItemStyle-Width="25%"></asp:BoundField>
                            <asp:BoundField DataField="City_Name" HeaderText="City" ItemStyle-Width="25%"></asp:BoundField>
                            <asp:BoundField DataField="Business_Nature_Name" HeaderText="Business Nature" ItemStyle-Width="45%"></asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="clear"></div>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">

                        <asp:Button AccessKey="S" ID="btnSave" runat="server" CssClass="button" Text="Save" Visible="false"></asp:Button>
                        <asp:Button AccessKey="R" ID="btnReset" runat="server" CssClass="button" Text="Reset" Visible="false"></asp:Button>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript">

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_pageLoaded(PageLoad);
        function PageLoad(sender, args) {
            $(".ChkAll").click(function () {
                $("[id$=chkUserName]").attr('checked', this.checked);
            });
            $("[id$=chkUserName]").click(function () {
                if ($("[id$=chkUserName]").length == $("[id$=chkUserName]:checked").length) {
                    $(".ChkAll").attr("checked", "checked");
                } else {
                    $(".ChkAll").removeAttr("checked");
                }
            });

           <%-- $("#<%=TextBox1.ClientID%>").val("");--%>
        }

        function Call(s, e) {
            if (s.checked == true) {
                $("#<%=TextBox2.ClientID%>").val(true)
            }

            else {
                $("#<%=TextBox2.ClientID%>").val(false)
                $("#<%=TextBox1.ClientID%>").val("")
            }

        }

        function SelectedEmployeeID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
        }

        function OnselectedValueDisplayintextbox(s, e) {
            var GetHideValue = $("#<%=TextBox1.ClientID%>").val();

            if (s.checked == true) {
                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                if (GetHideValue != "") {

                    $("#<%=TextBox1.ClientID%>").val(GetHideValue + "," + GetSelectedValue);
                }
                else {
                    $("#<%=TextBox1.ClientID%>").val(GetSelectedValue)

                }
            }
            else {

                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;

                var RemoveValue = GetHideValue.replace(GetSelectedValue, '');
                $("#<%=TextBox1.ClientID%>").val(RemoveValue)

            }

        }

    </script>
</asp:Content>


