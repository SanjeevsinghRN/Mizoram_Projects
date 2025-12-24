<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampPackageNew.aspx.cs" Inherits="CGHS_HealthCampPackageNew" EnableSessionState="ReadOnly" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>New HealthCamp Package Management</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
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
function PackageValidate() 
{
if(document.getElementById('<%=TxtPackName.ClientID%>').value.length<3)
{
alert('Please Enter Package Name !!');
document.getElementById('<%=TxtPackName.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtTotalCharge.ClientID%>').value.length<1)
{
alert('Please Enter Total Package Charges !!');
document.getElementById('<%=TxtTotalCharge.ClientID%>').focus();
return false;
}

if (document.getElementById('<%=DdlMedDept.ClientID%>').value=="")
{
alert("Please Select Speciality");
return false;
}
}  
function ItemValidate() 
{
if(document.getElementById('<%=TxtPackageItem.ClientID%>').value.length<3)
{
alert('Please Enter Package Item !!');
document.getElementById('<%=TxtPackageItem.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtDesc.ClientID%>').value.length<3)
{
alert('Please Enter Description !!');
document.getElementById('<%=TxtDesc.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtCharge.ClientID%>').value.length<1)
{
alert('Please Enter Item Charge !!');
document.getElementById('<%=TxtCharge.ClientID%>').focus();
return false;
}
}

