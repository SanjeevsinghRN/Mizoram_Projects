<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialClaimTypeMaster.aspx.cs" Inherits="LabSync_SpecialClaimTypeMaster" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>Special Claim Type Master Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=140;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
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
if((card.indexOf(str)>=0)||(card.indexOf(str1)>=0)||(card.indexOf(str2)>=0))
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

function validateFields() 
{ 
if(document.getElementById('<%=TxtItemType.ClientID%>').value.length < 2)
{
alert("Please Enter a Special Claim Type !!");
document.getElementById("<%=TxtItemType.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TxtNumPolicy.ClientID%>').value.length < 1)
{
alert("Please Enter a #/Policy(Family) !!");
document.getElementById("<%=TxtNumPolicy.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TxtValuePolicy.ClientID%>').value.length < 1)
{
alert("Please Enter a Value/Policy(Family) !!");
document.getElementById("<%=TxtValuePolicy.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TxtNumMember.ClientID%>').value.length < 1)
{
alert("Please Enter a  #/Member  !!");
document.getElementById("<%=TxtNumMember.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TxtValueMember.ClientID%>').value.length < 1)
{
alert("Please Enter a Value/Member !!");
document.getElementById("<%=TxtValueMember.ClientID%>").focus();
return false;
}

var claimtype=new Array("<%=TxtNumPolicy.ClientID %>","<%=TxtValuePolicy.ClientID %>","<%=TxtNumMember.ClientID %>","<%=TxtValueMember.ClientID %>" );  
for(var i=0;i<claimtype.length;i=i+1)
{
if(document.getElementById(claimtype[i]).value.length>1)
{
if(!parseInt(document.getElementById(claimtype[i]).value,10))
{
alert("Please Enter special Calim type value in Number !! ");
document.getElementById(claimtype[i]).focus();    
return false;
}
}
}
if(!chkSpecialChars())
{
return false;
}
if(!validateText())
{
return false;
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabItem" runat="server" visible="True">
<tr class="headerContent"> 
<td style="width:20%;">
 Special Claim Type<sup>*</sup></td>
<td style="width:20%">
  #/Policy(Family)<sup>*</sup>
</td>
<td style="width:20%;">
 Value/Policy(Family)<sup>*</sup></td>
<td style="width:20%">
  #/Member<sup>*</sup>
</td>
<td style="width:20%;">
 Value/Member<sup>*</sup></td>
</tr>
<tr> 
<td>
<asp:TextBox ID="TxtItemType" runat="server" MaxLength="50"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtNumPolicy" runat="server" MaxLength="3"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtValuePolicy" runat="server" MaxLength="10"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtNumMember" runat="server" MaxLength="3"></asp:TextBox> 
</td>
<td>
<asp:TextBox ID="TxtValueMember" runat="server" MaxLength="10"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="5">
<asp:Button ID="BtnItemUpdate" runat="server" Text="Save" Width="70px" CssClass="formbutton" OnClick="BtnItemUpdate_OnClick" OnClientClick="return validateFields();" /> &nbsp; &nbsp; 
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
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GVItem" runat="server" Width="100%"  AutoGenerateColumns="False" AllowPaging="true" AllowSorting="true" PageSize="10"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" DataKeyNames="CLAIMTYPEID" OnSelectedIndexChanged="GVItem_SelectedIndexChanged" OnSorting="GVItem_Sorting" OnPageIndexChanging="GVItem_PageIndexChanging" >
<Columns> 
<asp:BoundField DataField="CLAIMTYPE" HeaderText="Special Claim Type" SortExpression="CLAIMTYPE"/>
<asp:BoundField DataField="NOPERPOLICY" HeaderText="#/Policy(Family)" SortExpression="NOPERPOLICY"/> 
<asp:BoundField DataField="VALUEPERPOLICY" HeaderText="Value/Policy(Family)" SortExpression="VALUEPERPOLICY"/>
<asp:BoundField DataField="NOPERMEMBER" HeaderText="#/Member" SortExpression="NOPERMEMBER"/>
<asp:BoundField DataField="VALUEPERMEMBER" HeaderText="Value/Member" SortExpression="VALUEPERMEMBER"/> 
<asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" SortExpression="UPDATEDBY"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnItemUpdate" />
<asp:AsyncPostBackTrigger ControlID="BtnCancel" />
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
