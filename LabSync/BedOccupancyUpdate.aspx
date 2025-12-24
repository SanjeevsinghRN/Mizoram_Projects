<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BedOccupancyUpdate.aspx.cs" Inherits="LabSync_BedOccupancyUpdate" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Bed Occupancy Management</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css"  />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
<script language="javascript" type="text/javascript">

function TPRDataValidate()
{
if(!(document.getElementById('<%=TxtTemp.ClientID%>').value!="" || document.getElementById('<%=TxtBP.ClientID%>').value!="" || document.getElementById('<%=TxtResp.ClientID%>').value!="" || document.getElementById('<%=TxtCvs.ClientID%>').value!="" || document.getElementById('<%=TxtCns.ClientID%>').value!="" || document.getElementById('<%=TxtHeight.ClientID%>').value!=""))
{
document.getElementById('Lblmsg').style.display = 'none';
document.getElementById('<%=TxtTemp.ClientID%>').focus();
alert("Please Enter  Data !!"); 
return false;
}
}
function HideLabel()
{
document.getElementById('Lblmsg').style.display = 'none';
}
function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode>= 65 && keyCode<=90) || (keyCode>=97 && keyCode<=122) || (keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}

if (keyCode == 40 || keyCode == 41 || keyCode==45 || keyCode==47 || keyCode==46)
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}
</script>

<script type="text/javascript" language="javascript">

function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=200;
var y=100; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
</ajaxToolkit:ToolkitScriptManager>
 
 <table style="width:100%" class="content" >
   <tr>
  <td style="height:500px; vertical-align:top">
<div class="gridheader">
Manage Bed Occupancy Data 
 </div>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table style="width: 100%" id="TblTPRData" runat="server" class="content">
 <tr class="headerContent2" >
 <td style="width:25%">
 Total Number of Beds
</td>
<td style="width:25%">
 Occupied Beds
</td>
<td style="width:25%">
 Fee Beds
</td>
<td style="width:25%">
 
</td>
 </tr>
 <tr>
 <td>
<asp:TextBox ID="TxtTemp" runat="server" MaxLength="5"></asp:TextBox>
<asp:Label ID="LblReportTime" runat="server" Visible="false"></asp:Label>
</td>
<td>
 <asp:TextBox ID="TxtBP" runat="server" MaxLength="5"></asp:TextBox> 
</td>
 <td>
 <asp:TextBox ID="TxtResp" runat="server" MaxLength="5"></asp:TextBox>
</td>
 <td>
 
 </td>
 </tr>
 <tr class="headerContent2" >
 <td  >
 Total OT Rooms
</td>
<td  >
 Occupied OT Rooms
</td>
<td  >
 Free OT Rooms
</td>
<td  >
 
</td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtCvs" runat="server" MaxLength="5"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtCns" runat="server" MaxLength="5"></asp:TextBox> 
 </td>
 <td>
 <asp:TextBox ID="TxtHeight" runat="server" MaxLength="5"></asp:TextBox>
 </td>
 <td>
 
 </td>
 </tr>
 </table>
 <div class="contentBack">
 <asp:Button id="BtnSave" runat="server" Width="140px" CssClass="formbutton" Text="Save Medical Data"></asp:Button> &nbsp; 
 <asp:Button id="BtnClear" runat="server" Width="110px" CssClass="formbutton" Text="Clear" OnClientClick="return HideLabel()"></asp:Button> 
 </div>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVMedicalData" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView id="GVMedicalData" runat="server" Width="100%" CssClass="content" AllowPaging="true" PageSize="20" 
 AutoGenerateColumns="False" >
  <Columns>
 
 <asp:BoundField DataField="TEMPERATURE" HeaderText="Total Beds" />
 <asp:BoundField DataField="BLOODPRESSURE" HeaderText="Occupied Beds" />
 <asp:BoundField DataField="RESPIRATION" HeaderText="Free Beds" />
 <asp:BoundField DataField="PULSE" HeaderText="Total OT Rooms" />
 <asp:BoundField DataField="CVS" HeaderText="Occupied OT Rooms" />
 <asp:BoundField DataField="CNS" HeaderText="Free OT Rooms" />
<asp:BoundField DataField="REPORTEDBY" HeaderText="Updated By"> 
 </asp:BoundField>
 <asp:BoundField DataField="REPORTEDON" HeaderText="Update Time"> 
 </asp:BoundField>
 <asp:CommandField  HeaderText="Update" SelectText="Update" HeaderStyle-Width="60px" ShowSelectButton="true" />
  </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSave" /> 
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
 </td>
 </tr>
  </table>
</form>
</body>
</html>
