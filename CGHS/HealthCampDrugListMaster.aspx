<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampDrugListMaster.aspx.cs" Inherits="CGHS_HealthCampDrugListMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Drug List Master</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script> 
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
var txt1=document.getElementById('<%=TxtBrandName.ClientID%>');
var txt2=document.getElementById('<%=TxtGenericName.ClientID%>');
var txt3=document.getElementById('<%=TxtClassName.ClientID%>');
var btntype = document.getElementById('<%=BtnSaveUpdate.ClientID%>').value;

if(txt1.value.length<3)
{
alert('Please Enter Brand Name With Atleast 3 Characters !!');
txt1.focus();
return false;
}
if(!chkSpecialChars(txt2))
{
return false;
}
if(document.getElementById('<%=hidGenericName.ClientID%>').value=="")
{
alert('Please Enter Generic Name With Atleast 3 Characters !!');
txt2.focus();
return false;
}
if(!chkSpecialChars(txt1))
{
return false;
}
if(document.getElementById('<%=hidClassName.ClientID%>').value=="")
{
alert('Please Enter Class Name With Atleast 3 Characters !!');
txt3.focus();
return false;
}
if(!chkSpecialChars(txt3))
{
return false;
}
{
var grid=document.getElementById ("<%=GVDrugList.ClientID %>");
for(var i=1;i<grid.rows.length;i++)
{
var celltext1 ="";
var celltext2 ="";
var celltext3 ="";
if(isFireFox())
{
celltext1=(grid.rows[i].cells[0].textContent);
celltext2=(grid.rows[i].cells[1].textContent);
celltext3=(grid.rows[i].cells[2].textContent);
}
else
{
celltext1=(grid.rows[i].cells[0].innerText);
celltext2=(grid.rows[i].cells[1].innerText);
celltext3=(grid.rows[i].cells[2].innerText);
}
if(txt1.value.toUpperCase()== celltext1 && btntype=="Update")
{
if(txt2.value.toUpperCase() ==celltext2 && txt3.value.toUpperCase() ==celltext3)
{
document.getElementById ('<%= LblMsg.ClientID %>').innerHTML="";
alert("The Brand Name,Generic Name and Class Name Already Exists !!");
txt1.focus();
return false;
}
}
else if(txt1.value.toUpperCase()== celltext1 && btntype=="Save")
{
document.getElementById ('<%= LblMsg.ClientID %>').innerHTML="";
alert("The Brand Name Already Exists !!");
txt1.focus();
return false;
}
}
}
}

function isFireFox()
{
return navigator.appName == "Netscape";
}

function chkSpecialChars(control)
{
var input = control.value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
control.focus();
return false;
}
}
return true;
}

function ValidateSearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}

function Clear()
{
document.getElementById("<%=TxtGenericName.ClientID%>").value="";
document.getElementById("<%=TxtBrandName.ClientID%>").value="";
document.getElementById("<%=TxtClassName.ClientID%>").value="";
document.getElementById("<%=hidGenericName.ClientID%>").value="";
document.getElementById("<%=TxtClassName.ClientID%>").value="";
document.getElementById("<%=BtnSaveUpdate.ClientID%>").value="Save";
document.getElementById("<%=LblMsg.ClientID%>").innerText="";
document.getElementById("Tab_BrandMaster").style.display='none'
document.getElementById("Tab_BrandMaster").style.visibility = 'hidden';
}

function showHideContent(id, show)
 { 
 if (document.getElementById(id)) 
 {
 var elem = document.getElementById(id);
 if (show) 
 {
 elem.style.display = 'block';
 elem.style.visibility = 'visible';
 } 
 else
 {
 elem.style.display = 'none';
 elem.style.visibility = 'hidden';
 } 
 document.getElementById("<%=TxtGenericName.ClientID%>").value="";
 document.getElementById("<%=TxtBrandName.ClientID%>").value="";
 document.getElementById("<%=TxtClassName.ClientID%>").value="";
 document.getElementById("<%=BtnSaveUpdate.ClientID%>").value="Save";
 document.getElementById('Lblmsg').innerText="";
 }
 } 	
 
function GenericNameSelected(source ,eventArgs)
{
document.getElementById("hidGenericName").value="";
var GenericNameID=eventArgs.get_value();
if(GenericNameID.length>3)
{
document.getElementById("hidGenericName").value=GenericNameID; 
}
}

function ClassNameSelected(source ,eventArgs)
{
document.getElementById("hidClassName").value="";
var ClassNameID=eventArgs.get_value();
if(ClassNameID.length>3)
{
document.getElementById("hidClassName").value=ClassNameID; 
}
}
 
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

