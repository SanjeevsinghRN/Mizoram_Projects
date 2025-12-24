<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="hConnect_Registration" %>

<!DOCTYPE html>
<html lang="en-US">
<head>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <title>Remedinet : Online Payer-Provider Healthcare Data Exchange Platform</title>
     <link rel="icon" href="../NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="shortcut icon" href="../NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="apple-touch-icon" href="../NewUI_V4/img/favicon_io/apple-touch-icon.png" sizes="180x180" />
    <link rel="icon" href="../NewUI_V4/img/favicon_io/favicon-32x32.png" sizes="32x32" type="image/png" />
    <link rel="icon" href="../NewUI_V4/img/favicon_io/favicon-16x16.png" sizes="16x16" type="image/png" />
    <link href="../NewUI_V4/css/Login.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />--%>
    <link rel="stylesheet" href="" type="text/css" id="hConStyle" runat="server" />
    <script type="text/javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" src="../js/jquery-1.12.4.js"></script>
    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />--%>
   <%-- <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.8/css/intlTelInput.css" />--%>
    <link href="../NewUI_V4/css/Login.css" rel="stylesheet" />
 
</head>
<body class="system-fonts" ondragstart="return false" draggable="false">
    <div class="header">
        <div class="logo">
            <img src="../NewUI_V4/img/health-care-logo.png" alt="Mizoram Logo" id="hconlogo" runat="server" />
        </div>
        <div class="header-text">
            Health & Family Welfare Department, Government of Mizoram
        </div>
        <div class="logo">
            <img src="../NewUI_V4/img/PMJAY-Preview.png" alt="PMJAY Logo" id="pmjay_logo" />
        </div>
    </div>

    <div class="container-wrapper">
        <div class="card-layout">
            <div class="header__content">
                <h1 class="header__content__heading__medium">Registration Form</h1>
                <p class="header__content__subheading"></p>
            </div>
            <form id="form2" runat="server" autocomplete="off" oncontextmenu="return false" onsubmit="return submitValues();">
                <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
                <div class="form-row">
                    <div class=" col-md-6 ">
                        <label for="txtmobileNo">Mobile Number</label>
                        <div class="intl-tel-input ">
                            <input id="txtmobileNo" runat="server" maxlength="10" class="form-control" placeholder="9999999999" oninput="validateMobileNumberDigits()" onblur="validateMobileNumber()" />
                            <button type="button" class="btn__tertiary--medium" id="getOtpMobile">Get OTP</button>
                        </div>
                        <div id="mobileOtpMessage" class="otp-message"></div>
                        <div id="mobileOtpSection" class="otp-section otp-input">
                            <input type="text" maxlength="1" class="form-control" id="txtMobileOtp1" />
                            <input type="text" maxlength="1" class="form-control" id="txtMobileOtp2" />
                            <input type="text" maxlength="1" class="form-control" id="txtMobileOtp3" />
                            <input type="text" maxlength="1" class="form-control" id="txtMobileOtp4" />
                        </div>
                    </div>

                    <div class=" col-md-6 ">
                        <label for="txtemailId">Email ID</label>
                        <div class="input-icon-container">
                            <i class="fa fa-envelope input-icon"></i>
                            <input type="text" class="form-control" id="txtemailId" placeholder="Enter Your Email ID" />
                            <button type="button" class="btn__tertiary--medium" id="getOtpEmail">Get OTP</button>
                        </div>
                        <div id="emailOtpMessage" class="otp-message"></div>
                        <div id="emailOtpSection" class="otp-section otp-input">
                            <input type="text" maxlength="1" class="form-control" id="txtEmailOtp1" />
                            <input type="text" maxlength="1" class="form-control" id="txtEmailOtp2" />
                            <input type="text" maxlength="1" class="form-control" id="txtEmailOtp3" />
                            <input type="text" maxlength="1" class="form-control" id="txtEmailOtp4" />
                        </div>
                    </div>

                    <asp:UpdatePanel ID="UpdatePanel_captcha" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class=" col-md-6 " runat="server">
                                <div id="divCaptcha" class="input-icon-container captcha_class" runat="server">
                                    <asp:Image ID="imgCaptcha" runat="server" Width="270.5px" Style="border-radius: 25px;height:35px" />
                                    <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="../NewUI_V4/img/refresh.jpg"
                                        Width="80px" Height="35px" OnClick="btnRefresh_Click"
                                        CssClass="refresh-button" ToolTip="Refresh Captcha" Style="border-radius: 20px;padding-left:5px;" />
                                </div>
                                <div class="captcha_class">
                                    <label for="txtCaptcha">Enter Captcha</label>
                                    <div class="input-icon-container" style="width:277.5px;">
                                        <input id="txtCaptcha" name="txtCaptcha" type="text" maxlength="4" autocomplete="off" runat="server" placeholder="Enter Captcha Text" style="width:253px;"/>
                                    </div>
                                </div>
                                <input id="txtValidateCaptcha" name="txtValidateCaptcha" type="text" maxlength="4" runat="server" style="background-color: #f6f6ff; display: none" />
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>

                <div class="button-container">
                    <input type="submit" id="Submit1" runat="server" class="btn__primary--large" value="Register" />
                </div>
            </form>
        </div>
    </div>

    <div class="powered-by">
        Powered by <a href="http://www.remedinet.com/" target="_blank">
            <img alt="Remedinet" src="../NewUI_V4/img/logo.fw.png" style="border: 0; height: 20px" /></a>
    </div>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.8/css/intlTelInput.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.8/js/intlTelInput.min.js"></script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var input = document.querySelector("#txtmobileNo");
            window.intlTelInput(input, {
                initialCountry: "in",
                onlyCountries: ["in"],
                separateDialCode: true,
            });

            function moveToNextInput(currentInput, nextInput) {
                currentInput.addEventListener('input', function () {
                    if (this.value.length >= this.maxLength) {
                        nextInput.focus();
                    }
                });
            }

            const otpInputs = document.querySelectorAll('.otp-input input');
            for (let i = 0; i < otpInputs.length - 1; i++) {
                moveToNextInput(otpInputs[i], otpInputs[i + 1]);
            }

            otpInputs[0].focus();
        });

        function validateMobileNumberDigits() {
            var input = document.getElementById('txtmobileNo');
            input.value = input.value.replace(/[^0-9]/g, ''); // Allow only numbers
        }

        function validateMobileNumber() {
            var input = document.getElementById('txtmobileNo');
            var mobileNumber = input.value;
            var messageElement = document.getElementById('mobileOtpMessage');

            if (mobileNumber.length !== 10) {
                messageElement.textContent = "Please enter a valid 10-digit mobile number.";
                return false;
            }
            return true;
        }

        document.getElementById('getOtpMobile').addEventListener('click', function () {
            if (validateMobileNumber()) {
                var mobileNumber = document.getElementById('txtmobileNo').value;
                sendOtp('mobile', mobileNumber);
            }
        });

        document.getElementById('getOtpEmail').addEventListener('click', function () {
            var email = document.getElementById('txtemailId').value;
            if (validateEmail(email)) {
                sendOtp('email', email);
            }
        });

        function validateEmail(email) {
            var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailPattern.test(email)) {
                document.getElementById('emailOtpMessage').textContent = "Please enter a valid email address.";
                return false;
            }
            return true;
        }

        function sendOtp(type, identifier) {
            var otpSection = type === 'mobile' ? document.getElementById('mobileOtpSection') : document.getElementById('emailOtpSection');
            var otpMessage = type === 'mobile' ? document.getElementById('mobileOtpMessage') : document.getElementById('emailOtpMessage');
            var getOtpButton = type === 'mobile' ? document.getElementById('getOtpMobile') : document.getElementById('getOtpEmail');

            // Show OTP section
            otpSection.style.display = 'block';

            // Display message
            otpMessage.textContent = "OTP has been sent to " + identifier + ". It will expire in 60 seconds.";

            // Update button text and disable it
            getOtpButton.textContent = 'Resend OTP';
            getOtpButton.disabled = true;

            // Start the timer
            var timer = 60;
            var interval = setInterval(function () {
                timer--;
                getOtpButton.textContent = 'Resend OTP (' + timer + 's)';
                if (timer <= 0) {
                    clearInterval(interval);
                    getOtpButton.textContent = 'Resend OTP';
                    getOtpButton.disabled = false;
                }
            }, 1000);
        }
    </script>
</body>
</html>
