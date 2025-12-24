<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampPackageMaster.aspx.cs" Inherits="CGHS_HealthCampPackageMaster"  EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hComm: Hospital Management Platform: Billing Package</title>
 <link rel="stylesheet" href="../stylesync.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 

pnlPopup.style.display = '';	 

var x=400;
var y=150; 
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
 <div style="width:100%;text-align:center" class="headerContent">HealthCamp Package Information   <a href="HealthCampPackageNew.aspx" id="a_newbranch" runat="server" class="formbutton">   New Package   </a></div>
 
 <table style="width:100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td style="height:50px; text-align:center">
 <asp:TextBox ID="Textsearch" runat="server" Width="350px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="BtnSearch_OnClick" OnClientClick="return ValidateSearch();" />
 </td>
 </tr>
 <tr>
 <td  style="height:404px; vertical-align:top; ">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVBillPackage" runat="server" EnableViewState="false" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" PageSize="10"  AllowPaging="True" OnPageIndexChanging="GVBillPackage_PageIndexChanging"> 
 <Columns> 
 <asp:HyperLinkField DataTextField="PACKAGENAME" HeaderText="Health Camp Package" SortExpression="PACKAGENAME" DataNavigateUrlFields="PACKAGEID" DataNavigateUrlFormatString="HealthCampPackageNew.aspx?pkgtpaId={0}" /> 
 <asp:BoundField DataField="CAMPTYPE" HeaderText="Camp Type" SortExpression="CAMPTYPE"/>
 <asp:BoundField DataField="SPECIALITY" HeaderText="Medical Speciality" SortExpression="SPECIALITY"/>
 <asp:BoundField DataField="DESCRIPTION" HeaderText="Package Description" SortExpression="DESCRIPTION"/> 
 <asp:BoundField DataField="TOTALCHARGE" HeaderText="Package Charge" SortExpression="TOTALCHARGE"/>
 <asp:BoundField DataField="STATUS" HeaderText="Active" SortExpression="STATUS"/>
 <asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" SortExpression="UPDATEDBY"/>
 <asp:BoundField DataField="UPDATETIME" HeaderText="Update Time " SortExpression="UPDATETIME"/>
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 </asp:GridView>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
 <%--<asp:AsyncPostBackTrigger ControlID="DdlHosp" />--%>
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
