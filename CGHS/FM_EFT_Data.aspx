<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_EFT_Data.aspx.cs" Inherits="Payer_FM_EFT_Data" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>EFT File Data </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
   <div style="width:100%" class="headerContent">e-Payment Data for EFT File ID: <asp:Label ID="Lblmsg" runat="server" ></asp:Label> </div>
     <asp:Label ID="LblEFTID_ProcessInfo" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="GridEftData" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" PageSize="25" >
 <Columns>
 <asp:BoundField DataField="refno" HeaderText="Claim Ref Id" SortExpression="refno" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
 <asp:BoundField DataField="CURRENT_STATUS" HeaderText="Bill Staus"  />
 <asp:BoundField DataField="TOTALAMT" HeaderText="Bill Amt." SortExpression="TOTALAMT"/>
 <asp:BoundField DataField="APPROVED_AMOUNT" HeaderText="App Amt." SortExpression="APPROVED_AMOUNT" /> 
  </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
    </form>
</body>
</html>
