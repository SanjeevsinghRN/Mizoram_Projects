<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_RefundHistory.aspx.cs" Inherits="Payer_FM_RefundHistory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Cashless Claims Refund Payment History </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />

</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%;">
<tr>
<td>
<div style="width:100%; text-align:center" class="headerContent"><asp:Label ID="LblHeader" runat="server" >Cashless Claims Refund Payment History</asp:Label>
</div> <br />

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVRefundData" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="netpayble"
 CaptionAlign="Left" AllowPaging="true" PageSize="50" >
 <Columns>
 <asp:BoundField DataField="hid" HeaderText="History Id" />
 <asp:BoundField DataField="netpayble" HeaderText="Net Paid Amt." SortExpression="netpayble" />
  <asp:BoundField DataField="refundedamt" HeaderText="Refunded Amt" SortExpression="refundedamt1" />
 <asp:BoundField DataField="refundconfrem" HeaderText="Confirmation Remarks" />
 <asp:BoundField DataField="refundconfby" HeaderText="Confirmed By" />
  <asp:BoundField DataField="refundconftime" HeaderText="Confirmation Time"  />
 <asp:BoundField DataField="REFUNDTSTATUS" HeaderText="Refund Status" SortExpression="STATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
 </asp:GridView> 
</td>
</tr>
</table>
</form>
</body>
</html>
