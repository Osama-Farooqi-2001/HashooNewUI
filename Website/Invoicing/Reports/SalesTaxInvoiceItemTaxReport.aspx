<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SalesTaxInvoiceItemTaxReport.aspx.vb" Inherits="SalesTaxInvoiceItemTaxReport"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server"> 
    <center>
<asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

    <table class="Table" id="Table2" cellSpacing="1" cellPadding="1" width="80%" align="center" border="0">
        <tr>
            <td colspan="3" class="tdCenter">
                <asp:UpdatePanel id="UpdatePanel0022" runat="server">
                    <contenttemplate>
             			<asp:label id="lblerror" runat="server" CssClass="error" Visible="false"></asp:label>
                    </contenttemplate>
                </asp:UpdatePanel>
                
            </td>
        </tr>
         <tr>
             <td colspan="4"  style="text-align:center" class="tdHeader" >
                 <span style="font-size: 10pt">Sales Tax Report</span>
            </td>         
        </tr>  
        <tr>
            <td class="tdRight">From Date</td>
            <td  class ="tdLeft" style="width: 30%">
                    <asp:TextBox id="txtFromDate" runat="server" Width="130px" CssClass="textBoxLeft"></asp:TextBox> 
                    <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20px" Height="20" />
                    <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtFromDate"  Format ="dd/MM/yyyy" PopupButtonID="imgFromDate" >
                    </ajaxToolkit:CalendarExtender>               
            </td>
            
            <td class="tdRight">To Date</td>
            <td  class ="tdLeft" style="width: 30%">
                    <asp:TextBox id="txtToDate" runat="server" Width="130px" CssClass="textBoxLeft"></asp:TextBox> 
                    <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" widht="20" Height="20" />
                    <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtToDate"  Format ="dd/MM/yyyy" PopupButtonID="imgToDate" >
                    </ajaxToolkit:CalendarExtender>               
            </td>
            
        </tr>
        
        <tr>
        
        <td colspan="2" class="tdRight">
              <asp:UpdatePanel id="UpdatePanel002" runat="server">
                    <contenttemplate>
                        <asp:Button id="btnSearch" runat="server" CssClass="button" Text="View" OnClick="btnSearch_Click"></asp:Button> 
                    </contenttemplate>
                </asp:UpdatePanel>
            </td>
                <td colspan="2" class="tdLeft">
                 <%-- <asp:UpdatePanel id="UpdatePanel442" runat="server">
                    <contenttemplate>--%>
                        <asp:Button id="btnExport" runat="server" CssClass="button" Text="Export" OnClick="btnExport_Click"></asp:Button> 
               <%--     </contenttemplate>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
  </table>
  <br />
  
    <table class="Table2" id="Table1" cellSpacing="1" cellPadding="1" width="100%" align="center" border="0">
        <tr>
                <td  align="center" style="text-align: left"> 
                <div class="bigscrolldata">
                <asp:UpdatePanel id="UpdatePanel17" runat="server">
                    <contenttemplate>
<asp:GridView id="gvList" runat="server" Width="100%" DataKeyNames="Transaction_ID" AutoGenerateColumns="False" EmptyDataText="No Data Found!" ShowFooter="True">
<Columns>

<asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" DataField="Transaction_Date" HeaderText="Date"></asp:BoundField>
<asp:BoundField DataField="Transaction_ID" HeaderText="Sales Tax Inv No."></asp:BoundField>
<asp:BoundField DataField="Customer" HeaderText="Customer"></asp:BoundField> 
<asp:BoundField DataField="Item_Name" HeaderText="Item"></asp:BoundField>
<asp:BoundField DataField="Quantity" HeaderText="Qty"></asp:BoundField>
<asp:BoundField DataField="Measurement_Type"></asp:BoundField>
<asp:BoundField DataField="Sale_Amount" HeaderText="Sale Amount" DataFormatString="{0:N}" HtmlEncode="False" ></asp:BoundField>
<asp:BoundField DataField="Sale_Tax_Rate" HeaderText="Sale Tax Rate" DataFormatString="{0:N}" HtmlEncode="False"  ></asp:BoundField>
<asp:BoundField DataField="Sale_Tax_Amount" HeaderText="Sale Tax Amount" DataFormatString="{0:N}" HtmlEncode="False"></asp:BoundField>
<asp:BoundField DataField="Total_Sale_Amount" HeaderText="Tot Sale Amount" DataFormatString="{0:N}" HtmlEncode="False"></asp:BoundField>
</Columns>

</asp:GridView> 

</contenttemplate>
</asp:UpdatePanel>
  </div>
     
   </td>
  </tr> 
 </table>
</center>

</asp:Content>

