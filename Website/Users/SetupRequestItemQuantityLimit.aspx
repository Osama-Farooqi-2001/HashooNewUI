<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupRequestItemQuantityLimit.aspx.cs" Inherits="Users_SetupRequestItemQuantityLimit" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
      .hiddencol
      {
        display: none;
      }
    </style>
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Setup Quantity Limit for Purchase Request
                </p>
            </div>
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
                    <td class="tdRight">2nd Level Item Category<span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="upItem" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnCategoryID" Value="" runat="server" />
                                <asp:DropDownList ID="ddlItem" runat="server" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvItem" runat="server" ValidationGroup="Save" ControlToValidate="ddlItem" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Max. Quantity Limit<span class="error">*</span></td>
                    <td>
                        <asp:TextBox ID="txtMaxQty" runat="server" TextMode="SingleLine" SkinID="small-textboxNumeric" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtMaxQty" runat="server" ValidationGroup="Save" ControlToValidate="txtMaxQty" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="fteMaxQty" runat="server" TargetControlID="txtMaxQty"
                            FilterType="Numbers"></asp:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Active<span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox TextAlign="Left" ID="chkIsActive" runat="server" Checked="true" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" runat="server"  ValidationGroup="Save"  Text="Save" OnClick="btnSave_Click"  />
                        <asp:Button ID="btnReset" runat="server" CausesValidation="false" Text="Reset" OnClick="btnReset_Click"  />
                    </td>
                </tr>
            </table>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" AutoGenerateSelectButton="true"
                    AutoGenerateColumns="False" EmptyDataText="No Data Found!" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" >
                    <Columns>
                        <asp:BoundField DataField="Category_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" ></asp:BoundField>
                        <asp:BoundField HeaderText="Category Code" DataField="category_code" />
                        <asp:BoundField HeaderText="2nd Level Category Name" DataField="category_name" />
                        <asp:BoundField HeaderText="Max Quantity Limit" DataField="quantity" />
                        <asp:BoundField HeaderText="Active" DataField="is_active" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Created By" DataField="created_by_name" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Created Date" DataField="created_date" NullDisplayText=" " DataFormatString="{0:dd/MM/yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

