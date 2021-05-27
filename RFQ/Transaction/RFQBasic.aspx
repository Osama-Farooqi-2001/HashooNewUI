<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQBasic.aspx.cs" Inherits="RFQ_Transaction_RFQ" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            RFQ (Request For Quotation)
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" style="text-align: right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <br />
     <br />
     <br />
     <br />
     <br />
    <table class="tbl-content" style="top: -68px;">
        <tr>
<%--            <td class="tdRight">RFQ_Code
            </td>
            <td class="tdLeft">
                <asp:TextBox ID="txtRFQCode" runat="server"></asp:TextBox>
            </td>--%>
            <td class="tdRight">RFQ Title <span class="error">*</span>                                       
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upRFQTitle" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtRFQTitle" runat="server"></asp:TextBox>
                       <%-- <asp:RequiredFieldValidator ID="rfvRFQTitle" runat="server"
                            CssClass="error" EnableClientScript="False" ControlToValidate="txtRFQTitle" Display="Dynamic"
                            ErrorMessage="Project is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>--%>

                          <asp:RequiredFieldValidator ID ="rfvRFQTitle" runat="server" CssClass="error" ControlToValidate="txtRFQTitle" SetFocusOnError="true" ErrorMessage="RFQ title is required.">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </td>
            <td class="tdRight">Project <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upProject" runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hdnProjectID" ClientIDMode="Static" runat="server" />
                        <asp:TextBox ID="txtProject" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceProject" TargetControlID="txtProject" ServiceMethod="GetProjectList"
                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="true"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" OnClientItemSelected="IAmSelected"
                            CompletionSetCount="30" runat="server" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                      <%--  <asp:RequiredFieldValidator ID="rfvProject" runat="server"
                            CssClass="error"  ControlToValidate="txtProject"SetFocusOnError="true" Display="Dynamic"
                            ErrorMessage="Project is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>--%>


                        <asp:RequiredFieldValidator ID ="rfvProject" runat="server" CssClass="error" ControlToValidate="txtProject" SetFocusOnError="true" ErrorMessage="Project is required.">*</asp:RequiredFieldValidator>
                        <div id="AutoCompleteMyElement">
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
           
        </tr>
    </table>
    <table style="width:100%;text-align:center;margin-top: -65px;" >
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpButtons" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="button" ></asp:Button>
                    <asp:TextBox ID="txthdnRFQID" runat="server" Style="display: none;"></asp:TextBox>
     
                        
                        
                        
                           




               
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td>
 

            </td>
        </tr>
    </table>
  
<script type="text/javascript">
    function IAmSelected(source, eventArgs) {
        document.getElementById("hdnProjectID").value = eventArgs.get_value().toString();
    }
  
</script>
</asp:Content>


