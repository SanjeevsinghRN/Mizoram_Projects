<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimProcessFees.aspx.cs" Inherits="Payer_ClaimProcessFees" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Claim Process Master Management</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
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
 function DecimalValidate(eventRef)
{	
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode >= 48 && keyCode <= 57 )
	{
	return true;
	}
	if(keyCode == 46 || keyCode == 8 ||keyCode == -1  )
	{
	return true;
	}
	else
	{
		return false;
	}
}
function Validate() 
{  
 var RB1 = document.getElementById("<%=rbfeestype.ClientID%>"); 
 var radio = RB1.getElementsByTagName("input");
 for (var x = 0; x < radio.length; x ++) 
 {
   if (radio[x].checked) 
    {
      return radio[x].value ;
    }
 }
 }
function validateFields() 
{ 
var str="<";
var str1="/>";
if((document.getElementById('<%=txtfeesvalue.ClientID%>').value.indexOf(str)>=0)||(document.getElementById('<%=txtfeesvalue.ClientID%>').value.indexOf(str1)>=0))
{
 alert("Enter a Valid Fees value !!");
 return false;
}
if(document.getElementById('<%=txtfeesvalue.ClientID%>').value.length < 1)
{
alert("Please Enter a Fees value !!");
document.getElementById("<%=txtfeesvalue.ClientID%>").focus();
return false;
}
var click=Validate();
if((click =="P"))
{
if(parseInt(document.getElementById('<%=txtfeesvalue.ClientID%>').value)>100)
{
 alert('Please Enter Correct Fees Value In % !!');
 document.getElementById("<%=txtfeesvalue.ClientID%>").focus();
 return false;
 }
}
document.getElementById("<%=BTNUpdate.ClientID%>").style.visibility='hidden'; 
setTimeout("document.getElementById('<%=BTNUpdate.ClientID%>').style.visibility='visible'",10000) 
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
 <table style="width:100%;" class="contents">
 <tr class="headerContent">
 <td colspan="3">
 Claim Process Fees Management
 </td>
 </tr>
 <tr class="headerContent">
 <td style="width:25%">Fees Type<sup>*</sup></td>
 <td style="width:25%">Fees Value<sup>*</sup></td>
<td>Service Tax Enabled</td>
 </tr>
 <tr>
 <td>

     <asp:RadioButtonList ID="rbfeestype" runat="server" RepeatDirection="Horizontal">
     <asp:ListItem Value="A" Selected="True">Absolute</asp:ListItem>
     <asp:ListItem Value="P" > % </asp:ListItem>
     </asp:RadioButtonList>
 </td>
 <td>
 <asp:TextBox ID="txtfeesvalue" runat="server" MaxLength="5"></asp:TextBox>
 </td>
<td>
<asp:CheckBox ID="CB_ST" runat="server" />Yes
</td>
 </tr>
     
 <tr>
<td  colspan="3">
<asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Update" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click" />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>

 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
  <br />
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
