<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Bank_AC_Data_Payer.aspx.cs" Inherits="Payer_Bank_AC_Data" EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
  <title>Claims Payment Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
 
function ValidateFields(val)
{  
      
var AccNos=new Array("<%=TxtAcNo.ClientID%>","<%=TxtAcNo2.ClientID%>","<%=TxtAcNo3.ClientID%>","<%=TxtAcNo4.ClientID%>","<%=TxtAcNo5.ClientID%>");
var BankPhones=new Array("<%=TxtBankPhone.ClientID%>","<%=TxtBankPhone2.ClientID%>","<%=TxtBankPhone3.ClientID%>","<%=TxtBankPhone4.ClientID%>","<%=TxtBankPhone5.ClientID%>");
var IFCCodes=new Array("<%=TxtIFSC.ClientID%>","<%=TxtIFSC2.ClientID%>","<%=TxtIFSC3.ClientID%>","<%=TxtIFSC4.ClientID%>","<%=TxtIFSC5.ClientID%>");
var FMMobs=new Array("<%=TxtFMMobile.ClientID%>","<%=TxtFMMobile2.ClientID%>","<%=TxtFMMobile3.ClientID%>","<%=TxtFMMobile4.ClientID%>","<%=TxtFMMobile5.ClientID%>");
var BankDdls=new Array("<%=DdlBank.ClientID%>","<%=DdlBank2.ClientID%>","<%=DdlBank3.ClientID%>","<%=DdlBank4.ClientID%>","<%=DdlBank5.ClientID%>");
var AccTypes=new Array("<%=DdlAcctype.ClientID%>","<%=DdlAcctype2.ClientID%>","<%=DdlAcctype3.ClientID%>","<%=DdlAcctype4.ClientID%>","<%=DdlAcctype5.ClientID%>");

var FMEmail=new Array("<%=TxtFMEmail.ClientID%>","<%=TxtFMEmail2.ClientID%>","<%=TxtFMEmail3.ClientID%>","<%=TxtFMEmail4.ClientID%>","<%=TxtFMEmail5.ClientID%>");
var Beneficiery=new Array("<%=TxtBeneficiary.ClientID%>","<%=TxtBeneficiary2.ClientID%>","<%=TxtBeneficiary3.ClientID%>","<%=TxtBeneficiary4.ClientID%>","<%=TxtBeneficiary5.ClientID%>");
var BankManager=new Array("<%=TxtBankManager.ClientID%>","<%=TxtBankManager2.ClientID%>","<%=TxtBankManager3.ClientID%>","<%=TxtBankManager4.ClientID%>","<%=TxtBankManager5.ClientID%>");
var BankEmail=new Array("<%=TxtBankEmail.ClientID%>","<%=TxtBankEmail2.ClientID%>","<%=TxtBankEmail3.ClientID%>","<%=TxtBankEmail4.ClientID%>","<%=TxtBankEmail5.ClientID%>");


 if(document.getElementById(BankDdls[val]).value=="0")
 {
 alert("Please Select Bank !!");
 document.getElementById(BankDdls[val]).focus();
 return false;
 }
 
 if(document.getElementById(IFCCodes[val]).value.length<3)
 {
 alert("Please Enter IFSC Code !!");
 document.getElementById(IFCCodes[val]).focus();
 return false;
 }

 if(document.getElementById(AccTypes[val]).value=="0")
 {
 alert("Please Select Account Type !!");
 document.getElementById(AccTypes[val]).focus();
 return false;
 } 
 if(document.getElementById(AccNos[val]).value.length<3)
 {
 alert("Please Enter Account No. !!");
 document.getElementById(AccNos[val]).focus();
 return false;
 }
 if(document.getElementById(Beneficiery[val]).value.length<3)
 {
 alert("Please Enter Beneficiary Name !!");
 document.getElementById(Beneficiery[val]).focus();
 return false;
 }
 if(document.getElementById(BankManager[val]).value.length<3)
 {
 alert("Please Enter Bank Manager !!");
 document.getElementById(BankManager[val]).focus();
 return false;
 }
 
 if(document.getElementById(BankPhones[val]).value.length<3)
 {
 alert("Please Enter Bank Manager Contact No !!");
 document.getElementById(BankPhones[val]).focus();
 return false;
 } 
 if(document.getElementById(BankEmail[val]).value.length<3)
 {
 alert("Please Enter Bank Manager Email !!");
 document.getElementById(BankEmail[val]).focus();
 return false;
 } 
 if(document.getElementById(FMMobs[val]).value.length<3)
 {
 alert("Please Enter Finance Manager Contact No. !!");
 document.getElementById(FMMobs[val]).focus();
 return false;
 }
 if(document.getElementById(FMEmail[val]).value.length<3)
 {
 alert("Please Enter Finance Manager Email Address !!");
 document.getElementById(FMEmail[val]).focus();
 return false;
 }
 if(!echeck(document.getElementById(BankEmail[val]).value))
 {
  document.getElementById(BankEmail[val]).focus();
 return false;
 }
 if(!echeck(document.getElementById(FMEmail[val]).value))
 {
 document.getElementById(FMEmail[val]).focus();
 return false;
 }
 
if(val==0)
{
var AddEmails=new Array("<%=TxtEmail1.ClientID%>","<%=TxtEmail2.ClientID%>","<%=TxtEmail3.ClientID%>","<%=TxtEmail4.ClientID%>");

for(i=0;i<AddEmails.length;i++)
{
 if(document.getElementById(AddEmails[i]).value.length>1)
 {
 if(!echeck(document.getElementById(AddEmails[i]).value))
 {
 document.getElementById(AddEmails[i]).focus();
 return false;
 }
 } 
} 
 }
} 
</script>

