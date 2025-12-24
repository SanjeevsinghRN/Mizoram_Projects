<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FieldDoctorNew.aspx.cs" Inherits="Payer_FieldDoctorNew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Camp Doctor Management </title>
 <link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

<script language="javascript" type="text/javascript">

function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = '';
 var x=300;
 var y=300; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 

    function ValidateFields() {
        if (document.getElementById("<%=TxtDocName.ClientID%>").value.length < 3) {
            alert("Please Enter Camp Doctor Name");
            document.getElementById("<%=TxtDocName.ClientID%>").focus();
            return false;
        }
        //  if (document.getElementById("<%=DdlMedicalSpeciality.ClientID%>").value=="Select Speciality")
        //  {
        // alert("Please Select a Medical Speciality ");
        // document.getElementById("<%=DdlMedicalSpeciality.ClientID%>").focus();
        // return false;
        //  }
        //  if (document.getElementById("<%=DdlEducation.ClientID%>").value=="Select")
        //  {
        // alert("Please Select Education ");
        // document.getElementById("<%=DdlEducation.ClientID%>").focus();
        // return false;
        //  }
        if (document.getElementById("<%=TextAddress.ClientID%>").value.length < 3) {
            alert("Please Enter Address ");
            document.getElementById("<%=TextAddress.ClientID%>").focus();
            return false;
        }
        if (document.getElementById("<%=TextCity.ClientID%>").value.length < 3) {
            alert("Please Enter City ");
            document.getElementById("<%=TextCity.ClientID%>").focus();
            return false;
        }
        if (document.getElementById('<%=TextEmail.ClientID %>').value < 3) {
            alert("Please Enter Email");
            document.getElementById('<%=TextEmail.ClientID %>').focus();
            return false;
        }
        if (!Email_validation(document.getElementById('<%=TextEmail.ClientID %>').value)) {
            alert("Please Enter Valid Email address");
            document.getElementById('<%=TextEmail.ClientID %>').focus();
            return false;
        }

        if (document.getElementById("<%=TextMobile.ClientID%>").value.length < 10) {
            alert("Please Enter Mobile No. ");
            document.getElementById("<%=TextMobile.ClientID%>").focus();
            return false;
        }


        var spRemarks = new Array("<%=TxtDocName.ClientID%>", "<%=TxtRefManager.ClientID%>", "<%=TextMedicalCollege1.ClientID%>", "<%=TextMedicalCollege2.ClientID%>", "<%=TextAddress.ClientID%>", "<%=TextRegNumber.ClientID%>", "<%=TextCity.ClientID%>", "<%=TextState.ClientID%>", "<%=TxtPan.ClientID%>", "<%=Txttan.ClientID%>", "<%=TxtServTax.ClientID%>", "<%=TextProfile.ClientID%>");
        var spRemarksText = new Array("Camp Doctor Name", "Camp Doctor Manager Name", "Medical College", "Medical College(Higher Education)", "Address", "Registration Number", "City", "State", "PAN No", "TAN No", "Service Tax Reg. No", "Profile");
        for (var i = 0; i < 12; i++) {
            if (document.getElementById(spRemarks[i])) {
                if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                        return false;
                    }
                }
            }
        }

        var spNum = new Array("<%=TextPinCode.ClientID%>", "<%=TextPhone.ClientID%>", "<%=TextMobile.ClientID%>", "<%=TextPhone1.ClientID%>", "<%=TextMobile1.ClientID%>", "<%=TxtRefManMobile.ClientID%>");
        var spNumText = new Array("PinCode", "Land Line Phone No", "Mobile No", "Alternate Land Line Phone No", "Alternate Mobile No", "Camp Doctor Manager Mobile");
        for (var i = 0; i < 12; i++) {
            if (document.getElementById(spNum[i])) {
                if (document.getElementById(spNum[i]) && document.getElementById(spNum[i]).value.length > 0) {
                    if (!isNumeric(document.getElementById(spNum[i]).value, spNumText[i])) {
                        return false;
                    }
                }
            }
        }

        if (document.getElementById('<%=TextEmail1.ClientID %>').value.length > 0) {
            if (!echeck(document.getElementById('<%=TextEmail1.ClientID %>').value)) {
                alert("Please Enter Valid Alternate Email address");
                document.getElementById('<%=TextEmail1.ClientID %>').focus();
                return false;
            }
        }

        return true;
    }

  function EmailValidCheck()
{
var email1=document.getElementById("<%=TextEmail.ClientID%>").value;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Employee Email ID")
 document.getElementById("<%=TextEmail.ClientID%>").focus();
 return false;
 }
 }  
}
</script>
<script language="javascript" type="text/javascript">
function Email_validation(Ctrl)
{
   var exp = new RegExp("\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*");
   if(Ctrl !="")
   {
         var x = Ctrl.match(exp);            
         if (x == null)
         {
             return false;
         }
         else
         {
            return true;
         }
   }
}
</script>
<script language="javascript" type="text/javascript">  
function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again");
document.getElementById(txtbx).value="";
document.getElementById(txtbx).focus();
return false;
}
}
return true;
}    
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

 <div style="width:100%; text-align:center" class="headerContent">
 Add/Update Camp Doctor Information</div>
 <table class="contents" style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr >
