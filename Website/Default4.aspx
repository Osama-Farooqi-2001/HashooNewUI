<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Default4.aspx.vb" Inherits="Default4" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#dialog").dialog({ autoOpen: false, resizable: false, height: 600, width: 80 + '%', modal: true, open: function (event, ui) { $('.ui-dialog').css('z-index', 10002); $('.ui-widget-overlay').css('z-index', 10001); }, });
            $("#dialog").on("dialogclose", function (event, ui) { $("table select").val(0).trigger('change'); });
            $("a.dialog").click(
            function () {
                $("#dialog").dialog('open');
                return false;
            });
            $("#ctl00_ddllist").change(
            function () {
                getItems();
            });
        });
        function getItems() {

            $("#tbody").empty();
            var id = $("select")[0].value;
            $.ajax({
                url: "default3.aspx/elist",
                data: { catId: id },
                contentType: "Application/json; charset=utf-8",
                responseType: "json",
                method: "POST",
                success: function (response) {
                    $("#tbody").empty();
                    var rows = response.d;
                    var count = response.d.length;
                    var table = document.getElementById("tbody");
                    var row;
                    var cell;
                    for (var i = 0; i < rows.length; i++) {
                        if (i % 4 == 0) {
                            row = table.insertRow();
                        }
                        cell = row.insertCell();  //simply insert the row
                        cell.innerHTML = "<td><ul><li style='text-align:center;border-bottom: solid 1px #0B3772;'><img id='imgload' width='190px'; height='166px' src='../Images/CatalogImgs/" + rows[i].ItemPic_url + "' alt='No Image Found' /></li><li style='margin:4px 6px;font-family: Calibri;font-weight 10000;font-size: 16px;'>" + rows[i].Name + "</li><li style='margin:4px 6px;color: #808080;font-size: 14px;' ><p>" + rows[i].Description + "</p></li><li style='margin:4px 6px;color: #808080;font-family: Calibri;font-size: 14px;'>" + rows[i].Unit_Price + "</li></ul></td><tr><td colspan='4'>&nbsp;</td></tr>";
                        if (document.getElementById("tbody").rows[0].cells.length > 0) {
                            //alert(document.getElementById("tbody").rows[0].cells.length);
                            switch (rows.length) {
                                case 1:
                                    $("#tbody > tr > td").css('padding-left', '39%');
                                    break;
                                case 2:
                                    $("#tbody > tr > td").css('padding-left', '12%');
                                    break;
                                case 3:
                                    $("#tbody > tr > td").css('padding-left', '6%');
                                    break;
                                default:
                                    $("#tbody > tr > td").css('padding-left', '1%');
                            }
                        }
                        //$("#tbody > tr > td").css('padding-left', '1%');
                        //if (document.getElementById("tbody").rows[0].cells.length == count)
                        //{
                        //    alert('Find three columns');
                        //    $("#tbody > tr > td").css('padding-left', '6%');
                        //}
                    }
                },
                error: function (xhr) {
                    //alert(xhr.status);
                    alert('Session timeout...!');
                },
                Failure: function (response) {
                    //alert(response);
                    alert('Contact to your Web Administrator...');
                }
            });
        }

