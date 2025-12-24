<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsMetaDataKeywordsPharmacy.aspx.cs" Inherits="LabSync_ClaimsMetaDataKeywordsPharmacy" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>remedinet.com: Claims MetaData Extraction </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
</head>
<body ondragstart="return false" draggable="false">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div style="width:100%;" class="headerContent">
 Claims File MetaData (Keywords and Pharmacy) Extraction 
 <asp:Label ID="LblPreAuthClaim" runat="server"></asp:Label>
 </div>
 
 <table style="width:100%;" class="contents" >
 <tr class="gridheader1">
 <td>Keyword Metadata</td>
 </tr>
 <tr>
 <td>
 <asp:GridView CssClass="content" ID="GVKeyword" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 
 <asp:BoundField DataField="KEYWORD_ID" HeaderText="MetaData ID" />
 <asp:BoundField DataField="KEYWORD" HeaderText="MetaData Keyword" />
 <asp:BoundField DataField="OCCURENCE" HeaderText="#Occurence" />
 <asp:BoundField DataField="PAGE_NUMBER" HeaderText="Page#/Line#" />
 <asp:BoundField DataField="CONFIDENCE" HeaderText="Confidence Interval" />
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
 
 <tr class="gridheader1">
 <td>Pharmacy Metadata</td>
 </tr>
 <tr>
 <td>
 <asp:GridView CssClass="content" ID="GVPharmacy" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="AID" HeaderText="Pharmacy ID" />
 <asp:BoundField DataField="ANAME" HeaderText="Pharmacy Item" />
 <asp:BoundField DataField="QTY" HeaderText="Quantity" />
 <asp:BoundField DataField="PRICE" HeaderText="Cost Price" />
 <asp:BoundField DataField="LISTPRICE" HeaderText="List Price" />
 <asp:BoundField DataField="GAP" HeaderText="GAP" />
 <asp:BoundField DataField="PAGE_NUMBER" HeaderText="Page#/Line#" />
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>

 </table>
 </form>
</body>
</html>
