<%@ Page Language="C#" AutoEventWireup="true" CodeFile="QueueRead.aspx.cs" Inherits="LabSync_QueueRead" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head id="Head1" runat="server">
  <title>Read Queue Data</title>
 <link rel="stylesheet" href="../stylesync.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  

 pnlPopup.style.display = '';	 

 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 
 
 function NumValidate(eventRef)
{
 var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
 var returnValue = false;
 if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
 returnValue = true;
 if ( navigator.appName.indexOf('Microsoft') != -1 )
 window.event.returnValue = returnValue;
 return returnValue;
}
 
 
 function FinalValidation()
 {
if(document.getElementById('<%=ddltpa.ClientID %>').value==" Select TPA ")
 {
 alert("Please Select TPA !!");
 document.getElementById('<%=ddltpa.ClientID %>').focus();
 return false;
 } 
 }
 
 </script>
</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%;" class="headerContent"> Read Queue Data </div>
<table  style="width:100%" class="content">

 <tr>
 <td style="width:40%" >
 Payer : <asp:DropDownList ID="ddltpa" runat="server" CssClass="content" >
 </asp:DropDownList> 
  </td>
<td style="width:25%">
  Data Older than  <asp:TextBox ID="TxtDays" runat="server" MaxLength="2" Width="30%" ToolTip="Enter Number greater than 10" ></asp:TextBox> Days
</td>
 <td colspan="2" >
 <asp:Button ID="BtnShow" OnClick="BtnShow_OnClick" OnClientClick="return FinalValidation();" CssClass="formbutton" runat="server" Text="Show Queue Data" />&nbsp;&nbsp;

 </td>
 </tr>
 <tr>
 <td colspan="4" style="height:400px;vertical-align:top">
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
  <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  
 <asp:GridView CssClass="content" ID="GridQueue" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"  AllowPaging="true" PageSize="10" OnPageIndexChanging="GridQueue_OnPageIndexChanging" 
 HorizontalAlign="Left" DataKeyNames="refno" OnSelectedIndexChanged="GridQueue_OnSelectedIndexChanged" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"   >
 <Columns> 
 <asp:BoundField DataField="refno" HeaderText="Ref No." SortExpression="refno" />
 <asp:BoundField DataField="patientname" HeaderText="Patient" SortExpression="patientname" />
 <asp:BoundField DataField="hospname" HeaderText="Hospital " SortExpression="hospname" />
 <asp:BoundField DataField="DATETIME" HeaderText="Submit Time " SortExpression="dateorder" />
  <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time " SortExpression="dateorder1" />
 <asp:BoundField DataField="status" HeaderText="Pre Auth Status " SortExpression="status" />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App Amt " SortExpression="TOTALAPPAMOUNT" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Clear"  />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnShow" /> 
 <asp:asyncPostBackTrigger ControlID="GridQueue" /> 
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
