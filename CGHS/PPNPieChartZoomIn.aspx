<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PPNPieChartZoomIn.aspx.cs" Inherits="CGHS_PPNPieChartZoomIn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>HSReport Pie-Histogram Page</title>
    <link rel="stylesheet" href="../stylehcon.css" type="text/css" />	
	<script type="text/javascript" language ="Javascript" src="../FusionCharts/FusionCharts.js"></script>
</head>
<body ondragstart="return false" draggable="false" style="text-align:center">
    <asp:Label ID="Label1" runat="server" Width="124px" Visible="false" ></asp:Label>
    <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold"></asp:Label>
    <center id="chart1" runat="server">
<%=CreateChart()%>
</center>
</body>
</html>
