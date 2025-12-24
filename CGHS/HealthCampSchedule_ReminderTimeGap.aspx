<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampSchedule_ReminderTimeGap.aspx.cs" Inherits="CGHS_HealthCampSchedule_ReminderTimeGap" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Health Camp Schedule and Reminder Time Gap Master Management</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }
function validateFields() 
{ 
if(document.getElementById('<%=txtgreen.ClientID%>').value.length < 1)
{
alert("Please Enter a Schedule Min Gap value !!");
document.getElementById("<%=txtgreen.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtpink.ClientID%>').value.length < 1)
{
alert("Please Enter a Schedule Max Gap value !!");
document.getElementById("<%=txtpink.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtorange.ClientID%>').value.length < 1)
{
alert("Please Enter a Reminder Min Gap  value !!");
document.getElementById("<%=txtorange.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtred.ClientID%>').value.length < 1)
{
alert("Please Enter a Reminder Max Gap  value !!");
document.getElementById("<%=txtred.ClientID%>").focus();
return false;
}
var Agingval=new Array("<%=txtgreen.ClientID %>","<%=txtpink.ClientID %>","<%=txtorange.ClientID %>","<%=txtred.ClientID %>");  
for(var i=0;i<Agingval.length;i=i+1)
{
if(document.getElementById(Agingval[i]).value.length>1)
{
if(!parseInt(document.getElementById(Agingval[i]).value,10))
{
alert("Please Enter Time Gap Threshold  value in Number !! ");
document.getElementById(Agingval[i]).focus();    
return false;
}
}
}

if(parseInt(document.getElementById('<%=txtgreen.ClientID%>').value,10)>=parseInt(document.getElementById('<%=txtpink.ClientID%>').value,10))
{
alert("Schedule Max Gap value should be greater than Schedule Min Gap value !! ");
document.getElementById("<%=txtpink.ClientID%>").focus();   
return false;
}
if(parseInt(document.getElementById('<%=txtred.ClientID%>').value,10)<=parseInt(document.getElementById('<%=txtorange.ClientID%>').value,10))
{
alert("Reminder Max Gap  value should be greater than Reminder Min Gap value !! ");
document.getElementById("<%=txtorange.ClientID%>").focus();   
return false;
}

document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
setTimeout('ShowButton()',10000);
}
function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) ||(keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}

if (keyCode == 46 || keyCode == 45 || keyCode==95 )
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}

function chkSpecialChars(cntrl)
{
   var input=document.getElementById(cntrl).value;
   var iChars = "!@#$%^&*()+=[]\\\',{}|\":<>?;-_.";
       for (var i = 0; i < input.length; i++)
       {
           if (iChars.indexOf(input.charAt(i)) != -1)
           {
           alert ("Please Remove Special characters And Try Again.!!");
           document.getElementById(cntrl).value="";
           document.getElementById(cntrl).focus();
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
 <table style="width:100%;" class="contents">
 <tr class="headerContent">
 <td colspan="4">
 Health Camp Schedule and Reminder Time(Days) Gap Management (Value Range is From 1-999 Days)
 </td>
 </tr>
 <tr class="headerContent">
 <td style="width:25%"> Schedule Min Gap<sup>*</sup></td>
 <td style="width:25%">Schedule Max Gap<sup>*</sup></td>
 <td style="width:25%">Reminder Min Gap<sup>*</sup></td>
<td style="width:25%">Reminder Max Gap<sup>*</sup></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="txtgreen" runat="server" MaxLength="2" onblur="return chkSpecialChars('txtgreen')"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="txtpink" runat="server" MaxLength="3" onblur="return chkSpecialChars('txtpink')"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtorange" runat="server" MaxLength="2" onblur="return chkSpecialChars('txtorange')"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtred" runat="server" MaxLength="3" onblur="return chkSpecialChars('txtred')"></asp:TextBox>
 </td>
 </tr>
 <tr>
<td  colspan="4">
<asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Update" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click"   />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>

 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
 </table>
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
    </form>
</body>
</html>
