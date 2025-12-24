<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CourierManage.aspx.cs" EnableViewState="false"
    Inherits="LabSync_CourierManage" %>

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
       Courier Company Management &nbsp; &nbsp; <a href="CourierNew.aspx" id="a_NewCourierCompany"
    runat="server" class="formbutton">&nbsp; Add New Courier Company &nbsp; </a>
   </div>
   <br />
   <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox>
   <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();"
       OnClick="Btnsearch_Click1" />
   <br />
   <br />
   <br />
   <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
       <ContentTemplate>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
    <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
    <asp:GridView CssClass="content" ID="GridApplicant" runat="server" Width="100%" EnableViewState="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" OnRowDataBound="GridApplicant_OnRowDataBound"
 RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridApplicant_PageIndexChanging">
 <Columns>
     <asp:HyperLinkField DataTextField="COURIERNAME" HeaderText="Courier Company" DataNavigateUrlFields="COURIERID"
  DataNavigateUrlFormatString="CourierNew.aspx?courierid={0}" SortExpression="COURIERNAME" />
     <asp:BoundField HeaderText="Courier Manager" DataField="manager" SortExpression="MANAGER" />
     <asp:BoundField HeaderText="Manager Mobile" DataField="manager_MOB" SortExpression="MOBILE" />
     <asp:BoundField HeaderText="Contact Phone" DataField="PHONE" />
     <asp:BoundField HeaderText="Email Id" DataField="EMAIL" />
     <asp:BoundField DataField="couriertype" HeaderText="Courier Type" SortExpression="COURIERTYPE" />
     <asp:BoundField DataField="ADDRESS" HeaderText="Address" />
     <asp:BoundField DataField="CITY" HeaderText="City" SortExpression="CITY" />
     <asp:HyperLinkField DataTextField="COURIERCNT" HeaderText="#Couriers Out" DataNavigateUrlFields="COURIERID"
  DataNavigateUrlFormatString="CourierDetails.aspx?courierid={0}" SortExpression="COURIERCNT" />
     <asp:HyperLinkField DataTextField="COURIERIN" HeaderText="#Couriers In" DataNavigateUrlFields="COURIERID"
  DataNavigateUrlFormatString="CourierReceived.aspx?courierid={0}" SortExpression="COURIERIN" />
     <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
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
