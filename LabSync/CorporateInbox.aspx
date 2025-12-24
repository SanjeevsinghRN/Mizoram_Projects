<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CorporateInbox.aspx.cs" Inherits="LabSync_CorporateInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
  var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
   pnlPopup.style.display = '';	 
var x=400;
var y=140; 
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
 
 <table style="width:100%; text-align:center">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">Corporate Management : <a href="CorporateNew.aspx"  id="a_newbranch" class="formbutton" runat="server"> &nbsp; New Corporate &nbsp; </a> </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click"/>
 <br />
 <br />
 
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridEntity" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" DataKeyNames="CORPORATECODE" >
 <Columns>
 <asp:HyperLinkField DataTextField="CORPORATENAME" HeaderText="Corporate Name" DataNavigateUrlFields="CORPORATECODE"
 DataNavigateUrlFormatString="CorporateNew.aspx?CORP={0}"  SortExpression="CORPORATENAME"/>
 <asp:BoundField HeaderText="Contact Person" DataField="CONTACPERS" SortExpression="CONTACPERS" />
  <asp:BoundField HeaderText="Mobile" DataField="PHONE1" SortExpression="PHONE1" />
  <asp:BoundField HeaderText="Contact Phone" DataField="PHONE2" SortExpression="PHONE2" />
  <asp:BoundField HeaderText="Email Id" DataField="EMAIL" SortExpression="EMAIL" />
 <asp:BoundField DataField="ADDRESS" HeaderText="Address" SortExpression="ADDRESS"/>
 <asp:BoundField DataField="LOC" HeaderText="City" SortExpression="LOC"/>
 <%--<asp:BoundField HeaderText="#Referrals" DataField="CORPCNT" SortExpression="CORPCNT" />--%>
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
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none; position:fixed;top:150px;left:400px">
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
