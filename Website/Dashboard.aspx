<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" Theme="Main" %>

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
        .AHDashboardRow .AHColumnOne {
        overflow: scroll;
        padding-bottom: 25px;
    }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div id="SupplierHide1" runat="server" class="AHDashboardRow">
        <div style="display: block;">
            <div class="AHSearchWrapper" style="margin: 0 0 auto; width: 30%;">
                <asp:Button
                    ID="BtnSearch"
                    runat="server"
                    SkinID="ah-btn-dashboard"
                    Text="Search"
                    OnClick="BtnSearch_Click" BackColor="#35465C" />
                <asp:TextBox
                    ID="txtSearchGlobally"
                    runat="server"
                    SkinID="ah-textbox-dashboard"
                    placeholder="Search by Item Name / PR ID / PO ID / GP ID"
                    MaxLength="50"></asp:TextBox>
                <asp:AutoCompleteExtender ID="aceSearchByItem" runat="server" ServiceMethod="GetTransactionByItemName"
                    TargetControlID="txtSearchGlobally" CompletionListElementID="Div1" CompletionInterval="0"
                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="AHCompletionListCssClass"
                    CompletionSetCount="30" UseContextKey="false">
                </asp:AutoCompleteExtender>
                <div id="Div1" style="width: 290px !important;">
                </div>
            </div>
        </div>
        <div class="AHColumnOne">

            <div>
                <dl id="AHRightSideMenu">
                    <dd style="background: #35465C">
                        <asp:HyperLink
                            ID="hypCreatePR"
                            runat="server"
                            NavigateUrl="~/procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Add"
                            Text="Create PR">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C">
                        <asp:HyperLink
                            ID="hypApprovePR"
                            runat="server"
                            NavigateUrl="~/procurement/Transaction/AdministrativeMaterialRequestList.aspx"
                            Text="Pending PR">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C">
                        <asp:HyperLink
                            ID="hypCheckPRStatus"
                            runat="server"
                            NavigateUrl="~/procurement/Transaction/AdministrativeMaterialRequestList.aspx?Status=NextLevelAction"
                            Text="Check PR Status">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C" id="ddlCreatePO" runat="server">
                        <asp:HyperLink
                            ID="hypIssuePO"
                            runat="server"
                            NavigateUrl="~/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Add"
                            Text="Create PO">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C" id="ddlPendingPO" runat="server">
                        <asp:HyperLink
                            ID="hypPendingPO"
                            runat="server"
                            NavigateUrl="~/Procurement/Transaction/PurchaseOrderList.aspx"
                            Text="Pending PO">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C" id="ddlPOStatus" runat="server">
                        <asp:HyperLink
                            ID="hypCheckPOStatus"
                            runat="server"
                            NavigateUrl="~/Procurement/Transaction/PurchaseOrderList.aspx?Status=NextLevelAction"
                            Text="Check PO Status">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C">
                        <asp:HyperLink
                            ID="hypArticleRequest"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/ArticleOpeningSetup.aspx"
                            Text="Create Article Request">
                        </asp:HyperLink>
                    </dd>
                    <dd style="background: #35465C">
                        <%--<asp:HyperLink
                            ID="HyperLink1"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/Receipt.aspx"
                            Text="Create Receipt Note">
                        </asp:HyperLink>--%>
                        <asp:HyperLink
                            ID="HyperLink1"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/Receipt.aspx"
                            Text="Create Receipt">
                        </asp:HyperLink>
                        <%--Changes by Owais--%>
                    </dd>
                    <dd style="background: #35465C">
                        <%--<asp:HyperLink
                            ID="hyplnkIssueRequest"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/mrr.aspx"
                            Text="Create Issue Request">
                        </asp:HyperLink>--%>
                        <asp:HyperLink
                            ID="hyplnkIssueRequest"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/mrr.aspx"
                            Text="Create IR">
                        </asp:HyperLink>
                        <%--Changes by Owais--%>
                    </dd>
                    <dd style="background: #35465C">
                        <asp:HyperLink
                            ID="hyplnkIssueNote"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/Issue.aspx"
                            Text="Create Issue Note">
                        </asp:HyperLink>
                    </dd>
                    <dd style="display: none;">
                        <%--<asp:HyperLink
                            ID="hypApproveInvoice"
                            runat="server"
                            NavigateUrl="~/Invoicing/Transaction/SalesTaxInvoicelist.aspx"
                            Text="Pending Payment Invoice">
                        </asp:HyperLink>--%>
                        <asp:HyperLink
                            ID="hypApproveInvoice"
                            runat="server"
                            NavigateUrl="~/Invoicing/Transaction/SalesTaxInvoicelist.aspx"
                            Text="Pending Payment Advice">
                        </asp:HyperLink>
                        <%--Changes by Owais--%>
                    </dd>
                     <dd style="background: #35465C">
                        <asp:HyperLink
                            ID="hyplnkGatePass"
                            runat="server"
                            NavigateUrl="~/Inventory/Transactions/GatePass.aspx"
                            Text="Create Gate Pass">
                        </asp:HyperLink>
                    </dd>
                </dl>
            </div>

        </div>

        <% if (AppUtility.SelectedCompanyID == "1")
           { %>
        <div class="AHColumnTwo" style="background-image: url('./App_Themes/Main/SliderImages/TejariFinal.jpg'); background-repeat: no-repeat; width: 83%; height: 87%; background-size: cover">
        </div>
        <% } %>

        <% if (AppUtility.SelectedCompanyID == "2")
           { %>
        <div class="AHColumnTwo" style="background-image: url('./App_Themes/Main/SliderImages/Tejarifinal2.jpg'); background-repeat: no-repeat; width: 83%; height: 87%; background-size: cover">
        </div>
        <% } %>
    </div>
    <div class="AHDashboardRow" style="height: 329px; margin-top: 0px;">

        <div class="AHDashboardGridViewWrapper">
            <div id="SupplierHide2" runat="server" class="AHDashboardGridAsidebar">
                <asp:Label CssClass="Heading" runat="server" Text="My Dashboard"></asp:Label>
                <div class="separator">
                    <div class="line"></div>
                    <div class="m-siteSprite arrow"></div>
                </div>
                <ul id="something">
                    <li style="background: #35465C">
                        <asp:UpdatePanel ID="UP2" runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnPendingAction" CssClass="btnNew" Text="Inbox" OnClick="btnPendingAction_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>
                    <li class="Active" style="background: #35465C">
                        <asp:UpdatePanel ID="UP1" runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnLastPending" CssClass="btnNew" Text="Pending PR / PO" OnClick="btnLastPending_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>
                    <li style="background: #35465C">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnMyLastPending" CssClass="btnNew" Text="My PR(s)" OnClick="btnMyLastPending_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>
                    <li style="background: #35465C">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnLastApproved" CssClass="btnNew" Text="PR Approval History" OnClick="btnLastApproved_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>

                    <li id="PoApproval" runat="server" style="background: #35465C">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnPOApproved" CssClass="btnNew" Text="PO Approval History" OnClick="btnPOApproved_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>

                    <li style="background: #35465C">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <%--<asp:Button runat="server" ID="btnReceipt" CssClass="btnNew" Text="Pending Receipt Note" OnClick="btnReceipt_Click" />--%>
                                <asp:Button runat="server" ID="btnReceipt" CssClass="btnNew" Text="Pending Receipt" OnClick="btnReceipt_Click" />
                                <%--Changes by Owais--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>

                    <li style="background: #35465C">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <%--<asp:Button runat="server" ID="btnIssue" CssClass="btnNew" Text="Pending Issue Request" OnClick="btnIssue_Click" />--%>
                                <asp:Button runat="server" ID="btnIssue" CssClass="btnNew" Text="Pending IR" OnClick="btnIssue_Click" />
                                <%--Changes by Owais--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>

                    <li style="background: #35465C">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnShowAvailableBudget" CssClass="btnNew" Text="Budget Details" OnClick="btnShowAvailableBudget_Click" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>
                    <li style="display: none">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnEmployeeHierarchy" CssClass="btnNew" Text="My Reporting Hierarchy" OnClick="btnEmployeeHierarchy_Click" Visible="false" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </li>
                </ul>
            </div>

            <div id="SupplierShow1" visible="false" runat="server" class="AHDashboardGridAsidebar">
                <div style="height: 28px"></div>
                <asp:Label CssClass="Heading" runat="server" Text="My Dashboard"></asp:Label>
                <div class="separator">
                    <div class="line"></div>
                    <div class="m-siteSprite arrow"></div>
                </div>

                <ul id="something">
                    <li class="Active">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnMyPendingPOSSupplier" CssClass="btnNew" Text="My Pending PO(s)" />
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
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None" BackColor="Red" OnRowDataBound="gvTransactionsList_RowDataBound">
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
                                                <asp:TemplateField HeaderText="Pending Next Level Action">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlnkNextLevelActionTrans" runat="server" NavigateUrl="#" Text='<%# Convert.ToInt32(Eval("Pending_Next_Level_Action")) ==  0 ? "-" : Eval("Pending_Next_Level_Action") %>'
                                                            Target="_parent">
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Resolved/Completed">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="hlnkCompletedOnPreparedByTrans" runat="server" NavigateUrl="#"
                                                            Text='<%# Eval("Status") %>' Target="_parent">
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
                            <asp:Label CssClass="Heading" runat="server" Text="Pending PR / PO"></asp:Label>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer" style="height: 145px;">
                                <div id="CollapseTargetParent1" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild1" class="AHPortionContent" style="height: 129px; overflow-y: scroll;">
                                        <asp:GridView ID="gvMyBucketPendingTransactionsList" runat="server" Width="100%" EmptyDataText="No pending PR is available in your bucket."
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                                                    <ItemTemplate>
                                                        <a id="amrid" href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&AMRID=" + DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " administrative_material_requisition_id")%>);"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="AMR_Type_Name" ItemStyle-Width="15%" HeaderText="PR Type">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="PreparedBy" ItemStyle-Width="15%" HeaderText="Prepared By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="RequiredForDepartment" ItemStyle-Width="15%" HeaderText="Required For Department">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Comment" ItemStyle-Width="15%" HeaderText="Subject">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Amount" HeaderText="Total Price" DataFormatString="{0:#,##0.##}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Send_Date" HeaderText="Received On" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>

                            <div class="AHFlexContainer" style="height: 155px;">
                                <div id="CollapseTargetParent12" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild12" class="AHPortionContent" style="height: 130px; overflow-y: scroll;">
                                        <asp:GridView ID="MyPendtingPO" runat="server" Width="100%" ShowFooter="False" AutoGenerateColumns="False"
                                            SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&POID=" + DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Purchase_Order_ID")%>
                                );"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="PO_Type" ItemStyle-Width="15%" HeaderText="PO Type">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="PreparedBy" ItemStyle-Width="15%" HeaderText="Prepared By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="RequiredForDepartment" ItemStyle-Width="15%" HeaderText="Required For Department">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Comment" ItemStyle-Width="15%" HeaderText="Subject">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Amount" HeaderText="Total Price" DataFormatString="{0:#,##0.##}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Send_Date" HeaderText="Received On" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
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
                            <span class="Heading">PR Approval History</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent4" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild4" class="AHPortionContent">
                                        <asp:GridView ID="gvMyApprovedandDisapprovedList" runat="server" Width="100%" EmptyDataText="No PR approval history is available."
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID=" + DataBinder.Eval(Container.DataItem,"transaction_id") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " transaction_id")%>
                                );"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Branch_Name" HeaderText="Property">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Request_For_Department" HeaderText="Request For Department">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Amount" HeaderText="Total Price" DataFormatString="{0:#,##0.##}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Status_ID" HeaderText="Approval Status">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Approval_Date" HeaderText="Approval Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div id="Section8" class="AHSection" runat="server" visible="false">
                            <span class="Heading">PO Approval History</span>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent9" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild9" class="AHPortionContent">
                                        <asp:GridView ID="gvPoApprovalDisapprovalHistory" runat="server" Width="100%" EmptyDataText="No PO approval history is available."
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID=" + DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " transaction_id")%>
                                );"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a><%--target="_blank"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Branch_Name" HeaderText="Property">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Amount" HeaderText="Total Price" DataFormatString="{0:#,##0.##}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Status_ID" HeaderText="Approval Status">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Approval_Date" HeaderText="Approval Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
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
                                <div id="CollapseTargetParent3" class="AHFlexItem AHTwoWideColumns" style="overflow-y: scroll">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild3" class="AHPortionContent">
                                        <asp:GridView ID="gvMyGeneratedTransactionsList" runat="server" Width="100%" EmptyDataText="No PR is available."
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID=" + DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " transaction_id")%>
                                );"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="AMR_Type_Name" HeaderText="PR Type">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Employee_Name" HeaderText="Prepared By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="RequiredForDepartment" HeaderText="Required For Department">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Comment" ItemStyle-Width="15%" HeaderText="Subject">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Sent_To" HeaderText="Pending At">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Send_Date" HeaderText="Sent On" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div id="Section9" class="AHSection" runat="server" visible="false">
                            <asp:Label CssClass="Heading" runat="server" Text="Pending Receipt Note"></asp:Label>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent10" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild10" class="AHPortionContent" style="height: 208px; overflow-y: scroll;">
                                        <asp:GridView ID="gv_Receipt" runat="server" Width="100%" EmptyDataText="No pending Receipt Note is available."
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Receipt ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "../Inventory/Transactions/Receipt.aspx?OperationMode=Edit&TransactionID="+ DataBinder.Eval(Container.DataItem,"Transaction_ID") +"&SentTo=" + User.Identity.Name %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Transaction_ID")%>
                                );"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="DocumentTR_ID" HeaderText="Document">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <%--<asp:BoundField DataField="Receipt_Date" HeaderText="Receipt Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>--%>
                                                <asp:BoundField DataField="Make_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField DataField="ActivityType_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div id="Section10" class="AHSection" runat="server" visible="false">
                            <asp:Label CssClass="Heading" runat="server" Text="Pending Issue Request"></asp:Label>
                            <div class="separator">
                                <div class="line"></div>
                            </div>
                            <div class="AHFlexContainer">
                                <div id="CollapseTargetParent11" class="AHFlexItem AHTwoWideColumns">
                                    <div class="AHPortionPanel">
                                    </div>
                                    <div id="CollapseTargetChild11" class="AHPortionContent" style="height: 208px; overflow-y: scroll;">
                                        <asp:GridView ID="gv_Issue" runat="server" Width="100%" EmptyDataText="No pending Issue Request is available."
                                            ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="IR ID">
                                                    <ItemTemplate>
                                                        <a href='<%# "../Inventory/Transactions/mrr.aspx?OperationMode=Edit&SentTo=" + User.Identity.Name + "&IRRID="+ DataBinder.Eval(Container.DataItem,"Issue_Request_ID") %>'
                                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Issue_Request_ID")%>
                                );"
                                                            target="_parent">
                                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="Sent_By" HeaderText="Sent By">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>
                                                <%--<asp:BoundField DataField="ActivityType_Name" HeaderText="Pending Action">--%>
                                                <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>

                                                <%--<asp:BoundField DataField="MRR_Date" HeaderText="MRR Date">
                                                    <ItemStyle Wrap="true" />
                                                </asp:BoundField>--%>
                                                <asp:BoundField DataField="Make_Date" HeaderText="Received On">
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
                                                            <th class="AHHeading" style="padding: 0 49px;">Budget Detail
                                                            </th>
                                                            <th class="AHHeading" style="padding: 0 55px;">Property
                                                            </th>
                                                            <th class="AHHeading" style="padding: 0 18px;">Department
                                                            </th>
                                                            <th class="AHHeading" style="padding: 0 30px;">Available Budget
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
                                                                    ID="lblProperty"
                                                                    runat="server"
                                                                    Visible="false"></asp:Label>
                                                            </td>
                                                            <td class="AHCell">
                                                                <asp:Label
                                                                    ID="lblDepartment"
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
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <dl class="AHDashboardProfileWrapper" style="display: none;">
                <dd class="AHDashboardWrapperChild">
                    <span class="AHHeading AHPullLeft">Employee ID
                    </span>
                    <span class="AHPullRight">
                        <asp:Label
                            ID="lblEmployeeID"
                            runat="server"></asp:Label>
                    </span>
                </dd>
                <dd class="AHDashboardWrapperChild">
                    <span class="AHHeading AHPullLeft">Email
                    </span>
                    <span class="AHPullRight">
                        <asp:Label
                            ID="lblEmail"
                            runat="server"></asp:Label>
                    </span>
                </dd>
                <dd class="AHDashboardWrapperChild">
                    <span class="AHHeading AHPullLeft">Contact No.
                    </span>
                    <span class="AHPullRight">
                        <asp:Label
                            ID="lblContactNo"
                            runat="server"></asp:Label>
                    </span>
                </dd>
                <dd class="AHDashboardWrapperChild">
                    <span class="AHHeading AHPullLeft">Designation
                    </span>
                    <span class="AHPullRight">
                        <asp:Label
                            ID="lblCRC"
                            runat="server"></asp:Label>
                    </span>
                </dd>
                <dd class="AHDashboardWrapperChild">
                    <span class="AHHeading AHPullLeft">Property
                    </span>
                    <span class="AHPullRight">
                        <asp:Label
                            ID="lblBranch"
                            runat="server"></asp:Label>
                    </span>
                </dd>
                <dd class="AHDashboardWrapperChild">
                    <span class="AHHeading AHPullLeft">Supervisor
                    </span>
                    <span class="AHPullRight">
                        <asp:Label
                            ID="lblSupervisor"
                            runat="server"></asp:Label>
                    </span>
                </dd>
            </dl>
        </div>

    </div>
    <script>
        $(document).ready(function () {
            $("#something li").click(function (e) {
                $("#something li").removeClass("Active");
                $(this).addClass("Active");
            });
        });
        //   function abc(e) {
        //       $(e.target.tagName + ' > li').addClass("Active");
        //}
    </script>
</asp:Content>
