<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NewEntity.aspx.cs" Inherits="LabSync_NewEntity" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity & User Management </title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
    </script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function ValidateFields() {
            var IsValid = true;
            if (IsValid && document.getElementById('<%=DDLEntitytype.ClientID%>').value == "0") {
        alert("Please Select Entity Type");
        document.getElementById("<%=DDLEntitytype.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtEntityname.ClientID%>').value.length < 3) {
        alert("Please Enter Entity Name");
        document.getElementById("<%=TxtEntityname.ClientID%>").focus();
        return false;
    }
    if (IsValid && isSpclChar(document.getElementById("<%=TxtEntityname.ClientID%>").value) == false) {
        alert("Please Enter a Valid Entity Name");
        document.getElementById("<%=TxtEntityname.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtEntityname.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtEntityname.ClientID%>").value, "Entity name");
    }

   if (IsValid && document.getElementById('<%=TxtAddress.ClientID%>').value.length < 3) {
         alert("Please Enter Address");
         document.getElementById("<%=TxtAddress.ClientID%>").focus();
        return false;
   }

    if (IsValid && document.getElementById('<%=TxtAddress.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAddress.ClientID%>").value, "Address");
    }
    if (IsValid && document.getElementById('<%=DdlCity.ClientID%>').value == "Select Your City ") {
        alert("Please Select District");
        document.getElementById("<%=DdlCity.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=Txtpincode.ClientID%>').value.length != 6) {
        alert("Please Enter Valid pincode");
        document.getElementById("<%=Txtpincode.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=Txtpincode.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=Txtpincode.ClientID%>").value, "Postal Code");
    }

    if (IsValid && isSpclChar(document.getElementById("<%=Txtstate.ClientID%>").value) == false) {
        alert("Please Enter a Valid State Name");
        document.getElementById("<%=Txtstate.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=Txtstate.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtstate.ClientID%>").value, "State");
    }
    if (IsValid && isSpclChar(document.getElementById("<%=Txtcountry.ClientID%>").value) == false) {
        alert("Please Enter a Valid Country Name");
        document.getElementById("<%=Txtcountry.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=Txtcountry.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtcountry.ClientID%>").value, "Country");
    }
    if (IsValid && document.getElementById('<%=TxtEntityphone.ClientID%>').value.length < 3) {
        alert("Please Enter Telephone No");
        document.getElementById("<%=TxtEntityphone.ClientID%>").focus();
        return false;
    }
    if (IsValid && (document.getElementById('<%=TxtEntityphone.ClientID%>').value.length > 0) && document.getElementById('<%=TxtEntityphone.ClientID%>').value.length < 10) {
        alert("Please Enter Telephone No.(min 10 digit)");
        document.getElementById("<%=TxtEntityphone.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtEntityphone.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtEntityphone.ClientID%>").value, "Telephone");
    }
    if (IsValid && (document.getElementById('<%=TxtEntitymobile.ClientID%>').value.length > 0) && document.getElementById('<%=TxtEntitymobile.ClientID%>').value.length < 10) {
        alert("Please Enter Mobile No.(min 10 digit)");
        document.getElementById("<%=TxtEntitymobile.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtEntitymobile.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtEntitymobile.ClientID%>").value, "Mobile No");
    }
    if (IsValid && document.getElementById('<%=TxtEntityfax.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtEntityfax.ClientID%>").value, "Fax");
    }
    if (IsValid && document.getElementById('<%=TxtEntityemail.ClientID%>').value.length < 3) {
        alert("Please Enter Entity Email");
        document.getElementById("<%=TxtEntityemail.ClientID%>").focus();
        return false;
    }
    if (IsValid && EmailIdValidCheck(document.getElementById('<%=TxtEntityemail.ClientID%>').value) == false) {
        alert("Please Enter a Valid Entity Email Id");
        document.getElementById("<%=TxtEntityemail.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtEntityemail.ClientID%>').value.length > 0) {
        IsValid = echeck(document.getElementById('<%=TxtEntityemail.ClientID%>').value);
    }
    if (IsValid && (document.getElementById('<%=TxtWeb.ClientID%>').value.length > 0) && (chkUrlChars('<%=TxtWeb.ClientID%>') == false)) {
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtWeb.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtWeb.ClientID%>").value, "Web Address");
    }
    if (IsValid && document.getElementById('<%=DdlProvOwnership.ClientID%>').value == "0") {
        alert("Please Select Ownership");
        document.getElementById("<%=DdlProvOwnership.ClientID%>").focus();
        return false;
    }

    if (IsValid && document.getElementById('<%=TxtPan.ClientID%>').value.length < 9) {
         alert("Please Enter a valid PAN NO");
         document.getElementById("<%=DdlProvOwnership.ClientID%>").focus();
         return false;
    }

    if (IsValid && isSpclChar(document.getElementById("<%=TxtPan.ClientID%>").value) == false) {
        alert("Please Enter a Valid PAN NO");
        document.getElementById("<%=TxtPan.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtPan.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPan.ClientID%>").value, "PAN NO");
    }
    if (IsValid && isSpclChar(document.getElementById("<%=Txttan.ClientID%>").value) == false) {
        alert("Please Enter a Valid TAN NO");
        document.getElementById("<%=Txttan.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=Txttan.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txttan.ClientID%>").value, "TAN NO");
    }
    if (IsValid && isSpclChar(document.getElementById("<%=TxtServTax.ClientID%>").value) == false) {
        alert("Please Enter a Valid Service Tax Reg. No");
        document.getElementById("<%=TxtServTax.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtServTax.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtServTax.ClientID%>").value, "Service Tax Reg. No");
    }
    if (IsValid && (document.getElementById('<%=TxtAltContactno.ClientID%>').value.length > 0) && document.getElementById('<%=TxtAltContactno.ClientID%>').value.length < 10) {
        alert("Please Enter Alt. Contact No.(min 10 digit)");
        document.getElementById("<%=TxtAltContactno.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtAltContactno.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAltContactno.ClientID%>").value, "Alt. Contact No");
    }

    if (IsValid && EmailIdValidCheck(document.getElementById('<%=TxtAltEmail.ClientID%>').value) == false) {
        alert("Please Enter a Valid Alternate User Email Id");
        document.getElementById("<%=TxtAltEmail.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=TxtAltEmail.ClientID%>').value.length > 0) {
        IsValid = echeck(document.getElementById('<%=TxtAltEmail.ClientID%>').value);
    }
    if (IsValid && document.getElementById('<%=TxtAltAddress.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAltAddress.ClientID%>").value, "Alternate Address");
    }
    if (document.getElementById('<%=txtninId.ClientID%>')) {
        if (IsValid && document.getElementById('<%=txtninId.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=txtninId.ClientID%>").value, "Nin Id");
        }
    }

    if (document.getElementById('<%=TxtUsername.ClientID%>')) {
        if (IsValid && document.getElementById('<%=TxtUsername.ClientID%>').value.length < 3) {
             alert("Please Enter Admin User name");
             document.getElementById("<%=TxtUsername.ClientID%>").focus();
             return false;
         }
         if (IsValid && isSpclChar(document.getElementById("<%=TxtUsername.ClientID%>").value) == false) {
             alert("Please Enter a Valid User Name");
             document.getElementById("<%=TxtUsername.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtUsername.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtUsername.ClientID%>").value, "Admin User name");
         }
         if (IsValid && document.getElementById('<%=TxtUserid.ClientID%>').value.length < 3) {
             alert("Please Enter Admin User Id");
             document.getElementById("<%=TxtUserid.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtUserid.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtUserid.ClientID%>").value, "Admin User Id");
         }
         if (IsValid && document.getElementById('<%=DdlSecQuestion.ClientID%>').value == "0") {
             alert("Please Select Security Question");
             document.getElementById("<%=DdlSecQuestion.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtSecurityanswer.ClientID%>').value.length < 3) {
             alert("Please Enter Security Answer");
             document.getElementById("<%=TxtSecurityanswer.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtSecurityanswer.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSecurityanswer.ClientID%>").value, "Security Answer");
         }
         if (IsValid && (document.getElementById('<%=TxtPhone.ClientID%>').value.length > 0) && document.getElementById('<%=TxtPhone.ClientID%>').value.length < 10) {
             alert("Please Enter Phone No.(min 10 digit)");
             document.getElementById("<%=TxtPhone.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtPhone.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPhone.ClientID%>").value, "Admin Telephone");
         }
         if (IsValid && (document.getElementById('<%=TxtMobile.ClientID%>').value.length > 0) && document.getElementById('<%=TxtMobile.ClientID%>').value.length < 10) {
             alert("Please Enter Mobile No.(min 10 digit)");
             document.getElementById("<%=TxtMobile.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtMobile.ClientID%>').value.length > 0) {
             IsValid = isNumeric(document.getElementById("<%=TxtMobile.ClientID%>").value, "Mobile No");
         }
         if (IsValid && document.getElementById('<%=TxtUserFax.ClientID%>').value.length > 0) {
             IsValid = isNumeric(document.getElementById("<%=TxtUserFax.ClientID%>").value, "Admin Fax");
         }
         if (IsValid && document.getElementById('<%=TxtuserEmail.ClientID%>').value.length < 3) {
             alert("Please Enter Admin Email Id");
             document.getElementById("<%=TxtuserEmail.ClientID%>").focus();
             return false;
         }
         if (IsValid && EmailIdValidCheck(document.getElementById('<%=TxtuserEmail.ClientID%>').value) == false) {
             alert("Please Enter a Valid Admin Email Id");
             document.getElementById("<%=TxtuserEmail.ClientID%>").focus();
             return false;
         }
         if (IsValid && document.getElementById('<%=TxtuserEmail.ClientID%>').value.length > 0) {
             IsValid = echeck(document.getElementById('<%=TxtuserEmail.ClientID%>').value);
                }
            }
            if (!IsValid) {
                return false;
            }


            return true;
        }

        function EmailIdValidCheck(emailid) {
            var emailfilter = /^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
            if (emailid.length > 0) {
                if (!emailfilter.test(emailid)) { return false; }
                else { return true; }
            }
            else {
                return true;
            }
        }

        function CheckUserIdNull() {
            if (document.getElementById('<%=TxtUserid.ClientID%>').value.length < 3) {
        alert("Please Enter Admin User Id !!");
        document.getElementById("<%=TxtUserid.ClientID%>").focus();
        return false;
    }
    if (isSpclChar(document.getElementById("<%=TxtUserid.ClientID%>").value) == false) {
        alert("Please Enter a Valid User ID!!");
        document.getElementById("<%=TxtUserid.ClientID%>").focus();
                return false;
            }
        }

        function isSpclChar(input) {
            var iChars = "!@#$%^&*()+=[]\\\';/{}|\":<>?";
            for (var i = 0; i < input.length; i++) {
                if (iChars.indexOf(input.charAt(i)) != -1) {
                    return false;
                }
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
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
        <div style="width: 100%; text-align: center" class="headerContent">Create/Update Entity Information</div>
         <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center" OnRowDataBound="HistoryGridView_RowDataBound"
         AutoGenerateColumns="False">
         <HeaderStyle CssClass="gridheader1" />
         <AlternatingRowStyle BackColor="GhostWhite" />
         <Columns>
             <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="ENTITYTYPE,ENTITYCODE,HISTORYID"
             DataNavigateUrlFormatString="NewEntity.aspx?entitytype={0}&amp;entitycode={1}&amp;historyid={2}"
             HeaderText="HISTORY ID" />
             <asp:BoundField DataField="ENTITYNAME" HeaderText="ENTITY NAME" />
              <asp:BoundField DataField="hospEmpnl_Date" HeaderText="EMPANELMENT DATE" />             
              <asp:BoundField DataField="hospStatus" HeaderText="EMPANELMENT STATUS" />
              <asp:BoundField DataField="hospStatusUpdt_Date" HeaderText="EMPANELMENT STATUS UPDATE DATE" />
              <asp:BoundField DataField="hospEmpanelReason" HeaderText="EMPANELMENT REASON" />
             <asp:BoundField DataField="UPDATEDBY" HeaderText="UPDATED BY" />
             <asp:BoundField DataField="UPDATED_DATE" HeaderText="ENTRY UPDATED DATE" />
         </Columns>
         </asp:GridView>
         <div style="width: 100%;" class="contentbold">
            <asp:Label ID="lblHistoryId" runat="server" Text=""></asp:Label>
        </div>
        <table style="width: 100%">
            <tr class="contentBack">
                <td class="contentbold" style="width: 20%">Entity Type<sup>*</sup></td>
                <td style="width: 20%">
                    <asp:DropDownList ID="DDLEntitytype" runat="server" AutoPostBack="true" CssClass="content" OnSelectedIndexChanged="DDLEntitytype_SelectedIndexChanged">
                    </asp:DropDownList></td>
                <td class="contentbold" style="width: 20%">Entity Name<sup>*</sup></td>
                <td style="width: 40%" colspan="2">
                    <asp:TextBox ID="TxtEntityname" runat="server" MaxLength="50" Width="95%"></asp:TextBox>
                </td>

            </tr>
            <tr>
                <td class="contentbold">Address<sup>*</sup></td>
                <td colspan="4">
                    <asp:TextBox ID="TxtAddress" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
            </tr>
            <tr class="contentBack">
                <td class="contentbold">District<sup>*</sup></td>
                <td>
                    <asp:DropDownList ID="DdlCity" runat="server" CssClass="content">
                    </asp:DropDownList></td>
                <td class="contentbold">Pincode<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="Txtpincode" runat="server" MaxLength="6"></asp:TextBox></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentbold">State</td>
                <td>
                    <asp:TextBox ID="Txtstate" runat="server" MaxLength="50"></asp:TextBox></td>
                <td class="contentbold">Country</td>
                <td>
                    <asp:TextBox ID="Txtcountry" runat="server" MaxLength="50"></asp:TextBox></td>
                <td></td>
            </tr>
            <tr class="contentBack">
                <td class="contentbold">Telephone<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtEntityphone" runat="server" MaxLength="15"></asp:TextBox></td>
                <td class="contentbold">Mobile</td>
                <td>
                    <asp:TextBox ID="TxtEntitymobile" runat="server" MaxLength="10"></asp:TextBox></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentbold">Fax</td>
                <td>
                    <asp:TextBox ID="TxtEntityfax" runat="server" MaxLength="15"></asp:TextBox></td>
                <td class="contentbold">Email<sup>*</sup></td>
                <td colspan="2">
                    <asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" Width="95%"></asp:TextBox></td>

            </tr>
            <tr class="contentBack">
                <td class="contentbold">Web Address</td>
                <td colspan="4">
                    <asp:TextBox ID="TxtWeb" runat="server" Width="52%" MaxLength="50"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="contentbold">Industry</td>
                <td>
                    <asp:DropDownList ID="DDLIndustry" runat="server" CssClass="content">
                    </asp:DropDownList></td>
                <td class="contentbold">Ownership<sup>*</sup></td>
                <td>
                    <%--<asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
<ContentTemplate>--%>
                    <asp:DropDownList ID="DdlProvOwnership" runat="server" CssClass="content" Width="98%" AutoPostBack="true" OnSelectedIndexChanged="DdlProvOwnership_SelectedIndexChanged">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="1">Corporate</asp:ListItem>
                        <asp:ListItem Value="2">Government</asp:ListItem>
                        <asp:ListItem Value="3">Semi-Government</asp:ListItem>
                        <asp:ListItem Value="4">Trust</asp:ListItem>
                        <asp:ListItem Value="5">Proprietary</asp:ListItem>
                        <asp:ListItem Value="6">Charitable Trust</asp:ListItem>
                        <asp:ListItem Value="7">Private Limited</asp:ListItem>
                        <asp:ListItem Value="8">Public Limited</asp:ListItem>
                        <asp:ListItem Value="9">Leased</asp:ListItem>
                        <asp:ListItem Value="10">Partnership</asp:ListItem>
                    </asp:DropDownList>


                    <asp:DropDownList ID="DDLIndustrySub" runat="server" CssClass="content" Visible="false">
                    </asp:DropDownList>

                    <%-- </ContentTemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
</Triggers>
</asp:UpdatePanel>--%>
 
                </td>
            </tr>

            <tr class="contentBack">
                <td class="contentbold">PAN No.<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtPan" runat="server" MaxLength="30"></asp:TextBox></td>
                <td class="contentbold">TAN No.</td>
                <td>
                    <asp:TextBox ID="Txttan" runat="server" MaxLength="30"></asp:TextBox></td>
                <td></td>
            </tr>
            <tr>
                <td class="contentbold">Service Tax Reg. No.</td>
                <td>
                    <asp:TextBox ID="TxtServTax" runat="server" MaxLength="30"></asp:TextBox></td>
                <td class="contentbold">Alternate Contact No.</td>
                <td>
                    <asp:TextBox ID="TxtAltContactno" runat="server" MaxLength="15"></asp:TextBox></td>
                <td></td>
            </tr>
            <tr class="contentBack" style="height: 30px">
                <td class="contentbold">Alternate Email Id</td>
                <td>
                    <asp:TextBox ID="TxtAltEmail" runat="server" MaxLength="50" Width="96%"></asp:TextBox></td>
                <td class="contentbold">Alternate Address</td>
                <td colspan="2">
                    <asp:TextBox ID="TxtAltAddress" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
            </tr>

            <tr>
                <td colspan="5">
                    <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <table width="100%" id="tr_GroupName" visible="false" runat="server">
                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Group Name</td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlGroupName" runat="server" MaxLength="50" Width="96%"></asp:DropDownList></td>
                                    <td class="contentbold" style="width: 20%">Nin Id</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtninId" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Latitude</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtLatitude" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Longitude</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtLongitude" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>
                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Empanelment RefNo</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtEmpanelRefNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%"></td>
                                    <td style="width: 20%"></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>
                               </table>
                            <table width="100%" id="tr_HospEmpanel" visible="false" runat="server">
                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Empanel Status<sup>*</sup></td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlHospEmpanelStatus" runat="server" MaxLength="50" Width="96%" AutoPostBack="true" OnSelectedIndexChanged="ddlHospEmpanelStatus_SelectedIndexChanged"></asp:DropDownList></td>
                                    <td class="contentbold" style="width: 20%">Hospital Speciality Type<sup>*</sup></td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlHospSpecialityType" runat="server" MaxLength="50" Width="96%"></asp:DropDownList></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">De-Empanel/Suspension Reason<sup>*</sup></td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlHospEmpanelReason" runat="server" MaxLength="50" Width="96%"></asp:DropDownList></td>
                                    <td class="contentbold" style="width: 20%"></td>
                                    <td style="width: 20%"></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Empanel Status Update Date<sup>*</sup></td>
                                    <td style="width: 20%">
                                        <input id="txtHospEmpanelStatusUpdateDate" runat="server" style="width: 80px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtHospEmpanelStatusUpdateDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a></td>
                                    <td class="contentbold" style="width: 20%">Hospital Empanel Date<sup>*</sup></td>
                                    <td style="width: 20%">
                                        <input id="txtHospEmpanelDate" runat="server" style="width: 80px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtHospEmpanelDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>



                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Empanel Remarks</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtHospEmpanelRemarks" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">
                                        <asp:Label ID="lblFileText" Text="Hospital Empanel Document" runat="server"></asp:Label></td>
                                    <td style="width: 20%" colspan="2">
                                        <asp:FileUpload ID="FileHospEmpanelDocument" runat="server" Width="96%"></asp:FileUpload>
                                        &nbsp;<asp:LinkButton ID="lnkHospEmpanelDocument" runat="server" OnClick="lnkHospEmpanelDocument_Click"></asp:LinkButton>
                                    </td>
                                </tr>

                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Establishment Year </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospEstablishmentYear" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital SubType</td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlHospSubType" runat="server" MaxLength="50" Width="96%"></asp:DropDownList></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Pancard Holder Name </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtpancardHolderName" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital Legal EntityName </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospLegalEntityName" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Legal Entity RegNo  </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospLegalEntityRegNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital Legal Entity RegDate </td>
                                    <td style="width: 20%">
                                        <input id="txtHospLegalEntityRegDate" runat="server" style="width: 80px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=txtHospLegalEntityRegDate.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Head Name </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospHeadName" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital Head IDProof No </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospHeadIdProofNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Head ContactNo </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospHeadContactNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital Head Email </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospHeadEmail" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital SpocName </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospSpocName" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital Spoc IDProof No  </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospSpocIdProofNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">Hospital Spoc ContactNo </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospSpocContactNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Hospital Spoc Email </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txthospSpocEmail" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">nabh Accrediation No </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtnabhAccrediationNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">nabh Accrediation Valid Upto </td>
                                    <td style="width: 20%">
                                        <input id="txtnabhAccrediationValidUpto" runat="server" style="width: 80px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=txtnabhAccrediationValidUpto.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">rsby RegNo </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtrsbyRegNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">esic RegNo </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtesicRegNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr style="height: 30px">
                                    <td class="contentbold" style="width: 20%">cghs RegNo </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtcghsRegNo" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">Total Bed Strength </td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txttotalBedStrength" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                                <tr class="contentBack" style="height: 30px">
                                    <td class="contentbold" style="width: 20%">InPatient Beds</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtinPatientBeds" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td class="contentbold" style="width: 20%">General Ward Beds</td>
                                    <td style="width: 20%">
                                        <asp:TextBox ID="txtgeneralWardBeds" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>

                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="checkbtn" />
                            <asp:PostBackTrigger ControlID="BtnSaveEdit" />
                            <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
                            <asp:AsyncPostBackTrigger ControlID="DdlProvOwnership" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr class="contentBack" style="height: 30px">
                <td class="contentbold" colspan="5">

                    <asp:UpdatePanel ID="UpdatePanel5" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <table width="100%">
                                <tr id="tbl_HospDepart" runat="server" visible="false">
                                    <td class="contentbold" style="width: 20%">Department<asp:Label ID="lblDepart" runat="server" ForeColor="Red" Text="*" Visible="False"></asp:Label>
                                    </td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="content" Width="90%" />
                                    </td>
                                    <td class="contentbold" style="width: 20%">
                                        <asp:Label ID="lblDirectorateText" runat="server" Text="Directorate" Visible="False"></asp:Label><asp:Label ID="lblDirectorate" runat="server" ForeColor="Red" Text="*" Visible="False"></asp:Label>
                                    </td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlDirectorate" runat="server" CssClass="content" Width="90%" Visible="False" />
                                    </td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>
                                <tr id="tbl_aat" runat="server" visible="false">
                                    <td class="contentbold" style="width: 20%">District</td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="contentbold" style="width: 20%">Block</td>
                                    <td style="width: 20%">
                                        <asp:DropDownList ID="ddlBlock" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td style="width: 20%">&nbsp;</td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="checkbtn" />
                            <asp:PostBackTrigger ControlID="BtnSaveEdit" />
                            <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
                            <asp:AsyncPostBackTrigger ControlID="DdlProvOwnership" />
                            <asp:AsyncPostBackTrigger ControlID="ddlHospEmpanelStatus" />  
                        </Triggers>
                    </asp:UpdatePanel>
                </td>

            </tr>
            <tr id="TRAdmin0" runat="server">
                <td class="headerContent" colspan="5" align="center">Create Entity Admin</td>
            </tr>
            <tr id="TRAdmin1" runat="server">
                <td class="contentbold">Admin User Name<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtUsername" runat="server" MaxLength="30"></asp:TextBox></td>
                <td class="contentbold">Admin User ID<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtUserid" runat="server" MaxLength="30"></asp:TextBox></td>
                <td>
                    <asp:Button ID="checkbtn" runat="server" Text="Check ID" OnClientClick="return CheckUserIdNull();" OnClick="checkbtn_Click" CssClass="formbutton" Width="110px" />
                </td>
            </tr>
            <tr class="contentBack" id="TRAdmin2" runat="server">
                <td class="contentbold">Security Question<sup>*</sup></td>
                <td>
                    <asp:DropDownList ID="DdlSecQuestion" runat="server" CssClass="content">
                    </asp:DropDownList>
                </td>
                <td class="contentbold">Security Answer<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtSecurityanswer" runat="server" MaxLength="50"></asp:TextBox>
                </td>
                <td></td>
            </tr>
            <tr id="TRAdmin3" runat="server">
                <td class="contentbold">Telephone</td>
                <td>
                    <asp:TextBox ID="TxtPhone" runat="server" MaxLength="15"></asp:TextBox>
                </td>
                <td class="contentbold">Mobile</td>
                <td>
                    <asp:TextBox ID="TxtMobile" runat="server" MaxLength="10"></asp:TextBox>
                </td>
                <td></td>
            </tr>
            <tr class="contentBack" id="TRAdmin4" runat="server">
                <td class="contentbold">Fax
                </td>
                <td>
                    <asp:TextBox ID="TxtUserFax" runat="server" MaxLength="15"></asp:TextBox></td>
                <td class="contentbold">E-mail<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtuserEmail" runat="server" MaxLength="50"></asp:TextBox>
                </td>
                <td></td>
            </tr>

            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="checkavl" runat="server" ForeColor="Red"></asp:Label>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="checkbtn" />
                            <asp:PostBackTrigger ControlID="BtnSaveEdit" />
                            <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
                            <asp:AsyncPostBackTrigger ControlID="DdlProvOwnership" />
                            <asp:AsyncPostBackTrigger ControlID="ddlHospEmpanelStatus" />  
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <asp:Button ID="BtnSaveEdit" runat="server" Text="Save" CssClass="formbutton" Width="110px" OnClick="BtnSaveEdit_Click" OnClientClick="return ValidateFields();" />
        &nbsp;
 
 <br />
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
            <Animations>
 <OnUpdating>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
            </Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>
        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">Checking...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>

    </form>
</body>
</html>
