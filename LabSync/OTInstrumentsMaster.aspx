<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OTInstrumentsMaster.aspx.cs" Inherits="LabSync_OTInstrumentsMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>OT Instruments Master Management Platform</title>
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
<li><a href="#" rel="searchtab1">OT Instrument</a></li>
<li><a href="#" rel="searchtab3">Category</a></li>
<li><a href="#" rel="searchtab4">SubCategory</a></li>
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
 OT Instrument<sup>*</sup></td>
 <td style="width:15%">
 Category</td>
 <td style="width:15%">
 Sub-Category
 </td>
<td style="width:50%">
 Item Description<sup>*</sup>
</td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtItemType" runat="server" MaxLength="100"></asp:TextBox> 
</td>
<td>
<asp:DropDownList ID="Ddlcat1" runat="server" CssClass="content" Width="98%">
</asp:DropDownList>
</td>
<td>
<asp:DropDownList ID="Ddlsubcat1" runat="server" CssClass="content" Width="98%">
</asp:DropDownList>
</td>
<td>
<asp:TextBox ID="TxtItemDesc" runat="server" MaxLength="200" Width="98%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnItemUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClientClick="return ValidateTypeInput('TxtItemType','TxtItemDesc','Item');" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCancel" style="width:70px;" class="formbutton" runat="server" />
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
<asp:GridView CssClass="content" ID="GVItem" runat="server" Width="100%" AllowPaging="True" PageSize="20"  
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" DataKeyNames="ITEMID,ITEMTYPE" >
<Columns> 
<asp:BoundField DataField="ITEMTYPE" HeaderText="OT Instrument"/>
<asp:BoundField DataField="CATEGORYTYPE" HeaderText="Category "/>
<asp:BoundField DataField="CATEGORYTYPE" HeaderText="Sub-Category "/>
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
<asp:TextBox ID="TxtCategoryType" runat="server" MaxLength="100"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtCategoryDesc" runat="server" MaxLength="200" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnCatUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClientClick="return ValidateTypeInput('TxtCategoryType','TxtCategoryDesc','Category');"/> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCatCancel" style="width:70px;" class="formbutton" runat="server" />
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
 
<asp:GridView CssClass="content" ID="GVCategory" runat="server" Width="100%" AllowPaging="True"  PageSize="20"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="CATEGORYID,CATEGORYTYPE" >   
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
<asp:TextBox ID="TxtSubCategoryType" runat="server" MaxLength="100"></asp:TextBox> 
</td>
<td>
<asp:DropDownList ID="DdlCategory" runat="server" CssClass="content" Width="97%">
</asp:DropDownList>
</td>
<td>
<asp:TextBox ID="TxtSubCategoryDesc" runat="server" MaxLength="200" Width="80%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnSubCatUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClientClick="return ValidateTypeSubCatInput();" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnSubCatCancel" style="width:70px;" class="formbutton" runat="server" />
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
 
<asp:GridView CssClass="content" ID="GVSubCategory" runat="server" Width="100%" AllowPaging="True" pagesize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="SUBCATEGORYID,SUBCATEGORYTYPE"  >     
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
