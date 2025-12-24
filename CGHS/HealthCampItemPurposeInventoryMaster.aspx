<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampItemPurposeInventoryMaster.aspx.cs" Inherits="CGHS_HealthCampItemPurposeInventoryMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" href="../Progress.css" type="text/css" />
 <title>Item Purpose Inventory Master</title>
 
 <script type="text/javascript" language="javascript">

function onUpdating()
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=200;
var y=50; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() 
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
function Clear()
{
document.getElementById ('<%= TxtItemPurpose.ClientID %>').value="";
document.getElementById ('<%= LblMsg.ClientID %>').innerHTML="";
return false;
}

function validate1()
{
var PayMethod=document.getElementById('<%=DdlItemType.ClientID %>').value;
 if(PayMethod=="Select Item Type")
  {
 alert('Please Select Item Type!!');
 return false;
  }
var ddl = document.getElementById("<%=DdlItemType.ClientID %>");
var txt= document.getElementById ("<%=TxtItemPurpose.ClientID %>");
if(txt.value.length<2)
{
alert("Please Enter Item Purpose With Atleast 3 Characters !!");
txt.focus();
return false;
}
if(!chkSpecialChars())
{
return false;
}
else
{
var grid=document.getElementById ("<%=GVArticleType.ClientID %>");
for(var i=1;i<grid.rows.length;i++)
{
var celltext1 ="";
var celltext2 ="";
var ddltext="";
if(isFireFox())
{
celltext1=(grid.rows[i].cells[0].textContent);
celltext2=(grid.rows[i].cells[1].textContent);
ddltext = ddl.options[ddl.selectedIndex].value;
}
else
{
celltext1=(grid.rows[i].cells[0].innerText);
celltext2=(grid.rows[i].cells[1].innerText);
ddltext = ddl.options[ddl.selectedIndex].value;
}
if(txt.value.toUpperCase()== celltext1 && ddltext ==celltext2)
{
document.getElementById ('<%= LblMsg.ClientID %>').innerHTML="";
alert("The Item Purpose and Item Type Already Exists !!");
txt.focus();
return false;
}
}
}
}

function isFireFox()
{
return navigator.appName == "Netscape";
}

function chkSpecialChars()
{
var input=document.getElementById('<%=TxtItemPurpose.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById('<%=TxtItemPurpose.ClientID %>').focus();
return false;
}
}
return true;
}

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode >= 97 && keyCode <= 122)
{
return true;
}else if(keyCode == 32||keyCode == 8 || keyCode == -1 )
{
return true;
}
else if(keyCode >= 65 && keyCode <= 90)
{
return true;
} 
else if(keyCode >= 48 && keyCode <= 57 || keyCode==45)
{
return true;
}
else
{
return false;
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%">
 <tr> 
 <td>
 <asp:UpdatePanel id="UpdatePanel1" UpdateMode="Conditional" runat="server">
 <contenttemplate>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<div style="width:100%; " class="headerContent">Item Purpose Master </div>
 <table style="width:100%" class="content">
 <tr class="headerContent">
 <td style="width:50%">Item Type<sup>*</sup></td> 
 <td style="width:50%">Item Purpose <sup>*</sup></td> 
 </tr>
 <tr>
 <td>
<asp:DropDownList ID="DdlItemType" runat="server" CssClass="content" OnSelectedIndexChanged="DdlItemType_OnSelectedIndexChanged" AutoPostBack="true">
</asp:DropDownList>
</td>
 <td>
 <asp:TextBox ID="TxtItemPurpose" runat="server" MaxLength="100" Width="98%" onblur=" return chkSpecialChars('TxtItemPurpose');"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbutton" Width="100px" OnClick ="BtnSaveUpdate_OnClick" OnClientClick ="return validate1();"/> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbutton" Width="100px" OnClick ="BtnClear_Click"/>
 </td>
 </tr> 
 <tr>
 <td colspan="2">
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView CssClass="content" ID="GVArticleType" runat="server" Width="100%" CaptionAlign="Left" AllowPaging="true" PageSize="10" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="ID"
 OnSelectedIndexChanged ="GVArticleType_OnSelectedIndexChanged" OnPageIndexChanging="GVArticleType_OnPageIndexChanging" 
 OnRowDataBound="GVArticleType_OnRowDataBound" OnRowCommand="GVArticleType_OnRowCommand">
 <Columns>
 <asp:BoundField DataField="ID" HeaderText="PURPOSE ID" Visible="false" SortExpression="" />
 <asp:BoundField DataField="ITEMPURPOSE" HeaderText="ITEM PURPOSE" SortExpression="ITEMPURPOSE" />
 <asp:BoundField DataField="ITEMTYPE" HeaderText="ITEM TYPE" SortExpression="ITEMTYPE" />
 <asp:BoundField DataField="UPDATEDBY" HeaderText="UPDATED BY" SortExpression="UPDATEDBY" />
 <asp:BoundField DataField="UPDATETIME" HeaderText="UPDATE TIME" SortExpression="UPDATETIME" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 <asp:ButtonField CommandName="Remove" Text="Delete" ButtonType="Link" Visible="false"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView> 
</td></tr>
</table>
</contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" />
 <asp:AsyncPostBackTrigger ControlID="GVArticleType" />
 <asp:AsyncPostBackTrigger ControlID="DdlItemType" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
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
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </form>
</body>
</html>
