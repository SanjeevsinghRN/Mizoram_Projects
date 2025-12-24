<%@ Page Language="C#" AutoEventWireup="true" CodeFile="hConImageLogo.aspx.cs" Inherits="hConnect_hConImageLogo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>hConnect: Manage Provider Logos </title>
 <link rel="stylesheet" href="../stylehcon.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Update Image Logos of Entities
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;"> 
 <tr>
 <td style="width:25%" class="contentbold">
 Entity Name</td>
 <td style="width:75%" >
 <asp:Label ID="LblEntityname" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Image Logo Location</td>
 <td >
 <asp:TextBox ID="TxtLogoLoc" runat="server" Width="400px" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Style Sheet (.CSS)</td>
 <td >
 <asp:TextBox ID="TxtStyleSheet" runat="server" Width="400px" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity InnerBan Image </td>
 <td >
 <asp:TextBox ID="TxtInnerBan" runat="server" Width="400px" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="2"> 
 <asp:Button ID="BTNUpdate" runat="server" Text="Update" CssClass="formbutton" OnClick="BTNUpdate_Click"/>
 </td>
 </tr>
 </table> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridAdWords" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 
 </tr>
 
 
 <tr>
 <td > 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView CssClass="content" ID="GridAdWords" runat="server" Width="100%" AllowPaging="true" PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="entitycode,entitytype" OnSelectedIndexChanged="GridAdWords_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME"/>
 <asp:BoundField DataField="LOGO" HeaderText="Entity Image Logo"  SortExpression="LOGO">
 </asp:BoundField>
 <asp:BoundField DataField="STYLESHEET" HeaderText="Entity Style Sheet"  SortExpression="STYLESHEET"/>
 <asp:BoundField DataField="INNERBAN" HeaderText="Entity InnerBan Image"  SortExpression="INNERBAN"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 
 </form>
</body>
</html>
