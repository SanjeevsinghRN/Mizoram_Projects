<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimRatio.aspx.cs" Inherits="CGHS_ClaimRation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Claim Ratio</title>
     <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%; text-align:center">
<tr >
<td style="height:500px; vertical-align:top;"> 
<div style="width:100%;" class="headerContent">Claims Ratio</div>
<br /><br /><br /><br /><br /><br />
&nbsp;<asp:Button ID="btnSearch" runat="server" Text="Download Excel" CssClass="formbutton" Width="135px" OnClick="btnDownloadExcel_Click"/>
<br /><br />
<%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>--%>
<div style="width:100%; text-align:center">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GridMemberClaims" runat="server" Width="80%" AutoGenerateColumns="False" 
AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GridMemberClaims_RowDataBound">
<Columns>
<asp:BoundField DataField="MEMB_DISTRICT" HeaderText="District" SortExpression="MEMB_DISTRICT" ItemStyle-HorizontalAlign="Left"/>
<asp:BoundField DataField="MEMB_COUNT" HeaderText="Member Count" SortExpression="MEMB_COUNT" ItemStyle-HorizontalAlign="right"/>
<asp:BoundField DataField="PREAUTH_COUNT" HeaderText="Preauth Count" SortExpression="PREAUTH_COUNT" ItemStyle-HorizontalAlign="right"/>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
</asp:GridView>
</div>
<%--</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnSearch" />
</Triggers>
</asp:UpdatePanel>--%>
</td>
</tr>
</table>
</form>
</body>
</html>
