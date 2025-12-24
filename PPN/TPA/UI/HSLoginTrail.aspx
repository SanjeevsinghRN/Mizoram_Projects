

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/HS/HS_Admin_User.master"
  AutoEventWireup="true" CodeFile="~/PPN/TPA/UI/LoginTrail.aspx.cs" Inherits="PPN_Hospital_UI_LoginTrail"
  Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <table style="width: 800px">
  <tr>
  <td style="width: 800px" class="headerContent">
  Login Trail
  </td>
  </tr>
  <tr>
  <td class="content" style="width: 800px">
  <asp:GridView ID="GridView1" runat="server" CssClass="content" Width="794px"
  AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left"
 CellPadding="1">
  
  <Columns>
  <asp:BoundField DataField="logintime" HeaderText="Login Time" SortExpression="From" />
  <asp:BoundField DataField="logouttime" HeaderText="Logout Time" SortExpression="To" />
 <asp:BoundField DataField="duration" HeaderText="Duration" SortExpression="To" />
  </Columns>
  <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
  <AlternatingRowStyle BackColor="GhostWhite" />
  </asp:GridView>
  </td>
  </tr>
  
  </table>
  
</asp:Content>
