<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="hConnect_ChangePassword" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>remedinet.com: Indian Healthcare Doctor Search and Appointment Schedule Platform </title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

    <script language="javascript" type="text/javascript">
        function clearPassword() {
            form2.hidOldPassword.value = TxtOldPassword.value;
            form2.hidPasswords.value = TxtPasswords.value;
            form2.hidRePassword.value = TxtRePassword.value;

            TxtOldPassword.value = "";
            TxtPasswords.value = "";
            TxtRePassword.value = "";
        }

        function CheckPassword() {

            form2.hidOldPassword.value = TxtOldPassword.value;
            form2.hidPasswords.value = TxtPasswords.value;
            form2.hidRePassword.value = TxtRePassword.value;

            TxtOldPassword.value = "";
            TxtPasswords.value = "";
            TxtRePassword.value = "";

            if (form2.hidOldPassword.value.length < 3) {
                alert("Please Enter Your Old Password");
                TxtOldPassword.focus();
                return false;
            }
            if (form2.hidPasswords.value.length < 8) {
                alert("Please Enter Your New Passsword(Min 8 Character)");
                TxtPasswords.focus();
                return false;
            }
            if (form2.hidRePassword.value.length < 8) {
                alert("Please Re Enter Your New Password (Min 8 Character)");
                TxtRePassword.focus();
                return false;
            }
            if (form2.hidRePassword.value != hidPasswords.value) {
                alert("Re Entered Password Doesn't Match");
                TxtRePassword.focus();
                return false;
            }
            if (document.getElementById('<%=DDLSecQuestion.ClientID %>').value == "0") {
                alert("Please Select the Security Question");
                document.getElementById('<%=DDLSecQuestion.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtSecAnswer.ClientID%>').value.length < 3) {
                alert("Please Enter Secret Answer (Min 3 Character)");
                document.getElementById('<%=TxtSecAnswer.ClientID%>').focus();
                return false;
            }
            if (document.getElementById('<%=txtEmail.ClientID%>').value.length < 5) {
                alert("Please Enter a Valid Email");
                document.getElementById("<%=txtEmail.ClientID%>").focus();
                return false;
            }
            if (!echeck(document.getElementById('<%=txtEmail.ClientID%>').value)) {
                return false;
            }

            var IsValid = true;
            if (IsValid && document.getElementById('<%=TxtSecAnswer.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSecAnswer.ClientID%>").value, "Security Answer");
            }
            return IsValid;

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
     <form id="form2" runat="server" autocomplete="off">
    <div class="container-fluid">
        <div id="accordion1">
            <div id="Div_SpecialityDetails" class="card">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse1">Change your Password</a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3"><label for="LblUserId" class="form-label small">User Id</label>
                                <asp:Label ID="LblUserId" runat="server" CssClass="form-control disabled small"></asp:Label>
                            </div>
                            <div class="col-sm-3"><label for="TxtOldPassword" class="form-label small">Old Password <sup>*</sup></label>
                                <input id="TxtOldPassword" name="TxtOldPassword" type="password" autocomplete="off" value="" maxlength="50" class="form-control small"/>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtPasswords" class="form-label small"><span style="vertical-align: super">New Password<sup>*</sup></span></label>
                                <input id="TxtPasswords" name="TxtPasswords" type="password" autocomplete="off" value="" maxlength="50" class="form-control small"/>
                            </div>
                            <div class="col-sm-3"><label for="TxtRePassword" class="form-label small">Confirm New Password<sup>*</sup></label>
                                <input id="TxtRePassword" name="TxtRePassword" type="password" autocomplete="off" value="" maxlength="50" class="form-control small"/>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-6"><label for="DDLSecQuestion" class="form-label small">Security Question<sup>*</sup></label>
                                <asp:DropDownList ID="DDLSecQuestion" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-6"><label for="TxtSecAnswer" class="form-label small">Security Answer<sup>*</sup></label>
                                <asp:TextBox ID="TxtSecAnswer" runat="server" MaxLength="60" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div id="tr_email" runat="server" class="row">
                            <div class="col-sm-6"><label for="txtEmail" class="form-label small">Email ID<sup>*</sup></label>
                                <asp:TextBox ID="txtEmail" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <br />
                                <asp:Label ID="LBLMessage1" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="verdana" Font-Size="12px"></asp:Label><br />
                                <br />
                                <input id="hidOldPassword" name="hidOldPassword" type="hidden" />
                                <input id="hidPasswords" name="hidPasswords" type="hidden" />
                                <input id="hidRePassword" name="hidRePassword" type="hidden" />
                                <asp:Button ID="BtnUpdateAccount" runat="server" Visible="false" CssClass="btn btn-primary btn-sm" OnClick="BtnUpdateAccount_Click" OnClientClick="return CheckPassword();" Text="Update" />
                                <asp:Button ID="btnClose" runat="server" CssClass="btn btn-primary btn-sm" Text="Close" OnClientClick="return clearPassword();" OnClick="btnClose_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
         </form>
</body>
</html>
