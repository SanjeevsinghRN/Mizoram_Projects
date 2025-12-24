<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InventoryMaster.aspx.cs" ValidateRequest="false" Inherits="LabSync_InventoryMaster" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Inventory Master Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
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
alert('Please Enter ' + type + ' Type !!');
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

function ValidateTypeSubCatInput()
{
if(document.getElementById('<%=TxtSubCategoryType.ClientID%>'))
{
if(document.getElementById('<%=TxtSubCategoryType.ClientID%>').value.length<1)
{
alert('Please Enter SubCategory Type !!');
document.getElementById('<%=TxtSubCategoryType.ClientID %>').focus();
return false;
}
if(document.getElementById('<%=DdlCategory.ClientID%>').value=="Select Category Type")
{
alert('Please Select Category !!');
document.getElementById('<%=DdlCategory.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtSubCategoryDesc.ClientID%>').value.length<3)
{
alert('Please Enter SubCategory Description !!');
document.getElementById('<%=TxtSubCategoryDesc.ClientID%>').focus();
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
<ul id="searchtab" class="shadetabs" style="text-align:center; font-size:10px; ">
<li><a href="#" rel="searchtab1">Item Type</a></li>
<li><a href="#" rel="searchtab2">Inventory Type</a></li>
<li><a href="#" rel="searchtab3">Category</a></li>
<li><a href="#" rel="searchtab4">SubCategory</a></li>
<li><a href="#" rel="searchtab5">Discount Type</a></li>
<li><a href="#" rel="searchtab6">Cost Type</a></li>
<li><a href="#" rel="searchtab7">Material Issue Type</a></li>
<li><a href="#" rel="searchtab8">Material Receipt Type</a></li>
<li><a href="#" rel="searchtab9">U/M</a></li>
</ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 5px" class="contents">

<div id="searchtab1" class="tabcontent" >
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabItem" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%;">
 Item Type<sup>*</sup></td>
<td style="width:80%">
 Item Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtItemType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtItemDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnItemUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnItemUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtItemType','TxtItemDesc','Item');" /> &nbsp; &nbsp; 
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
<asp:GridView CssClass="content" ID="GVItem" runat="server" Width="100%" AllowPaging="True" PageSize="20"  OnPageIndexChanging="GVItem_OnPageIndexChanging"
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" DataKeyNames="ITEMID,ITEMTYPE" OnSelectedIndexChanged="GVItem_OnSelectedIndexChanged" >
<Columns> 
<asp:BoundField DataField="ITEMTYPE" HeaderText="Item Type"/>
<asp:BoundField DataField="ITEMDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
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
<table width="100%" id="TabInventory" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 Inventory Type<sup>*</sup></td>
<td style="width:80%">
 Inventory description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtInventoryType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtInventoryDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnInvUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnInvUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtInventoryType','TxtInventoryDesc','Inventory');"  /> &nbsp; &nbsp; 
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
 
<asp:GridView CssClass="content" ID="GVInventory" runat="server" Width="100%" AllowPaging="True" PageSize="20" OnPageIndexChanging="GVInventory_OnPageIndexChanging"
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="INVENTORYID,INVENTORYTYPE" OnSelectedIndexChanged="GVInventory_OnSelectedIndexChanged"  >
<Columns> 
<asp:BoundField DataField="INVENTORYTYPE" HeaderText="Inventory Type"/>
<asp:BoundField DataField="INVENTORYDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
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
<table width="100%" id="TabCategory" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 Category<sup>*</sup></td>
<td style="width:80%">
 Category Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtCategoryType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtCategoryDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnCatUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnCatUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtCategoryType','TxtCategoryDesc','Category');"/> &nbsp; &nbsp; 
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
 
<asp:GridView CssClass="content" ID="GVCategory" runat="server" Width="100%" AllowPaging="True"  PageSize="20" OnPageIndexChanging="GVCategory_OnPageIndexChanging"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="CATEGORYID,CATEGORYTYPE" OnSelectedIndexChanged="GVCategory_OnSelectedIndexChanged" >   
<Columns> 
<asp:BoundField DataField="CATEGORYTYPE" HeaderText="Category Type"/>
<asp:BoundField DataField="CATEGORYDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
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
 
<div id="searchtab4" class="tabcontent">
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel7" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabSubCategory" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 SubCategory<sup>*</sup></td>
<td style="width:20%">
 Category<sup>*</sup></td>
<td style="width:50%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtSubCategoryType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:DropDownList ID="DdlCategory" runat="server" CssClass="content" Width="97%">
</asp:DropDownList>
</td>
<td>
<asp:TextBox ID="TxtSubCategoryDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnSubCatUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnSubCatUpdate_OnClick" OnClientClick="return ValidateTypeSubCatInput();" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnSubCatCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVSubCategory" />
<asp:AsyncPostBackTrigger ControlID="BtnCatUpdate" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UpdatePanel8" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblSubCategory" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
<asp:GridView CssClass="content" ID="GVSubCategory" runat="server" Width="100%" AllowPaging="True" pagesize="20" OnPageIndexChanging="GVSubCategory_OnPageIndexChanging"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="SUBCATEGORYID,SUBCATEGORYTYPE" OnSelectedIndexChanged="GVSubCategory_OnSelectedIndexChanged" >     
<Columns> 
<asp:BoundField DataField="SUBCATEGORYTYPE" HeaderText="SubCategory Type"/>
<asp:BoundField DataField="CATEGORYTYPE" HeaderText="Category Type"/>
<asp:BoundField DataField="SUBCATEGORYDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSubCatUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanel8">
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
 
<div id="searchtab5" class="tabcontent">
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UPDiscTbl" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabDiscount" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 Discount Type<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtDiscType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtDiscDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnDiscUpdate" runat="server" Text="Save" Width="70px" OnClick="BtnDiscUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtDiscType','TxtDiscDesc','Discount');" CssClass="formbutton" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnDiscCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVDiscount" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UPDiscGrid" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblDiscount" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
<asp:GridView CssClass="content" ID="GVDiscount" runat="server" Width="100%" AllowPaging="False" 
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="DISCOUNTID,DISCOUNTTYPE" OnSelectedIndexChanged="GVDiscount_OnSelectedIndexChanged" >
<Columns> 
<asp:BoundField DataField="DISCOUNTTYPE" HeaderText="Discount Type"/>
<asp:BoundField DataField="DISCOUNTDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnDiscUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender5" runat="server" TargetControlID="UPDiscGrid">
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
 
<div id="searchtab6" class="tabcontent">
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UPCostTbl" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabCost" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 Cost Type<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtCostType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtCostDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnCostUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnCostUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtCostType','TxtCostDesc','Cost');" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCostCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVCost" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UPCostGrid" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblCost" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
<asp:GridView CssClass="content" ID="GVCost" runat="server" Width="100%" AllowPaging="false" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="COSTID,COSTTYPE" OnSelectedIndexChanged="GVCost_OnSelectedIndexChanged">
<Columns> 
<asp:BoundField DataField="COSTTYPE" HeaderText="Cost Type"/>
<asp:BoundField DataField="COSTDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnCostUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender6" runat="server" TargetControlID="UPCostGrid">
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
 
<div id="searchtab7" class="tabcontent">
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UPIssueTbl" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabMaterialIssue" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 Material Issue Type<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtMIssueType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtMIssueDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnMIssueUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnMIssueUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtMIssueType','TxtMIssueDesc','Material Issue');" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnMIssueCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVMatlIssue" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UPIssueGrid" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblMIssue" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
<asp:GridView CssClass="content" ID="GVMatlIssue" runat="server" Width="100%" AllowPaging="false" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="MATERIALID,MATERIALTYPE" OnSelectedIndexChanged="GVMatlIssue_OnSelectedIndexChanged" >
<Columns> 
<asp:BoundField DataField="MATERIALTYPE" HeaderText="Material Issue Type"/>
<asp:BoundField DataField="MATERIALDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>     
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnMIssueUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender7" runat="server" TargetControlID="UPIssueGrid">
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
<div id="searchtab8" class="tabcontent">

<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UPReceiptTbl" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabMaterialReceipt" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 Material Receipt Type<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtMRcptType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtMRcptDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnMRcptUpdate" runat="server" Text="Save" Width="70px" OnClick="BtnMRcptUpdate_OnClick" CssClass="formbutton" OnClientClick="return ValidateTypeInput('TxtMRcptType','TxtMRcptDesc','Material Receipt');" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnMRcptCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVMReceipt" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UPReceiptGrid" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblMReceipt" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
<asp:GridView CssClass="content" ID="GVMReceipt" runat="server" Width="100%" AllowPaging="false" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="MATERIALID,MATERIALTYPE" OnSelectedIndexChanged="GVMReceipt_OnSelectedIndexChanged" >
<Columns> 
<asp:BoundField DataField="MATERIALTYPE" HeaderText="Material Receipt Type"/>
<asp:BoundField DataField="MATERIALDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnMRcptUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender8" runat="server" TargetControlID="UPReceiptGrid">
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
 
<div id="searchtab9" class="tabcontent">
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UPUMTbl" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabUM" runat="server" visible="false">
<tr class="headerContent"> 
<td style="width:20%">
 U/M<sup>*</sup></td>
<td style="width:80%">
 Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtUMType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtUMDesc" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2" >
<asp:Button ID="BtnUMUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton"  OnClick="BtnUMUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtUMType','TxtUMDesc','Unit/Measurement');" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnUMCancel" style="width:70px;" class="formbutton" runat="server" onserverclick="BtnCancel_Click" />
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVUM" />
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height: 150px;vertical-align:top">
<asp:UpdatePanel ID="UPUMGrid" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblUM" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
<asp:GridView CssClass="content" ID="GVUM" runat="server" Width="100%" AllowPaging="false" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="UMID,UMTYPE" OnSelectedIndexChanged="GVUM_OnSelectedIndexChanged" >
<Columns> 
<asp:BoundField DataField="UMTYPE" HeaderText="U/M"/>
<asp:BoundField DataField="UMDESC" HeaderText="Description"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnUMUpdate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender9" runat="server" TargetControlID="UPUMGrid">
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
