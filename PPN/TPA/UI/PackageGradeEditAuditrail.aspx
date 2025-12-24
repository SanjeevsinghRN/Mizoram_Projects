<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PackageGradeEditAuditrail.aspx.cs" Inherits="PPN_TPA_UI_PackageGradeEditAuditrail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Package Grade Value Edit Audit Trail</title>
    <link rel="stylesheet" href="" type="text/css" runat="server" id="hConStyle" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" />
<link rel="stylesheet" href="../../../Stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
    &nbsp;<table style="width:100%">
<tr class="headerContent">
<td   style="width:35%" >
    Package Grade Value Edit Audit Trail
</td>
</tr>
<tr>
<td style="width:100%">
<asp:GridView id="GVPackageEdit" runat="server"  
 Width="100%" HorizontalAlign="Left" CssClass="content" CaptionAlign="Left" AutoGenerateColumns="False" 
 AlternatingRowStyle-BackColor="GhostWhite" >
<Columns> 
<asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Package Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" ></asp:BoundField> 
<asp:BoundField DataField="PKG_CATEGORY" HeaderText="Category" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" ></asp:BoundField> 
<asp:BoundField DataField="A1" HeaderText="A1" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A2" HeaderText="A2" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A3" HeaderText="A3" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A4" HeaderText="A4" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A5" HeaderText="A5" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A6" HeaderText="A6" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="S1" HeaderText="S1" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="S2" HeaderText="S2" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A1 + 10%" HeaderText="A1 + 10%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="A1 + 20%" HeaderText="A1 + 20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> <%--
<asp:BoundField DataField="K" HeaderText="K" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="L" HeaderText="L" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="M" HeaderText="M" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 
<asp:BoundField DataField="N" HeaderText="N" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ></asp:BoundField> 
<asp:BoundField DataField="O" HeaderText="O" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> --%>
<asp:BoundField DataField="CREATEDBY" HeaderText="Updated By" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ></asp:BoundField> 
<asp:BoundField DataField="CREATEDON" HeaderText="Updated On" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"></asp:BoundField> 

</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"  />
<AlternatingRowStyle BackColor="GhostWhite"  />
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
