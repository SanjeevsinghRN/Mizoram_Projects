<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeFile="NewPackage.aspx.cs" Inherits="hComm_NewPackage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>New Billing Package Management</title>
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
if(document.getElementById('<%=DdlMedDept.ClientID%>').value=="0")
{
alert('Please Select Speciality !!');
document.getElementById('<%=DdlMedDept.ClientID%>').focus();
return false;
}

if(document.getElementById('<%=TxtTotalCharge.ClientID%>').value.length<1)
{
alert('Please Enter Total Package Charges !!');
document.getElementById('<%=TxtTotalCharge.ClientID%>').focus();
return false;
}
}        

function ItemValidate() 
{
if(document.getElementById('<%=TxtItem.ClientID%>').value.length<3)
{
alert('Please Enter Package Item !!');
document.getElementById('<%=TxtItem.ClientID%>').focus();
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
 document.getElementById("<%=LblBillPkg.ClientID%>").innerHTML=document.getElementById("<%=TxtPackName.ClientID%>").value;
 var activate=document.getElementById("<%=BtnActive.ClientID%>").value;
 document.getElementById("<%=lblEnable.ClientID%>").innerHTML=activate;
 document.getElementById("<%=lblEnable1.ClientID%>").innerHTML=activate;  
 $find('MPE2').show();  
 return false;
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<input id="HidPackId" runat="server" type="hidden" />
<table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr><td> 
<div style="width:100%;" class="headerContent">Package Information</div>
<asp:Label ID="LblPackName" runat="server" Width="21%" CssClass="contentbold">Package Name<sup>*</sup></asp:Label>: 
<asp:TextBox ID="TxtPackName" runat="server" Width="77%" MaxLength="500"></asp:TextBox>
<asp:Label ID="LblPkgId" runat="server" Visible="false" ></asp:Label><br />
<asp:Label ID="LblMedDept" runat="server" Width="21%" CssClass="contentbold">Speciality<sup>*</sup></asp:Label>: 
<asp:DropDownList ID="DdlMedDept" runat="server" CssClass="content"></asp:DropDownList>
<br /> 
<asp:Label ID="Label1" runat="server" Width="21%" CssClass="contentbold">Ward/Room Type</asp:Label>: 
<asp:DropDownList ID="DdlWardType" runat="server" CssClass="content"></asp:DropDownList>
<br />
<asp:Label ID="Label3" runat="server" Width="21%" CssClass="contentbold">Total Package Charges<sup>*</sup></asp:Label>: 
<asp:TextBox ID="TxtTotalCharge" runat="server" MaxLength="12"></asp:TextBox><br />
<asp:Label ID="Label2" runat="server" Width="21%" CssClass="contentbold">Package Description</asp:Label>: 
<asp:TextBox ID="TxtPackDesc" runat="server" Width="77%" MaxLength="500"></asp:TextBox><br />  

<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate> 
 <asp:Button ID="BtnNewPackage" runat="server" Text="Create New Package" CssClass="formbuttonb" OnClientClick="return PackageValidate();" OnClick="BtnNewPackage_OnClick" /> &nbsp; 
 <asp:Button ID="BtnActive" runat="server" Text="De-Activate" OnClientClick="return ConfirmPackageEnable();" Width="120px" CssClass="formbuttonb" Visible="false" /> 
 <br />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="BtnNewPackage" /> 
<asp:asyncPostBackTrigger ControlID="BtnEnable" /> 
</Triggers>
</asp:UpdatePanel>
 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 
<table style="width:100%" class="content" id="Tab_Items" runat="server" visible="false">
 <tr class="headerContent" runat="server" id="TRsheet1">
 <td style="width:25%">Package Item<sup>*</sup></td>
 <td style="width:30%">Description<sup>*</sup></td>
 <td style="width:15%">Item Charges<sup>*</sup></td>
 <td style="width:30%">Remarks</td>
 </tr> 
 <tr runat="server" id="TRsheet2"> 
 <td style="height: 40px"><asp:TextBox ID="TxtItem" runat="server" MaxLength="500" Width="98%"></asp:TextBox></td>
 <td style="height: 40px"><asp:TextBox ID="TxtDesc" runat="server" MaxLength="500" Width="98%" TextMode="MultiLine"></asp:TextBox></td>
 <td style="height: 40px"><asp:TextBox ID="TxtCharge" runat="server" MaxLength="10" Width="98%" ></asp:TextBox></td> 
 <td style="height: 40px"><asp:TextBox ID="TxtRemark" runat="server" MaxLength="500" Width="98%" TextMode="MultiLine"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="5"> 
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Add New Item" OnClick="BtnSaveUpdate_OnClick" CssClass="formbuttonb" OnClientClick="return ItemValidate();" Width="120px" /> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" OnClick="BtnClear_OnClick" CssClass="formbuttonb" Width="120px" />  
 <br />
 </td>
 </tr>
</table>
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> <br />
 <asp:GridView CssClass="content" ID="GVPkgItem" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" DataKeyNames="ITEMID,ITEMNAME,DESCRIPTION,REMARKS" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" OnSelectedIndexChanged="GVPkgItem_OnSelectedIndexChanged" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="ITEMNAME1" HeaderText="Package Item" /> 
 <asp:BoundField DataField="DESCRIPTION1" HeaderText="Description" />
 <asp:BoundField DataField="ITEMCHARGE" HeaderText="Item Charges" />
 <asp:BoundField DataField="REMARKS1" HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnNewPackage" /> 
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
 
 <asp:Panel ID="PanelEnable" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents"> 
 <asp:Panel ID="PanelEnable1" runat="server" CssClass="headerContent">
 Are You Sure to <label id="lblEnable" runat="server" ></label> &nbsp;the Bill Package <label id="LblBillPkg" runat="server" ></label> ? 
 </asp:Panel> 
 Please Enter Bill Package <label id="lblEnable1" runat="server"></label> &nbsp;Remarks: <br /><asp:TextBox ID="TxtEnableRem" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnEnable" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClick="BtnEnable_OnClick" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancel" runat="server" Width="80" Text="Clear" CssClass="formbutton"/> 
 <input type="hidden" id="HidEnable" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" TargetControlID="HidEnable" 
 BehaviorID="MPE2" PopupControlID="PanelEnable" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelEnable1" /> 
</td></tr>
</table>
</form>
</body>
</html>