</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
    
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
    
 <div style="width:100%" class="headerContent"> Manage Payer Bank Account Details </div>
 <table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td style="height:200px"> 
<ul id="searchtab" class="shadetabs" style="text-align:center; font-size:10px; ">
<li><a href="#" rel="searchtab1">First Bank A/C</a></li>
<li><a href="#" rel="searchtab2">Second Bank A/C</a></li>
<li><a href="#" rel="searchtab3">Third Bank A/C</a></li>
<li><a href="#" rel="searchtab4">Fourth Bank A/C</a></li>
<li><a href="#" rel="searchtab5">Fifth Bank A/C</a></li>
</ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 2px" class="contents">

<div id="searchtab1" class="tabcontent" >
    <table style="width:100%" class="content">
  <tr  class="headerContent2">
  <td style="width:20%"> 
  Payer Bank Name<sup>*</sup>
  </td>
  <td style="width:20%">
  IFSC Code<sup>*</sup></td>
  <td style="width:20%"> Account Type<sup>*</sup>
  </td>  
  <td style="width:20%"> Account No.<sup>*</sup>
  </td>  
  <td style="width:20%"> Beneficiary Name<sup>*</sup></td>
  </tr>
  <tr>
  <td>
   <asp:DropDownList ID="DdlBank" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
     <td><asp:TextBox ID="TxtIFSC" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
     <td>
   <asp:DropDownList ID="DdlAcctype" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
  <td>
      <asp:TextBox ID="TxtAcNo" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>

  <td><asp:TextBox ID="TxtBeneficiary" runat="server" MaxLength="100" Width="97%" onblur="return chkSpecialChars('TxtBeneficiary');"></asp:TextBox></td>
  </tr>
  <tr class="headerContent2">
  <td> Bank Manager<sup>*</sup></td>
  <td> Bank Manager Contact No.<sup>*</sup></td>
  <td> Bank Manager Email<sup>*</sup></td>
  <td>
    Finance Manager Contact No.<sup>*</sup></td>
  <td>Email Address<sup>*</sup></td>
  </tr>
  <tr>
  <td> <asp:TextBox ID="TxtBankManager" runat="server" MaxLength="50" Width="97%" onblur="return chkSpecialChars('TxtBankManager');"></asp:TextBox></td> 
  <td><asp:TextBox ID="TxtBankPhone" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtBankEmail" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMMobile" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMEmail" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
   <tr class="headerContent2">
  <td> Senior FM Email</td>
  <td> AGM Finance Email</td>
  <td>GM Finance Email</td>
  <td colspan="2">Finance Head Email </td> 
  </tr>
  <tr>
  <td> <asp:TextBox ID="TxtEmail1" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td> 
  <td><asp:TextBox ID="TxtEmail2" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtEmail3" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td colspan="2"><asp:TextBox ID="TxtEmail4" runat="server" MaxLength="100" Width="48%"></asp:TextBox></td>  
  
  </tr>
  <tr>
  <td colspan="5">
  <asp:Button ID="BtnSaveUpdate" runat="server" Text="Update First Payer Account" CssClass="formbuttonb" OnClientClick="return ValidateFields(0);" OnClick="BtnSaveUpdate_Click"  />  
 
 
  </td>
  </tr>
  
  </table>
  </div>
  <div id="searchtab2" class="tabcontent" >
  <table style="width:100%" class="content">
  <tr  class="headerContent2">
  <td style="width:20%"> 
  Payer Bank Name<sup>*</sup>
  </td>
  <td style="width:20%">
  IFSC Code<sup>*</sup></td>
  <td style="width:20%"> Account Type<sup>*</sup>
  </td>  
  <td style="width:20%"> Account No.<sup>*</sup>
  </td>  
  <td style="width:20%"> Beneficiary Name<sup>*</sup></td>
  </tr>
  <tr>
  <td>
   <asp:DropDownList ID="DdlBank2" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
     <td><asp:TextBox ID="TxtIFSC2" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
     <td>
   <asp:DropDownList ID="DdlAcctype2" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
  <td>
      <asp:TextBox ID="TxtAcNo2" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>

  <td><asp:TextBox ID="TxtBeneficiary2" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr class="headerContent2">
  <td> Bank Manager<sup>*</sup></td>
  <td> Bank Manager Contact No.<sup>*</sup></td>
  <td> Bank Manager Email<sup>*</sup></td>
  <td>
    Finance Manager Contact No.<sup>*</sup></td>
  <td>Email Address<sup>*</sup></td>
  </tr>
  <tr>
  <td> <asp:TextBox ID="TxtBankManager2" runat="server" MaxLength="50" Width="97%"></asp:TextBox></td> 
  <td><asp:TextBox ID="TxtBankPhone2" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtBankEmail2" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMMobile2" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMEmail2" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr>
  <td colspan="5">
  <asp:Button ID="Button1" runat="server" Text="Update Second Account" CssClass="formbuttonb" OnClientClick="return ValidateFields(1);" OnClick="Button1_Click" />  
 
 
  </td>
  </tr>
  
  </table>
  </div>
  
 <div id="searchtab3" class="tabcontent" >
 <table style="width:100%" class="content">
  <tr  class="headerContent2">
  <td style="width:20%"> 
  Payer Bank Name<sup>*</sup>
  </td>
  <td style="width:20%">
  IFSC Code<sup>*</sup></td>
  <td style="width:20%"> Account Type<sup>*</sup>
  </td>  
  <td style="width:20%"> Account No.<sup>*</sup>
  </td>  
  <td style="width:20%"> Beneficiary Name<sup>*</sup></td>
  </tr>
  <tr>
  <td>
   <asp:DropDownList ID="DdlBank3" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
     <td><asp:TextBox ID="TxtIFSC3" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
     <td>
   <asp:DropDownList ID="DdlAcctype3" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
  <td>
      <asp:TextBox ID="TxtAcNo3" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>

  <td><asp:TextBox ID="TxtBeneficiary3" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr class="headerContent2">
  <td> Bank Manager<sup>*</sup></td>
  <td> Bank Manager Contact No.<sup>*</sup></td>
  <td> Bank Manager Email<sup>*</sup></td>
  <td>
    Finance Manager Contact No.<sup>*</sup></td>
  <td>Email Address<sup>*</sup></td>
  </tr>
  <tr>
  <td> <asp:TextBox ID="TxtBankManager3" runat="server" MaxLength="50" Width="97%"></asp:TextBox></td> 
  <td><asp:TextBox ID="TxtBankPhone3" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtBankEmail3" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMMobile3" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMEmail3" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr>
  <td colspan="5">
  <asp:Button ID="Button2" runat="server" Text="Update Third Account" CssClass="formbuttonb" OnClientClick="return ValidateFields(2);" OnClick="Button2_Click"/>  
 
 
  </td>
  </tr>
  
  </table>
  </div>
  
   <div id="searchtab4" class="tabcontent" >
  <table style="width:100%" class="content">
  <tr  class="headerContent2">
  <td style="width:20%"> 
  Payer Bank Name<sup>*</sup>
  </td>
  <td style="width:20%">
  IFSC Code<sup>*</sup></td>
  <td style="width:20%"> Account Type<sup>*</sup>
  </td>  
  <td style="width:20%"> Account No.<sup>*</sup>
  </td>  
  <td style="width:20%"> Beneficiary Name<sup>*</sup></td>
  </tr>
  <tr>
  <td>
   <asp:DropDownList ID="DdlBank4" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
     <td><asp:TextBox ID="TxtIFSC4" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
     <td>
   <asp:DropDownList ID="DdlAcctype4" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
  <td>
      <asp:TextBox ID="TxtAcNo4" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>

  <td><asp:TextBox ID="TxtBeneficiary4" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr class="headerContent2">
  <td> Bank Manager<sup>*</sup></td>
  <td> Bank Manager Contact No.<sup>*</sup></td>
  <td> Bank Manager Email<sup>*</sup></td>
  <td>
    Finance Manager Contact No.<sup>*</sup></td>
  <td>Email Address<sup>*</sup></td>
  </tr>
  <tr>
  <td> <asp:TextBox ID="TxtBankManager4" runat="server" MaxLength="50" Width="97%"></asp:TextBox></td> 
  <td><asp:TextBox ID="TxtBankPhone4" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtBankEmail4" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMMobile4" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMEmail4" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr>
  <td colspan="5">
  <asp:Button ID="Button3" runat="server" Text="Update Fourth Account" CssClass="formbuttonb" OnClientClick="return ValidateFields(3);" OnClick="Button3_Click" />  
 
 
  </td>
  </tr>
  
  </table>
  </div>
  
 <div id="searchtab5" class="tabcontent" >
  <table style="width:100%" class="content">
  <tr  class="headerContent2">
  <td style="width:20%"> 
  Payer Bank Name<sup>*</sup>
  </td>
  <td style="width:20%">
  IFSC Code<sup>*</sup></td>
  <td style="width:20%"> Account Type<sup>*</sup>
  </td>  
  <td style="width:20%"> Account No.<sup>*</sup>
  </td>  
  <td style="width:20%"> Beneficiary Name<sup>*</sup></td>
  </tr>
  <tr>
  <td>
   <asp:DropDownList ID="DdlBank5" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
     <td><asp:TextBox ID="TxtIFSC5" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>
     <td>
   <asp:DropDownList ID="DdlAcctype5" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList></td>
  <td>
      <asp:TextBox ID="TxtAcNo5" runat="server" MaxLength="30" Width="97%"></asp:TextBox></td>

  <td><asp:TextBox ID="TxtBeneficiary5" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr class="headerContent2">
  <td> Bank Manager<sup>*</sup></td>
  <td> Bank Manager Contact No.<sup>*</sup></td>
  <td> Bank Manager Email<sup>*</sup></td>
  <td>
    Finance Manager Contact No.<sup>*</sup></td>
  <td>Email Address<sup>*</sup></td>
  </tr>
  <tr>
  <td> <asp:TextBox ID="TxtBankManager5" runat="server" MaxLength="50" Width="97%"></asp:TextBox></td> 
  <td><asp:TextBox ID="TxtBankPhone5" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtBankEmail5" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMMobile5" runat="server" MaxLength="15" Width="97%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtFMEmail5" runat="server" MaxLength="100" Width="97%"></asp:TextBox></td>
  </tr>
  <tr>
  <td colspan="5">
  <asp:Button ID="Button4" runat="server" Text="Update Fifth Account" CssClass="formbuttonb" OnClientClick="return ValidateFields(4);" OnClick="Button4_Click" />  
 
 
  </td>
  </tr>
  
  </table>
  </div>
  
  
  </div>
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
  <asp:asyncPostBackTrigger ControlID="Button1" /> 
  <asp:asyncPostBackTrigger ControlID="Button2" /> 
  <asp:asyncPostBackTrigger ControlID="Button3" /> 
  <asp:asyncPostBackTrigger ControlID="Button4" /> 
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
 <br />
 </td>
 </tr>
 </table>
 
 <script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(false)
myprofile.setselectedClassTarget("link") //"link" or "linkparent"
myprofile.init()

</script>
    </form>
</body>
</html>
