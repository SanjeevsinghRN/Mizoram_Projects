<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PEDStatMISZoomIn.aspx.cs" Inherits="CGHS_PEDStatMISZoomIn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> PED Statistic MIS</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false" >
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<table style="width:100%;">
<tr>
<td>
<div class="headerContent" style="width:100%">PED Statistic MIS for <asp:Label ID="LblZoomIn" runat="server"></asp:Label></div> &nbsp;  
<br />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVStatPayer" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  Width="100%" AlternatingRowStyle-BackColor="GhostWhite" >
 <Columns>
 <asp:BoundField DataField="tpaname" HeaderText="Payer" HeaderStyle-Width="30%" />
 <asp:BoundField DataField="POLICY_SDATE" HeaderText="Date" Visible="false" />
 <asp:BoundField DataField="TOTAL" HeaderText="#Total"  />
 <asp:BoundField DataField="Male" HeaderText="#Male" />
 <asp:BoundField DataField="Female" HeaderText="#Female"  />
 <asp:BoundField DataField="Billamt" HeaderText="Bill Amt." />
 <asp:BoundField DataField="Appamt" HeaderText="App. Amt."  />
</Columns>
  <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
 </asp:GridView> 
 <br />
 <asp:GridView CssClass="content" ID="GVPEDStatMISZoomIn" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  Width="100%" AlternatingRowStyle-BackColor="GhostWhite" >
 <Columns>
 <asp:BoundField DataField="hospname" HeaderText="Hospital"  HeaderStyle-Width="30%" />
 <asp:BoundField DataField="TOTAL" HeaderText="#Total"  />
 <asp:BoundField DataField="Male" HeaderText="#Male" />
 <asp:BoundField DataField="Female" HeaderText="#Female"  />
 <asp:BoundField DataField="Billamt" HeaderText="Bill Amt." />
 <asp:BoundField DataField="Appamt" HeaderText="App. Amt."  />
</Columns>
  <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
 </asp:GridView> 
 <br />
 
</td>
</tr>
</table>
 </form>
</body>
</html>
