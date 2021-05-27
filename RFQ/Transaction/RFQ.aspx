<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQ.aspx.cs" EnableEventValidation="false" Inherits="RFQ_Transaction_RFQ" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style>
        .ModalPopupBG {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
        
        .HellowWorldPopup {
            min-width: 500px;
            min-height: 350px;
            background: white;
        }
        
        #headerdata {
            border-radius: 1.4rem;
            background: none repeat scroll 0 0 #eff0f1;
            border-radius: -9.6rem;
            border-radius: 0.4rem;
            padding: 0.2rem 1.5rem;
            /* width: 100%; */
            margin-bottom: 0.5rem;
            margin-top: -13px;
            width: max-content;
            margin-left: 3px;
        }

        .gvSupplierResponseButtonCancelAward {
            width: 106.96px;
            background: #617289;
            border-radius: 2px;
            border: 2px solid #617289;
            color: #fff;
            color: #FFF;
            font-size: 12px !important;
            font-family: Arial,Helvetica,sans-serif !important;
            cursor: pointer;
            background: #ABBDD8;
            display: inline-block;
            text-indent: 0;
            line-height: 18px;
            min-width: 50px;
            border-radius: 2px;
            padding: 4px 5px;
            border: 2px solid #617289;
            height: 28px;
            font-weight: bold;
        }

        .showme {
            display: block;
            width: 100%;
            /*background-color: whitesmoke;*/
            padding: 15px 6px;
            /*border: none;*/
            /*border-radius: 0.3em;*/
        }

        .displaynone {
            display: none;
        }

        .ShowCell {
            display: block;
        }

        .toolbar ul {
            display: table-row;
        }

            .toolbar ul li {
                display: table-row;
                height: 100%;
                list-style-type: none;
                /*margin: 10px;*/
                vertical-align: middle;
            }

                .toolbar ul li a {
                    display: table-cell;
                    vertical-align: middle;
                    height: 100%;
                    /*border: solid 1px black;*/
                }

                .toolbar ul li.button a {
                    height: 50px;
                    /*border: solid 1px black;*/
                }

        .ui-tabs .ui-tabs-nav li {
            margin: 1px 2.2em -1px 7px;
        }

        .ui-corner-top > a {
            color: #fff !important;
        }

        .ui-state-hover > a {
            color: black !important;
        }
    </style>


    <div class="content-header">
        <p>
            RFQ (Request For Quotation)
        </p>
        <br />
        <br />
           <asp:LinkButton ID="likBackButton" style="color: #007dc5;" Text="Back to List" OnClick="likBackButton_Click"  runat="server" />
    </div>
    <table>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server"  CssClass="error"></asp:Label>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
             
        </tr>
    </table>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
           <td class="req-msg" colspan="10" style="text-align: right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>

    <br />
    <br />
    <br />

    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
     <table class="tbl-content" style="margin-bottom: 100px; top: -262px; padding: 15px 1px;">
        <tr>
            <td style="width:1000px;">
                <div id="headerdata">
                    <asp:UpdatePanel runat="server">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td class="tdRight" style="padding-top: 6px">Property:
                                      <%--  <asp:Label ID="Label6" runat="server" Text="Property:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>
                                    </td>
                                    <%-- <td  >
                 
                  
                 </td>--%>
                                    <td class="tdLeft" style="padding-top: 6px">
                                        <asp:Label ID="lbproperty" runat="server" Text="PC KARACHI" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight" style="padding-top: 8px;">RFQ ID:
                                       <%-- <asp:Label ID="Label3" runat="server" Text="RFQ ID:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                                    </td>
                                    <td class="tdLeft" style="padding-top: 8px;">
                                        <asp:Label ID="lbrfqid" runat="server" Text="HHL0000000555115" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>

                                    </td>
                                    <td class="tdRight" style="padding-top: 8px; padding-left: 100px;">Project:
                                  <%--      <asp:Label ID="Label7" runat="server" Text="Project:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>


                                    </td>
                                    <td class="tdLeft" style="padding-top: 8px;">
                                        <asp:Label ID="lbproject" runat="server" Text="" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                                    </td>




                                </tr>

                                <tr>
                                    <td class="tdRight" style="padding-top: 8px;">RFQ Title:
                                  <%--      <asp:Label ID="Label4" runat="server" Text="RFQ Title:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>


                                    </td>
                                    <td class="tdLeft" style="padding-top: 8px;">
                                        <asp:Label ID="lbrfqtitle" runat="server" Text="Chair" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
                                    </td>
                                    <td class="tdRight" style="padding-top: 8px; padding-left: 100px;">Status:
                                      <%--  <asp:Label ID="Label9" runat="server" Text="Status:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>--%>

                                    </td>
                                    <td class="tdLeft" style="padding-top: 8px;">
                                        <asp:Label ID="lblStatus" runat="server" Text="Running" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>

                                        <asp:HiddenField ID="hdnStatus" runat="server" />
                                    </td>



                                </tr>

                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>



                </div>
            </td>
            <td>

            </td>
            <td>

            </td>
              <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
             <td class="tdLeft" style="padding-top:60px;padding-left: 20%;">
                 <asp:UpdatePanel ID="UpdatePanel29" runat="server">
                  <ContentTemplate>
                                          <asp:TextBox ID="txthdnRFQID" runat="server" Style="display: none;"></asp:TextBox>
                       <asp:Button ID="btnRFQTemplateClone" Visible="false" runat="server" CssClass="button" Text="Clone RFQ"
                                UseSubmitBehavior="false" CausesValidation="false" OnClick="btnRFQTemplateClone_Click"  />
                   <div id="CloID" style="height: 10px;">
                                                  <ajaxToolkit:ModalPopupExtender ID="mpClone" runat="server" PopupControlID="PanelRFQClone" BehaviorID="RFQCloneBehavior"
                                    TargetControlID="btnRFQTemplateClone" OkControlID="btnRFQTemplateClone" BackgroundCssClass="Background_AZ">
                                </ajaxToolkit:ModalPopupExtender>

                                                  <asp:Panel ID="PanelRFQClone" runat="server" CssClass="Popup_PRAZ">
                                                             <div class="Item-Dailog-content-header">
                                        <div style="width: -2% !important">
                                            <p>
                                                RFQ Title Search  
                                            </p>
                                        </div>
                                        <div style="display: block;">
                                            <div class="AHSearchWrapper" style="margin: -5% -2px -3px 20%; width: 520px">

                                                <asp:TextBox
                                                    ID="txtPRItemSearch"
                                                    runat="server"
                                                    SkinID="ah-textbox-dashboard"
                                                    placeholder="Search by RFQ Title "
                                                    MaxLength="100"></asp:TextBox>
                                               
                                                <asp:Button
                                                    ID="btnPrCloneSearch"
                                                    runat="server" CausesValidation="false"
                                                    SkinID="ah-btn-dashboard"
                                                    Text="Search" OnClick="btnPrCloneSearch_Click" />

                                            </div>
                                            <div id="Div4" style="width: 290px !important;">
                                            </div>
                                        </div>

                                        <span style="font-size: 12px; float: left; margin-top: -66px;">
                                            <asp:Label ID="lblErrorClone" runat="server" CssClass="error"></asp:Label>
                                        </span>

                                        <span id="ahPrClone">
                                            <i class="fa fa-times-circle" style="font-size: 24px; float: right; margin-top: -10%;" onclick="RFQcancelClick();return false;" aria-hidden="true"></i>
                                        </span>
                                    </div>
                                                        <div style="margin-left: 533px; margin-bottom: 20px;">
                                        <asp:Button ID="btnClone" runat="server" Text="Select" OnClick="btnClone_Click" />
                                    </div>  

                                                       <div style="width: 563px; height: 400px; overflow-y: scroll; position: relative; left: 40px; margin-top: 0;">
                                        <asp:GridView ID="gvRFQClone" EmptyDataText="No RFQ is available." DataKeyNames="RFQ_ID" AutoGenerateColumns="false" runat="server" SkinID="WithOutPaging">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="rbdRFQIds" ClientIDMode="Static" AutoPostBack="true" GroupName="Fruits" OnCheckedChanged="rbdRFQIds_CheckedChanged1" onchange='<%# "SelectedRFQID(" +  DataBinder.Eval(Container.DataItem,"RFQ_ID").ToString() + ")"%>'  runat="server"  />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="RFQ ID" DataField="RFQ_Code" />
                                                <asp:BoundField HeaderText="Title" DataField="RFQ_Title" />
                                                  <asp:BoundField HeaderText="Project" DataField="Project_Title" />
                                                <asp:BoundField HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" DataField="Created_Date" />

                                            </Columns>
                                            <EmptyDataRowStyle CssClass="emptyrow" />
                                            <HeaderStyle CssClass="headerstyle2" />
                                            <FooterStyle CssClass="footerstyle"></FooterStyle>
                                            <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                                            <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>

                                        </asp:GridView>
                                    </div>
                                                      </asp:Panel>
                                            </div>
                     </ContentTemplate>
                     </asp:UpdatePanel>
                 
                 </td>
              <td class="tdRight" style="padding-top: 51px;">
             <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                  <ContentTemplate>
                     
                     
                <asp:Button ID="btnPublish" runat="server" ValidationGroup="Publish" OnClick="btnPublish_Click"  Text="  Publish   " />

                <asp:Button ID="btnFreezeEnvelop" Visible="false" runat="server" Text="Freeze Envelope"  OnClientClick="javascript:return confirm(' Are you sure, you want to freeze the envelope.');" OnClick="btnFreezeEnvelop_Click" />
                                <asp:Button ID="btnSenarioAnalysis" Visible="false" runat="server" Text="Comparative Statement" OnClick="btnSenarioAnalysis_Click" />
                    
               
            
                      </ContentTemplate>
                
                 </asp:UpdatePanel>
                                               
            </td>
                    
            <td class="tdRight" style="padding-top: 51px;">
          
                    <asp:Button ID="btnExtendRFQClosingDate" style="width: 100%;" Visible="false"   runat="server"  OnClick="btnExtendRFQClosingDate_Click" Text="Extend RFQ" />
              
              

                  
               
            
                    
                                               
            </td>
            <td class="tdLeft"  style="padding-top: 51px; width:10px">
                
               <asp:Button ID="btnQuestionComparative" runat="server" Visible="false" Text="Question Comparative" OnClick="btnQuestionComparative_Click" />
                    
                 </td>
           
        </tr>



        <tr>
            <td colspan="15">
                <asp:TabContainer ID="TabContainerMyRFQ" runat="server" ActiveTabIndex="0" >
                    <ajaxToolkit:TabPanel runat="server" ID="RFQSetting" HeaderText="RFQ Settings">
                        <ContentTemplate>
                            <div id="RFQSettings">
                                <table>
                                    <tr>
                                        <td colspan="4">
                                            <asp:UpdatePanel ID="upStatus" runat="server">
                                                <ContentTemplate>
                                                    <asp:HiddenField ID="hdnPreparedByID" runat="server" />
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <%-- <td class="tdRight">RFQCode
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="upRFQ_Code" runat="server">
                                        <ContentTemplate>
                                          
                                            <asp:Label ID="lblRFQCode" runat="server"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                </td>--%>
                                        <td class="tdRight">RFQ Title <span class="error">*</span>

                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="upRFQ_Title" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtRFQTitle" runat="server"></asp:TextBox>
                                                    <asp:HiddenField ID="hdnRFQID" runat="server"></asp:HiddenField>
                                                    <asp:RequiredFieldValidator ID="RFVTitle" runat="server" ControlToValidate="txtRFQTitle" ErrorMessage="RFQ Title is required." Text="*" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdLeft" style="padding-left: 61px;">Type of Supplier Access <span class="error">*</span>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upSupplierAccessType" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlSupplierAccessType" runat="server"></asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">RFQ Description <span class="error">*</span>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upRFQDescription" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtRFQDescription" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RFVDescription" runat="server" ControlToValidate="txtRFQDescription" ErrorMessage="Description is required." Text="*" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdRight">Publish Automatically
                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="upAutoPublication" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlAutoPublication" AutoPostBack="true" OnSelectedIndexChanged="ddlAutoPublication_SelectedIndexChanged" runat="server">
                                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">
                                            <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                                                <ContentTemplate>
                                                    <%-- <asp:Literal Visible="false" ID="litAutoPubDate" runat="server" Text="Auto Publication Date"></asp:Literal> --%>
                                                    <asp:Label ID="litAutoPubDate" runat="server" Visible="false" Text="Auto Publication Date"></asp:Label>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upAutoPubDate" runat="server">
                                                <ContentTemplate>


                                                    <asp:TextBox Visible="false" Width="100px" placeholder="dd/MM/yyyy" SkinID="small-textbox" Enabled="false" ID="txtAutoPublishDate" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="ceAutoPublishDate" runat="server" Format="dd/MM/yyyy"
                                                        Enabled="True" TargetControlID="txtAutoPublishDate" PopupButtonID="imgAutoPublishDate">
                                                    </asp:CalendarExtender>
                                                    <asp:Image Visible="false" ID="imgAutoPublishDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                    <asp:RegularExpressionValidator Visible="false" ID="revAutoPublishDate" runat="server" CssClass="error"
                                                        ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                                        EnableViewState="False" Display="Dynamic" ErrorMessage="Auto Publication Date is required as dd/mm/yyyy."
                                                        ControlToValidate="txtAutoPublishDate">*</asp:RegularExpressionValidator>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdRight">Offer Opening Criteria <span class="error">*</span>
                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="upViewResponsOption" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlViewResponsOption" runat="server"></asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">Closing Date <span class="error">*</span>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upClosingDate" runat="server">
                                                <ContentTemplate>

                                                    <asp:TextBox ID="txtClosingDate" placeholder="dd/MM/yyyy" Enabled="false" ToolTip="Select date in Calender" SkinID="small-textbox" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="ceClosingDate" runat="server" Format="dd/MM/yyyy"
                                                        Enabled="True" TargetControlID="txtClosingDate" PopupButtonID="imgClosingDate">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="imgClosingDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                    <asp:RequiredFieldValidator ID="rfvClosingDate" runat="server" ControlToValidate="txtClosingDate" ErrorMessage="Closing Date is required." Text="*" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtClosingTime" placeholder="hh:mm" ToolTip="Please enter time" SkinID="small-textbox" runat="server"></asp:TextBox>
                                                    <asp:MaskedEditExtender ID="meeClosingTime" runat="server" Mask="99:99" MaskType="Time" TargetControlID="txtClosingTime"></asp:MaskedEditExtender>
                                                    <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtClosingDate"></asp:MaskedEditExtender>
                                                    <asp:RequiredFieldValidator ID="rfvClosingTime" runat="server" ControlToValidate="txtClosingTime" Text="*" ErrorMessage="Closing Time is required." ValidationGroup="Save"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="REVTime" runat="server" ErrorMessage="Please enter time in correct format!" Text="*" Display="Dynamic" ControlToValidate="txtClosingTime" ValidationGroup="Save" ValidationExpression="^((0?[1-9]|1[012])(:[0-5]\d){0,2}(\ [AP]M))$|^([01]\d|2[0-3])(:[0-5]\d){1,2}$"></asp:RegularExpressionValidator>
                                                  <asp:HiddenField ID="hdntxtClosingDate" runat="server" />
                                                       <%--  <asp:RegularExpressionValidator ID="revClosingDate" runat="server" CssClass="error"
                                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                                EnableViewState="False" Display="Dynamic" ErrorMessage="Closing Date is required as dd/mm/yyyy."
                                        
                                                        ControlToValidate="txtClosingDate">*</asp:RegularExpressionValidator>--%>
                                                    <%--  <asp:validationsummary forecolor="Red" runat="server" id="validationSummary" ValidationGroup="Save">
                                        </asp:validationsummary>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td style="color: cornflowerblue;" class="tdRight">(24 hours)
                                        </td>
                                        <td class="tdRight"><%--Visibility of Evaluation Group Comments During Evaluation--%>
                                        </td>

                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upVisibleEvaluationComment" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList Visible="false" ID="ddlVisibleEvaluationComment" runat="server"></asp:DropDownList>
                                                  <%--  <asp:RequiredFieldValidator ID="rfvVisibleEvaluationComment" runat="server" Enabled="false" ControlToValidate="ddlVisibleEvaluationComment"
                                                        ErrorMessage="Visibility of Evaluation Group Comments During Evaluation is mendatory" InitialValue="0" ValidationGroup="Publish"></asp:RequiredFieldValidator>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                    </tr>


                                      <tr>
                                        <td class="tdRight">Technical Envelope
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upIsTechnicalEnvelope" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList  ID="ddlIsTechnicalEnvelope" runat="server" Enabled="false">
                                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                          
                                         
                                           <td class="tdRight"><%--Payment Terms--%>
                                        
                                        </td>
                                        <td class="tdLeft">
                                            </td>
                                    </tr>

                                    <tr>
                                        <td class="tdRight">Commercial Envelope <span class="error">*</span>
                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="upIsCommercialEnvelope" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlIsCommercialEnvelope" runat="server" Enabled="false">
                                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                         <td class="tdRight">Delivery Date
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upDeliveryDate" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox SkinID="small-textbox" placeholder="dd/MM/yyyy" Enabled="false" ID="txtDeliveryDate" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="ceDeliveryDate" runat="server" Format="dd/MM/yyyy"
                                                        Enabled="True" TargetControlID="txtDeliveryDate" PopupButtonID="imgDeliveryDate">
                                                    </asp:CalendarExtender>
                                                    <asp:Image ID="imgDeliveryDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                    <asp:RegularExpressionValidator ID="revDeliveryDate" runat="server" CssClass="error"
                                                        ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                                        EnableViewState="False" Display="Dynamic" ErrorMessage="Delivery Date is required as dd/mm/yyyy."
                                                        ControlToValidate="txtDeliveryDate">*</asp:RegularExpressionValidator>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        
                                        <td class="tdRight"><%--Payment Terms--%>
                                        
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upPaymentTerms" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtPaymentTerms" Visible="false" runat="server"></asp:TextBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdRight">Supplier Response Ranking <span class="error">*</span>
                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="upResponseRanking" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlResponseRanking" runat="server">
                                                    </asp:DropDownList>
                                                <%--    <asp:RequiredFieldValidator ID="rfvResponseRanking" runat="server" ControlToValidate="ddlResponseRanking"
                                                        ErrorMessage="Supplier Response Ranking is mendatory" InitialValue="" ValidationGroup="Publish"></asp:RequiredFieldValidator>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">
                                            <asp:Label ID="lbReverseRFQ" runat="server" Visible="false" Text="Reverse RFQ Status"></asp:Label>
                                        </td>

                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upReverseRFQ" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddReverseRFQ" Visible="false" runat="server">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">
                                         <asp:Label ID="lblpublishdate" runat="server" Visible="false" Text="Published Date"></asp:Label>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtPublisheddate" ReadOnly="true" runat="server"></asp:TextBox>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">Prepared By
                                         
                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtPreparedby" ReadOnly="true" runat="server"></asp:TextBox>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">Prepared Date
                                         
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtPreparedDate" ReadOnly="true" runat="server"></asp:TextBox>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">Modified By 
                                         
                                        </td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtModifiedBy" ReadOnly="true" runat="server"></asp:TextBox>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                        <td class="tdRight">Modified Date
                                         
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtmodifieddate" ReadOnly="true" runat="server"></asp:TextBox>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                     <tr>
           <td align="right">
               <asp:Label ID="Label3" runat="server" Text="Comments" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
            </td>
            <td align="left" colspan="4">
                <asp:UpdatePanel ID="upComments" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtComments" TextMode="MultiLine" Width="100%" runat="server" MaxLength="50" ></asp:TextBox>
                      
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
      </tr>
                                    <tr>
                                        <td class="tdRight"><%--Qualification Envelope--%>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upIsQualificationEnvelope" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList Visible="false" ID="ddlIsQualificationEnvelope" runat="server">
                                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                  
                                    <tr>
                                        <td class="tdRight"><%--Enable Opening Committee--%>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upEnableOpeningCommittee" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList Visible="false" ID="ddlEnableOpeningCommittee" runat="server">
                                                        <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                                        <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight"><%--End Date for Buyer Replies to Messages--%>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upEnd_Date_For_Buyer_Reply" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox Visible="false" SkinID="text-small" ID="txtEnd_Date_For_Buyer_Reply" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy"
                                                        Enabled="false" TargetControlID="txtEnd_Date_For_Buyer_Reply" PopupButtonID="imgEnd_Date_For_Buyer_Reply">
                                                    </asp:CalendarExtender>
                                                    <asp:Image Visible="false" ID="imgEnd_Date_For_Buyer_Reply" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                    <asp:RegularExpressionValidator Visible="false" ID="revEnd_Date_For_Buyer_Reply" runat="server" CssClass="error"
                                                        ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                                        EnableViewState="False" Display="Dynamic" ErrorMessage="End Date for Buyer is required as dd/mm/yyyy."
                                                        ControlToValidate="txtEnd_Date_For_Buyer_Reply">*</asp:RegularExpressionValidator>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                    </tr>
                                </table>
                                <table style="width: 100%; text-align: center">
                                    <tr>
                                        <td colspan="4">
                                          
                                            <asp:UpdatePanel ID="UpButtons" runat="server">
                                                <ContentTemplate>
                                                    <asp:Button ID="btnSave" AccessKey="S" Width="60px" runat="server" ValidationGroup="Save" autopostback="false" OnClick="btnSave_Click" Text="Save" CssClass="button"></asp:Button>
                                                      <asp:Button ID="btnEdit" AccessKey="R" Width="60px"  runat="server"  CssClass="button" OnClick="btnEdit_Click" Text="Edit"></asp:Button>

                                                    <asp:Button ID="btnUpdateClosingDate" runat="server" Text="Extend Closing Date" OnClientClick="javascript:return confirm('Are you sure, you want to extend Closingdate?');" OnClick="btnUpdateClosingDate_Click" CssClass="button"></asp:Button>
                                                </ContentTemplate>
                                               
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>

                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" DisplayMode="List" ValidationGroup="Save" ShowMessageBox="false"
                                    ShowSummary="true" />
                            </div>
                              

                    <asp:CollapsiblePanelExtender ID="cpeStatus" runat="server" CollapseControlID="Panel1" Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="Panel1" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="Image1" TargetControlID="Panel2">
                    </asp:CollapsiblePanelExtender>
                  <asp:Panel ID="Panel1" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="Image1" runat="server" ImageAlign="AbsMiddle" />
                            RFQ Status
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="Panel2" runat="server">

                        <div class="clear">
                        </div>

                        <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                            <ContentTemplate>
                                <div style="height:193px; overflow-y: auto;">
                                     <asp:GridView ID="gvStatusDetails" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                    AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                                    <Columns>
                                        <asp:BoundField DataField="RFQ_Status" HeaderText="RFQ Status"></asp:BoundField>
                             
                                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:ss}" DataField="RFQ_Status_Changed_Date"
                                            HeaderText="Status Changed Date"></asp:BoundField>
                                      
                                    
                                    </Columns>
                                </asp:GridView>
                                </div>
                               
                               
                                            
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </asp:Panel>
                            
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
         
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="liEnvelop" HeaderText="Envelope">
                        <ContentTemplate>
                          <%--    <div class="toolbar" id="tabs-1">--%>
                        <ul>
                            <li id="liTooltipQualificationEnvelop" clientidmode="Static" runat="server">
                                <a href="javascript:void(0)" id="openTooltip">Qualification Envelop</a>
                            </li>
                          <%--  <li id="liTooltipTechnicalEnvelop" clientidmode="Static" runat="server">
                                <a href="javascript:void(0)" id="openTooltip1">Technical Envelop</a>

                            </li>
                            <li id="liTooltipCommercialEnvelop" clientidmode="Static" runat="server">
                                <a href="javascript:void(0)" id="openTooltip2">Commercial Envelop</a>
                            </li>--%>
                        </ul>

                            <div id="showme" clientidmode="Static" runat="server" class="showme">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hdnQualificaionEnvelopID" runat="server" Value="1" />
                                        <asp:Button ID="btnAddQualificaionSection" runat="server" Text="AddSection" />
                                        <asp:ModalPopupExtender ID="mpeQualificaionEnvelop" runat="server"
                                            CancelControlID="btnCancel" OkControlID="btnOkay"
                                            TargetControlID="btnAddQualificaionSection" PopupControlID="pQualificaionEnvelop"
                                            PopupDragHandleControlID="PopupHeader1" Drag="true"
                                            BackgroundCssClass="ModalPopupBG">
                                        </asp:ModalPopupExtender>
                                        <asp:Panel ID="pQualificaionEnvelop" Style="display: none" runat="server">
                                            <div class="HellowWorldPopup">
                                                <div class="PopupHeader" id="PopupHeader1">Header</div>
                                                <div class="PopupBody">
                                                    <table>
                                                        <tr>
                                                            <td>Section Description
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="upQualificaionEnvelop" runat="server">
                                                                    <ContentTemplate>
                                                                        <asp:TextBox ID="txtQualificaionSectionDesription" runat="server"></asp:TextBox>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td>Section Type
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="ddlQualificaionSectionType" runat="server">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <div class="Controls">
                                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                        <ContentTemplate>
                                                            <asp:Button ID="btnOkay" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Save" OnClick="btnOkay_Click" />
                                                            <asp:Button ID="btnCancel" CausesValidation="false" runat="server" Text="Close" />
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:Repeater ID="repSection" runat="server" OnItemCommand="repSection_ItemCommand">
                                            <ItemTemplate>
                                                <div style="width: 90%; height: 200px; border: 1px solid black">
                                                    <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                    <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                    <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; width: 99.7%;" />

                                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit">Edit</asp:LinkButton>
                                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>

                                                    <asp:GridView ID="gvQualificationQuestion" runat="server" Width="100%" DataKeyNames="RFQ_Question_Detail_ID"
                                                        EmptyDataText="No Data Found!" ShowFooter="True" AutoGenerateColumns="false"
                                                        AutoGenerateSelectButton="false"
                                                        OnRowCommand="gvQualificationQuestion_RowCommand" OnRowDeleting="gvQualificationQuestion_RowDeleting"
                                                        OnRowEditing="gvQualificationQuestion_RowEditing"
                                                        OnRowUpdating="gvQualificationQuestion_RowUpdating"
                                                        OnRowCancelingEdit="gvQualificationQuestion_RowCancelingEdit">
                                                        <Columns>
                                                            <asp:CommandField ShowEditButton="True" ValidationGroup="Question"></asp:CommandField>
                                                            <asp:TemplateField>
                                                                <FooterTemplate>
                                                                    <asp:LinkButton ID="btnQualificationQuestionDetailAdd" Text="Add" runat="server" CommandName="Add"
                                                                        ValidationGroup="Question"></asp:LinkButton>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnQualificationQuestionDetailDel" Text="Delete" runat="server" CommandName="Delete"
                                                                        ValidationGroup="Question"></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="ID">
                                                                <ItemTemplate>
                                                                    <%#Eval("RFQ_Question_Detail_ID")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Question">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtQualificationQuestionEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Question")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvQualificationQuestionEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestionEdit"
                                                                        Display="Dynamic" ErrorMessage="Question is required." Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </EditItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:TextBox ID="txtQualificationQuestionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvQualificationQuestionAdd" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestionAdd"
                                                                        Display="Dynamic" ErrorMessage="Question is required." Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Question")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Question Description">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtQualificationQuestion_DescriptionEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Question_Description")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvQualificationQuestion_DescriptionEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestion_DescriptionEdit"
                                                                        Display="Dynamic" ErrorMessage="Question Description is required." Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </EditItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:TextBox ID="txtQualificationQuestion_DescriptionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvQualificationQuestion_DescriptionAdd" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestion_DescriptionAdd"
                                                                        Display="Dynamic" ErrorMessage="Question Description is required." Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Question_Description")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Sequence No">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtQualificationQuestion_SequenceNoEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Sequence_No")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvQualificationQuestion_SequenceNoEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestion_SequenceNoEdit"
                                                                        Display="Dynamic" ErrorMessage="Sequence No. is required." Enabled="False"
                                                                        ValidationGroup="Question">
                                                                    </asp:RequiredFieldValidator>
                                                                    <asp:CompareValidator ID="cvQualificationQuestion_SequenceNoEdit" runat="server"
                                                                        ControlToValidate="txtQualificationQuestion_SequenceNoEdit" ErrorMessage="Must be &gt; 0"
                                                                        Operator="GreaterThan" Type="Integer"
                                                                        ValueToCompare="0" Enabled="false" ValidationGroup="Question" />
                                                                </EditItemTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Sequence_No")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <ajaxToolkit:CollapsiblePanelExtender ID="cpeAdvanceSearch1" runat="server" CollapseControlID="pnAddtionalHeaderAdvanceSearch1"
                                                    ExpandControlID="pnAddtionalHeaderAdvanceSearch1" TargetControlID="pnAdditional2AdvanceSearch"
                                                    ImageControlID="Image3" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                                </ajaxToolkit:CollapsiblePanelExtender>
                                                <asp:Panel ID="pnAddtionalHeaderAdvanceSearch1" runat="server" CssClass="collapsible-header">
                                                    <p class="p" style="cursor: pointer;">
                                                        <asp:Image ID="Image3" runat="server" ImageAlign="AbsMiddle" />
                                                        <b id="B1" runat="server">Technical Envelope</b>
                                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                                                    </p>

                                                </asp:Panel>
                                <asp:Panel ID="pnAdditional2AdvanceSearch" runat="server" CssClass="myPanelClass">
                                           <div id="showme1" clientidmode="Static" style="margin-top: -17px;" runat="server" class="showme">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                          <table align="Center">
                                            <tr style="text-align:center">
                                                <td>
                                                        <asp:Button ID="btnTechnicalAddSection" runat="server" Text="AddSection" />
                                                    <td>
                                                        <asp:Button ID="btnEditTechanicalSection" OnClick="btnEditTechanicalSection_Click" Style="width: 79px;" runat="server" Text="Edit" />
                                                    </td>
                                                </td>
                                                <td>
                                                     <asp:Button ID="btnTStartEvalution" Visible="false"  runat="server" OnClientClick="javascript:return confirm('Are you sure, you want to start Technical Evaluation.');" OnClick="btnTStartEvalution_Click" Text="Start Technical Evaluation" />
                                                </td>
                                                 
                                            </tr>
                                            <tr style="text-align: Center">
                                                 <asp:HiddenField ID="hdnTechnicalEnvelopID" runat="server" Value="2" />

                                            </tr>

                                        </table>
                                        <br />
                                        <asp:ModalPopupExtender ID="mpeTechnicalEnvelop" runat="server"
                                            CancelControlID="btnTechnicalCancel" OkControlID="btnTechnicalOkay"
                                            TargetControlID="btnTechnicalAddSection" PopupControlID="pTechnicalEnvelop"
                                         
                                            BackgroundCssClass="ModalPopupBG">
                                        </asp:ModalPopupExtender>
                                        <asp:Panel ID="pTechnicalEnvelop"  runat="server">
                                            <div class="HellowWorldPopup">
                                          <%--      <div class="PopupHeader" id="PopupHeader">Header</div>--%>
                                                <div class="PopupBody">
                                                     <table style="padding: 33px 7px 2px 4px">
                                                        <tr>
                                                            <td>Section Description
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                                                    <ContentTemplate>
                                                                        <asp:TextBox ID="txtTechnicalSectionDesription" runat="server"></asp:TextBox>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td>Section Type
                                                            </td>
                                                            
                                                              <td>
                                                                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="ddlTechnicalSectionType"  runat="server">
                                                                        </asp:DropDownList>
                                                                     
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                     <div class="Controls" style="text-align: center">
                                                    <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                                                        <ContentTemplate>
                                                            <asp:Button ID="btnTechnicalOkay" UseSubmitBehavior="false" runat="server" Text="Save" OnClick="btnTechnicalOkay_Click" />
                                                            <asp:Button ID="btnTechnicalCancel" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Close" OnClick="btnTechnicalCancel_Click" />
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                        
                                            </div>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                    <ContentTemplate>
                                        <asp:Repeater ID="repTechnicalSection" runat="server" OnItemCommand="repTechnicalSection_ItemCommand">
                                            <ItemTemplate>
                                                  <ajaxToolkit:CollapsiblePanelExtender ID="cpeAdvanceSearch" runat="server" CollapseControlID="pnAddtionalHeaderAdvanceSearch"
                                                    ExpandControlID="pnAddtionalHeaderAdvanceSearch" TargetControlID="pnAdditional1AdvanceSearch"
                                                    ImageControlID="imgTechanicalResponse" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                                </ajaxToolkit:CollapsiblePanelExtender>
                                                <asp:Panel ID="pnAddtionalHeaderAdvanceSearch" runat="server" CssClass="collapsible-header">
                                                    <p class="p" style="cursor: pointer;">
                                                        <asp:Image ID="imgTechanicalResponse" runat="server" ImageAlign="AbsMiddle" />
                                                        <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                                                    </p>

                                                </asp:Panel>

                                                <asp:Panel ID="pnAdditional1AdvanceSearch" runat="server" CssClass="myPanelClass">
                                                    <div style="width: 100%; height: 0 auto;">


                                                        
                                                     
                                                       
                                                        <asp:Literal ID="LitTechnicalSection_Title" Visible="false" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                        <asp:Literal ID="LitCommercialSection_Type" Visible="false" runat="server" Text='<%# Eval("Section_Type").ToString() %>'></asp:Literal>

                                                             
                                                    <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                   <%-- <asp:Literal ID="litTechnicalSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>--%>
                                                    
                                                   
                                                         <asp:LinkButton ID="btnTechnicalEdit" Style="padding-right: 7px; margin-left: 17px;" runat="server" CommandName="Edit">Edit</asp:LinkButton>

                                                        <asp:LinkButton ID="btnTechnicalDelete" runat="server" CommandName="Delete" OnClientClick="javascript:return confirm('Are you sure delete this Section?');">Delete</asp:LinkButton>
                                                  

                                                    <asp:GridView ID="gvTechnicalQuestion" runat="server" Width="100%" DataKeyNames="RFQ_Question_Detail_ID"
                                                        EmptyDataText="No Data Found!" ShowFooter="True" AutoGenerateColumns="false"
                                                        AutoGenerateSelectButton="false"
                                                        OnRowCommand="gvTechnicalQuestion_RowCommand" OnRowDeleting="gvTechnicalQuestion_RowDeleting"
                                                        OnRowEditing="gvTechnicalQuestion_RowEditing"
                                                        OnRowUpdating="gvTechnicalQuestion_RowUpdating"
                                                        OnRowCancelingEdit="gvTechnicalQuestion_RowCancelingEdit">


                                                        
                                                        
                                                        <Columns>
                                                            
                                                            <asp:CommandField ShowEditButton="True" ValidationGroup="Question"></asp:CommandField>
                                                                    <asp:TemplateField>
                                                                        <FooterTemplate>
                                                                            <asp:LinkButton ID="btnCommercialQuestionDetailAdd" Text="Add" runat="server" CommandName="Add"
                                                                                ValidationGroup="Question"></asp:LinkButton>
                                                                        </FooterTemplate>
                                                                        <ItemTemplate>

                                                                            <asp:LinkButton Text="Delete" ID="btnTechnicalQuestionDetailDel" runat="server" CommandName="Delete" ValidationGroup="Question" OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                       <asp:TemplateField HeaderText="Sequence No.">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtTechnicalQuestion_SequenceNoEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Sequence_No")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvTechnicalQuestion_SequenceNoEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestion_SequenceNoEdit"
                                                                        Display="Dynamic" ErrorMessage="Sequence No is required." Enabled="False"
                                                                        ValidationGroup="Question">
                                                                    </asp:RequiredFieldValidator>
                                                                    <asp:CompareValidator ID="cvTechnicalQuestion_SequenceNoEdit" runat="server"
                                                                        ControlToValidate="txtTechnicalQuestion_SequenceNoEdit" ErrorMessage="Must be &gt; 0"
                                                                        Operator="GreaterThan" Type="Integer"
                                                                        ValueToCompare="0" Enabled="false" ValidationGroup="Question" />
                                                                </EditItemTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Sequence_No")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                         <asp:TemplateField HeaderText="Question">
                                                                        <EditItemTemplate>
                                                                            <asp:TextBox ID="txtTechnicalQuestionEdit" SkinID="small-textbox" Style="width: 98%;" runat="server" Text='<%#Eval("Question")%>'></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="rfvTechnicalQuestionEdit" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestionEdit"
                                                                                Display="Dynamic" ErrorMessage="Question is required." Enabled="False"
                                                                                ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                        </EditItemTemplate>
                                                                        <FooterTemplate>
                                                                            <asp:TextBox ID="txtTechnicalQuestionAdd" runat="server" MaxLength="300" Style="width: 100%;" SkinID="small-textbox"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="rfvTechnicalQuestionAdd" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestionAdd"
                                                                                Display="Dynamic" ErrorMessage="Question is required." Enabled="False"
                                                                                ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                        </FooterTemplate>
                                                                        <ItemTemplate>
                                                                            <%#Eval("Question")%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Question Description">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtTechnicalQuestion_DescriptionEdit" SkinID="small-textbox" Style="width: 98%;" runat="server" Text='<%#Eval("Question_Description")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvTechnicalQuestion_DescriptionEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestion_DescriptionEdit"
                                                                        Display="Dynamic" ErrorMessage="Question Description is required." Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </EditItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:TextBox ID="txtTechnicalQuestion_DescriptionAdd" runat="server" Style="width: 100%;" SkinID="small-textbox"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvTechnicalQuestion_DescriptionAdd" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestion_DescriptionAdd"
                                                                        Display="Dynamic" ErrorMessage="Question Description is required." Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Question_Description")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            
                                                                           
                                                                        

                                                            
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                                        </asp:Panel>
                                           
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                                    </asp:Panel>
                     
                                  <ajaxToolkit:CollapsiblePanelExtender ID="cpeAdvanceSearch" runat="server" CollapseControlID="pnAddtionalHeaderAdvanceSearch"
                                                    ExpandControlID="pnAddtionalHeaderAdvanceSearch" TargetControlID="pnAdditional1AdvanceSearch"
                                                    ImageControlID="Image2" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                                </ajaxToolkit:CollapsiblePanelExtender>
                                                <asp:Panel ID="pnAddtionalHeaderAdvanceSearch" runat="server" CssClass="collapsible-header">
                                                    <p class="p" style="cursor: pointer;">
                                                        <asp:Image ID="Image2" runat="server" ImageAlign="AbsMiddle" />
                                                        <b id="ddd" runat="server">Commercial Envelope</b>
                                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                                                    </p>

                                                </asp:Panel>
                                <asp:Panel ID="pnAdditional1AdvanceSearch" runat="server" CssClass="myPanelClass">

                                          <div id="showme2" clientidmode="Static" runat="server" class="showme">
                                <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                    <ContentTemplate>
                                        <table align="Center">
                                            <tr style="text-align:center">
                                                <td>
                                                    <asp:Button ID="btnCommercialAddSection" runat="server" Text="Add Section" />
                                                    <td>
                                                        <asp:Button ID="btnEditCommercialSection" OnClick="btnEditCommercialSection_Click" Style="width: 79px;" runat="server" Text="Edit" />
                                                    </td>
                                                </td>
                                                <td>
                                                      <asp:Button ID="btnCStartEvalution" Visible="false"  runat="server" OnClientClick="javascript:return confirm('Are you sure, you want to start Commercial Evaluation.');" OnClick="btnCStartEvalution_Click" Text="Start Commercial Evaluation" />
                                                </td>
                                            </tr>
                                            <tr style="text-align: Center">
                                                <asp:HiddenField ID="hdnCommercialEnvelopID" runat="server" Value="3" />

                                            </tr>

                                        </table>
                                        <br />
                                        <asp:ModalPopupExtender ID="mpeCommercialEnvelop" runat="server"
                                            CancelControlID="btnCommercialCancel" OkControlID="btnCommercialOkay"
                                            TargetControlID="btnCommercialAddSection" PopupControlID="pCommercialEnvelop"
                                            BackgroundCssClass="ModalPopupBG">
                                        </asp:ModalPopupExtender>
                                        <asp:Panel ID="pCommercialEnvelop" runat="server">
                                            <div class="HellowWorldPopup">
                                                <%--<div class="PopupHeader" id="PopupHeader2">Header</div>--%>
                                                <div class="PopupBody">
                                                    <table style="padding: 33px 7px 2px 4px">
                                                        <tr>
                                                            <td>Section Description
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                                                    <ContentTemplate>
                                                                        <asp:TextBox ID="txtCommercialSectionDesription" runat="server"></asp:TextBox>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td>Section Type
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="ddlCommercialSectionType" onchange="javascript:fillhdnPriceSectionID(this);" runat="server">
                                                                        </asp:DropDownList>
                                                                        <asp:HiddenField ClientIDMode="Static" ID="hdnIsPriceSection" Value="true" runat="server" />
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <br />
                                                <div class="Controls" style="text-align: center">
                                                    <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                                        <ContentTemplate>
                                                            <asp:Button ID="btnCommercialOkay" UseSubmitBehavior="false" runat="server" Text="Save" OnClick="btnCommercialOkay_Click" />
                                                            <asp:Button ID="btnCommercialCancel" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Close" OnClick="btnCommercialCancel_Click" />
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                    <ContentTemplate>
                                        <asp:Repeater ID="repCommercialSection" runat="server"  OnItemDataBound="repCommercialSection_ItemDataBound" OnItemCommand="repCommercialSection_ItemCommand">
                                            <ItemTemplate>
                                                <ajaxToolkit:CollapsiblePanelExtender ID="cpeAdvanceSearch" runat="server" CollapseControlID="pnAddtionalHeaderAdvanceSearch"
                                                    ExpandControlID="pnAddtionalHeaderAdvanceSearch" TargetControlID="pnAdditional1AdvanceSearch"
                                                    ImageControlID="imgCommercialResponse" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                                </ajaxToolkit:CollapsiblePanelExtender>
                                                <asp:Panel ID="pnAddtionalHeaderAdvanceSearch" runat="server" CssClass="collapsible-header">
                                                    <p class="p" style="cursor: pointer;">
                                                        <asp:Image ID="imgCommercialResponse" runat="server" ImageAlign="AbsMiddle" />
                                                        <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                                                    </p>

                                                </asp:Panel>

                                                <asp:Panel ID="pnAdditional1AdvanceSearch" runat="server" CssClass="myPanelClass">
                                                    <div style="width: 100%; height: 0 auto;">
                                                        <%--border: 1px solid black--%>
                                                        <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value='<%# Eval("IsPriceSection").ToString() %>' />
                                                        <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                        <%--  <asp:Literal ID="litCommercialSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                        
                                                       <%-- <p style="border-bottom: 1px dashed #CCCCCC; margin: 10px 0px 19px 0px; position: relative; width: 99.7%;" />--%>
                                                        <asp:Literal ID="LitCommercialSection_Title" Visible="false" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                        <asp:Literal ID="LitCommercialSection_Type" Visible="false" runat="server" Text='<%# Eval("Section_Type").ToString() %>'></asp:Literal>
                                                        <asp:LinkButton ID="btnCommercialEdit" Style="padding-right: 7px; margin-left: 17px;" runat="server" CommandName="Edit">Edit</asp:LinkButton>

                                                        <asp:LinkButton ID="btnCommercialDelete" runat="server" CommandName="Delete" OnClientClick="javascript:return confirm('Are you sure delete this Section?');">Delete</asp:LinkButton>

                                                        <br>

                                                        </br>
                                                         <br>
                                                         </br>
                                                         <br>
                                                         </br>
                                                        <div visible="false" id="dvPrice" runat="server" style="position: relative; ">
                                                            <%--height: 412px; overflow-y:auto;--%>
                                                            <table align="Center">
                                                                <tr>
                                                                    <td class="tdRight">     <asp:Label ID="lbItemID" runat="server" Text="Item ID" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
