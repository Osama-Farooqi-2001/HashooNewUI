<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupCategory.aspx.vb" Inherits="WebInventory_SetupCategory" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
   
    <asp:UpdatePanel ID="updtSetupCategory" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                  Setup Category </p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td colspan="4">
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Parent Category
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlRootCategoryID" runat="server" AutoPostBack="true" SkinID="Inventory" Width="230px">
                        </asp:DropDownList>
                        <asp:Button ID="btnFilter" runat="server" Text="Filter" Style="position: relative;
                            right: 10px; top: 2px; margin-left:12px;" Visible="false"/>
                    </td>
                    <td class="tdRight">
                    </td>
                    <td>
                        <asp:TextBox ID="txtCategoryID" SkinID="small-textboxNumeric" runat="server" ReadOnly="true"
                            Visible="false"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revCategoryID" runat="server" CssClass="error"
                            ValidationExpression="\d+" ErrorMessage="Only Numeric values allowed." ControlToValidate="txtCategoryID"
                            EnableClientScript="False">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                ID="rfvCategoryID" runat="server" CssClass="error" ErrorMessage="Category ID is required."
                                ControlToValidate="txtCategoryID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                    </td>
                    <td>
                        <asp:TextBox ID="txtCategoryName" runat="server" Visible="false"></asp:TextBox><asp:RequiredFieldValidator
                            ID="rfvCategoryName" runat="server" CssClass="error" ErrorMessage="Category Name is required."
                            ControlToValidate="txtCategoryName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        <%--<asp:TextBox ID="txtCategoryCode" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCategoryCode" FilterType="Numbers" />--%>
                    </td>
                    <td class="tdRight">
                    </td>
                    <td>
                        <asp:TextBox ID="txtCOAID" runat="server" Visible="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:ValidationSummary ID="vsSetupCategory" runat="server" CssClass="error" ShowSummary="false"
                            ShowMessageBox="True"></asp:ValidationSummary>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <asp:GridView ID="gvRows" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                OnRowCommand="gvRows_RowCommand" SkinID="WithOutPaging">
                <Columns>
                    <asp:TemplateField>
                        <FooterTemplate>
                            <asp:Button ID="btn" runat="server" Text="Add" CommandName="Add" />
                        </FooterTemplate>
                    </asp:TemplateField>
                    
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblCategoryID" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Category_ID").ToString()), String.Empty, Eval("Category_ID")) %>' Visible="false" ></asp:Label>
                  </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblCategoryIDFooter" runat="server" visible="false"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>



                <asp:TemplateField HeaderText="Action" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblID" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Action").ToString()), String.Empty, Eval("Action")) %>'></asp:Label>
                  </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblIDFooter" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Category Code">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCategoryCode"  runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Category_Code").ToString()), String.Empty, Eval("Category_Code")) %>' ReadOnly="true"></asp:TextBox>
                      

                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtCategoryCodeFooter"  runat="server" ReadOnly="true"></asp:TextBox>
                      
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Category Name">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCategoryName" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Category_Name").ToString()), String.Empty, Eval("Category_Name")) %>'></asp:TextBox>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtCategoryNameFooter" runat="server"></asp:TextBox>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="COA Inventory Code">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCOAID" runat="server" Text='<%#If(String.IsNullOrEmpty(Eval("COA_ID").ToString()), String.Empty, Eval("COA_ID")) %>'></asp:TextBox>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtCOAIDFooter" runat="server"></asp:TextBox>
                    </FooterTemplate>
                </asp:TemplateField>

                     <asp:TemplateField HeaderText="COA Expense Code">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCOAEXPENSEID" runat="server" Text='<%#If(String.IsNullOrEmpty(Eval("COAEXPENSE_ID").ToString()), String.Empty, Eval("COAEXPENSE_ID")) %>'></asp:TextBox>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtCOAEXPENSEIDFooter" runat="server"></asp:TextBox>
                    </FooterTemplate>
                </asp:TemplateField>
                     
                </Columns>
            </asp:GridView>
            <div class="clear">
            </div>
            <br />
             
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save">
                        </asp:Button>
                        &nbsp;
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset">
                        </asp:Button>
                     </td>
                </tr>
            </table>


                </ContentTemplate>
    </asp:UpdatePanel>

            <table>
                <tr>
                    <td>
                        <asp:Button ID="btnExport" Visible="false" runat="server"  Text="Export"></asp:Button>
                        <asp:Button ID="btnImport" Visible="false"  runat="server"  Text="Import"></asp:Button>
                        <asp:FileUpload ID="fuCategory" runat="server" Visible="false" />
               
                        <asp:HyperLink ID="HyperLink1" Visible="false" NavigateUrl="../InventoryCategoryDocs/ExcelFormat.xlsx"
                            Style="width: 25px; height: auto;" runat="server">Import Excel Template</asp:HyperLink>
                 
                    </td>

                </tr>
            </table>

            <div class="clear">
            </div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>      
    
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories"
                ExpandControlID="pnlCollapsible_signatories" TargetControlID="pnlSignatories"
                ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnlCollapsible_signatories" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                    View
                </p>
            </asp:Panel>
            
          

            <asp:Panel ID="pnlSignatories" runat="server">
                <table>
                <tr>
                      <td class="tdRight">
                        Category:
                    </td>
                    <td>
                        <asp:DropDownList SkinID="WithOutJquery" ID="FirstLevelCategory" runat="server" AutoPostBack="true">
                        </asp:DropDownList>
                       

                    </td>

                  <td>
                      <asp:Button ID="btnView" AccessKey="F" runat="server" Text="View"  OnClick="btnView_Click"></asp:Button>
                  </td>
                </tr>


            </table>

                <asp:GridView ID="GridView1" DataKeyNames="Category_ID" SkinID="WithOutPaging" AutoGenerateColumns="False"
                    EmptyDataText="No Data Found!" runat="server">
                    <Columns>
                       
                        <asp:BoundField DataField="Category_ID" HeaderText="ID" />
                        
                        <asp:BoundField DataField="Category_Code" HeaderText="Category Code" />
                        <asp:TemplateField HeaderText="Category Name">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="spaces" Width='<%#cstr((Eval("Depth")-1)*50)%>' Text=""></asp:Label><div
                                    style="border-left: solid 1px #326597; display: inline;">
                                    &nbsp;</div>
                                <asp:Label ID="lblCategoryName" runat="server" Text='<%# Eval("Category_Name") %>'></asp:Label>
                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="Depth" HeaderText="Level" />--%>
                        <asp:BoundField DataField="COA_ID" HeaderText="COA Inventory Code" />
                        <asp:BoundField DataField="COA_Expense_ID" HeaderText="COA Expense Code" />
                    </Columns>
                </asp:GridView>
            </asp:Panel>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
