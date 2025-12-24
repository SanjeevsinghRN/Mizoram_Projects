<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true" EnableSessionState="ReadOnly" CodeFile="DCTestSpecialityUpdate.aspx.cs" Inherits="DCTestSpecialityUpdate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Diagnostic Test Speciality Update </title>
 <link rel="stylesheet" href="../stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 
<script type="text/javascript" language="javascript">

function onUpdating()
{ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = ''; 

var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
var x=100;
var y=100; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 

pnlPopup.style.display = 'none';
} 

</script>

<script type="text/javascript" language="javascript">

function ValidateTest()
{
var dcTest=document.getElementById("<%=LBXDcTest.ClientID%>");
var count=0;
var i;

for(i=0;i<dcTest.length;i++)
{
if(dcTest[i].selected)
{
count++;
break;
}
}

if(count<1)
{
alert("Please Select Diagnostic Test !!");
dcTest.focus();
return false;
}
if(document.getElementById("<%=DdlSpeciality1.ClientID%>").value=="0")
{
alert("Please Select New Speciality !!");
document.getElementById("<%=DdlSpeciality1.ClientID%>").focus();
return false;
}

if(document.getElementById("<%=DdlSpeciality.ClientID%>").value==document.getElementById("<%=DdlSpeciality1.ClientID%>").value)
{
alert("Please Select different Speciality and New Speciality !!");
document.getElementById("<%=DdlSpeciality1.ClientID%>").focus();
return false;
}
}
</script>
 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table width="100%" class="content">
 <tr class="headerContent1">
 <td colspan="3">
 Diagnostic Test Spciality Update 
 </td>
 </tr>
 <tr class="headerContent1">
 <td class="contentBold" style="width:25%">Speciality</td>
 <td class="contentBold" style="width:50%">Diagnostic Test</td>
 <td class="contentBold" style="width:50%">New Speciality</td>
 </tr>
 <tr class="contentBack">
 <td>
 <asp:DropDownList ID="DdlSpeciality" runat="server" AutoPostBack="true" CssClass="content" Width="98%" OnSelectedIndexChanged="DdlSpeciality_SelectedIndexChanged" />
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:ListBox ID="LBXDcTest" runat="server" Rows="10" CssClass="content" SelectionMode="Multiple" Width="98%"></asp:ListBox>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
 </Triggers> 
 </asp:UpdatePanel>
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
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td>
 <td>
 <asp:DropDownList ID="DdlSpeciality1" runat="server" CssClass="content" Width="98%" />
 </td>
 </tr>
 <tr>
 <td colspan="3">
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="formbutton" OnClientClick="return ValidateTest();" OnClick="BtnUpdate_OnClick" /> &nbsp; 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <br /> <br />
 </contenttemplate> 
 </asp:UpdatePanel>

 </td>
 </tr>
 </table>

 </form>
</body>
</html>
