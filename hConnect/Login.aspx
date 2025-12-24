<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPPN_BIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!DOCTYPE html>
<html lang="en">
<head>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>MUHCS</title>
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.css" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <style type="text/css">
        html, body {
            display: flex;
      flex-direction: column;
        }

        .header {
            height: auto !important;
        }

        .page-wrapper {
            display: flex;
            flex-direction: column;
            min-height: 100vh;
        }

        main {
            flex: 1;
        }

        .page-footer {
            background: transparent linear-gradient(98deg, #6d4fb3 0%, #165FC7 100%);
            color: white;
            padding: 5px 0;
            flex-shrink: 0;
        }

        ul.checklist {
            list-style: none;
            padding-left: 0;
            margin: 0;
        }

            ul.checklist li {
                background-color: #e8eff5;
                padding: 12px 16px;
                margin-bottom: 10px;
                border-radius: 6px;
                font-family: 'Calibri', sans-serif;
                font-size: 16px;
                color: #333;
            }

                ul.checklist li::before {
                    content: '✔';
                    color: black; /* Green checkmark */
                    margin-right: 10px;
                }

        .radio-button-item {
            padding-left: 10px !important; /* Adjust this value as needed */
        }

        .form-control input[type="radio"] {
            margin: 5px !important; /* Adjust the space between radio buttons */
        }

        .btn-primary.btn-sm {
            font-size: 0.75rem !important;
            height: 30px !important;
            line-height: 1 !important;
            color: #fff !important;
            border: 1px solid #0d6efd !important;
            box-shadow: none !important;
            cursor: pointer;
            border-radius: 4px;
            padding: 2px 10px !important;
            margin-top: 12px !important;
        }

        .btn-compact {
            font-size: 0.75rem !important;
            padding: 4px 12px !important;
            line-height: 1 !important;
            height: 32px !important;
            min-width: 80px;
        }

        #Div_LoginButton {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 16px;
            margin-top: 5px;
            flex-wrap: nowrap;
            padding-left: 80px;
            margin-bottom: 10px;
        }

            #Div_LoginButton input {
                display: inline-block;
                min-width: 100px;
                text-align: center;
                font-size: 0.85rem;
                padding: 6px 14px;
                border-radius: 6px;
                box-shadow: none;
                background-color: #5E44E2;
                color: #fff;
                border: none;
            }

            #Div_LoginButton .btn-filled-secondary {
                background-color: transparent;
                color: #5E44E2;
                border: 2px solid #5E44E2;
                font-weight: 600;
                padding: 6px 14px;
                border-radius: 6px;
                min-width: 100px;
                text-align: center;
                font-size: 0.85rem;
                cursor: pointer;
            }

        @media (max-width: 768px) {
            .header {
                height: 60px; /* or 20px if you want very small */
            }

            .q-page {
                margin-top: 60px; /* same as header height */
            }
        }
    </style>
    <script type="text/javascript">
        function validateLoginAs() {
            var rbl = document.getElementById('<%= Rbl_LoginAs.ClientID %>');
            var selectedValue = null;
            for (var i = 0; i < rbl.getElementsByTagName('input').length; i++) {
                if (rbl.getElementsByTagName('input')[i].checked) {
                    selectedValue = rbl.getElementsByTagName('input')[i].value;
                    break;
                }
            }
            if (selectedValue == null) {
                //alert("Please select Login As (Beneficiary or Operator).");
                document.getElementById('<%= LBLMessage.ClientID %>').innerText = "Please select Login As (Beneficiary or Operator).";
                return false;
            }

            return true;
        }
        function validateMobileNumber(event) {
            const inputField = event.target;
            const value = inputField.value;
            inputField.value = value.replace(/[^0-9]/g, '');
            if (validateLoginAs()) {
                var rblItems = document.getElementsByName('<%= Rbl_LoginAs.ClientID %>');
                for (var i = 0; i < rblItems.length; i++) {
                    rblItems[i].disabled = true;
                }
                document.getElementById('<%= LBLMessage.ClientID %>').innerText = "";
                if (inputField.value.length > 10) {
                    inputField.value = inputField.value.slice(0, 10);
                }
                if (inputField.value.length == 10) {
                    document.getElementById('<%=Div_AuthMode.ClientID %>').style.display = "flex";
                    document.getElementById('<%=Div_Captcha.ClientID %>').style.display = "flex";
                }
            }
            else {
                inputField.value = inputField.value.slice(0, 0);
            }
        }
        function validateOneTimePassword(event) {
            const inputField = event.target;
            const value = inputField.value;

            // Remove non-numeric characters
            inputField.value = value.replace(/[^0-9]/g, '');

            // Ensure the length does not exceed 6 digits
            if (inputField.value.length > 10) {
                inputField.value = inputField.value.slice(0, 6);
            }
        }
        function allownumbers(e) {
            var a = e.charCode;
            return ((a >= 48 && a <= 57));
        }

        function OTPValidation() {
            if (document.getElementById('<%=txtOTP.ClientID %>').value.length < 6) {
                alert("Please Enter OTP No(6 digit)!!");
                document.getElementById('<%=txtOTP.ClientID %>').focus();
                return false;
            }

            var numbers = /^[0-9]+$/;
            if (document.getElementById('<%=txtOTP.ClientID%>').value.match(numbers)) {
                return true;
            }
            else {
                alert('Please Enter OTP No in Numbers !!');
                document.getElementById('<%=txtOTP.ClientID %>').focus();
                return false;
            }
            return false;
        }

        function CallFunctionOnEnter(event) {
            if (event.keyCode === 13) { // Enter key code
                event.preventDefault(); // Prevent postback
                //submitValues(); // Call your custom JavaScript function
                document.getElementById("Submit1").click();
                return true; // Stop further propagation
            }
            return true;
        }
        var callTimeout = function () { setTimeout(function () { $("#Submit1").css("display", "initial"); }, 10000); }
        /*var callTimeout = function () { setTimeout(function () { $("#Submit1").css("display", "initial"); }, 10000); }*/
        function Reset_Fomtext(username, password, captcha) {
            username.value = "";
            password.value = "";
            captcha.value = "";

            $("#hidPassword").val('');
            $("#hidUsername").val('');
            $("#hidEnterCaptcha").val('');

            document.getElementById('<%=btnRefresh.ClientID%>').click();
        }
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        //document.oncontextmenu = function () {
        //    return false;
        //};

        document.addEventListener('DOMContentLoaded', () => {
            const passwordInput = document.getElementById('txtpassword');
            //const visibilityToggle = document.getElementById('txtpassword-visibility-toggle');
            const txtCaptcha = document.getElementById('<%= txtCaptcha.ClientID %>');
            const errorCaptcha = document.getElementById('error-for-captcha');

            //visibilityToggle.addEventListener('click', () => {
            //    if (passwordInput.type === 'password') {
            //        passwordInput.type = 'text';
            //        visibilityToggle.textContent = 'Hide'; // Update button text
            //    } else {
            //        passwordInput.type = 'password';
            //        visibilityToggle.textContent = 'Show'; // Update button text
            //    }
            //});

            txtCaptcha.addEventListener('input', () => {
                if (txtCaptcha.value.trim() !== '') {
                    errorCaptcha.classList.add('hidden');
                } else {
                    errorCaptcha.classList.remove('hidden');
                }
            });
        });
    <%--document.addEventListener('DOMContentLoaded', function () {
        var togglePassword = document.getElementById('togglePassword');
        var passwordInput = document.getElementById('<%= txtpassword.ClientID %>');

        togglePassword.addEventListener('click', function () {
            // Toggle the type attribute
            const type = passwordInput.getAttribute('type') === 'password' ? 'text' : 'password';
            passwordInput.setAttribute('type', type);

            // Toggle the eye icon
            this.classList.toggle('fa-eye');
            this.classList.toggle('fa-eye-slash');
        });
    });--%>
        <%--function ShowHideLoginDetailsDiv(type) {
            if (type == "load") {
                document.getElementById('<%=Div_LoginAs%>').style.display = "flex";
                document.getElementById('<%=Div_MobileNo%>').style.display = "flex";
                document.getElementById('<%= Div_Captcha.ClientID %>').style.display = "flex";
                document.getElementById('<%= Div_OTP.ClientID %>').style.display = "none";
                document.getElementById('<%= Div_LoginButton.ClientID %>').style.display = "none";
            }
            else if (type == "otp") {
                //document.getElementById('<%= Div_OTP_Timer.ClientID %>').innerText = "You can now resend the OTP.";
                document.getElementById('<%=Div_LoginAs%>').style.display = "none";
                document.getElementById('<%= Div_Captcha.ClientID %>').style.display = "none";
                document.getElementById('<%= Div_OTP.ClientID %>').style.display = "flex";
                document.getElementById('<%= Div_LoginButton.ClientID %>').style.display = "flex";
            }
            else if (type == "otp_rollback") {
                //document.getElementById('<%= Div_OTP_Timer.ClientID %>').innerText = "You can now resend the OTP.";
                document.getElementById('<%=Div_LoginAs%>').style.display = "none";
                document.getElementById('<%= Div_Captcha.ClientID %>').style.display = "flex";
                document.getElementById('<%= Div_OTP.ClientID %>').style.display = "none";
                document.getElementById('<%= Div_LoginButton.ClientID %>').style.display = "none";
            }
            else if (type == "login") {

            }

        }--%>
    </script>
