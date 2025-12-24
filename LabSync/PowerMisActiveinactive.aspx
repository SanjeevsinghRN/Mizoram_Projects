<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PowerMisActiveinactive.aspx.cs" Inherits="LabSync_PowerMisActiveinactive" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Entity wise Active-Inactive Users Page</title>
    <script type="text/javascript" language ="Javascript" src="../FusionCharts/FusionCharts.js"></script>
</head>
<body ondragstart="return false" draggable="false" style="text-align:center">
 <b style="color:#7e9fff"><asp:Label ID="Label2" runat="server"></asp:Label> </b>
    <center id="chart1" runat="server">
<%=activeinactiveChart()%>
</center>
</body>
</html>
