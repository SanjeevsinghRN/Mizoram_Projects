<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalVisitResponse.aspx.cs" Inherits="CGHS_HospitalVisitResponse" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Hospital Visit Management</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
</ajaxToolkit:ToolkitScriptManager>
<div style="width: 100%; text-align: center" class="headerContent">
Hospital Visit Management</div>
<table style="width: 100%">
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Hospital Name</td>
<td style="width: 20%">
<asp:Label ID="lblHospitalName" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Name of MD / Hospital official	</td>
<td style="width: 40%" colspan="2">
<asp:Label ID="lblMdName" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Remarks of MD / Hospital official</td>
<td style="width: 20%" colspan="3">
<asp:Label ID="lblRemarksMD" runat="server"></asp:Label></td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Display of Scheme Board</td>
<td style="width: 20%">
<asp:Label ID="lblDisplayScheme" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">

</td>
<td colspan="2" style="width: 40%">

</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Name of Insurance Coordinator Mobile No</td>
<td style="width: 20%">
<asp:Label ID="lblInsCoordinator" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
Insurance Coordinator Mobile No
</td>
<td colspan="2" style="width: 40%">
<asp:Label ID="lblInsCoordMobile" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Whether Insurance Coordinator was present and he/she are regular (If NO, Remarks)</td>
<td style="width: 20%" colspan="4">
<asp:Label ID="lblCoordinatorPresent" runat="server"></asp:Label><br />
<asp:TextBox ID="txtCoordinatorRemarks" runat="server" TextMode="MultiLine" Width="95%" ReadOnly="true"></asp:TextBox>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Required facilities provided by hospital to Insurance coordinator (If NO, Remarks)</td>
<td style="width: 20%" colspan="4">
<asp:Label ID="lblfaciltiesCoord" runat="server"></asp:Label><br />
<asp:TextBox ID="txtFaciltyCoordRemark" runat="server" TextMode="MultiLine" Width="95%" ReadOnly="true"></asp:TextBox>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
DPO / DC visits the hospital periodically (If NO, Mention last date of visit )</td>
<td style="width: 20%" colspan="4">
<asp:Label ID="lblDpoVisit" runat="server"></asp:Label>
<asp:Label ID="lblDpoVisitDate" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
No. of Inpatients in the hospital during visit</td>
<td style="width: 20%">
<asp:Label ID="lblNoOfInPatient" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
No. of patients – Medical Management	
</td>
<td colspan="2" style="width: 40%">
<asp:Label ID="lblNoOfMediacalMang" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
No. of patients – Surgical Management</td>
<td style="width: 20%">
<asp:Label ID="lblNoOfSurgical" runat="server"></asp:Label></td>
<td class="contentbold" style="width: 20%">
No. of Patients – awaiting for Surgery	
</td>
<td colspan="2" style="width: 40%">
<asp:Label ID="lblNoOfAwaitingSurgery" runat="server"></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Remarks of DVO</td>
<td style="width: 20%" colspan="4">
<asp:TextBox ID="lblDvoRemarks" runat="server" TextMode="MultiLine" Width="95%" ReadOnly="true"></asp:TextBox>
</td>
</tr>
<tr class="contentBack">
<td class="contentbold" style="width: 20%">
Status</td>
<td style="width: 20%" colspan="3">
<asp:DropDownList ID="ddlStatus" runat="server" CssClass="content">
<asp:ListItem Text="APPROVED" Value="1"></asp:ListItem>
<asp:ListItem Text="UNDER PROCESS" Value="2"></asp:ListItem>
</asp:DropDownList>

<asp:Label ID="lblProcessedBy" runat="server" Visible="false" CssClass="bluecontentbold"></asp:Label>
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
