<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="hConnect_ForgotPassword" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>remedinet.com: Indian Healthcare Doctor Search and Appointment Schedule Platform </title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;600&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <%--<link href="../NewUI_V4/css/Login.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../js/jquery-1.12.4.js"></script>
    <script language="javascript" type="text/javascript">
        document.write(getCalendarStyles());
    </script>

    <script language="javascript" type="text/javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();

    </script>

    <script language="javascript" type="text/javascript">

        function FinalValidation() {

            if (document.getElementById('<%=TextUserName.ClientID%>').value.length < 3) {
                alert("Please enter the user id");
                document.getElementById("<%=TextUserName.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=DDLSecQuestion.ClientID %>').value == "0") {
                alert("Please Select the Security Question");
                document.getElementById('<%=DDLSecQuestion.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TextAns.ClientID%>').value.length < 3) {
                alert("Please Enter a Valid Answer");
                document.getElementById("<%=TextAns.ClientID%>").focus();
                return false;
            }
            var IsValid = true;
            if (document.getElementById('<%=TextAns.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TextAns.ClientID%>").value, "Answer");
                if (!IsValid) {
                    return false;
                }
            }
            if (document.getElementById('<%=TextEmail.ClientID%>').value.length < 5) {
                alert("Please Enter a Valid Email");
                document.getElementById("<%=TextEmail.ClientID%>").focus();
                return false;
            }


            if (document.getElementById('<%=TextWordVerify.ClientID%>').value.length != 6) {
                alert("Please Enter 6 Digit Captcha Value");
                document.getElementById("<%=TextWordVerify.ClientID%>").focus();
                return false;
            }
            return echeck(document.getElementById('<%=TextEmail.ClientID%>').value);
        }


        function PasswordValidation() {

            form2.hidPassword.value = TextPassword.value;
            form2.hidRePassword.value = TextRePassword.value;

            TextPassword.value = "";
            TextRePassword.value = "";

            if (form2.hidPassword.value.length < 8 || document.getElementById('<%=TextAns.ClientID%>').value.length > 30) {
                alert("Enter a Valid Password");
                TextPassword.focus();
                return false;
            }
            if (form2.hidRePassword.value.length < 8 || form2.hidRePassword.value.length > 30) {
                alert("Re-enter password");
                TextRePassword.focus();
                return false;
            }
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
</head>
<body ondragstart="return false" draggable="false">
    <header class="header" flat="" style="background-color: rgb(255, 255, 255); z-index: 999;">
        <div class="container-fluid row col-md-12">
            <div class="col-md-3 text-center">
                <img src="../NewUI_V4/img/Logo.png" alt="Mizoram Logo" id="Img2" runat="server" class="img-fluid" height="80" width="80" />&nbsp;&nbsp;&nbsp;
                <img src="../NewUI_V4/img/MHSSP.png" alt="MHSSP Logo" id="pmjay_logo" class="img-fluid" height="80" width="80" />
            </div>
            <div class="col-md-6 text-center">
                <h4>MUHCS - PMJAY</h4>
                <%--<h5>Beneficiary Identification System (BIS)</h5>--%>
            </div>
            <div class="col-md-3"></div>
        </div>
    </header>
    <div class="d-flex justify-content-center align-items-center vh-110">
                <div class="container-100" style="border-bottom: 3px solid #0e81c9; border-start-start-radius: 30px; border-end-end-radius: 30px;">
                    <div class="header__content text-center" style="padding: 2px 0px 2px 0px; background: linear-gradient(#292e94, #0b8cd0); border-start-start-radius: 30px;">
                        <img src="../images/ICONS/Icon_User.png" class="img-fluid" style="max-height: 30px;" alt="" />
                        <h6 class="text-center" style="color: white;"><b>Reset Password</b></h6>
                        <p class="header__content__subheading"></p>
                    </div>
                    <div class="card-layout" style="padding: 0px 5px 5px 5px;">
                        <form id="form1" autocomplete="off" oncontextmenu="return false" runat="server">
                            <div runat="server" id="MainTable">
                                <div class="form-group col-md-12" runat="server" id="TR9">
                                    <asp:Label ID="LabelPasswordReset" runat="server" CssClass="red"></asp:Label>
                                </div>
                                <div class="form-floating mb-3">
                                    <asp:TextBox ID="TextUserName" runat="server" CssClass="form-control form-control-mizoram" MaxLength="50" autocomplete="new-username" autofocus="User Id" placeholder="Enter User Id"></asp:TextBox>
                                    <label for="">User ID<sup>*</sup></label>
                                </div>
                                <div class="form-floating mb-3" runat="server" id="TR1">
                                    <asp:DropDownList ID="DDLSecQuestion" runat="server" CssClass="form-select form-select-login small-text" autocomplete="new-username" autofocus="Security Question" placeholder="Select Security Question"></asp:DropDownList>
                                    <label for="">Security Question<sup>*</sup></label>
                                </div>
                                <div class="form-floating mb-3" runat="server" id="TR2">
                                    <asp:TextBox ID="TextAns" runat="server" MaxLength="50" CssClass="form-control form-control-mizoram" autocomplete="new-username" autofocus="Security Answer" placeholder="Enter Security Answer"></asp:TextBox>
                                    <label for="">Security Answer<sup>*</sup></label>
                                </div>
                                <div class="form-group col-md-12" runat="server" id="TR3" visible="false">
                                    <label for="">Date of Birth<sup>*</sup></label>
                                    <div class="intl-tel-input">
                                        <input id="txtFromDate" runat="server" enableviewstate="true" maxlength="10" style="width: 121px"
                                            type="text" />
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img src="../images/calendar.jpg" id="IMG1" alt="" /></a>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"></div>
                                    </div>
                                </div>
                                <div class="form-floating mb-3" runat="server" id="TR4">
                                    <asp:TextBox ID="TextEmail" runat="server" MaxLength="50" CssClass="form-control form-control-mizoram" autocomplete="new-username" autofocus="Email Id" placeholder="Enter Email Id"></asp:TextBox>
                                    <label for="">Email Id<sup>*</sup></label>
                                </div>
                                <div class="form-floating mb-3" runat="server" id="TR5">
                                    <asp:TextBox ID="TextWordVerify" runat="server" MaxLength="6" CssClass="form-control form-control-mizoram" autocomplete="new-username" autofocus="Captcha Text" placeholder="Enter Captcha Text"></asp:TextBox>
                                    <label for="">Enter Captcha Text<sup> *</sup></label>
                                    <div runat="server" id="TR10">
                                        <asp:Image ID="imgCaptcha" runat="server" Style="border-radius: 25px; height: 35px; vertical-align: central;" CssClass="img-fluid" />
                                        <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="../NewUI_V4/img/refresh.jpg"
                                            Width="40px" Height="35px"
                                            OnClick="btnRefresh_Click"
                                            CssClass="refresh-button mt-0" ToolTip="Refresh Captcha" TabIndex="-1" />
                                    </div>
                                </div>
                                <div class="form-group col-md-12" runat="server" id="TR7">
                                </div>
                                <div class="form-group col-md-12 text-center" runat="server" id="TR8">
                                    <asp:Button ID="BtnSubmit" runat="server" Text="Reset Password" CssClass="btn btn-primary" OnClick="BtnSubmit_Click" />
                                </div>
                            </div>
                        </form>
                        <form id="form2" autocomplete="off" oncontextmenu="return false" runat="server" visible="false">
                            <div id="tblReset" style="display: none">
                                <div class="form-group col-md-12">
                                    <label for="">Choose New password<sup>*</sup></label>
                                    <div class="intl-tel-input">
                                        <input id="TextPassword" name="TextPassword" type="password" autocomplete="off" value="" maxlength="50" />
                                    </div>
                                </div>
                                <div class="form-group col-md-12">
                                    <label for="">Re-enter password<sup>*</sup></label>
                                    <div class="intl-tel-input">
                                        <input id="TextRePassword" name="TextRePassword" type="password" autocomplete="off" value="" maxlength="50" />
                                    </div>
                                </div>
                            </div>
                            <div id="Table2">
                                <div class="form-group col-md-12 text-center">
                                    <input id="hidPassword" name="hidPassword" type="hidden" />
                                    <input id="hidRePassword" name="hidRePassword" type="hidden" />
                                    <asp:Button ID="BtnSavePassword" runat="server" Text="Save" CssClass="btn__primary--large form__button--floating" OnClick="BtnSavePassword_Click" />
                                </div>
                            </div>
                        </form>
                        <div class="form-group col-md-12">
                            <div class="text-center">
                                <asp:Label ID="LBLMessage_PasswordReset" runat="server" Style="font-size: 20px;"></asp:Label>
                                <img alt="" src="" runat="server" id="hconlogo" visible="false" />
                            </div>
                        </div>
                    </div>
                </div>
    </div>
    <footer>
        <div class="footer content-wh">
            <div style="max-width: 1154px; margin: auto;">
                <div class="flex justify-between footer-large-font">
                    <div>
                        STATE HEALTH AGENCY (SHA) | MIZORAM
                    </div>
                </div>

                <div class="flex q-mt-md footer-small-font" style="display: grid; grid-template-columns: 1fr 1fr 1fr 1fr;">

                    <div>

                        <span style="font-family: Poppins; font-size: 16px; font-weight: 600; color: rgb(253, 255, 255);">PORTALS
                        </span>
                        <br>

                        <div class="q-mt-sm" style="font-size: 14px; font-weight: normal !important;">
                            <a href="#" class="" style="text-decoration: none; color: rgb(253, 255, 255);">BIS</a>
                        </div>
                        <br>
                    </div>

                    <div>
                        <span style="font-family: Poppins; font-size: 16px; font-weight: 600; color: rgb(253, 255, 255);">LEGAL
                        </span>
                        <br>

                        <div class="q-mt-sm" style="font-size: 14px;">
                            <a href="#" class="" style="text-decoration: none; color: rgb(253, 255, 255);">Terms and Condition</a>
                        </div>
                    </div>
                </div>

                <div class="row justify-between q-mt-md codl-12">

                    <div class="col-xs-1 col-sm-1">
                        <img src="login_assets/mschs.png" width="90" height="95">
                    </div>
                    <div class="col-xs-5 col-sm-5">
                        Mizoram State Health Care Society,
                        <br>
                        -cum-
                        <br>
                        State Health Agency AB PM-JAY, Mizoram<br>
                        Department of Health &amp; Family Welfare,<br>
                        Dinthar Aizawl - 796001<br>
                        <br>
                    </div>
                    <div class="col-xs-2 col-sm-2">
                        Contact:<br>
                        14555 (Toll Free)<br>
                        8794444407<br>
                        9366588506
                    </div>


                </div>
            </div>
        </div>
    </footer>
</body>
</html>
