<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerAgent.aspx.cs" Inherits="Payer_PayerAgent" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Agent Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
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

 <table style="width:100%; text-align:center">
 <tr>
 <td style="height:600px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">Agent Management : <a href="PayerNewAgent.aspx" id="a_newbranch" class="formbutton"> &nbsp; Add New Agent &nbsp; </a> </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();"/>
 <br />
 <br />
 <br />
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GridAgent" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="AGENT_NAME,ISUSERACTIVE"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" OnRowDataBound="GridAgent_RowDataBound" OnRowCommand="GridAgent_RowCommand" OnPageIndexChanging="GridAgent_PageIndexChanging" >
 <Columns>
 <asp:HyperLinkField DataTextField="AGENT_NAME" HeaderText="Agent" DataNavigateUrlFields="AGENTID" DataNavigateUrlFormatString="PayerNewAgent.aspx?agentid={0}"  SortExpression="AGENT_NAME">  
 </asp:HyperLinkField >
 <asp:BoundField DataField="AGENTIDNO" HeaderText="Agent ID No."  SortExpression="AGENTIDNO"/>
 <asp:BoundField DataField="BRANCH_ZONE" HeaderText="Zone" SortExpression="BRANCH_ZONE" />
 <asp:BoundField DataField="BRANCHNAME" HeaderText="Branch" SortExpression="BRANCHNAME" />
 <asp:BoundField DataField="AGENT_MOB" HeaderText="Agent Mobile" SortExpression="AGENT_MOB" />
 <asp:BoundField DataField="PHONE" HeaderText="Agent Tel. No."/>
 <asp:BoundField DataField="CITY" HeaderText="Agent City" SortExpression="CITY" />
 <asp:BoundField DataField="STARTDATE" HeaderText="Start Date" SortExpression="STARTDATE" Visible="false"/>
 <asp:BoundField DataField="EMAIL" HeaderText="Agent Email" SortExpression="EMAIL" />
 <asp:BoundField DataField="AGENT_MGR" HeaderText="Agent Manager" SortExpression="AGENT_MGR" />
 <asp:BoundField DataField="MGR_MOB" HeaderText="Manager Mobile" /> 
 <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />

<asp:BoundField DataField="REMARKS" HeaderText="Remarks" Visible="false" />
 <asp:BoundField DataField="userexist" HeaderText="User ID" SortExpression="userexist" />
<asp:ButtonField CommandName="Create" Text="Create" HeaderText="Create" ButtonType="Link" Visible="false" />
 <asp:ButtonField CommandName="Disable" Text="Disable" HeaderText="Disable" ButtonType="Link" Visible="false" />
 <asp:TemplateField Visible="false">
<ItemTemplate>
<asp:Label ID="lblUserId" runat="server" Text='<%# Eval("AGENTID") %>'></asp:Label>
</ItemTemplate>
 </asp:TemplateField>
  <asp:BoundField DataField="ISUSERACTIVE" HeaderText="Active" SortExpression="Status" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/> 
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncpostbacktrigger ControlID="Btnsearch" />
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
