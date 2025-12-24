<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerBranch.aspx.cs" Inherits="Payer_PayerBranch" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Payer Branch Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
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
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" >
 <table style="width:100%">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">Branch Management : <a href="PayerNewBranch.aspx" id="a_newbranch" class="formbutton"> &nbsp; Add New Branch &nbsp; </a> </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();"/>
 <br />
 <br />
 <br />

 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridBranch" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataSourceID="ObjectDataSource1" AllowPaging="true" PageSize="10">
 <Columns> 
 <asp:HyperLinkField DataTextField="BRANCHNAME"  HeaderText="Branch" DataNavigateUrlFields="BRANCHCODE" DataNavigateUrlFormatString="PayerNewBranch.aspx?branchcode={0}" />  
<asp:BoundField DataField="BRANCHCODE" HeaderText="Branch Code" SortExpression="BRANCHCODE" />
 <asp:BoundField DataField="BRANCH_ZONE" HeaderText="Zone" SortExpression="BRANCH_ZONE" />
 <asp:BoundField DataField="BRANCH_MGR" HeaderText="Branch Manager" SortExpression="BRANCH_MGR" />
 <asp:BoundField DataField="MGR_MOB" HeaderText="Manager Mobile" SortExpression="MGR_MOB" /> 
 <asp:BoundField DataField="PHONE" HeaderText="Branch Tel. No." SortExpression="PHONE" />
 <asp:BoundField DataField="ADDRESS" HeaderText="Branch Address" SortExpression="ADDRESS"/>
 <asp:BoundField DataField="CITY" HeaderText="Branch City" SortExpression="CITY" />
 <asp:BoundField DataField="EMP_SIZE" HeaderText="Branch Size" SortExpression="EMP_SIZE"/>
 <asp:BoundField DataField="STARTDATE" HeaderText="Start Date" SortExpression="STARTDATE"/>
 <asp:BoundField DataField="EMAIL" HeaderText="Email"  SortExpression="BRANCHCODE" />
 <asp:BoundField DataField="STATUS" HeaderText=" Status" SortExpression="STATUS" />
<asp:BoundField DataField="REMARKS" HeaderText="Remarks" Visible="false" SortExpression="REMARKS"> 
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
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
 </td>
 </tr>
 </table>
 
 </div>
 </form>
</body>
</html>
