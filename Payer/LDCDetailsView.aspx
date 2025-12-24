<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LDCDetailsView.aspx.cs" Inherits="Payer_LDCDetailsView" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>remedinet.com: TDS Excemption Details</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" autocomplete="off">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<table  style="width:100%;text-align:center;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr id="tr_Head" runat="server" visible="false">
<td colspan="4" style="width:100%" class="headerContent">TDS Exemption Details</td>
</tr>
<tr  id="tr_Payer" runat="server" visible="false">
<td style="width:25%;" class="contentField">Tpa/Payer</td>
<td colspan="3" align="left"><asp:DropDownList ID="ddlPayer" runat="server" OnSelectedIndexChanged="ddlPayer_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel15" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="GVPolicyMember" runat="server" Width="100%" AutoGenerateColumns="False" 
HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
<Columns>
<asp:BoundField DataField="ZONEGROUP" HeaderText="Zone Group" ItemStyle-Width="25%"/>
<asp:BoundField DataField="IS_TDSEXEMPTED" HeaderText="TDS Exempted (Y/ N)" ItemStyle-Width="12%"/>
<asp:BoundField DataField="TDSEXEMP_PERC" HeaderText="TDS Exemption %" ItemStyle-Width="13%"/>
<asp:BoundField DataField="TDSEXEMP_AMT" HeaderText="TDS Exempted Amount" ItemStyle-Width="25%"/>
<asp:BoundField DataField="TDSEXEMP_BALANCEAMT" HeaderText="TDS Exemption Balance Amount" ItemStyle-Width="25%"/>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlPayer" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
</table>
</form>
</body>
</html>
