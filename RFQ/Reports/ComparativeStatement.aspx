<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ComparativeStatement.aspx.cs" Inherits="RFQ_Reports_ComparativeStatement" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .AHLogoCaption {
            position: relative;
            bottom: 9px;
        }

        #nd-header {
            /*display: flex;
        justify-content: space-between;*/
            height: 42px;
            background: #007dc5;
            margin: 6px 0;
            color: white;
            width: 150%;
        }

        #nd_header_logo {
            display: inline-block;
            width: 200px;
            color: white;
        }
    </style>
    <link href="~/App_Themes/Main/CSS/new-gui.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="ComparativeStatement.css" />
</head>
<body>


    <form id="form1" runat="server">
        <div class="AHLoaderWrapper">
            <div class="AHLoader"></div>
        </div>
          <asp:UpdateProgress ID="updateProgress" runat="server">
            <ProgressTemplate>
                <div class="AHLoaderWrapperLight">
                    <div class="AHLoader"></div>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:ToolkitScriptManager AsyncPostBackTimeout="360000" runat="Server" ID="tsmMain">

       



            <Scripts>

                <asp:ScriptReference Path="~/Scripts/jquery-1.7.1.min.js" />
                <asp:ScriptReference Path="~/Scripts/BlockUI/jquery.blockUI.js" />
                <asp:ScriptReference Path="~/Scripts/modernizr.custom.29473.js" />
                <asp:ScriptReference Path="~/Scripts/DropDown/jquery-DropDown.js" />
                <asp:ScriptReference Path="~/Scripts/typewatch.js" />
                <asp:ScriptReference Path="~/Scripts/newJsAssets/bootstrap.min.js" />
                <asp:ScriptReference Path="~/Fancybox/jquery-ui.js" />
            </Scripts>


        </asp:ToolkitScriptManager>


        <div id="nd-header">
            <asp:HyperLink
                ID="nd_header_logo"
                runat="server">
                <asp:Image
                    ID="Image1"
                    CssClass="AHlogoImg"
                    runat="server"
                    ImageUrl="~/Images/newImageAssets/layout_01.jpg" />
                <span class="AHLogoCaption">Procure-To-Pay</span>
            </asp:HyperLink>
            <div style="width: calc(100% - 200px);">
                <span></span>
            </div>
        </div>
        <asp:HiddenField ID="hdnRFQID" runat="server" />
        <asp:HiddenField ID="Hdnpropertyid" runat="server" />
        <asp:RadioButton ID="IsthislastApproval" runat="server" Visible="False"></asp:RadioButton>
        <asp:Label ID="lblProperty" runat="server" Visible="False"> </asp:Label>
        <asp:TextBox ID="Prepare_By_Employee_ID" runat="server" Visible="False"></asp:TextBox>


        <br />
        <br />
        <br />
        <br />
        <asp:UpdatePanel ID="upError" runat="server">
            <ContentTemplate>
                <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>

            </ContentTemplate>
        </asp:UpdatePanel>

        <div id="buttoncls">
            <u>
                <asp:LinkButton ID="likBackButton" Style="color: #007dc5;" Text="Back" OnClientClick="JavaScript:window.history.back(1);return false;" runat="server" />
            </u>
            <asp:Label ID="Label1" Style="margin-left: 1%; font-size: medium;" runat="server" Text="|"></asp:Label>
            <u>
                <asp:LinkButton ID="linkview" Style="color: #007dc5; margin: 1%;" Text="View RFQ" OnClick="linkview_Click" runat="server" />
            </u>
            <asp:Label ID="Label2" Style="margin-left: 1%; font-size: medium;" runat="server" Text="|"></asp:Label>
            <u>
                <asp:LinkButton ID="linksignout" Style="color: #007dc5; margin: 1%;" Text="Sign out" OnClick="linksignout_Click" runat="server" />
            </u>
        </div>



        <div id="headerdata">
            <asp:UpdatePanel runat="server">
                <ContentTemplate>
                    <table>
                        <tr>
                            <td class="tdRight" style="padding-top: 1%">Property:
                                      <%--  <asp:Label ID="Label6" runat="server" Text="Property:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>
                            </td>
                            <%-- <td  >
                 
                  
                 </td>--%>
                            <td class="tdLeft" style="padding-top: 1%">
                                <asp:Label ID="lbproperty" runat="server" Text="PC KARACHI" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                            </td>
                            <td class="tdRight" style="padding-top: 1%;">Project:
                                  <%--      <asp:Label ID="Label7" runat="server" Text="Project:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>


                            </td>
                            <td class="tdLeft" style="padding-top: 1%;">
                                <asp:Label ID="lbproject" runat="server" Text="" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight" style="padding-top: 3%;">RFQ ID:
                                       <%-- <asp:Label ID="Label3" runat="server" Text="RFQ ID:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                            </td>
                            <td class="tdLeft" style="padding-top: 3%;">
                                <asp:Label ID="lbrfqid" runat="server" Text="HHL0000000555115" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>

                            </td>


                            <td class="tdRight" style="padding-top: 3%;">Closing Date:
                                      <%--  <asp:Label ID="Label9" runat="server" Text="Status:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                            </td>
                            <td class="tdLeft" style="padding-top: 3%;">
                                <asp:Label ID="lblclosingdate" runat="server" Text="Running" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>


                            </td>



                        </tr>

                        <tr>
                            <td class="tdRight" style="padding-top: 3%;">RFQ Title:
                                  <%--      <asp:Label ID="Label4" runat="server" Text="RFQ Title:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>


                            </td>
                            <td class="tdLeft" style="padding-top: 3%;">
                                <asp:Label ID="lbrfqtitle" runat="server" Text="Chair" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                            </td>





                            </td>
                        </tr>

                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>



        </div>


        <div id="ah_main_content" runat="server">
            <div class="ah-content-items" runat="server">
            </div>
        </div>

        <br />
        <br />

        <div id="dvCpeSignatories" runat="server">

            <table class="tbl-contents-cms">
                <tr>
                    <td colspan="4">&nbsp;</td>
                    <td>
                        <asp:TextBox ID="txthdnApprovalSequence" runat="server" Style="display: none;"></asp:TextBox>
                        <asp:TextBox ID="txtApprovals" runat="server" Style="display: none;"></asp:TextBox>
                        <asp:TextBox ID="txthdnPRID" runat="server" Style="display: none;"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight" style="width: 240px">Prepared By
                    </td>
                    <td class="tdLeft" style="width: 20px">
                        <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPreparedBy" runat="server" SkinID="WithOutJquery" EnableTheming="false"
                                    CssClass="DropDown" Style="width: 200px !important">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" EnableViewState="False"
                                    CssClass="error" Display="Dynamic" ErrorMessage="Prepared By is required!" ControlToValidate="ddlPreparedBy">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPreparedDate" runat="server"></asp:TextBox>&nbsp;
                                                        <asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error"
                                                            ErrorMessage="Prepared date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtPreparedDate"
                                                            EnableViewState="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td colspan="15">
                        <div id="dvOtherSignatories" runat="server">
                            <tr style="display: none;">
                                <td class="tdRight">Modified By
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlModifiedBy" SkinID="WithOutJquery" runat="server" EnableTheming="false"
                                                CssClass="DropDown" Style="width: 200px !important">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtModifiedDate" runat="server"></asp:TextBox>
                                            <asp:TextBox ID="txtSendTo" runat="server" Style="padding: 5px;" AutoPostBack="true" Visible="false" Height="16px"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td class="tdRight">Status Changed By
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlStatusChangedBy" runat="server" EnableTheming="false" CssClass="DropDown"
                                                Style="width: 200px !important">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtStatusChangedDate" runat="server"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">
                                    <asp:Label ID="lblApprovedBy1" runat="server" Text="Approval 1 HOD" Visible="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlApproved1By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtApproved1Date" runat="server" Visible="False"></asp:TextBox>
                                            <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                                            <asp:DropDownList ID="ddlIsApproved1" runat="server" onchange="SelectedApprovalSequence('Approval1')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                                <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">
                                    <asp:Label ID="lblApproval2Df" runat="server" Text="Approval 2 DF" Visible="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlApproved2By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtApproved2Date" runat="server" Visible="False"></asp:TextBox>

                                            <asp:DropDownList ID="ddlIsddlApproval2" runat="server" onchange="SelectedApprovalSequence('Approval2')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                                <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">
                                    <asp:Label ID="lblApproval3GM" runat="server" Text="Approval 3 GM" Visible="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlApproved3By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtApproved3Date" runat="server" Visible="False"></asp:TextBox>



                                            <asp:DropDownList ID="ddlIsddlApproval3" runat="server" onchange="SelectedApprovalSequence('Approval3')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                                <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">
                                    <asp:Label ID="lblApproval4DFOPS" runat="server" Text="Approval 4 DF OPS" Visible="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlApproved4By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtApproved4Date" runat="server" Visible="False"></asp:TextBox>

                                            <asp:DropDownList ID="ddlIsddlApproval4" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval4')" Visible="False" SkinID="WithOutJquery">
                                                <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">
                                    <asp:Label ID="lblApproval5CorpHOD" runat="server" Text="Approval 5 Corp HOD" Visible="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlApproved5By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtApproved5Date" runat="server" Visible="False"></asp:TextBox>

                                            <asp:DropDownList ID="ddlIsddlApproval5" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval5')" Visible="False" SkinID="WithOutJquery">
                                                <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>


                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblSentBackTo" runat="server" Text="Send Back To" Visible="false"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddsentBack" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 150px !important" Visible="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                 <tr>

                    <td class="tdRight">
                        <asp:Label ID="lblComment" runat="server" Text="Comment / Justification"></asp:Label>
                        <%--<asp:Label ID="lblCommentValidatorSign" runat="server" CssClass="error">*</asp:Label>--%>
                        <asp:Label ID="lblCommentValidatorSign" runat="server" CssClass="error"></asp:Label>

                    </td>
                    <td class="tdLeft" colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendingReason" runat="server" MaxLength="1000" TextMode="MultiLine" Width="600px"
                                    Rows="1"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSendingReason" runat="server" ControlToValidate="txtSendingReason"
                                    SetFocusOnError="true" ValidationGroup="Save" Enabled="false"> </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table width="100%" class="tbl-contents-cms" border="0">

               

                <tr>
                    <td align="center" colspan="3">
                        <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSubmit" runat="server" CssClass="button" CausesValidation="true" EnableViewState="false" Text="Submit for Approval" OnClick="btnSubmit_Click" ValidationGroup="Save" Visible="false"></asp:Button>

                                <asp:Button ID="btnApproved" runat="server" CssClass="button" AutoPostBack="true" Text="Approve" OnClientClick="SelectedApprovalSequence('Approve')" OnClick="btnApproved_Click" ValidationGroup="Save"></asp:Button>
                                <%--OnClick="btnSubmit_Click"--%>
                                <%--<asp:Button ID="btnDisApproved" runat="server" CssClass="button" CausesValidation="true" EnableViewState="false" Text="Disapprove" OnClientClick="SelectedApprovalSequence('Disapprove')" ValidationGroup="Save"></asp:Button>--%>
                                <%--OnClick="btnSubmit_Click"--%>

                                <asp:Button ID="btnSentBack" runat="server" CssClass="button" CausesValidation="true" EnableViewState="false" Text="Send Back" OnClientClick="SelectedApprovalSequence('Approve')" OnClick="btnSentBack_Click" ValidationGroup="Save"></asp:Button>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>
                    <td align="center" colspan="3">
                        <asp:ImageButton ID="btnExcel" runat="server" OnClick="btnExcel_Click" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <asp:CollapsiblePanelExtender ID="CollapsiblePanelExtender1" runat="server" CollapseControlID="pnlCollapsible_Approvals" Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="pnlCollapsible_Approvals" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgApprovals" TargetControlID="pnlApprovals">
            </asp:CollapsiblePanelExtender>
            <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgApprovals" runat="server" ImageAlign="AbsMiddle" />
                    Routing
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnlApprovals" runat="server">

                <div class="clear">
                </div>

                <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                    <ContentTemplate>
                        <div style="height: 322px; overflow-y: auto;">
                            <asp:GridView ID="gvRoutingSummary" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                                <Columns>
                                    <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                    <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:ss}" DataField="Sent_Date"
                                        HeaderText="Sent Date"></asp:BoundField>
                                    <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action" ControlStyle-CssClass="Charactor"></asp:BoundField>
                                    <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>


                                </Columns>
                            </asp:GridView>

                        </div>


                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>

        </div>
    </form>
</body>
<script type="text/javascript">
    $(window).load(function () {
        // PAGE IS FULLY LOADED  
        // FADE OUT YOUR OVERLAYING DIV
        $('.AHLoaderWrapper').fadeOut();

    });
    function SelectedApprovalSequence(selected) {


            <%--     //$("#<%=txtApprovals.ClientID%>").val(selected);--%>
            <%--document.getElementById("<%=txtApprovals.ClientID%>").value--%>
     <%--       document.getElementById('<%=txtApprovals.ClientID%>').value--%>
            $("#<%=txtApprovals.ClientID%>").val(selected);
        }
</script>
</html>
