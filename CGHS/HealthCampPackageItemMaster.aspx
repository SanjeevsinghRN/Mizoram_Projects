<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampPackageItemMaster.aspx.cs" Inherits="CGHS_HealthCampPackageItemMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Package Item Master Management</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 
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
<script language="javascript" type="text/javascript">


function ItemValidate() 
{
if(document.getElementById('<%=TxtItem.ClientID%>').value.length<3)
{
alert('Please Enter Package Item !!');
document.getElementById('<%=TxtItem.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtDesc.ClientID%>').value.length<3)
{
alert('Please Enter Description !!');
document.getElementById('<%=TxtDesc.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtCharge.ClientID%>').value.length<1)
{
alert('Please Enter Item Charge !!');
document.getElementById('<%=TxtCharge.ClientID%>').focus();
return false;
}
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

<table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr><td> 
<div style="width:100%;" class="headerContent">Package Item Master Management Information</div>
 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <input id="HidPackId" runat="server" type="hidden" />
<table style="width:100%" class="content" id="Tab_Items" runat="server" >
 <tr class="headerContent" runat="server" id="TRsheet1">
 <td style="width:25%">Package Item<sup>*</sup></td>
 <td style="width:30%">Description<sup>*</sup></td>
 <td style="width:62px">Item Charges<sup>*</sup></td>
 <td style="width:30%">Remarks</td>
 </tr> 
 <tr runat="server" id="TRsheet2"> 
 <td><asp:TextBox ID="TxtItem" runat="server" MaxLength="500" Width="98%"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtDesc" runat="server" MaxLength="500" Width="98%" TextMode="MultiLine" ></asp:TextBox></td>
 <td style="width: 62px"><asp:TextBox ID="TxtCharge" runat="server" MaxLength="10" Width="98%"   ></asp:TextBox></td> 
 <td ><asp:TextBox ID="TxtRemark" runat="server" MaxLength="500" Width="98%" TextMode="MultiLine"  ></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="5"> 
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Add New Item"  CssClass="formbuttonb" OnClientClick="return ItemValidate();" Width="120px" OnClick="BtnSaveUpdate_Click" />   
 <asp:Button ID="BtnClear" runat="server" Text="Clear"  CssClass="formbuttonb" Width="120px" OnClick="BtnClear_Click" /> 
 <br />
 </td>
 </tr>
</table>
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> <br />
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView CssClass="content" ID="GVPkgItem" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="true" DataKeyNames="PACKAGE_ITEM_ID" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"  CaptionAlign="Left" AllowPaging="true" OnSelectedIndexChanged="GVPkgItem_SelectedIndexChanged" PageSize="10">
 <Columns>
 <asp:BoundField DataField="PACKAGE_ITEM" HeaderText="Package Item"  SortExpression="PACKAGE_ITEM"/> 
 <asp:BoundField DataField="DESCRIPTION" HeaderText="Description" SortExpression="DESCRIPTION"/>
 <asp:BoundField DataField="ITEM_CHARGES" HeaderText="Item Charges" SortExpression="ITEM_CHARGES"/>
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks"  SortExpression="REMARKS"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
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
 </td></tr>
</table>
</form>
</body>
</html>
