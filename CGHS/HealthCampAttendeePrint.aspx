<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampAttendeePrint.aspx.cs" Inherits="CGHS_HealthCampAttendeePrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> HealthCamp Add/Update Attendee Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="StyleSheet" href="../calendar.css" type="text/css" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<div style="width:100%; text-align:center" class="headerContent"><asp:Label ID="lblHeaderAttendee" runat="server" Text="Attendee Information"></asp:Label></div>
<table style="width:100%" class="content">
 <tr>
 <td colspan="4" class="headerContent">Health Camp Information</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" style="width:25%">Health CampId</td>
 <td class="contentbold" >Coordinator's Name</td>
 <td class="contentbold" style="width:25%">Participation Hospital Name</td>
 <td class="contentbold" >Hospital Address</td>
 
 
 </tr>
 <tr>
 <td ><asp:Label ID="lblCampId" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblCoordinatorName" runat="server"></asp:Label>&nbsp;
 </td> 
 <td ><asp:Label ID="lblParticipatingHospital" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblCampAddress" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack"> 
 
 <td class="contentbold" >Health Camp Purpose/Type</td>
 <td class="contentbold" >Health Camp Address</td>
 <td class="contentbold" style="width:25%">Health Camp DateFrom</td>
 <td class="contentbold" style="width:25%">Health Camp DateTo</td>

 </tr>
 <tr>
 <td ><asp:Label ID="lblCampType" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblHospAddress" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblDateFrom" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblDateTo" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack"> 
  <td class="contentbold" >Specialities Covered</td>
 <td class="contentbold" >Health Camp Doctor</td>
  <td class="contentbold" >Contact No.</td>

 <td class="contentbold" ></td>
 </tr>
 <tr>
 <td ><asp:Label ID="lblSpecialitiesCovered" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblCampDoctorName" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblContactNo" runat="server"></asp:Label></td> 
 <td ></td>
 </tr>
 <tr class="headerContent">
 <td colspan="4">Attendee Details</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Attendee Name </td>
 <td class="contentbold" >Card Type </td>
 <td class="contentbold" >Card No. </td>
 <td class="contentbold" >Family Head Name </td>
 </tr>
 <tr>
 <td ><asp:Label ID="lblAttendeeName" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblCardType" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblCardNo" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblFamilyHeadName" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Caste</td>
 <td class="contentbold" >Relationship with main member</td>
 <td class="contentbold" >Occupation</td>
 <td class="contentbold" >Patient visit date </td>
 </tr>
 <tr>
 <td ><asp:Label ID="lblCaste" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblRelationship" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblOccupation" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblVisitDate" runat="server"></asp:Label> </td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Address</td>
 <td class="contentbold" >Smart Card No.</td>
 <td class="contentbold" >Village</td>
 <td class="contentbold" >Contact No.</td>
 </tr>
 <tr>
 <td ><asp:Label ID="lblAttendeeAddress" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblSmartCardNo" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblVillage" runat="server"></asp:Label></td> 
 <td><asp:Label ID="lblContact" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Date Of Birth </td>
 <td class="contentbold" >Sex</td>
 <td class="contentbold" >Taluk</td>
 <td class="contentbold" >District</td>
 </tr>
 <tr>
<td ><asp:Label ID="lblDOB" runat="server"></asp:Label></td> 
<td ><asp:Label ID="lblSex" runat="server"></asp:Label></td> 
<td><asp:Label ID="lblTaluk" runat="server"></asp:Label></td>
<td><asp:Label ID="lblDistrict" runat="server"></asp:Label></td>
</tr> 
 <tr>
 <td colspan="4" class="headerContent">Medical Details</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Chief Complaint </td>
 <td class="contentbold" >Tests/Investigations</td>
 <td class="contentbold" >Signs and Symptoms </td>
 <td class="contentbold" >Patient Type</td>
 </tr>
 <tr style="vertical-align:top">
 <td><asp:Label ID="lblChiefComplaint" runat="server"></asp:Label></td>
 <td>
 <asp:GridView ID="gdTestsAndInvestigations" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" 
 CaptionAlign="Left">
 <Columns>
 <asp:BoundField DataField="TEST_NAME" HeaderText="TEST NAME" />
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 <td><asp:Label ID="lblSignsAndSymptoms" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblPatientType" runat="server"></asp:Label> </td>
 </tr> 
 <tr> 
 <td class="contentbold" colspan="3">Drugs Prescribed</td> 
 <td class="contentbold" >Provisional Diagnosis</td>
 </tr> 
 <tr style="vertical-align:top">
 <td colspan="3" style="height: 66px"> 
 <asp:GridView CssClass="content" ID="gdDrugPrescribed" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left">
 <Columns>
 <asp:BoundField DataField="BRAND_NAME" HeaderText="Brand Name" />
 <asp:BoundField DataField="GENERIC_NAME" HeaderText="Generic Name" />
 <asp:BoundField DataField="CLASS" HeaderText="Class" />
 <asp:BoundField DataField="STRENGTH" HeaderText="Strenght" />
 <asp:BoundField DataField="QTY" HeaderText="Qty" />
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 <td>
 <asp:GridView ID="gdProvisionalDiagnosis" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left">
 <Columns>
 <asp:BoundField DataField="ICD_CODE" HeaderText="ICD CODE"/>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Name of Op. Procedure</td>
 <td class="contentbold" >Final Diagnosis</td>
 <td class="contentbold" >Screening Doctor </td>
 <td class="contentbold" ></td> 
 </tr>
 <tr>
 <td><asp:Label ID="lblOpProcedure" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblFinalDiagnosis" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblScreeningDoctor" runat="server"></asp:Label></td>
 </tr>
 <tr class="headerContent">
 <td colspan="4">Hospital Refferal</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Reffered Hospital Name</td>
 <td class="contentbold" >Reporting Date & Time</td>
 <td class="contentbold" >Address</td>
 <td class="contentbold" >Speciality/Department</td> 
 </tr>
 <tr>
 <td><asp:Label ID="lblReferredHospName" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblReportingDate" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblRefHospAddress" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblSpeciality" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentbold" >Contact</td>
 <td class="contentbold" >Name Of Specialist</td>
 <td class="contentbold" ></td>
 <td class="contentbold" ></td> 
 </tr>
 <tr>
 <td><asp:Label ID="lblRefHospContact" runat="server"></asp:Label></td>
 <td><asp:Label ID="lblSpecialist" runat="server"></asp:Label></td>
 </tr>
 </table>
</form>
</body>
</html>
