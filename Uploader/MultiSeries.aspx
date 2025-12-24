<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MultiSeries.aspx.cs" Inherits="MultiSeries" %>

<html  xmlns="http://www.w3.org/1999/xhtml" >
<head>
	<title>HISTOGRAM</title>	
	<link rel="stylesheet" href="../stylehcon.css" type="text/css" />	
	<script type="text/javascript" language ="Javascript" src="../FusionCharts/FusionCharts.js"></script>
	</head>
<body ondragstart="return false" draggable="false" style="text-align:center">
    <asp:Label ID="Label1" runat="server" Text="Label" Width="124px" CssClass="bluecontentbold"></asp:Label>&nbsp;
    <asp:Label ID="Label2" runat="server" Text="Label" Visible="false"></asp:Label>
    <asp:Label ID="Label3" runat="server" Text="Label" Visible="false"></asp:Label>

<%=CreateChart()%>

</body>
</html>


