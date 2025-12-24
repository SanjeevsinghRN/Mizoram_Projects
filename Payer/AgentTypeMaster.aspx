<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AgentTypeMaster.aspx.cs" EnableSessionState="ReadOnly" Inherits="Payer_RoomTypeMaster" ValidateRequest="false"  %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Agent type Master database </title>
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
 
function Validate()
{
document.getElementById('Lblmsg').style.display = 'none';
var rType=document.getElementById('<%=TxtRoomType.ClientID%>');

if(rType.value.length<2)
{
alert("Please Enter Agent Type, It Should Contain Minimum Two Characters !!");
rType.focus();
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

if (keyCode==45 || keyCode==95)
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
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent"> Agent Type/ Class Master  Management
 </div> 
 <br />
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="180px">Agent Type<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtRoomType" runat="server" MaxLength="50"></asp:TextBox>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
 </Triggers>
 </asp:UpdatePanel>
 <br />
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Width="150px" Text="Add New Agent Type"  OnClick="BtnSave_Click" OnClientClick="return Validate()" ></asp:Button>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView CssClass="content" ID="grdRoomType" runat="server" AllowPaging="false" AutoGenerateColumns="False" 
 AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" 
 OnRowDataBound="GVRoomType_RowDataBound" OnSelectedIndexChanged="GVRoomType_SelectedIndexChanged">
 <Columns>
  <asp:BoundField HeaderText="Agent Type" DataField="AGENTTYPE" />
  <asp:BoundField HeaderText="Updated By" DataField="UPDATEDBY" />
  <asp:BoundField HeaderText="Update Time" DataField="UPDATETIME1" />
  <asp:CommandField ShowSelectButton="True" SelectText="Delete"/>
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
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
 <div style="height:50px">
 
 </div>
 </td>
 </tr>
 </table> 
 </form>
</body>
</html>
