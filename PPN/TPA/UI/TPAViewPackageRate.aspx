<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master"  EnableViewState="false" AutoEventWireup="true" CodeFile="TPAViewPackageRate.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT"  EnableSessionState="ReadOnly" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 

<table width="100%" >
  <tr>
  <td class="gridheader" >
  Package Rates for Provider:
  <asp:Label ID="LblPayerName" runat="server"></asp:Label></td>
  </tr>
  <tr>
 <td align="center">
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50" ></asp:TextBox>&nbsp;<asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="BtnSearch_Click" />
 </td>
 </tr>
 
  </table>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
   <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"  ></asp:Label>
  <asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" 
  AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left" 
  CssClass="content" HorizontalAlign="Left"   Width="100%" DataKeyNames="procedurecode" OnRowDataBound="GridViewUploadPaymentFileListing_RowDataBound" 
  AllowPaging="true" OnPageIndexChanging="GridViewUploadPaymentFileListing_PageIndexChanging" PageSize="20">
  <Columns>
  
  <asp:BoundField DataField="procedure_description" HeaderText="Name Of Investigation / Treatment Procedure" >
  </asp:BoundField>
  <asp:BoundField DataField="Rate_GeneralWard" HeaderText="Package Rate (General Ward)" />
  <asp:BoundField DataField="Rate_SemiPvt" HeaderText="Package Rate  (Semi-Private)" />
  <asp:BoundField DataField="Rate_Pvt" HeaderText="Package Rate (Private)" />
 
  
  </Columns>
 
  <HeaderStyle CssClass="gridheaders" HorizontalAlign="Left" />
  <AlternatingRowStyle BackColor="GhostWhite" />
  </asp:GridView>
</contenttemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
</Triggers> 
</asp:UpdatePanel> 

</asp:Content>

