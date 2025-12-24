<%@ Page Title="" Language="C#" MasterPageFile="~/Payer/HS_Enrollment_Data.master" AutoEventWireup="true" CodeFile="PayerMemberSearch_Letter.aspx.cs" Inherits="Payer_PayerMemberSearch_Letter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>


 <script language="javascript" type="text/javascript">     
 
     function validateAdvSeachControl() {

     var IsValid = true;
     <%--if (document.getElementById('<%=ddlDistrict.ClientID%>').value == '0') {
         alert("Please Select District");
         IsValid = false;
     }
     else if (document.getElementById('<%=ddlTaluk.ClientID%>').value == '0') {
         alert("Please Select Taluk");
         IsValid = false;
     }
     else if (document.getElementById('<%=ddlVillage.ClientID%>').value == '0') {
         alert("Please Select Village");
         IsValid = false;
     }
     else {
         IsValid = true;
     }--%>

     if (IsValid && document.getElementById('<%=txtURN.ClientID %>').value.length > 0 && document.getElementById('<%=txtURN.ClientID %>').value.length != 22) {
         alert("Please Enter URN (22 digit)");
         IsValid = false;
     }

     if (IsValid && document.getElementById('txtURN').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtURN.ClientID%>").value, "URN");
     }

     if (IsValid && document.getElementById('<%=txtRationCard.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCard.ClientID%>").value, "Member Photo ID Card");
     }

     if (IsValid && document.getElementById('txtRationCard').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCard.ClientID%>").value, "RationCard");
     }

     if (IsValid && document.getElementById('txtName').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtName.ClientID%>").value, "Name");
     }

     if (IsValid && document.getElementById('<%=txtMobile.ClientID %>').value.length > 0 && document.getElementById('<%=txtMobile.ClientID %>').value.length != 10) {
         alert("Please Enter Mobile (10 digit)");
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtMobile.ClientID%>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=txtMobile.ClientID%>").value, "Mobile No");
     }

     if (IsValid && document.getElementById('<%=txtPincode.ClientID %>').value.length > 0 && document.getElementById('<%=txtPincode.ClientID %>').value.length != 6) {
         alert("Please Enter Pincode (6 digit)");
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtPincode.ClientID%>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=txtPincode.ClientID%>").value, "Pincode");
     }

     return IsValid;
 }
 </script>

<br /><br /><br />
<table width="90%" border="0" class="tblmsearch" >

<tr>
<td colspan="2" >
<table width="100%" >
<tr class="TR_height">
<td style="width:5%"><input type="hidden" id="hidPayer" runat="server" /></td>
<td class="contentbold" style="width:15%">&nbsp;&nbsp;URN No.</td>
<td style="width:15%" class="content"><asp:TextBox ID="txtURN" runat="server" Width="98%" MaxLength="22" CssClass="content" Text="0133046393794790000083"></asp:TextBox></td>
<td class="contentbold" style="width:15%">&nbsp;&nbsp;Ration Card No.</td>
<td style="width:15%"><asp:TextBox ID="txtRationCard" runat="server" Width="98%" MaxLength="20" CssClass="content"></asp:TextBox></td>
<td class="contentbold" style="width:15%">&nbsp;&nbsp;Beneficiary name</td>
<td style="width:15%"><asp:TextBox ID="txtName" runat="server" Width="98%" MaxLength="50" CssClass="content"></asp:TextBox></td>
<td style="width:5%"></td>
</tr>
<tr class="TR_height" style="display:none">
<td></td>
<td class="contentbold">&nbsp;&nbsp;Gender</td>
<td ><asp:DropDownList ID="ddlGender" runat="server" Width="98%" CssClass="content">
<asp:ListItem Text="Select Gender" Selected="True" Value="0"></asp:ListItem>
<asp:ListItem Text="Male" Value="M"></asp:ListItem>
<asp:ListItem Text="Female" Value="F"></asp:ListItem>
<asp:ListItem Text="Transgender" Value="T"></asp:ListItem>
</asp:DropDownList> </td>
<td class="contentbold">&nbsp;&nbsp;Mobile No.</td>
<td><asp:TextBox ID="txtMobile" runat="server" Width="98%" MaxLength="10" CssClass="content"></asp:TextBox></td>
<td class="contentbold">&nbsp;&nbsp;Pincode </td>
<td><asp:TextBox ID="txtPincode" runat="server" Width="98%" MaxLength="6" CssClass="content"></asp:TextBox></td>
<td></td>
</tr>
<tr class="TR_height">
<td style="width:5%"></td>
<td class="contentbold"  style="width:15%">&nbsp;&nbsp;District</td>
<td  style="width:15%"><asp:DropDownList ID="ddlDistrict" runat="server" Width="98%" CssClass="content" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" AutoPostBack="true">
</asp:DropDownList></td>

<td class="contentbold"  style="width:15%">&nbsp;&nbsp;Taluk</td>
<td  style="width:15%">
<asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<asp:DropDownList ID="ddlTaluk" runat="server" Width="98%" CssClass="content" OnSelectedIndexChanged="ddlTaluk_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
</Triggers>
</asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanelprovider">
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
</td>

<td class="contentbold"  style="width:15%">&nbsp;&nbsp;Village</td>
<td  style="width:15%">
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<asp:DropDownList ID="ddlVillage" runat="server" Width="98%" CssClass="content"></asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlTaluk" />
<asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
</Triggers>
</asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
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
</td>


<td></td>
</tr>
<tr>
<td colspan="8" style="text-align:center">
<br /><br />
<asp:Button ID="btnDataCollection" runat="server" Text="Download" CssClass="formbutton" Width="120px" OnClientClick ="return validateAdvSeachControl();" OnClick="btnDataCollection_Click" /> 
<br /><br />
</td>
</tr>
<tr>
<td colspan="8">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
</td>
  </tr>


  </table>
</td>
</tr>
</table>
</form>
</asp:Content>