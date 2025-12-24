<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MaternityMISZoomIn.aspx.cs" Inherits="CGHS_MaternityMISZoomIn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Maternity MIS Zoom-In</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false" >
<form id="form1" runat="server">
<div class="headerContent" style="width:100%">Maternity cases for <asp:Label ID="LblZoomIn" runat="server"></asp:Label> </div> &nbsp;  
<br />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<br />
<div style="width:100%">
<asp:GridView ID="GVMaternityMISZoom" runat="server" CssClass="content" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left"  CellPadding="1" >
<Columns>
<asp:BoundField DataField="DAY" HeaderText="Date" HeaderStyle-Width="10%" />
<asp:BoundField DataField="Total" HeaderText="Volume" HeaderStyle-Width="10%" />
<asp:BoundField DataField="LCS" HeaderText="#LCS" HeaderStyle-Width="10%" />
<asp:BoundField DataField="NORMALDEL" HeaderText="#Normal" HeaderStyle-Width="10%" />
<asp:BoundField DataField="reqamt" HeaderText="Bill Amt." HeaderStyle-Width="10%" />
<asp:BoundField DataField="appamt" HeaderText="App. Amt." HeaderStyle-Width="10%" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
</asp:GridView> 
</div>
</form>
</body>
</html>
