<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Payer_Package_AudiTrail.aspx.cs" Inherits="PPN_TPA_UI_Payer_Package_AudiTrail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Payer-Package Upload Audit Trail</title>
    <link rel="stylesheet" href="" type="text/css" runat="server" id="hConStyle" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" />
<link rel="stylesheet" href="../../../Stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server"  autocomplete="off">
    &nbsp;<table style="width:100%">
<tr class="headerContent">
<td   style="width:35%" >
    Upload Package Upload Audit Trail
</td>
</tr>
<tr>
<td style="width:100%">
<asp:GridView ID="GVPackageTrail" runat="server" 
AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left" Width="100%" OnRowCommand="GVPackageTrail_RowCommand">
<Columns> 
<asp:BoundField DataField="FILENAME" HeaderText="Uploaded File name" /> 
<asp:BoundField DataField="UPLOADTIME" HeaderText="Uploaded On" /> 
<asp:BoundField DataField="UPLOADEDBY" HeaderText="Uploaded By" /> 
<asp:TemplateField HeaderText="Download" HeaderStyle-Width="10%"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("FILENAME")%>' Text="Download" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr >
<td align="center"><asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label><br /><br /></td>
</tr>
</table>
</form>
</body>
</html>
