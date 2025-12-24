<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProviderPackageICD10Mapping.aspx.cs" Inherits="LabSync_ICDCodesPCSAff" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Package, ICD10 Code & PCS Affiliation Management </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridAff.ClientID %>'); 
 pnlPopup.style.display = '';
 var x=80;
 var y=60; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 pnlPopup.style.display = 'none';
 } 
 
function ValidateFields() 
{
if(document.getElementById('<%=HidPkg.ClientID%>').value.length < 1)
{
alert("Please Enter a Package Name !!");
document.getElementById("<%=TxtPkg.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=TxtHidRebind.ClientID%>').value.length < 1)
{
alert("Please Enter a Valid ICD 10 Diagnosis Code !!");
document.getElementById("<%=TxtICD1.ClientID%>").focus();
return false;
}
if(document.getElementById('<%=CPTHidden.ClientID%>').value.length < 1)
{
alert("Please Enter a Valid ICD 10 PCS Code !!");
document.getElementById("<%=TxtCPT1.ClientID%>").focus();
return false;
}
}
 </script>
<script type="text/javascript" language="javascript">

function SetContextKey(flag)
{ 
var a=document.getElementById('<%=hospcodetxt.ClientID %>').value;
if($find('AutoCompleteBehavior'))
{
$find('AutoCompleteBehavior').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtPkg.ClientID %>').value="";
}
}
var isvalid=false;
function ValidatePackageAval()
{
if(document.getElementById('<%=TxtPkg.ClientID %>').value.length<1)
{
isvalid=false;
}
}
function PackageSelected(source, eventArgs ) 
{
var rates=eventArgs.get_value();
var payerArray=rates.split('|');
document.getElementById('<%=HidPkg.ClientID %>').value=payerArray[1];
if(rates.length>3)
{
isvalid=true;
}
else
{
document.getElementById('<%=TxtPkg.ClientID %>').value="";
}
}

function ValidatePackagename()
{
if(document.getElementById('<%=TxtPkg.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Package Name !!');
document.getElementById('<%=TxtPkg.ClientID %>').value="";
document.getElementById('<%=HidPkg.ClientID %>').value="";
return false;
}
}
}
</script>
<script type="text/javascript" language="javascript">
var isvalidentry=false;
function ValidatePackageAval1()
{
if(document.getElementById('<%=TxtICD1.ClientID %>').value.length<1)
{
isvalidentry=false;
}
}
function PackageSelected1(source, eventArgs ) 
{
var rates1=eventArgs.get_value();
document.getElementById('<%=TxtHidRebind.ClientID %>').value=rates1;
if(rates1.length>3)
{
isvalidentry=true;
}
else
{
document.getElementById('<%=TxtICD1.ClientID %>').value="";
}
}
function ValidatePackagename1()
{
if(document.getElementById('<%=TxtICD1.ClientID %>').value.length>1)
{
if(!isvalidentry)
{
alert('Please Enter valid ICD 10 Diagnosis Code !!');
document.getElementById('<%=TxtICD1.ClientID %>').value="";
document.getElementById('<%=TxtHidRebind.ClientID %>').value="";
return false;
}
}
}
function ClearTxtFields()
{
document.getElementById('<%=TxtICD1.ClientID %>').value="";
document.getElementById('<%=TxtHidRebind.ClientID %>').value="";
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
document.getElementById('<%=CPTHidden.ClientID %>').value="";
}
</script>
<script type="text/javascript" language="javascript">
var isvalidentry1=false;
function ValidatePackageAval2()
{
if(document.getElementById('<%=TxtCPT1.ClientID %>').value.length<1)
{
isvalidentry1=false;
}
}
function PackageSelected2(source, eventArgs ) 
{
var rates1=eventArgs.get_value();
document.getElementById('<%=CPTHidden.ClientID %>').value=rates1;
if(rates1.length>3)
{
isvalidentry1=true;
}
else
{
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
}
}

function ValidatePackagename2()
{
if(document.getElementById('<%=TxtCPT1.ClientID %>').value.length>1)
{
if(!isvalidentry1)
{
alert('Please Enter valid ICD 10 PCS Code !!');
document.getElementById('<%=TxtCPT1.ClientID %>').value="";
document.getElementById('<%=CPTHidden.ClientID %>').value="";
return false;
}
}
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="SetContextKey('onload');if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
  <input type="hidden" id="hospcodetxt" runat="server" />
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td style="height:400px" valign="top"> 
 <div style="width:100%;" class="headerContent">Package, ICD 10 Codes and PCS Affiliation Management </div>
 
<span class="contentbold" style="width:200px; display:inline-block">Billing Package Name<sup>*</sup>  </span> :
<asp:TextBox ID="TxtPkg" runat="server" Width="70%" MaxLength="300" OnTextChanged="TxtPkg_TextChanged" AutoPostBack="true" ></asp:TextBox> 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtPkg" WatermarkText="Enter Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior" runat="server" MinimumPrefixLength="3" ServiceMethod="GetProviderPackage" ServicePath="~/CGHS/ProviderPackageAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPkg" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="HidPkg" />
 
 <br />
  <br />
 <span class="contentbold" style="width:200px; display:inline-block">ICD 10 Diagnosis Code<sup>*</sup>  </span> :
<asp:TextBox ID="TxtICD1" runat="server"  Width="70%"  MaxLength="300"   ></asp:TextBox> 
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="TxtICD1" WatermarkText="Enter ICD 10 Diagnosis Code"  WatermarkCssClass="watermarked" /> 
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="PackageSelected1" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtHidRebind" /> 
  <br />
    <br />
  <span class="contentbold" style="width:200px; display:inline-block">ICD 10 PCS Code<sup>*</sup>  </span> :
<asp:TextBox ID="TxtCPT1" runat="server" Width="70%" MaxLength="300" ></asp:TextBox> 
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="TxtCPT1" WatermarkText="Enter ICD PCS" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected ="PackageSelected2"  > </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="CPTHidden" />
 <br />
 <asp:Button ID="Updatebtn" runat="server" Text="Affiliate Package and ICD Codes"  Width="200px" CssClass="formbutton" OnClientClick="return  ValidateFields();" OnClick="Updatebtn_Click" />
 <br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" AllowPaging="true" PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="PKGCODE,ICDCODE,PCSCODE"  OnRowDeleting="GridAff_OnRowDeleting" OnRowDataBound="GridAff_OnRowDataBound" OnPageIndexChanging="GridAff_PageIndexChanging"   >
 <Columns>
 <asp:BoundField DataField="PACKAGENAME" HeaderText="Package">
 </asp:BoundField>
 <asp:BoundField DataField="ICDCODE" HeaderText="ICD 10 Code">
 </asp:BoundField>
 <asp:BoundField DataField="PCSCODE" HeaderText="ICD PCS Code">
 </asp:BoundField>
 <asp:BoundField DataField="DESCRIPTION" HeaderText="ICD PCS Description"> 
 </asp:BoundField>
 <asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="TxtPkg" />  
 <asp:AsyncPostBackTrigger ControlID="Updatebtn" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
 </td>
 </tr>
<tr>
 <td> 

 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <div class="header">Searching...</div>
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
