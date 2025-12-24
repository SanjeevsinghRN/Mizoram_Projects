<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VillageCardFamilyMaster.aspx.cs" ValidateRequest="false" Inherits="LabSync_VillageCardFamilyMaster"  EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Village, Card Type and Family Type Master Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=50;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 

function ClearTypeInput(txtInput1,txtInput2,btnInput,ddlInput)
{
if(document.getElementById(txtInput1))
{
document.getElementById(txtInput1).value="";
document.getElementById(txtInput2).value="";
document.getElementById(btnInput).value="Save";
}
if(document.getElementById(ddlInput))
{
}
}

function ValidateTypeInput(txtInput1,txtInput2,type)
{
if(document.getElementById(txtInput1))
{
if(document.getElementById(txtInput1).value.length<1)
{
alert('Please Enter ' + type + ' Master/Type !!');
document.getElementById(txtInput1).focus();
return false;
}
if(document.getElementById(txtInput2).value.length<3)
{
alert('Please Enter ' + type + ' Description !!');
document.getElementById(txtInput2).focus();
return false;
}
}
return true; 
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server"> 
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td> 
<ul id="searchtab" class="shadetabs" style="text-align:center; font-size:11px; ">
<li><a href="#" rel="searchtab1">Village Master</a></li>
<li><a href="#" rel="searchtab2">Family Type</a></li>
<li><a href="#" rel="searchtab3">Card Type</a></li>
</ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 5px" class="contents">

<div id="searchtab1" class="tabcontent" >
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabItem" runat="server" visible="True">
<tr class="headerContent"> 
<td style="width:20%;">
 Village Name<sup>*</sup></td>
<td style="width:80%">
 Village Description such as PinCode/District<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtItemType" runat="server" MaxLength="50" onblur="return chkSpecialChars1('TxtItemType');"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtItemDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnItemUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnItemUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtItemType','TxtItemDesc','Village');" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVItem" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top;">
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblItem" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GVItem" runat="server" Width="100%" AllowPaging="True" PageSize="20"  
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"  AllowSorting="true"
  CaptionAlign="Left" DataKeyNames="VILLAGEID,VILLAGENAME" OnSelectedIndexChanged="GVItem_OnSelectedIndexChanged"  >
<Columns> 
<asp:BoundField DataField="VILLAGENAME" HeaderText="Village" SortExpression="VILLAGENAME"/>
<asp:BoundField DataField="VILLAGEDESC" HeaderText="Description" SortExpression="VILLAGEDESC"/> 
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time" Visible="false" SortExpression="ENTRYDATE" />
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update"  />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnItemUpdate" />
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

</td>
</tr>
</table>
</div>
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Updating...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>

<div id="searchtab2" class="tabcontent" >
<table style="width:100%" class="content" >
<tr>
<td> 

<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabInventory" runat="server" visible="True">
<tr class="headerContent"> 
<td style="width:20%">
 Family Type<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtInventoryType" runat="server" MaxLength="50" ></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtInventoryDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnInvUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnInvUpdate_OnClick"  OnClientClick="return ValidateTypeInput('TxtInventoryType','TxtInventoryDesc','Family');"  /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnInvCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />

</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVInventory"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UpdatePanel4" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblInventory" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
<asp:GridView CssClass="content" ID="GVInventory" runat="server" Width="100%"  PageSize="20" AllowPaging="true"  
 AutoGenerateColumns="False" AllowSorting="true" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="FAMILYID,FAMILYNAME" OnSelectedIndexChanged="GVInventory_OnSelectedIndexChanged"  >
<Columns> 
<asp:BoundField DataField="FAMILYNAME" HeaderText="Family Type" SortExpression="FAMILYNAME"/>
<asp:BoundField DataField="FAMILYDESC" HeaderText="Description" SortExpression="FAMILYDESC"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"  Visible="false"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnInvUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel4">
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
</td>
</tr>
</table>
</div>
 
<div id="searchtab3" class="tabcontent">
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabCategory" runat="server" visible="True">
<tr class="headerContent"> 
<td style="width:20%">
 Card Type<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtCategoryType" runat="server" MaxLength="50" onblur="return chkSpecialChars1('TxtCategoryType');"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtCategoryDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnCatUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnCatUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtCategoryType','TxtCategoryDesc','Card');"/> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCatCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVCategory" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UpdatePanel6" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblCategory" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" />
<asp:GridView CssClass="content" ID="GVCategory" runat="server" Width="100%"  PageSize="20" AllowPaging="true" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="CARDID,CARDTYPE" OnSelectedIndexChanged="GVCategory_OnSelectedIndexChanged" >     
<Columns> 
<asp:BoundField DataField="CARDTYPE" HeaderText="Card Type" SortExpression="CARDTYPE"/>
<asp:BoundField DataField="CARDDESC" HeaderText="Description" SortExpression="CARDDESC"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time" Visible="false"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnCatUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel6">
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
</td>
</tr>
</table>
</div>

</div>
</td>
</tr>
</table>
<script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") //"link" or "linkparent"
myprofile.init()

</script>
</form>
</body>
</html>
