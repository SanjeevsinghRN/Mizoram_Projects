<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CourierDetails.aspx.cs" Inherits="LabSync_CourierDetails"  EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title> Courier Management MIS </title>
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
 
function Validatesearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}
 
 </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div style="width:100%; text-align:center" >
 <table style="width:100%">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">
 Courier Management : <a href="CourierNewData.aspx" id="a_newdata" class="formbutton" runat="server"> &nbsp; New Courier Data &nbsp; </a>  &nbsp;
 <a href="CourierExcel.aspx" id="a_newexcel" class="formbutton" runat="server"> &nbsp; Bulk Update Courier Data &nbsp; </a>  
 </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
 <br />
 <br />
 <br />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GridApplicant" runat="server" Width="100%" EnableViewState="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridApplicant_PageIndexChanging">
<Columns>
<asp:HyperLinkField DataTextField="CONSIGNMENTNO" HeaderText="Consignment#" DataNavigateUrlFields="CONSIGNMENTNO,COURIERNAME,RECIPIENT,COURIERID"
 DataNavigateUrlFormatString="CourierConsignment.aspx?CONSIGNMENTNO={0}&COURIERNAME={1}&RECIPIENT={2} &COURIERID={3}" SortExpression="CONSIGNMENTNO" Target="_blank" />
<asp:BoundField HeaderText="Courier Company" DataField="COURIERNAME" SortExpression="COURIERNAME" />
<asp:BoundField HeaderText="Sent To" DataField="RECIPIENT" SortExpression="RECIPIENT" />
<asp:BoundField HeaderText="Sent Address" DataField="ADDRESS" />
<asp:BoundField HeaderText="Recipient Mobile" DataField="MOBILE" SortExpression="MOBILE" />
<asp:HyperLinkField DataTextField="COURIERCONTENT" HeaderText="Courier Content" DataNavigateUrlFields="CONSIGNMENTID"
 DataNavigateUrlFormatString="CourierNewData.aspx?CONSIGNMENTID={0}" SortExpression="COURIERCONTENT" />
<asp:BoundField HeaderText="Remarks" DataField="REMARKS" SortExpression=" REMARKS" />
<asp:BoundField HeaderText="Courier Time" DataField="DISPATCHDATE1" SortExpression="DISPATCHDATE1" />
<asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
 <asp:BoundField DataField="STATUSDT1" HeaderText="Status Date" SortExpression="STATUSDT1" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 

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
 <br />
 <br />
 </td>
 </tr>
 </table>
 </div>
 </form>
</body>
</html>
