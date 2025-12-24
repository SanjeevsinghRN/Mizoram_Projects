<%@ Page Language="C#" AutoEventWireup="true" CodeFile="XMLMapping.aspx.cs" Inherits="LabSync_XMLMapping" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> XML Server Mapping </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent">XML Server Mapping &nbsp;
 <a href="PreAuth_DataMapper.aspx" id="a6" class="formbutton">Field Mapper</a> &nbsp;
 <a href="HospcodeMapper.aspx" id="a1" class="formbutton">Hospcode Mapper</a> &nbsp;
<a href="StatusMapper.aspx" id="a2" class="formbutton">Status Mapper</a> &nbsp;
<a href="InscmpMapper.aspx" id="a3" class="formbutton">Insurance Mapper</a>&nbsp;
<a href="RelationMapper.aspx" id="a4" class="formbutton">Relation Mapper</a>&nbsp;
<a href="TPAZoneMapper.aspx" id="a5" class="formbutton">Zone Mapper</a>&nbsp;
<a href="MapperMailID.aspx" id="a7" class="formbutton">Email Id</a>&nbsp;

 </div>
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridAff" /> 
 </Triggers>
 </asp:UpdatePanel>
  <br />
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
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"   OnRowDataBound="GridAff_OnRowDataBound" OnSelectedIndexChanged="GridAff_SelectedIndexChanged"  >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Payer Name">
 </asp:BoundField>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Payer Code">
 </asp:BoundField>
 <asp:BoundField DataField="MAPPERSTATUS" HeaderText="Mapping Status"> 
 </asp:BoundField>
 <asp:TemplateField HeaderText="Status" Visible="false">
 <ItemTemplate>
 <asp:Label ID="Lblstatus" runat="server" Text='<%# Eval("MAPPERSTATUS") %>'></asp:Label>
 </ItemTemplate>
  </asp:TemplateField>
 <asp:CommandField ShowSelectButton="True"  SelectText="Enable" HeaderText="Update" />
 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 </asp:UpdatePanel>
 
 <br /> 
  <br /> 
 </td>
 </tr>
 </table> 
 </form>
</body>
</html>
