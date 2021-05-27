<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ArticleConsumptionReport.aspx.cs" Inherits="Inventory_Reports_ArticleConsumptionReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Consumption Report by Article
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>

                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Property <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Store
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>


                    <td class="tdRight">From Date <span class="error">*  </span>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                ReadOnly="false"></asp:TextBox>
                            <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                            </ajaxToolkit:CalendarExtender>
                            <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate" ErrorMessage="From Date required."></asp:RequiredFieldValidator>
                        </td>

                </tr>
                <tr>
                    <td class="tdRight">Segment
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSegment" Enabled="false" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Major Group Category
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlMajorGroupCategory" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">To Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityToImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityToCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ValidityToImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate" ErrorMessage="To Date required."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Sub Segment
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSubSegment" Enabled="false" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Department
                    </td>
                    <td class="tdLeft">
                        <div>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtDepartment" runat="server" CssClass="txtbox" Height="100px"></asp:TextBox>
                                    <asp:TextBox ID="txtDepartmentsHidden" runat="server" CssClass="txtbox" Visible="false"></asp:TextBox>

                                    <asp:Panel ID="PnlDepartments" runat="server" CssClass="PnlDesignDeparts">
                                        <asp:CheckBoxList ID="cblDepartments" runat="server" DataTextField="Name" DataValueField="Department_ID" AutoPostBack="true" OnTextChanged="cblDepartment_TextChanged" onclick="OnclickDepartment(this)">
                                        </asp:CheckBoxList>

                                    </asp:Panel>

                                    <br />
                                    <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtDepartment"
                                        PopupControlID="PnlDepartments" Position="Bottom">
                                    </asp:PopupControlExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </td>

                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="ChkSegmentDetails" Text="Show Segment Detail" AutoPostBack="true" OnCheckedChanged="ChkSegmentDetails_CheckedChanged" runat="server" /></td>
                </tr>
            </table>

            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <%--  <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"POSentTo") +"&POID="+ DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Store" HeaderText="Store"></asp:BoundField>
                        <asp:BoundField DataField="Department" HeaderText="Department"></asp:BoundField>
                        <asp:BoundField DataField="Meal_Period" HeaderText="Segment"></asp:BoundField>
                        <asp:BoundField DataField="Meal_Type" HeaderText="Sub Segment"></asp:BoundField>
                        <asp:BoundField DataField="Category_Name" HeaderText="Major Group Category"></asp:BoundField>
                        <asp:BoundField DataField="Article_Name" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="UOM" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity"></asp:BoundField>
                        <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price"></asp:BoundField>
                        <asp:BoundField DataField="Total_Price" HeaderText="Total Price"></asp:BoundField>


                        <%--                        <asp:BoundField DataField="Department_Name" HeaderText="Store"></asp:BoundField>
                        <asp:BoundField DataField="Item_Group_Name" HeaderText="Item Group Category"></asp:BoundField>
                        <asp:BoundField DataField="Total_Issuance_Amount" HeaderText="Article ID"></asp:BoundField>--%>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
                <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                    <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last"
                        OnCommand="ChangePage" Visible="False" />
                    <br />
                    <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"> Page </asp:Label>
                    <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"></asp:Label>
                    <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"> of </asp:Label>
                    <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function OnclickDepartment(s, e) {

            var checked_checkboxes = $("[id*=cblDepartments] input:checked");
            var DepartmentName = "";
            checked_checkboxes.each(function () {

                var text = $(this).closest("td").find("label").html();
                DepartmentName += text + ',';

            });
            $("#<%=txtDepartment.ClientID%>").val(DepartmentName)

            return false;

        }

    </script>
</asp:Content>
