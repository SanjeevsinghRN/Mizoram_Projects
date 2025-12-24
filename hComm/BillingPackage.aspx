<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BillingPackage.aspx.cs" Inherits="hComm_BillingPackage"  EnableSessionState="readonly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hComm: Hospital Management Platform: Billing Package</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
var gridView = $get('<%= this.GVBillPackage.ClientID %>'); 

pnlPopup.style.display = '';	 
var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

var x=gridViewBounds.x+300;
var y=gridViewBounds.y+50; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() { 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
} 

function ValidateSearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="BtnSearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <div style="width:100%;text-align:center" class="headerContent">Billing Package Information : <a href="NewPackage.aspx" id="a_newbranch" runat="server" class="formbutton"> &nbsp; Add New Package &nbsp; </a></div>
 <div id="TrZone" runat="server" visible="false" class="contentBack" style="width:100%"> 
 <span class="contentbold" style="width:150px; display:inline-block"> Zone/City<sup>*</sup></span> : 
 <asp:DropDownList ID="DdlZone" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlZone_OnSelectedIndexChanged">
 </asp:DropDownList>
 <br />
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <span class="contentbold" style="width:150px; display:inline-block"> Provider</span> :  
 <asp:DropDownList ID="DdlHosp" runat="server" CssClass="content" OnSelectedIndexChanged="DdlHosp_OnSelectedIndexChanged" AutoPostBack="true" >
 </asp:DropDownList>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlZone" />
 </Triggers>
 </asp:UpdatePanel>
 </div>
 <table style="width:100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td style="height:50px; text-align:center">
 <asp:TextBox ID="Textsearch" runat="server" Width="350px" MaxLength="50"></asp:TextBox>&nbsp;
 <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="BtnSearch_OnClick" OnClientClick="return ValidateSearch();" />
 </td>
 </tr>
 <tr>
 <td  style="height:200px; vertical-align:top; ">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVBillPackage" runat="server" EnableViewState="false" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" PageSize="20" OnPageIndexChanging="GVBillPackage_OnPageIndexChanging" AllowPaging="True" > 
 <Columns> 
 <asp:HyperLinkField DataTextField="PACKAGENAME" HeaderText="Billing Package" SortExpression="PACKAGENAME" DataNavigateUrlFields="PACKAGEID" DataNavigateUrlFormatString="NewPackage.aspx?pkgId={0}" /> 
 <asp:BoundField DataField="SPECIALITY" HeaderText="Medical Speciality" SortExpression="SPECIALITY"/>
 <asp:BoundField DataField="DESCRIPTION" HeaderText="Package Description" SortExpression="DESCRIPTION"/> 
 <asp:BoundField DataField="TOTALCHARGE" HeaderText="Total Billing Charges" SortExpression="TOTALCHARGE"/>
 <asp:BoundField DataField="WARDTYPE" HeaderText="Room/Ward type" SortExpression="WARDTYPE"/>
 <asp:BoundField DataField="STATUS" HeaderText="Active" SortExpression="STATUS"/>
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 </asp:GridView>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
 <asp:AsyncPostBackTrigger ControlID="DdlHosp" />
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <br />
 </td>
 </tr>
 </table>
  
 </form>
</body>
</html>
