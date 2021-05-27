<%@ Page Language="vb" AutoEventWireup="false" CodeFile="SetupForm.aspx.vb" Inherits="WebInventory_SetupForm" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMasterForm" runat="server">
        <ContentTemplate>
          
            <div class="content-header">
                <p>Form Setup</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td class="tdHeader" colspan="4"></td>
                </tr>
                    <tr>
            <td colspan="4">  <asp:Label ID="lblError" runat="server"  CssClass="error"></asp:Label>
            </td>
           </tr>
                <tr>  
                <td class="tdRight">Form Name</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFormName" runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="rfvFormName" runat="server" CssClass="error" ControlToValidate="txtFormName"
                                     ErrorMessage="Form Name is required!" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Type</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                             <asp:DropDownList  ID="ddlType" runat="server"></asp:DropDownList>
                                
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                  
                </tr>
                <tr>
                    <td class="tdRight">Description</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtDescription" runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="rfvDescription" runat="server" CssClass="error" ControlToValidate="txtDescription"
                                     ErrorMessage="Description is required!" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Active</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                             <asp:CheckBox ID="ckbIsActive" runat="server" />

                               <asp:TextBox ID="txtFormID" Visible="false" runat="server" SkinID="small-textboxNumeric"  ReadOnly="true"></asp:TextBox><asp:RegularExpressionValidator ID="revFormID" runat="server" CssClass="error" ControlToValidate="txtFormID" 
                                    ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ID="rfvFormID" runat="server" CssClass="error" ControlToValidate="txtFormID" 
                                        ErrorMessage="Form ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                               
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupForm" runat="server" CssClass="error" ShowMessageBox="True" ShowSummary="false" Width="416px"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table style="float: Left; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <asp:DataGrid ID="dgFormNature" runat="server" DataKeyField="Nature_ID"
                ShowFooter="True">
                <Columns>
                    <asp:EditCommandColumn UpdateText="Update" CancelText="Cancel" EditText="Edit">
                        <ItemStyle Width="30px"></ItemStyle>
                    </asp:EditCommandColumn>
                    <asp:TemplateColumn>
                        <ItemTemplate>
                            <asp:ImageButton ID="btnDel" runat="server" CommandName="Delete" ImageUrl="~/App_Themes/Main/img/delete.png" ToolTip="Delete" />
                            <%--<asp:LinkButton ID="btnDel" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>--%>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:LinkButton ID="btnAdd" Text="Add" runat="server" CommandName="Insert"></asp:LinkButton>
                        </FooterTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Nature">
                        <ItemTemplate>
                            <%#  Container.DataItem("Nature") %>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:DropDownList  runat="server" ID="Add_Nature" DataValueField="Nature_ID" DataTextField="Nature" DataSource='<%#fillddlNatureID()%>' />
                        </FooterTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList runat="server" ID="Edit_Nature" DataValueField="Nature_ID" DataTextField="Nature" DataSource='<%#fillddlNatureID()%>' SelectedValue='<%# Container.DataItem("Nature_ID")%>' />
                        </EditItemTemplate>
                    </asp:TemplateColumn>
                </Columns>
            </asp:DataGrid>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="Form_ID" AutoGenerateColumns="false"  EmptyDataText="No Data Found!" runat="server">
                    <Columns>
                     <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="ID" DataField="Form_ID" />
                        <asp:BoundField HeaderText="Form Name" DataField="Name" />
                        <asp:BoundField HeaderText="Description" DataField="Description" />
                        <asp:BoundField HeaderText="Form Type ID" DataField="Form_Type_ID" />
                        <asp:BoundField HeaderText="Form Type" DataField="Type" />
                        <asp:BoundField HeaderText="Is Active" DataField="Is_Active" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
