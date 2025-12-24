<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NewBank.aspx.cs" Inherits="LabSync_NewBank" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity & User Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = '';	 
 var x=450;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }
    

    function ValidateFields() {
        var IsValid = true;
        if (IsValid && document.getElementById('<%=TxtEntityname.ClientID%>').value.length < 3) {
            alert("Please Enter Entity Name");
            document.getElementById("<%=TxtEntityname.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtEntityname.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtEntityname.ClientID%>").value, "Entity Name");
        }
        if (IsValid && document.getElementById('<%=DdlCity.ClientID%>').value == "Select Your City ") {
            alert("Please Select City/Location");
            document.getElementById("<%=DdlCity.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=Txtpincode.ClientID%>').value.length != 6) {
            alert("Please Enter 6 digit Pincode");
            document.getElementById("<%=Txtpincode.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=Txtpincode.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=Txtpincode.ClientID%>").value, "Pincode");
        }
        if (IsValid && isNaN(parseInt(document.getElementById('<%=Txtpincode.ClientID%>').value))) {
            alert("Please Enter pincode in Numbers");
            document.getElementById("<%=Txtpincode.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=Txtstate.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtstate.ClientID%>").value, "State");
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
        if (IsValid && isNaN(parseInt(document.getElementById('<%=TxtEntityphone.ClientID%>').value))) {
            alert("Please Enter Phone No. in Numbers");
            document.getElementById("<%=TxtEntityphone.ClientID%>").focus();
            return false;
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
            alert("Please Enter Email");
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
       <%-- if (IsValid && isSpclChar(document.getElementById("<%=TxtPan.ClientID%>").value) == false) {
            alert("Please Enter a Valid PAN NO");
            document.getElementById("<%=TxtPan.ClientID%>").focus();
            return false;
        }--%>
        if (IsValid && document.getElementById('<%=TxtPan.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPan.ClientID%>").value, "PAN NO");
        }
        <%--if (IsValid && isSpclChar(document.getElementById("<%=Txttan.ClientID%>").value) == false) {
            alert("Please Enter a Valid TAN NO");
            document.getElementById("<%=Txttan.ClientID%>").focus();
            return false;
        }--%>
        if (IsValid && document.getElementById('<%=Txttan.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txttan.ClientID%>").value, "TAN NO");
        }
        <%--if (IsValid && isSpclChar(document.getElementById("<%=TxtServTax.ClientID%>").value) == false) {
            alert("Please Enter a Valid Service Tax Reg. No");
            document.getElementById("<%=TxtServTax.ClientID%>").focus();
            return false;
        }--%>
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

         
        if (IsValid && document.getElementById('<%=TxtAltEmail.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtAltEmail.ClientID%>').value);
        }
        if (IsValid && document.getElementById('<%=TxtAltAddress.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAltAddress.ClientID%>").value, "Alternate Address");
        }


        if (isNaN(parseInt(document.getElementById('<%=TxtAltContactno.ClientID%>').value)) && document.getElementById('<%=TxtAltContactno.ClientID%>').value.length > 0) {
            alert("Please Enter Alt. Mobile No. in Numbers !!");
            document.getElementById("<%=TxtAltContactno.ClientID%>").focus();
            return false;
        }
        if (IsValid && EmailValidCheck('TxtEntityemail') == false) {
            return false;
        }
        if (IsValid && (document.getElementById('<%=TxtAltEmail.ClientID%>').value.length > 0) && (EmailValidCheck('TxtAltEmail') == false)) {
            return false;
        }
        if (IsValid && (document.getElementById('<%=TxtWeb.ClientID%>').value.length > 0) && (chkUrlChars('TxtWeb') == false)) {
            return false;
        }
        //if (!chkSpecialChars()) {
        //    return false;
        //}
        if (!IsValid) {
            return false;
        }
        return true;
    }

function EmailValidCheck(emailtxt)
{
 var email1=document.getElementById(emailtxt).value;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Employee Email ID !!")
 document.getElementById(emailtxt).focus();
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Create/Update Bank Entity Information</div>
 <table style="width:100%">
 <tr class="contentBack">
 <td class="contentbold" style="width:20%" >
 Entity Type<sup>*</sup></td>
 <td style="width:20%">
     <asp:Label ID="LblEntityType" runat="server">Bank/Finance</asp:Label></td>
 <td class="contentbold" style="width:20%">
 Entity Name<sup>*</sup></td>
 <td style="width:40%" colspan="2">
 <asp:TextBox ID="TxtEntityname" runat="server" MaxLength="50" Width="95%"></asp:TextBox> 
 </td>
 
 </tr>
 <tr>
 <td class="contentbold">Address</td>
 <td colspan="4"><asp:TextBox ID="TxtAddress" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">City/Location<sup>*</sup></td>
 <td><asp:DropDownList ID="DdlCity" runat="server" CssClass="content"> 
 </asp:DropDownList></td>
 <td class="contentbold">Pincode<sup>*</sup></td>
 <td><asp:TextBox ID="Txtpincode" runat="server" MaxLength="6"></asp:TextBox></td>
 <td></td>
 </tr>
 <tr>
 <td class="contentbold">State</td>
 <td><asp:TextBox ID="Txtstate" runat="server" MaxLength="50" onblur="return chkSpecialChars('Txtstate')" ></asp:TextBox></td>
 <td class="contentbold">
 Country</td>
 <td><asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" onblur="return chkSpecialChars('Txtcountry')" ></asp:TextBox></td>
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Telephone<sup>*</sup></td>
 <td><asp:TextBox ID="TxtEntityphone" runat="server" MaxLength="15"></asp:TextBox></td>
 <td class="contentbold">Mobile</td>
 <td><asp:TextBox ID="TxtEntitymobile" runat="server" MaxLength="15"></asp:TextBox></td>
 <td></td>
 </tr>
 <tr>
 <td class="contentbold">Fax</td>
 <td><asp:TextBox ID="TxtEntityfax" runat="server" MaxLength="15" ></asp:TextBox></td>
 <td class="contentbold">Email<sup>*</sup></td>
 <td colspan="2"><asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" Width="95%" ></asp:TextBox></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Web Address</td>
 <td colspan="4"><asp:TextBox ID="TxtWeb" runat="server" Width="52%" MaxLength="50"></asp:TextBox></td>
 </tr>
 <tr >
 <td class="contentbold">Industry</td>
 <td><asp:DropDownList ID="DDLIndustry" runat="server"  CssClass="content">
 </asp:DropDownList></td>
 <td class="contentbold" id="SubinsTD" runat="server" visible="false">Sub Industry</td>
 <td colspan="2" id="SubinsTD1" runat="server" visible="false"><asp:DropDownList ID="DDLIndustrySub" runat="server" CssClass="content">
 </asp:DropDownList></td> 
 </tr>
 
  <tr class="contentBack">
 <td class="contentbold">PAN No.</td>
 <td><asp:TextBox ID="TxtPan" runat="server" MaxLength="30" onblur="return chkSpecialChars('TxtPan')" ></asp:TextBox></td>
 <td class="contentbold">TAN No.</td>
 <td><asp:TextBox ID="Txttan" runat="server" MaxLength="30" onblur="return chkSpecialChars('Txttan')"  ></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr >
 <td class="contentbold">Service Tax Reg. No.</td>
 <td><asp:TextBox ID="TxtServTax" runat="server" MaxLength="30" onblur="return chkSpecialChars('TxtServTax')" ></asp:TextBox></td>
 <td class="contentbold">Alternate Contact No.</td>
 <td ><asp:TextBox ID="TxtAltContactno" runat="server" MaxLength="15" ></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr class="contentBack" style="height:30px">
  <td class="contentbold">Alternate Email Id</td>
 <td><asp:TextBox ID="TxtAltEmail" runat="server" MaxLength="50" Width="96%"></asp:TextBox></td>
 <td class="contentbold">Alternate Address</td>
 <td colspan="2"><asp:TextBox ID="TxtAltAddress" runat="server" MaxLength="200" Width="96%"></asp:TextBox></td>

 </tr>
 </table>
 <asp:Button ID="BtnSaveEdit" runat="server" Text="Save" CssClass="formbutton" Width="110px"  OnClientClick="return ValidateFields();" OnClick="BtnSaveEdit_Click" /> &nbsp; 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveEdit" /> 
 </Triggers>
 </asp:UpdatePanel>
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Checking...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <br />
 
</form>
</body>
</html>
