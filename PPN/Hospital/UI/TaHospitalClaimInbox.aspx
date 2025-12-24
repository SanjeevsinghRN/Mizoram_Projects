<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaHospitalClaimInbox.aspx.cs" MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master" EnableEventValidation="false" 
    Inherits="PPN_Hospital_UI_TaHospitalClaimInbox" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="ClaimsInbox" runat="server">
 <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
    function onUpdating() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
     pnlPopup.style.display = '';
     var x = 400;
     var y = 140;
     Sys.UI.DomElement.setLocation(pnlPopup, x, y);
 }
 function onUpdated() {
     var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
     pnlPopup.style.display = 'none';
 }
 function Validatesearch() {
     var IsValid = false;
     if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 6) {
         IsValid = true;
     }
     if (document.getElementById('<%=txtname.ClientID%>').value.length > 2) {
         IsValid = true;
     }
     if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select Claims Status') {
         IsValid = true;
     }
     if (!IsValid) {
         alert("Please Enter correct value/Minimum 7 characters for search");
     }

     if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
     }
     if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
     }
     return IsValid;
 }
 </script>
 
 <table width="100%" class="content">
 <tr>
 <td colspan="4" class="gridheader">
 Claims Inbox
 </td>
 </tr>
 <tr>
 <td class="contentbold" style="width:25%">
 Ref No</td>
 <td style="width:25%">
 <input id="txtRefNo" type="text" runat="server" style="width:98%" /></td>
 <td style="width:25%" class="contentbold">Name
 </td>
 <td style="width:25%"><input id="txtname" type="text" runat="server" style="width:98%" />
 <asp:Label ID="lbltotal" runat="server" Visible="False" ></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentbold" >
 Payer/TPA</td>
 <td >
 <asp:DropDownList ID="ddltpa" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList></td>
 <td class="contentbold" ><asp:Label ID="Label6" runat="server" >Status</asp:Label></td>
<td ><asp:DropDownList ID="statusDDL" runat="server" Width="100%" CssClass="content"></asp:DropDownList></td> 
 </tr>
 <tr>
 <td colspan="3" >
 <asp:Button ID="BTNunsub" runat="server" Text="UnSubmitted" CssClass="formbutton" OnClick="BTNunsub_Click" />&nbsp;&nbsp;
 
 <asp:Button ID="BTNsub" runat="server" Text="Submitted" CssClass="formbutton" OnClick="BTNsub_Click" />&nbsp;&nbsp;
 
 <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" OnClick="BTNUnProcessed_Click" />&nbsp;&nbsp;
 
 <asp:Button ID="BTNProcessed" runat="server" Text="Processed" CssClass="formbutton" OnClick="BTNProcessed_Click" /></td>
 <td>
      <asp:ImageButton ID="BTNsearch" runat="server" ImageUrl="../../../images/search.gif" OnClick="BTNsearch_Click" OnClientClick="return Validatesearch();" ></asp:ImageButton>
 </td> 
 </tr>
 <tr>
 <td colspan="4">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 
 <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" DataSourceID="ObjectDataSource1" OnRowDataBound="dgrdsearch_RowDataBound"
 AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20" >
 <Columns>
 <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
 DataNavigateUrlFormatString="ClaimsRedirect.aspx?refno={0}" SortExpression="refno" />
 <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
 <asp:BoundField HeaderText="Payer" DataField="pr_tpa" SortExpression="pr_tpa" />
 <asp:BoundField HeaderText="Submit Time" DataField="CLAIMSUBTIME" SortExpression="dateorder" />
 <asp:BoundField HeaderText="Process Time" DataField="CLAIMPROTIME" SortExpression="ClaimProcesTime" />
 <asp:BoundField HeaderText="Claim Status" DataField="CLAIMSTATUS" SortExpression="CLAIMSTATUS"/>
 <asp:BoundField HeaderText="App Amt" DataField="claimappamount" SortExpression="claimappamount" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 </asp:GridView>
 </contenttemplate> 
 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BTNunsub" />
<asp:AsyncPostBackTrigger ControlID="BTNsub" />
<asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
<asp:AsyncPostBackTrigger ControlID="BTNSearch" />
<asp:AsyncPostBackTrigger ControlID="BTNProcessed" />

</Triggers> 
 
</asp:UpdatePanel> 

<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../../../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td>
 </tr>
 </table>
 
</asp:Content>

