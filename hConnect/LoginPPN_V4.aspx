<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginhCon.aspx.cs" Inherits="hConnect_hConnectLogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html lang="en-US">
<head runat="server">
    <style>
        .danger {
            color: red;
            font-weight: bold;
        }
    </style>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <title>MSHCS</title>

    <link rel="stylesheet" href="" type="text/css" id="hConStyle" runat="server" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../js/jquery-1.12.4.js"></script>

    <link rel="icon" href="../NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="shortcut icon" href="../NewUI_V4/img/favicon_io/favicon.ico" type="image/x-icon" />
    <link rel="apple-touch-icon" href="../NewUI_V4/img/favicon_io/apple-touch-icon.png" sizes="180x180" />
    <link rel="icon" href="../NewUI_V4/img/favicon_io/favicon-32x32.png" sizes="32x32" type="image/png" />
    <link rel="icon" href="../NewUI_V4/img/favicon_io/favicon-16x16.png" sizes="16x16" type="image/png" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />
    <link href="../NewUI_V4/css/Login.css" rel="stylesheet" />
    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            document.getElementById('txtusername').value = '';
            document.getElementById('txtpassword').value = '';
        });
    </script>
    <script language="javascript" type="text/javascript">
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


        $('document').ready(function () {
            //For disabling Chrome Autocomplete
            $("#txtpassword").attr('autocomplete', 'pre' + Math.random(0, 100000000));
            $("#txtusername").attr('autocomplete', 'pre' + Math.random(0, 100000000));
            $("#txtCaptcha").attr('autocomplete', 'pre' + Math.random(0, 100000000));
            $("#txtValidateCaptcha").attr('autocomplete', 'pre' + Math.random(0, 100000000));
        });

        function CallFunctionOnEnter(event) {
            if (event.keyCode === 13) { // Enter key code
                event.preventDefault(); // Prevent postback
                //submitValues(); // Call your custom JavaScript function
                document.getElementById("Submit1").click();
                return true; // Stop further propagation
            }
            return true;
        }

        function submitValues() {
            $("#hidPassword").val($("#txtpassword").val());
            $("#hidUsername").val($("#txtusername").val());
            $("#hidCaptcha").val($("#txtValidateCaptcha").val());
            $("#hidEnterCaptcha").val($("#txtCaptcha").val());

            var uname = $("#hidUsername").val();
            var pwd = $("#hidPassword").val();
            var valcatcha = $("#hidCaptcha").val();
            var entercatcha = $("#hidEnterCaptcha").val();

            if ((uname.length < 3) || (uname.length > 50)) {
                if (uname.length < 3) {
                    alert("Enter User Name");
                } else {
                    alert("Enter a Valid User Name");
                }
                getFields(uname, pwd, valcatcha, entercatcha);
                $("#txtusername").focus();
                return false;
            }

            if ((pwd.length < 3) || (pwd.length > 50)) {
                if (pwd.length < 3) {
                    alert("Enter Password");
                } else {
                    alert("Enter a Valid Password");
                }
                getFields(uname, pwd, valcatcha, entercatcha);
                $("#txtpassword").focus();
                return false;
            }

            if (entercatcha.length != 4) {
                alert("Please Enter 4 digit Captcha");
                getFields(uname, pwd, valcatcha, entercatcha);
                document.getElementById("<%=txtCaptcha.ClientID%>").focus();
                return false;
            } else if (entercatcha != valcatcha) {
                alert("Please Enter Correct Captcha");
                getFields(uname, pwd, valcatcha, entercatcha);
                document.getElementById("<%=txtCaptcha.ClientID%>").focus();
                return false;
            }

            $("#Submit1").css("display", "none");
            callTimeout();

            // Clear the input fields after a successful form submission
            //$("#txtusername").val('');
            //$("#txtpassword").val('');
            //$("#txtValidateCaptcha").val('');
            //$("#txtCaptcha").val('');

            return true;
        }

        function getFields(uname, pwd, valcatcha, entercatcha) {
            $("#txtusername").val(uname);
            $("#txtpassword").val(pwd);
            $("#txtValidateCaptcha").val(valcatcha);
            $("#txtCaptcha").val(entercatcha);
        }

        var callTimeout = function () {
            setTimeout(function () {
                $("#Submit1").css("display", "initial");
            }, 10000);
        }

        function getFields(uname, pwd, valcatcha, entercatcha) {

            document.getElementById("txtusername").value = uname;
            document.getElementById("txtpassword").value = pwd;
            document.getElementById("txtValidateCaptcha").value = valcatcha;
            document.getElementById("txtCaptcha").value = entercatcha;
        }

        function Reset_Fomtext(username, password, captcha) {
            username.value = "";
            password.value = "";
            captcha.value = "";
            document.getElementById("txtusername").value = "";

            $("#hidPassword").val('');
            $("#hidUsername").val('');
            $("#hidEnterCaptcha").val('');

            document.getElementById('<%=btnRefresh.ClientID%>').click();
        }

        var callTimeout = function () {
            setTimeout(function () { $("#Submit1").css("display", "initial"); }, 10000);
        }
    </script>

    <script type="text/javascript">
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
        document.oncontextmenu = function () {
            return false;
        };
    </script>

    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', () => {
            const passwordInput = document.getElementById('txtpassword');
            const visibilityToggle = document.getElementById('txtpassword-visibility-toggle');
            const txtCaptcha = document.getElementById('<%= txtCaptcha.ClientID %>');
            const errorCaptcha = document.getElementById('error-for-captcha');

            visibilityToggle.addEventListener('click', () => {
                if (passwordInput.type === 'password') {
                    passwordInput.type = 'text';
                    visibilityToggle.textContent = 'Hide'; // Update button text
                } else {
                    passwordInput.type = 'password';
                    visibilityToggle.textContent = 'Show'; // Update button text
                }
            });

            txtCaptcha.addEventListener('input', () => {
                if (txtCaptcha.value.trim() !== '') {
                    errorCaptcha.classList.add('hidden');
                } else {
                    errorCaptcha.classList.remove('hidden');
                }
            });
        });

    </script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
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
        });
    </script>

