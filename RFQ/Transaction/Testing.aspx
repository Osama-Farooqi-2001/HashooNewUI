
<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Testing.aspx.cs" Inherits="RFQ_Transaction_Testing" %>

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
    width: 54%;
   
}
        .gvSupplierResponseButtonCancelAward
{
        width: 106.96px;
    
    background:#617289;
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
                display: table-cell;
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
    </div>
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
    <table class="tbl-content" style="margin-bottom:100px; top: -274px; padding: 15px 1px;"  >
    <tr>
        <td>
               <div id="headerdata">
           <asp:UpdatePanel runat="server">
               <ContentTemplate>
                    <table>
             <tr>
                 <td class="tdLeft" style="padding-top: 6px" > 
                             <asp:Label ID="Label6" runat="server" Text="Property:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>             
                                </td>
                <%-- <td  >
                 
                  
                 </td>--%>
                 <td class="tdLeft" style="padding-top: 8px" > 
                    <asp:Label ID="lbproperty" runat="server" Text="PC KARACHI" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
               </td>
             </tr>
             <tr>
                 <td class="tdLeft" style="padding-top: 8px;">
                     <asp:Label ID="Label3" runat="server" Text="RFQ ID:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                   
                 </td>
                 <td class="tdRight" style="padding-top: 8px;" >
                      <asp:Label ID="lbrfqid" runat="server" Text="HHL0000000555115" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                   
                 </td>
               <td  class="tdRight"  style="padding-top: 8px; padding-left:100px;">
                     <asp:Label ID="Label7" runat="server" Text="Project:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                 
                   
                 </td>
                 <td class="tdRight" style="padding-top: 8px; ">
                      <asp:Label ID="lbproject" runat="server" Text="Conference Room" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                 </td>
                 
                
       
        
             </tr>

               <tr>
               <td class="tdLeft" style="padding-top: 8px;">
                     <asp:Label ID="Label4" runat="server" Text="RFQ Title:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                    
                   
                 </td>
               <td class="tdLeft" style="padding-top: 8px;" >
                       <asp:Label ID="lbrfqtitle" runat="server" Text="Chair" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                   </td>
               <td  class="tdRight"  style="padding-top: 8px; padding-left:100px;">
                     <asp:Label ID="Label9" runat="server" Text="Status:" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
                    
                 </td>
                                   <td class="tdLeft" style="padding-top: 8px; ">
                        <asp:Label ID="lblStatus" runat="server" Text="Running" Font-Bold="false" Font-Size="14px" ForeColor="#004b92"></asp:Label>
              
                <asp:HiddenField ID="hdnStatus" runat="server" />
                   </td>
                
       
        
             </tr>
             
         </table>
                   </ContentTemplate>
               </asp:UpdatePanel>
        
          
  
       </div>
        </td>
    </tr> 
      

         <tr>
            <td class="tdRight">
                <asp:Button ID="btnPublish" runat="server" ValidationGroup="Publish"  Text="Publish" />
               
                <asp:Button ID="btnStartEvalution" Visible="false" runat="server" Text="Start Evalution" />
                <asp:Button ID="btnExtendRFQClosingDate" Visible="false" runat="server" Text="ExtendRFQ" />
            </td>
        </tr>
         
        <tr>
            <td colspan="15">
                 <asp:TabContainer ID="TabContainerMyRFQ" runat="server" ActiveTabIndex="0">
                     <ajaxToolkit:TabPanel runat="server" ID="TPMyRFQ" HeaderText="RFQ" OnClientActiveTabChanged="fillGVList">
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
                                <td class="tdRight" >RFQ Title <span class="error">*</span>
                                         
                                </td>
                                <td class="tdLeft" colspan="2">
                                    <asp:UpdatePanel ID="upRFQ_Title" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtRFQTitle" runat="server"></asp:TextBox>
                                              <asp:HiddenField ID="hdnRFQID" runat="server"></asp:HiddenField>
                                             <asp:RequiredFieldValidator ID="RFVTitle" runat="server"  ControlToValidate="txtRFQTitle" ErrorMessage="Title is Required !" Text="*" ValidationGroup="Save"></asp:RequiredFieldValidator>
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
                                             <asp:RequiredFieldValidator ID="RFVDescription" runat="server"  ControlToValidate="txtRFQDescription" ErrorMessage="Description is Required !" Text="*" ValidationGroup="Save"></asp:RequiredFieldValidator>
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
                                            <asp:DropDownList ID="ddlAutoPublication" AutoPostBack="true"  runat="server">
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
                                            
                                     
                                              <asp:TextBox Visible="false" Width="100px" placeholder="dd/MM/yyyy" SkinID="small-textbox"  Enabled="false" ID="txtAutoPublishDate" runat="server"></asp:TextBox>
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

                                            <asp:TextBox ID="txtClosingDate" placeholder="dd/MM/yyyy" Enabled="false"  ToolTip="Select date in Calender"  SkinID="small-textbox" runat="server"></asp:TextBox>
                                            <asp:CalendarExtender ID="ceClosingDate" runat="server" Format="dd/MM/yyyy"
                                                Enabled="True" TargetControlID="txtClosingDate" PopupButtonID="imgClosingDate">
                                            </asp:CalendarExtender>
                                            <asp:Image ID="imgClosingDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <asp:RequiredFieldValidator ID="rfvClosingDate" runat="server"  ControlToValidate="txtClosingDate" ErrorMessage="Closing Date is Required !" Text="*" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtClosingTime" placeholder="hh:mm"  ToolTip="Please enter the time" SkinID="small-textbox" runat="server"></asp:TextBox> 
                                            <asp:MaskedEditExtender ID="meeClosingTime" runat="server" Mask="99:99" MaskType="Time" TargetControlID="txtClosingTime"></asp:MaskedEditExtender>
                                            <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtClosingDate"></asp:MaskedEditExtender>
                                            <asp:RequiredFieldValidator ID="rfvClosingTime" runat="server"  ControlToValidate="txtClosingTime" Text="*" ErrorMessage="Closing Time is Required !" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator id=REVTime runat="server" ErrorMessage="Please enter the time in correct format!" Text="*"  Display="Dynamic"  ControlToValidate="txtClosingTime" ValidationGroup="Save" ValidationExpression="^((0?[1-9]|1[012])(:[0-5]\d){0,2}(\ [AP]M))$|^([01]\d|2[0-3])(:[0-5]\d){1,2}$"></asp:RegularExpressionValidator>
                                            <%--  <asp:RegularExpressionValidator ID="revClosingDate" runat="server" CssClass="error"
                                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                                EnableViewState="False" Display="Dynamic" ErrorMessage="Closing Date is required as dd/mm/yyyy."
                                        
                                                        ControlToValidate="txtClosingDate">*</asp:RegularExpressionValidator>--%>      
                                            <%--  <asp:validationsummary forecolor="Red" runat="server" id="validationSummary" ValidationGroup="Save">
                                        </asp:validationsummary>--%>
                                          
                                          
                                             
                                  
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                            <td style="color: cornflowerblue;" class="tdRight"> (24 hours)
                                </td>
                                <td class="tdRight"><%--Visibility of Evaluation Group Comments During Evaluation--%>
                                </td>
                                
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="upVisibleEvaluationComment" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList Visible="false" ID="ddlVisibleEvaluationComment" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvVisibleEvaluationComment" runat="server" Enabled="false" ControlToValidate="ddlVisibleEvaluationComment"
                                                ErrorMessage="Visibility of Evaluation Group Comments During Evaluation is mendatory" InitialValue="0" ValidationGroup="Publish"></asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                               
                            </tr>
                            
                      
                        
                          
                            <tr>
                                <td class="tdRight">Commercial Envelope <span class="error">*</span>
                                </td>
                                <td class="tdLeft" colspan="2">
                                    <asp:UpdatePanel ID="upIsCommercialEnvelope" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlIsCommercialEnvelope" runat="server" Enabled="False">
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
                                            <asp:TextBox SkinID="small-textbox" placeholder="dd/MM/yyyy" ReadOnly="true" ID="txtDeliveryDate" runat="server"></asp:TextBox>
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
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="upResponseRanking" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlResponseRanking" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvResponseRanking" runat="server" ControlToValidate="ddlResponseRanking"
                                                ErrorMessage="Supplier Response Ranking is mendatory" InitialValue="" ValidationGroup="Publish"></asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        
<tr>
     <td class="tdRight" >Prepared By
                                         
                                </td>
                                <td class="tdLeft" colspan="2">
                                    <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtPreparedby" ReadOnly="true" runat="server"></asp:TextBox>
                                              
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
    <td class="tdRight" >Prepared Date
                                         
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtPreparedDate"  ReadOnly="true" runat="server"></asp:TextBox>
                                              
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
                                <td class="tdRight"><%--Technical Envelope--%>
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="upIsTechnicalEnvelope" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList Visible="false" ID="ddlIsTechnicalEnvelope" runat="server">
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
                                              <asp:Button ID="btnSave" AccessKey="S" Width= "60px" runat="server" ValidationGroup="Save" autopostback="false" Text="Save" CssClass="button"></asp:Button>
                                            <asp:Button ID="btnEdit" AccessKey="R" Width= "60px" runat="server" CssClass="button" Text="Edit"></asp:Button>
                                          
                                            <asp:Button ID="btnUpdateClosingDate" runat="server" Text="Extend RFQ Closing Date" CssClass="button"></asp:Button>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>

                          <asp:ValidationSummary ID="ValidationSummary1" runat="server" DisplayMode ="List" ValidationGroup="Save" ShowMessageBox="false"

ShowSummary="true" />
                    </div>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                   
                <ajaxToolkit:TabPanel runat="server" ID="TabPanel1" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
                            <ContentTemplate>
                                 <div class="toolbar" id="tabs-1">
                        <ul>
                            <li id="li2" clientidmode="Static" runat="server">
                                <a href="javascript:void(0)" id="openTooltip">Qualification Envelop</a>
                            </li>
                            <li id="li3" clientidmode="Static" runat="server">
                                <a href="javascript:void(0)" id="openTooltip1">Technical Envelop</a>

                            </li>
                            <li id="li4" clientidmode="Static" runat="server">
                                <a href="javascript:void(0)" id="openTooltip2">Commercial Envelope</a>
                            </li>
                        </ul>
                        <div id="Div1" clientidmode="Static" runat="server" class="showme">
                            <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HiddenField10" runat="server" Value="1" />
                                    <asp:Button ID="Button1" runat="server" Text="AddSection" />
                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                        CancelControlID="btnCancel" OkControlID="btnOkay"
                                        TargetControlID="btnAddQualificaionSection" PopupControlID="pQualificaionEnvelop"
                                        PopupDragHandleControlID="PopupHeader1" Drag="true"
                                        BackgroundCssClass="ModalPopupBG">
                                    </asp:ModalPopupExtender>
                                    <asp:Panel ID="Panel1" Style="display: none" runat="server">
                                        <div class="HellowWorldPopup">
                                            <div class="PopupHeader" id="PopupHeader1">Header</div>
                                            <div class="PopupBody">
                                                <table>
                                                    <tr>
                                                        <td>Section Description
                                                        </td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td>Section Type
                                                        </td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="DropDownList1" runat="server">
                                                                    </asp:DropDownList>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="Controls">
                                                <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                                                    <ContentTemplate>
                                                        <asp:Button ID="Button2" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Save"  />
                                                        <asp:Button ID="Button3" CausesValidation="false" runat="server" Text="Close" />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                                <ContentTemplate>
                                    <asp:Repeater ID="Repeater1" runat="server">
                                        <ItemTemplate>
                                            <div style="width: 90%; height: 200px; border: 1px solid black">
                                                <asp:HiddenField runat="server" ID="hdnSectionDetailID" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                <asp:Literal ID="litSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                <asp:Literal ID="LitSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; width: 99.7%;" />

                                                <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Edit">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>

                                                <asp:GridView ID="gvQualificationQuestion" runat="server" Width="100%" DataKeyNames="RFQ_Question_Detail_ID"
                                                    EmptyDataText="No Data Found!" ShowFooter="True" AutoGenerateColumns="false"
                                                    AutoGenerateSelectButton="false"
                                                    >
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
                                                                    Display="Dynamic" ErrorMessage="Question is required!" Enabled="False"
                                                                    ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                            </EditItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtQualificationQuestionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvQualificationQuestionAdd" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestionAdd"
                                                                    Display="Dynamic" ErrorMessage="Question is required!" Enabled="False"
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
                                                                    Display="Dynamic" ErrorMessage="Question Description is required!" Enabled="False"
                                                                    ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                            </EditItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtQualificationQuestion_DescriptionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvQualificationQuestion_DescriptionAdd" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtQualificationQuestion_DescriptionAdd"
                                                                    Display="Dynamic" ErrorMessage="Question Description is required!" Enabled="False"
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
                                                                    Display="Dynamic" ErrorMessage="Sequence No is required!" Enabled="False"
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
                        <div id="Div2" clientidmode="Static" runat="server" class="showme">
                            <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HiddenField11" runat="server" Value="2" />
                                    <asp:Button ID="Button4" runat="server" Text="AddSection" />
                                    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                        CancelControlID="btnTechnicalCancel" OkControlID="btnTechnicalOkay"
                                        TargetControlID="btnTechnicalAddSection" PopupControlID="pTechnicalEnvelop"
                                        PopupDragHandleControlID="PopupHeader" Drag="true"
                                        BackgroundCssClass="ModalPopupBG">
                                    </asp:ModalPopupExtender>
                                    <asp:Panel ID="Panel2" Style="display: none" runat="server">
                                        <div class="HellowWorldPopup">
                                            <div class="PopupHeader" id="PopupHeader">Header</div>
                                            <div class="PopupBody">
                                                <table>
                                                    <tr>
                                                        <td>Section Description
                                                        </td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePanel29" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td>Section Type
                                                        </td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="DropDownList2" runat="server">
                                                                    </asp:DropDownList>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="Controls">
                                                <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                                    <ContentTemplate>
                                                        <asp:Button ID="Button5" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Save" />
                                                        <asp:Button ID="Button6" CausesValidation="false" runat="server" Text="Close" />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                                <ContentTemplate>
                                    <asp:Repeater ID="Repeater2" runat="server">
                                        <ItemTemplate>
                                            <div style="width: 90%; height: 200px; border: 1px solid black">
                                                <asp:HiddenField runat="server" ID="HiddenField1" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                <asp:Literal ID="litTechnicalSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                <asp:Literal ID="LitTechnicalSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; width: 99.7%;" />

                                                <asp:LinkButton ID="btnTechnicalEdit" runat="server" CommandName="Edit">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnTechnicalDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>

                                                <asp:GridView ID="gvTechnicalQuestion" runat="server" Width="100%" DataKeyNames="RFQ_Question_Detail_ID"
                                                    EmptyDataText="No Data Found!" ShowFooter="True" AutoGenerateColumns="false"
                                                    AutoGenerateSelectButton="false"
                                                  >
                                                    <Columns>
                                                        <asp:CommandField ShowEditButton="True" ValidationGroup="Question"></asp:CommandField>
                                                        <asp:TemplateField>
                                                            <FooterTemplate>
                                                                <asp:LinkButton ID="btnTechnicalQuestionDetailAdd" Text="Add" runat="server" CommandName="Add"
                                                                    ValidationGroup="Question"></asp:LinkButton>
                                                            </FooterTemplate>
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="btnTechnicalQuestionDetailDel" Text="Delete" runat="server" CommandName="Delete"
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
                                                                <asp:TextBox ID="txtTechnicalQuestionEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Question")%>'></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvTechnicalQuestionEdit" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestionEdit"
                                                                    Display="Dynamic" ErrorMessage="Question is required!" Enabled="False"
                                                                    ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                            </EditItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtTechnicalQuestionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvTechnicalQuestionAdd" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestionAdd"
                                                                    Display="Dynamic" ErrorMessage="Question is required!" Enabled="False"
                                                                    ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                            </FooterTemplate>
                                                            <ItemTemplate>
                                                                <%#Eval("Question")%>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Question Description">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="txtTechnicalQuestion_DescriptionEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Question_Description")%>'></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvTechnicalQuestion_DescriptionEdit" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestion_DescriptionEdit"
                                                                    Display="Dynamic" ErrorMessage="Question Description is required!" Enabled="False"
                                                                    ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                            </EditItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:TextBox ID="txtTechnicalQuestion_DescriptionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvTechnicalQuestion_DescriptionAdd" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestion_DescriptionAdd"
                                                                    Display="Dynamic" ErrorMessage="Question Description is required!" Enabled="False"
                                                                    ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                            </FooterTemplate>
                                                            <ItemTemplate>
                                                                <%#Eval("Question_Description")%>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Sequence No">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="txtTechnicalQuestion_SequenceNoEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Sequence_No")%>'></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvTechnicalQuestion_SequenceNoEdit" runat="server" EnableViewState="False"
                                                                    CssClass="error" EnableClientScript="False" ControlToValidate="txtTechnicalQuestion_SequenceNoEdit"
                                                                    Display="Dynamic" ErrorMessage="Sequence No is required!" Enabled="False"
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
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div id="Div3" clientidmode="Static" runat="server" class="showme">
                            <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                                <ContentTemplate>
                                    <table align="Center">
                                        <tr style="text-align: Center">
                                            <td>
                                                <asp:Button ID="Button7"  runat="server" Text="Create" />
                                            </td>
                                        </tr>
                                        <tr style="text-align: Center">
                                            <asp:HiddenField ID="HiddenField12" runat="server" Value="3" />
                                            <td>
                                                <asp:Button ID="Button8" runat="server" Text="AddSection" /></td>
                                        </tr>
                                    </table>
                                    <br />
                                    <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server"
                                        CancelControlID="btnCommercialCancel" OkControlID="btnCommercialOkay"
                                        TargetControlID="btnCommercialAddSection" PopupControlID="pCommercialEnvelop"
                                        BackgroundCssClass="ModalPopupBG">
                                    </asp:ModalPopupExtender>
                                    <asp:Panel ID="Panel3" runat="server">
                                        <div class="HellowWorldPopup">
                                            <%--<div class="PopupHeader" id="PopupHeader2">Header</div>--%>
                                            <div class="PopupBody">
                                                <table style="padding: 33px 7px 2px 4px">
                                                    <tr>
                                                        <td>Section Description
                                                        </td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td>Section Type
                                                        </td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="DropDownList3" onchange="javascript:fillhdnPriceSectionID(this);" runat="server">
                                                                    </asp:DropDownList>
                                                                    <asp:HiddenField ClientIDMode="Static" ID="HiddenField13" Value="false" runat="server" />
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <br />
                                            <div class="Controls" style="text-align: center">
                                                <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                                    <ContentTemplate>
                                                        <asp:Button ID="Button9" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Save"  />
                                                        <asp:Button ID="Button10" UseSubmitBehavior="false" CausesValidation="false" runat="server" Text="Close"  />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                                <ContentTemplate>
                                    <asp:Repeater ID="Repeater3" runat="server">
                                        <ItemTemplate>
                                            <div style="width: 100%; height: 0 auto;">
                                                <%--border: 1px solid black--%>
                                                <asp:HiddenField runat="server" ID="HiddenField2" Value='<%# Eval("IsPriceSection").ToString() %>' />
                                                <asp:HiddenField runat="server" ID="HiddenField3" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                <asp:Literal ID="litCommercialSectionSequence" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                <asp:Literal ID="LitCommercialSection_Title" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                <p style="border-bottom: 1px dashed #CCCCCC; margin: 10px 0px 19px 0px; position: relative; width: 99.7%;" />

                                                <asp:LinkButton ID="btnCommercialEdit" runat="server" CommandName="Edit">Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnCommercialDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>
                                                <div visible="false" id="dvPrice" runat="server" style="position: relative">
                                                    <table align="Center">
                                                        <tr>
                                                            <td>Item Code</td>
                                                            <td>
                                                                <asp:HiddenField ID="hdnRFQItemDetailID" runat="server" />
                                                                <asp:TextBox ID="txtItemID" runat="server" AutoPostBack="true" ></asp:TextBox>
                                                                <asp:AutoCompleteExtender ID="aceItem" TargetControlID="txtItemID" ServiceMethod="GetItemList"
                                                                    CompletionInterval="0" EnableCaching="true"
                                                                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                                    CompletionSetCount="30" runat="server" UseContextKey="false">
                                                                </asp:AutoCompleteExtender>
                                                                <%--<div id="AutoCompleteMyElementItem"> CompletionListElementID="AutoCompleteMyElementItem"
                                                                </div>--%>
                                                            </td>
                                                            <td>Item Description</td>
                                                            <td>
                                                                <asp:TextBox ID="txtItemDescription" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>Units Of Measurement</td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlUnitsOfMeasurement" DataTextField="Measurment_Type_Name" DataValueField="Measurment_Type_ID"  runat="server">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>Quantity</td>
                                                            <td>
                                                                <asp:TextBox ID="txtQuantity" runat="server"></asp:TextBox>
                                                                <asp:FilteredTextBoxExtender ID="ftbQuantity" runat="server" ValidChars="123456790" TargetControlID="txtQuantity"></asp:FilteredTextBoxExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblSequenceNo" runat="server" Text="Sequence No" Visible="false"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtSequenceNo" runat="server" Visible="false"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <table align="Center">
                                                        <tr>
                                                            <td>
                                                                <asp:Button ID="btnPriceSave" runat="server" Text="Save" />
                                                                <asp:Button ID="btnPriceCancel" CausesValidation="false"  runat="server" Text="Cancel" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <asp:GridView ID="gvQuestionItemDetail" runat="server" DataKeyNames="RFQ_ITEM_DETAIL_ID" AutoGenerateColumns="false" AutoGenerateSelectButton="false" EmptyDataText="No Data Found!">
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
                                                            <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                                                            <asp:BoundField HeaderText="Item Name" DataField="Item_Name" />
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
                                                                    <asp:HiddenField ID="hdnQuantity" runat="server" Value='<%# Convert.ToDecimal(Eval("Quantity")).ToString("###,##0.##") %>' />
                                                                    <%# String.Format("{0} - {1}", Convert.ToDecimal(Eval("Quantity")).ToString("###,##0.##"), Eval("Measurment_Type_Name"))%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:BoundField HeaderText="Sequence No" DataField="Sequence_No" DataFormatString="{0:###,##0.##}" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                                <div id="dvGen" runat="server">
                                                    <asp:GridView ID="gvCommercialQuestion" runat="server" Width="100%" DataKeyNames="RFQ_Question_Detail_ID"
                                                        EmptyDataText="No Data Found!" ShowFooter="True" AutoGenerateColumns="false"
                                                        AutoGenerateSelectButton="false"
                                                        >
                                                        <Columns>
                                                            <asp:CommandField ShowEditButton="True" ValidationGroup="Question"></asp:CommandField>
                                                            <asp:TemplateField>
                                                                <FooterTemplate>
                                                                    <asp:LinkButton ID="btnCommercialQuestionDetailAdd" Text="Add" runat="server" CommandName="Add"
                                                                        ValidationGroup="Question"></asp:LinkButton>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnCommercialQuestionDetailDel" Text="Delete" runat="server" CommandName="Delete"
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
                                                                    <asp:TextBox ID="txtCommercialQuestionEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Question")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvCommercialQuestionEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestionEdit"
                                                                        Display="Dynamic" ErrorMessage="Question is required!" Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </EditItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:TextBox ID="txtCommercialQuestionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvCommercialQuestionAdd" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestionAdd"
                                                                        Display="Dynamic" ErrorMessage="Question is required!" Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Question")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Question Description">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtCommercialQuestion_DescriptionEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Question_Description")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvCommercialQuestion_DescriptionEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestion_DescriptionEdit"
                                                                        Display="Dynamic" ErrorMessage="Question Description is required!" Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </EditItemTemplate>
                                                                <FooterTemplate>
                                                                    <asp:TextBox ID="txtCommercialQuestion_DescriptionAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvCommercialQuestion_DescriptionAdd" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestion_DescriptionAdd"
                                                                        Display="Dynamic" ErrorMessage="Question Description is required!" Enabled="False"
                                                                        ValidationGroup="Question">*</asp:RequiredFieldValidator>
                                                                </FooterTemplate>
                                                                <ItemTemplate>
                                                                    <%#Eval("Question_Description")%>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Sequence No">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtCommercialQuestion_SequenceNoEdit" SkinID="small-textbox" runat="server" Text='<%#Eval("Sequence_No")%>'></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="rfvCommercialQuestion_SequenceNoEdit" runat="server" EnableViewState="False"
                                                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtCommercialQuestion_SequenceNoEdit"
                                                                        Display="Dynamic" ErrorMessage="Sequence No is required!" Enabled="False"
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
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                                <br />
                                                <br />
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                 
                 <ajaxToolkit:TabPanel runat="server" ID="TabPanel2" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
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
                                            <asp:TextBox ID="txtEmail" placeholder="Select Employee" runat="server"></asp:TextBox>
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
                                            <asp:Button ID="btnEmployeeEmailSave" runat="server" CausesValidation="False"  Text="Save" CssClass="button"></asp:Button>
                                            <asp:Button ID="btnEmployeeEmailEdit" runat="server"  Text="Add / Delete" CssClass="button"></asp:Button>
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
                                             <asp:BoundField HeaderText="Designation" DataField="Designation" />
                                            <asp:BoundField HeaderText="Department" DataField="Department" />
                                           
                                            <asp:BoundField HeaderText="Email" DataField="Email" />
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                    
                 <ajaxToolkit:TabPanel runat="server" ID="TabPanel3" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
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
                                    <input type="button" runat="server" class="button" value="Edit" id="btnEditAttachment" onclick="hideBuyerAttachmentColumn(this)" />
                                </td>
                            </tr>
                        </table>
                      
                        <asp:Label ID="Label1" runat="server" Font-Size="Larger" ForeColor="#00a5de"  Text="Visible Only to Buyers"></asp:Label>
                        <asp:GridView ID="gvAttachmentDetail" ClientIDMode="Static" runat="server" Width="100%" EmptyDataText="" 
                            ShowFooter="true" DataKeyNames="RFQ_Attach_Detail_ID" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" >
                            <Columns>
                                <asp:TemplateField ItemStyle-CssClass="displaynone" HeaderStyle-CssClass="displaynone" FooterStyle-CssClass="displaynone">
                                    <FooterTemplate>
                                        <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add"
                                            ValidationGroup="Attachment"></asp:LinkButton>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnAttachmentDel" Text="Delete" runat="server" CommandName="Delete"
                                            ValidationGroup="Attachment"></asp:LinkButton>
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
                                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../RFQAttachment/Buyer/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                            Target="_blank">View</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                          <asp:Label ID="Label2" runat="server" Font-Size="Larger" ForeColor="#00a5de" Text="Visible Only Suppliers"></asp:Label>
                        <asp:GridView ID="gvSupplierAttachmentDetail" ClientIDMode="Static" runat="server" Width="100%" EmptyDataText="" 
                            ShowFooter="true" DataKeyNames="RFQ_Attach_Detail_ID" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" >
                            <Columns>
                                <asp:TemplateField ItemStyle-CssClass="displaynone" HeaderStyle-CssClass="displaynone" FooterStyle-CssClass="displaynone">
                                    <FooterTemplate>
                                        <asp:LinkButton ID="btnSupplierAttachmentAdd" Text="Add" runat="server" CommandName="Add"
                                            ValidationGroup="Attachment"></asp:LinkButton>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnSupplierAttachmentDel" Text="Delete" runat="server" CommandName="Delete"
                                            ValidationGroup="Attachment"></asp:LinkButton>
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
                                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False" ValidationGroup="Attachment">*</asp:RequiredFieldValidator>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlSupplierAttachmentView" runat="server" NavigateUrl='<%#"../RFQAttachment/Supplier/"+DataBinder.Eval(Container.DataItem,"Attachment")%>'
                                            Target="_blank">View</asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </div>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                  
                 <ajaxToolkit:TabPanel runat="server" ID="TabPanel4" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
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
                                            <asp:TextBox ID="txtSupplier" placeholder="Select Supplier" runat="server"></asp:TextBox>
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
                                            <asp:Button ID="btnSupplierSave" AccessKey="S" runat="server" CausesValidation="False"  Text="Save" CssClass="button"></asp:Button>
                                            <asp:Button ID="btnSupplierEdit" runat="server"  Text="Add / Delete" CssClass="button"></asp:Button>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                        <div>
                            <asp:UpdatePanel ID="upgvSupplier" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvSupplier" SkinID="WithOutPaging"  DataKeyNames="RFQ_Supplier_Detail_ID" runat="server" EmptyDataText="No Data Found!">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton Text="Delete" ID="lblDeleteSupplier" runat="server" CommandName="DeleteRow" CausesValidation="false" CommandArgument='<%# Eval("RFQ_Supplier_Detail_ID")%>' OnClientClick="javascript:return confirm('Are you sure delete this record?');"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Supplier ID" DataField="Supplier_ID" />
                                            <asp:BoundField HeaderText="Supplier Name" DataField="Supplier_Name" />
                                               <asp:BoundField HeaderText="Contact Person" DataField="Contact_Person" />
                                             <asp:BoundField HeaderText="Mobile No" DataField="Mobile_No" />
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
                    
                 <ajaxToolkit:TabPanel runat="server" ID="TabPanel5" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
                            <ContentTemplate>
                                   <div id="dvResponse" runat="server" clientidmode="Static" visible="false">
                        <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnCreateResponse" runat="server" Text="CreateResponse"  />
                                <asp:Button ID="btnSubmitBid" Text="Bid Submit" runat="server" />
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
                                        <asp:Button ID="btnQualificationEditResponse" runat="server" Text="Edit Response"></asp:Button>
                                        <br />
                                        <br />
                                        <asp:Repeater ID="repSupplierQualificationResponse" runat="server">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="HiddenField4" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                <asp:HiddenField runat="server" ID="HiddenField5" Value="False" />
                                                <asp:Literal ID="Literal1" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                <asp:Literal ID="Literal2" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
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
                                            <b><u>Technical
                                            </u></b>
                                        </p>
                                    </asp:Panel>
                                    <asp:Panel ID="pnAdditional1TechnicalResponse" runat="server">
                                        <asp:Button ID="btnTechnicalEditResponse"  runat="server" Text="Edit Response"></asp:Button>
                                        <br />
                                        <br />
                                        <asp:Repeater ID="repSupplierTechnicalResponse" runat="server">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="HiddenField6" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                <asp:HiddenField runat="server" ID="HiddenField7" Value="False" />
                                                <asp:Literal ID="Literal3" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                <asp:Literal ID="Literal4" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                <asp:GridView ID="gvSupplierTechnicalResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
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
                                        <asp:Button ID="btnCommercialEditResponse"  runat="server" Text="Edit Response"></asp:Button>
                                        <br />
                                        <br />
                                        <asp:Repeater ID="repSupplierCommercialResponse" runat="server">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="HiddenField8" Value='<%# Eval("RFQ_Section_Detail_ID").ToString() %>' />
                                                <asp:HiddenField runat="server" ID="HiddenField9" Value='<%# Eval("IsPriceSection").ToString() %>' />
                                                <asp:Literal ID="Literal5" runat="server" Text='<%# Eval("Sequence_No").ToString() %>'></asp:Literal>
                                                <asp:Literal ID="Literal6" runat="server" Text='<%# Eval("Section_Title").ToString() %>'></asp:Literal>
                                                <asp:GridView ID="gvSupplierCommercialResponse" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="Question" HeaderText="Question" />
                                                        <asp:BoundField DataField="Question_Description" HeaderText="Question Description" />
                                                        <%--<asp:BoundField DataField="Sequence_No" HeaderText="Sequence_No" />--%>
                                                        <asp:BoundField DataField="Response" HeaderText="Response" />
                                                    </Columns>
                                                </asp:GridView>
                                                <asp:GridView ID="gvSupplierCommercialItemResponse" Visible="false" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                                    AutoGenerateColumns="false" AutoGenerateSelectButton="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="Item_ID" HeaderText="Item Code" />
                                                        <asp:BoundField DataField="Item_Description" HeaderText="Item Description" />
                                                        <asp:BoundField DataField="Units_Of_Measurement" HeaderText="Units Of Measurement" />
                                                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,##0.##}" />
                                                        <asp:BoundField DataField="Sequence_No" HeaderText="Sequence No" />
                                                        <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" DataFormatString="{0:###,##0.##}" />
                                                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                   
                 <ajaxToolkit:TabPanel runat="server" ID="TabPanel6" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
                            <ContentTemplate>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                      <ajaxToolkit:TabPanel runat="server" ID="TabPanel7" HeaderText="Envelope" OnClientActiveTabChanged="fillGVList">
                            <ContentTemplate>
                                </ContentTemplate>
                         </ajaxToolkit:TabPanel>
                     </asp:TabContainer>


                <div id="tabs">
                    <ul style="display: block ">
                        <li clientidmode="Static" runat="server" id="liRFQSetting"><a href="#RFQSettings">RFQ Settings</a></li>
                        <li clientidmode="Static" runat="server" id="liEnvelop"><a href="#tabs-1">Envelope</a></li>
                        <li clientidmode="Static" runat="server"  id="liEmail"><a href="#Email">Email Recepiant</a></li>
                        <li clientidmode="Static" runat="server" id="liAttachment"><a href="#Attachment">Attachment</a></li>
                        <li clientidmode="Static" runat="server" id="liSupplier"><a href="#dvSupplier">Supplier</a></li>
                        <li clientidmode="Static" runat="server" id="liResponse" visible="false"><a href="#dvResponse">Response</a></li>
                        <%--                        <li ClientIDMode="Static" runat="server" id="liOpeningCommittee" ><a href="#tabs-OpeningCommittee">Opening Committee</a></li>
                        <li ClientIDMode="Static" runat="server" id="liEvalutionGroup" ><a href="#tabs-EvaluationGroup">Evaluation Group</a></li>--%>
                        <li clientidmode="Static" runat="server" id="liPublish"><a href="#dvPublish">Publish</a></li>
                        <li clientidmode="Static" runat="server" id="liEvalution" visible="false"><a href="#dvEvalution">Evalution</a></li>
                        <li clientidmode="Static" runat="server" id="li1" visible="false"><a href="#dvEvalution">Evalution</a></li>
                    </ul>
                        
                 
                 
            
                 
                   
                  
                  
                   
                    <div id="dvEvalution" runat="server" clientidmode="Static">
                        <asp:HiddenField ID="hdnIs_Freeze" runat="server" /> 
                        <asp:Button ID="btnFreezeEnvelop" Visible="false" runat="server" Text="Freeze Envelop" />
                        <asp:Button ID="btnSenarioAnalysis" Visible="false" runat="server" Text="Comparative Statement" />
           <asp:UpdatePanel ID="UpdatePanel17" runat="server">
               <ContentTemplate>

                     <asp:GridView ID="gvSupplierResponse" runat="server" Width="100%" AutoGenerateColumns="false"  DataKeyNames="Supplier_ID" AutoGenerateSelectButton="false">
                            <Columns>
                                <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier" />
                                <asp:TemplateField  HeaderText="Response">
                                    <ItemTemplate >
                                        <asp:Button Visible="false" ID="btnQualificationResponse" runat="server" Text="Qualification Envelop Response" />
                                        <asp:Button Visible="false" ID="btnTechnicalResponse" runat="server" Text="Technical Envelop Response" />
                                        <asp:Button ID="btnCommercialResponse" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="CommericalOpenResponse" Text="Commercial Envelop Response" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField   HeaderText="Award">
                                    <ItemTemplate >
                                     
                                        <asp:Button ID="btnAward" runat="server" OnClientClick="return AwardConfirmation(this);"  CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Awardsubmit" Text="Award" />
                                         <asp:Button ID="btnCancelAward" runat="server" OnClientClick="return CancelConfirmation();"   CssClass="gvSupplierResponseButtonCancelAward"  CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="CancelAwardsubmit" Text="Cancel Award" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
               </ContentTemplate>
               </asp:UpdatePanel>
                                   
                    </div>
                </div>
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

        //////function user(Obj) {

        //////    var row = Obj.parentNode.parentNode;
        //////    var rowIndex = row.rowIndex - 1;
        //////    var suppliername = row.cells[0].innerHTML;
        //////    alert(suppliername);
        //////    if (Obj.checked == true) {
        //////        var suppliername  = Text;
        //////    }

        //////}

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
            var suppliername = row.cells[0].innerHTML;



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
            $('#showme2').hide();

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
            if (button.defaultValue == "Edit") {
                var gridrows = $("#gvAttachmentDetail tbody tr");
                var Suppliergridrows = $("#gvSupplierAttachmentDetail tbody tr");

                for (var i = 0; i < Suppliergridrows.length; i++) {
                    Suppliergridrows[i].cells[0].className = "ShowCell";
                }

                for (var i = 0; i < gridrows.length; i++) {
                    gridrows[i].cells[0].className = "ShowCell";
                }

                button.value = "Cancel";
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
                button.value = "Edit";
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
