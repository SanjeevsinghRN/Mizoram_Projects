<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BulkImportPackagehComm.aspx.cs" Inherits="LabSync_BulkImportPackagehComm" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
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

function CorporateAutoSelected(source, eventArgs ) 
{
var txtid=source.get_element().id;
var corporate=eventArgs.get_value();
var corpArray=corporate.split('|');
if(corpArray.length>1)
{ 
document.getElementById(txtid).value=corpArray[0];
document.getElementById('<%=HidCorpId.ClientID %>').value=corpArray[1];
}
else
{ 
document.getElementById(txtid).value='';
document.getElementById('<%=HidCorpId.ClientID %>').value='';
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

function PayerAutoSelected1(source, eventArgs) 
{
var txtid=source.get_element().id;
var payer=eventArgs.get_value();
var payerArray=payer.split('|');
if(payerArray.length>1)
{ 
document.getElementById(txtid).value=payerArray[0];
document.getElementById('<%=HidPayerId1.ClientID %>').value=payerArray[1];
}
else
{ 
document.getElementById(txtid).value='';
document.getElementById('<%=HidPayerId1.ClientID %>').value='';
}
}

function ValidateFields()
{
var corpid=document.getElementById('<%=HidCorpId.ClientID %>').value;
var payerid=document.getElementById('<%=HidPayerId.ClientID %>').value;
var txtPayer=document.getElementById('<%=TxtPayer.ClientID %>');
var txtCorp=document.getElementById('<%=TxtCorporate.ClientID %>');
var payerid1=document.getElementById('<%=HidPayerId1.ClientID %>').value;
var txtPayer1=document.getElementById('<%=TxtPayer1.ClientID %>');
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

else if(txtCorp.value.length<3 && txtPayer1.value.length<3)
{
alert('Please Enter Payer Or Corporate !!');
txtPayer1.focus();
return false;
}
else if(corpid.length<1 && payerid1.length<1)
{
alert('Please Enter Valid Payer Or Corporate !!');
txtPayer1.focus();
return false;
}
else if(payerid1==payerid)
{
alert('Source Payer and Destination Payer Should not be Same !!');
txtCorp.focus();
return false;
}
else if(corpid==payerid)
{
alert('Source Payer and Destination Corporate Should not be Same !!');
txtCorp.focus();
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
document.getElementById('<%=TxtCorporate.ClientID %>').value='';
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent" colspan="3">
 Bulk Import of Package Rates from Source Payer/TPA to Destination Corporate
 </td>
 </tr>
 <tr class="headerContent2">
 <td>Source Payer<sup>*</sup>
 </td>
 <td>Destination Payer<sup>*</sup> And/OR
 </td>
 <td>Destination Corporate<sup>*</sup></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtPayer"  runat="server" maxlength="50" style="width: 98%;" />
 <input type="hidden" id="HidPayerId" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACETPA" BehaviorID="BIdTPA" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="TxtPayer" OnClientItemSelected="PayerAutoSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETPA" runat="server" TargetControlID="TxtPayer" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" />
 </td>
 <td>
 <asp:TextBox ID="TxtPayer1"  runat="server" maxlength="50" style="width: 98%;" />
 <input type="hidden" id="HidPayerId1" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACETPA1" BehaviorID="BIdTPA1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="TxtPayer1" OnClientItemSelected="PayerAutoSelected1"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETPA1" runat="server" TargetControlID="TxtPayer1" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" />
 </td>
 <td>
 <asp:TextBox ID="TxtCorporate"  runat="server" maxlength="50" style="width: 98%;" />
 <input type="hidden" id="HidCorpId" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="BIdCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="../hComm/CorporateAffAuto.asmx" TargetControlID="TxtCorporate" OnClientItemSelected="CorporateAutoSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWECorporate" runat="server"  TargetControlID="txtcorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 
 <tr>
 <td style="height:300px; vertical-align:top" colspan="3">
 <asp:Button ID="BtnImport" runat="server" Width="100px" Text="Bulk Import" OnClick="BtnImport_OnClick" CssClass="formbutton" OnClientClick="return ValidateFields();" />
 <br />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnImport" /> 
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
