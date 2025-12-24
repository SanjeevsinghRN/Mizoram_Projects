<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CorporateNew.aspx.cs" Inherits="LabSync_CorporateNew" ValidateRequest="false" %>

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
 
 function chkSpecialChars()
{
var input=document.getElementById('<%=TxtEntityname.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById('<%=TxtEntityname.ClientID %>').focus();
return false;
}
}
return true;
} 

function ValidateFields()
{        
 
 if(document.getElementById('<%=TxtEntityname.ClientID%>').value.length<3)
 {
 alert("Please Enter Entity Name !!");
 document.getElementById("<%=TxtEntityname.ClientID%>").focus();
 return false;
 }

 if(document.getElementById('<%=DdlCity.ClientID%>').value=="Select Your City ")
 {
 alert("Please Select City/Location !!");
 document.getElementById("<%=DdlCity.ClientID%>").focus();
 return false;
 } 
 if(document.getElementById('<%=Txtpincode.ClientID%>').value.length<3)
 {
 alert("Please Enter pincode !!");
 document.getElementById("<%=Txtpincode.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=Txtpincode.ClientID%>').value)))
 {
 alert("Please Enter pincode in Numbers !!");
 document.getElementById("<%=Txtpincode.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=TxtEntityphone.ClientID%>').value.length<3)
 {
 alert("Please Enter Telephone No. !!");
 document.getElementById("<%=TxtEntityphone.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=TxtEntityphone.ClientID%>').value)))
 {
 alert("Please Enter Telephone No. in Numbers !!");
 document.getElementById("<%=TxtEntityphone.ClientID%>").focus();
 return false;
 }
 if((document.getElementById('<%=TxtEntitymobile.ClientID%>').value.length >0) && document.getElementById('<%=TxtEntitymobile.ClientID%>').value.length <10)
 {
 alert("Please Enter Mobile No. !!");
 document.getElementById("<%=TxtEntitymobile.ClientID%>").focus();
 return false;
 }
  if(isNaN(parseInt(document.getElementById('<%=TxtEntitymobile.ClientID%>').value)) && document.getElementById('<%=TxtEntitymobile.ClientID%>').value.length >0)
 {
 alert("Please Enter Mobile No. in Numbers !!");
 document.getElementById("<%=TxtEntitymobile.ClientID%>").focus();
 return false;
 }
   if(isNaN(parseInt(document.getElementById('<%=TxtEntityfax.ClientID%>').value)) && document.getElementById('<%=TxtEntityfax.ClientID%>').value.length >0)
 {
 alert("Please Enter Fax No. in Numbers !!");
 document.getElementById("<%=TxtEntitymobile.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=TxtEntityemail.ClientID%>').value.length<3)
 {
 alert("Please Enter Entity Email. !!");
 document.getElementById("<%=TxtEntityemail.ClientID%>").focus();
 return false;
 }
if(EmailValidCheck()==false)
{
return false;
}
if(!chkSpecialChars())
{
return false;
}
return true;
} 

function EmailValidCheck()
{
 var email1=document.getElementById("<%=TxtEntityemail.ClientID%>").value;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Employee Email ID !!")
 document.getElementById("<%=TxtEntityemail.ClientID%>").focus();
 return false;
 }
 } 
}
function EmailValidCheck1()
{
 var email1=document.getElementById("<%=TxtAltEmail.ClientID%>").value;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Alternate Email Id !!")
 document.getElementById("<%=TxtAltEmail.ClientID%>").focus();
 return false;
 }
 } 

if(ValidateFields())
{
document.getElementById('<%=BtnSaveEdit.ClientID%>').style.display='none';
setTimeout('MakeBtnSaveEditVisible()',30000); 
return true;
}
else
{
return false;
} 
} 
function MakeBtnSaveEditVisible()
{
document.getElementById('<%=BtnSaveEdit.ClientID%>').style.display='';
}

 </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent"><asp:Label ID="LblCoprareHeader" runat="server" >Create New Corporate Entity </asp:Label></div>
 <table style="width:100%;height:400px" >
 <tr class="contentBack">
 <td class="contentbold" style="width:20%" >
 Entity Type<sup>*</sup></td>
 <td style="width:20%">
     <asp:Label ID="LblEntityType" runat="server">Corporate</asp:Label></td>
 <td class="contentbold" style="width:20%">
 Corporate Name<sup>*</sup></td>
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
 <td><asp:TextBox ID="Txtpincode" runat="server" MaxLength="6" Width="98%" ></asp:TextBox></td>
 <td></td>
 </tr>
 <tr>
 <td class="contentbold">State</td>
 <td><asp:TextBox ID="Txtstate" runat="server" MaxLength="50"  Width="98%" ></asp:TextBox></td>
 <td class="contentbold">
 Country</td>
 <td><asp:TextBox ID="Txtcountry" runat="server" MaxLength="50"  Width="98%" ></asp:TextBox></td>
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Contact Person</td>
 <td><asp:TextBox ID="TxtContPerson" runat="server" MaxLength="50" Width="98%" ></asp:TextBox></td>
 <td class="contentbold">
     HR Manager</td>
 <td><asp:TextBox ID="TxtHrMan" runat="server" MaxLength="50" Width="98%" ></asp:TextBox></td>
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Telephone<sup>*</sup></td>
 <td><asp:TextBox ID="TxtEntityphone" runat="server" MaxLength="15" Width="98%" ></asp:TextBox></td>
 <td class="contentbold">Mobile</td>
 <td><asp:TextBox ID="TxtEntitymobile" runat="server" MaxLength="15" Width="98%" ></asp:TextBox></td>
 <td></td>
 </tr>
 <tr>
 <td class="contentbold">Fax</td>
 <td><asp:TextBox ID="TxtEntityfax" runat="server" MaxLength="15"  Width="98%" ></asp:TextBox></td>
 <td class="contentbold">Email<sup>*</sup></td>
 <td colspan="2"><asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" Width="98%" ></asp:TextBox></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Web Address</td>
 <td colspan="4"><asp:TextBox ID="TxtWeb" runat="server"  Width="98%"  MaxLength="50"></asp:TextBox></td>
 </tr>
 <tr >
 <td class="contentbold">Industry</td>
 <td><asp:DropDownList ID="DDLIndustry" runat="server"  CssClass="content">
 </asp:DropDownList></td>
 <td class="contentbold">Sub Industry</td>
 <td colspan="2"><asp:DropDownList ID="DDLIndustrySub" runat="server" CssClass="content">
 </asp:DropDownList></td> 
 </tr>
 
  <tr class="contentBack">
 <td class="contentbold">PAN No.</td>
 <td><asp:TextBox ID="TxtPan" runat="server" MaxLength="30"  Width="98%" ></asp:TextBox></td>
 <td class="contentbold">TAN No.</td>
 <td><asp:TextBox ID="Txttan" runat="server" MaxLength="30"   Width="98%" ></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr >
 <td class="contentbold">Service Tax Reg. No.</td>
 <td><asp:TextBox ID="TxtServTax" runat="server" MaxLength="30"  Width="98%" ></asp:TextBox></td>
 <td class="contentbold">Alternate Contact No.</td>
 <td ><asp:TextBox ID="TxtAltContactno" runat="server" MaxLength="15"  Width="98%" ></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr class="contentBack" style="height:30px">
  <td class="contentbold">Alternate Email Id</td>
 <td><asp:TextBox ID="TxtAltEmail" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentbold">Alternate Address</td>
 <td colspan="2"><asp:TextBox ID="TxtAltAddress" runat="server" MaxLength="200" Width="98%" ></asp:TextBox></td>
 </tr>
 </table><input type="hidden" runat="server" id="HidFlag" />
 <asp:Button ID="BtnSaveEdit" runat="server" Text="Save" CssClass="formbutton" Width="110px" OnClientClick="return ValidateFields();" OnClick="BtnSaveEdit_Click" /> &nbsp; 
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
