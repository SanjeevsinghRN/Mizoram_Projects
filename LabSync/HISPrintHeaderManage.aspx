<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HISPrintHeaderManage.aspx.cs" Inherits="HISPrintHeaderManage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> HMS: Print Header Footer Manage </title>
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

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
</script>
<script language="javascript" type="text/javascript">

function FieldValidate()
{
var entity=document.getElementById("<%=DdlEntity.ClientID%>");
if (entity.value=="Select Entity")
{
alert("Please Select Entity");
entity.focus();
return false;
}

if(document.getElementById("<%=BtnSave.ClientID%>").value=="Save")
{
var grid = document.getElementById("<%=GVPrintHeader.ClientID %>");
if(grid)
{
var i;
for (i=1; i<grid.rows.length; i++)
{
if(grid.rows[i].cells[1].innerHTML==entity.value)
{
alert("Header/Footer Already Exist for the Entity: " + grid.rows[i].cells[0].innerHTML);
return false;
}
}
}
}

var regexpr=/(.JPG|.JPEG|.GIF|.PNG|.jpeg|.jpg|.gif|.png)$/; 
var header= document.getElementById('<%=FileHeader.ClientID%>');
if(header.value.length<4)
{
alert("Please Select a Valid Header Image");
header.focus();
return false;
}
else
{
if (header.value.search(regexpr)==-1) 
{
alert("Header Image: Only jpg,gif and png File Format is Allowed");
header.focus();
return false;
}
}

var footer=document.getElementById('<%=FileFooter.ClientID%>');
if(footer.value.length>0)
{
if (footer.value.search(regexpr)==-1) 
{
alert("Footer Image: Only jpg,gif and png File Format is Allowed");
footer.focus();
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
 <div style="width:100%;" class="headerContent"> hComm/hConnect Print Header Footer Manage</div>
 <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="contentBack">
 <td class="contentbold" style="width:25%;" >
 Entity 
 </td>
 <td style="width:75%;">
 <asp:DropDownList ID="DdlEntity" runat="server" CssClass="content" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Header Image 
 </td>
 <td>
 <asp:FileUpload ID="FileHeader" runat="server" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Footer Image 
 </td>
 <td>
 <asp:FileUpload ID="FileFooter" runat="server" />
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" OnClick="BtnSave_OnClick" OnClientClick="return FieldValidate();" Text="Save" Width="100px" /> &nbsp; &nbsp; 
 <asp:Button id="BtnClear" runat="server" CssClass="formbutton" Text="Clear" OnClick="BtnClear_OnClick" Width="100px" />
 </td>
 </tr>
 </table>
 </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVPrintHeader" />
<asp:PostBackTrigger ControlID="BtnSave" />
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

 <div style="width:100%">
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVPrintHeader" runat="server" EnableViewState="true" Width="100%" 
 AutoGenerateColumns="False" AllowPaging="false" AllowSorting="False" OnSelectedIndexChanged="GVPrintHeader_OnSelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" />
 <asp:BoundField DataField="HEADERIMG" HeaderText="Header Image" />
 <asp:BoundField DataField="FOOTERIMG" HeaderText="Footer Image" />
 <asp:CommandField ShowSelectButton="true" SelectText="Update" HeaderText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
</div>
 
</form>
</body>
</html>
