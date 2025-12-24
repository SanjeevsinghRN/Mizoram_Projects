
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HSClaimInbox.aspx.cs" MasterPageFile ="~/PPN/MasterPages/HS/HS_Admin_User.master" EnableEventValidation="false"
 Inherits="PPN_Hospital_UI_HospitalClaimInbox" Title="MSHCS"%>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="ClaimsInbox" runat="server">
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';  
 var x=400;
 var y=140;  
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 
</script>
<script language="javascript" type="text/javascript"> 
function EnterClick()
{ 
var btn = document.getElementById('<%=BTNsearch.ClientID %>'); 
 if (event.keyCode == 13) 
 { 
 event.returnValue=false; 
 btn.click(); 
 } 
} 

function validateFields()
{
  var hospital=document.getElementById('<%=TxtHospital.ClientID%>').value;
  var hospital1=document.getElementById('<%=Txthospcode.ClientID%>').value;
  if(hospital !='Enter Hospital Name')
  {
  if((hospital.length > 1) && (hospital1.length < 3))
  {
 alert("Enter a Valid Hospital Name !!");
 document.getElementById('<%=TxtHospital.ClientID%>').value="";
 document.getElementById('<%=TxtHospital.ClientID%>').focus();
 document.getElementById('<%=Txthospcode.ClientID%>').value="";
  return false;
  }  
  }
}
function HospSelected(source, eventArgs ) 
{
document.getElementById('<%=Txthospcode.ClientID%>').value=eventArgs.get_value();
}
function Clearhospitalcode(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
 if(keyCode != 13)
{
  document.getElementById('<%=Txthospcode.ClientID%>').value="";
}
}
function ValidateHospcode()
{
var hospital=document.getElementById('<%=TxtHospital.ClientID%>').value;
if(hospital =='Enter Hospital Name' ||hospital.length<1)
{   
 document.getElementById('<%=Txthospcode.ClientID%>').value="";
}
}
</script>
 
 <table width="100%" class="content" >
 <tr  class="gridheader">
 <td colspan="4">
 Claims
 </td>
 </tr>
 <tr>
 <td style="width:25%" class="contentbold" >
 Name</td>
 <td style="width:25%" >
 <input id="txtname" type="text" runat="server" style="width:98%" onkeypress="EnterClick();" /></td>
 <td style="width:25%" >
 <asp:ImageButton ID="BTNsearch" runat="server" ImageUrl="../../../images/search.gif" OnClientClick="return validateFields();" OnClick="BTNsearch_Click1"></asp:ImageButton></td>
 <td style="width:25%"  >
 <asp:Label ID="lbltotal" runat="server" Visible="False" ></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentbold" >
 Hospital</td>
 <td >
 <asp:TextBox ID="TxtHospital" runat="server" Width="98%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListHospital" ServicePath="HospitalAutoComplete.asmx" OnClientItemSelected ="HospSelected" TargetControlID="TxtHospital"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="Txthospcode" />
 </td>
 <td class="contentbold">
 Payer</td>
 <td >
 <asp:DropDownList ID="ddltpa" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList></td>
 
 </tr>
 <tr>
 
 <td colspan="4">
 <asp:Button ID="BTNsub" runat="server" Text="Submitted" CssClass="formbutton" OnClick="BTNsub_Click" />&nbsp;
 &nbsp;
 <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" OnClick="BTNUnProcessed_Click" />&nbsp; &nbsp;
 
 <asp:Button ID="BTNProcessed" runat="server" Text="Processed" CssClass="formbutton" OnClick="BTNProcessed_Click" /><br />
 <asp:Label ID="lblmsg" runat="server"></asp:Label>
 </td>
 
 </tr>
 <tr>
 <td colspan="4">
  
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" 
 AllowPaging="True" PageSize="20" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" HorizontalAlign="Left" >
 <Columns>
 <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
 DataNavigateUrlFormatString="~/CGHS/ClaimHistory.aspx?refno={0}&amp;historyid=1" SortExpression="refno" />
 <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
 <asp:BoundField HeaderText="Hospital" DataField="hospname" SortExpression="hospname" />
 <asp:BoundField DataField="pr_tpa" HeaderText="Payer" SortExpression="pr_tpa" />
 <asp:BoundField HeaderText="Submit Time" DataField="CLAIMSUBTIME" SortExpression="dateorder" />
 <asp:BoundField HeaderText="Process Time" DataField="CLAIMPROTIME" SortExpression="CLAIMPROCESSTIME" />
 <asp:BoundField HeaderText="Claim Status" DataField="CLAIMSTATUS" SortExpression="CLAIMSTATUS" />
 <asp:BoundField HeaderText="App Amt." DataField="claimappamount" SortExpression="claimappamount" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />

 </asp:GridView>
 </contenttemplate>
 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" />
 <asp:AsyncPostBackTrigger ControlID="BTNprocessed" />
 <asp:AsyncPostBackTrigger ControlID="BTNsub" />
 <asp:AsyncPostBackTrigger ControlID="BTNsearch" />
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
