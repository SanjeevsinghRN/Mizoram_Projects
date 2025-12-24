<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TollFreeFaxNumPayer.aspx.cs" Inherits="LabSync_TollFreeFaxNumPayer" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>Health Insurance Scheme</title>
 
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../jquery-1.6.min.js"></script>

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
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=DdlPayer.ClientID%>').value == "0")
{
 alert('Please Select Payer !!');
 document.getElementById('<%=DdlPayer.ClientID%>').focus();
 return false;
}

if(document.getElementById('<%=TxtTollFree.ClientID%>').value.length <10)
{
 alert('Please Enter Toll Free Fax No. !!');
 document.getElementById("<%=TxtTollFree.ClientID%>").focus();
 return false;
}

if(document.getElementById('<%=TxtTelNo.ClientID%>').value.length <10)
{
 alert('Please Enter Tel. No. !!');
 document.getElementById('<%=TxtTelNo.ClientID%>').focus();
 return false;
}


var emailPat = /^[a-zA-Z0-9._+-]*[a-zA-Z0-9]{1}@[a-zA-Z0-9]{1}[a-zA-Z0-9.-]*[a-zA-Z0-9]{1}\.[a-zA-Z]{2,4}$/;
var emailid=document.getElementById("<%=TxtEmail.ClientID %>").value;
var matchArray = emailid.match(emailPat);
if(document.getElementById('<%=TxtEmail.ClientID%>').value.length >0)
{
if (matchArray == null)
    {
        alert("Your email address seems incorrect. Please try again.");
        document.getElementById("<%=TxtEmail.ClientID %>").focus();
        return false;
    }
}
var strString=document.getElementById('<%=TxtTollFree.ClientID%>').value;
var strValidChars = "0123456789";
var strChar;
for (i = 0; i < strString.length ; i++)
{
  strChar = strString.charAt(i);
  if (strValidChars.indexOf(strChar) == -1)
 {
 alert("Please Enter Valid Toll Free Fax No. !!");
 return false;
 }
}
var strString1=document.getElementById('<%=TxtTelNo.ClientID%>').value;
var strChar1;
for (i = 0; i < strString1.length ; i++)
{
  strChar1 = strString1.charAt(i);
  if (strValidChars.indexOf(strChar1) == -1)
 {
     alert("Please Enter Valid Tel No. !!");
     return false;
 }
 }
return true;
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%">
<tr> <td> 
<div style="width:100%; " class="headerContent">Payer Toll Free Fax Number & Email Information </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent" id="TR_Payerhead"  runat="server">
 <td style="width:20%"> Payer<sup>*</sup></td>
 <td style="width:20%"> Zone </td>
 <td style="width:20%"> Toll Free Fax No. with ISD Code<sup>*</sup></td>
 <td style="width:20%"> Tel. No. with ISD Code<sup>*</sup></td>
 <td style="width:20%">PreAuth Email ID</td>
 </tr>
 <tr id="TR_Payerhead1"  runat="server">
 <td > <asp:DropDownList ID="DdlPayer" runat="server" CssClass="content" Width="98%" AutoPostBack="true" OnSelectedIndexChanged="DdlPayer_OnSelectedIndexChanged" ></asp:DropDownList>
</td>
 
 <td>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:DropDownList ID="DdlState" runat="server" CssClass="content" Width="98%" ></asp:DropDownList>
  </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlPayer" /> 
 </Triggers>
 </asp:UpdatePanel>
  </td>
 
<td>
  <asp:TextBox ID="TxtTollFree" runat="server" MaxLength="15" ></asp:TextBox></td>
 
  <td>
  <asp:TextBox ID="TxtTelNo" runat="server" MaxLength="15"></asp:TextBox></td>
  <td>
  <asp:TextBox ID="TxtEmail" runat="server" MaxLength="100" ></asp:TextBox></td>
  </tr>

 <tr  id="TR_PayerSave"  runat="server">
 <td colspan="5" >
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click"/> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" Width="120px" OnClick="BtnClear_Click" />

</td>
</tr>
<tr>
 <td colspan="5" style="height:400px" valign="top">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVHealthScheme" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="PAYERCODE,TPANAME,ZONE1" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="10" OnPageIndexChanging="GVHealthScheme_PageIndexChanging" OnSorting="GVHealthScheme_Sorting"  OnSelectedIndexChanged="GVHealthScheme_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="PAYERCODE" HeaderText="PayerCode" SortExpression="PAYERCODE" visible="false"/>
 <asp:BoundField DataField="TpaName" HeaderText="Payer" SortExpression="TpaName"/>
 <asp:BoundField DataField="Zone1" HeaderText="Zone" SortExpression="Zone1"/>
 <asp:BoundField DataField="TollFreeFaxNo" HeaderText="Toll Free Fax No." SortExpression="TollFreeFaxNo"/> 
 <asp:BoundField DataField="TelNo" HeaderText="Tel. No." SortExpression="TelNo"/>
 <asp:BoundField DataField="PreAuthEmailID" HeaderText="PreAuth Email ID" SortExpression="PreAuthEmailID"/>
 <asp:BoundField DataField="UpdatedBy" HeaderText="Updated By" SortExpression="UpdatedBy"/>
 <asp:BoundField DataField="UpdatedOn" HeaderText="Update Time " SortExpression="UpdatedOn"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>

 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="GVHealthScheme" /> 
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
</td></tr></table>
  </form>
</body>
</html>