</td>
                                                                    <td>
                                                                        <asp:HiddenField ID="hdnRFQItemDetailID" runat="server" />
                                                                        <asp:TextBox ID="txtItemID" runat="server" AutoPostBack="true" OnTextChanged="txtItemID_TextChanged"></asp:TextBox>
                                                                        <asp:AutoCompleteExtender ID="aceItem" TargetControlID="txtItemID" ServiceMethod="GetItemList"
                                                                            CompletionInterval="0" EnableCaching="true"
                                                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                                            CompletionSetCount="30" runat="server" UseContextKey="false">
                                                                        </asp:AutoCompleteExtender>
                                                                        <%--<div id="AutoCompleteMyElementItem"> CompletionListElementID="AutoCompleteMyElementItem"
                                                                </div>--%>
                                                                    </td>
                                                                   
                                                                         <td class="tdRight"><asp:Label ID="lbUnitsOfMeasurement" runat="server" Text="UoM" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label>
</td>

                                                                    <td style="width: 34%;">
                                                                      
                                                                           <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                                                    <ContentTemplate>
                                                                     
                                                                                <asp:DropDownList ID="ddlUnitsOfMeasurement"  AutoPostBack="true"   runat="server">
                                                                                </asp:DropDownList>
                                                                            </ContentTemplate>
                                                                               </asp:UpdatePanel>

                                                                    </td>
                                                                       
                                                                    
                                                                </tr>
                                                                <tr>
                                                                    <td class="tdRight"><asp:Label ID="lbItemDescription" runat="server" Text="Item Description" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label> </td>
                                                                    <td colspan="4">
                                                                        <asp:TextBox ID="txtItemDescription" TextMode="MultiLine" Width="98%" runat="server"></asp:TextBox>
                 <%--                                                        <asp:RequiredFieldValidator ID="rfvtxtItemDescription" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtItemDescription"
                                                                                Display="Dynamic" ErrorMessage="Description is required!" Enabled="False"
                                                                                ValidationGroup="Items">*</asp:RequiredFieldValidator>--%>
                                                                          <asp:RequiredFieldValidator ID="rfvtxtItemDescription" runat="server" ControlToValidate="txtItemDescription" ErrorMessage="Description is required." Text="*" ValidationGroup="Items"></asp:RequiredFieldValidator>
                                                                    </td>
                                                                </tr>
                                                                <tr>

                                                                   <td class="tdRight"><asp:Label ID="lbQuantity" runat="server" Text="Quantity" Font-Bold="false" Font-Size="12px" ForeColor="#007dc5"></asp:Label> </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtQuantity" Style="text-align: right;" runat="server"></asp:TextBox>
                                                                        <asp:FilteredTextBoxExtender ID="ftbQuantity" runat="server" ValidChars="1234567890" TargetControlID="txtQuantity"></asp:FilteredTextBoxExtender>
                                                                        <%--<asp:RequiredFieldValidator ID="rfvQuantity" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="True" ControlToValidate="txtQuantity"
                                                                                Display="Dynamic" ErrorMessage="Description is required!" Enabled="False"
                                                                                ValidationGroup="Items">*</asp:RequiredFieldValidator>--%>
                                                                         <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Quantity is required." Text="*" ValidationGroup="Items"></asp:RequiredFieldValidator>
                                                                    </td>
                                                                      <td class="tdRight">
                                                                        <asp:Label ID="lblSequenceNo" runat="server" Text="Sequence No." Visible="false"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSequenceNo"  Style="text-align: right;" runat="server" Visible="false"></asp:TextBox>
                                                                        <asp:FilteredTextBoxExtender ID="ftbSequenceNo" runat="server" ValidChars="1234567890" TargetControlID="txtSequenceNo"></asp:FilteredTextBoxExtender>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                  
                                                                </tr>
                                                            </table>
                                                            <table align="Center">
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="btnPriceSave" runat="server" CausesValidation="true" ValidationGroup="Items" OnClick="btnPriceSave_Click" Text="Save" />
                                                                        <asp:Button ID="btnPriceCancel" CausesValidation="false" OnClick="btnPriceCancel_Click" runat="server" Text="Cancel" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <div style="overflow-y: auto;height: 273px;">
                                                                   <asp:GridView ID="gvQuestionItemDetail" runat="server" DataKeyNames="RFQ_ITEM_DETAIL_ID" OnRowCommand="gvQuestionItemDetail_RowCommand"
                                                                OnRowDeleting="gvQuestionItemDetail_RowDeleting" AutoGenerateColumns="false" AutoGenerateSelectButton="false" EmptyDataText="No Data Found!">
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lblSelectQuestionItemDetail" runat="server" CommandName="Select" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" Text="Edit"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton Text="Delete" ID="lblDeleteQuestionItemDetail" runat="server" CommandName="Delete" CausesValidation="false" OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                                                            <%--                   <a href='<%# "../../RFQ/Transaction/RFQ.aspx"%>'
                                    
                                    target="_parent">Delete</a>
                                                                    <asp:LinkButton ID="lblDeleteQuestionItemDetail" Text="Delete" runat="server" CommandName="Delete"
                                                                        ValidationGroup="Question"></asp:LinkButton>--%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                     <asp:BoundField HeaderText="Sequence No." DataField="Sequence_No" DataFormatString="{0:###,##0.##}" />
                                                                    <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                                                                  
                                                                    <asp:BoundField HeaderText="Item Description" DataField="Item_Description" />
                                                                    <%--<asp:BoundField HeaderText="Units Of Measurement" Visible="false" DataField="Units_Of_Measurement" />--%>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:Label Style="display: none;" Text='<%#Eval("Units_Of_Measurement")%>' ID="lblUnitMeasurment" runat="server">  </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--<asp:BoundField  HeaderText="Quantity" DataField="Quantity" DataFormatString="{0:###,##0.##}" />--%>
                                                                    
                                                                
                                                                      
                                                                    <asp:TemplateField HeaderText="Quantity">
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField ID="hdnQuantity" runat="server" Value='<%# Convert.ToDecimal(Eval("Quantity")).ToString("###,##0.##")%>' />
                                                                            <%# String.Format("{0}", Convert.ToDecimal(Eval("Quantity")).ToString("###,##0.##"))%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                        <asp:BoundField HeaderText="UoM" DataField="Measurment_Type_Name"  />


                                                                   
                                                                </Columns>
                                                            </asp:GridView>
                                                            </div>
                                                         
                                                        </div>
                                                        <div id="dvGen" runat="server" style="height: 275px;overflow-y: auto;">
                                                            <asp:GridView ID="gvCommercialQuestion" runat="server" Width="100%" DataKeyNames="RFQ_Question_Detail_ID"
                                                                EmptyDataText="No Data Found!" ShowFooter="True" AutoGenerateColumns="false"
                                                                AutoGenerateSelectButton="false"
                                                                OnRowCommand="gvCommercialQuestion_RowCommand" OnRowDeleting="gvCommercialQuestion_RowDeleting"
                                                                OnRowEditing="gvCommercialQuestion_RowEditing"
                                                                OnRowUpdating="gvCommercialQuestion_RowUpdating"
                                                                OnRowCancelingEdit="gvCommercialQuestion_RowCancelingEdit">
                                                                <Columns>
                                                                    <asp:CommandField ShowEditButton="True" ValidationGroup="Question"></asp:CommandField>
                                                                    <asp:TemplateField>
                                                                        <FooterTemplate>
                                                                            <asp:LinkButton ID="btnCommercialQuestionDetailAdd" Text="Add" runat="server" CommandName="Add"
                                                                                ValidationGroup="Question"></asp:LinkButton>
                                                                        </FooterTemplate>
                                                                        <ItemTemplate>

                                                                            <asp:LinkButton Text="Delete" ID="btnCommercialQuestionDetailDel" runat="server" CommandName="Delete" ValidationGroup="Question" OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--<asp:TemplateField HeaderText="ID">
                                                                        <ItemTemplate>
                                                                            <%#Eval("RFQ_Question_Detail_ID")%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>
                                                                    <asp:TemplateField ItemStyle-Width="170px" HeaderText="Sequence No.">
                                                                        <EditItemTemplate>
                                                                            <asp:TextBox ID="txtCommercialQuestion_SequenceNoEdit" Style="text-align: right; width: 42%;" SkinID="small-textbox" runat="server" Text='<%#Eval("Sequence_No")%>'></asp:TextBox>
                                                                            <asp:FilteredTextBoxExtender ID="ftbCommercialQuestion_SequenceNoEdit" runat="server" ValidChars="123456790" TargetControlID="txtCommercialQuestion_SequenceNoEdit"></asp:FilteredTextBoxExtender>
                                                                            <asp:RequiredFieldValidator ID="rfvCommercialQuestion_SequenceNoEdit" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestion_SequenceNoEdit"
                                                                                Display="Dynamic" ErrorMessage="Sequence No. is required." Enabled="False"
                                                                                ValidationGroup="Question">
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CompareValidator ID="cvCommercialQuestion_SequenceNoEdit" runat="server"
                                                                                ControlToValidate="txtCommercialQuestion_SequenceNoEdit" ErrorMessage="Must be &gt; 0"
                                                                                Operator="GreaterThan" Type="Integer"
                                                                                ValueToCompare="0" Enabled="false" ValidationGroup="Question" />
                                                                        </EditItemTemplate>
                                                                        <ItemTemplate>
                                                                            <%#Eval("Sequence_No")%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Question">
                                                                        <EditItemTemplate>
                                                                            <asp:TextBox ID="txtCommercialQuestionEdit" SkinID="small-textbox" Style="width: 98%;" runat="server" Text='<%#Eval("Question")%>'></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="rfvCommercialQuestionEdit" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestionEdit"
                                                                                Display="Dynamic" ErrorMessage="Question is required." Enabled="False"
                                                                                ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                        </EditItemTemplate>
                                                                        <FooterTemplate>
                                                                            <asp:TextBox ID="txtCommercialQuestionAdd" runat="server" MaxLength="300" Style="width: 100%;" SkinID="small-textbox"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="rfvCommercialQuestionAdd" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestionAdd"
                                                                                Display="Dynamic" ErrorMessage="Question is required." Enabled="False"
                                                                                ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                        </FooterTemplate>
                                                                        <ItemTemplate>
                                                                            <%#Eval("Question")%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Question Description">
                                                                        <EditItemTemplate>
                                                                            <asp:TextBox ID="txtCommercialQuestion_DescriptionEdit" SkinID="small-textbox" Style="width: 98%;" runat="server" Text='<%#Eval("Question_Description")%>'></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="rfvCommercialQuestion_DescriptionEdit" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestion_DescriptionEdit"
                                                                                Display="Dynamic" ErrorMessage="Question Description is required." Enabled="False"
                                                                                ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                        </EditItemTemplate>
                                                                        <FooterTemplate>
                                                                            <asp:TextBox ID="txtCommercialQuestion_DescriptionAdd" runat="server" Style="width: 100%;" SkinID="small-textbox"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="rfvCommercialQuestion_DescriptionAdd" runat="server" EnableViewState="False"
                                                                                CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestion_DescriptionAdd"
                                                                                Display="Dynamic" ErrorMessage="Question Description is required." Enabled="False"
                                                                                ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                        </FooterTemplate>
                                                                        <ItemTemplate>
                                                                            <%#Eval("Question_Description")%>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                        <br />
                                                        <br />
                                                    </div>
                                                </asp:Panel>

                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>

                                    </asp:Panel>
                      
                       <%--   </div>--%>

                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="EmailRecepiant" HeaderText="Email Recipient">
                        <ContentTemplate>
                            <div id="Email">
                                <table style="padding-left: 87px;">
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>


                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="uplitEmployeeEmail" runat="server">
                                                <ContentTemplate>
                                                    <asp:Literal ID="litEmployeeEmail" runat="server" Text="Employee"></asp:Literal>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="upEmployeeEmail" runat="server">
                                                <ContentTemplate>
                                                    <asp:HiddenField ID="hdnEmployeeEmailID" ClientIDMode="Static" runat="server" />
                                                    <asp:TextBox ID="txtEmail" placeholder="Enter Employee" runat="server"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="aceEmail" TargetControlID="txtEmail" ServiceMethod="GetEmployeesEmailList"
                                                        CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="true"
                                                        MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" OnClientItemSelected="IAmSelectedEmployeeEmailID"
                                                        CompletionSetCount="30" runat="server" UseContextKey="false">
                                                    </asp:AutoCompleteExtender>
                                                    <div id="AutoCompleteMyElement">
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>

                                </table>
                                <table>
                                    <tr>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblemailerror" runat="server" CssClass="error"></asp:Label>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>

                                <table style="width: 100%; text-align: center">

                                    <tr>
                                        <td colspan="4">
                                            <asp:UpdatePanel ID="upEmployeeEmailSave" runat="server">
                                                <ContentTemplate>
                                                    <asp:Button ID="btnEmployeeEmailSave" runat="server" CausesValidation="False" OnClick="btnEmployeeEmailSave_Click" Text="Save" CssClass="button"></asp:Button>
                                                    <asp:Button ID="btnEmployeeEmailEdit" runat="server" OnClick="btnEmployeeEmailEdit_Click" Text="Add / Delete" CssClass="button"></asp:Button>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                                <div>
                                    <asp:UpdatePanel ID="upGrid" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="gvEmployeeEmail" SkinID="WithOutPaging" OnRowCommand="gvEmployeeEmail_RowCommand" DataKeyNames="RFQ_Recipient_ID" runat="server" EmptyDataText="No Data Found!">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lblDeleteEmployeeEmail" runat="server" Text="Delete" CommandName="DeleteRow" CausesValidation="false" CommandArgument='<%# Eval("RFQ_Recipient_ID")%>' OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Employee ID" DataField="Employee_ID" />
                                                    <asp:BoundField HeaderText="Employee Name" DataField="EmployeeName" />
                                                    <asp:BoundField HeaderText="Designation" DataField="Designation" />
                                                     <asp:BoundField HeaderText="Department" DataField="Department" />
                                                    <asp:BoundField HeaderText="Mobile No." DataField="Mobile_No" />
                                                    <asp:BoundField HeaderText="Email" DataField="Email" />
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="Attach" HeaderText="Attachment">
                        <ContentTemplate>
                            <div id="Attachment">
                                <table style="width: 100%">
                                    <tr>
                                        <td colspan="15" style="text-align: center">
                                            <%--<asp:UpdatePanel ID="updas" runat="server" >
                                        <ContentTemplate>
                                            <asp:Button ID="btnEditAttachment" OnClientClick="hideBuyerAttachmentColumn(this)" runat="server" Text="Edit" />
                                            
                                        </ContentTemplate>
                                    </asp:UpdatePanel>--%>
                                            <input type="button" runat="server" class="button" value="Add / Delete" id="btnEditAttachment" onclick="hideBuyerAttachmentColumn(this)" />
                                        </td>
                                    </tr>
                                </table>

                                <asp:Label ID="Label1" runat="server" Font-Size="12px" ForeColor="#00a5de" Text="Visible only to Buyers"></asp:Label>
                                <asp:GridView ID="gvAttachmentDetail" ClientIDMode="Static" runat="server" Width="100%" EmptyDataText=""
                                    ShowFooter="true" DataKeyNames="RFQ_Attach_Detail_ID" AutoGenerateColumns="false"
                                    AutoGenerateSelectButton="false" OnRowCommand="gvAttachmentDetail_RowCommand"
                                    OnRowDeleting="gvAttachmentDetail_RowDeleting">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-CssClass="displaynone" HeaderStyle-CssClass="displaynone" FooterStyle-CssClass="displaynone">
                                            <FooterTemplate>
                                                <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add"
                                                    ValidationGroup="Attachment" CausesValidation="false"></asp:LinkButton>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnAttachmentDel" Text="Delete" runat="server" CommandName="Delete"
                                                    ValidationGroup="Attachment" CausesValidation="false" OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>


                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ID" Visible="false">
                                            <ItemTemplate>
                                                <%#Eval("RFQ_Attach_Detail_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment">

                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuAttachmentAdd" runat="server" />
                                                <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment is required." Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../../RFQAttachment/Buyer/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                                    Target="_blank">View</asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                                <asp:Label ID="Label2" runat="server" Font-Size="12px" ForeColor="#00a5de" Text="Visible to Suppliers"></asp:Label>
                                <asp:GridView ID="gvSupplierAttachmentDetail" ClientIDMode="Static" runat="server" Width="100%" EmptyDataText=""
                                    ShowFooter="true" DataKeyNames="RFQ_Attach_Detail_ID" AutoGenerateColumns="false"
                                    AutoGenerateSelectButton="false" OnRowCommand="gvSupplierAttachmentDetail_RowCommand"
                                    OnRowDeleting="gvSupplierAttachmentDetail_RowDeleting">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-CssClass="displaynone" HeaderStyle-CssClass="displaynone" FooterStyle-CssClass="displaynone">
                                            <FooterTemplate>
                                                <asp:LinkButton ID="btnSupplierAttachmentAdd" CausesValidation="false" Text="Add" runat="server" CommandName="Add"
                                                    ValidationGroup="Attachment"></asp:LinkButton>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnSupplierAttachmentDel" Text="Delete" runat="server" CommandName="Delete"
                                                    ValidationGroup="Attachment" CausesValidation="false" OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ID" Visible="false">
                                            <ItemTemplate>
                                                <%#Eval("RFQ_Attach_Detail_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment">
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuSupplierAttachmentAdd" runat="server" />
                                                <asp:RequiredFieldValidator ID="rfvSupplierAttachmentAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="fuSupplierAttachmentAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment is required." Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hlSupplierAttachmentView" runat="server" NavigateUrl='<%#"../../RFQAttachment/Supplier/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                                    Target="_blank">View</asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="liSupplier" HeaderText="Supplier">
                        <ContentTemplate>
                            <div id="dvSupplier" runat="server" clientidmode="Static">
                                <table style="padding-left: 87px;">
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td class="tdLeft" colspan="2">
                                            <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                                                <ContentTemplate>
                                                    <asp:Literal ID="litSupplier" runat="server" Text="Supplier"></asp:Literal>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">
                                            <asp:UpdatePanel ID="upSupplier" runat="server">
                                                <ContentTemplate>
                                                    <asp:HiddenField ID="hdnSupplierID" ClientIDMode="Static" runat="server" />
                                                    <asp:TextBox ID="txtSupplier" placeholder="Enter Supplier" runat="server"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="aceSupplier" TargetControlID="txtSupplier" ServiceMethod="GetSupplierList"
                                                        CompletionListElementID="AutoCompleteMyElement1" CompletionInterval="0" EnableCaching="true"
                                                        MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" OnClientItemSelected="IAmSelectedSupplierID"
                                                        CompletionSetCount="30" runat="server" UseContextKey="false">
                                                    </asp:AutoCompleteExtender>
                                                    <div id="AutoCompleteMyElement1">
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                                <table style="width: 100%; text-align: center">
                                    <tr>
                                        <td colspan="4">
                                            <asp:UpdatePanel ID="upSupplierSave" runat="server">
                                                <ContentTemplate>
                                                    <asp:Button ID="btnSupplierSave" AccessKey="S" runat="server" CausesValidation="False" OnClick="btnSupplierSave_Click" Text="Save" CssClass="button"></asp:Button>
                                                    <asp:Button ID="btnSupplierEdit" runat="server" OnClick="btnSupplierEdit_Click" Text="Add / Delete" CssClass="button"></asp:Button>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                                <div>
                                    <asp:UpdatePanel ID="upgvSupplier" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="gvSupplier" SkinID="WithOutPaging" OnRowCommand="gvSupplier_RowCommand" DataKeyNames="RFQ_Supplier_Detail_ID" runat="server" EmptyDataText="No Data Found!">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:LinkButton Text="Delete" ID="lblDeleteSupplier" runat="server" CommandName="DeleteRow" CausesValidation="false" CommandArgument='<%# Eval("RFQ_Supplier_Detail_ID")%>' OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Supplier ID" DataField="Supplier_ID" />
                                                    <asp:BoundField HeaderText="Supplier Name" DataField="Supplier_Name" />
                                                    <asp:BoundField HeaderText="Contact Person" DataField="Contact_Person" />
                                                    <asp:BoundField HeaderText="Mobile No." DataField="Mobile_No" />
                                                    <asp:BoundField HeaderText="Email" DataField="Email" />
                                                    <asp:BoundField HeaderText="City" DataField="City_Name" />

                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="liResponse" Visible="false" HeaderText="Response">
                        <ContentTemplate>


                            <div id="dvResponse" runat="server" clientidmode="Static" visible="false">
                                <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                    <ContentTemplate>
                                            

                                        <div id="divQualificationResponse" visible="false" runat="server">
                                            <ajaxToolkit:CollapsiblePanelExtender ID="cpeQualificationResponse" runat="server" CollapseControlID="pnAddtionalHeaderQualificationResponse"
                                                ExpandControlID="pnAddtionalHeaderQualificationResponse" TargetControlID="pnAdditional1QualificationResponse"
                                                ImageControlID="imgAdditional1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                            </ajaxToolkit:CollapsiblePanelExtender>
                                            <asp:Panel ID="pnAddtionalHeaderQualificationResponse" runat="server" CssClass="collapsible-header">
                                                <p class="p" style="cursor: pointer;">
                                                    <asp:Image ID="imgAdditional1" runat="server" ImageAlign="AbsMiddle" />
                                                    <b><u>Qualification
                                                    </u></b>
                                                </p>
                                            </asp:Panel>
                                            <asp:Panel ID="pnAdditional1QualificationResponse" runat="server">
                                                <asp:Button ID="btnQualificationEditResponse" OnClick="btnQualificationEditResponse_Click" runat="server" Text="Edit Response"></asp:Button>
                                                <br />
                                                <br />
                                                <asp:Repeater ID="repSupplierQualificationResponse" runat="server">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                        <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value="False" />
                                                        <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                        <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                        <asp:GridView ID="gvSupplierQualificationResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                                            AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                                            <Columns>
                                                                <asp:BoundField DataField="Question" HeaderText="Question" />
                                                                <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                                                <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                                                <asp:BoundField DataField="Response" HeaderText="Response" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </asp:Panel>
                                        </div>
                                        <div id="divTechnicalResponse" visible="false" runat="server">
                                            <ajaxToolkit:CollapsiblePanelExtender ID="cpeTechnicalResponse" runat="server" CollapseControlID="pnAddtionalHeaderTechnicalResponse"
                                                ExpandControlID="pnAddtionalHeaderTechnicalResponse" TargetControlID="pnAdditional1TechnicalResponse"
                                                ImageControlID="imgAdditional2" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                            </ajaxToolkit:CollapsiblePanelExtender>
                                            <asp:Panel ID="pnAddtionalHeaderTechnicalResponse" runat="server" CssClass="collapsible-header">
                                                <p class="p" style="cursor: pointer;">
                                                    <asp:Image ID="imgAdditional2" runat="server" ImageAlign="AbsMiddle" />
                                                    <b><u>Technical Envelope
                                                    </u></b>
                                                </p>
                                            </asp:Panel>
                                            <asp:Panel ID="pnAdditional1TechnicalResponse" runat="server">
                                                 <table style="width: 100%; text-align: center">
                                                <tr>
                                                    <td colspan="4">
                                                        <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                                            <ContentTemplate>
                                                                
                                                                   <asp:Button ID="btnTechnicalEditResponse" OnClick="btnTechnicalEditResponse_Click" runat="server" Text="Edit Technical Response"></asp:Button>
                                                               
                                                                
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                             
                                                <br />
                                                <br />
                                                <asp:Repeater ID="repSupplierTechnicalResponse" runat="server">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                        <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value="False" />
                                                        <%--<asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                        <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>--%>
                                                         <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                                       <%--p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />--%>
                                                          <div style="height:200px; overflow-y:auto;">
                                                                 <asp:GridView ID="gvSupplierTechnicalResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                                            AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                                            <Columns>
                                                                <asp:BoundField DataField="Question" HeaderText="Question" />
                                                                <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                                                <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                                                <asp:BoundField DataField="Response" HeaderText="Response" />
                                                            </Columns>
                                                        </asp:GridView>
                                                              </div>
                                                       <div id="Attachment">
                       
            </div>

                                                    </ItemTemplate>
                                                </asp:Repeater>
                                                   <asp:GridView ID="gvSupplierAttachmentTechnicalResponse" runat="server" Width="100%" EmptyDataText="" 
                            ShowFooter="true" DataKeyNames="RFQ_Supplier_Attachment_Detail_ID" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false">
                            <Columns>
                             
                                <asp:TemplateField HeaderText="ID" Visible="false">
                                    <ItemTemplate>
                                        <%#Eval("RFQ_Supplier_Attachment_Detail_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Attachment">
                                    <FooterTemplate>
                                        <%--<asp:FileUpload ID="fuAttachmentAdd" runat="server" />--%>
                                       <%-- <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                            CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>--%>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"/RFQAttachment/SupplierAttachment/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                            Target="_blank">View</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>

                                <asp:TemplateField HeaderText="Attachment Comments">
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtAttachmentCommentsAdd"  runat="server" />
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <%#Eval("Comments")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                        <div id="divCommercialResponse" runat="server" visible="false">
                                            <ajaxToolkit:CollapsiblePanelExtender ID="cpeCommercialResponse" runat="server" CollapseControlID="pnAddtionalHeaderCommercialResponse"
                                                ExpandControlID="pnAddtionalHeaderCommercialResponse" TargetControlID="pnAdditional1CommercialResponse"
                                                ImageControlID="imgCommercialResponse" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                            </ajaxToolkit:CollapsiblePanelExtender>
                                            <asp:Panel ID="pnAddtionalHeaderCommercialResponse" runat="server" CssClass="collapsible-header">
                                                <p class="p" style="cursor: pointer;">
                                                    <asp:Image ID="imgCommercialResponse" runat="server" ImageAlign="AbsMiddle" />
                                                    <b><u>Commercial Envelope
                                                    </u></b>
                                                </p>
                                            </asp:Panel>
                                          
                                            <asp:Panel ID="pnAdditional1CommercialResponse" runat="server">
                                                  <table style="width: 100%; text-align: center">
                                                <tr>
                                                    <td colspan="4">
                                                        <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                                            <ContentTemplate>
                                                                <asp:Button ID="btnCreateResponse" runat="server" Text="CreateResponse" OnClick="btnCreateResponse_Click" />
                                                                <asp:Button ID="btnCommercialEditResponse" OnClick="btnCommercialEditResponse_Click" runat="server" Text="Edit Commercial Response"></asp:Button>
                                                               
                                                                
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                                <br />
                                                <br />
                                                <asp:Repeater ID="repSupplierCommercialResponse" runat="server">
                                                    <ItemTemplate>
                                                       
                                                           <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                        <asp:HiddenField runat="server" ID="hdnIsPriceSection" Value='<%# Eval("IsPriceSection").ToString() %>' />
                                                        <%--<asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                        <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>--%>
                                                   <b id="ddd" runat="server"><%# Eval("Sequence_No").ToString() %><%# ". " %><%# Eval("Section_Title").ToString() %><%# "  (" %><%# Eval("Section_Type").ToString() %><%# ") " %></b>
                                                   
                                                           <asp:GridView ID="gvSupplierCommercialResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                                            AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                                            <Columns>
                                                                <asp:BoundField DataField="Question" HeaderText="Question" />
                                                                <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                                                <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                                                <asp:BoundField DataField="Response" HeaderText="Response" />
                                                            </Columns>
                                                        </asp:GridView>
                                                 
                                                         
                                                      
                                                       
                                                     <div style="height:200px; overflow-y:auto;">
                                                        <asp:GridView ID="gvSupplierCommercialItemResponse" ShowFooter="true" Visible="false" runat="server" Width="100%" EmptyDataText="No Data Found!" AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                                            <Columns>
                                                                
                                                                <asp:BoundField DataField="Sequence_No" HeaderText="Sequence No." />
                                                                <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                                                                <asp:BoundField DataField="Item_Description" HeaderText="Item Description" />
                                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,##0.##}" />
                                                                <asp:BoundField DataField="Units_Of_Measurement" HeaderText="UoM" />
                                                                
                                                                <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" DataFormatString="{0:###,##0.##}" />

                                                                <asp:BoundField DataField="Alternate_price" HeaderText="Alternate Price" DataFormatString="{0:###,##0.##}" />
                                                                <asp:BoundField DataField="Additional_Cost" HeaderText="Additional Cost" DataFormatString="{0:###,##0.##}" />
                                                                <asp:BoundField DataField="totalPrice" HeaderText="Total" DataFormatString="{0:###,##0.##}" />
                                                                <asp:BoundField DataField="Remarks" HeaderText="Comments" />
                                                                
                                                            </Columns>
                                                             

                                                        </asp:GridView>
                                                     </div>
                                                       
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                                 <asp:GridView ID="gvSupplierAttachmentCommercialResponse" runat="server" Width="100%" EmptyDataText="" 
                            ShowFooter="true" DataKeyNames="RFQ_Supplier_Attachment_Detail_ID" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" >
                            <Columns>
                             
                                <asp:TemplateField HeaderText="ID" Visible="false">
                                    <ItemTemplate>
                                        <%#Eval("RFQ_Supplier_Attachment_Detail_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Attachment">
                                    <FooterTemplate>
                                        <%--<asp:FileUpload ID="fuAttachmentAdd" runat="server" />--%>
                                    <%--    <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                            CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>--%>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"/RFQAttachment/SupplierAttachment/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                            Target="_blank">View</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>

                                <asp:TemplateField HeaderText="Attachment Comments">
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtAttachmentCommentsAdd"  runat="server" />
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <%#Eval("Comments")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                          <table style="width: 100%; text-align: center">
                                                <tr>
                                                    <td colspan="4">
                                                        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                                            <ContentTemplate>
                                                            <asp:Button ID="btnSubmitBid" Text="Submit Bid" runat="server"  OnClientClick="javascript:return confirm('Are you sure you want to submit the Bid?');" OnClick="btnSubmitBid_Click" />     
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <%-- <ajaxToolkit:TabPanel runat="server" ID="liPublish" HeaderText="Publish">
                        <ContentTemplate>
                            <div id="dvPublish" runat="server" clientidmode="Static">

                                <asp:UpdatePanel ID="upPublish" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvPublish" runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier" />
                                                <asp:BoundField DataField="Response_Date" HeaderText="Response Date" />
                                                <asp:BoundField DataField="ResponseStatus" HeaderText="Response Status" />
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>--%>
                    <ajaxToolkit:TabPanel runat="server" ID="liEvalution" HeaderText="Response">
                        <ContentTemplate>
                            <div id="dvEvalution" runat="server" clientidmode="Static">
                                <table>
                                    <tr>
                                        <td>Suppliers Invited:
                                        </td>
                                        <br />
                                        <td>
                                            <asp:Literal ID="litSupplierInvite" runat="server"></asp:Literal>
                                        </td>
                                        <td>Responses Received:
                                        </td>
                                        <td>
                                            <asp:Literal ID="litResponseReceived" runat="server"></asp:Literal>
                                        </td>
                                    </tr>
                                </table>
                                <table align="center">
                                    <tr>
                                        <td>
                                             <asp:HiddenField ID="hdnIs_Freeze" runat="server" />
                               
                               
                                        </td>
                                    </tr>
                                </table>
                               
                                <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                    <ContentTemplate>

                                        <asp:GridView ID="gvSupplierResponse" runat="server" AutoGenerateColumns="false" OnRowCommand="gvSupplierResponse_RowCommand" OnRowDataBound="gvSupplierResponse_RowDataBound" DataKeyNames="Supplier_ID" AutoGenerateSelectButton="false">
                                            <Columns>
                                                <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier" />
                                                <asp:BoundField DataField="ResponseStatus" HeaderText="Response Status" />
                                                <asp:BoundField DataField="Response_Date" HeaderText="Response Date" />
                                                  <asp:TemplateField HeaderText="Technical Response">
                                                    <ItemTemplate>
                                                       
                                                        <asp:Button  ID="btnTechnicalResponse" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="TechnicalOpenResponse" Text="View" />
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Commercial Response">
                                                    <ItemTemplate>
                                                        <asp:Button Visible="false" ID="btnQualificationResponse" runat="server" Text="Qualification Envelop Response" />
                                                     
                                                        <asp:Button ID="btnCommercialResponse" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="CommericalOpenResponse" Text="View" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                
                                                <asp:TemplateField HeaderText="Reminder">
                                                    <ItemTemplate>

                                                        <asp:Button ID="btnReminder" runat="server" OnClientClick="return ReminderConfirmation(this);" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Reminder" Text="Send" />
                                                        
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                        <ajaxToolkit:TabPanel runat="server" ID="liAward" HeaderText="Award">
                        <ContentTemplate>
                            <div id="dvAward" runat="server" clientidmode="Static">
                                <table align="center">
                                    <tr>
                                        <td>Supplier to Award:
                                        </td>
                                        <br />
                                        <td>
                                          <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                         <ContentTemplate>
                                            <asp:DropDownList ID="ddlAwardSuppliername" runat="server"></asp:DropDownList>
                                        </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                         <td>
                                             <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                                         <ContentTemplate>
                                             <asp:Button ID="btnAward" runat="server"  style="width:100px;" Text="Award" OnClick="btnAward_Click" OnClientClick="javascript:return confirm('Are you sure, you want to Award?')"  />
                             
                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td>
                                             <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                         <ContentTemplate>
                                             <asp:Button ID="btnCancelAward" runat="server" autopostback="false" style="width:100px;" Text="Cancel Award" OnClick="btnCancelAward_Click" OnClientClick="javascript:return confirm('Are you sure, you want to Cancel Award?')"  />
                             
                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                  <br />
                                <%--  
                                <table align="center">
                                    <tr>
                                      
                                    </tr>
                                </table>--%>
                              
                                <asp:UpdatePanel ID="UpdatePanel30" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>

                                        <asp:GridView ID="gvAward" runat="server" OnRowDataBound="gvAward_RowDataBound"  DataKeyNames="RFQ_ITEM_DETAIL_ID" ShowFooter="true" AutoGenerateColumns="false" >
                                            <Columns>
                                               <asp:TemplateField HeaderText="Award" >
                                                   <HeaderTemplate>
                                                           <asp:CheckBox ID="checkAll" runat="server" Text="Award" onclick = "checkAll(this);" />
                                               
                                                       
                                                     
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                    
                            <asp:CheckBox ID="chk" runat="server"></asp:checkbox>
                                                         
                                                    </ItemTemplate>
                                                         </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cancel Award">
                                                     <HeaderTemplate>
                                                           <asp:CheckBox ID="checkAllCancel" runat="server" Text="Cancel Award" onclick = "checkAllCancel(this);" />
                                               
                                                       
                                                     
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                   
                                                    <asp:CheckBox ID="chkCancel" style="display:none;" runat="server"></asp:checkbox>
                                                         </ItemTemplate>

                                                </asp:TemplateField>
                                                 <%--<asp:BoundField DataField="minvas"  HeaderText="minvas" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol"  />--%>
                                            </Columns>
                                                <FooterStyle  BorderColor="White" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="li1" Visible="false" HeaderText="Evalution">
                        <ContentTemplate>
                            <div id="Div1" runat="server" clientidmode="Static">
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                <asp:Button ID="Button1" Visible="false" runat="server" Text="Freeze Envelop" OnClick="btnFreezeEnvelop_Click" />
                                <asp:Button ID="Button2" Visible="false" runat="server" Text="Comparative Statement" OnClick="btnSenarioAnalysis_Click" />
                                <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                                    <ContentTemplate>

                                        <asp:GridView ID="GridView1" runat="server" Width="100%" AutoGenerateColumns="false" OnRowCommand="gvSupplierResponse_RowCommand" OnRowDataBound="gvSupplierResponse_RowDataBound" DataKeyNames="Supplier_ID" AutoGenerateSelectButton="false">
                                            <Columns>
                                                <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier" />
                                                <asp:TemplateField HeaderText="Response">
                                                    <ItemTemplate>
                                                        <asp:Button Visible="false" ID="btnQualificationResponse" runat="server" Text="Qualification Envelop Response" />
                                                        <asp:Button Visible="false" ID="btnTechnicalResponse" runat="server" Text="Technical Envelop Response" />
                                                        <asp:Button ID="btnCommercialResponse" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="CommericalOpenResponse" Text="Commercial Envelop Response" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </div>
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>

                   
                   
                </asp:TabContainer>
            </td>
        </tr>
    </table>
    <script type="text/javascript">
        //function ConfirmAward(objMsg) {
        //    if (confirm(objMsg)) {
        //        alert("execute code.");
        //        return true;
        //    }
        //    else
        //        return false;
        //}

   <%--     function SetActiveTab(index) {
            var tabContainer = $get('<%=TabContainer1.ClientID%>');
            tabContainer.control.set_activeTabIndex(index);
        }--%>
        //////function user(Obj) {

        //////    var row = Obj.parentNode.parentNode;
        //////    var rowIndex = row.rowIndex - 1;
        //////    var suppliername = row.cells[0].innerHTML;
        //////    alert(suppliername);
        //////    if (Obj.checked == true) {
        //////        var suppliername  = Text;
        //////    }

        //////}
        
        function checkAllCancel(Checkbox) {
          

            var grdCheckBox = document.getElementById("<%=gvAward.ClientID %>");
            for (i = 0; i < grdCheckBox.rows.length; i++) {
                // grdCheckBox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
               

                    grdCheckBox.rows[i].cells[1].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;


            }

//            var GridView = objRef.parentNode.parentNode.parentNode;
//            var inputList = GridView.getElementsByTagName("input");
//            for (var i = 1; i < inputList.length; i++) {
//                //Get the Cell To find out ColumnIndex
//                var row = inputList[i].parentNode.parentNode;
//                //var getselectedvalue = row.cells[1]
//                //getselectedvalue.checked = true 
//                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
//                    if (objRef.checked) {
            
//                        if (inputList.rows[i].cells = 1) {
//                            inputList[i].checked = true;
//                        }
////} 

//                    } 
//                }


//            }


           
        }
        function checkAll(Checkbox) {
            //get reference of GridView control
            var grdCheckBox = document.getElementById("<%=gvAward.ClientID %>");
            for (i = 0; i < grdCheckBox.rows.length; i++) {
               // grdCheckBox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
                if (grdCheckBox.rows[i].cells[0].getElementsByTagName("INPUT")[0].disabled == false) {
                    
                    grdCheckBox.rows[i].cells[0].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
                }
               
            }
        
            //var GridView = objRef.parentNode.parentNode.parentNode;
            //var inputList = GridView.getElementsByTagName("input");
            //for (var i = 0; i < inputList.length; i++) {
            //    //Get the Cell To find out ColumnIndex
            //    var row = inputList[i].parentNode.parentNode;
            //    if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
            //        if (objRef.checked) {
            //            //If the header checkbox is checked
            //            //check all checkboxes
            //            //and highlight all rows
            //            ///nad row.style.backgroundColor = "aqua";
            //            if (inputList[i] = 1)
            //            {
            //                inputList[i].checked = true;
            //            }
                          

                        
                        
            //        }
            //        else {
            //            //If the header checkbox is checked
            //            //uncheck all checkboxes
            //            //and change rowcolor back to original 
            //            //if (row.rowIndex % 2 == 0) {
            //            //    //Alternating Row Color
            //            //  ///nad  row.style.backgroundColor = "#C2D69B";
            //            //}
            //            //else {
            //            //   ///nad row.style.backgroundColor = "white";
            //            //}
                      
            //            if (inputList[i].disabled == false)
            //            {
            //                inputList[i].checked = false;

            //            }
                       
            //        }
            //    }
            //}
        }
        function SetActiveTab(tabControl, tabNumber) {
            var ctrl = $find(tabControl);
            ctrl.set_activeTab(ctrl.get_tabs()[tabNumber]);
        }


        function changeTab() {
            $("#ctl00_BodyContentPlaceHolder_TabContainerMyRFQ_liEvalution_tab").removeClass("ajax__tab_active")
            $("#ctl00_BodyContentPlaceHolder_TabContainerMyRFQ_RFQSetting_tab").addClass("ajax__tab_active")
            $("#ctl00_BodyContentPlaceHolder_TabContainerMyRFQ_liEvalution").css("visibility", "hidden")
            $("#ctl00_BodyContentPlaceHolder_TabContainerMyRFQ_RFQSetting").css("visibility", "visible");
        }
        function SelectedRFQID(RFQID) {
            $("#<%=txthdnRFQID.ClientID%>").val(RFQID);
         }

         function RFQcancelClick() {
             $find('RFQCloneBehavior').hide();
         }
        function AwardConfirmation(Obj) {
            var row = Obj.parentNode.parentNode;
            var rowIndex = row.rowIndex - 1;
            var suppliername = row.cells[0].innerHTML;



            if (confirm("Are you sure, you want to award to the supplier: " + suppliername + " ? "))
                return true;
            else
                return false;
        }

        CancelConfirmation
        function CancelConfirmation(Obj) {
            var row = Obj.parentNode.parentNode;
            var rowIndex = row.rowIndex - 1;
           



            if (confirm("Are you sure, you want to cancel the award? "))
                return true;
            else
                return false;
        }
        function IAmSelectedEmployeeEmailID(source, eventArgs) {
            //document.getElementById("hdnEmployeeEmailID").value = eventArgs.get_value().toString();
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnEmployeeEmailID").value = Result[0].toString();
        }

        function IAmSelectedEmployeeOpeningCommitteeQualificationID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnCommiteeQualificationEmployeeID").value = Result[0].toString();
            document.getElementById("hdnCommiteeQualificationDepID").value = Result[1].toString();

        }
        function IAmSelectedEmployeeOpeningCommitteeTechnicalID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnCommiteeTechnicalEmployeeID").value = Result[0].toString();
            document.getElementById("hdnCommiteeTechnicalDepID").value = Result[1].toString();

        }
        function IAmSelectedEmployeeOpeningCommitteeCommercialID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnCommiteeCommercialEmployeeID").value = Result[0].toString();
            document.getElementById("hdnCommiteeCommercialDepID").value = Result[1].toString();
        }

        ////

        function IAmSelectedEmployeeEvaluationGroupQualificationID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnEvaluationGroupQualificationEmployeeID").value = Result[0].toString();
            document.getElementById("hdnEvaluationGroupQualificationEmployeeDep").value = Result[1].toString();

        }

        function IAmSelectedEmployeeEvaluationGroupTechnicalID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnEvaluationGroupTechnicalEmployeeID").value = Result[0].toString();
            document.getElementById("hdnEvaluationGroupTechnicalEmployeeDep").value = Result[1].toString();

        }
        function IAmSelectedEmployeeEvaluationGroupCommercialID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnEvaluationGroupCommercialEmployeeID").value = Result[0].toString();
            document.getElementById("hdnEvaluationGroupCommercialEmployeeDep").value = Result[1].toString();
        }
        ////


        function IAmSelectedSupplierID(source, eventArgs) {
            document.getElementById("hdnSupplierID").value = eventArgs.get_value().toString();
        }

        //function IAmSelectedItemID(source, eventArgs) {
        //    document.getElementById("hdnSupplierID").value = eventArgs.get_value().toString();
        //}

        function fillhdnPriceSectionID(ddlCommercialSectionType) {
            var selectedVal = ddlCommercialSectionType.options[ddlCommercialSectionType.selectedIndex].value;
            if (selectedVal == 3) {
                document.getElementById("hdnIsPriceSection").value = "true";
            } else { document.getElementById("hdnIsPriceSection").value = "false"; }
        }

        $(function () {
            $("#tabs").tabs({
                event: "click"
            });
        });
        //$("#showme").mouseleave(function () {
        //    $("#showme").hide();
        //});
        $(window).load(function () {
            $('#showme').hide();

            $('#openTooltip').click(function () {
                $('#showme1').hide();
                $('#showme2').hide();
                $('#showme').show();
            });

            //$('#overlap').mouseleave(function () {
            //    $('#showme').hide();
            //});
        });

        //$("#showme1").mouseleave(function () {
        //    var container = $("#showme1");
        //    $(container).hide();
        //});
        $(window).load(function () {
            $('#showme1').hide();

            $('#openTooltip1').click(function () {
                $('#showme').hide();
                $('#showme2').hide();
                $('#showme1').show();
            });

            //$('#overlap1').mouseleave(function () {
            //    $('#showme1').hide();
            //});
        });

        //$("#showme2").mouseleave(function () {
        //    var container = $("#showme2");
        //    $(container).hide();
        //});
        $(window).load(function () {
            $('#showme2').show();
            $('#showme1').show()

            $('#openTooltip2').click(function () {
                $('#showme').hide();
                $('#showme1').hide();
                $('#showme2').show();
            });

            //$('#overlap2').mouseleave(function () {
            //    $('#showme2').hide();
            //});
        });

        $(window).load(function () {
            $('#ShowmeQualification').hide();
            $('#openTooltipCommiteeQualification').click(function () {
                $('#ShowmeQualification').show();
                $('#ShowmeTechnical').hide();
                $('#ShowmeCommercial').hide();
            });
        });

        $(window).load(function () {
            $('#ShowmeTechnical').hide();
            $('#openTooltipCommiteeTechnical').click(function () {
                $('#ShowmeQualification').hide();
                $('#ShowmeTechnical').show();
                $('#ShowmeCommercial').hide();
            });
        });

        $(window).load(function () {
            $('#ShowmeCommercial').hide();
            $('#openTooltipCommiteeCommerical').click(function () {
                $('#ShowmeQualification').hide();
                $('#ShowmeTechnical').hide();
                $('#ShowmeCommercial').show();
            });
        });



        $(window).load(function () {
            $('#ShowmeEvaluationGroupQualification').hide();
            $('#openTooltipEvaluationGroupQualification').click(function () {
                $('#ShowmeEvaluationGroupQualification').show();
                $('#ShowmeEvaluationGroupTechnical').hide();
                $('#ShowmeEvaluationGroupComercial').hide();
            });
        });

        $(window).load(function () {
            $('#ShowmeEvaluationGroupTechnical').hide();
            $('#openTooltipEvaluationGroupTechnical').click(function () {
                $('#ShowmeEvaluationGroupQualification').hide();
                $('#ShowmeEvaluationGroupTechnical').show();
                $('#ShowmeEvaluationGroupComercial').hide();
            });
        });

        $(window).load(function () {
            $('#ShowmeEvaluationGroupComercial').hide();
            $('#openTooltipEvaluationGroupCommerical').click(function () {
                $('#ShowmeEvaluationGroupQualification').hide();
                $('#ShowmeEvaluationGroupTechnical').hide();
                $('#ShowmeEvaluationGroupComercial').show();
            });
        });


        function hideBuyerAttachmentColumn(button) {
            if (button.defaultValue == "Add / Delete") {
                var gridrows = $("#gvAttachmentDetail tbody tr");
                var Suppliergridrows = $("#gvSupplierAttachmentDetail tbody tr");

                for (var i = 0; i < Suppliergridrows.length; i++) {
                    Suppliergridrows[i].cells[0].className = "ShowCell";
                }

                for (var i = 0; i < gridrows.length; i++) {
                    gridrows[i].cells[0].className = "ShowCell";
                }

                button.value = "Close";
                return false;
            }
            else {
                var gridrows = $("#gvAttachmentDetail tbody tr");
                var Suppliergridrows = $("#gvSupplierAttachmentDetail tbody tr");
                for (var i = 0; i < gridrows.length; i++) {
                    gridrows[i].cells[0].className = "displaynone";
                }
                for (var i = 0; i < Suppliergridrows.length; i++) {
                    Suppliergridrows[i].cells[0].className = "displaynone";
                }
                button.value = "Add / Delete";
                return false;
            }
        };
    </script>
