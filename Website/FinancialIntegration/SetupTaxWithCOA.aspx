<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupTaxWithCOA.aspx.cs" Inherits="FinancialIntegration_SetupTaxWithCOA" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Tax Mapping with COA
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <table class="tbl-content">
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Company:
                    </td>


                    <td>
                        <asp:Label ID="txtCompany" runat="server"> </asp:Label>
                        <asp:Label ID="txtCompanyid" Visible="false" runat="server"> </asp:Label>
                    </td>

                    <td class="tdRight">Property <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlproperty" Enabled="false" runat="server">
                                </asp:DropDownList>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                   </tr>
                <tr>
                    <td class="tdRight">Tax Name <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RFVName" runat="server" ControlToValidate="txtName" ErrorMessage="Tax Name is required." Text="Tax Name is required." ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </td>
                         <td class="tdRight">COA Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtCode" runat="server"></asp:TextBox>
                    </td>
                    

                </tr>
                
                <tr>

                  

                    <td class="tdRight">Tax % <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRate" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbRate" runat="server" ValidChars="1234567890." TargetControlID="txtRate"></asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RFVRate" runat="server" ControlToValidate="txtName" ErrorMessage="TaxRate is required." Text="Tax % is required." ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">COA Title
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                    </td>
                   
                </tr>
                       <tr>
                           <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkactive" Checked="true" runat="server" />
                    </td>
                       </tr>

            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                      <td align="center">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                          <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
                        
                        
                        </ContentTemplate>
                        </asp:UpdatePanel>
                   &nbsp;</td>
                        
                    
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>


    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView
                ID="gvTax"
                runat="server"
                Width="100%"
                AutoGenerateColumns="false"
                OnSelectedIndexChanged="gvTax_SelectedIndexChanged"
                SkinID="WithOutPaging"
                DataKeyNames="Tax_Mapping_ID,Branch_ID">
                <Columns>
                    <asp:CommandField SelectText="Select" ShowSelectButton="true" />

                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                    <asp:BoundField DataField="Tax_Name" HeaderText="Tax Name" />
                    <asp:BoundField DataField="Tax_Rate"  HeaderText="Tax %" />
                    <asp:BoundField DataField="Tax_COA_Code" HeaderText="COA Code" />
                    <asp:BoundField DataField="Tax_COA_Title" HeaderText="COA Title" />
                    <asp:BoundField DataField="prepareddate" HeaderText="Prepared Date" />

                    <asp:BoundField DataField="PREPAREDBY" HeaderText="Prepared By" />
                    <asp:BoundField DataField="modifiedBY" HeaderText="Modified By" />
                    <asp:BoundField DataField="Modifieddate" HeaderText="Modified Date" />
                    
                    <asp:BoundField DataField="Is_Active" HeaderText="Active" />


                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
