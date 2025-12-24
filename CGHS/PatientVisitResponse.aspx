<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientVisitResponse.aspx.cs"
    Inherits="CGHS_PatientVisitResponse" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Patient Visit Management</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
</ajaxToolkit:ToolkitScriptManager>
<div style="width: 100%; text-align: center" class="headerContent">
Patient Visit Management</div>
<table style="width: 100%">
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Patient Name</td>
<td style="width: 20%">
<asp:Label ID="lblPatientName" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Age/Gender</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblAgeandGender" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Mobile No</td>
<td style="width: 20%">
<asp:Label ID="lblMobileno" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Smart Card No</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblSmartCardNo" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
CMCHIS Ref ID</td>
<td style="width: 20%">
<asp:Label ID="lblRefno" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Hospital Name</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblHospitalName" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Treatment Plan</td>
<td style="width: 20%">
<asp:Label ID="lblTreatmentPlan" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Date of Admission</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblDOA" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Date of Surgery</td>
<td style="width: 20%">
<asp:Label ID="lblDOS" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Date of Discharge</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblDOD" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Procedure</td>
<td style="width: 20%">
<asp:Label ID="lblProcedure" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Treatment Satisfied</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblTreatmentSatisfied" runat="server"></asp:Label><br />
<asp:LinkButton ID="lnkSatisfied" runat="server" OnClick="lnkSatisfied_Click"></asp:LinkButton>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Money Collection</td>
<td style="width: 20%">
<asp:Label ID="lblMoneyColleted" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Amount Collected</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblAmountCollected" runat="server"></asp:Label><br />
<asp:LinkButton ID="lnkBill" runat="server" OnClick="lnkBill_Click"></asp:LinkButton><br />
<asp:LinkButton ID="lnkComplaintLetter" runat="server" OnClick="lnkComplaintLetter_Click"></asp:LinkButton>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Patient Status</td>
<td style="width: 20%">
<asp:Label ID="lblPreauthStatus" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Patient Photo</td>
<td style="width: 40%" colspan="2">
<%--<img alt="" src="" id="userimage" runat="server" />--%>
    <asp:LinkButton ID="lnkPatientPhoto" runat="server" OnClick="lnkPatientPhoto_Click"></asp:LinkButton>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Remarks</td>
<td style="width: 20%" colspan="3">
<asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="95%"></asp:TextBox>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold">
Longitude</td>
<td>
<asp:Label ID="lblLongitude" runat="server" ></asp:Label>
</td>
<td class="contentbold">
Latitude</td>
<td>
<asp:Label ID="lblLatitude" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Status</td>
<td style="width: 20%" colspan="3">
<asp:DropDownList ID="ddlStatus" runat="server" CssClass="content">
<asp:ListItem Text="No Discrepancy" Value="1"></asp:ListItem>
<asp:ListItem Text="Money Collection" Value="2"></asp:ListItem>
<asp:ListItem Text="Dissatisfied Treatment " Value="3"></asp:ListItem>
</asp:DropDownList>
<asp:Label ID="lblProcessedBy" runat="server" Visible="false" CssClass="bluecontentbold"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%"></td>
<td style="width: 20%">
 <asp:Button ID="BtnUpdate" runat="server" Text="Submit" CssClass="formbuttonb" Width="120px" OnClick="BtnUpdate_Click" />
 <input type="hidden" id="hidVisitId" runat="server" />
  <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers> 
 <asp:asyncPostBackTrigger ControlID="BtnUpdate" /> 
  <asp:asyncPostBackTrigger ControlID="ddlStatus" /> 
 </Triggers>
 </asp:UpdatePanel>
</td>
<td class="contentbold" style="width: 20%">
</td>
<td style="width: 40%" colspan="2">
</td>
</tr>
</table>
</form>
</body>
</html>
