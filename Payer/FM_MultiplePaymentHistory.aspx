<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_MultiplePaymentHistory.aspx.cs" Inherits="Payer_MemberClaim" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Cashless Claims Multiple/Advance Payment History </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />

</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%;">
<tr>
<td>
<div style="width:100%; text-align:center" class="headerContent"><asp:Label ID="LblHeader" runat="server" >Cashless Claims Multiple Payment History</asp:Label>
</div> <br />

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVEftData" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="HID" HeaderText="History Id" SortExpression="HID" /> 
 <asp:BoundField DataField="PAYABLEAMT" HeaderText=" Pay Amt." SortExpression="PAYABLEAMT" />   
  <asp:BoundField DataField="ST" HeaderText="ST" SortExpression="ST"/>
 <asp:BoundField DataField="TDS" HeaderText="TDS" SortExpression="TDS" />
  <asp:BoundField DataField="NETPAYBLE" HeaderText="Net Payable" SortExpression="NETPAYBLE" />
 <asp:BoundField DataField="PAYMENTSTATUS" HeaderText="Payment Status" SortExpression="PAYMENTSTATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:HyperLinkField DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}" Target="_blank" SortExpression="EFTFILEID" /> 
<asp:BoundField DataField="EFTREFID" HeaderText="Bank EFT Id" SortExpression="EFTREFID"/>
 <asp:BoundField DataField="CREATIONTIME" HeaderText="Excel Creation Time" SortExpression="CREATIONTIME" />
 <asp:BoundField DataField="CREATEDBY" HeaderText="Created By" />
 <asp:BoundField DataField="CONFIRMTIME" HeaderText="Confirmation Time" />
 <asp:BoundField DataField="CONFIRMBY" HeaderText="Confirmed By"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
  
</td>
</tr>
</table>
</form>
</body>
</html>
