<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OtherDeductionAffiliation.aspx.cs" Inherits="Payer_OtherDeductionAffiliation" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >

<head id="Head1" runat="server">
<title>Other Duduction</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
var gridView = $get('<%= this.GridAff.ClientID %>'); 

pnlPopup.style.display = '';	 
var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

var x=gridViewBounds.x;
var y=gridViewBounds.y+50; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {

var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

pnlPopup.style.display = 'none';
} 
function SelectAllCheckboxes(spanChk){

var oItem = spanChk.children;
var theBox= (spanChk.type=="checkbox") ? 
spanChk : spanChk.children.item[0];
xState=theBox.checked;
elm=theBox.form.elements;

for(i=0;i<elm.length;i++)
if(elm[i].type=="checkbox" && 
elm[i].id!=theBox.id)
{

if(elm[i].checked!=xState)
elm[i].click();

}
}

function ValidateFields()
{

if(document.getElementById('<%=DDLPayeeBankAccount.ClientID%>').value=="0")
{
alert("Please select payee bank account.");
document.getElementById("<%=DDLPayeeBankAccount.ClientID%>").focus();
return false;
}

if(document.getElementById('<%=DDLDeductionType.ClientID%>').value=="0")
{
alert("Please select deduction type.");
document.getElementById("<%=DDLDeductionType.ClientID%>").focus();
return false;
}
//if(document.getElementById('<%=txtIdPrefix.ClientID%>').value.length<1)
//{
//alert("Please enter deduction Id prefix.");
//document.getElementById("<%=txtIdPrefix.ClientID%>").focus();
//return false;
//}

}

</script>


<script type="text/javascript" language="javascript">
function verifyCheckboxList(source, arguments) {
var val = document.getElementById("<%# ckblZoneGroup.ClientID %>");
var col = val.getElementsByTagName("*");
if (col != null) {
for (i = 0; i < col.length; i++) {
if (col.item(i).tagName == "INPUT") {
if (col.item(i).checked) {
arguments.IsValid = true;
return;
}
}
}
}
arguments.IsValid = false;
}
</script>

</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" onmouseover="parent.resizeCaller();">
<tr>
<td colspan="4" class="headerContent">Deduction Type Account Management</td>
</tr>
<tr>
<td colspan="4" width="100%">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
<table width="100%">
<tr >
<td style="width: 25%" class="contentField">
Payee Bank Account<sup>*</sup>
</td >
<td style="width: 25%">

<asp:DropDownList ID="DDLPayeeBankAccount" runat="server" CssClass="content" Width="98%" 
AutoPostBack="True" OnSelectedIndexChanged="DDLPayeeBankAccount_SelectedIndexChanged"  >
</asp:DropDownList>
</td>
<td style="width: 25%" class="contentField">
Deduction Type <sup>*</sup>
</td>
<td style="width: 25%">

<asp:DropDownList ID="DDLDeductionType" runat="server" Width="98%" AutoPostBack="True"  CssClass="content"
OnSelectedIndexChanged="DDLDeductionType_SelectedIndexChanged" >
</asp:DropDownList> 

</td>
</tr>
<tr >

<td class="contentField">
Zone Group
</td >
<td> 
<asp:CheckBoxList ID="ckblZoneGroup" runat="server" CssClass="content" 
CellPadding="5" CellSpacing="5" RepeatColumns="2" RepeatDirection="Vertical" RepeatLayout="Flow"
TextAlign="Right"  > </asp:CheckBoxList>
</td>
<%--<td class="contentField" >Deduction Id Prefix<sup>*</sup></td>
--%><td><asp:TextBox ID="txtIdPrefix" Visible="false" runat="server" MaxLength="3"></asp:TextBox></td>
</tr>
</table>
</ContentTemplate>
<Triggers >
<asp:AsyncPostBackTrigger ControlID="Updatebtn" />
<asp:AsyncPostBackTrigger ControlID="DDLPayeeBankAccount" />
<asp:AsyncPostBackTrigger ControlID="DDLDeductionType" /> 
</Triggers>

</asp:UpdatePanel>
</td>
</tr>



<tr>
<td colspan ="4">
<asp:Button ID="Updatebtn" runat="server" Text="Save"  Width="120px" 
CssClass="formbutton" OnClientClick="return  ValidateFields();" OnClick="Updatebtn_Click"/>
</td>
</tr>
<tr>
<td colspan ="4">

<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
CaptionAlign="Left"   >
<Columns>

<asp:BoundField DataField="PAYEE" HeaderText="Payee Bank Account">
</asp:BoundField>
<asp:BoundField DataField="DeductionType" HeaderText="Deduction Type"> 
</asp:BoundField>
<asp:BoundField DataField="Zones" HeaderText="Zone Group">
</asp:BoundField>
<asp:BoundField DataField="UpdatedBy" HeaderText="Updated By"> 
</asp:BoundField>
<asp:BoundField DataField="UPDATEDTIME" HeaderText="Update Time"> 
</asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>

</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DDLPayeeBankAccount" />
<asp:AsyncPostBackTrigger ControlID="DDLDeductionType" />
<asp:AsyncPostBackTrigger ControlID="Updatebtn" />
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
<div class="header">Please wait...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
