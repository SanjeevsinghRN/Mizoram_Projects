<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/HS/HS_Master_Gen.master" AutoEventWireup="true" CodeFile="iSprint_sitemap.aspx.cs" Inherits="iSprint_sitemap"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<form action="iSprint_sitemap.aspx" id="form1" runat="server" >
<div align="left">
    <asp:SiteMapDataSource ID="SiteMapDataSource1" runat="server" />
    <asp:Menu ID="Menu1" runat="server" DataSourceID="SiteMapDataSource1" BackColor="#E3EAEB" DynamicHorizontalOffset="2" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#666666" StaticSubMenuIndent="10px">
        <StaticMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" />
        <DynamicHoverStyle BackColor="Transparent" ForeColor="MediumOrchid" />
        <DynamicMenuStyle BackColor="#E3EAEB" />
        <DynamicItemTemplate>
            <%# Eval("Text") %>
        </DynamicItemTemplate>
        <StaticSelectedStyle BackColor="#1C5E55" />
        <DynamicSelectedStyle BackColor="#1C5E55" />
        <DynamicMenuItemStyle HorizontalPadding="5px" VerticalPadding="2px" />
        <StaticHoverStyle BackColor="Transparent" ForeColor="MediumOrchid" />
    </asp:Menu>
    
    <asp:TreeView ID="TreeView1" runat="server" DataSourceID="SiteMapDataSource1" ImageSet="Arrows" ForeColor="Transparent" >
        <ParentNodeStyle Font-Bold="False" />
        <HoverNodeStyle Font-Underline="True" ForeColor="MediumOrchid" />
        <SelectedNodeStyle Font-Underline="True" ForeColor="#5555DD" HorizontalPadding="0px"
            VerticalPadding="0px" />
        <NodeStyle Font-Names="Verdana" Font-Size="10pt" ForeColor="Blue" HorizontalPadding="5px"
            NodeSpacing="0px" VerticalPadding="0px" />
    </asp:TreeView>
   </div>
   
    </form>
</asp:Content>