<table style="width:100%" >
<tr class="headerContent">
<td style="text-align:center" >Drug List Master <asp:Button ID="btnAddNewDrug" runat="server" Text="Add New Drug" OnClick="btnAddNewDrug_OnClick" CssClass="formbutton" Width="120px" /> 
 </td>
 </tr>
<tr>
 <td align="center" style="height:50px" >
 <asp:TextBox ID="Textsearch" runat="server" Width="35%" MaxLength="100"></asp:TextBox>&nbsp;
 <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="BtnSearch_OnClick" OnClientClick="return ValidateSearch();" />
 </td>
 </tr>
 <tr>
 <td>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%" id="Tab_BrandMaster" runat="server" visible="false">
 <tr class="headerContent" runat="server" id="TRsheet1">
 <td style="width:33%">Brand Name<sup>*</sup></td>
 <td style="width:33%">Generic Name<sup>*</sup></td>
 <td style="width:33%">Class<sup>*</sup></td>
 </tr> 
 <tr runat="server" id="TRsheet2"> 
 <td><asp:TextBox ID="TxtBrandName" runat="server" MaxLength="100" Width="98%"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtGenericName" runat="server" MaxLength="100" Width="98%"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="AutoCompleteExtenderBehavior1" runat="server"
 MinimumPrefixLength="3" ServiceMethod="LoadDrugGenericNameList" ServicePath="GetGenericNameAuto.asmx" 
 TargetControlID="TxtGenericName" OnClientItemSelected="GenericNameSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="WatermarkExtender1" BehaviorID="WatermarkExtenderBehavior1" TargetControlID="TxtGenericName" 
 WatermarkCssClass="watermarked" WatermarkText="Enter Drug Generic Name" runat="server"
 ></ajaxToolkit:TextBoxWatermarkExtender>
 <input id="hidGenericName" type="hidden" runat="server" />
 </td>
 <td><asp:TextBox ID="TxtClassName" runat="server" MaxLength="100" Width="98%"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteExtenderBehavior2" runat="server"
 MinimumPrefixLength="3" ServicePath="GetDrugClassAuto.asmx" ServiceMethod="LoadDrugClassList" TargetControlID="TxtClassName"
 OnClientItemSelected="ClassNameSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="WatermarkExtender2" BehaviorID="WatermarkExtenderBehavior2" runat="server" TargetControlID="TxtClassName"
 WatermarkCssClass="watermarked" WatermarkText="Enter Drug Class"></ajaxToolkit:TextBoxWatermarkExtender>
  <input id="hidClassName" type="hidden" runat="server" />
 </td> 
 </tr>
 <tr>
 <td colspan="5"> 
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbutton" OnClientClick="return ItemValidate();" OnClick="BtnSaveUpdate_Click" /> &nbsp; 
 <input type="button" value="Cancel" id="BtnClear" class="formbutton" onclick="showHideContent('Tab_BrandMaster', false)" />
 <br />
 </td>
 </tr>
 </table>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" />
 <asp:asyncPostBackTrigger ControlID="GVDrugList" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
 
 <tr><td>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label> <br />
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView CssClass="content" ID="GVDrugList" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="true" DataKeyNames="ID" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="10" OnPageIndexChanging="GVDrugList_OnPageIndexChanging"
 OnSelectedIndexChanged="GVDrugList_OnSelectedIndexChanged" OnRowDataBound="GVDrugList_OnRowDataBound" OnRowCommand="GVDrugList_OnRowCommand">
 <Columns>
 <asp:BoundField DataField="ID" HeaderText="DRUG LIST ID" Visible="false" SortExpression=""/> 
 <asp:BoundField DataField="BRANDNAME" HeaderText="BRAND NAME" SortExpression="BRANDNAME"/>
 <asp:BoundField DataField="GENERICNAME" HeaderText="GENERIC NAME" SortExpression="GENERICNAME"/> 
 <asp:BoundField DataField="CLASSNAME" HeaderText="CLASS" SortExpression="CLASSNAME"/>
 <asp:BoundField DataField="UPDATEDBY" HeaderText="UPDATED BY" SortExpression="UPDATEDBY"/>
 <asp:BoundField DataField="UPDATETIME" HeaderText="UPDATE TIME" SortExpression="UPDATETIME"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 <asp:ButtonField CommandName="Remove" Text="Delete" ButtonType="Link" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" />
 <asp:asyncPostBackTrigger ControlID="GVDrugList" />
 </Triggers>
 </asp:UpdatePanel>
 </td></tr>
</table>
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
 
</form>
</body>
</html>
