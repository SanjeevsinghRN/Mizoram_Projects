<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NSPCodePrefixPayer.aspx.cs" Inherits="LabSync_TollFreeFaxNumPayer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Manage Hospital Code Prefix and Suffix</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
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
</script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=DdlPayer.ClientID%>').value == "0")
{
 alert('Please Select Payer !!');
 document.getElementById('<%=DdlPayer.ClientID%>').focus();
 return false;
}

if(document.getElementById('<%=TxtTollFree.ClientID%>').value.length <2)
{
 alert('Please Enter Hospital/NSP Code Prefix !!');
 document.getElementById("<%=TxtTollFree.ClientID%>").focus();
 return false;
}

return true;
} 
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}"><tr> <td> 
<div style="width:100%; " class="headerContent">Payer Hospital/NSP Code Prefix and Suffix Information </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent">
 <td style="width:30%"> Payer<sup>*</sup></td>
 <td style="width:30%"> Hospital Code Prefix<sup>*</sup></td>
 <td style="width:30%">Hospital Code Suffix</td>
 </tr>
 <tr>
 <td><asp:DropDownList ID="DdlPayer" runat="server" CssClass="content" Width="98%" AutoPostBack="true" ></asp:DropDownList></td>
 <td> <asp:TextBox ID="TxtTollFree" runat="server" MaxLength="50"></asp:TextBox></td>
    <td>
    <asp:TextBox ID="TxtEmail" runat="server" MaxLength="50"></asp:TextBox></td>
 </tr>

 <tr>
 <td colspan="5" style="height:150px" valign="top">
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb"  Width="120px" OnClientClick="return FormFieldValidate();" /> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb"  Width="120px" />

<br />
<br />

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVHealthScheme" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="ENTITYCODE,SCHEMEID"  
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="tpaname" HeaderText="Payer" />
 <asp:BoundField DataField="SUM_ASSURED" HeaderText="Hospital/NSP Code Prefix" /> 
 <asp:BoundField DataField="State" HeaderText="Hospital/NSP Code Suffix" />
 <asp:BoundField DataField="UPDATEBY" HeaderText="Updated By" />
 <asp:BoundField DataField="UPDATEON" HeaderText="Update Time " />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:asyncPostBackTrigger ControlID="GVHealthScheme" /> 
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
</td></tr></table>
    </form>
</body>
</html>
