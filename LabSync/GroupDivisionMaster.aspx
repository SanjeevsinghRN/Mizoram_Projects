<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GroupDivisionMaster.aspx.cs" Inherits="LabSync_GroupDivisionMaster" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
  <title>Village, Card Type and Family Type Master Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=50;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function chkSpecialChars()
{
var input=document.getElementById('<%=TxtItemType.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById('<%=TxtItemType.ClientID %>').focus();
return false;
}
}
return true;
}

function validateText()
{
var card=document.getElementById('<%=TxtItemType.ClientID %>').value;
var str="<";
var str1="/>";
var str2="--";
var str3=";"; 
if((card.indexOf(str)>=0)||(card.indexOf(str1)>=0)||(card.indexOf(str2)>=0)||(card.indexOf(str3)>=0))
{
 alert("Please Remove Special Char.(<,/>,--,;)!!");
 document.getElementById('<%=TxtItemType.ClientID %>').focus();
 return false;
}
else
{
return true;
}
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
if(document.getElementById(txtInput1).value.length<2)
{
alert('Please Enter ' + type + ' Name !!');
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
if(!validateText())
{
return false;
}
if(!chkSpecialChars())
{
return false;
}
return true; 
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100% " class="content" >
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabItem" runat="server" visible="True">
<tr class="headerContent"> 
<td style="width:20%;">
 Group/Division Name<sup>*</sup></td>
<td style="width:80%">
 Group/Division Description<sup>*</sup>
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
<asp:Button ID="BtnItemUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnItemUpdate_OnClick" OnClientClick="return ValidateTypeInput('TxtItemType','TxtItemDesc','Group/Division');" /> &nbsp; &nbsp; 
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
<td style="height:500px;vertical-align:top;">
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblItem" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GVItem" runat="server" Width="100%" AllowPaging="True" PageSize="10" AllowSorting="true" OnPageIndexChanging="GVItem_OnPageIndexChanging"
 AutoGenerateColumns="False"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" DataKeyNames="GROUPID,GROUPNAME" OnSelectedIndexChanged="GVItem_OnSelectedIndexChanged" OnSorting="GVItem_Sorting" >
<Columns> 
<asp:BoundField DataField="GROUPNAME" HeaderText="Group/Division" SortExpression="GROUPNAME"/>
<asp:BoundField DataField="GROUPDESC" HeaderText="Description" SortExpression="GROUPDESC"/> 
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time" Visible="false" SortExpression="ENTRYDATE" />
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
