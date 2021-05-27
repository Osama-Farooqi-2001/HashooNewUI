<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupStore.aspx.cs" Inherits="Inventory_Setups_Setup_Store" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="server">
    <asp:UpdatePanel ID="updtWarehouse" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Setup Store</p>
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
                    <td>
                        <asp:TextBox ID="txtCategoryValues" runat="server" Visible="false"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                    <tr>
                        <td class="tdRight">ID</td>
                        <td class="tdleft">
                            <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtWarehouseID" SkinID="small-textboxNumeric" ReadOnly="true" runat="server" MaxLength="5"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                <tr>
                    <td class="tdRight">Over Group Category <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">

                            <ContentTemplate>

                                <asp:TextBox ID="txtCategory1" runat="server" CssClass="txtbox" Height="50px"></asp:TextBox>

                                <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignCategory">
                                    <asp:CheckBoxList ID="cblCategoryList" runat="server" DataTextField="Category_Name" DataValueField="Category_ID" AutoPostBack="true" OnTextChanged="cblCategoryList_TextChanged">
                                    </asp:CheckBoxList>

                                </asp:Panel>

                                <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtCategory1"
                                    PopupControlID="PnlCust" Position="Bottom">
                                </asp:PopupControlExtender>

                                <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="txtCategory1" ValidationGroup="Save"
                                    ErrorMessage="Over Group Category is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Property <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProperty" runat="server">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                    ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="false" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Store Name <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtWarehouseName" runat="server" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvWarehouse" runat="server" ControlToValidate="txtWarehouseName" ValidationGroup="Save"
                                    ErrorMessage="Store Name is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Address1 <span class="error">*</span> </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress1" runat="server" MaxLength="35"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress1" ValidationGroup="Save"
                                    ErrorMessage="Address 1 is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Address2</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress2" runat="server" MaxLength="35"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Address3</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress3" runat="server" MaxLength="35"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Phone No.</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPhone" runat="server" MaxLength="30"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtPhone"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Fax No.</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFax" runat="server" MaxLength="30"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="fteFax" runat="server" TargetControlID="txtFax"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupWarehouse" runat="server" CssClass="error" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td></td>
                    <td class="tdRight" style="padding-top: 5px">
                        <label for="chkIsActive">Active</label>
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkbx_IsActive" runat="server" Style="position: relative; top: 2px; left: 4px;" Checked="true" />
                    </td>
                </tr>
            </table>
            <table style="margin-right: 15px; margin-left: 634px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                        <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                    </td>
                </tr>
            </table>
            <table style="margin-left: 15px;">
                <tr>
                    <td class="tdRight">Store Name</td>
                    <td>
                        <asp:TextBox ID="txtFind" runat="server" CssClass="textBoxLeft" MaxLength="50" Width="200px"></asp:TextBox>
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View" OnClick="btnFind_Click"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="ID" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField DataField="Warehouse_Name" HeaderText="Store Name" HtmlEncode="false" />
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" HtmlEncode="false" />
                        <asp:BoundField DataField="Address1" HeaderText="Address1" HtmlEncode="false" />
                        <asp:BoundField DataField="Address2" HeaderText="Address2" HtmlEncode="false" />
                        <asp:BoundField DataField="Address3" HeaderText="Address3" HtmlEncode="false" />
                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No." />
                        <asp:BoundField DataField="Fax_No" HeaderText="Fax No." />
                        <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField DataField="Make_Id" HeaderText="Created By" />
                        <asp:BoundField DataField="Make_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Edit_By" HeaderText="Modified By" />
                        <asp:BoundField DataField="Edit_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="IsActive" HeaderText="Active" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
