<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PRTrackingScreen.aspx.cs" Inherits="PRTrackingScreen" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    PR Issue Tracking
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
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">PR ID <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:HiddenField ID="hdnTrackingID" runat="server" />
                        <asp:TextBox ID="txtPRID" runat="server" CssClass="textbox-large"
                            TabIndex="1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPRID" runat="server" ControlToValidate="txtPRID"
                            ErrorMessage="PR ID is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">SR No. <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSRNo" runat="server" CssClass="textbox-large"
                            TabIndex="2"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSRNo" runat="server" ControlToValidate="txtSRNo"
                            ErrorMessage="SR No. is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Comment</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtComment" runat="server" TabIndex="3" Style="width: 162.2%; height: 32px;" TextMode="MultiLine"></asp:TextBox>
                    </td>

                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td colspan="4" align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="button" TabIndex="5"></asp:Button>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" OnClick="btnReset_Click" Text="Reset"
                            CausesValidation="false" TabIndex="4"></asp:Button>
                        &nbsp;
                        
                    </t>

                </tr>
            </table>
            <br />
            <table width="100%" style="margin-left: 15px;">
                <tr>
                    <td class="tdRight" style="padding: 0px 3px;">PR ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPRIDFirlter" runat="server" TabIndex="6"></asp:TextBox>
                    </td>
                    <td class="tdRight" style="padding: 0px 3px;">SR No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSRNOFilter" runat="server" TabIndex="7"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="padding: 0px 3px">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" TabIndex="8"></asp:TextBox>
                        <asp:ImageButton ID="Image" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                    <td class="tdRight" style="padding: 0px 3px">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" TabIndex="9"></asp:TextBox>
                        <asp:ImageButton ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="tdLeft" align="center" style="padding:0 30px 0 0">
                        <asp:Button ID="btnView" AccessKey="F" runat="server" CssClass="button" OnClick="btnView_Click" Text="View" ValidationGroup="find"
                            TabIndex="10"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="gvList" SkinID="WithOutPaging" runat="server" AutoGenerateSelectButton="true"
                    AutoGenerateColumns="False" OnSelectedIndexChanged="gvList_SelectedIndexChanged" EmptyDataText="No Data Found!">
                    <Columns>
                        <asp:BoundField HeaderText="S. No." DataField="SNO" />
                        <asp:TemplateField HeaderText="PR ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPRID" NavigateUrl='<%# "../Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID="+ Eval("PR_ID") %>' Text='<%#Eval("PR_ID") %>' Target="_parent" runat="server">HyperLink</asp:HyperLink>       
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="SR No." DataField="SR_No" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Comment" DataField="Comment" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Created By" DataField="Created_By_ID" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Created Date" DataField="Created_Date" NullDisplayText=" " DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

