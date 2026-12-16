<%@ Page Language="vb" AutoEventWireup="false" CodeFile="SetupFinancialYearProcess.aspx.vb" Inherits="WebInventory_SetupFinancialYearProcess" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            opacity: 1 !important;
        }

        .fyp-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .fyp-grid-wrap,
        html body form .hashoo-table-wrapper.fyp-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.fyp-grid,
        html body form table.hashoo-table.fyp-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.fyp-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.fyp-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 8px 6px !important;
            color: #212529 !important;
        }

        html body form table.fyp-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.fyp-grid input[type="text"] {
            width: 100% !important;
            max-width: 140px !important;
            padding: 6px 8px !important;
            border: 1px solid #ced4da !important;
            border-radius: 4px !important;
            box-sizing: border-box !important;
            text-align: left !important;
        }

        html body form table.fyp-grid .hashoo-btn {
            margin: 2px;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Financial Year Balance Transfer</h4>
                <p class="hashoo-page-subtitle">Transfer opening balances and unit prices by financial year</p>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-text-center hashoo-mb-3">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblerror" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtStartDate.ClientID %>">Start Date</label>
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtStartDate" runat="server" SkinID="small-textbox" MaxLength="10"
                                    ReadOnly="true" CssClass="hashoo-form-control readonly" placeholder="dd/MM/yyyy"></asp:TextBox>
                                <%--	<asp:Image ID="imgStartDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
<ajaxToolkit:CalendarExtender ID="ceStartDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtStartDate" Format ="dd/MM/yyyy" PopupButtonID="imgStartDate"></ajaxToolkit:CalendarExtender>

									<asp:regularexpressionvalidator id="revStartDate" runat="server" CssClass="error" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
										EnableClientScript="False" ControlToValidate="txtStartDate"  ErrorMessage="Start date is required as dd/mm/yyyy.">*</asp:regularexpressionvalidator>--%>
                                <asp:RequiredFieldValidator ID="rfvStartDate" runat="server" CssClass="hashoo-validation-error"
                                    EnableClientScript="False" ControlToValidate="txtStartDate"
                                    ErrorMessage="Start Date is required." Display="Dynamic">*</asp:RequiredFieldValidator>
                                <%--									<asp:CompareValidator id="cvStartDate" runat="server" ErrorMessage="Start Date should be less than End date. "
										ControlToValidate="txtStartDate" ControlToCompare="txtEndDate" Operator="LessThan" Type="Date">*</asp:CompareValidator>--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtEndDate.ClientID %>">End Date</label>
                        <%--<td class="tdCenter" >
									Balance Date
							    	<asp:UpdatePanel ID="Ajaxpanel7" runat="server"><ContentTemplate>
									<asp:textbox id="txtOpeningBalanceDate" runat="server" CssClass="textBoxLeft" Width="88px" MaxLength="10"></asp:textbox>
<asp:Image ID="imgOpeningBalanceDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
<ajaxToolkit:CalendarExtender ID="ceOpeningBalanceDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtOpeningBalanceDate" Format ="dd/MM/yyyy" PopupButtonID="imgOpeningBalanceDate"></ajaxToolkit:CalendarExtender>

									<asp:regularexpressionvalidator id="revOpeningBalanceDate" runat="server" CssClass="error" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[3579][26])00))))$"
										EnableClientScript="False" ControlToValidate="txtOpeningBalanceDate"  ErrorMessage="Opening Balance Date is required as dd/mm/yyyy.">*</asp:regularexpressionvalidator>
									<asp:requiredfieldvalidator id="rfvOpeningBalanceDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtOpeningBalanceDate"
										 ErrorMessage="Opening Balance Date is required.">*</asp:requiredfieldvalidator>
                                </ContentTemplate>	</asp:UpdatePanel> 
								</td>--%>
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtEndDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                    ReadOnly="true" CssClass="hashoo-form-control readonly" placeholder="dd/MM/yyyy"></asp:TextBox>
                                <%--	<asp:Image ID="imgEndDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
