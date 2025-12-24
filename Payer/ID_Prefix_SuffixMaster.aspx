<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ID_Prefix_SuffixMaster.aspx.cs" Inherits="Payer_ID_Prefix_SuffixMaster" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>ID PreFix & Suffix Master Management</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
function validateFields() 
{
 document.getElementById("<%=BTNUpdate.ClientID%>").style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=BTNUpdate.ClientID%>').style.visibility='visible'",10000) 
}
function chkSpecialChars(cntrl)
{
   var input=document.getElementById(cntrl).value;
   var iChars = "!@#$%^&*()+=[]\\\',{}|\":<>?;";
       for (var i = 0; i < input.length; i++)
       {
           if (iChars.indexOf(input.charAt(i)) != -1)
           {
           alert ("Please Remove Special characters And Try Again.!!");
           document.getElementById(cntrl).value="";
           document.getElementById(cntrl).focus();
           return false;
           }
       }
   return true;
}
function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) ||(keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}

if (keyCode == 46 || keyCode == 45 || keyCode==95 )
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents">
 <tr class="headerContent">
 <td colspan="4">
 ID Prefix and Suffix Management
 </td>
 </tr>
 <tr class="headerContent">
 <td style="width:25%">Member ID Prefix</td>
 <td style="width:25%">Member ID Suffix</td>
 <td style="width:25%">PreAuth Auth No. Prefix </td>
<td style="width:25%">PreAuth Auth No. Suffix </td>
 </tr>

 <tr>
 <td>
 <asp:TextBox ID="TxtMemberIDPrefix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtMemberIDPrefix')" ></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtMemberIDSuffix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtMemberIDSuffix')"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtPreAuthNoPrefix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtPreAuthNoPrefix')"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtPreAuthNoSuffix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtPreAuthNoSuffix')" ></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent">
 <td >Claim Auth No. Prefix</td>
 <td  >Claim Auth No. Suffix</td>
 <td style="width:25%">ReImbursement Auth No. Prefix </td>
<td style="width:25%">ReImbursement Auth No. Suffix </td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtClaimAuthNoPrefix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtClaimAuthNoPrefix')"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtClaimAuthNoSuffix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtClaimAuthNoSuffix')"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtReImburseAuthNoPrefix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtReImburseAuthNoPrefix')"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtReImburseAuthNoSuffix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtReImburseAuthNoSuffix')"></asp:TextBox>
 </td>
 </tr>
 <tr class="headerContent">
 <td style="width:25%">Entity Code Prefix</td>
 <td style="width:25%">Entity Code Suffix</td>
 <td style="width:25%"></td>
<td style="width:25%"></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtEntityCodePrefix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtEntityCodePrefix')"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtEntityCodeSuffix" runat="server" MaxLength="6" onblur="return chkSpecialChars('TxtEntityCodeSuffix')"></asp:TextBox>
 </td>
 <td>

 </td>
 <td>
 </td>
 </tr>
 <tr>
<td  colspan="4">
<asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Update" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click"  />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>

 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
  <br />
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
