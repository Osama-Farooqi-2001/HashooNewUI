<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucLogin.ascx.vb" Inherits="PublicUserControls_ucLogin" %>
<script src="../Scripts/jquery-1.7.2.min.js"></script>
<script src="../Scripts/Validation/validators.js"></script>
<style>
    p {
        margin-top: 5px;
        margin-bottom: 5px;
    }
</style>
<asp:UpdatePanel runat="server">
    <ContentTemplate>
        <asp:LoginView ID="lgnMain" runat="server">
            <AnonymousTemplate>
                <asp:Login ID="LoginCntrl" runat="server" SkinID="ah-login-container" OnLoggingIn="LoginCntrl_LoggingIn">
                    <LayoutTemplate>
                        <div>
                            <div class="ah-logo" style="margin-left: 125px;">
                                <asp:Image ID="imglogo" runat="server" ImageUrl="~/images/newimageassets/Hashoo Hotels Pvt Ltd.png" Height="110px" Width="99px" />
                            </div>

                            <h2 style="text-align: center; color: #555353; font-size: 20px; margin: 12px 0; font-weight: 100;">Sign in</h2>
                            <p class="error-text">
                                <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
                            </p>
<%--                            <p class="error-text">
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="Username" Display="None" SetFocusOnError="true" ValidationGroup="Login">
                                </asp:RequiredFieldValidator>
                            </p>--%>
                            <asp:TextBox ID="Username" TabIndex="1" runat="server" SkinID="ah-fancy-textbox" autocomplete="off" ToolTip="Enter Username" placeholder="Username"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" Display="None" ValidationGroup="Login" SetFocusOnError="true" ControlToValidate="Password"></asp:RequiredFieldValidator>
                            <asp:TextBox ID="Password" TabIndex="2" runat="server" SkinID="ah-fancy-textbox" autocomplete="off" AutoCompleteType="Disabled" TextMode="Password" placeholder="Password"></asp:TextBox>
                            <%--<p>Domain</p>--%>
                            <asp:TextBox ID="Domain" Visible="false" runat="server" SkinID="textbox-login" ToolTip="Enter Domain" Style="width: 70%; border-radius: 14px; height: 16px; outline: none;"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDomain" runat="server" Display="None" ValidationGroup="Login" SetFocusOnError="true" ControlToValidate="Domain"></asp:RequiredFieldValidator>
                            <div class="remember-box">
                            </div>
                            <div id="box-button-wrapper">
                                <asp:Button ID="btnClick" TabIndex="3" runat="server" SkinID="ah-btn" ValidationGroup="Login" Text="Next" OnClick="btnClick_Click" CommandName="Login" />
                                <asp:HiddenField ID="hdnPinCode" runat="server" />
                            </div>

                            <div class="box-links" style="text-align:center;top: 6px;">
                                <asp:HyperLink ID="hypForgetPassword" runat="server" SkinID="ah-forget-link" TabIndex="4" NavigateUrl="~/ForgotPassword.aspx" Text="Forgot Password?"></asp:HyperLink>
                            </div>
                        </div>
                    </LayoutTemplate>
                </asp:Login>
            </AnonymousTemplate>
        </asp:LoginView>
    </ContentTemplate>
</asp:UpdatePanel>
 <asp:UpdatePanel ID="u" runat="server">
    <ContentTemplate>
        <div id="divCompanies" runat="server" visible="false">
            <div class="AHDashboardRow">
                <div class="ah-logo" style="margin-left: 135px;">
                                <asp:Image ID="imglogo" runat="server" ImageUrl="~/images/newimageassets/logo.png" Height="112px" Width="108px" />
                            </div>

                <h1 style="display: block; font-size: 14px !important; text-align: center; color: #0c3c7d; line-height: 44px;">Select a company to continue</h1>
                <div class="AHColumnTwo za-keep-in-center">
                    <div>
                        <div>
                            <dl id="AHRightSideMenuListView">
                                <asp:ListView ID="lstCompany" runat="server" DataKeyNames="CompanyID">
                                    <ItemTemplate>
                                        <dd>
                                            <asp:LinkButton runat="server" CommandName="Select" CommandArgument='<%# Eval("CompanyID") %>'><%# Eval("CompanyName") %></asp:LinkButton>
                                            <div id="DivhidenShow" runat="server" style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 4px 0; padding: 0;"></div>
                                        </dd>
                                    </ItemTemplate>
                                </asp:ListView>
                            </dl>

                        </div>
                    </div>
                    <br />
                    <br />
                    <asp:LoginStatus ID="loginstatus" runat="server" LogoutText="Sign Out" OnLoggingOut="LoginStatus_LoggingOut" />
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
