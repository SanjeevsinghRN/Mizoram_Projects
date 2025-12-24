<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MandatoryFieldMaster.aspx.cs" Inherits="LabSync_MandatoryFieldMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Mandatory Field Master</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
     <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridAff.ClientID %>'); 
 
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 
 pnlPopup.style.display = 'none';
 } 
 </script>
</head>
<body  onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" class="content">
<tr>
 <td style="height:800px; vertical-align:top"> 
  <div style="width:100%;" class="headerContent" >Mandatory Field Master </div>
 <span class="contentbold">Webform <sup>*</sup>  : </span> 
 <asp:DropDownList ID="DdlWebform" runat="server" AutoPostBack="true" CssClass="content" OnSelectedIndexChanged="DdlWebform_OnSelectedIndexChanged">
 </asp:DropDownList>
 <br />
 <br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource> 
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" AllowPaging="true" PageSize="15"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"  DataKeyNames="CONTROLID" OnRowDataBound="GridAff_OnRowDataBound" OnRowCommand="GridAff_OnRowCommand"  >
 <Columns>
 <asp:BoundField DataField="WEBCONTROLID" HeaderText="Input Control ID" SortExpression="WEBCONTROLID"/>
 <asp:BoundField DataField="CONTROLTYPE" HeaderText="Input Control Type" SortExpression="CONTROLTYPE"/>
 <asp:TemplateField HeaderText="Warning Message<sup>*</sup>">
 <ItemTemplate>
 <asp:TextBox ID="txtwarningmsg" runat="server" MaxLength="150" Text='<%# Eval("MESSAGE") %>'  Width="98%"></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Mandatory"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkmandaotory" runat="server" CommandName="Mandatory_Enable"  Text="Enable" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlWebform" />
<asp:AsyncPostBackTrigger ControlID="GridAff" />
</Triggers>
 </asp:UpdatePanel>
 <br />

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
 <div class="header">Searching...</div>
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
