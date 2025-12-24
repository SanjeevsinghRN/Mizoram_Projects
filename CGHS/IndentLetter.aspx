<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IndentLetter.aspx.cs" Inherits="CGHS_IndentLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>MSHCS</title>
 <link rel="stylesheet" href="../../../Style.css" type="text/css" id="hConStyle"/>
</head>
<body ondragstart="return false" draggable="false" >
 <form id="form1" runat="server">
 <div>
 <table style="width: 781px;"  class="contentLetter">
 <tr>
 <td style="width: 5%;"></td>
  <td align="center" class="header" valign="bottom">
  <table class="contentLetter">
  <tr>
     <td   align="left" style="width:5%" ></td>
     <td align="center" style="width:90%" ><img alt="" src="" runat="server" id="logo" /></td>
     <td   align="left" style="width:5%" ></td>
 </tr>
  <tr >
  <td   align="left" style="width:5%" ></td>
 <td align="center" class="header" valign="bottom" style="width:90%" > <asp:Label ID="LblAuthHeader" runat="server"></asp:Label> </td >
 <td   align="left" style="width:5%" ></td>
 </tr>
 </table>
 </td>
 </tr>
 </table>
 </div>
 </form> 
</body>
</html>
