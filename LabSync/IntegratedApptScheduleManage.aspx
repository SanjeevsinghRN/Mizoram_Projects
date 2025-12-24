<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IntegratedApptScheduleManage.aspx.cs" Inherits="IntegratedApptScheduleManage" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity: Integrated Appointment Schedule Manage </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
function onUpdating()
{
var pnlPopup = $get('<%=this.pnlPopup.ClientID%>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=50;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() 
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
function Validate()
{
var entity=document.getElementById("<%=DdlEntity.ClientID%>");
if (entity.value=="Select Entity")
{
alert("Please Select Entity !!");
entity.focus();
return false;
}
}

function Clear()
{
document.getElementById("<%=LblMsg.ClientID%>").innerHTML='';
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="BtnEnable" defaultfocus="DdlEntity">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%;" class="headerContent"> Entity: Integrated Appointment Schedule Manage</div>

 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="contentBack">
 <td class="contentbold" style="width:20%;" >
 Entity 
 </td>
 <td style="width:50%;">
 <asp:DropDownList ID="DdlEntity" runat="server" CssClass="content" />
 </td>
 <td>
 <asp:Button id="BtnEnable" runat="server" CssClass="formbutton" OnClick="BtnEnable_OnClick"  Text="Enable" Width="100px" OnClientClick="return Validate();" />
 </td>
 </tr>
 <tr>
 <td colspan="3" style="height:300px; vertical-align:top">
 <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVEnableEntity" runat="server" EnableViewState="true" Width="100%" 
  AutoGenerateColumns="False" AllowPaging="true" AllowSorting="False" OnSelectedIndexChanged="GVEnableEntity_OnSelectedIndexChanged" 
  OnRowDataBound="GVEnableEntity_OnRowDataBound"  DataKeyNames="VSTATUS" PageSize="20" OnPageIndexChanging="GVEnableEntity_OnPageIndexChanging">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" />
 <asp:TemplateField HeaderText="Status" Visible="false">
 <ItemTemplate>
 <asp:Label ID="Lblstatus" runat="server" Text='<%# Eval("VSTATUS") %>'></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:CommandField ShowSelectButton="true" SelectText="Enable" HeaderText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnEnable" />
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
 </td>
 </tr>
 </table>
</form>
</body>
</html>
