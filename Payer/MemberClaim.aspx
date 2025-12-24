<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberClaim.aspx.cs" Inherits="Payer_MemberClaim" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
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
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%;">
<tr>
<td style="height:200px; vertical-align:top">
<div style="width:100%; text-align:center" class="headerContent">Member Claims Information</div> <br />
<asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="formbutton" Width="130px" OnClick="BtnProcessed_Click" /> &nbsp;
<asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" Width="130px" OnClick="BtnUnProcessed_Click"  />
<br />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVClaims" runat="server" Width="100%" DataKeyNames="REFNO"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="REFNO"
 DataNavigateUrlFormatString="../CGHS/ClaimTPA.aspx?refno={0}" Target="_top" />
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="Bill Amt." />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField> 
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="CLAIMAPPROVER" HeaderText="Processed By" />
<asp:BoundField DataField="CLAIM_REMARKS" HeaderText="Validation" Visible="false" >
 <ItemStyle ForeColor="DarkGreen" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnProcessed" />
 <asp:asyncPostBackTrigger ControlID="BtnUnProcessed" />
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
 <div class="header">Loading...</div>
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
