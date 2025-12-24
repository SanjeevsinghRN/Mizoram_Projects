<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsAdjudicationEnable.aspx.cs" Inherits="LabSync_ClaimsAdjudicationEnable" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Claims Auto Adjudication Engine Enable </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
  pnlPopup.style.display = '';	 
var x=400;
var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 
 pnlPopup.style.display = 'none';
 } 
 </script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 
 <table style="width:100%; text-align:center">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent">Claims AutoAdjudication and Validation Engine Management </div>
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GrdCliamAdjEnable" /> 
 </Triggers>
 </asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel2">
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
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:GridView CssClass="content" ID="GrdCliamAdjEnable" runat="server" Width="100%" DataKeyNames="OPTYPE" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AllowPaging="false" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" OnRowDataBound="GrdCliamAdjEnable_OnRowDataBound" OnSelectedIndexChanged="GrdCliamAdjEnable_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name">
 </asp:BoundField>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code"> 
 </asp:BoundField>
 <asp:TemplateField HeaderText="Status" Visible="false">
 <ItemTemplate>
 <asp:Label ID="Lblstatus" runat="server" Text='<%# Eval("VSTATUS") %>'></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 
 <asp:CommandField ShowSelectButton="True" SelectText="Enable" HeaderText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 </asp:UpdatePanel>
 
 <div style="height:100px">
 </div>
 </td>
 </tr>
 </table> 
 </form>
</body>
</html>