</head>
<body>
    <div class="page-wrapper">
        <header class="header" style="background-color: #5E44E2; z-index: 999; height: 80px;">
            <div class="d-flex align-items-center justify-content-between flex-wrap w-100 position-relative">
                <div class="d-flex align-items-center gap-3 flex-shrink-1 p-3">
                    <img src="../NewUI_V4/img/Logo.png" alt="Mizoram Logo" id="hconlogo" runat="server" class="img-fluid" style="max-height: 55px;" />
                    <img src="../NewUI_V4/img/MHSSP.png" alt="MHSSP Logo" id="pmjay_logo" class="img-fluid" style="max-height: 55px;" />
                </div>
                <div class="position-absolute top-50 start-50 translate-middle text-center d-none d-md-block">
                    <div class="fw-bold text-white text-uppercase header-title fs-6 fs-sm-5 fs-md-4 fs-lg-3">
                        Mizoram Universal Healthcare Scheme (MUHCS)
                    </div>
                </div>
                <!-- Mobile title (stacked and visible) -->
                <div class="text-center d-block d-md-none mt-2">
                    <div class="fw-bold text-white text-uppercase header-title-mobile">
                        Mizoram Universal Healthcare Scheme (MUHCS)
                    </div>
                </div>
                <div class="invisible d-flex align-items-center gap-3 flex-shrink-1">
                    <img src="../NewUI_V4/img/Logo.png" class="img-fluid" id="hconlogo_mobile" runat="server" style="max-height: 50px;" alt="" />
                    <img src="../NewUI_V4/img/MHSSP.png" class="img-fluid" style="max-height: 50px;" alt="" />
                </div>
            </div>
        </header>
        <main class="q-page">
            <form id="form2" runat="server" autocomplete="off" oncontextmenu="return false">
                <div class="content container-fluid">
                    <main class="q-page">
                        <div class="justify-between row container-fluid">
                            <div class="col-sm-6">
                                <br />
                                <div class="container-75 text-center">
                                    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="LBLMessage" runat="server" ForeColor="Red"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                                            <asp:AsyncPostBackTrigger ControlID="btn_Generate" />
                                            <asp:AsyncPostBackTrigger ControlID="Btn_AadhaarOTP" />
                                            <asp:AsyncPostBackTrigger ControlID="Btn_FingerprintOTP" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="container-fluid d-flex justify-content-center align-items-center">
                                    <div class="w-100" style="max-width: 400px;">
                                        <div class="bg-white shadow rounded overflow-hidden">
                                            <!-- Header -->
                                            <div class="text-center py-2 px-2" style="background: linear-gradient(90deg, #292e94, #0b8cd0);">
                                                <h5 class="text-white text-uppercase fw-bold m-0">Sign In</h5>
                                            </div>

                                            <!-- Login Form -->
                                            <form action="LoginPPN_BIS.aspx" class="p-3">
                                                <asp:UpdatePanel ID="Upl_AuthMode" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>

                                                        <!-- Login As -->
                                                        <div id="Div_LoginAs" runat="server" class="form-floating mb-3 mx-2">
                                                            <asp:RadioButtonList ID="Rbl_LoginAs" runat="server" CssClass="form-control border-0 small-text" RepeatDirection="Horizontal"
                                                                Font-Size="Small" CellPadding="2" CellSpacing="5" AutoPostBack="true"
                                                                OnSelectedIndexChanged="Rbl_LoginAs_SelectedIndexChanged">
                                                                <asp:ListItem Value="B" Text="Beneficiary" Selected="True"></asp:ListItem>
                                                                <asp:ListItem Value="O" Text="Operator"></asp:ListItem>
                                                            </asp:RadioButtonList>
                                                            <label for="Rbl_LoginAs">Login as <span class="text-danger">*</span></label>
                                                        </div>

                                                        <!-- Mobile Number -->
                                                        <div id="Div_MobileNo" runat="server" class="px-3">
                                                            <div class="form-floating mb-3">
                                                                <input id="Txt_MobileNumber" runat="server" type="text" class="form-control"
                                                                    maxlength="10" placeholder="Enter Mobile Number" oninput="validateMobileNumber(event);" />
                                                                <label for="Txt_MobileNumber">Mobile Number <span class="text-danger">*</span></label>
                                                            </div>
                                                        </div>
                                                        <!-- Captcha -->
                                                        <div class="px-3" style="display: none;" id="Div_Captcha" runat="server">
                                                            <div class="form-floating w-100 mb-3 position-relative">
                                                                <input id="txtCaptcha" runat="server" type="text" class="form-control pe-5 w-50"
                                                                    maxlength="4" placeholder="Please Enter Captcha" />
                                                                <label for="txtCaptcha">Enter Captcha <span class="danger">*</span></label>

                                                                <asp:UpdatePanel ID="UpdatePanel_captcha" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <div class="position-absolute w-50 top-50 end-0 translate-middle-y input-group-row">
                                                                            <asp:Image ID="imgCaptcha" runat="server" CssClass="img-fluid" Width="80%"
                                                                                Style="border-radius: 25px; min-height: 2em; margin-left: 20px;" />
                                                                            <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="../NewUI_V4/img/refresh.jpg"
                                                                                Width="40px" Height="32px" CssClass="refresh-button" ToolTip="Refresh Captcha" TabIndex="-1"
                                                                                OnClick="BtnRefresh_Click" />
                                                                            <input id="txtValidateCaptcha" runat="server" type="text" maxlength="4"
                                                                                style="background-color: #f6f6ff; display: none;" />
                                                                        </div>

                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="txtCaptcha" />
                                                                        <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
                                                                        <asp:AsyncPostBackTrigger ControlID="Submit1" />
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </div>
                                                        </div>
                                                        <!-- Auth Mode -->
                                                        <div id="Div_AuthMode" runat="server" class="row mb-3" style="display: none;">
                                                            <div class="col-8">
                                                                <div class="form-floating position-relative ">
                                                                    <asp:DropDownList ID="Ddl_AuthMode" runat="server" CssClass="form-select"
                                                                        Style="border: 1px solid #DCF0FA; height: calc(3.5rem + 2px);" AutoPostBack="true"
                                                                        OnSelectedIndexChanged="Ddl_AuthMode_SelectedIndexChanged">
                                                                        <asp:ListItem Value="M" Text="Mobile OTP" />
                                                                        <asp:ListItem Value="A" Text="Aadhaar OTP" Enabled="false" />
                                                                        <asp:ListItem Value="F" Text="Aadhaar Finger-print" Enabled="false" />
                                                                    </asp:DropDownList>
                                                                    <label for="Ddl_AuthMode">Auth Mode <span class="text-danger">*</span></label>

                                                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <div class="px-3 py-2">
                                                                                <div id="Div_OTP_Timer" runat="server" class="text-primary small" style="white-space: nowrap;"></div>
                                                                            </div>

                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                                                                            <asp:AsyncPostBackTrigger ControlID="btn_Generate" />
                                                                            <asp:AsyncPostBackTrigger ControlID="Btn_AadhaarOTP" />
                                                                            <asp:AsyncPostBackTrigger ControlID="Btn_FingerprintOTP" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>


                                                            <!-- OTP Buttons -->
                                                            <div class="col-4 text-center">
                                                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:Button
                                                                            ID="btn_Generate"
                                                                            runat="server"
                                                                            Text="Send OTP"
                                                                            CssClass="btn btn-primary btn-sm"
                                                                            ToolTip="OTP Validation"
                                                                            Style="padding: 2px 8px; font-size: 12px; line-height: 1;"
                                                                            OnClick="btn_Generate_Click" />
                                                                        <asp:HiddenField ID="Hdn_OTP" runat="server" Value="Send OTP" />
                                                                        <asp:HiddenField ID="Hdn_IsOTPTimer" runat="server" Value="false" />
                                                                        <asp:LinkButton ID="Btn_AadhaarOTP" runat="server" CssClass="btn btn-outline-primary w-100 mb-1 btn-sm"
                                                                            Text="Send OTP" ToolTip="Aadhaar Validation" Visible="false" />
                                                                        <asp:ImageButton ID="Btn_FingerprintOTP" runat="server" ImageUrl="../NewUI_V4/img/Fingerprint.png"
                                                                            CssClass="w-100" Width="30px" Height="30px" ToolTip="Fingerprint Validation"
                                                                            TabIndex="-1" Visible="false" />
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="btn_Generate" />
                                                                        <asp:AsyncPostBackTrigger ControlID="Btn_AadhaarOTP" />
                                                                        <asp:AsyncPostBackTrigger ControlID="Btn_FingerprintOTP" />
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </div>
                                                        </div>




                                                        <!-- OTP -->
                                                        <div class="px-3" style="display: none;" id="Div_OTP" runat="server">
                                                            <div class="form-floating mb-3">
                                                                <input id="Txt_OTP" runat="server" type="text" class="form-control"
                                                                    maxlength="6" placeholder="Enter OTP"
                                                                    oninput="validateOneTimePassword(event);"
                                                                    onkeypress="return CallFunctionOnEnter(event);" />
                                                                <label for="Txt_OTP">OTP <span class="text-danger">*</span></label>
                                                            </div>
                                                        </div>

                                                        <!-- Buttons -->
                                                        <div id="Div_LoginButton" runat="server" class="form-group w-75 input-group-row text-center" style="display: none;">
                                                            <input id="Submit1" type="submit" value="LOGIN" class="btn-filled-primary half-width" runat="server" onserverclick="Submit1_ServerClick" />&nbsp;&nbsp;&nbsp;
                                        <input id="Reset1" type="reset" value="Clear" class="btn-filled-secondary half-width" onserverclick="Reset1_ServerClick" style="display: none;" />
                                                            <asp:Button ID="Btn_Reset" runat="server" Text="RESET" CssClass="btn-filled-secondary half-width" OnClick="Btn_Reset_Click" />
                                                        </div>

                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="Ddl_AuthMode" />
                                                        <asp:AsyncPostBackTrigger ControlID="btn_Generate" />
                                                        <asp:AsyncPostBackTrigger ControlID="Btn_AadhaarOTP" />
                                                        <asp:AsyncPostBackTrigger ControlID="Btn_FingerprintOTP" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </form>
                                        </div>
                                    </div>
                                </div>
                                <div>
                                    <input id="hidUsername" name="hidUsername" type="hidden" />
                                    <input id="hidPassword" name="hidPassword" type="hidden" />
                                    <input id="hidEnterCaptcha" name="hidEnterCaptcha" type="hidden" />
                                    <input id="hidCaptcha" name="hidCaptcha" type="hidden" />
                                </div>
                                <div class="form-group col-md-12" style="display: none;">
                                    <label for="txtpassword" class="form-label">Password<span class="danger">*</span></label>
                                    <div class="input-icon-container">
                                        <input id="txtpassword" name="password" type="password" maxlength="50" autocomplete="new-password" runat="server" placeholder="Enter Your Password" class="form-control password-input" />
                                        <i class="fa fa-eye-slash password-toggle" id="togglePassword" aria-hidden="true"></i>
                                    </div>
                                </div>
                                <%--<a href="ForgotPassword.aspx" class="btn-link forgot-password" data-cie-control-urn="forgot-password-btn" style="display: none;">Forgot password?</a>--%>

                                <%-- <div class="form-group col-md-12" style="text-align: center; margin-top: 15px;">
                        <a href="../HospEmpanel/Stage1.aspx" class="btn-link" data-cie-control-urn="forgot-password-btn">New Hospital Empanelment Registration</a>
                    </div>--%>

                                <table>
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="always">
                                                <ContentTemplate>
                                                    <asp:Panel ID="PanelHCReferral" runat="server" Style="display: none;" CssClass="modalPopup" Width="720px">
                                                        <iframe id="iframeChangePwd" runat="server" width="100%" height="340px"></iframe>
                                                    </asp:Panel>
                                                    <input type="hidden" id="Hidden2" runat="server" />
                                                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                                                        BehaviorID="MPE3" RepositionMode="None" TargetControlID="Hidden2"
                                                        PopupControlID="PanelHCReferral" PopupDragHandleControlID="PanelHCReferral" DropShadow="true" />
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="always">
                                                <ContentTemplate>
                                                    <asp:Panel ID="PnlOTP" runat="server" Style="display: none;" CssClass="modalPopup" Width="320px" BackColor="#e6e6fa" HorizontalAlign="Center">
                                                        <br />
                                                        Enter OTP :
                                   
                                    <asp:TextBox ID="txtOTP" runat="server" OnKeyPress="javascript:return allownumbers(event);" Width="150px" MaxLength="6" Style="margin-left: 0px"></asp:TextBox>
                                                        <asp:Label ID="lblOTP" runat="server" Font-Size="13px" ForeColor="#003366" Visible="False"></asp:Label>
                                                        <br />
                                                        <asp:Button ID="btn_Login" runat="server" Text="Login" Height="28px" Font-Bold="True" OnClientClick="return OTPValidation();" OnClick="btn_Login_Click" />

                                                        <br />
                                                        <br />
                                                    </asp:Panel>
                                                    <input type="hidden" id="Hidden1" runat="server" />
                                                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtenderOTP" runat="server" BackgroundCssClass="modalBackground"
                                                        BehaviorID="MPE_OTP" RepositionMode="None" TargetControlID="Hidden1"
                                                        PopupControlID="PnlOTP" PopupDragHandleControlID="PnlOTP" DropShadow="true" />
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                                <script type="text/javascript">
                                    let countdown = 60;
                                    let timerInterval;

                                    function updateTimer() {
                                        const minutes = Math.floor(countdown / 60);
                                        const seconds = countdown % 60;
                                        const formattedTime = `${minutes < 10 ? '0' + minutes : minutes}:${seconds < 10 ? '0' + seconds : seconds}`;
                                        document.getElementById('<%= Div_OTP_Timer.ClientID %>').innerText = `Time remaining to resend OTP: ${formattedTime}`;
                                        if (countdown <= 0) {
                                            clearInterval(timerInterval);
                                            document.getElementById('<%= btn_Generate.ClientID %>').value = "Resend OTP";
                                            document.getElementById('<%= btn_Generate.ClientID %>').style.display = "block";
                                            document.getElementById('<%= Div_OTP_Timer.ClientID %>').innerText = "You can now resend the OTP.";


                                            document.getElementById('<%= LBLMessage.ClientID %>').innerText = "";
                                            document.getElementById('<%= Div_Captcha.ClientID %>').style.display = "flex";
                                            document.getElementById('<%= Div_OTP.ClientID %>').style.display = "none";
                                            document.getElementById('<%= Div_LoginButton.ClientID %>').style.display = "none";

                                            return;
                                        }
                                        else {
                                            document.getElementById('<%= Div_Captcha.ClientID %>').style.display = "none";
                                            document.getElementById('<%= Div_OTP.ClientID %>').style.display = "flex";
                                            document.getElementById('<%= Div_LoginButton.ClientID %>').style.display = "flex";

                                        }
                                        countdown--;
                                    }

                                    function startTimer(seconds) {
                                        countdown = seconds;
                                        clearInterval(timerInterval);
                                        document.getElementById('<%= btn_Generate.ClientID %>').style.display = "none";
                                        updateTimer();
                                        timerInterval = setInterval(updateTimer, 1000);

                                        document.getElementById('<%= LBLMessage.ClientID %>').innerText = "OTP has been sent to the mobile number.";
                                        // document.getElementById('<%= Div_AuthMode.ClientID %>').style.display = "flex";
                                        //document.getElementById('<%= Div_Captcha.ClientID %>').style.display = "flex";
                                        document.getElementById('<%= Txt_OTP.ClientID %>').value = "";
                                        document.getElementById('<%= txtCaptcha.ClientID %>').value = "";
                                    }

                                    // Hook for partial postback (if using UpdatePanel)
                                    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                                        const isResend = document.getElementById('<%= Hdn_OTP.ClientID %>').value === "Resend OTP";
                                        const isOTPTimer = document.getElementById('<%= Hdn_IsOTPTimer.ClientID %>').value === "true";
                                        if (isResend && isOTPTimer) {
                                            startTimer(120);
                                            document.getElementById('<%= Hdn_IsOTPTimer.ClientID %>').value = "false"; // reset after use
                                        }
                                    });

                                    window.onload = function () {
                                        const isResend = document.getElementById('<%= Hdn_OTP.ClientID %>').value === "Resend OTP";
                                        const isOTPTimer = document.getElementById('<%= Hdn_IsOTPTimer.ClientID %>').value === "true";

                                        if (isResend && isOTPTimer) {
                                            startTimer(60);
                                            document.getElementById('<%= Hdn_IsOTPTimer.ClientID %>').value = "false"; // reset after use
                                        }
                                    };
                                </script>
                            </div>
                            <div class="col-md-6 mt-2">
                                <%--<h3 class="text-primary mb-3" style="background: linear-gradient(98deg, #6d4fb3 0%, #165FC7 100%); -webkit-background-clip: text; -webkit-text-fill-color: transparent; background-clip: text; color: transparent;">About MUHCS</h3>--%>
                                <h4 style="font-family: 'Calibri', sans-serif;"><b>Mipui Healthcare</b></h4>
                                <p class="text-secondary" style="color: #0f2243;">
                                    Mizoram Universal HealthCare Scheme hi Mizoram mipui zawng zawng huapzo ni tura duan niin, Universal Health Coverage tih hlawhtlinna atana kailawn pawimawh tak a ni. Kan damloh nikhuaa kan inenkawlna senso phurrit ni ṭhin chhawk zangkhaina tur leh mahni sum insengso lova damdawiina a thlawna enkawlna (cashless) kan dawn theihna tur atan he scheme hi duan a ni.
                                </p>
                                <h5 style="font-family: 'Calibri', sans-serif;"><b>Key Benefits</b></h5>
                                <ul class="checklist" style="display: flex; gap: 10px; list-style: none; padding-left: 0;">
                                    <li>Universal Health Coverage</li>
                                    <li>Cashless Treatment</li>
                                </ul>
                                <ul class="checklist" style="display: flex;">
                                    <li>Financial Protection & Insurance Coverage</li>
                                </ul>
                                <ul class="checklist" style="display: flex;">
                                    <li>Digital Management & Claims Processing</li>
                                </ul>
                            </div>
                        </div>
                        <%--<div class="row col-md-12">
                <div class="flex flex-row flex-wrap d-none d-md-block" style="text-align-last: center;">
                    <a href="https://nha.gov.in/" target="_blank">
                        <img src="login_assets/nationalHealth.2a98a8f0.png" alt="" style="max-width: 200px;" /></a>
                    <a href="https://pmjay.gov.in/" target="_blank">
                        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
                    <a href="https://digitalindia.gov.in/" target="_blank">
                        <img src="data:image/png;base64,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" alt="" style="max-width: 200px;" /></a>
                    <a href="https://www.mygov.in/" target="_blank">
                        <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAiYAAADcCAMAAABzhpoiAAAApVBMVEX////8/P3r8PXy+PnxcCRBjclAbJ3BVpwbuZ2SylJqjbNNdqS0zOGBnr/K2Oed0GTf7/LV67zh8M+kvNT99/NbgavX4+0vv6bGY6TNd6/56/HzfjqUrclQls1MyLKr1nmb4dRjz7z5v5382seu593ryd/ks9Py2urA4Zzdocj1klhqptXXkL7x+enG7ueB2Mn96Nz7zLD2onCBs9v3roI9prvqpqUPUFUdAAANeklEQVR42uydCXPiuBaFLbuHEHCMAWOWQAgJOyQknfT//2tPkjdtxu6ZV9UWfb7qCUFeMoVP3XvulWwcBwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAACwkOgtg/D35G2wX/bu73vL/lsk7pcN7wfJnl7gC8TSSaVtAcGnbDtk38voc5Hsl/c5y0EmlLe+ONx/Y7sO/xE4SWeNF8KmIWRiP8Xl3xMnEtVA6e25TshAHqb6IYoW/glF7fnChkWAD/kGookgExpa7hX2LBQMtOHegB76JcrEF3OOGGhOLj5l+ylksoz69zpUPKbhHs07sZR1hNTincScg8/4tmSyvzfpYdDvmcaXNB2JalgIWScUx2N8xjclk55RDvdL8zBzvEFJ1vFLogy4AZn8Jss3xxXDyZeXn/OrxLMAa+n/W5lQFytVNKc86xChBFogmNxkNFnu9/ulQRR0XEk/fSLVxEXhG8PA3ng06fXfCOuxqX5kzxptkdw+obWy92Vqow3NxhZY3Dfpy4mEX2pClBizT7uxkk56dDAQwskpMycno2EBNxNN9llAeOupTRI9RbFRqUOSRo5QkI4Pa3J70aSQgxxO+vnuknwGSu2bFjVChDkh59xgNNkXwwNRJm+FqpaKTLyFNv0n+JUvBJMbjCZF1HDexCBTUhjx3cVwwmdvBFuLWb+bjCYDQT5ijVyyO5eJu1CyTljYlQUM7C1GE0EmTs8oEz34iMtOeGNesCbowN56NCmRiR5NRFmwaT6hM4tgApnkMhFbbL709gufLmSSO15/IXbTBK+CJQR/rUwGukxcKev4elcWIJo44hzOwicndGAhE6NMPKHWCbBsDTIxy0Touy5OmPWDTEpkEkq3YqBpApkMTDKRlp1gpQlkYo4m0rITNE0gkxKZhCdNJjCwSDrahPJQVQnuu0A00WWimVgYWEQTXSaOYmIXuHEY0cQgk1gxsGiaQCYGmciPJ8CyNSQdo0zk+4mxVBrRxCwTb4F7/W5ZJr2CN2F8WQxL0UTYXVSV877AwypumLdBgfhIvmysT/+Td+8no/2BqCr3CU2T24Y4JPnnEHXcIabdDaPeqi1EExhYYFTapd0ue6ojAGnGuYzbYwQTIIUOj0PS1EPC9ardbv8qWwNLZrsNYzeDY/lL8N7Xl9VTxmp1uazo23FblMlCWANLdtvzdDqdMOjrebuTpfLx+SLwYf6jr+I+r7gITdfIesUFYWRseA4s2U7vVCbbmSiT4w+Bn8Y/G/0U93nBdWiyRMJrGpGDSRZIDpM7E5NDEVJkCTxGxmDyKO7ygWvRXN4vT+2rjNVJv9lheleGIJQXUSY/Pk1/+1Pc4xjhYjS5kKlQyS95BQHZlIuEMd2kOvl4rMo60beUc2CDGxtKqkQippw4MSWTuwq26cmPVVknknIOHGxTXclzpUrGSpUTHe6qOUR6Snk0ZJ1XKdwg5zQ04azqhxKqEq+uSjKdSMHix7f+P/CNOqf5hE+VIhFUwr+Hi9RTCS2Nuc+Qap3j7HrOQZ3TTJWUxJJxe0yhP35pa5HIRvUlk+lhuz2cdbuy05KK7j2kzUdckUb6kosukKfV8/r9PaTE/tfX6bRYLGgcWZy+/LQSVmqcadZPIxtVKVO2JTpeLYl/VhbM4E+juden53dpwoZ4Ycy//TGI03FyVlokQhqJ1DL5QNSCV/Wos8fK9htoWCU8XruVbYuNyX/kqtrJOpmwtPMpKUExJ9LGn7gkDYQo9nVV46aKSNbBVpXVTs47Z6LO67xeqXPQNGkiazmYXOrceiP71zOp2GG6U+d15JJYkhAa9RZ0TGqpJJKcyWRmCFEHLdx8ljdipWm/bzTqG+9Mnmrdxid7j61pl5kcbyJ1XkfMLOQFjfqmOxOpGB6HtQ7aVgUTh8jhhO9TmnWkfHREb62JPZOn3045SjV8JjXsy8a5knU+kHMan3OkYPJe6xiptTbZGq8rkftvB+fKJPAnck7TeZZqYfE5FGRtgCelmdYUqQw5U63sFab3juitNR2pzrmIl9kzrSx45vlEa8WbkGsdFnJKFgtEFZPH4M8zltqvUqVcKpOtWsTUMCfavE4xDSx5FhjYRjrYcmtSHk3qOFhVJiw1yfM6n6acg8nhRhKWl8M1ZXIoba5opY48dfMdGeocTA5bUOh49bxJdXOtRCbGpvznlSlB0HSZOPVkMimVyUyXCfnWbYg0hkWwzWT9X2XyW9FEzjpJSSxFGOQcG6JJ+C9kUtObJN0VaflRYlfFaT806q2wsO/1vEk9C6sXxI4yr8PHXpBzmo/bLu2beNkzCcaqTA61+ibyvV5p2fyqlsTStB9yTkMh47IurEPClKer7bV6XdhpOhipqxnFAdx40Vieqtc3rq4362vN6Zyz4W9l/uYDi2Bt4FI9Q6zJxFDq6iqZmeuhD2U2+AWLYK0rddoXUkcm8oLpQ531JnnIkeZ1XqRO/SNWmjTXw44rV69pMpFXppnNSdk+Sjctwp3DVuDJK6ZXdWSiRIoaa2GFiCP3ST4xOWwHa6UxQmrIRF4yXb2yfiL4F7Hr+vj6jRsvLGmwyXdzjZ+9apkot1cYWiebu7K8JGWdzyOekGRJ50S5z1zXiUEmciNeXw67u3JXoDivc3zEIlhbwonalF+FVTLR7jRXdKKoRDa58hNx0Ki31J2wujj0yFWZKA71bnKIigMiRSWqx/1plAnqHMvSDss8q0v6dJP39XpskIncsOfPN9lFSVtNe76Jugzy1aQSNOqbn3aMD0saj/m831ifITakHSaU6flwOJyn6uOS9L6KKescYWBtq3au8Fw0RqY1n72mz/m8GGSCyWELeH/6bZk4m1o6mRimfD4MOQcG1t68c1UmtXQy3Ri+40t+Dhvu4rLHxdZ4ErkmE7XuNanEuMqA6FkHTRNblFIr8TzLYeF8XSXnkiVLr6qJRaPeHrznp8rvNlgrx2ynpY+tn+RfbKCbEzXroFFvE+56VR5S+KNitQmfWYlQJuftlVuzvhUDi5xjWUQJ1xfDFy+NV5fn99C4BJLMNvp36kwPu6v37ylZ54ib/ewzKYRq5Tn7rr8VE4jrEXIlLZBot81br5PpeTMjFUmEfLyKQCXWlj7Fz7pEM0r0+8cBAAAAAAAAAAAAAGAHXoDPAFRBhiPoBFSpxO+2Rq469vDge/hsgCST1oOkk7jToowCzMKAwpoMu63uXJCES1XSpdoZDaETIOiEysIv3tO3Iz94kAcBoMJoxblqqEAeCH/pxvhsQBFP5tTGxkLOmdPXsKN6FvCX484LSbgsmrAyJxjRtAN7AoibEVNtzMMwDkOXyWQUsDGqnY7reUJlTDyF5Gjx9xx9RNzEgATtwG/VoZPrhAxb/09GuAJWEPxZmXRwBeyQSYfCOiTsdUQrmw7/jf/OBtlLpzMvZOJ3pO384G56jPKmM8pOXGwstvHjH3AFrPEmrOU6ZIaBOpFRZh78LnWv9IVeTeokhJJI3s59zEOYHSW9cZkDHhZ+hBsd8fyBi+kAi4phJpM0oXTYdxeQtMgJeFLq6toi+XaHJD0WKh+2ZZ6WSNTpxrEX80KJGlWS9WZY9EjP30VPxq6AIsvEHfIauFwmxB0GwmXmMiHxQ8cVZBLPeYZhcwBzmsaGYS4TEs5Za5dAJlZHE8JSQ5jLwCCToMOkkF3mJJpkp0gbLgGfOeTTQt3EqsaZTLy0P8OSTojP3iKV0MDRmgdxwCZxOvz6DQmTTJlMWizOMJnMfUqHR5Okr++xMxHenms9DDvdRCPdtFZKosmwOD8avPYQj+QKlXR4ccN+ELM36bCJwXm3OIh6E5cnGXYqn0eiFi2OSMDrJJdwu5t5Ey8/P8ocixiqjYw4FQCf4jHJJN9hVMgk66d0aUIhfiuxt6yEYukmnSNKLWyQHt6BNbGpc8KvWtY36SQ+lP4yj50SmZB5cpkDf04ZJZUOmyak8WToJh6H+444yUHZjHNW6YjnB7YUOvyqZX0TJhO+KCnwnDKZcEmMfBo2KKkE0iVwvNZ1smiSJhseVYpowg/vYmGcbTwkjiLrm/DLm7Y/zDLhO/CFbSTvm/BfWsnK65gvQGBtEy4THl2CQiZcUXPIxLZSZz7iPiSXCStau8n6RrNMWAjJVqdkMnFCqooRr3FZNUPTGPcqPm/BFJVOdjgWKFiHG8RElEmSVYJymTguu/KuLBPucjpcJ25eB1GZsNjSzfsmeXU1gjex1KXkMuFXvLTSyXZI8lIuE8JcTjdZ2uQFrPn6wJr13On4jiQTwiamR+iu2S4Tvg5lFJfLhBtfPnFcRBPufVvDdDqP8KBBBUIzUGJEhkKrZAid3IJM2NpYlkHKZJKUK/9r5451GAShKICK3Wg1JgYm//87q5AGYtJOHWpzzoYD01V4+MKxf+liUhaT+9oOWFLdm2zjcI7JrRzUOoa9eExqP+yHmJR/g2tX6bSH55i8rubrYzIsdX6uF5NH7PqExul42XNKbzrMwhyP9SXsZVIrbkOOa+shyfv+ZO6mT3Fro2XyMfmT3Hzhjk5lLwAAAAAAAAAAAAAAAAAAAAAAAAAAAPCrntEZlPLof7pbAAAAAElFTkSuQmCC" alt="" style="max-width: 200px;" /></a>
                </div>
            </div>--%>
                    </main>
                </div>
            </form>
        </main>

        <footer class="page-footer text-white">
            <div class="container">
                <!-- Title - Reduced margin -->
                <div class="text-center mb-2">
                    <h5 class="fw-bold text-uppercase mb-0" style="font-size: 1rem;">State Health Agency (SHA) | Mizoram</h5>
                </div>
                <!-- Main Content Row - Adjusted spacing -->
                <div class="row justify-content-between text-start g-2">
                    <!-- Image + Address - Made more compact -->
                    <div class="col-lg-4">
                        <div class="d-flex w-100 text-start align-items-start">
                            <div class="me-2">
                                <img src="../NewUI_V4/img/MSCHS.jpg" class="rounded-circle" width="60" height="60" alt="MSCHS Logo" />
                            </div>
                            <div>
                                <p class="small mb-0" style="line-height: 1.3;">
                                    <strong>Mizoram State Health Care Society</strong><br />
                                    State Health Agency AB, Mizoram<br />
                                    Dept. of Health & Family Welfare,<br />
                                    Dinthar, Aizawl - 796001
                                </p>
                            </div>
                        </div>

                    </div>
                    <!-- Portals + Legal - Compact layout -->
                    <div class="col-lg-5">
                        <div class="d-flex w-100 text-start align-top">
                            <div class="me-4">
                                <h6 class="fw-semibold mb-1 small">Portals</h6>
                                <ul class="list-unstyled mb-0 small">
                                    <li><a href="#" class="text-white text-decoration-none">BIS</a></li>
                                    <li><a href="../HospEmpanel/Stage1.aspx" class="text-white text-decoration-none">Hospital Empanelment Registration</a></li>
                                </ul>
                            </div>
                            <div>
                                <h6 class="fw-semibold mb-1 small">Legal</h6>
                                <ul class="list-unstyled mb-0 small">
                                    <li><a href="#" class="text-white text-decoration-none">Terms and Conditions</a></li>
                                </ul>
                            </div>
                        </div>
                    </div>

                    <!-- Contact - Compact layout -->
                    <div class="col-lg-3">
                        <div class="w-100 text-start align-top">
                            <h6 class="fw-semibold mb-1 small">Contact</h6>
                            <p class="small mb-0" style="line-height: 1.3;">
                                <strong>Toll Free:</strong> 14555<br />
                                <strong>Phone:</strong> 8794444407<br />
                                9366588506       
                            </p>
                        </div>
                    </div>
                </div>

                <!-- Footer Bottom - Reduced padding -->
                <div class="text-center border-top border-light pt-2 ">
                    <p class="mb-0 small">&copy; 2025 Mizoram State Health Care Society. All rights reserved.</p>
                </div>
            </div>
        </footer>

    </div>
</body>
</html>


