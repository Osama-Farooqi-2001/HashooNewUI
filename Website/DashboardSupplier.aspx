<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="DashboardSupplier.aspx.cs" Inherits="DashboardSupplier" Theme="Main" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <link runat="server" rel="stylesheet" href="/App_Themes/Main/CSS/Dashboard.css" type="text/css" />
    <link runat="server" rel="stylesheet" href="/App_Themes/Main/CSS/AHGridView.css" type="text/css" />
    <link runat="server" rel="stylesheet" href="/App_Themes/Main/CSS/mediaqueries.css" type="text/css" />
    <style>
        th, td, dd {
            font-size: 12px;
        }

        #ctl00_BodyContentPlaceHolder_ctl01 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="AHDashboardRow" style="height: 262px; margin-top: -12px;">

        <div class="AHDashboardGridViewWrapper">
            <br />
            <br />
            <div class="AHDashboardGridAsidebar">
                <asp:Label CssClass="Heading" runat="server" Text="My Dashboard"></asp:Label>
                <div class="separator">
                    <div class="line"></div>
                    <div class="m-siteSprite arrow"></div>
                </div>
                <ul id="something">
                    <li class="Active">
                        <asp:UpdatePanel ID="UP1" runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnPendingAction" CssClass="btnNew" Text="Inbox" OnClick="btnPendingAction_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>

                    <li>
                        <asp:UpdatePanel ID="UP2" runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnMyPendingPOSSupplier" CssClass="btnNew" Text="My Pending PO(s)" OnClick="btnMyPendingPOS_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>

                    <li>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnBPO" CssClass="btnNew" Text="My Pending MC(s)" OnClick="btnBPO_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>
                </ul>
            </div>

            <asp:UpdatePanel ID="upgvMyBucketPendingTransactionsList" runat="server" ClientIDMode="Static">
                <ContentTemplate>
                    <div class="AHDashboardGrid">
                        <div id="Section1" class="AHSection" runat="server" visible="true">
                            <span class="Heading">Inbox</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent2" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild2" class="AHPortionContent">
                                        <asp:GridView ID="gvTransactionsList" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None"
                                            OnRowDataBound="gvTransactionsList_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Transaction Type">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlnkURL" runat="server" NavigateUrl="#" Text='<%# Eval("Transaction_Name") %>'
                                                            Target="_blank" Enabled="false" Style="text-decoration: none">
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pending Your Action">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlnkTrans" runat="server" NavigateUrl="#" Text='<%# Convert.ToInt32(Eval("Count")) ==  0 ? "-" : Eval("Count") %>'
                                                            Target="_parent">
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pending Next Level Action" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlnkNextLevelActionTrans" runat="server" NavigateUrl="#" Text='<%# Convert.ToInt32(Eval("Pending_Next_Level_Action")) ==  0 ? "-" : Eval("Pending_Next_Level_Action") %>'
                                                            Target="_parent">
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Resolved/Completed">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlnkCompletedOnPreparedByTrans" runat="server" NavigateUrl="#"
                                                            Text='<%# Eval("Status") %>' Target="_blank">
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Section2" class="AHSection" runat="server" visible="false">
                            <asp:Label CssClass="Heading" runat="server" Text="Pending PR(s)"></asp:Label>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent1" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild1" class="AHPortionContent">
                                        <asp:GridView ID="gvMyBucketPendingTransactionsList" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&AMRID=" + DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " administrative_material_requisition_id")%>
                                );"
                                                            target="_blank">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Amount" HeaderText="Total Value" DataFormatString="{0:###,###}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Send_Date" HeaderText="Received On" DataFormatString="{0:dd/MM/yyyy}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Section3" class="AHSection" runat="server" visible="false">
                            <span class="Heading">Approval History</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent4" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild4" class="AHPortionContent">
                                        <asp:GridView ID="gvMyApprovedandDisapprovedList" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID=" + DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " transaction_id")%>
                                );"
                                                            target="_blank">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Item_Name" HeaderText="Item">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Amount" HeaderText="Total Value" DataFormatString="{0:###,###}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Status_ID" HeaderText="Approval Status">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Approval_Date" HeaderText="Approval Date" DataFormatString="{0:dd/MM/yyyy}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Section4" class="AHSection" runat="server" visible="false">
                            <span class="Heading">My PR(s)</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent3" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild3" class="AHPortionContent">
                                        <asp:GridView ID="gvMyGeneratedTransactionsList" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID=" + DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " transaction_id")%>
                                );"
                                                            target="_blank">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="Item_Name" HeaderText="Item">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Order_For_ID" HeaderText="Order For">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Sent_To" HeaderText="Pending At">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Send_Date" HeaderText="Sent On" DataFormatString="{0:dd/MM/yyyy}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Section5" class="AHSection" runat="server" visible="false">
                            <span class="Heading">Budget Details</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent5" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild5" class="AHPortionContent" style="height: 100%;">
                                        <div class="AHChildColumnFull" style="margin-bottom: 56px;">
                                            <div class="AHChildColumn2">
                                                <div class="AHBudgetAvailableGrid">
                                                    <table>
                                                        <tr style="background-color: #007dc5; color: #fff;">
                                                            <th class="AHHeading" style="padding: 0 9px;">Budget Detail
                                                            </th>
                                                            <th class="AHHeading" style="padding: 0 9px;">Budget CRC
                                                            </th>
                                                            <th class="AHHeading" style="padding: 0 9px;">Available Budget
                                                            </th>
                                                        </tr>
                                                        <tr>
                                                            <td class="AHCell">
                                                                <asp:DropDownList
                                                                    ID="ddlGetBudgetHead"
                                                                    runat="server"
                                                                    AutoPostBack="True"
                                                                    OnSelectedIndexChanged="ddlGetBudgetHead_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td class="AHCell">
                                                                <asp:Label
                                                                    ID="lblBudgetCRC"
                                                                    runat="server"
                                                                    Visible="false"></asp:Label>
                                                            </td>
                                                            <td class="AHCell">
                                                                <asp:Label
                                                                    ID="lblBudgetAmount"
                                                                    runat="server"
                                                                    Visible="false"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="Section6" class="AHSection" runat="server" visible="false">
                            <span class="Heading">My Reporting Hierarchy</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent6" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild6" class="AHPortionContent" style="height: 208px; overflow-y: auto;">
                                        <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:BoundField DataField="user_ID" HeaderText="User ID" NullDisplayText=" "></asp:BoundField>
                                                <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" NullDisplayText=" "></asp:BoundField>
                                                <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" NullDisplayText=" "></asp:BoundField>

                                                <asp:BoundField DataField="Designation" HeaderText="Functional Title" NullDisplayText=" "></asp:BoundField>
                                                <asp:BoundField DataField="Group_Level" HeaderText="Financial Level" NullDisplayText=" "></asp:BoundField>
                                                <asp:BoundField DataField="Email" HeaderText="Email" NullDisplayText=" "></asp:BoundField>

                                                <asp:BoundField DataField="Supervisor_Name" HeaderText="Supervisor Name" NullDisplayText=" "></asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div id="Section7" class="AHSection" runat="server" visible="false">
                            <asp:Label CssClass="Heading" runat="server" Text="Pending PO(s)"></asp:Label>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent7" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild7" class="AHPortionContent" style="height: 208px; overflow-y: scroll;">
                                        <asp:GridView ID="MyPendtingPO" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&POID=" + DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Purchase_Order_ID")%>
                                );"
                                                            target="_blank">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="Branch_Name" HeaderText="Corporate Office / Property">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By (Purchase Department)">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Mobile_No" HeaderText="Mobile No.">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Email" HeaderText="E-mail">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Amount" HeaderText="Total Price" DataFormatString="{0:###,###}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Send_Date" HeaderText="Received On" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="IsSupplierApproved" HeaderText="Acceptance">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div id="SectionBPO" class="AHSection" runat="server" visible="false">
                            <asp:Label CssClass="Heading" runat="server" Text="Pending BPO(s)"></asp:Label>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParentBPO" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChildBPO" class="AHPortionContent" style="height: 208px; overflow-y: scroll;">
                                        <asp:GridView ID="MyPendingBPO" runat="server" Width="100%" EmptyDataText="No data found!"
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="MC ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/CreateMasterCatalogue.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&BPOID=" + DataBinder.Eval(Container.DataItem,"BPO_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " BPO_ID")%>
                                );"
                                                            target="_blank">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="Branch_Name" HeaderText="Corporate Office / Property">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Send_Date" HeaderText="Received On" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="IsSupplierApproved" HeaderText="Acceptance">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>

    </div>
    <script>
        $(document).ready(function () {
            $("#something li").click(function (e) {
                $("#something li").removeClass("Active");
                $(this).addClass("Active");
            });
        });

    </script>
</asp:Content>