function ConfirmPackageEnable()
{
$find('MPE2').show(); 
return false;
}
function PackageItemSelected( source, eventArgs ) 
{
document.getElementById('<%=HidPackageItemID.ClientID%>').value=eventArgs.get_value();
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<input id="HidPackId" runat="server" type="hidden" />
<table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr><td> 
<div style="width:100%;" class="headerContent">Package Information</div>
<asp:Label ID="LblPackName" runat="server" Width="21%" CssClass="contentbold">Package Name<sup>*</sup></asp:Label>: 
<asp:TextBox ID="TxtPackName" runat="server" Width="77%" MaxLength="500"></asp:TextBox>
<asp:Label ID="LblPkgId" runat="server" Visible="false" ></asp:Label><br />
<asp:Label ID="LabelCampType" runat="server" Width="21%" CssClass="contentbold">Camp Type</asp:Label>: 
<asp:DropDownList ID="DdlCampType" runat="server" CssClass="content"></asp:DropDownList>
<br/>
<asp:Label ID="LblMedDept" runat="server" Width="21%" CssClass="contentbold">Speciality<sup>*</sup></asp:Label>: 
<asp:ListBox ID="DdlMedDept" SelectionMode="Multiple" runat="server" CssClass="content"></asp:ListBox>
<br/> 
<asp:Label ID="Label3" runat="server" Width="21%" CssClass="contentbold">Total Package Charges<sup>*</sup></asp:Label>: 
<asp:TextBox ID="TxtTotalCharge" runat="server" MaxLength="12"></asp:TextBox><br />
<ajaxToolkit:FilteredTextBoxExtender ID="fteTotalCharge" runat="server" FilterType="Numbers,Custom"
TargetControlID="TxtTotalCharge" ValidChars="">
</ajaxToolkit:FilteredTextBoxExtender>
<asp:Label ID="Label2" runat="server" Width="21%" CssClass="contentbold">Package Description</asp:Label>: 
<asp:TextBox ID="TxtPackDesc" runat="server" Width="77%" MaxLength="500"></asp:TextBox><br /> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Button ID="BtnNewPackage" runat="server" Text="Create New Package" CssClass="formbuttonb"  OnClientClick="return PackageValidate();" OnClick="BtnNewPackage_OnClick" />  
<asp:Button ID="BtnActive" runat="server"  Text="De-Activate" OnClientClick="return ConfirmPackageEnable();" Width="120px" CssClass="formbuttonb" Visible="false"/>
<br/>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="BtnEnable" /> 
<asp:asyncPostBackTrigger ControlID="BtnNewPackage" /> 
</Triggers>
</asp:UpdatePanel>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional"><ContentTemplate>
<table style="WIDTH: 100%" id="Tab_Items" class="content" runat="server" visible="false"><TBODY><TR id="TRsheet1" class="headerContent" runat="server"><TD style="WIDTH: 25%">Package Item<SUP>*</SUP></TD><TD style="WIDTH: 30%">Description<SUP>*</SUP></TD><TD style="WIDTH: 15%">Item Charges<SUP>*</SUP></TD><TD style="WIDTH: 30%">Remarks</TD></TR><TR id="TRsheet2" runat="server"><TD><asp:TextBox id="TxtPackageItem" runat="server" Width="98%" MaxLength="500" OnTextChanged="TxtPackageItem_TextChanged" AutoPostBack="True"></asp:TextBox> <INPUT id="HidPackageItemID" type=hidden runat="server" /> <ajaxToolkit:TextBoxWatermarkExtender id="TextBoxWatermarkExtender191" watermarkText="Enter at least 3 Character of Package Item" runat="server" TargetControlID="TxtPackageItem" WatermarkCssClass="watermarked"></ajaxToolkit:TextBoxWatermarkExtender>
 <ajaxToolkit:AutoCompleteExtender id="AutoCompleteExtender1" runat="server" TargetControlID="TxtPackageItem" EnableCaching="false" OnClientItemSelected="PackageItemSelected" ServicePath="PackageItemAuto.asmx" ServiceMethod="GetPackageItem" MinimumPrefixLength="3" BehaviorID="PackageBehavior2">
</ajaxToolkit:AutoCompleteExtender></TD><TD><asp:TextBox id="TxtDesc" runat="server" Width="98%" MaxLength="500" ReadOnly="true" TextMode="MultiLine"></asp:TextBox></TD><TD><asp:TextBox id="TxtCharge" runat="server" Width="98%" MaxLength="10" ReadOnly="True"></asp:TextBox></TD>
<TD><asp:TextBox id="TxtRemark" runat="server" Width="98%" MaxLength="500" ReadOnly="true" TextMode="MultiLine"></asp:TextBox></TD></TR><TR><TD colSpan=5><asp:Button id="BtnSaveUpdate" onclick="BtnSaveUpdate_OnClick" runat="server" CssClass="formbuttonb" Width="120px" OnClientClick="return ItemValidate();" Text="Add New Item"></asp:Button> <asp:Button id="BtnClear" onclick="BtnClear_OnClick" runat="server" CssClass="formbuttonb" Width="120px" Text="Clear"></asp:Button> <BR /></TD></TR></TBODY></TABLE>
<asp:Label id="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> 
<br/><asp:GridView id="GVPkgItem" runat="server" CssClass="content" Width="100%" OnRowCommand="GVPkgItem_RowCommand" OnPageIndexChanging="GVPkgItem_PageIndexChanging" AllowPaging="false" CaptionAlign="Left"  AlternatingRowStyle-BackColor="GhostWhite" HorizontalAlign="Left" 
DataKeyNames="PACKAGE_ID,PACKAGE_ITEM_ID" AllowSorting="False" AutoGenerateColumns="False" OnRowDataBound="GVPkgItem_RowDataBound" OnRowDeleting="GVPkgItem_RowDeleting">
<Columns> 
<asp:BoundField DataField="PACKAGE_ITEM_ID" HeaderText="Package Item ID"/>
<asp:BoundField DataField="PACKAGE_ITEM" HeaderText="Package Item"/> 
<asp:BoundField DataField="DESCRIPTION" HeaderText="Description"/>
<asp:BoundField DataField="ITEMCHARGE" HeaderText="Item Charges"/>
<asp:BoundField DataField="REMARKS" HeaderText="Remarks"/>
 <asp:TemplateField HeaderText="Delete" > 
 <ItemTemplate>
 <asp:LinkButton ID="LinkButton1" CommandName="Delete" runat="server"> Delete</asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
<asp:BoundField DataField="PACKAGE_ID" HeaderText="PackageID"/>  
</Columns>     
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView> 
<asp:Panel style="DISPLAY: none" id="PanelEnable" runat="server" CssClass="modalPopup">
<div class="contents"> 
<asp:Panel ID="PanelEnable1" runat="server" CssClass="headerContent">
Are You Sure to <label id="lblEnable" runat="server" ></label> the Bill Package <label id="LblBillPkg" runat="server" ></label> ? 
</asp:Panel> 
Please Enter Bill Package <label id="lblEnable1" runat="server"></label> Remarks: <br/><asp:TextBox ID="TxtEnableRem" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
</div>
<br/> 
<div style="text-align: center;"> 
<asp:Button ID="BtnEnable" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnEnable_OnClick" />
<asp:Button ID="BtnCancel" runat="server" Width="80" Text="Clear" CssClass="formbutton"/> 
<input type="hidden" id="HidEnable" runat="server"/>
</div> 
</asp:Panel> 
<ajaxToolkit:ModalPopupExtender id="ModalPopupExtender2" runat="server" TargetControlID="HidEnable" BehaviorID="MPE2" PopupDragHandleControlID="PanelEnable1" CancelControlID="BtnCancel" PopupControlID="PanelEnable" BackgroundCssClass="modalBackground"></ajaxToolkit:ModalPopupExtender> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnNewPackage"/>
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
<Animations>
<OnUpdating>
<Parallel duration="0">
<ScriptAction Script="onUpdating();"/> 
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<ScriptAction Script="onUpdated();"/> 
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
</td></tr>
</table>
</form>
</body>
</html>
