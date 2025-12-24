<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_TPAPackageInfo.aspx.cs" Inherits="OP_PPN_OP_TPAPackageInfo" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Package Rates</title>
<link rel="stylesheet" href="" type="text/css" runat="server" id="hConStyle" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script language="javascript" type="text/javascript">
function validate_checkbox(rdo)
{
all=document.getElementsByTagName("input");
count=0;
for(i=0;i<all.length;i++)
{
if(all[i].type=="checkbox")
{ 
if(all[i].checked==true)
{
count++;
}
}
}
if(count>1)
{
for(i=0;i<all.length;i++)
{
if(all[i].type=="checkbox")
{
all[i].checked=false; 
} 
}
}
if(count!=0)
{
rdo.checked=true;
} 
} 
var rowindex=0;
function PkgSelectedOrNot()
{
all=document.getElementsByTagName("input");
flag=false;
count=0;
for(i=0;i<all.length;i++)
{
if(all[i].type=="checkbox")
{ 
count++;
if(all[i].checked==true)
{ 
flag=true;
break;
}
}
} 
if(!flag)
{ 
alert("Please Select a Provider/Package !!");
return false;
}
else
{rowindex=count;
return true;
}
}

function PkgRemoveConfirm()
{
if(PkgSelectedOrNot())
{    
if(confirm('Are You Sure to Remove Package?'))
{
return true;
}
else
{
return false;
}
}
else
{
return false;
}
}

function ShowPopup()
{
if(PkgSelectedOrNot())
{
var gridViewId = '<%=GridViewUploadPaymentFileListing.ClientID%>';
var gridViewCtl = document.getElementById(gridViewId);   
if(gridViewCtl.rows[rowindex].cells[1].innerText)
{
document.getElementById('<%=LblProvider.ClientID%>').innerHTML=gridViewCtl.rows[rowindex].cells[1].innerText;
}
else
{
document.getElementById('<%=LblProvider.ClientID%>').innerHTML=gridViewCtl.rows[rowindex].cells[1].textContent;
}    

document.getElementById('<%=DDLGrade.ClientID%>').value=gridViewCtl.rows[rowindex].cells[2].innerHTML;
$find('MPE1').show(); 
return false;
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
<table  style="width:100%" >
<tr>
<td class="headerContent">
Package Rates</td>
</tr> 
<tr>
<td class="contentbold">
    Hospital <asp:TextBox ID="txtHospital" runat="server" /><asp:Button ID="btnSearch" Text="Search" runat="server" OnClick="btnSearch_Click" />
</td>
</tr>
<tr>
<td class="content" >
<asp:Button id="BTNunPaid" runat="server" CssClass="formbutton" Text="View Package Rate" OnClick="BTNunPaid_ServerClick"/> &nbsp;
<asp:Button id="BTNRemove" runat="server" CssClass="formbutton" Text="Remove Package" OnClick="BTNRemove_ServerClick"/> &nbsp;
<asp:Button id="BtnGrade" runat="server" CssClass="formbutton" Text="Update Grade" OnClientClick="return ShowPopup();" /><%--OnClick="BtnGrade_Click" --%>
</td>
</tr> 
<tr>
<td >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" AllowPaging="True" AllowSorting="True"
AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left"  Width="100%" PageSize="20" DataKeyNames="DCLABCODE" OnPageIndexChanging="GridViewUploadPaymentFileListing_OnPageIndexChanging" OnRowDataBound="GridViewUploadPaymentFileListing_RowDataBound">
<Columns>
<asp:TemplateField HeaderText="select">
<ItemTemplate>
<asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
</ItemTemplate>
<HeaderTemplate>
</HeaderTemplate>
<ItemStyle HorizontalAlign="Center"/>
<HeaderStyle HorizontalAlign="Center" Width="25px"/>
</asp:TemplateField>
<asp:HyperLinkField DataNavigateUrlFields="DCLABCODE,DCLABNAME" DataTextField="DCLABNAME" HeaderText="Provider Name/Package" DataNavigateUrlFormatString="OP_TpaHospPackageData.aspx?Providercode={0}&amp;Providername={1}" SortExpression="DCLABNAME"/> 
<asp:BoundField HeaderText="Grade" DataField="GRADE" SortExpression="GRADE"/>
<asp:BoundField HeaderText="Location" DataField="LOC" SortExpression="LOC"/> 
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite"  />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BTNunPaid" /> 
<asp:AsyncPostBackTrigger ControlID="BTNRemove" /> 
<asp:AsyncPostBackTrigger ControlID="BtnUpdateGrade" />   
</Triggers> 
</asp:UpdatePanel> 
</td></tr>
</table>
<asp:Panel ID="PanelGrade" runat="server" Style="display: none; width:600px;" CssClass="modalPopup"> 
<div class="headerContent1"> 
Update Grade
</div> 
<table class="content" style="width:100%">
<tr>
<td class="contentField" style="width:20%">Provider Name</td>
<td style="width:40%">
<asp:Label runat="server" ID="LblProvider"></asp:Label>
</td> 
<td class="contentField" style="width:20%">Grade</td>
<td style="width:20%"><asp:DropDownList ID="DDLGrade" runat="server">
<%--<asp:ListItem>A</asp:ListItem>
<asp:ListItem>B</asp:ListItem>
<asp:ListItem>C</asp:ListItem>
<asp:ListItem>D</asp:ListItem>--%>
</asp:DropDownList></td>
</tr>
</table> 
<br />
<input type="hidden" id="Hidden1" runat="server" />
<div style="text-align: center;"> 
<asp:Button Text="Update" runat="server" ID="BtnUpdateGrade" CssClass="formbutton" OnClientClick="return ValidateFieldDoc();" OnClick="BtnUpdateGrade_Click"  /> &nbsp; 
<asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="formbutton" />
</div> 
</asp:Panel> 
<ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
TargetControlID="Hidden1" BehaviorID="MPE1" RepositionMode="None" X="250" Y="250"
PopupControlID="PanelGrade" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelGrade" /> 
</form>
</body>
</html>
