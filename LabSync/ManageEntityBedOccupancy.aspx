<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageEntityBedOccupancy.aspx.cs" Inherits="LabSync_ManageEntity"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridEntity.ClientID %>'); 
 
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
function Validatesearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}
 
 </script>

</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
  <table style="width:100%">
 <tr>
 <td style="height:400px; vertical-align:top; text-align:center"> 
 <div style="width:100%;" class="headerContent">
     Empanelled Provider Bed Occupancy Management 
 </div>
 <br />
    
     <asp:DropDownList ID="DdlCity" runat="server" CssClass="content" >
     </asp:DropDownList>
     <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="content" >
     </asp:DropDownList> 
     <asp:DropDownList ID="DdlSpeciality" runat="server" CssClass="content" >
     </asp:DropDownList> 
     <asp:DropDownList ID="DdlSubSpeciality" runat="server" CssClass="content" >
     </asp:DropDownList> 
     <asp:DropDownList ID="DdlHospType" runat="server" CssClass="content" >
     </asp:DropDownList> 
     <br />
     <br />
     <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click"/>
 <br />
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridEntity" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="20" RowStyle-HorizontalAlign="Left" >
 <Columns>
 
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME"/>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" SortExpression="ENTITYCODE" Visible="false"/>
 <asp:BoundField DataField="ENTITYTYPE_DISPLAY" HeaderText="Entity Type" SortExpression="ENTITYTYPE_DISPLAY" Visible="false">
 </asp:BoundField>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Provider Type" SortExpression="ENTITYNAME"/>
  <asp:BoundField HeaderText="Speciality" DataField="LOC" SortExpression="LOC"/>
 <asp:BoundField HeaderText="Location/City" DataField="LOC" SortExpression="LOC"/>
 <asp:BoundField HeaderText="District" DataField="LOC" SortExpression="LOC"/>

 <asp:BoundField HeaderText="Occupied Beds" DataField="PHONE1" SortExpression="PHONE1"/>
  <asp:BoundField HeaderText="Free Beds" DataField="PHONE1" SortExpression="PHONE1"/>
  <asp:BoundField HeaderText="Occupied OT Rooms" DataField="PHONE1" SortExpression="PHONE1"/>
  <asp:BoundField HeaderText="Free OT Rooms" DataField="PHONE1" SortExpression="PHONE1"/>
  <asp:BoundField HeaderText="Last Updated By" DataField="PHONE1" SortExpression="PHONE1"/>
  <asp:BoundField HeaderText="Last Update Time" DataField="PHONE1" SortExpression="PHONE1"/>
 <asp:TemplateField Visible="false">
 <ItemTemplate>
 <asp:Label ID="lblentity" runat="server" Text='<%# Eval("ENTITYTYPE") %>' ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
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
