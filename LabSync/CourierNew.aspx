<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeFile="CourierNew.aspx.cs" Inherits="LabSync_CourierNew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title> Courier Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script language="javascript" type="text/javascript">

function validate(type)
{ 
if (document.getElementById("<%=TxtRefname.ClientID%>").value.length<3)
{
alert("Please Enter Courier Company Name !!");
document.getElementById("<%=TxtRefname.ClientID%>").focus();
return false;
}
if(document.getElementById("<%=TxtRefManager.ClientID%>").value.length<3)
{
alert("Please Enter Courier Company Manager Name !!");
document.getElementById("<%=TxtRefManager.ClientID%>").focus();
return false;
}
if(document.getElementById("<%= TxtRefManMobile.ClientID%>").value.length<10)
{
alert("Please Enter Courier Manager Mobile Number !!");
document.getElementById("<%= TxtRefManMobile.ClientID%>").focus();
return false;
}
if(document.getElementById("<%=TextAddress.ClientID%>").value.length<3)
{
alert("Please Enter Address !!");
document.getElementById("<%=TextAddress.ClientID%>").focus();
return false;
}
if (document.getElementById("<%=TextCity.ClientID%>").value.length<3)
{
alert("Please Enter City !!");
document.getElementById("<%=TextCity.ClientID%>").focus();
return false;
} 
if (document.getElementById("<%=TextState.ClientID%>").value.length<3)
{
alert("Please Enter State !! ");
document.getElementById("<%=TextState.ClientID%>").focus();
return false;
}
if(!ValidateEmail(document.getElementById('<%=TextEmail.ClientID %>')))
{
return false;
}
if (document.getElementById("<%=TextEmail1.ClientID%>").value.length>0)
{
if(!ValidateEmail(document.getElementById('<%=TextEmail1.ClientID %>')))
{
return false;
}
}
if(document.getElementById("<%=TextMobile.ClientID%>").value.length<10)
{
alert("Please Enter Company Mobile No !! ");
document.getElementById("<%=TextMobile.ClientID%>").focus();
return false;
}
if(type=='btnsave')
{
document.getElementById("<%=BtnSave.ClientID%>").style.visibility='hidden';    
setTimeout("document.getElementById('<%=BtnSave.ClientID%>').style.visibility='visible'",10000)
}
}
function ValidateEmail(Obj)
{
if(!echeck(Obj.value))
{
Obj.focus();
return false;
}
else
{
return true;
}
}
function EnableCourierCompany()
{
document.getElementById("<%=LblCusName.ClientID%>").innerHTML=document.getElementById("<%=BtnActivate.ClientID%>").value;
$find('MPE1').show();  
return false; 
}

function LoginIdValidate1(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 		
if(keyCode ==32)
{
return true; 
}
else if(!LoginIdValidate(eventRef))
{
return false;
}
else
{
return true; 
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" class="headerContent">
 Add/Update Courier Company Information</div>
 <table class="contents" style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr >
 <td class="contentbold" style="width:25%">Courier Company Name<sup>*</sup></td>
 <td style="width:25%"><asp:TextBox ID="TxtRefname" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentbold" style="width:25%">Courier Manager Name<sup>*</sup></td>
 <td style="width:25%">
 <asp:TextBox ID="TxtRefManager" runat="server" MaxLength="50" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Courier Type<sup>*</sup></td>
 <td><asp:RadioButtonList ID="RadReftype" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Selected="True">National</asp:ListItem>
 <asp:ListItem>International</asp:ListItem>
 <asp:ListItem>Regional</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td class="contentbold">Courier Manager Mobile<sup>*</sup></td>
 <td ><asp:TextBox ID="TxtRefManMobile" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td> 
 </tr>
 <tr>
<td class="contentbold">Address<sup>*</sup></td>
<td>
<asp:TextBox ID="TextAddress" MaxLength="70" runat="server" Width="98%"></asp:TextBox>
</td>
<td class="contentbold">
 Registration Number </td>
<td>
<asp:TextBox ID="TextRegNumber" MaxLength="20" runat="server" Width="98%"></asp:TextBox>
</td>
</tr>
 <tr class="contentBack">
 <td class="contentbold">
 City<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TextCity" MaxLength="50" runat="server" Width="98%"></asp:TextBox></td>
 <td class="contentbold">
 PinCode</td>
 <td>
 <asp:TextBox ID="TextPinCode" MaxLength="10" runat="server" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 State<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TextState" MaxLength="50" runat="server" Width="98%"></asp:TextBox>
 </td>
 <td class="contentbold">
 Country</td>
 <td>
 <asp:DropDownList ID="DdlCountry" runat="server" Width="98%">
 </asp:DropDownList>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Email Id<sup>*</sup> 
 </td>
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
 <asp:TextBox ID="TextPhone" MaxLength="15" runat="server" Width="98%"></asp:TextBox>
 </td>
 <td class="contentbold">
 Mobile No.<sup>*</sup></td>
 <td>
 <asp:TextBox ID="TextMobile" MaxLength="15" runat="server" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Alternate Land Line Phone No.</td>
 <td>
 <asp:TextBox ID="TextPhone1" MaxLength="15" runat="server" Width="98%"></asp:TextBox>
 </td>
 <td class="contentbold">
 Alternate Mobile No.</td>
 <td>
 <asp:TextBox ID="TextMobile1" MaxLength="15" runat="server" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">PAN No.</td>
 <td><asp:TextBox ID="TxtPan" runat="server" MaxLength="30" Width="98%"></asp:TextBox></td>
 <td class="contentbold">TAN No.</td>
 <td><asp:TextBox ID="Txttan" runat="server" MaxLength="30" Width="98%" ></asp:TextBox></td> 
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">Service Tax Reg. No.</td>
 <td><asp:TextBox ID="TxtServTax" runat="server" MaxLength="30" Width="98%"></asp:TextBox></td>
 <td colspan="2"></td>
 </tr>
 <tr >
 <td class="contentbold" style="height: 102px">
 Profile</td>
 <td colspan="3" class="content" style="height: 102px">
 <asp:TextBox ID="TextProfile" runat="server" Rows="5" Columns="10" MaxLength="4000" TextMode="MultiLine" Width="98%">
 </asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td colspan="4">
 <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton" Width="110px" OnClientClick="return validate();"  OnClick="BtnSave_Click"/> &nbsp; &nbsp; 
  <asp:Button ID="BtnActivate" runat="server" Text="Enable" CssClass="formbutton" Width="110px" Visible="false" OnClientClick="return EnableCourierCompany();"/>
 </td>
 </tr>
 </table>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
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
 <asp:Panel ID="PanelCancel" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="content">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent"> Are You Sure to <label id="LblCusName" runat="server" ></label>&nbsp; the Courier Company ? 
 <input type="hidden" runat ="server" id="HidTarget" /> 
 </asp:Panel><br /> 
 Please Enter Remarks: &nbsp;<asp:TextBox ID="TxtCancelremarks" runat="server" Width="250" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnActiveYes" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnActiveYes_Click" />&nbsp;&nbsp;
 <asp:Button ID="BtnActiveNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE1" PopupControlID="PanelCancel" 
 CancelControlID="BtnActiveNo" PopupDragHandleControlID="Panel4" X="300" Y="120" /> 
 <br />
 <br />
 </form>
</body>
</html>
