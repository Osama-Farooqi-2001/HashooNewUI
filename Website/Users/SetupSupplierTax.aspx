<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true"
    CodeFile="SetupSupplierTax.aspx.cs" Inherits="TaskList" %>

<asp:Content ID="mainContent" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Supplier Tax
        </p>
    </div>
      <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="Upd" runat="server">
        <ContentTemplate>
            
            <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Registration Status <span class="error">*</span>
                    </td>
                    <td class="tdLeft" style="width: 340px">
                        <asp:DropDownList ID="ddlRegistrationStatusID" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvRegistrationStatusID" runat="server" ValidationGroup="Master" 
                            ControlToValidate="ddlRegistrationStatusID"></asp:RequiredFieldValidator>  
                    </td>
                    <td  class="tdRight">
                        Sales Tax % <span class="error">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtSalesTaxPercentage" runat="server" MaxLength="25" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbSalesTaxPercentage" runat="server" ValidChars="1234567890."
                            TargetControlID="txtSalesTaxPercentage">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator  ID="rfvSalesTaxPercentage" runat="server" ValidationGroup="Master"
                            ControlToValidate="txtSalesTaxPercentage" Text="Please Enter Sale Tax %!" 
                            Display="Dynamic" ForeColor="Red"  ></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSalesTaxPercentage" runat="server" ControlToValidate="txtSalesTaxPercentage" InitialValue=""
                            ValidationExpression="^([0-9]{1,2}){1}(\.[0-9]{1,2})?$"  ValidationGroup="Master" ErrorMessage="Invalid value appearing!" ></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Vendor Type <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlVendorType" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvVendorType" runat="server" ValidationGroup="Master"
                            ControlToValidate="ddlVendorType"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">
                        Sales Tax WH % <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSalesTaxWHPercentage" runat="server" MaxLength="25"  SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbSalesTaxWHPercentage" runat="server" ValidChars="1234567890."
                            TargetControlID="txtSalesTaxWHPercentage">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="rfvSalesTaxWHPercentage" runat="server" ValidationGroup="Master"
                            ControlToValidate="txtSalesTaxWHPercentage" ErrorMessage="Please Enter Sale Tax WH %!"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSalesTaxWHPercentage" runat="server" ControlToValidate="txtSalesTaxWHPercentage"
                            ValidationExpression="^([0-9]{1,2}){1}(\.[0-9]{1,2})?$" ValidationGroup="Master" ErrorMessage="Invalid value appearing!" ></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Vendor Category <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlVendorCategoryID" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvVendorCategoryID" runat="server" ValidationGroup="Master"
                            ControlToValidate="ddlVendorCategoryID"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">
                        Income Tax WH % <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtIncomeTaxWHPercentage" runat="server"  MaxLength="25" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbIncomeTaxWHPercentage" runat="server"  ValidChars="1234567890."
                            TargetControlID="txtIncomeTaxWHPercentage">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="rfvIncomeTaxWHPercentage" runat="server" ValidationGroup="Master"
                            ControlToValidate="txtIncomeTaxWHPercentage" ErrorMessage="Please Enter Income Tax WH %!"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revIncomeTaxWHPercentage" runat="server" ControlToValidate="txtIncomeTaxWHPercentage"
                            ValidationExpression="^([0-9]{1,2}){1}(\.[0-9]{1,2})?$" ValidationGroup="Master" ErrorMessage="Invalid value appearing!"></asp:RegularExpressionValidator>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Master" OnClick="btnSearch_Click" />
                        &nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Reset" ValidationGroup="Master" OnClick="btnReset_Click" />
                        <%--<asp:Button ID="btnCreateTask" runat="server" Text="Create" CausesValidation="false"
                            PostBackUrl="~/PMS/Transactions/TaskMaster.aspx?OperationMode=Add" />--%>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="gvTask" runat="server" AutoGenerateColumns="false" 
                    EmptyDataText="Data Not Found!" AutoGenerateSelectButton=true 
                    DataKeyNames="Tax_ID" onrowcommand="gvTask_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Tax_ID" HeaderText="Tax" ItemStyle-CssClass="Hide" HeaderStyle-CssClass="Hide"  />
                        <asp:BoundField DataField="Registration_Status_ID" HeaderText="Registration Status ID" ItemStyle-CssClass="Hide" HeaderStyle-CssClass="Hide" />
                        <asp:BoundField DataField="Registration_Status_Name" HeaderText="Registration Status" />
                        <asp:BoundField DataField="Vendor_Category_ID" HeaderText="Vendor Category ID" ItemStyle-CssClass="Hide" HeaderStyle-CssClass="Hide"  />
                        <asp:BoundField DataField="Vendor_Category_Name" HeaderText="Vendor Category" />
                        <asp:BoundField DataField="Vendor_Type_ID" HeaderText="Vendor Type ID" ItemStyle-CssClass="Hide" HeaderStyle-CssClass="Hide"  />
                        <asp:BoundField DataField="Vendor_Type_Name" HeaderText="Vendor Type" />
                        <asp:BoundField DataField="Sales_Tax_Percentage" HeaderText="Sales Tax %" DataFormatString="{0:###,##0.##}"  />
                        <asp:BoundField DataField="Sales_Tax_WH_Percentage" HeaderText="Sales Tax WH %" DataFormatString="{0:###,##0.##}" />
                        <asp:BoundField DataField="Income_Tax_WH_Percentage" HeaderText="Income Tax WH %" DataFormatString="{0:###,##0.##}" />
                        <%--<asp:BoundField DataField="Prepared_By_Name" HeaderText="Prepared By Name" />
                        <asp:BoundField DataField="Prepared_By_Date" HeaderText="Prepared By Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Modified_By_Name" HeaderText="Modified By Name" />
                        <asp:BoundField DataField="Modified_By_Date" HeaderText="Modified By Date" DataFormatString="{0:dd/MM/yyyy}" />--%>
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
    </script>
    <style type="text/css">
        .Hide
        {
            display:none;
            }
    </style>
</asp:Content>
