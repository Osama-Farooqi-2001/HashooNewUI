<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="InspectionList.aspx.vb" Inherits="WebInventory_InspectionList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtInspection" runat="server">
        <ContentTemplate>
           
            <div class="content-header">
                <p>Inspection Report List</p>
            </div>
            <table class="tbl-content" style="position: relative; top: -9px;">
                  <tr>
                <td colspan="4">
                
                <asp:Label ID="lblerror" runat="server" CssClass="error" style="color:Red;"></asp:Label>
          
                </td>
                    </tr>

                <tr>
                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server" >
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Inspection Report ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTransactionID" runat="server" ></asp:TextBox>
                    </td>
                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server"  MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate"
                            Format="dd/MM/yyyy" PopupButtonID="imgFromDate">
                        </asp:CalendarExtender>
                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate"
                            Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                        </asp:CalendarExtender>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">PO ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPONo" runat="server" ></asp:TextBox>
                    </td>
                    <td class="tdRight"><%--Item--%></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItem" Visible="false" runat="server"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                    ServiceMethod="GetItemList" TargetControlID="txtItem"
                                    CompletionListElementID="AutoCompleteMyElement"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div id="AutoCompleteMyElement"></div>
                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                    </td>
                    <td class="tdRight"><%--AMR ID--%>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtMPRNo" runat="server" Visible="false"></asp:TextBox>
                    </td>
                </tr>
            </table>
            <table align="Center"  >
                <tr>
                    <td colspan="4" >
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text="Search"></asp:Button>
                        <asp:Button ID="btnCreate" runat="server" Text="New" /></td>
                </tr>
            </table>
            <asp:ObjectDataSource ID="ODSInspection" runat="server" EnablePaging="True" SelectCountMethod="GetInspectionTransactionDataCount"
                SelectMethod="GetInspectionTransactionData" TypeName=".Inventory.InventoryBOL.TransactionStatusBusinessObject"
                OldValuesParameterFormatString="original_{0}">
                <SelectParameters>
                    <asp:Parameter Name="startRowIndex" Type="Int32" DefaultValue="1" />
                    <asp:Parameter Name="maximumRows" Type="Int32" DefaultValue="20" />
                    <asp:ControlParameter ControlID="ddlStatus" Name="Status" PropertyName="SelectedValue" Type="String" DefaultValue="" />
                    <asp:ControlParameter ControlID="txtTransactionID" Name="Transaction_ID" PropertyName="Text" ConvertEmptyStringToNull="false" Type="String" />
                    <asp:Parameter Name="UserName" Type="String" />
                    <asp:ControlParameter ControlID="txtMPRNo" Name="MPRTransactionID" PropertyName="Text" Type="String" ConvertEmptyStringToNull="false" />
                    <asp:ControlParameter ControlID="txtPONo" Name="POTransactionID" PropertyName="Text" Type="String" ConvertEmptyStringToNull="false" />
                    <asp:ControlParameter ControlID="txtFromDate" Name="FromDate" PropertyName="Text" Type="String" />
                    <asp:ControlParameter ControlID="txtToDate" Name="ToDate" PropertyName="Text" Type="String" />
                    <asp:ControlParameter ControlID="hdnitemCode" Name="Item" PropertyName="Value" Type="String" ConvertEmptyStringToNull="false" />
                    <asp:Parameter Name="Total" Direction="Output" Type="Int32" DefaultValue="" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="gvInspection" runat="server" SkinID="WithOutPaging" AutoGenerateColumns="false"
                    DataSourceID="ODSInspection">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S. No." />
                        <asp:TemplateField HeaderText="Inspection Report ID">
                            <ItemTemplate>
                                <a href="inspectionreport.aspx?OperationMode=Edit&IPTransactionID=<%#Eval("Inspection_Report_ID")%>&SentTo=<%#Eval("Sent_To_UserID")%>" target="_parent"><%#Eval("Transaction_ID")%> </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    
                        <asp:BoundField DataField="Inspection_Date" HeaderText="Inspection Date" DataFormatString="{0:dd/MM/yyyy}" />                       
                        <asp:BoundField DataField="PO_Transaction_ID" HeaderText="PO ID" />
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier" />
                        <asp:BoundField DataField="Reason_For_Rejection" HeaderText="Rejection Reason" Visible="false" ItemStyle-Width="200px" ItemStyle-Wrap="true" />
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Sent_By_Name" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent_To_Name" HeaderText="Sent To" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