<ajaxToolkit:CalendarExtender ID="ceEndDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtEndDate" Format ="dd/MM/yyyy" PopupButtonID="imgEndDate"></ajaxToolkit:CalendarExtender>

									<asp:regularexpressionvalidator id="revEndDate" runat="server" CssClass="error" ErrorMessage="Start date is required as dd/mm/yyyy"
										 ControlToValidate="txtStartDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:regularexpressionvalidator>--%>
                                <asp:RequiredFieldValidator ID="rfvEndDate" runat="server" CssClass="hashoo-validation-error"
                                    ErrorMessage="Start Date is required." ControlToValidate="txtStartDate"
                                    EnableClientScript="False" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <%--<td class="tdCenter" >
    						    	<asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
	    							<asp:button id="btnSubmit" accessKey="S" runat="server" Text="Transfer Opening Balance"></asp:button>
		    					</ContentTemplate>	</asp:UpdatePanel> 
								</td>--%>

                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary ID="vsBalance" runat="server" ShowSummary="false"
                            CssClass="hashoo-validation-error" ShowMessageBox="True"></asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-table-wrapper fyp-grid-wrap hashoo-mb-4">
                    <asp:GridView ID="gvFinancialBalance" Width="100%" runat="server" AutoGenerateColumns="false"
                        ShowFooter="true" EnableTheming="false" CssClass="hashoo-table table table-hover fyp-grid"
                        GridLines="None" EmptyDataText="No Data Found!">
                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                        <Columns>
                            <asp:BoundField DataField="Title" HeaderText="Title" />
                            <asp:BoundField DataField="Start_Date" HeaderText="Start Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="End_Date" HeaderText="End Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Button ID="btnTransfer" runat="server" Text="Transfer Opening Balance"
                                        CommandName="transfer"
                                        CommandArgument='<%# Eval("Start_Date").ToString() + "," + Eval("Property_ID").ToString() %>'
                                        CssClass="hashoo-btn hashoo-btn-primary"
                                        OnClientClick="return confirm('Are you sure to transfer opening balance for corresponding Financial year?');" />
                                    <asp:Button ID="btnTransferPrice" runat="server" Text="Transfer Unit Price"
                                        CommandName="transferprice"
                                        CommandArgument='<%# Eval("Start_Date").ToString() + "," + Eval("Property_ID").ToString() %>'
                                        CssClass="hashoo-btn hashoo-btn-secondary"
                                        OnClientClick="return confirm('Are you sure to transfer price?');" />
                                    <asp:LinkButton ID="btnView" runat="server" Text="View" CommandName="view"
                                        CommandArgument='<%# Eval("Start_Date").ToString() + "," + Eval("Property_ID").ToString() %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="hashoo-table-wrapper fyp-grid-wrap hashoo-mb-4">
                    <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" AutoGenerateColumns="True"
                        runat="server" Width="100%" EnableTheming="false"
                        CssClass="hashoo-table table table-hover fyp-grid" GridLines="None">
                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                    </asp:GridView>
                </div>

                <div class="fyp-actions hashoo-mb-4">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" Visible="false"
                        CssClass="hashoo-btn hashoo-btn-primary"
                        OnClientClick="return confirm('are you sure to update unit price for all selected items?');" />
                </div>

                <asp:HiddenField ID="hdnBalanceDate" runat="server" />
                <asp:HiddenField ID="hdnProperty_ID" runat="server" />

                <div class="hashoo-table-wrapper fyp-grid-wrap">
                    <asp:GridView ID="gvAvgPrice" runat="server" AutoGenerateColumns="false" Width="100%"
                        EnableTheming="false" CssClass="hashoo-table table table-hover fyp-grid" GridLines="None"
                        EmptyDataText="No Data Found!">
                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkselect" runat="server" Checked="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SNO" HeaderText="SNO" />
                            <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                            <asp:BoundField DataField="Name" HeaderText="Item Name" />
                            <asp:BoundField DataField="BalanceQuantity" HeaderText="Quantity" />
                            <asp:TemplateField HeaderText="Unit Price">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtUnitPrice" runat="server" Text='<%# string.format("{0:F2}",Eval("Unit_Price")) %>'
                                        SkinID="small-textboxNumeric"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2txtUnitPrice" runat="server"
                                        TargetControlID="txtUnitPrice" FilterType="Custom" ValidChars=".0123456789" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
