<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PackagePayerProviderMapper.aspx.cs" Inherits="CGHS_PackagePayerProviderMapper" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>remedinet.com: Claims Validation Rules </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating()
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=130; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() 
{ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
}

function ProviderPkgAutoSelected(source, eventArgs ) 
{
var txtid=source.get_element().id;
var corporate=eventArgs.get_value();
if(corporate.length>1)
{ 
document.getElementById('<%=HidPkg.ClientID %>').value=corporate;
}
else
{ 
document.getElementById('<%=HidPkg.ClientID %>').value='';
}
}

function PayerAutoSelected(source, eventArgs) 
{
var txtid=source.get_element().id;
var payer=eventArgs.get_value();
var payerArray=payer.split('|');
if(payerArray.length>1)
{ 
document.getElementById(txtid).value=payerArray[0];
document.getElementById('<%=HidPayerId.ClientID %>').value=payerArray[1];
}
else
{ 
document.getElementById(txtid).value='';
document.getElementById('<%=HidPayerId.ClientID %>').value='';
}
}

function PkghospAutoSelected(source, eventArgs) 
{
var txtid=source.get_element().id;
var payer=eventArgs.get_value();
var payerArray=payer.split('|');
if(payerArray.length>1)
{ 
document.getElementById(txtid).value=payerArray[0];
document.getElementById('<%=HidPkghosp.ClientID %>').value=payerArray[1];
}
else
{ 
document.getElementById(txtid).value='';
document.getElementById('<%=HidPkghosp.ClientID %>').value='';
}
}

function ValidateFields()
{
var payerid=document.getElementById('<%=HidPayerId.ClientID %>').value;
var payerpkg=document.getElementById('<%=HidPkg.ClientID %>').value;
var providerpkg=document.getElementById('<%=HidPkghosp.ClientID %>').value;
var txtPayer=document.getElementById('<%=TxtPayer.ClientID %>');
var TxtPkg=document.getElementById('<%=TxtPkg.ClientID %>');
var TxtPkghosp=document.getElementById('<%=TxtPkghosp.ClientID %>');

if(txtPayer.value.length<3 || txtPayer.value=="Enter Payer/TPA")
{
alert('Please Enter Payer/TPA !!');
txtPayer.focus();
return false;
}
else if(payerid.length<1)
{
alert('Please Enter Valid Payer/TPA !!');
txtPayer.focus();
return false;
}

else if(TxtPkg.value.length<3 || TxtPkg.value=="Enter Payer Package")
{
alert('Please Enter Payer Package !!');
TxtPkg.focus();
return false;
}
else if(payerpkg.length<1)
{
alert('Please Enter Valid Payer Package !!');
TxtPkg.focus();
return false;
}

else if(TxtPkghosp.value.length<3 || TxtPkghosp.value=="Enter Provider Package")
{
alert('Please Enter Provider Package !!');
TxtPkghosp.focus();
return false;
}
else if(providerpkg.length<1)
{
alert('Please Enter Valid Provider Package !!');
TxtPkghosp.focus();
return false;
}


}

function PayerTextChange(btn)
{
if(btn=='payer')
{
document.getElementById('<%=TxtPayer.ClientID %>').value='';
}
else
{
document.getElementById('<%=TxtPkghosp.ClientID %>').value='';
}
}

function SetMasterContextKey()
 { 
  
     if($find('BIdPkg'))
     {
        $find('BIdPkg').set_contextKey(document.getElementById("HidPayerId").value); 
     }

 }
 
  
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents">
 <tr>
 <td  class="headerContent" colspan="3">
Payer-Provider Package Mapping
 </td>
 </tr>
 <tr class="headerContent2">
 <td style="width:25%">Payer<sup>*</sup>
 </td>
 <td style="width:35%">Payer Package<sup>*</sup>
 </td>
 <td style="width:35%">Provider Package<sup>*</sup></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtPayer"  runat="server"  style="width: 98%;" OnTextChanged="TxtPayer_TextChanged" AutoPostBack="true" />
 <input type="hidden" id="HidPayerId" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACETPA" BehaviorID="BIdTPA" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="TxtPayer" OnClientItemSelected="PayerAutoSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETPA" runat="server" TargetControlID="TxtPayer" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" />
 </td>
 <td>
 <asp:TextBox ID="TxtPkg" runat="server" style="width: 98%;"   ></asp:TextBox> 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWPkg" runat="server" TargetControlID="TxtPkg" WatermarkText="Enter Payer Package" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="ACEPkg" BehaviorID="BIdPkg" runat="server" MinimumPrefixLength="3" ServiceMethod="GetpackageAuto" ServicePath="../LabSync/Package.asmx" OnClientItemSelected ="ProviderPkgAutoSelected" TargetControlID="TxtPkg" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="HidPkg" />
 </td>
 <td>
 <asp:TextBox ID="TxtPkghosp"  runat="server"  style="width: 98%;" />
 <input type="hidden" id="HidPkghosp" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACEPkghosp" BehaviorID="BIdCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetProviderPackage" ServicePath="../CGHS/ProviderPackageAuto.asmx" TargetControlID="TxtPkghosp" OnClientItemSelected="PkghospAutoSelected" ></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEPkghosp" runat="server"  TargetControlID="TxtPkghosp" WatermarkText="Enter Provider Package" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 
 <tr>
 <td style="height:300px; vertical-align:top" colspan="3">
 <asp:Button ID="BtnImport" runat="server" Width="100px" Text="Update"  CssClass="formbutton" OnClientClick="return ValidateFields();" OnClick="BtnImport_Click2" />
 <br />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" AllowPaging="true" PageSize="10" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="PAYERCODE,PAYERPKGCODE,PROVIDERPKGCODE"  OnRowDeleting="GridAff_OnRowDeleting" OnRowDataBound="GridAff_OnRowDataBound" OnPageIndexChanging="GridAff_PageIndexChanging"   >
 <Columns>
 <asp:BoundField DataField="TPANAME" HeaderText="Payer">
 </asp:BoundField>
 <asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Payer Package">
 </asp:BoundField>
 <asp:BoundField DataField="PACKAGENAME" HeaderText="Provider Package">
 </asp:BoundField>
 <asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="TxtPkg" />  
 <asp:AsyncPostBackTrigger ControlID="GridAff" /> 
  <asp:PostBackTrigger ControlID="BtnImport" /> 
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </form>
</body>
</html>
