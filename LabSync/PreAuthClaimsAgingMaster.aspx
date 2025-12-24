<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuthClaimsAgingMaster.aspx.cs" Inherits="LabSync_PreAuthClaimsAgingMaster" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>PreAuth & Claims Aging Master Management</title>
     <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=document.body.scrollHeight-150; 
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
alert("Please Enter a Green Threshold value !!");
document.getElementById("<%=txtgreen.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtpink.ClientID%>').value.length < 1)
{
alert("Please Enter a Pink Threshold value !!");
document.getElementById("<%=txtpink.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtorange.ClientID%>').value.length < 1)
{
alert("Please Enter a Orange Threshold value !!");
document.getElementById("<%=txtorange.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtgreen1.ClientID%>').value.length < 1)
{
alert("Please Enter a Green Threshold value !!");
document.getElementById("<%=txtgreen1.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtpink1.ClientID%>').value.length < 1)
{
alert("Please Enter a Pink Threshold value !!");
document.getElementById("<%=txtpink1.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=txtorange1.ClientID%>').value.length < 1)
{
alert("Please Enter a Orange Threshold value !!");
document.getElementById("<%=txtorange1.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=Txtgreenpay.ClientID%>').value.length < 1)
{
alert("Please Enter a Green Threshold value !!");
document.getElementById("<%=Txtgreenpay.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=Txtpinkpay.ClientID%>').value.length < 1)
{
alert("Please Enter a Pink Threshold value !!");
document.getElementById("<%=Txtpinkpay.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TxtOrapay.ClientID%>').value.length < 1)
{
alert("Please Enter a Orange Threshold value !!");
document.getElementById("<%=TxtOrapay.ClientID%>").focus();
return false;
}
var Agingval=new Array("<%=txtgreen.ClientID %>","<%=txtpink.ClientID %>","<%=txtorange.ClientID %>","<%=txtred.ClientID %>","<%=txtgreen1.ClientID %>","<%=txtpink1.ClientID %>","<%=txtorange1.ClientID %>","<%=txtred1.ClientID %>","<%=Txtgreenpay.ClientID %>","<%=Txtpinkpay.ClientID %>","<%=TxtOrapay.ClientID %>");  
for(var i=0;i<Agingval.length;i=i+1)
{
if(document.getElementById(Agingval[i]).value.length>1)
{
if(!parseFloat(document.getElementById(Agingval[i]).value,10))
{
alert("Please Enter Aging Threshold Master Management value in Number !! ");
document.getElementById(Agingval[i]).focus();    
return false;
}
}
}

if(parseInt(document.getElementById('<%=txtgreen.ClientID%>').value,10)>=parseInt(document.getElementById('<%=txtpink.ClientID%>').value,10))
{
alert("Pink Threshold value should be greater than Green Threshold value !! ");
document.getElementById("<%=txtpink.ClientID%>").focus();   
return false;
}
if(parseInt(document.getElementById('<%=txtpink.ClientID%>').value,10)>=parseInt(document.getElementById('<%=txtorange.ClientID%>').value,10))
{
alert("Orange Threshold value should be greater than Pink Threshold value !! ");
document.getElementById("<%=txtorange.ClientID%>").focus();   
return false;
}

if(parseInt(document.getElementById('<%=txtgreen1.ClientID%>').value,10)>=parseInt(document.getElementById('<%=txtpink1.ClientID%>').value,10))
{
alert("Pink Threshold value should be greater than Green Threshold value !! ");
document.getElementById("<%=txtpink1.ClientID%>").focus();   
return false;
}
if(parseInt(document.getElementById('<%=txtpink1.ClientID%>').value,10)>=parseInt(document.getElementById('<%=txtorange1.ClientID%>').value,10))
{
alert("Orange Threshold value should be greater than Pink Threshold value !! ");
document.getElementById("<%=txtorange1.ClientID%>").focus();   
return false;
}

if(parseInt(document.getElementById('<%=Txtgreenpay.ClientID%>').value,10)>=parseInt(document.getElementById('<%=Txtpinkpay.ClientID%>').value,10))
{
alert("Pink Threshold value should be greater than Green Threshold value !! ");
document.getElementById("<%=Txtpinkpay.ClientID%>").focus();   
return false;
}
if(parseInt(document.getElementById('<%=Txtpinkpay.ClientID%>').value,10)>=parseInt(document.getElementById('<%=TxtOrapay.ClientID%>').value,10))
{
alert("Orange Threshold value should be greater than Pink Threshold value !! ");
document.getElementById("<%=TxtOrapay.ClientID%>").focus();   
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
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="headerContent">
 <td colspan="4">
 PreAuth Aging Threshold Master Management (Value Range is From 1-99 hrs)
 </td>
 </tr>
 <tr class="headerContent">
 <td> Green Threshold (&lt;)<sup>*</sup></td>
 <td>Pink Threshold<sup>*</sup></td>
 <td>Orange<sup>*</sup></td>
<td>Red (&gt;)</td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="txtgreen" runat="server" MaxLength="2"></asp:TextBox> Hrs
 </td>
 <td>
 <asp:TextBox ID="txtpink" runat="server" MaxLength="2"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtorange" runat="server" MaxLength="2"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtred" runat="server" MaxLength="2" Enabled="false"></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent">
 <td colspan="4">
Claims Aging Threshold Master Management (Value Range is From 1-99 Days)
 </td>
 </tr>
 <tr class="headerContent">
 <td> Green Threshold (&lt;)<sup>*</sup></td>
 <td>Pink Threshold<sup>*</sup></td>
 <td>Orange<sup>*</sup></td>
<td>Red (&gt;)</td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="txtgreen1" runat="server" MaxLength="2"></asp:TextBox> Days
 </td>
 <td>
 <asp:TextBox ID="txtpink1" runat="server" MaxLength="2"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtorange1" runat="server" MaxLength="2"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="txtred1" runat="server" MaxLength="2" Enabled="false"></asp:TextBox>
 </td>
 </tr>
  <tr class="headerContent">
 <td colspan="4">
e-Payment Aging Threshold Master Management (Value Range is From 1-99 Days)
 </td>
 </tr>
 <tr class="headerContent">
 <td> Green Threshold (&lt;)<sup>*</sup></td>
 <td>Pink Threshold<sup>*</sup></td>
 <td>Orange<sup>*</sup></td>
<td>Red (&gt;)</td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="Txtgreenpay" runat="server" MaxLength="2"></asp:TextBox> Days
 </td>
 <td>
 <asp:TextBox ID="Txtpinkpay" runat="server" MaxLength="2"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtOrapay" runat="server" MaxLength="2"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtRedpay" runat="server" MaxLength="2" Enabled="false"></asp:TextBox>
 </td>
 </tr>
 <tr>
<td  colspan="4">

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Save" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click"   />
 <br />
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
