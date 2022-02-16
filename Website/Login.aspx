<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Login" Theme="Main" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/ucLogin.ascx" TagName="ucLogin" TagPrefix="asp1" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>.::: Procure-To-Pay :::.</title> 
    <link href="~/App_Themes/Main/newCssAssets/animate.css" rel="stylesheet" type="text/css" />
    <link href="~/App_Themes/Main/newCssAssets/owl.carousel.css" rel="stylesheet" type="text/css" />
    <link href="~/App_Themes/Main/CSS/new-gui.css" rel="stylesheet" type="text/css" />
    <link href="~/App_Themes/Main/newCssAssets/fonts/css/font-awesome.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="Scripts/jquery-1.7.2.min.js"></script>
    <style type="text/css">
        @media only screen and (min-width: 400px) {
            .owlImg img {
                height: 450px !important;
            }
        }
    </style>
</head>
<body>
    <div class="AHLoaderWrapper">
        <div class="AHLoader"></div>
    </div>
    <div class="AHContainer">
        <div class="AHRow AHRowRemovePadding">
            <div class="AHSlider">
                <form id="mainForm" runat="server">
                    <asp:ToolkitScriptManager ID="tsmMain" runat="server"></asp:ToolkitScriptManager>
                    <div class="AHContainer AHShadowApply">
                        <div class="AHRow AHRowRemovePadding">
                            <div class="owl-carousel">
                                <div class="owlItem">
                                    <div class="owlImg">
                                        <img src="./App_Themes/Main/SliderImages/mager4.jpg" />
                                    </div>
                                   <%-- <div class="owlContents">
                                         <div class="owlHeading">
                                            <h3>Procure-To-Pay</h3>
                                        </div>
                                    </div>--%>
                                </div>
                            </div>
                            <div class="AHLoginControl">
                                <div class="AHContent">
                                    <div class="AHBar"></div>
                                    <div class="AHUsercontrol">
                                        <asp1:ucLogin ID="ucLogin" runat="server" />
                                        <div class="AHFooter">
                                            <span>Don't have an account? </span><a href="mailto:support.tejari@zahdangroup.com">Sign up </a>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </form>
            </div>
        </div>
        <div class="AHRow">
            <div class="AHContentVision">
                <div class="AHVisionWrapper">
                    <div class="AhMission AHPullLeft AHLightShadowApply">
                        <div class="AhHeader">
                            Mission Statement
                        </div>
                        <p style="white-space: inherit; font-size: 0.96rem; Helvetica,sans-serif !important; justify-content: center; text-align: justify; margin: 21px; color: #0c3c7d;">
                            To provide the highest quality of service to our clients, ensure long-term profitability, increase shareholder value, provide career
                                opportunities, and continuously support the betterment of the community.
                        </p>
                    </div>
                    <div class="AhVision AHPullLeft AHLightShadowApply">
                        <div class="AhHeader">
                            Vision
                        </div>
                        <p style="white-space: inherit; font-size: 0.96rem; Helvetica,sans-serif !important; justify-content: center; text-align: justify; margin: 17px; color: #0c3c7d;">
                            
                            To surpass the expectations of our clients every step of the way and be at the forefront of the international arena in every field 
                            we operate while ensuring a better future to all our stakeholders through corporate sustainability.
                        </p>
                    </div>
                    <div class="AhValues AHPullLeft AHLightShadowApply">
                        <div class="AhHeader">
                            Values
                        </div>
                        <p style="white-space: inherit; font-size: 0.96rem;Helvetica,sans-serif !important; justify-content: center; text-align: justify; margin: 18px; color: #0c3c7d;">
                            Hashoo Group believes in the betterment of every employee – our work culture embraces everyone and offers equal opportunities to further 
                                capabilities and character.
                        </p>
                    </div>
                    <div class="AhSpeakOurFacility AHPullRight">
                        <span id="AHVerticalBar"></span>
                        <dl>
                            <dt class="AHFacilityHeader">For further assistance please contact:
                            </dt>
                            <dt>Islamabad: <strong>051-4573238- 41</strong>
                            </dt>
                            <dt>Karachi: <strong>021-32271841- 4</strong>
                            </dt>
                            <dt>Lahore: <strong>042-36311848</strong>
                            </dt>
                            <dt>Email: <a href="mailto:support.tejari@zahdangroup.com" title="Send an e-mail to Helpdesk"><b>support.tejari@zahdangroup.com</b></a>
                            </dt>
                        </dl>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="AHPageFooter">
        <div class="AHCopyright AHPullLeft">
            <span>&copy; Copyright 2022 All rights reserved.</span>
        </div>
        <div class="AHPoweredBy AHPullRight">
            <span>Powered by </span>
            <img src="/App_Themes/Main/img/TejariLogo.png" />
        </div>
    </div>
    <script type="text/javascript" src="Scripts/owl.carousel.js"></script>
    <script type="text/javascript">
        $(window).load(function () {
            // PAGE IS FULLY LOADED  
            // FADE OUT YOUR OVERLAYING DIV
            $('.AHLoaderWrapper').fadeOut();

            $('.AHLoaderWrapper').fadeOut();
            $('#caretHelp').click(function () {
                $('#helpOpen').slideToggle("fast", function () {
                    // Animation complete.
                });
            });
            $('#helpClose').click(function () {
                $('#helpOpen').slideToggle("fast", function () {
                    // Animation complete.
                });
            });
        });
        $(document).ready(function () {
            $(".owl-carousel").owlCarousel({
                mouseDrag: false,
                //animateOut: 'fadeOut',
                items: 1,
                margin: 10,
                autoplay: false,
                autoplayTimeout: 10000,
                rewind: false
            });
        });
    </script>
</body>
</html>
