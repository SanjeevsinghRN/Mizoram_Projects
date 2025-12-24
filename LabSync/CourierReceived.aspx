<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CourierReceived.aspx.cs"  ValidateRequest="false"
 Inherits="LabSync_CourierReceived" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
 <title>Courier Management MIS </title>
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
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
  </ajaxToolkit:ToolkitScriptManager>
  <div style="width: 100%; text-align: center">
   <table style="width: 100%">
 <tr>
  <td style="height: 500px; vertical-align: top">
   <div style="width: 100%;" class="headerContent">
 Incoming Courier Management : <a href="CourierreceiveNewData.aspx" id="a_newdata"
  class="formbutton" runat="server">&nbsp; New Incoming Courier Data &nbsp; </a>
   </div>
   <br />
   <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox>
   <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();"
 OnClick="Btnsearch_Click" />
   <br />
   <br />
   <br />
   <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <ContentTemplate>
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
  <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
  <asp:GridView CssClass="content" ID="GridApplicant" runat="server" Width="100%" EnableViewState="false"
   AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
   CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left"
   OnPageIndexChanging="GridApplicant_PageIndexChanging" OnSorting="GridApplicant_Sorting">
   <Columns>
  <asp:BoundField HeaderText="Consignment#" SortExpression="CONSIGNMENTNO" DataField="CONSIGNMENTNO"  />
 <asp:BoundField HeaderText="Courier Company" SortExpression="COURIERNAME" DataField="COURIERNAME"  />
 <asp:BoundField HeaderText="Sender" SortExpression="SENDER" DataField="SENDER" />
 <asp:BoundField HeaderText="Sender Address" DataField="SADDRESS" />
 <asp:BoundField HeaderText="Sender Mobile" DataField="SMOBILE"  />
 <asp:HyperLinkField DataTextField="COURIERCONTENT" SortExpression="COURIERCONTENT" HeaderText="Courier Content" DataNavigateUrlFields="CONSIGNMENTID"
  DataNavigateUrlFormatString="CourierreceiveNewData.aspx?CONSIGNMENTID={0}"  />
 <asp:BoundField HeaderText="Remarks" DataField="REMARKS" SortExpression="REMARKS" />
 <asp:BoundField HeaderText="Courier Sent Time" DataField="SENDDATE1" SortExpression="SENDDATE1" />
 <asp:BoundField HeaderText="Received" DataField="RECIVEBY" SortExpression="RECIVEBY" />
 <asp:BoundField HeaderText="Receive Time" DataField="RECIVEDT1" SortExpression="RECIVEDT1" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" />
   </Columns>
   <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
  </asp:GridView>
 </ContentTemplate>
 <Triggers>
  <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
 </Triggers>
   </asp:UpdatePanel>
   <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
 TargetControlID="UpdatePanel3">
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
   <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
 <div class="container">
  <div class="header">
   Searching...</div>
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