</script>
    <div style="width: auto; position: relative; padding-top: 0px !important; top: 0px; margin-top: -9px !important;">

        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
        <asp:UpdatePanel ID="updtDashboard" runat="server">
            <ContentTemplate>
                <asp:Button ID="btnLoadData" runat="server" Text="Show Action Items" Visible="false"
                    Style="margin-left: 120px; font-size: 14px; position: relative; width: 175px;" />
                <asp:Accordion ID="MyAccordion" Width="100%" runat="Server" FadeTransitions="true"
                    FramesPerSecond="350" CssClass="Accordion" HeaderCssClass="Accordion-Header"
                    HeaderSelectedCssClass="Accordion-Header-Selected" ContentCssClass="Accordion-Content"
                    RequireOpenedPane="true" TransitionDuration="100" SuppressHeaderPostbacks="true">
                    <HeaderTemplate>
                        <asp:Label ID="lblModule" runat="server" Text='<%#Eval("Module")%>' Style="text-transform: capitalize;"></asp:Label>
                        <div class="notification" style="display: none; margin-top: -18px;">
                            <asp:Label ID="lblNotification" Visible="false" runat="server" Text="0"></asp:Label>
                        </div>
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:HiddenField ID="hdnModuleName" runat="server" Value='<%# Eval("Module") %>' />
                        <asp:GridView ID="gvTransactions" AllowPaging="false" Width="100%" GridLines="None"
                            EnableTheming="false" runat="server" AutoGenerateColumns="false" OnRowDataBound="gv_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="Transactions Type">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnkURL" runat="server" NavigateUrl="#" Text='<%# Eval("Transaction_Name") %>'
                                            Target="_parent" Enabled="false" Style="text-decoration: none"> <%--
                                                                --%>
                                        </asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pending Your Action">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnkTrans" runat="server" NavigateUrl="#" Text='<%# Eval("Count") %>'
                                            Target="_parent"> <%--Target="_blank"--%>
                                        </asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%-- <asp:BoundField HeaderText="Pending for Action" DataField="Count" ItemStyle-HorizontalAlign="Center" />--%>
                                <%--<asp:TemplateField HeaderText="Submitted to Approval">
                                                    <ItemTemplate>
                                                <asp:HyperLink ID="hlnkPreparedByTrans" runat="server"  NavigateUrl="#" Text='<%# Eval("Prepared_Count") %>'
                                                            Target="_blank">
                                                 </asp:HyperLink>
                                                            </ItemTemplate>
                                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Pending Next Level Action">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnkNextLevelActionTrans" runat="server" NavigateUrl="#" Text='<%# Eval("Pending_Next_Level_Action") %>'
                                            Target="_parent"> <%--Target="_blank"--%>
                                        </asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Resolved/Completed">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnkCompletedOnPreparedByTrans" runat="server" NavigateUrl="#"
                                            Text='<%# Eval("Status") %>' Target="_parent"> <%--Target="_blank"--%>
                                        </asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField HeaderText="Submitted to Approval" DataField="Prepared_Count" ItemStyle-HorizontalAlign="Center" />--%>
                                <%--      <asp:TemplateField HeaderText="Pending for Action">
                                                    <ItemTemplate>

                                                <asp:HyperLink ID="lnkCount" NavigateUrl='<%# "Procurement/Transaction/PurchaseOrderList.aspx??PreparedById="& DataBinder.Eval(Container.DataItem,"Transaction_ID") %>' Text='<% Eval("Count") %>' runat="server" Target="_blank">
                	                            </asp:HyperLink>

                                                </ItemTemplate>
                                                </asp:TemplateField>
                                --%>
                                <%--<asp:BoundField DataField="Resolved" HeaderText="Resolved"></asp:BoundField>--%>
                            </Columns>
                            <EmptyDataTemplate>
                                No Transactions
                            </EmptyDataTemplate>
                            <HeaderStyle CssClass="Header-Class-Dashboard" />
                            <RowStyle CssClass="Row-Class-Dashboard" />
                            <FooterStyle CssClass="Footer-Class" />
                            <EmptyDataRowStyle CssClass="Empty-Class" />
                            <SelectedRowStyle CssClass="Selected-Row-Class" />
                        </asp:GridView>
                    </ContentTemplate>
                </asp:Accordion>
                <asp:GridView ID="gv" Visible="false" runat="server" Width="100%" AutoGenerateColumns="False"
                    AutoGenerateSelectButton="False" ShowFooter="False" EmptyDataText="No Data Found!"
                    GridLines="None" CellPadding="4" EnableTheming="true">
                    <Columns>
                        <asp:TemplateField HeaderText="Transactions">
                            <ItemTemplate>
                                <asp:HyperLink ID="hlnkURL" runat="server" NavigateUrl="default.aspx" Text='<%# Eval("Transaction_Name") %>'></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Count" HeaderText="Action Items"></asp:BoundField>
                    </Columns>
                </asp:GridView>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
<%--    <br />--%>
    <div style="display: flex;justify-content: space-between;width: 100%;margin: 0 0 0 auto;">
            <div class="section-navigation">
                <ul class="facility-highlights">
                    <li><a id="cview" class="dialog" href="#" runat="server" title="Show Catalog Dialog">
                        <h3>Catalogue</h3>
                    </a></li>
                </ul>
                <a href="Guide/P2PBuyerUserGuide.pdf" target="_blank" style="text-decoration: underline">Buyer User Manual</a>
            </div>
            <div style="width: 30%">
                <div id="availability-checker">
                <h2 style="margin: 0px !important; padding-top: 0px !important;">Procure-To-Pay Helpdesk</h2>
                <p>
                    <strong>To Speak to our Buyer Facilitation Agent Please Dial:</strong><br />
                    
            <br />
                </p>
                <div class="link">
                    <ul>
                        <%--<li><a href="mailto:p2p@ubl.com.pk" title="Send an e-mail to Helpdesk" id="mail">p2p@ubl.com.pk</a></li>--%>
                        <li><a href="mailto:support.tejari@zahdangroup.com" title="Send an e-mail to Helpdesk" id="mail">support.tejari@zahdangroup.com</a></li>
                    </ul>
                </div>
            </div>
            <%--<div id="availability-checker">--%>

                    <%--<p>--%>
                        <%--<strong>To Speak to our Supplier Facilitation Agent Please Dial:</strong>--%>
                        <%--<br />--%>
                        <%--<div style="height: 8px;"></div>--%>
                        <%--+92 51 4573 238-41 for Islamabad<br />
                        +92 42 36311 848 for Lahore
                        <br />
                        +92 21 32271 841–4 for Karachi
                        <br />--%>

                    <%--</p>--%>
                    <%--<div style="height: 8px;"></div>
                    <div class="link">
                        <ul>
                            <li><a href="mailto:support.tejari@zahdangroup.com" title="Send an e-mail to eSourcing Helpdesk" id="mail">support.tejari@zahdangroup.com</a></li>
                        </ul>
                    </div>--%>
                    <%--<br />--%>
                <%--</div>--%>
            </div>
        </div>
    <%-- Dialog Div Open --%>
    <div id="dialog" title="Catalogue">
        <table id="myTable" style="width: 100%; border: 0px;" cellpadding="3" cellspacing="0">
            <thead>
                <tr>
                    <td colspan="4" style="padding-left: 15px; text-align: center;">
                        <b>Choose a Category.. </b>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="4" style="padding-left: 15px; text-align: center;">
                        <select id="ddllist" runat="server" onchange="getItems()"></select>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <br />
                        <hr style="width: 90%; margin: 0 auto; margin-top: 0.5em; border: 1px solid #004b92;" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4">&nbsp;</td>
                </tr>
            </thead>
            <tbody id="tbody"></tbody>
        </table>
    </div>
    <%-- Dialog Div Closed --%>
</asp:Content>

