<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProviderLetter.aspx.cs" Inherits="LabSync_ProviderLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>MSHCS</title>
  <link rel="stylesheet" href="../../../Style.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false" >
 <form id="form1" runat="server">
 <div>
 <table style="width: 795px;"  class="contentLetter">
 <tr>
 <td style="width: 5%;"></td>
  <td align="center" class="header" valign="bottom">
  <table class="contentLetter">
  <tr>
     <td   align="left" style="width:5%" ></td>
     <td align="center" style="width:90%" ><img alt="" src="" runat="server" id="logo" /></td>
     <td   align="left" style="width:5%" ></td>
 </tr>
 <tr>
 <td   align="left" style="width:5%" ></td>
 <td  class="contentbold" align="center" style="width:90%" ><asp:Label ID="lblEntityName" runat="server"></asp:Label></td>
 <td  align="right" style="width:5%" ><asp:Label ID="lblProcessDate" runat="server"></asp:Label></td>
 </tr>
  <tr >
  <td   align="left" style="width:5%" ></td>
 <td align="center" class="header" valign="bottom" style="width:90%" > <asp:Label ID="LblAuthHeader" runat="server"></asp:Label> </td >
 <td   align="left" style="width:5%" ></td>
 </tr>
 <tr> 
 <td   align="left" style="width:5%" ></td>
 <td class="contentbold" align="center" style="width:90%"><asp:Label ID="LblRefNo" runat="server" Text="Ref No. : "/><asp:Label ID="LblRefNo1" runat="server"  ></asp:Label></td>
 <td   align="left" style="width:5%" ></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td style="width: 7%;"></td>
 <td >
 <table >
 <tr id="Tr1"  runat="server">
 <td class="contentLetter">
 <br />
 &nbsp; &nbsp;
 We refer to the empanelment application of  &nbsp;<asp:Label ID="lblProvider" runat="server" class="contentbold"></asp:Label> possessing the following details  <br /> 
 under the <asp:Label ID="lblScheme" runat="server"  class="contentbold" ></asp:Label>  Scheme. <br />
 </td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
  <td style="width: 7%;"></td>
 <td>
 <table>
 <tr>
 <td style="width:0%">
 </td>
 <td class="contentbold" style="width:40%">
 <label>Provider Address</label></td>
 <td style="width:2%"><strong>:</strong></td>
 <td  class="contentLetter" style="width:58%;">
 <asp:Label ID="LBLAddress" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td style="width:0%">
 </td>
 <td class="contentbold" style="width:40%">
 <label>Provider City </label></td>
 <td style="width:12%"><strong>:</strong></td>
 <td style="width:48%" class="contentLetter">
 <asp:Label ID="LBLCity" runat="server"  ></asp:Label></td>
  </tr>
 <tr>
 <td style="width:0%">
 </td>
 <td class="contentbold" style="width:40%">
 <label>Provider Registration Num  </label></td> 
  <td style="width:12%"><strong>:</strong></td>
 <td style="width:48%" class="contentLetter">
 <asp:Label ID="LBLRegistrationNo" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td style="width:0%">
 </td>
 <td class="contentbold" style="width:40%">
 <label> Provider PAN No. </label></td>
 <td style="width:12%"><strong>:</strong></td>
 <td style="width:48%" class="contentLetter">
 <asp:Label ID="LBLPAN" runat="server" ></asp:Label></td>
 </tr>
 <tr>
  <td class="contentLetter" colspan="4">
 <br />
 The empanelment status is as follows along with other details:
 <br />
 </td>
 </tr>
 <tr>
 <td style="width:0%"></td>
 <td class="contentbold" style="width:40%"  >
<asp:Label ID="lblEmpanelStatus" runat="server"></asp:Label></td>
   <td style="width:12%"><strong>:</strong></td>
 <td style="width:48%" class="contentLetter">
 <asp:Label ID="LblStatus" runat="server" ></asp:Label></td>
 </tr>
 <tr id="trTo" runat="server">
  <td style="width:0%">
 </td>
 <td class="contentbold" style="width:40%" >
 <label> Validity from</label></td>
   <td style="width:12%"><strong>:</strong></td>
 <td style="width:48%" class="contentLetter">
 <asp:Label ID="Lblfrom" runat="server" ></asp:Label></td>
 </tr>
 <tr id="trfrom" runat="server">
 <td style="width:0%">
 </td>
 <td class="contentbold" style="width:40%">
 <label> Validity up to</label></td> 
   <td style="width:12%"> <strong>:</strong></td>
 <td style="width:48%" class="contentLetter">
 <asp:Label ID="LBLto" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
  <td style="width: 7%;"></td>
 <td  >
 <table>
 <tr runat="server" id="trApprovedMsg" >
 <td class="contentLetter" >
 &nbsp;&nbsp;&nbsp;  Your hospital is authorized for extending services to the scheme beneficiary only under the following specialities with <br /> 
 the respective package rates:
 <br />
 </td>
 </tr>
 <tr runat="server" id="trDeniedMsg" >
 <td class="contentLetter" >
We regret to inform you that your empanelment request is denied.
 </td>
 </tr>
 
 <tr runat="server" id="trMoreInfoMsg" >
 <td class="contentLetter" align="left">
 Please furnish the following for further processing:
 </td>
 </tr>
 </table>
 </td>
 </tr>
 <tr runat="server" id="trSpecialities">
  <td style="width: 7%;"></td>
 <td >
 <table>
 <tr>
 <td>
 <asp:Label ID="Lblspecialities" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr runat="server" id="trApprovedMsg1">
  <td style="width: 7%;"></td>
 <td class="contentLetter" >
 The empanelment certification is granted to you, based on your declaration of acceptance for all the terms and conditions<br /> 
  of the scheme.<br />
 Extension of network validity is subjective to renewal request from hospital; and subsequent approval process from TNHSP-CMCHISTN.
 </td>
 </tr>
 <tr runat="server" id="trMoreInfo">
  <td style="width:7%;"></td>
  <td class="contentbold" >Remark :</td>
  <%--<td colspan="3"></td>--%>
 </tr>
 <tr runat="server" id="TrRemark">
  <td style="width: 7%;"></td>
 <td  class="contentLetter" >
 <asp:Label runat="server" ID="lblRemark"></asp:Label>
<br />
 </td>
 </tr>
 <tr>
  <td style="width: 7%;"></td>
 <td align="left" class="contentLetter" >
 <br />Regards<br /></td>
 </tr>
 <tr>
  <td style="width: 7%;"></td>
 <td align="left" class="contentLetter" >
<asp:Label runat="server" ID="LblUser"></asp:Label>
 <br />
 </td>
 </tr>
 <tr>
  <td style="width: 7%;"></td>
 <td align="left" class="contentLetter" >
<asp:Label runat="server" ID="LblUserRole"></asp:Label>
 <br />
 </td>
 </tr>
 <tr>
  <td style="width: 7%;"></td>
 <td align="Left" class="contentLetter" ><br />
 Note : This is a computer generated document so no signature is required.
 </td>
 </tr>
 </table>
 </div>
 </form> 
</body>
</html>