</head>
<body class="text-center" ondragstart="return false" draggable="false">
    <header>
        <div class="header">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-1"></div>
                    <div class="col-1 align-content-center">
                        <div class="logo">
                            <img src="../NewUI_V4/img/Logo.png" alt="Mizoram Logo" id="hconlogo" runat="server" class="img-fluid" />
                        </div>
                    </div>
                    <div class="col-8 header-text container-fluid" style="align-content: center;">Mizoram State Health Care Society Government of Mizoram</div>
                    <div class="col-1">
                        <div class="logo">
                            <img src="../NewUI_V4/img/PMJAY-Preview.png" alt="PMJAY Logo" id="pmjay_logo" />
                        </div>
                    </div>
                    <div class="col-1"></div>
                </div>
            </div>
        </div>
    </header>
    <div class="d-flex justify-content-center align-items-center vh-100">
        <div class="container-wrapper text-start">
            <div class="card-layout">
                <div class="header__content">
                    <h1 class="header__content__heading__medium">Sign in</h1>
                    <p class="header__content__subheading"></p>
                </div>
                <form id="form2" runat="server" autocomplete="off" oncontextmenu="return false">
                    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
                    <input type="text" name="fakeusernameremembered" style="display: none;" />
                    <input type="password" name="fakepasswordremembered" style="display: none;" />
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Label ID="LBLMessage" runat="server" ForeColor="Red"></asp:Label>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                        </Triggers>
                    </asp:UpdatePanel>

                    <div class="form-group col-md-12">
                        <label for="txtusername">User Id<span class="danger">*</span></label>
                        <div class="intl-tel-input">
                            <input id="txtusername" name="txtusername" type="text" class="medium-text" maxlength="50" autocomplete="new-username" autofocus="User Id" runat="server" placeholder="Enter User Id" />
                        </div>
                    </div>

                    <div class="form-group col-md-12">
                        <label for="txtpassword">Password<span class="danger">*</span></label>
                        <div class="input-icon-container">
                            <input id="txtpassword" name="password" type="password" maxlength="50" autocomplete="new-password" runat="server" placeholder="Enter Your Password" class="form-control password-input" />
                            <i class="fa fa-eye-slash password-toggle" id="togglePassword" aria-hidden="true"></i>
                        </div>
                    </div>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-group col-md-12">
                                <label for="txtmobileNo">Enter Captcha<span class="danger">*</span></label>
                                <div class="intl-tel-input input-group-sm">
                                    <input id="txtCaptcha" name="txtCaptcha" type="text" maxlength="4" placeholder="Please Enter Captcha" autocomplete="off" runat="server" onkeypress="return CallFunctionOnEnter(event);" />
                                    <asp:UpdatePanel ID="UpdatePanel_captcha" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="captcha-container">
                                                <asp:Image ID="imgCaptcha" runat="server" Style="border-radius: 25px;" CssClass="img-fluid" Width="80%" />
                                                <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="../NewUI_V4/img/refresh.jpg" Width="40px" Height="40px" OnClick="BtnRefresh_Click" CssClass="refresh-button" ToolTip="Refresh Captcha" TabIndex="-1" />
                                                <input id="txtValidateCaptcha" name="txtValidateCaptcha" type="text" maxlength="4" runat="server" style="background-color: #f6f6ff; display: none" />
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
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <div>
                        <input id="hidUsername" name="hidUsername" type="hidden" />
                        <input id="hidPassword" name="hidPassword" type="hidden" />
                        <input id="hidEnterCaptcha" name="hidEnterCaptcha" type="hidden" />
                        <input id="hidCaptcha" name="hidCaptcha" type="hidden" />
                    </div>
                    <br />
                    <div class="login__form_action_container" style="text-align: center;">
                        <input id="Submit1" type="submit" value="Sign in" class="btn__primary--large form__button--floating" runat="server" onserverclick="Submit1_ServerClick" onclick="return submitValues();" />
                        <input id="Reset1" type="reset" value="Reset" class="btn__primary--large form__button--floating" onclick="Reset_Fomtext(txtusername, txtpassword, txtCaptcha);" />
                    </div>
                    <br />
                    <a href="ForgotPassword.aspx" class="btn-link forgot-password" data-cie-control-urn="forgot-password-btn">Forgot password?</a>
                    <table class="form-table" style="display: none">
                        <tr>
                            <td colspan="2">
                                <a runat="server" visible="false" href="#" onclick="window.open('Dashboard.aspx','Dashboard','width=1000, height=1100, top=0, left=0, scrollbar=yes, Fullscreen=yes, menus=no');">Dashboard</a>
                            </td>
                        </tr>

                        <tr>
                            <td colspan="2">
                                <a visible="false" href="../hospempanel/instruction.aspx" runat="server" id="a_newempanel">New Empanelment Request</a><br />
                                <a visible="false" id="A1" href="../LabSync/SearchOnlineEmpanellmentRequest.aspx" runat="server">Search Empanelment Request</a><br />
                            </td>
                        </tr>
                    </table>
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
                                            <asp:Button ID="btn_Generate" runat="server" Text="Generate OTP" Height="28px" Font-Bold="True" OnClick="btn_Generate_Click" Visible="false" />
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


                </form>
            </div>
        </div>
    </div>
    <footer class="footer mt-auto">
        <div class="container">
            <div class="powered-by">
                <p class="text-center form-label small text-white-50">&copy;2024 Government of Mizoram. All rights reserved.</p>
                <span style="display: none;">Powered by <a href="http://www.remedinet.com/" target="_blank">
                    <img alt="Remedinet" src="../NewUI_V4/img/logo.fw.png" style="border: 0; height: 20px" /></a></span>
            </div>
        </div>
    </footer>
</body>
</html>

