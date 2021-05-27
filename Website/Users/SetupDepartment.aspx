<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupDepartment.aspx.cs" Inherits="Users_BusinessUnit" %>

<asp:Content ID="Content6" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Department       
       
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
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
                    <td class="tdRight">Department Code <span class="error">*</span> </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtDepartmentCode" SkinID="small-textboxNumeric" runat="server" MaxLength="5"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDepartmentCode" runat="server" ControlToValidate="txtDepartmentCode"
                            ErrorMessage="Department Code is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>                        
                        <asp:FilteredTextBoxExtender ID="fteDeptCode" runat="server" TargetControlID="txtDepartmentCode"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>

                    </td>
                    <td class="tdRight" style="width: 122px">Department Name <span class="error">*</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtDepartmentName" runat="server" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDepartmentName" runat="server" ControlToValidate="txtDepartmentName"
                            ErrorMessage="Department Name is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight"> Project &nbsp; </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkIsProject" TextAlign="Right" runat="server"  />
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
            <table id="tblbutton1">
                <tr>
                    <td style="font-family: Arial,Helvetica,sans-serif !important; text-align: left;">Department Name: 
                    </td>
                    <td style="font-family: Arial,Helvetica,sans-serif !important; text-align: left;">
                        <asp:TextBox ID="txtFindDepartmentName" runat="server"></asp:TextBox>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnFind" runat="server" Text="View" CausesValidation="false" OnClick="btnFind_Click" />
                    </td>
                </tr>
            </table>
            <div style="width: 100%">
                <asp:GridView ID="gvDepartment" AutoGenerateColumns="false" runat="server" DataKeyNames="Department_ID" AutoGenerateSelectButton="true" SkinID="WithOutPaging"
                    EmptyDataText="No Data Found" OnRowCommand="gvDepartment_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Department_ID" HeaderText="Department ID"></asp:BoundField>
                        <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
                        <asp:BoundField DataField="DeptCode" HeaderText="Department Code"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Department Name"></asp:BoundField>
                        <asp:BoundField DataField="Business_Unit_ID" HeaderText="Business Unit ID"></asp:BoundField>
                        <asp:BoundField DataField="Business_Unit_Name" HeaderText="Business Unit Name" HtmlEncode="false"></asp:BoundField>
                        <asp:BoundField DataField="Created_By_ID" HeaderText="Created By"></asp:BoundField>
                        <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By"></asp:BoundField>
                        <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                            
                        <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
                         <asp:BoundField DataField="Is_Project" HeaderText="Project"></asp:BoundField>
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
