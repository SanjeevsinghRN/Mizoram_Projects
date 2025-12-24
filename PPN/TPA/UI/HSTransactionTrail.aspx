<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeFile="HSTransactionTrail.aspx.cs" ValidateRequest="false"
  MasterPageFile="~/PPN/MasterPages/HS/HS_Admin_User.master" Inherits="UI_GenTPAinbox" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="tpainbox" runat="server">
<script  language="javascript" type="text/javascript">
function validate()
{
    var name=document.getElementById('<%=txtname.ClientID %>').value.length;
    var	hospcode=document.getElementById('<%=DdlHospital.ClientID %>').value;
    var tpacode=document.getElementById('<%=ddltpa.ClientID %>').value;
    if((name<3)&&(hospcode=="0")&&(tpacode=="0"))
    {
        alert("Please Either select Hospital/TPA or Enter Patient Name !!");
        return false;
    }
}
</script> 
  <table style="width:100%;" class="content">
  <tr>
  <td class="contentbold" style="width:25%">
    Patient Name</td>
  <td style="width:25%">
    <input id="txtname" type="text" runat="server"   style="width: 98%" /> 
    </td>
    <td colspan="2" >
    <asp:ImageButton ID="ImageButton1" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../../../images/search.gif" OnClientClick="return validate();"></asp:ImageButton>  
     </td>       
  </tr>
  <tr>
  <td class="contentbold">
    Hospital
  </td>
  <td><asp:DropDownList ID="DdlHospital" runat="server" Width="98%"  CssClass="content"  >
    </asp:DropDownList>
    </td>
    <td class="contentbold" style="width:25%">
    Payer/TPA
  </td>
  <td style="width:25%">
  <asp:DropDownList ID="ddltpa" runat="server" Width="98%"  CssClass="content"  >  
    </asp:DropDownList>
    </td>  
  </tr>
  
  <tr>
  <td colspan="4" >
  <asp:Button ID="BtnPreAuth" runat="server" Text="Pre-Auth"  CssClass="formbutton" Width="140px" OnClick="BtnPreAuth_Click"/>
      &nbsp;
  
   <asp:Button ID="BtnClaims" runat="server" Text="Claims"  CssClass="formbutton" Width="140px" OnClick="BtnClaims_Click"/>
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
  <contenttemplate>
  <asp:Label ID="lbltotal" runat="server" CssClass="bluecontentbold"></asp:Label>
    <asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" EnableViewState="false"
    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
    CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20">
    <Columns>
    <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,type"
    DataNavigateUrlFormatString="~/CGHS/DetailedTrail.aspx?refno={0}&type={1}" Target="_blank"/>
    <asp:BoundField HeaderText="Patient" DataField="pr_name" />
    <asp:BoundField HeaderText="Hospital" DataField="hospname" />
    <asp:BoundField HeaderText="Payer/TPA" DataField="pr_tpa" />
    <asp:BoundField HeaderText="Requested By" DataField="userid" />
    <asp:BoundField HeaderText="Processed By" DataField="APPROVEDBY" />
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
