<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="UserActivityReport.aspx.vb" Inherits="UserActivityReport"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">

  <asp:UpdatePanel ID="UpdatePanel2" runat="server">
  <ContentTemplate>
    <div class="content-header">
        <p>
            User Activity Report</p>
    </div>
    <div class="tbl-content" style="padding: 0px;">
        <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
            <tbody>
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" ForeColor="red"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
            <td class ="tdRight">User</td>
            <td class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel11" runat="server">
                    <contenttemplate>
                        <asp:DropDownList id="ddlUserID" runat="server" ></asp:DropDownList> 
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            <td class="tdRight">Activity Type</td>
            <td  class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel126" runat="server">
                    <contenttemplate>
                        <asp:DropDownList id="ddlActivityType" runat="server"></asp:DropDownList>
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            <td class="tdRight">Transaction ID</td>
            <td  class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel129" runat="server">
                    <contenttemplate>
                        <asp:TextBox id="txtTransactionID" runat="server"></asp:TextBox> 
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            <td class="tdRight">Transaction</td>
            <td  class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel121" runat="server">
                    <contenttemplate>
                        <asp:DropDownList id="ddlForms" runat="server" ></asp:DropDownList> 
                        <asp:RequiredFieldValidator id="rfvForm" runat="server" CssClass="error" ControlToValidate="ddlForms" ErrorMessage="Form is required!" Display="Dynamic" EnableViewState="False">*</asp:RequiredFieldValidator>
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
        </tr>
        <tr >
            <td class="tdRight">From Date</td>
            <td  class ="tdLeft">
                    <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"> </asp:TextBox>
                   <asp:Image ID="Image3" runat="server"   ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                   <ajaxToolkit:CalendarExtender ID="CalendarExtender4" CssClass="MyCalendar" runat="server" TargetControlID ="txtFromDate"  Format ="dd/MM/yyyy" PopupButtonID="Image3" ></ajaxToolkit:CalendarExtender>
            </td>
            <td class="tdRight">To Date</td>
            <td  class ="tdLeft">
                <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server" TargetControlID ="txtToDate"  Format ="dd/MM/yyyy" PopupButtonID="Image1" >
                </ajaxToolkit:CalendarExtender>               
            </td>
            </tr>
            <tr>
            <td align="center" colspan="20" >
                <asp:UpdatePanel id="UpdatePanel27" runat="server">
                    <contenttemplate>
                        <asp:Button id="btnSearch" runat="server" CssClass="button" Text="View" OnClick="btnSearch_Click"></asp:Button> 
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
        </tr>
  </table>

  <table class="Table2" id="Table1" cellSpacing="1" cellPadding="1" width="100%" align="center" border="0">
        <tr>
            <td align="center"></td>
        </tr>
            <tr>
                <td align="center" colspan="3" > 
                
                <asp:UpdatePanel id="UpdatePanel17" runat="server">
                    <contenttemplate>
    <asp:GridView id="gvList" runat="server" Width="100%" DataKeyNames="Transaction_ID" AutoGenerateColumns="False" EmptyDataText="No Data Found!" ShowFooter="false">
        <Columns>
            <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
            <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
            <asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID"></asp:BoundField>
            <asp:BoundField DataField="Activity_Type" HeaderText="Activity Type"></asp:BoundField>
            <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}" DataField="Activity_Date" HeaderText="Activity Date"></asp:BoundField>
            <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
        </Columns>
</asp:GridView> 

</contenttemplate> 
             </asp:UpdatePanel> 
        </td>
    </tr>
        <tr>
            <td align="center" colspan="3" style="text-align: center"><br />
                <asp:UpdatePanel id="UpdatePanel177" runat="server">
                    <contenttemplate>
        		    <asp:button ID="btnFirst" runat="server" Text="First" cssclass="button" CommandName="First" OnCommand="ChangePage" Visible="False"/>
        		    <asp:button ID="btnPrevious" runat="server" Text="Previous" cssclass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnNext" runat="server" Text="Next" cssclass="button" CommandName="Next" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnLast" runat="server" Text="Last" cssclass="button" CommandName="Last" OnCommand="ChangePage" Visible="False"/>
                 </contenttemplate> 
             </asp:UpdatePanel> 
            </td>
        </tr>
        <tr>
            <td align="center" colspan="3" style="text-align: center">
                <asp:UpdatePanel id="UpdatePanel178" runat="server">
                    <contenttemplate>
                        <asp:label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:label>
                        <asp:label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:label>
                        <asp:label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:label>
                        <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                 </contenttemplate> 
             </asp:UpdatePanel> 
            </td>
        </tr>
    </table>
                </ContentTemplate>
                        </asp:UpdatePanel>
</asp:Content>

