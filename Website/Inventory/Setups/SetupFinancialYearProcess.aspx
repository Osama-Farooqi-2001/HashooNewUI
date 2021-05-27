<%@ Page Language="vb" AutoEventWireup="false" CodeFile="SetupFinancialYearProcess.aspx.vb" Inherits="WebInventory_SetupFinancialYearProcess" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>Financial Year Balance Transfer</p>
    </div>

    <table class="tbl-content">
    <tr>
    <td>
          <asp:UpdatePanel ID="UpdatePanel1" runat="server">
              <ContentTemplate>
                <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

    </td>
    </tr>
        <tr>
            <td class="tdRight">Start Date</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtStartDate" runat="server" SkinID="small-textbox" MaxLength="10" ReadOnly="true"></asp:TextBox>
                        <%--	<asp:Image ID="imgStartDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
<ajaxToolkit:CalendarExtender ID="ceStartDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtStartDate" Format ="dd/MM/yyyy" PopupButtonID="imgStartDate"></ajaxToolkit:CalendarExtender>

									<asp:regularexpressionvalidator id="revStartDate" runat="server" CssClass="error" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
										EnableClientScript="False" ControlToValidate="txtStartDate"  ErrorMessage="Start date is required as dd/mm/yyyy.">*</asp:regularexpressionvalidator>--%>
                        <asp:RequiredFieldValidator ID="rfvStartDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtStartDate"
                            ErrorMessage="Start Date is required.">*</asp:RequiredFieldValidator>
                        <%--									<asp:CompareValidator id="cvStartDate" runat="server" ErrorMessage="Start Date should be less than End date. "
										ControlToValidate="txtStartDate" ControlToCompare="txtEndDate" Operator="LessThan" Type="Date">*</asp:CompareValidator>--%>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">End Date</td>
            <%--<td class="tdCenter" >
									Balance Date
							    	<asp:UpdatePanel ID="Ajaxpanel7" runat="server"><ContentTemplate>
									<asp:textbox id="txtOpeningBalanceDate" runat="server" CssClass="textBoxLeft" Width="88px" MaxLength="10"></asp:textbox>
<asp:Image ID="imgOpeningBalanceDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
<ajaxToolkit:CalendarExtender ID="ceOpeningBalanceDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtOpeningBalanceDate" Format ="dd/MM/yyyy" PopupButtonID="imgOpeningBalanceDate"></ajaxToolkit:CalendarExtender>

									<asp:regularexpressionvalidator id="revOpeningBalanceDate" runat="server" CssClass="error" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
										EnableClientScript="False" ControlToValidate="txtOpeningBalanceDate"  ErrorMessage="Opening Balance Date is required as dd/mm/yyyy.">*</asp:regularexpressionvalidator>
									<asp:requiredfieldvalidator id="rfvOpeningBalanceDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtOpeningBalanceDate"
										 ErrorMessage="Opening Balance Date is required.">*</asp:requiredfieldvalidator>
                                </ContentTemplate>	</asp:UpdatePanel> 
								</td>--%>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtEndDate" runat="server" MaxLength="10" SkinID="small-textbox" ReadOnly="true"></asp:TextBox>
                        <%--	<asp:Image ID="imgEndDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
<ajaxToolkit:CalendarExtender ID="ceEndDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtEndDate" Format ="dd/MM/yyyy" PopupButtonID="imgEndDate"></ajaxToolkit:CalendarExtender>

									<asp:regularexpressionvalidator id="revEndDate" runat="server" CssClass="error" ErrorMessage="Start date is required as dd/mm/yyyy"
										 ControlToValidate="txtStartDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:regularexpressionvalidator>--%>
                        <asp:RequiredFieldValidator ID="rfvEndDate" runat="server" CssClass="error" ErrorMessage="Start Date is required."
                            ControlToValidate="txtStartDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <%--<td class="tdCenter" >
    						    	<asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
	    							<asp:button id="btnSubmit" accessKey="S" runat="server" Text="Transfer Opening Balance"></asp:button>
		    					</ContentTemplate>	</asp:UpdatePanel> 
								</td>--%>
        </tr>
        <tr>
            <td colspan="4" class="tdCenter">
                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary ID="vsBalance" runat="server" Width="473px" ShowSummary="false" CssClass="error" ShowMessageBox="True"></asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

    <asp:GridView ID="gvFinancialBalance" Width="100%" runat="server" AutoGenerateColumns="false" ShowFooter="true">
        <Columns>
            <asp:BoundField DataField="Title" HeaderText="Title" />
            <asp:BoundField DataField="Start_Date" HeaderText="Start Date" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="End_Date" HeaderText="End Date" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
            <asp:TemplateField HeaderText="">
                <ItemTemplate>
                    <asp:Button ID="btnTransfer" runat="server" Text="Transfer Opening Balance" CommandName="transfer" CommandArgument='<%# Eval("Start_Date").ToString() + "," + Eval("Property_ID").ToString() %>' Width="200" OnClientClick="return confirm('Are you sure to transfer opening balance for corresponding Financial year?');" />
                    <asp:Button ID="btnTransferPrice" runat="server" Text="Transfer Unit Price" CommandName="transferprice" CommandArgument='<%# Eval("Start_Date").ToString() + "," + Eval("Property_ID").ToString() %>' Width="150" OnClientClick="return confirm('Are you sure to transfer price?');" />
                    <asp:LinkButton ID="btnView" runat="server" Text="View" CommandName="view" CommandArgument='<%# Eval("Start_Date").ToString() + "," + Eval("Property_ID").ToString() %>'></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

    </asp:GridView>

    <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" AutoGenerateColumns="True" runat="server">
    </asp:GridView>
    <div align="center">
    <asp:Button ID="btnUpdate" runat="server" Text="Update" Visible="false" OnClientClick="return confirm('are you sure to update unit price for all selected items?');" />
    </div>
    <br />
    <asp:HiddenField ID="hdnBalanceDate" runat="server" />
    <asp:HiddenField ID="hdnProperty_ID" runat="server" />
    <asp:GridView ID="gvAvgPrice" runat="server" AutoGenerateColumns="false">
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
                    <asp:TextBox ID="txtUnitPrice" runat="server" Text='<%# string.format("{0:F2}",Eval("Unit_Price")) %>' SkinID="small-textboxNumeric"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2txtUnitPrice" runat="server" TargetControlID="txtUnitPrice" FilterType="Custom" ValidChars=".0123456789" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>
