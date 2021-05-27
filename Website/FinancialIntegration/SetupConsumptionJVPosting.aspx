<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupConsumptionJVPosting.aspx.cs" Inherits="FinancialIntegration_SetupConsumptionJVPosting" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Consumption JV for MFF
        </p>
    </div>
    <asp:UpdatePanel runat="server">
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
                    <td colspan="4">
                        <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property:
                    </td>


                    <td>
                        <asp:Label ID="txtproperty" runat="server"> </asp:Label>
                        <asp:Label ID="txtpropertyid" Visible="false" runat="server"> </asp:Label>


                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lbfrmdate" runat="server" Text="From Date "></asp:Label><span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <%-- <asp:UpdatePanel ID="UpFromDate" runat="server">
                                <ContentTemplate>--%>


                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ValidationGroup="View" ControlToValidate="txtFromDate" ErrorMessage="From Date required."></asp:RequiredFieldValidator>
                        <%-- </ContentTemplate>
                            </asp:UpdatePanel>--%>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lbtodate" runat="server" Text="To Date "></asp:Label><span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpEndDate" runat="server">
                            <ContentTemplate>

                                <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RequiredFieldValidator ID="rfvtodate" runat="server" ValidationGroup="View" ControlToValidate="txtToDate" ErrorMessage="To Date required."></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td style="display: none;">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionid" Style="width: 200%;" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">

                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnView" runat="server" Width="7%" ValidationGroup="View" Text="View" OnClick="btnView_Click" />
                                <asp:Button ID="btnpostedinGl" Width="7%" Visible="false" runat="server" Text="Post in GL" OnClick="btnpostedinGl_Click" OnClientClick="SelectedValuesDisabale()" />
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>

                </tr>
            </table>



            <br />
            <div class="clear">
            </div>
         <div id="Display"  >

                <asp:GridView ID="GvConsumptionJVPosting" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>


                        <asp:TemplateField HeaderText="sfasfasf">
                            <HeaderTemplate>
                                <asp:CheckBox ID="checkAll" runat="server" onclick="chkjvPosting(this)" />



                            </HeaderTemplate>
                            <ItemTemplate>


                                <asp:CheckBox ID="chk" runat="server" UseContextKey="True" onclick="onclickChkTrunsactionID(this)"></asp:CheckBox>

                                <div style="display: none;">
                                    <table>
                                        <asp:Label ID="ID" Text='<%# Eval("Transaction_ID")%>' runat="server"></asp:Label>

                                    </table>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ReadOnly="True" DataField="Transaction_ID" HeaderText="Issue ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Issue_Type" HeaderText="Transaction Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Issue_To_Department" HeaderText="Issue To" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Warehouse_Name" HeaderText="Store" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Issue_Date" HeaderText="Issue Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />



                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnpostedinGl" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">
        function SelectedValuesDisabale() {
            $("#Display").hide();

        }
        function chkjvPosting(chkAll) {
            var gvrecipe = document.getElementById('<%=GvConsumptionJVPosting.ClientID %>');
            var inputs = gvrecipe.getElementsByTagName("input");


            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].id.indexOf("_chk") != -1) {
                    var Transaction_ID = $("#<%=txtTransactionid.ClientID%>").val();
                    inputs[i].checked = chkAll.checked;
                    if (chkAll.checked == true) {
                        var GetSelectedValue = inputs[i].parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                        if (Transaction_ID) {

                            $("#<%=txtTransactionid.ClientID%>").val(Transaction_ID + "," + GetSelectedValue);

                        }

                        else {
                            $("#<%=txtTransactionid.ClientID%>").val(GetSelectedValue)


                        }

                        //var row = inputs[i].parentNode.parentNode
                        //var uprice = row.cells[1].children[0];
                    }

                    else {
                        //var GetSelectedValue = inputs[i].parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                        //var RemoveTransaction_ID = Transaction_ID.replace(GetSelectedValue, '');
                        $("#<%=txtTransactionid.ClientID%>").val("")

                    }

                }



            }

        }



        function onclickChkTrunsactionID(s, e) {

            var Transaction_ID = $("#<%=txtTransactionid.ClientID%>").val();


            var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;

            if (s.checked == true) {

                if (Transaction_ID) {

                    $("#<%=txtTransactionid.ClientID%>").val(Transaction_ID + "," + GetSelectedValue);

                }

                else {
                    $("#<%=txtTransactionid.ClientID%>").val(GetSelectedValue)


                }
            }
            else {

                var RemoveTransaction_ID = Transaction_ID.replace(GetSelectedValue, '');
                $("#<%=txtTransactionid.ClientID%>").val(RemoveTransaction_ID)


            }

        }

    </script>
</asp:Content>
