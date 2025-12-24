<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="TPAPackageTemplate.aspx.cs" Inherits="PPN_TPA_UI_TPAEFT" EnableSessionState="ReadOnly" %>
<%@ Register TagPrefix="cc1" Namespace="BunnyBear" Assembly="msgBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script language="javascript" type="text/javascript">
 function Validateinfo()
 {
 
if(document.getElementById('<%=FileUpload1.ClientID %>').value.length<5)
 {
    alert("Please Select a Valid Excel File !!");
    return false;
 } 
  var regexpr=/(.XLS|.CSV|.xls|.csv)$/; 
  if(document.getElementById("<%=FileUpload1.ClientID%>").value.length>3)
{
 if(document.getElementById("<%=FileUpload1.ClientID%>").value.search(regexpr)==-1) 
 {  
 alert("Only xls or csv Files are Allowed to Upload !!"); 
 return false;
 }
 }
 }
 function HIDEBTN()
{ 
if(document.getElementById('<%=GridViewUploadPaymentFileListing.ClientID %>'))
{
 document.getElementById("<%=btnDOwnload.ClientID%>").style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=btnDOwnload.ClientID%>').style.visibility='visible'",10000) 
 }
 else
 {
 alert("Please View The Package Template First !!");
 return false;
 }
}
 
 </script>
<table style="width:100%">

 <tr>
 <td  class="gridheader" colspan="2" >
 Upload New Package Excel Template
 </td>
 </tr>
 <tr>
 <td  class="bluecontentbold" style="width:35%">
 Upload Package Rate Template Excel File</td>
 <td class="content">
 <asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;&nbsp;<asp:Button ID="UploadBTN" runat="server" Text="Upload" OnClick="UploadBTN_Click" CssClass="formbutton" OnClientClick="return Validateinfo();"/> 
 &nbsp;&nbsp;<asp:Button ID="btnDOwnload" runat="server" Text="Download Excel" OnClick="btnDOwnload_Click" CssClass="formbutton" OnClientClick="return HIDEBTN();"/>
 </td> 
 </tr>
 <tr>
 <td colspan="2">
 <asp:Button ID="View_template" runat="server" Text="View Template" CssClass="formbutton" OnClick="View_template_Click"/>
 </td>
 </tr>
 
 <tr>
<td colspan="2">
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label><cc1:msgBox id="MsgBox1" runat="server" ></cc1:msgBox>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:GridView ID="GridViewUploadPaymentFileListing" runat="server" 
 AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
 CssClass="content" HorizontalAlign="Left" Width="100%">
 <Columns> 
 <asp:BoundField DataField="procedure_description" HeaderText="Name Of Investigation / Treatment Procedure" /> 
 </Columns>
 <HeaderStyle CssClass="gridheaders" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
<Triggers>
 <asp:AsyncPostBackTrigger ControlID="View_template" />
</Triggers> 
 </asp:UpdatePanel>
</td> </tr>

</table>
</asp:Content>

