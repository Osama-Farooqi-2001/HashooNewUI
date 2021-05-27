<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQProject.aspx.cs" Inherits="RFQ_Setups_RFQProject" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
     <div class="content-header">
        <p>
            RFQ Project
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" style=" text-align:right" >
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <table >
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
    <br />
<br />

    <br />

    <br />


         <table align="center"; class="tbl-content" style="top: -60px;  ">
            
                <tr>
            <td align="right" >
                Project Title <span class="error">*</span>
            </td>  
            <td align="left" style="width:65%;" >
                <asp:UpdatePanel ID="upProjectTitle"  runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hdnProjectID"  runat="server" ></asp:HiddenField>
                        <asp:TextBox ID="txtProjectTitle" runat="server" MaxLength="50" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID ="rfvProjectTitle" runat="server" ControlToValidate="txtProjectTitle" SetFocusOnError="true" >*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
                      </tr>
             <tr>
           <td align="right">
                Project Description 
            </td>
            <td align="left">
                <asp:UpdatePanel ID="upProjectDescription" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtProjectDescription" TextMode="MultiLine" Width="50%" runat="server" MaxLength="50" ></asp:TextBox>
                      
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
      </tr>
             <tr>
                 <td align="right">
                
            </td>
                 <td align="left">
                      <asp:CheckBox ID="chkisactive" runat="server" Text="Active" AutoPostBack="false" ForeColor="DodgerBlue"/>
                 </td>
             </tr>
    </table>
        <table style="width:100%;text-align:center; margin-top: -60px" >
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpButtons" runat="server">
                    <ContentTemplate>
                         <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="button" ></asp:Button>
                        <asp:Button ID="btnEdit" AccessKey="R" runat="server" CssClass="button" Visible="false" CausesValidation="False" OnClick="btnEdit_Click" Text="Edit" ></asp:Button>
                       
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
</asp:Content>