</asp:Content>


<%--<asp:TabContainer ID="TabContainerRFQ" runat="server" ActiveTabIndex="0">

                    <%--                    <ajaxToolkit:TabPanel runat="server" ID="TPRFQMaster" HeaderText="RFQ" Height="500">
                        <ContentTemplate>

                    <%--</ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="TPRFQEmailDetail" HeaderText="Email" Height="500">
                        <ContentTemplate>

                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="TPRFQSupplier" HeaderText="Supplier" Height="500">
                        <ContentTemplate>

                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>




                    <ajaxToolkit:TabPanel runat="server" ID="TPRFQAttachment" HeaderText="Attachment" Height="1000">
                        <ContentTemplate>

                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                    <ajaxToolkit:TabPanel runat="server" ID="TPSupplierResponse" HeaderText="Response" Height="1000">
                        <ContentTemplate>
                            
                        </ContentTemplate>
                    </ajaxToolkit:TabPanel>
                </asp:TabContainer>--%>
<%--    <ul class="nav nav-tabs">
        <li class="active"><a href="#Home">Home</a></li>
        <li class="dropdown">
            <a class="dropdown-toggle" data-toggle="dropdown" href="#">Menu 1 <span class="caret"></span></a>
            <ul class="dropdown-menu">
                <li><a href="#">Submenu 1-1</a></li>
                <li><a href="#">Submenu 1-2</a></li>
                <li><a href="#">Submenu 1-3</a></li>
            </ul>
        </li>
        <li><a href="#Email">Menu 2</a></li>
        <li><a href="#">Menu 3</a></li>
    </ul>

    <div id="Home" class="tbl-content">
        <table>
            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="upStatus" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblStatus" runat="server"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">RFQ_Code
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upRFQ_Code" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hdnRFQID" runat="server"></asp:HiddenField>
                            <asp:Label ID="lblRFQCode" runat="server"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </td>
                <td class="tdRight">RFQ_Title
                                        
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upRFQ_Title" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtRFQTitle" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>
            <tr>
                <td class="tdRight">RFI Description
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upRFQDescription" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtRFQDescription" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Type of Supplier Access
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upSupplierAccessType" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlSupplierAccessType" runat="server"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Offer Opening Criteria
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upViewResponsOption" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlViewResponsOption" runat="server"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Visibility of Evaluation Group Comments During Evaluation
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upVisibleEvaluationComment" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlVisibleEvaluationComment" runat="server"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Enable Opening Committee
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upEnableOpeningCommittee" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlEnableOpeningCommittee" runat="server">
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Publish Automatically
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upAutoPublication" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlAutoPublication" runat="server">
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Auto Publication Date
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upAutoPublishDate" runat="server">
                        <ContentTemplate>
                            <asp:TextBox SkinID="text-small" ID="txtAutoPublishDate" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="ceAutoPublishDate" runat="server" Format="dd/MM/yyyy"
                                Enabled="True" TargetControlID="txtAutoPublishDate" PopupButtonID="imgAutoPublishDate">
                            </asp:CalendarExtender>
                            <asp:Image ID="imgAutoPublishDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:RegularExpressionValidator ID="revAutoPublishDate" runat="server" CssClass="error"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                EnableViewState="False" Display="Dynamic" ErrorMessage="Auto Publication Date is required as dd/mm/yyyy."
                                ControlToValidate="txtAutoPublishDate">*</asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">End Date for Buyer Replies to Messages
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upEnd_Date_For_Buyer_Reply" runat="server">
                        <ContentTemplate>
                            <asp:TextBox SkinID="text-small" ID="txtEnd_Date_For_Buyer_Reply" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Format="dd/MM/yyyy"
                                Enabled="True" TargetControlID="txtEnd_Date_For_Buyer_Reply" PopupButtonID="imgEnd_Date_For_Buyer_Reply">
                            </asp:CalendarExtender>
                            <asp:Image ID="imgEnd_Date_For_Buyer_Reply" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:RegularExpressionValidator ID="revEnd_Date_For_Buyer_Reply" runat="server" CssClass="error"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                EnableViewState="False" Display="Dynamic" ErrorMessage="End Date for Buyer is required as dd/mm/yyyy."
                                ControlToValidate="txtEnd_Date_For_Buyer_Reply">*</asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Closing Date
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upClosingDate" runat="server">
                        <ContentTemplate>
                            <asp:TextBox SkinID="text-small" ID="txtClosingDate" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="txtPublicationDate_CalendarExtender" runat="server" Format="dd/MM/yyyy"
                                Enabled="True" TargetControlID="txtClosingDate" PopupButtonID="imgPublicationDate">
                            </asp:CalendarExtender>
                            <asp:Image ID="imgPublicationDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:RegularExpressionValidator ID="revPublicationDate" runat="server" CssClass="error"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                EnableViewState="False" Display="Dynamic" ErrorMessage="Closing Date is required as dd/mm/yyyy."
                                ControlToValidate="txtClosingDate">*</asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Qualification Envelope
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upIsQualificationEnvelope" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlIsQualificationEnvelope" runat="server">
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Technical Envelope
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upIsTechnicalEnvelope" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlIsTechnicalEnvelope" runat="server">
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Commercial Envelope
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upIsCommercialEnvelope" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlIsCommercialEnvelope" runat="server">
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Supplier Response Ranking
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upResponseRanking" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlResponseRanking" runat="server">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Delivery Date
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upDeliveryDate" runat="server">
                        <ContentTemplate>
                            <asp:TextBox SkinID="text-small" ID="txtDeliveryDate" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="ceDeliveryDate" runat="server" Format="dd/MM/yyyy"
                                Enabled="True" TargetControlID="txtDeliveryDate" PopupButtonID="imgDeliveryDate">
                            </asp:CalendarExtender>
                            <asp:Image ID="imgDeliveryDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <asp:RegularExpressionValidator ID="revDeliveryDate" runat="server" CssClass="error"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                EnableViewState="False" Display="Dynamic" ErrorMessage="Delivery Date is required as dd/mm/yyyy."
                                ControlToValidate="txtDeliveryDate">*</asp:RegularExpressionValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Payment Terms
                                        
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upPaymentTerms" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPaymentTerms" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <table style="width: 100%; text-align: center">
            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpButtons" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnEdit" AccessKey="R" runat="server" CssClass="button" Text="Edit"></asp:Button>
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="button"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>

    <div id="Email" >
        <table>
            <tr>
                <td class="tdRight">Email
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="upEmployeeEmail" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hdnEmployeeEmailID" ClientIDMode="Static" runat="server" />
                            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="aceEmail" TargetControlID="txtEmail" ServiceMethod="GetEmployeesEmailList"
                                CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="true"
                                MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" OnClientItemSelected="IAmSelectedEmployeeEmailID"
                                CompletionSetCount="30" runat="server" UseContextKey="false">
                            </asp:AutoCompleteExtender>
                            <div id="AutoCompleteMyElement">
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <table style="width: 100%; text-align: center">
            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="upEmployeeEmailSave" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnEmployeeEmailSave" AccessKey="S" runat="server"  Text="Save" CssClass="button"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <div>
            <asp:UpdatePanel ID="upGrid" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvEmployeeEmail" SkinID="WithOutPaging" DataKeyNames="RFQ_Recipient_ID" runat="server" EmptyDataText="No Data Found!">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lblDeleteEmployeeEmail" runat="server" Text="Delete" CommandName="DeleteRow" CausesValidation="false" CommandArgument='<%# Eval("RFQ_Recipient_ID")%>' OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Employee ID" DataField="Employee_ID" />
                            <asp:BoundField HeaderText="Employee Name" DataField="EmployeeName" />
                            <asp:BoundField HeaderText="Email" DataField="Email" />
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>--%>
