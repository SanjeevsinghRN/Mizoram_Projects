<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginhCon.aspx.cs" Inherits="hConnect_hConnectLogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <title>MSHCS</title>
    <link rel="stylesheet" href="" type="text/css" id="hConStyle" runat="server" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../js/jquery-1.12.4.js"></script>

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

        function submitValues() {

            $("#hidPassword").val($("#txtpassword").val());
            $("#hidUsername").val($("#txtusername").val());
            $("#hidCaptcha").val($("#txtValidateCaptcha").val());
            $("#hidEnterCaptcha").val($("#txtCaptcha").val());

            $("#txtusername").val('');
            $("#txtpassword").val('');
            $("#txtValidateCaptcha").val('');
            $("#txtCaptcha").val('');
            //$("#txtpassword").removeAttr('readonly');  
            var uname = $("#hidUsername").val();
            var pwd = $("#hidPassword").val();
            var valcatcha = $("#hidCaptcha").val();
            var entercatcha = $("#hidEnterCaptcha").val();
            if ((uname.length < 3) || (uname.length > 50)) {
                if (uname.length < 3) {
                    getFields(uname, pwd, valcatcha, entercatcha);
                    alert("Enter User Name");
                    txtusername.focus();
                    return false;
                }
                else {
                    getFields(uname, pwd, valcatcha, entercatcha);
                    alert("Enter a Valid User Name ");
                    txtusername.focus();
                    return false;
                }
            }
            else {
                if (uname.length < 3) {
                    getFields(uname, pwd, valcatcha, entercatcha);
                    alert("Enter User Name ");
                    txtusername.focus();
                    return false;
                }
            }
            if ((pwd.length < 3) || (pwd.length > 50)) {
                if (pwd.length < 3) {
                    getFields(uname, pwd, valcatcha, entercatcha);
                    alert("Enter Password ");
                    txtpassword.focus();
                    return false;
                }
                else {
                    getFields(uname, pwd, valcatcha, entercatcha);
                    alert("Enter a Valid Password ");
                    txtpassword.focus();
                    return false;
                }
            }
            else {
                if (pwd.length < 3) {
                    getFields(uname, pwd, valcatcha, entercatcha);
                    alert("Enter Password ");
                    txtpassword.focus();
                    return false;
                }
            }
            var Captchatext = valcatcha;
            //alert(Captchatext);
            if (entercatcha.length != 4) {
                getFields(uname, pwd, valcatcha, entercatcha);
                alert("Please Enter 4 digit Captcha");
                document.getElementById("<%=txtCaptcha.ClientID%>").focus();
                    return false;
                }
                else {
                    if (entercatcha != Captchatext) {
                        getFields(uname, pwd, valcatcha, entercatcha);
                        alert("Please Enter Correct Captcha");
                        document.getElementById("<%=txtCaptcha.ClientID%>").focus();
                    return false;
                }
            }
            //document.getElementById('Submit1').style.visibility = 'hidden';
            $("#Submit1").css("display", "none");
            //setTimeout('$("#Submit1").css("display", "none")', 10000);
            callTimeout();
            return true;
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
</head>
<body ondragstart="return false" draggable="false">
    <center>
<td >
                    <img  alt="" src="../images_hcon/cm1.jpg" id="Img1" />
                </td>
        <table style="width: 840px" cellpadding="0" cellspacing="0" id="Table2">
            <tr>
               <%--<td>
                    <img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
                </td>--%>
                <td class="headerContent2" valign="middle" align="center" style="width: 100%">TAMILNADU CHIEF MINISTER'S COMPREHENSIVE HEALTH INSURANCE SCHEME
                </td>
                <td>
                    <img alt="" src="" runat="server" id="hconlogo" visible="false" />
                </td>
            </tr>
            <tr class="contentBack">
                <td colspan="3" valign="middle" align="center" style="width: 100%;">
                    <br />
                    <br />
                    <table style="text-align: left; width: 45%">
                        <tr>
                            <td style="width:40%">User Id:</td>
                            <td style="width:60%">
                                <input id="txtusername" name="txtusername" type="text" maxlength="50" autocomplete="off" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width:40%">Password:</td>
                            <td style="width:60%">
                                <input id="txtpassword" name="txtpassword" type="password" autocomplete="off" value="" maxlength="50" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr class="contentBack">
                <td colspan="3" valign="middle" align="center" style="width: 100%;">
                    <form id="form2" runat="server" autocomplete="off" oncontextmenu="return false">
			<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
                        <table style="text-align: left; width: 45%">    
                            <tr>
                                <td style="width:40%">Enter Captcha Text:
                                </td>
                                <td style="width:60%">
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                         <ContentTemplate>
                                    <input id="txtCaptcha" runat="server" maxlength="4" autocomplete="off" />
                                    </ContentTemplate>
                                        <Triggers>                                            
                                            <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
                                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                                        </Triggers>
                                    </asp:UpdatePanel>  
                                </td>
                               
                            </tr>

                            <tr>
                                <td>
                                    <input id="hidUsername" name="hidUsername" type="hidden" />
                                    <input id="hidPassword" name="hidPassword" type="hidden" />
                                    <input id="hidEnterCaptcha" name="hidEnterCaptcha" type="hidden" />
                                    <input id="hidCaptcha" name="hidCaptcha" type="hidden" />
                                </td>
                                <td style="width: 65%">
                                    <input id="Submit1" type="submit" value="Log-In" class="formbutton" runat="server" onserverclick="Submit1_ServerClick" onclick="return submitValues();" />&nbsp;
                                    <input id="Reset1" type="reset" value="Reset" class="formbutton" onclick="Reset_Fomtext(txtusername, txtpassword, txtCaptcha);" /></td>
                            </tr>

                            <tr>
                                <td></td>
                                <td>
                                    <table cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td>                                                

					   <asp:UpdatePanel ID="UpdatePanel_captcha" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                   <asp:Image ID="imgCaptcha" runat="server" />
                                                   <input ID="txtValidateCaptcha"    runat="server"  style="width:0px; height:0px; background-color:#f6f6ff; border:0px;"  />
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
                                                    <asp:AsyncPostBackTrigger ControlID="Submit1" />
                                                </Triggers>
                                            </asp:UpdatePanel>

					   </td>
                                            <td valign="left">&nbsp;&nbsp;
                                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" OnClick="BtnRefresh_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            
                            <tr>
                                <td colspan="2">
                                    <a href="ForgotPassword.aspx">Forgot Password?</a>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <a runat="server" visible="false" href="#" onclick="window.open('Dashboard.aspx','Dashboard','width=1000, height=1100, top=0, left=0, scrollbar=yes, Fullscreen=yes, menus=no');">Dashboard</a>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="2">
                                    <a visible="false" href="../hospempanel/instruction.aspx" runat="server" id="a_newempanel">New Empanelment Request</a><br />

                                    <a visible="false" id="A1" href="../LabSync/SearchOnlineEmpanellmentRequest.aspx" runat="server">Search Empanelment Request</a><br />

                                    
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="LBLMessage" runat="server" ForeColor="Red"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="Submit1" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>


                        <table>
                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="always">
                                        <ContentTemplate>
                                            <asp:Panel ID="PanelHCReferral" runat="server" Style="display: none;" CssClass="modalPopup" Width="720px"> 
                                                    <iframe id="iframeChangePwd"  runat="server" width="100%" height="340px"></iframe>                                                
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
                                                        <br />Enter OTP : <asp:TextBox ID="txtOTP" runat="server" OnKeyPress="javascript:return allownumbers(event);"  Width="150px" MaxLength="6" style="margin-left: 0px"></asp:TextBox>
                                                       <asp:Label ID="lblOTP" runat="server" Font-Size="13px" ForeColor="#003366" Visible="False"></asp:Label> 
                                                       <br /><asp:Button ID="btn_Login" runat="server" Text="Login"  Height="28px" Font-Bold="True" OnClientClick="return OTPValidation();" OnClick="btn_Login_Click"  />
                                                        <asp:Button ID="btn_Generate" runat="server" Text="Generate OTP" Height="28px" Font-Bold="True" OnClick="btn_Generate_Click"  Visible="false"  />
                                                       <br /> <br />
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
                </td>
            </tr>

            <tr style="border-top-color: #7e9fff">
                <td colspan="3" align="right" class="bluecontent" style="background-image: url('ajaxtabs/shade.gif')">Powered By <a href="http://www.remedinet.com/">remedinet.com
                        <img alt="Remedinet" src="../images/logo.png" style="border: 0;" /></a>
                </td>
            </tr>

        </table>
    </center>
</body>
</html>