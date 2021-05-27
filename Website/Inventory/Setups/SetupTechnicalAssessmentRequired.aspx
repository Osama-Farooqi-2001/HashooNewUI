<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupTechnicalAssessmentRequired.aspx.cs" Inherits="Inventory_Setups_SetupTechnicalAssessmentRequired" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Technical Assessment Parameters
        </p>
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
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 250px">Item <span class="error">*</span>
            </td>
            <td class="tdLeft" style="width:250px">
                <asp:UpdatePanel ID="upItem" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlItem" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvItem" runat="server" ControlToValidate="ddlItem" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox Text="Active      " TextAlign="Left" ID="chkIsActive" runat="server" Checked ="true" /> 
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvList" runat="server" Width="100%" AutoGenerateColumns="False"
                DataKeyNames="Technical_Assessment_Parameter_ID" OnRowCommand="gvList_RowCommand" 
                OnRowCancelingEdit="gvList_RowCancelingEdit" 
                OnRowDeleting="gvList_RowDeleting" OnRowUpdating="gvList_RowUpdating" OnRowEditing="gvList_RowEditing">
                <Columns>
                    <asp:TemplateField HeaderText="S.No." >
                        <ItemTemplate>
                            <%#Eval("Technical_Assessment_Parameter_ID")%>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Parameters">
                        <FooterTemplate>
                            <asp:TextBox ID="txtParameters" runat="server" Text="" ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvParameters" ValidationGroup="Detail" runat="server"
                                CssClass="error" EnableClientScript="False" ControlToValidate="txtParameters" Display="Dynamic"
                                ErrorMessage="Parameters is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                        </FooterTemplate>

                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditParameters" runat="server" Text='<%# Eval("Parameter")%>' ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEditParameters" runat="server" ValidationGroup="Detail"
                                CssClass="error" EnableClientScript="False" ControlToValidate="txtEditParameters" Display="Dynamic"
                                ErrorMessage="Parameters is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                        </EditItemTemplate>

                        <ItemTemplate>
                            <%#Eval("Parameter")%>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Power Load"  >
                        <FooterTemplate>
                            <asp:TextBox ID="txtPowerLoad" runat="server" Text="" ></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbPowerLoad" runat="server" TargetControlID="txtPowerLoad" ValidChars="123456789.0" ></asp:FilteredTextBoxExtender>
                        </FooterTemplate>

                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditPowerLoad" runat="server" Text='<%# Convert.ToDecimal( Eval("Power_Load")).ToString("###,##0.##")%>' ></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftbEditPowerLoad" runat="server" TargetControlID="txtEditPowerLoad" ValidChars="123456789.0" ></asp:FilteredTextBoxExtender>
                        </EditItemTemplate>

                        <ItemTemplate>
                            <%#  Eval("Power_Load").ToString() != string.Empty ?  Convert.ToDecimal( Eval("Power_Load")).ToString("###,##0.###") : "0" %>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField>
                        <FooterTemplate>
                            <asp:ValidationSummary ID="vsgrid1" CssClass="error" runat="server" ShowMessageBox="True"
                                ValidationGroup="Detail" ShowSummary="true" />

                            <asp:LinkButton ID="btnItemAdd" ValidationGroup="Detail" Text="Add" runat="server"
                                CommandName="Add"></asp:LinkButton>
                        </FooterTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnItemDel" Text="Delete" runat="server" CommandName="Delete"
                                CausesValidation="false"></asp:LinkButton>
                        </ItemTemplate>
                  
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="true"></asp:CommandField>
                </Columns>
            </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
        <table>
            <asp:UpdatePanel runat="server">
                <ContentTemplate>
                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </table>

        <br />
    <table>
        <tr>
            <td>
                Item
            </td>

            <td>
                <asp:UpdatePanel runat="server" ID="upasd">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlFindItem" runat="server"></asp:DropDownList>
                        &nbsp;&nbsp;&nbsp; 
                       <asp:Button ID="btnFind" runat="server" CausesValidation="false" Text="Find" OnClick="btnFind_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <br />
    <table>
        <asp:UpdatePanel runat="server" ID="UpdatePanel2">
            <ContentTemplate>
                <asp:GridView ID="gv" runat="server" AutoGenerateSelectButton="True" EmptyDataText="No Data Found" OnSelectedIndexChanged="gv_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                        <asp:BoundField DataField="Item_Name" HeaderText="Item Name" />
                        <asp:BoundField DataField="Is_Active" HeaderText="Is Active" />
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </table>

</asp:Content>

