<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PendingRFQCS.aspx.cs" Inherits="RFQ_Transaction_PendingRFQCS" EnableEventValidation="false" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .myPanelClass {
            height: 200px !important;
        }
    </style>

    <div class="content-header">
        <p>
            Pending RFQ Comparative Statement
        </p>
    </div>

    <table>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <br />
    <br />
    <br />

    <table class="tbl-content" style="padding: 3px; top: -28px;">
        <tr>
            <td>
                <table align="center">
                    <tr>
                        <td class="tdRight">View </td>
                        <td colspan="2">
                            <asp:UpdatePanel ID="upRFQStatus" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlRFQStatus" runat="server">
                                        <asp:ListItem Text="Pending RFQ" Value="1"></asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight" style="width: 8%;"></td>
                        <td class="tdRight">
                            <asp:Label ID="lbPendingAt" runat="server" Text="Pending At"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpPendingAt" runat="server">
                                <ContentTemplate>



                                    <asp:HiddenField ID="hdnPendingAt" ClientIDMode="Static" runat="server" />
                                    <asp:TextBox ID="txtPendingAt" runat="server"></asp:TextBox>
                                    <asp:AutoCompleteExtender ID="aceProject" TargetControlID="txtPendingAt" ServiceMethod="GetUserList"
                                        CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="true"
                                        MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" OnClientItemSelected="IAmSelected"
                                        CompletionSetCount="30" runat="server" UseContextKey="false">
                                    </asp:AutoCompleteExtender>




                                    <div id="AutoCompleteMyElement">
                                    </div>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>







                </table>



                <table align="center">
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnSearch" runat="server" Text="View" OnClick="btnSearch_Click" />
                                    <%-- <asp:Button ID="btnCreate" runat="server" Text="Create" OnClick="btnCreate_Click" />--%>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                       <td>

                            <asp:ImageButton ID="btnExcel" runat="server" OnClick="btnExcel_Click" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Excel" />

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <br />
    <asp:UpdatePanel ID="upGrid" runat="server">
        <ContentTemplate>
            <div class="gridscroll">
                <asp:GridView ID="gvMyBucketRFQPendingTransactionsList" OnRowCommand="gvMyBucketRFQPendingTransactionsList_RowCommand" runat="server" Width="100%" EmptyDataText="No pending RFQ is available in your bucket."
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                    <Columns>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="RFQ ID">
                            <ItemTemplate>
                                <%--  <a id="RFQID" href='<%# "RFQ/Reports/ComparativeStatement.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&RFQID=" + DataBinder.Eval(Container.DataItem,"RFQ_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " RFQ_ID")%>);"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "RFQ_Code")%>
                                                        </a>--%>

                                <asp:LinkButton ID="RFQID" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "RFQ_Code")%>' CommandArgument='<%# DataBinder.Eval(Container.DataItem, "RFQ_ID")  + ";" +DataBinder.Eval(Container.DataItem, "Sent_Name")%>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:BoundField DataField="RFQ_Title" HeaderText="Title">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>
                        <asp:BoundField DataField="RFQ_Description" ItemStyle-Width="15%" HeaderText="Description">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Project_Title" ItemStyle-Width="15%" HeaderText="Project">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>

                        <asp:BoundField DataField="userid" HeaderText="Created By">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>


                        <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>

                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Send_Date" HeaderText="Received On" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>
                         <asp:BoundField DataField="Sent_Name" HeaderText="Send To" >
                            <ItemStyle Wrap="true" />
                        </asp:BoundField>


                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />

                            <HeaderStyle CssClass="headerstyle2" />
                            <FooterStyle CssClass="footerstyle"></FooterStyle>
                            <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                            <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                        </asp:GridView>
                        <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                            <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                                Visible="False" />
                            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                                OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                                Visible="False" />
                            <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                                Visible="False" />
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


    <script type="text/javascript">


        function IAmSelected(source, eventArgs) {
            document.getElementById("hdnPendingAt").value = eventArgs.get_value().toString();
        }


    </script>

</asp:Content>
