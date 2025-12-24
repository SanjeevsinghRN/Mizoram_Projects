<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RoomTypeMaster.aspx.cs" EnableSessionState="ReadOnly" Inherits="Payer_RoomTypeMaster" ValidateRequest="false" EnableEventValidation="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Room type Master database </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript">

function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=130; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() { 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
} 

function chkSpecialChars()
{
var input=document.getElementById('<%=TxtRoomType.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById('<%=TxtRoomType.ClientID %>').focus();
return false;
}
}
return true;
}

function validateText()
{
var card=document.getElementById('<%=TxtRoomType.ClientID %>').value;
var str="<";
var str1="/>";
var str2="--";
var str3=";"; 
if((card.indexOf(str)>=0)||(card.indexOf(str1)>=0)||(card.indexOf(str2)>=0)||(card.indexOf(str3)>=0))
{
 alert("Please Remove Special Char.(<,/>,--,;)!!");
 document.getElementById('<%=TxtRoomType.ClientID %>').focus();
 return false;
}
else
{
return true;
}
}
 
function Validate()
{
document.getElementById('Lblmsg').style.display = 'none';
var rType=document.getElementById('<%=TxtRoomType.ClientID%>');

if(rType.value.length<1)
{
alert("Please Enter Room Type !!");
rType.focus();
return false;
}
if(rType.value.length<=1)
{
alert("Room Type Should Contain Minimum Two Characters !!");
rType.focus();
return false;
}
if(!validateText())
{
return false;
}
if(!chkSpecialChars())
 {
 return false;
 }
}

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) ||(keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}

if (keyCode == 40 || keyCode == 41 || keyCode==45 || keyCode==47)
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}

function setfocus()
{
document.getElementById('<%=TxtRoomType.ClientID%>').focus();
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form defaultfocus="TxtRoomType" defaultbutton="BtnSave"  id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%">
 <tr>
 <td style="height:700px;vertical-align:top;" > 
 <div style="width:100%;" class="headerContent"> Room Type/ Class of Accomodation Master  Management
 </div> 
 <br />
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="150px">Room Type<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtRoomType" runat="server" MaxLength="50"></asp:TextBox>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
 </Triggers>
 </asp:UpdatePanel>
 <br />
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Width="150px" Text="Add New Room Type"  OnClick="BtnSave_Click" OnClientClick="return Validate()" ></asp:Button>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView CssClass="content" ID="grdRoomType" runat="server" AllowPaging="true" PageSize="10" AutoGenerateColumns="False" 
 AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" 
 OnRowDataBound="GVRoomType_RowDataBound" OnSelectedIndexChanged="GVRoomType_SelectedIndexChanged" OnSorting="GVRoomType_Sorting" OnPageIndexChanging="GVRoomType_PageIndexChanging">
 <Columns>
 <asp:BoundField HeaderText="Entity Name" DataField="ENTITYNAME" SortExpression="ENTITYNAME" />
 <asp:BoundField HeaderText="Room Type" DataField="ROOMTYPE" SortExpression="ROOMTYPE" />
 <asp:CommandField ShowSelectButton="True" SelectText="Delete"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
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
 </td>
 </tr>
 </table> 
 </form>
</body>
</html>
