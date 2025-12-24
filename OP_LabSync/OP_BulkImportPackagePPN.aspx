<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_BulkImportPackagePPN.aspx.cs" Inherits="OP_LabSync_OP_BulkImportPackagePPN" %>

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
function SetMasterContextKey()
 { 
 a=document.getElementById('<%=PayerEntityCode.ClientID %>').value; 
 if($find('AutoDiagnostic'))
 {
 $find('AutoDiagnostic').set_contextKey(a); 
 }
 if($find('AutoDiagnostic1'))
 {
 $find('AutoDiagnostic1').set_contextKey(a); 
 }
 }

function HospSelected1(source, eventArgs ) 
{
document.getElementById('<%=TxtHospCode1.ClientID%>').value=eventArgs.get_value();
}
function HospSelected2(source, eventArgs ) 
{
document.getElementById('<%=TxtHospCode2.ClientID%>').value=eventArgs.get_value();
}

function ClearHospCode1(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
if(keyCode != 13)
{
document.getElementById('<%=TxtHospCode1.ClientID%>').value="";
}
}
function ClearHospCode2(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
if(keyCode != 13)
{
document.getElementById('<%=TxtHospCode2.ClientID%>').value="";
}
}

function ValidateHospcode()
{
var Hospital1=document.getElementById('<%=TxtHospital1.ClientID%>');
var Hospital2=document.getElementById('<%=TxtHospital2.ClientID%>');
var HospCode1=document.getElementById('<%=TxtHospCode1.ClientID%>');
var HospCode2=document.getElementById('<%=TxtHospCode2.ClientID%>');

if(Hospital1.value=='Enter Source Hospital'||Hospital1.value.length<3||HospCode1.value.length<3)
{   
HospCode1.value="";
alert('Please Enter Valid Source Hospital');
Hospital1.focus();
return false;
}
if(Hospital2.value=='Enter Destination Hospital'||Hospital2.value.length<3||HospCode2.value.length<3)
{           
HospCode2.value="";
alert('Please Enter Valid Destination Hospital');
Hospital2.focus();
return false;
}
if(HospCode1.value==HospCode2.value)
{
alert('Source Hospital and Destination Hospital Should Be Different');
Hospital2.focus();
return false;
}

document.getElementById('<%=BtnImport.ClientID%>').style.display='none';
setTimeout('MakeBtnVisible()',5000);
}

function MakeBtnVisible()
{
document.getElementById('<%=BtnImport.ClientID%>').style.display='';
}

        function FinalValidation() {
            if (document.getElementById('<%=TxtHospCode1.ClientID %>').value.length < 3) {
                 alert("Please Enter Source Hospital");
                 document.getElementById('<%=TxtHospCode1.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=TxtHospCode2.ClientID %>').value.length < 3) {
                 alert("Please Enter Destination Hospital");
                 document.getElementById('<%=TxtHospCode2.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=TxtHospCode1.ClientID %>').value == document.getElementById('<%=TxtHospCode2.ClientID %>').value) {
                 alert("Source Hospital and Destination Hospital Should Be Different");
                 return false;
             }

             return true;
         }
</script>
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <input type="hidden" id="PayerEntityCode" runat="server" />
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent"  colspan="2">
 Bulk Import of Package Rates from Source Hospital to Destination Hospital
 </td>
 </tr>
 <tr class="headerContent2">
 <td>Source Hospital<sup>*</sup>
 </td>
 <td>Destination Hospital<sup>*</sup></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtHospital1" runat="server" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtHospital1" WatermarkText="Enter Source Hospital" WatermarkCssClass="watermarked" />
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoDiagnostic" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListDiagnosticCenter" ServicePath="../OP_PPN/DiagnosticCenterAutoComplete.asmx" OnClientItemSelected="HospSelected1" TargetControlID="TxtHospital1"> </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="TxtHospCode1" />
 </td>
 <td>
 <asp:TextBox ID="TxtHospital2" runat="server" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtHospital2" WatermarkText="Enter Destination Hospital" WatermarkCssClass="watermarked" />
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="AutoDiagnostic1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListDiagnosticCenter" ServicePath="../OP_PPN/DiagnosticCenterAutoComplete.asmx" OnClientItemSelected="HospSelected2" TargetControlID="TxtHospital2"> </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="TxtHospCode2" /></td>
 </tr>
 <tr>
 <td style="height:300px; vertical-align:top" colspan="2">
 <asp:Button ID="BtnImport" runat="server" Width="100px" Text="Bulk Import" CssClass="formbutton" OnClick="BtnImport_OnClick" OnClientClick="return FinalValidation();"/>
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnImport" />
 <asp:AsyncPostBackTrigger ControlID="BtnOK" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelConfirm" runat="server" Width="500px" Style="display: none" CssClass="modalPopup">
 <asp:Panel ID="PanelYes" runat="server" CssClass="headerContent">
 Package Rate Already Exists for the Hospital: <asp:Label ID="LblHosp" runat="server" /> <br /> Are You Sure to Import the Package Rate ?
 </asp:Panel>
 <div style="text-align: center;"><br />
 <asp:Button ID="BtnOK" runat="server" Text="Bulk Import" Width="100" CssClass="formbutton" OnClick="BtnOK_OnClick" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancel" runat="server" Width="100" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="HidImport" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" TargetControlID="HidImport" 
 BehaviorID="MPE2" PopupControlID="PanelConfirm" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelYes" />
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnImport" /> 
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
 </form>
</body>
</html>
