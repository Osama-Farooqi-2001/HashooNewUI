<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="UserActivityReport.aspx.vb" Inherits="UserActivityReport"   %>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">

 <center> 
      <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

    <table class="Table" id="Table2" cellSpacing="1" cellPadding="1" width="100%" align="center" border="0">
        <tr>
            <td colspan="10" class="tdCenter">
                <asp:UpdatePanel id="UpdatePanel1" runat="server">
                    <contenttemplate>
            			<asp:label id="lblerror" runat="server" CssClass="error" Visible="false"></asp:label>
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
        </tr>
         <tr>
             <td colspan="10"  style="text-align:center" class="tdHeader" >
                    User Activity Report
            </td>         
        </tr>  
        <tr>
            <td class ="tdRight">
                User ID</td>
            <td class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel11" runat="server">
                    <contenttemplate>
<asp:DropDownList id="ddlUserID" runat="server" cssClass="select"></asp:DropDownList> 
</contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            <td class="tdRight">
                Activity Type</td>
            <td  class ="tdLeft">
                &nbsp;<asp:UpdatePanel id="UpdatePanel126" runat="server">
                    <contenttemplate>
                        <asp:DropDownList id="ddlActivityType" runat="server" cssClass="select"></asp:DropDownList>
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            <td class="tdRight">
                Transaction ID</td>
            <td  class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel129" runat="server">
                    <contenttemplate>
                        <asp:TextBox id="txtTransactionID" runat="server" Width="100px" CssClass="textBoxLeft"></asp:TextBox> 
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            <td class="tdRight">
                Forms
            </td>
            <td  class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel121" runat="server">
                    <contenttemplate>
                        <asp:DropDownList id="ddlForms" runat="server" cssClass="select"></asp:DropDownList> 
                        <asp:RequiredFieldValidator id="rfvForm" runat="server" CssClass="error" ControlToValidate="ddlForms" ErrorMessage="Form is required!" Display="Dynamic" EnableViewState="False">*</asp:RequiredFieldValidator>
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            
        </tr>
        
        <tr >
            <td class="tdRight">
                FromDate</td>
            <td  class ="tdLeft">
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="textBoxLeft" Width="80px"> </asp:TextBox>
                   <asp:Image ID="Image3" runat="server"   ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                   <ajaxToolkit:CalendarExtender ID="CalendarExtender4" CssClass="MyCalendar" runat="server" TargetControlID ="txtFromDate"  Format ="dd/MM/yyyy" PopupButtonID="Image3" ></ajaxToolkit:CalendarExtender>
            </td>
            <td class="tdRight">
                ToDate</td>
            <td  class ="tdLeft">
                <asp:TextBox ID="txtToDate" runat="server" CssClass="textBoxLeft" Width="80px"></asp:TextBox>
                <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server" TargetControlID ="txtToDate"  Format ="dd/MM/yyyy" PopupButtonID="Image1" >
                </ajaxToolkit:CalendarExtender>               
            </td>
            
            <td  class ="tdLeft">
                <asp:UpdatePanel id="UpdatePanel27" runat="server">
                    <contenttemplate>
<asp:Button id="btnSearch" runat="server" CssClass="button" Text="Search" OnClick="btnSearch_Click"></asp:Button> 
</contenttemplate> 
                </asp:UpdatePanel> 
            </td>
            
        </tr>
        
  </table>
  <br />
  <table class="Table2" id="Table1" cellSpacing="1" cellPadding="1" width="100%" align="center" border="0">
        <tr>
            <td align="center"></td>
        </tr>
            <tr>
                <td align="center" colspan="3" style="text-align: center"> 
                <asp:UpdatePanel id="UpdatePanel17" runat="server">
                    <contenttemplate>
<asp:GridView id="gvList" runat="server" Width="100%" Font-Size="10px" Font-Names="Verdana" DataKeyNames="Transaction_ID" GridLines="None" ForeColor="#333333" CellPadding="4" AutoGenerateColumns="False" EmptyDataText="No Data Found!" ShowFooter="false">
    <FooterStyle BackColor="LightGray" ForeColor="Black" Font-Bold="True"></FooterStyle>
        <Columns>
            <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
            <asp:BoundField DataField="User_ID" HeaderText="UserID."></asp:BoundField>
            <asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID."></asp:BoundField>
            <asp:BoundField DataField="Activity_Type" HeaderText="Activity Type."></asp:BoundField>
            <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" DataField="Activity_Date" HeaderText="Activity Date"></asp:BoundField>
            <asp:BoundField DataField="Sent_To" HeaderText="Sent To."></asp:BoundField>
            <asp:BoundField DataField="Sent_Comments" HeaderText="Sent Comments."></asp:BoundField>
            
        </Columns>
<RowStyle BackColor="#F7F6F3" ForeColor="#333333" HorizontalAlign="Left"></RowStyle>
<EditRowStyle BackColor="#999999"></EditRowStyle>
<SelectedRowStyle BackColor="#E2DED6" ForeColor="#333333" Font-Bold="True"></SelectedRowStyle>
<PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
<HeaderStyle BackColor="LightSteelBlue" ForeColor="White" HorizontalAlign="Left" Font-Size="X-Small" Font-Bold="True"></HeaderStyle>
<AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
</asp:GridView> 

</contenttemplate> 
             </asp:UpdatePanel> 
        </td>
    </tr>
        <tr>
            <td align="center" colspan="3" style="text-align: center">
                <asp:UpdatePanel id="UpdatePanel177" runat="server">
                    <contenttemplate>
        		    <asp:button ID="btnFirst" runat="server" Text="First" cssclass="button" CommandName="First"  Visible="False"/>
        		    <asp:button ID="btnPrevious" runat="server" Text="Previous" cssclass="button" CommandName="Previous"  Visible="False"/>
				    <asp:button ID="btnNext" runat="server" Text="Next" cssclass="button" CommandName="Next"  Visible="False"/>
				    <asp:button ID="btnLast" runat="server" Text="Last" cssclass="button" CommandName="Last"  Visible="False"/>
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
   

</center>

</asp:Content>

