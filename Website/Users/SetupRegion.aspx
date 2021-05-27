<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupRegion.aspx.cs" Inherits="Users_SetupRegion" %>

<asp:Content ID="Content6" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Region
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table style="align-content: center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <asp:HiddenField ID="hdnRegionID" runat="server" />
                    <td class="tdRight">Region Code<span class="error"> *</span> </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRegionCode" Style="text-transform: uppercase" SkinID="small-textbox" runat="server" MaxLength="2"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRegionCode" runat="server" ControlToValidate="txtRegionCode"
                            ErrorMessage="Sent To is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="ftbRegionCode" TargetControlID="txtRegionCode" ValidChars="abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ" runat="server" ></asp:FilteredTextBoxExtender>
                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtRegionCode" ID="revRegionCode" 
                            ValidationExpression="^[\s\S]{2,2}$" runat="server" ErrorMessage="Please enter 2 alphabets length."></asp:RegularExpressionValidator>
                    </td>
                    <td class="tdRight  " style="width: 100px">Region Name<span class="error"> *</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtRegionName" runat="server" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRegionName" runat="server" ControlToValidate="txtRegionName"
                            ErrorMessage="Sent To is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Active &nbsp; </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkIsActive" TextAlign="Right" runat="server" Checked="true" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton" style="width: 100%">
                <tr>
                    <td style="text-align: center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" CausesValidation="false" OnClick="btnReset_Click" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton1" style="width: 100%">
                <tr>
                    <td class="tdLeft" style="font-size: 11px">Region Name
                                                <asp:TextBox ID="txtFindRegion" runat="server"></asp:TextBox>
                        &nbsp;<asp:Button ID="btnFind" runat="server" Text="Search" CausesValidation="false" OnClick="btnFind_Click" />
                    </td>
                </tr>
            </table>
            <div style="width: 100%">
                <asp:GridView ID="gvRegion" AutoGenerateColumns="false" runat="server" DataKeyNames="Region_ID" AutoGenerateSelectButton="true" SkinID="WithOutPaging" EmptyDataText="No Data Found" OnRowCommand="gvRegion_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Region_ID" HeaderText="Region ID"></asp:BoundField>
                        <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
                        <asp:BoundField DataField="Region_Code" HeaderText="Region Code"></asp:BoundField>
                        <asp:BoundField DataField="Region_Name" HeaderText="Region Name" HtmlEncode="false" ></asp:BoundField>
                        <asp:BoundField DataField="Created_By_ID" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Created_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By"></asp:BoundField>
                        <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
                    </Columns>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" CausesValidation="false" Text="First" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" CausesValidation="false" Text="Previous" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" CausesValidation="false" Text="Next" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" CausesValidation="false" Text="Last" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <br />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
