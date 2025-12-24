<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreauthReset.aspx.cs" Inherits="PPN_TPA_UI_PreauthReset" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head id="Head1" runat="server">
 <title> PreAuth Reset</title>
 <link rel="stylesheet" href="../../../Style.css" type="text/css" />
 <link type="text/css" href="../../../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">

 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = ''; 
 var x=400;
 var y=document.body.scrollHeight-100;
 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 

 </script>  
 <script type="text/javascript" language="javascript">
 
  
function validateSearchFields() 
{ 
if(document.getElementById('<%=Textsearch.ClientID%>').value.length < 3)
{
alert("Please enter Ref No.");
document.getElementById("<%=Textsearch.ClientID%>").focus();
return false;
}
 }
 
function validateFields() 
{ 

if(document.getElementById('<%=txtRemarks.ClientID%>').value.length < 3)
{
alert("Please enter remarks.");
document.getElementById("<%=txtRemarks.ClientID%>").focus();
return false;
}

document.getElementById('<%=BtnSubmit.ClientID%>').style.display='none';
setTimeout('ShowButton()',10000);
}
function ShowButton() 
{
document.getElementById('<%=BtnSubmit.ClientID%>').style.display='';
}
 </script>
 
</head>

<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form2" runat="server" defaultbutton="Btnsearch" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 
 <table style="width:100%" class="content">
 
<tr class="contents">
<td style="height:100px" valign="top" class="bluecontentbold">
 <div class="gridheader"> Reset Preauth Data 
 </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return validateSearchFields();" OnClick="Btnsearch_Click"/>
 <br />
 <br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
  <asp:asyncPostBackTrigger ControlID="BtnSubmit" /> 
 </Triggers>
 </asp:UpdatePanel> 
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
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none; left: 0px; top: 0px;">
 <div class="container">
 Please Wait...Your Request is Submitting...<div class="body">
 <img src="../../../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </td>
 </tr>
  <tr >
 <td align="center">
 <br />
  <br />
   <div class="gridheader"> Preauth Current Status Details
 </div>


 </td>
 </tr>
 <tr>
 <td style="height:200px" valign="top"> 
 
<br />
<asp:UpdatePanel ID ="updPR" runat="server" UpdateMode="Conditional">
 <contenttemplate>
<table style="width:100%"  cellspacing="0">
<tr >
<td colspan="2">
<asp:GridView CssClass="content" ID="GridPreauthReset" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" DataKeyNames="HIST_TABLE_SIZE"
 CaptionAlign="Left" >
 <Columns> 
 <asp:BoundField DataField="REFNO" HeaderText="Ref No"  />
 <asp:BoundField DataField="PATIENT_NAME" HeaderText="Patient Name" />
 <asp:BoundField DataField="AGE" HeaderText="Age" />
 <asp:BoundField DataField="Gender" HeaderText="Sex" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Preauth Status" /> 
 </Columns>
 <HeaderStyle CssClass="gridheader"/>
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
</td>
</tr>
<tr>
<td align="center"  ><asp:Label ID="lblrmarks" runat="server" CssClass="contentbold">Remarks<sup>*</sup></asp:Label></td>
<td align="left"><asp:TextBox TextMode="MultiLine" ID="txtRemarks" runat="server" Width="700" Height="50" MaxLength="200"></asp:TextBox></td>
</tr>
<tr>
<td colspan="2"> <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label> </td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="BtnSubmit" runat="server" Text="Reset Preauth Data" CssClass="formbutton" Width="180px" OnClick="BtnSubmit_Click" OnClientClick="return validateFields();"/>
<br />
<br />

</td>
</tr>

<tr>
<td colspan="2">
<div class="gridheader" runat="server" id="divAudit"> 
 
<asp:Button ID="BtnAuditTrail" runat="server" Text="Audit Trail" OnClick="BtnAuditTrail_Click" CssClass="formbutton" Width="180px"  />
</div>
</td>

</tr>

<tr >
<td colspan="2">
<asp:GridView CssClass="content" ID="gvAuditrail" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" >
 <Columns> 
 <asp:BoundField DataField="PREAUTHRESET_AUDITAIL_HID" HeaderText="Reset HID" />
 <asp:BoundField DataField="REFNO" HeaderText="Ref No"  />
 <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Reset Status(From)" /> 
 <asp:BoundField DataField="RESETSTATUS" HeaderText="Reset Status(To)" />
 <asp:BoundField DataField="RESET_REMARKS" HeaderText="Remarks" /> 
 <asp:BoundField DataField="UPDATEBY" HeaderText="Reset by" /> 
 <asp:BoundField DataField="UPDATEDON" HeaderText="Reset On" />
 </Columns>
 <HeaderStyle CssClass="gridheader"/>
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
</td>
</tr>

</table>
 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
  <asp:asyncPostBackTrigger ControlID="BtnSubmit" /> 
   <asp:asyncPostBackTrigger ControlID="BtnAuditTrail" /> 
 </Triggers>
 </asp:UpdatePanel>
</td>
 </tr>
 
 </table>
 
 </div>
 </form>
</body>
</html>

