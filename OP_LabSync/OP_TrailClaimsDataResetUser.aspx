<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_TrailClaimsDataResetUser.aspx.cs" Inherits="LabSync_OP_TrailClaimsDataResetUser"  EnableSessionState="ReadOnly"  EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title> MSHCS : Bill Print Trail </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<div style="width:100%;">
<div style="width:100%;" class="headerContent"> Claims Data Reset Audit Trail for 
<asp:Label ID="LblUserIdName" runat="server" ></asp:Label></div>
 <asp:GridView CssClass="content" ID="GVPrintTrail" runat="server" EnableViewState="false" AutoGenerateColumns="False" AllowPaging="false"
  RowHeaderColumn="HOSPITAL" Width="100%">
 <Columns> 
 <asp:BoundField DataField="REFNO" HeaderText="Ref ID" />
 <asp:BoundField DataField="RESETTYPE" HeaderText="Reset Type" />
 <asp:BoundField DataField="RESETDATE" HeaderText="Reset Time" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </div>
 </form>
</body>
</html>
