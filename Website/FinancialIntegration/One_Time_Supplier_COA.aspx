<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="One_Time_Supplier_COA.aspx.cs" Inherits="FinancialIntegration_One_Time_Supplier_COA" %>


<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
             One Time Supplier Mapping with COA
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
            <td class="tdRight" style="visibility:hidden">Company:
            </td>

            <td>
               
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

    </table>
           <%-- <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td class="tdRight">COA CODE
            </td>

            <td>
                <asp:TextBox ID="One_Time_COA" runat="server"></asp:TextBox>
            </td>

            
        </tr>

    </table>--%>
             <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <%--  <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" onclick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnReset" runat="server" Text="Reset" onclick="btnReset_Click" />--%>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnView" runat="server" Text="View"  OnClick="btnView_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
   
    <div class="clear">
    </div>
    <br />
    
 
             </ContentTemplate>
        </asp:UpdatePanel>

      <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView
                ID="gvOne_Time_COA"
                runat="server"
                Width="100%"
                AutoGenerateColumns="false"
                OnSelectedIndexChanged="gvOne_Time_COA_SelectedIndexChanged"
                SkinID="WithOutPaging"
                DataKeyNames="OneTimeSupplierId">
                <Columns>

                    <asp:BoundField ReadOnly="True" DataField="SupplierName" HeaderText="Supplier Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />

                    <asp:TemplateField HeaderText="Supplier ID">
                        <ItemTemplate>
                            <asp:TextBox ID="txtSupplier_ID" Enabled="false" style="width: 80%;" Text='<%# Eval("OneTimeSupplierId").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Supplier COA Code">

                        <ItemTemplate>
                            <asp:TextBox ID="txtSupplier_COA_Code" Style="width: 50%;" Text='<%# Eval("Supplier_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Active">

                        <ItemTemplate>
                            <asp:CheckBox ID="chkActive" runat="server" Checked='<%#Eval("Is_Active") == DBNull.Value ? true : Convert.ToBoolean(Eval("Is_Active"))%>'></asp:CheckBox>
                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
       <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                     <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                <asp:Button ID="btnSave" runat="server" Text="Save" Visible="false" ValidationGroup="Save" OnClick="btnSave_Click"  />
                &nbsp;
            </ContentTemplate>
                    </asp:UpdatePanel>
                 
            </td>
        </tr>
    </table>
</asp:Content>
           

   
