<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_FM_EFT_Data.aspx.cs" Inherits="OP_Payer_OP_FM_EFT_Data" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>OP EFT File Data </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<script language="javascript" type="text/javascript"></script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" autocomplete="off">
<div style="width:100%" class="headerContent">e-Payment Data for EFT File ID: <asp:Label ID="Lblmsg" runat="server" ></asp:Label> </div>
<asp:Label ID="LblEFTID_ProcessInfo" runat="server" CssClass="bluecontentbold" ></asp:Label><br />
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GridEftData" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" PageSize="25" >
<Columns>
<asp:BoundField DataField="refno" HeaderText="Claim Ref Id" SortExpression="refno" />
<asp:BoundField DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
<asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
<asp:BoundField DataField="tpazone" HeaderText="Zone" SortExpression="tpazone" />
<asp:BoundField DataField="pr_tpaid" HeaderText="Patient Payer Id" SortExpression="pr_tpaid"/>
<asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Staus"  />
<asp:BoundField DataField="BILLAMT" HeaderText="Bill Amt." SortExpression="BILLAMT"/>
<asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App Amt." SortExpression="CLAIMAPPAMOUNT" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
</asp:GridView>
</form>
</body>
</html>