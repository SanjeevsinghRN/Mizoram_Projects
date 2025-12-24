<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeFile="TransactionTrail.aspx.cs"
  MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="UI_GenTPAinbox" Title="MSHCS"%>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="tpainbox" runat="server">
 <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script  language="javascript" type="text/javascript">
function validate()
{
if(document.getElementById('<%=txtname.ClientID%>').value.length>1)
{
 return validateSearchinput(document.getElementById("<%=txtname.ClientID%>"));
}
}
</script>
 
  <table style="width:100%;" class="content">
  <tr>
  <td class="contentbold" style="width:12%">
    Name</td>
  <td>
    <input id="txtname" type="text" runat="server"   style="width: 200px" /> &nbsp;
    <asp:ImageButton ID="ImageButton1" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../../../images/search.gif" OnClientClick="return validate();"></asp:ImageButton>
     </td>  
      <td></td>
  </tr>
  <tr>
  <td class="contentbold">
    Hospital
  </td>
  <td>
    <asp:DropDownList ID="ddltpa" runat="server" Width="200px"  CssClass="content"  >
    </asp:DropDownList> 
    </td>
    <td align="right">  
    <asp:Button ID="Button1" runat="server" Text="Download EXCEL"  CssClass="formbutton" Width="140px" OnClick="Button1_Click" />
</td>
      
  </tr>
  <tr>
  <td>
<asp:Button ID="BtnPreAuth" runat="server" Text="Pre-Auth"  CssClass="formbutton" Width="140px" OnClick="BtnPreAuth_Click"/>
  </td>
  <td></td>
   <td align="right">
     <asp:Button ID="BtnClaims" runat="server" Text="Claims"  CssClass="formbutton" Width="140px" OnClick="BtnClaims_Click"/>
  </td>
  </tr>
  <tr>
  <td colspan="3" >
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
  <contenttemplate>
  <asp:Label ID="lbltotal" runat="server" CssClass="bluecontentbold"></asp:Label>
    <asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" EnableViewState="false"
    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
    CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20">
    <Columns>
    <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,type"
    DataNavigateUrlFormatString="~/CGHS/DetailedTrail.aspx?refno={0}&type={1}" Target="_blank"/>
    <asp:BoundField HeaderText="Patient Name" DataField="pr_name" />
    <asp:BoundField HeaderText="Hospital" DataField="hospname" />
    <asp:BoundField HeaderText="Requested By" DataField="userid" />
    <asp:BoundField HeaderText="Approved By" DataField="APPROVEDBY" />
    <asp:BoundField HeaderText="Status" DataField="status" />
    </Columns>
    <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
    <AlternatingRowStyle  BackColor="GhostWhite" />   
    </asp:GridView>    
  </contenttemplate>
<Triggers>
  <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
  <asp:AsyncPostBackTrigger ControlID="BtnPreAuth" />
  <asp:AsyncPostBackTrigger ControlID="BtnClaims" />
</Triggers> 

  </asp:UpdatePanel> 
    
  </td>
  </tr>
  </table>
 
  
</asp:Content>