<td class="contentbold" style="width:25%">Camp Doctor Name<sup>*</sup></td>
 <td style="width:25%"><asp:TextBox ID="TxtDocName" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TxtDocName');"></asp:TextBox></td>
 <td class="contentbold" style="width:25%">Camp Doctor Manager Name</td>
 <td style="width:25%">
 <asp:TextBox ID="TxtRefManager" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TxtRefManager');"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Medical Speciality</td>
 <td>
 <asp:DropDownList ID="DdlMedicalSpeciality" runat="server" Width="98%" CssClass="content" OnSelectedIndexChanged="DdlMedicalSpeciality_SelectedIndexChanged" AutoPostBack="true">
 </asp:DropDownList></td>
 <td class="contentbold">
 Sub-Speciality</td>
 <td>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:DropDownList ID="DdlSubSpeciality" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlMedicalSpeciality" /> 
 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr>
 <td class="contentbold" >
 Education</td>
 <td >
 <asp:DropDownList ID="DdlEducation" runat="server"  Width="98%">
 </asp:DropDownList>
 </td>
 <td class="contentbold" >
 Medical College</td>
 <td >
 <asp:TextBox ID="TextMedicalCollege1" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TextMedicalCollege1');"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Higher Education</td>
 <td><asp:DropDownList ID="DdlHigherEducation" runat="server"  Width="98%">
 </asp:DropDownList>
 </td>
 <td class="contentbold">Medical College(Higher Education)
 </td>
 <td>
 <asp:TextBox ID="TextMedicalCollege2" MaxLength="50" runat="server" Width="98%" onblur="return chkSpecialChars('TextMedicalCollege2');" ></asp:TextBox>
 </td>
 </tr>
 <tr>
<td class="contentbold">Address<sup>*</sup></td>
<td >
 <asp:TextBox ID="TextAddress" MaxLength="50" runat="server" Width="98%" ></asp:TextBox>
 </td>
<td class="contentbold">
 Registration Number</td>
<td>
<asp:TextBox ID="TextRegNumber" MaxLength="20" runat="server" Width="98%" onblur="return chkSpecialChars('TextRegNumber');"></asp:TextBox>
</td>
</tr>
 <tr  class="contentBack">
 <td class="contentbold" >
 City<sup>*</sup></td>
 <td >
 <asp:TextBox ID="TextCity" MaxLength="50" runat="server" Width="98%" onblur="return chkSpecialChars('TextCity');"></asp:TextBox></td>
 <td class="contentbold" >
 PinCode</td>
 <td >
 <asp:TextBox ID="TextPinCode" MaxLength="10" runat="server" Width="98%" onblur="return chkSpecialChars('TextPinCode');"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 State</td>
 <td>
 <asp:TextBox ID="TextState" MaxLength="50" runat="server" Width="98%" onblur="return chkSpecialChars('TextState');"></asp:TextBox>
 </td>
 <td class="contentbold">
 Country</td>
 <td>
 <asp:DropDownList ID="DdlCountry" runat="server" Width="98%" onblur="return chkSpecialChars('txtdoctype');">
 </asp:DropDownList>
 </td>
 </tr>
 <tr  class="contentBack">
 <td class="contentbold">
 Email Id<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TextEmail" MaxLength="50" runat="server" Width="98%"></asp:TextBox>
 </td>
 <td class="contentbold">Alternate Email Id 
 </td>
 <td> <asp:TextBox ID="TextEmail1" MaxLength="50" runat="server" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Land Line Phone No.</td>
 <td>
 <asp:TextBox ID="TextPhone" MaxLength="15" runat="server" Width="98%" onblur="return chkSpecialChars('TextPhone');"></asp:TextBox>
 </td>
 <td class="contentbold">
 Mobile No.<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TextMobile" MaxLength="15" runat="server" Width="98%" onblur="return chkSpecialChars('TextMobile');"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Alternate Land Line Phone No.</td>
 <td>
 <asp:TextBox ID="TextPhone1" MaxLength="15" runat="server" Width="98%" onblur="return chkSpecialChars('TextPhone1');"></asp:TextBox>
 </td>
 <td class="contentbold">
 Alternate Mobile No.</td>
 <td>
 <asp:TextBox ID="TextMobile1" MaxLength="15" runat="server" Width="98%" onblur="return chkSpecialChars('TextMobile1');"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">PAN No.</td>
 <td><asp:TextBox ID="TxtPan" runat="server" MaxLength="30"  Width="98%" onblur="return chkSpecialChars('TxtPan');"></asp:TextBox></td>
 <td class="contentbold">TAN No.</td>
 <td><asp:TextBox ID="Txttan" runat="server" MaxLength="30"  Width="98%" onblur="return chkSpecialChars('Txttan');"></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr  class="contentBack">
 <td class="contentbold">Service Tax Reg. No.</td>
 <td><asp:TextBox ID="TxtServTax" runat="server" MaxLength="30"  Width="98%" onblur="return chkSpecialChars('TxtServTax');"></asp:TextBox></td>
 <td class="contentbold">Camp Doctor Manager Mobile</td>
 <td ><asp:TextBox ID="TxtRefManMobile" runat="server" MaxLength="15"  Width="98%" onblur="return chkSpecialChars('TxtRefManMobile');"></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr >
 <td class="contentbold" >
 Profile</td>
 <td colspan="3" class="content" >
 <asp:TextBox ID="TextProfile" runat="server" Rows="5" MaxLength="4000" TextMode="MultiLine" Width="98%">
 </asp:TextBox>
 </td>
 
 </tr>
 </table>
  <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton"  Width="110px" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" /> 
  &nbsp;
 <asp:Button ID="BtnActivate" runat="server" Text="Enable" CssClass="formbutton" Width="110px" Visible="false" OnClientClick="return ConfirmChange();" OnClick="BtnActivate_Click" />
  &nbsp;
 <asp:Button ID="BtnUserId" runat="server" Text="Create Camp Doctor User" Visible="false" CssClass="formbutton" Width="200px"  OnClientClick="return ConfirmChange();" />

 <br />
  <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
  <asp:AsyncPostBackTrigger ControlID="BtnUserId" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <br />
 <br />
 
 </form>
</body>
</html>
