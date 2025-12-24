<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TransactionTrail.aspx.cs"
 MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master" EnableEventValidation="false"
 Inherits="UI_Preauthinbox" Title="MSHCS"%>

 
<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="inbox" runat="server">
<script  language="javascript" type="text/javascript">
function validate()
{
    var name=document.getElementById('<%=txtname.ClientID %>').value.length;    
    var tpacode=document.getElementById('<%=ddltpa.ClientID %>').value;
    
    if((name<3)&&(tpacode=="0"))
    {
        alert("Please Either select TPA or Enter Patient Name !!");
        return false;
    }
}
</script>
 <table style="width:100%;" class="content">
 <tr >
 <td class="contentbold" style="width:25%">
 Patient Name</td>
 <td  style="width:75%">
 <input  id="txtname" type="text" runat="server"  style="width: 48%;" maxlength="100" />
 &nbsp;<asp:ImageButton ID="ImageButton1" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../../../images/search.gif"  OnClientClick="return validate();"></asp:ImageButton></td>
 
 </tr>
 <tr>
 <td  class="contentbold" >
 Payer/TPA</td>
 <td >
 <asp:DropDownList ID="ddltpa" runat="server" Width="48%" CssClass="content">
 </asp:DropDownList></td> 
 </tr>
 
 <tr>
  <td colspan="2">
<asp:Button ID="BtnPreAuth" runat="server" Text="Pre-Auth"  CssClass="formbutton" Width="140px" OnClick="BtnPreAuth_Click"/>
  <asp:Button ID="BtnClaims" runat="server" Text="Claims"  CssClass="formbutton" Width="140px" OnClick="BtnClaims_Click"/>
   
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="lbltotal" runat="server"  CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%"  EnableViewState="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
 AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" PageSize="20">
 <Columns>
  <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,type"
 DataNavigateUrlFormatString="~/CGHS/DetailedTrail.aspx?refno={0}&type={1}" Target="_blank"/>
  <asp:BoundField HeaderText="Patient" DataField="pr_name" />
  <asp:BoundField HeaderText="Payer/TPA" DataField="tpaname" />
  <asp:BoundField HeaderText="Requested By" DataField="userid" /> 
  <asp:BoundField HeaderText="Processed By" DataField="approvedby"  Visible="false"  />
  <asp:BoundField HeaderText="Status" DataField="status" />
  <asp:BoundField HeaderText="App Amt" DataField="APPAMOUNT" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left"  />
 <AlternatingRowStyle BackColor="GhostWhite" />
 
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
