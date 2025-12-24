<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CourierConsignment.aspx.cs" Inherits="LabSync_CourierConsignment"  EnableViewState="false"  EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 <title> Courier Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <table style="width:100%">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent">
 Consignment Data for <asp:Label ID="LblConsignmentNo_Courier_SentTo" runat="server"></asp:Label> 
 </div>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridApplicant" runat="server" Width="100%" EnableViewState="false"
 AutoGenerateColumns="False" AllowSorting="false" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" RowStyle-HorizontalAlign="Left" >
 <Columns>
 <asp:BoundField HeaderText="Date" DataField="courierdate2" />
 <asp:BoundField HeaderText="Serving Station" DataField="serv_station" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" />
 <asp:BoundField DataField="Entryby" HeaderText="Updated By" />
 <asp:BoundField DataField="entryon1" HeaderText="Update Time" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
 </table>
 </form>
</body>
</html>
