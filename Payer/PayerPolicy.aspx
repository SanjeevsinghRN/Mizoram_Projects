<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerPolicy.aspx.cs" Inherits="Payer_PayerPolicy" EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Policy Product Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = '';	 
 var x=10;
 var y=120; 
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" >
 <table style="width:100%">
 <tr>
 <td  style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">Policy Management : <a href="PayerNewPolicy.aspx" id="a_newpolicy" class="formbutton" > &nbsp; Add New Policy &nbsp; </a></div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton"  OnClientClick="return Validatesearch();" OnClick="Btnsearch_OnClick" />
 <br />
 <br />
 <br />
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <div style="width:100%; text-align:left"> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVPolicy" runat="server" Width="100%"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" OnPageIndexChanging="GVPolicy_OnPageIndexChanging" >
 <Columns>
 <asp:HyperLinkField DataTextField="POLICYNAME" HeaderText="Policy" DataNavigateUrlFields="PolicyID" DataNavigateUrlFormatString="PayerNewPolicy.aspx?policyid={0}" SortExpression="POLICYNAME" /> 
<asp:BoundField DataField="PolicyID" HeaderText="Policy ID" SortExpression="PolicyID"  />
 <asp:BoundField DataField="INSCOMPNAME" HeaderText="Insurance" SortExpression="INSCOMPNAME" Visible="false" />
 <asp:BoundField DataField="PAYER_ZONE" HeaderText="Zone" SortExpression="PAYER_ZONE" />
 <asp:BoundField DataField="MEM_TYPE" HeaderText="Member Type" SortExpression="MEM_TYPE" />
 <asp:BoundField DataField="PREMIUM" HeaderText="Premium" SortExpression="PREMIUM"/>
 <asp:BoundField DataField="PREM_FREQUENCY" HeaderText="Premium Frequency" SortExpression="PREM_FREQUENCY" />
 <asp:BoundField DataField="SDATE" HeaderText="Policy Start Date" SortExpression="SDATE"/>
 <asp:BoundField DataField="EDATE" HeaderText="Policy End Date" SortExpression="EDATE" /> 
 <asp:BoundField DataField="POLICY_DES_NAME" HeaderText="Policy Designer" SortExpression="POLICY_DES_NAME" /> 
 <asp:BoundField DataField="POLICY_DES_MOB" HeaderText="Designer Mobile" />
 <asp:BoundField DataField="STATUS" HeaderText="Policy Status" SortExpression="STATUS" />
<asp:BoundField DataField="POLICY_DESC" HeaderText="Policy Description"  Visible="false">
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
 </div>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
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
