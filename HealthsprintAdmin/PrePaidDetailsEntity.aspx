<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrePaidDetailsEntity.aspx.cs" Inherits="hConnect_PrePaidDetailsEntity" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> MSHCS : Pre-Paid Subscription Management </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server">
<div style="width:99%; padding:10px" class="content">
 <div style="width:100%;" class="headerContent"> Pre-Paid Subscription Management for Entity: <asp:Label ID="LblEntity_Platform" runat="server"></asp:Label> </div>
 <asp:GridView CssClass="content" ID="GVServModel" runat="server" EnableViewState="false" AutoGenerateColumns="False" 
 Width="100%">
 <Columns>
 <asp:BoundField DataField="STARTDATE" HeaderText="Start Date" />
 <asp:BoundField DataField="ENDDATE" HeaderText="End Date" />
 <asp:BoundField DataField="CASEVOLUME" HeaderText="Case Volume" />
 <asp:BoundField DataField="PRICE" HeaderText="Price" />
 <asp:BoundField DataField="CREATEDON" HeaderText="Created On" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>  
 </div>
 </form>
</body>
</html>
