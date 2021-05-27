<%@ Page Language="C#" AutoEventWireup="true" CodeFile="QuestionComparative.aspx.cs" Inherits="RFQ_Reports_QuestionComparative" %>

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

    
     <link rel="stylesheet" href="ComparativeStatement.css" />



</head>
<body>


    <form id="form1" runat="server">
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

             <b><u style="font-size:larger">Technical Envelope
                            </u></b>
        <div id="ah_main_content" runat="server">
            <div class="ah-content-items" runat="server">
            </div>
        </div>

        <br />
        <br />
            <b><u style="font-size:larger">Commercial Envelope
                            </u></b>
        <div id="Commercialenvdiv" runat="server">
            <div class="CommercialenvdivChild" runat="server">
            </div>
        </div>
       
    </form>
</body>
<script type="text/javascript">

   
</script>
</html>


