<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimAuditPrint.aspx.cs" Inherits="CGHS_ClaimAudit" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> MSHCS : CGHS Authorization Request</title>
 <link rel="stylesheet" href="../Style.css" type="text/css" />
</head>
<body ondragstart="return false" draggable="false" >
 <form id="form1" runat="server"> 
<div  style="width:800px">
<table class="content"  width="100%">
<tr>
<td colspan="4" class="headerContent1">
Claim Ref ID: <asp:Label ID="LBLRefId" runat="server" Width="30%"></asp:Label>
Claim History Id: <asp:Label ID="LBLHistoryId" runat="server"></asp:Label>
</td>
</tr>
 <tr>
 <td colspan="4" class="gridheader" >
 Patient Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="width:25%" >
 Patient Name</td>
 <td style="width:25%">
 <asp:Label ID="lblpname" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:25%">
 Office in which Employed/Retired</td>
 <td style="width:25%">
 <asp:Label ID="lblcorporate" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Age</td>
 <td >
 <asp:Label ID="lblage" runat="server"></asp:Label>
 </td>
 <td class="contentField" runat="server" id="TDempId" visible="false">
 Employee ID</td>
 <td >
 <asp:Label ID="lblcid" runat="server" visible="false"></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Sex</td>
 <td >
 <asp:Label ID="lblsex" runat="server" ></asp:Label></td>
 
 <td class="contentField" >
 Card Holder Name</td>
 <td >
 <asp:Label ID="lblempname" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Payer
 </td>
 <td >
 <asp:Label ID="lbltpa" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Relation</td>
 <td >
 <asp:Label ID="lblrelation" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Card No.</td>
 <td>
 <asp:Label ID="lblpolno" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Card Type</td>
 <td>
 <asp:Label ID="lblpoltype" runat="server" ></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Patient IP No.</td>
 <td >
 <asp:Label ID="LBLIPNo" runat="server" ></asp:Label></td>
 <td class="contentField" >
 <asp:Label ID="LblPayerDispensary" runat="server" ></asp:Label>
 </td>
 <td>
 <asp:Label ID="Lblcghsdisp1" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="lbladdr" runat="server" ></asp:Label></td>
<td class="contentField" >
 Patient Payer/CGHS/ECHS Beneficiary ID</td>
 <td >
 <asp:Label ID="lbltpaid" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 City</td>
 <td >
 <asp:Label ID="LBLPatientCity" runat="server"></asp:Label></td>
 <td class="contentField" id="TDuhid" runat="server" visible="false" >
 Individual Id No. (UHID)</td>
 <td>
 <asp:Label ID="PatientUHID" runat="server" Visible="false"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 E-Mail ID</td>
 <td >
 <asp:Label ID="lblmail" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Mobile No./Telephone</td>
 <td >
 <asp:Label ID="lblmobile" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Authorization Number</td>
 <td class="bluecontent" >
 <asp:Label ID="LblPreAuth" runat="server"></asp:Label></td>
 <td class="contentField">
 Entitlement (Room type at Hospital)</td>
 <td >
 <asp:Label ID="lblentitle" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 CGHS/ECHS Card Holder/Member Information</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Card Holder/Member Name</td>
 <td >
 <asp:Label ID="PhNameLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Serving or Retired<sup>*</sup></td>
 <td >
 <asp:Label ID="UHIDLB" runat="server" Visible="false"></asp:Label>
  <asp:Label ID="LblServRet" runat="server"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="PH_AddLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Telephone</td>
 <td >
 <asp:Label ID="PhoneLB" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 City</td>
 <td >
 <asp:Label ID="CityLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Email</td>
 <td >
 <asp:Label ID="EmailLB" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField"> Validator Remarks<sup>*</sup></td>
 <td colspan="3">
 <asp:Label ID="TxtValidDemograph" runat="server"></asp:Label>
 
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Referral/Permission Information</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 CGHS Dispensary</td>
 <td >
 <asp:Label ID="LblCghsDisp" runat="server"></asp:Label></td>
 <td class="contentField" >
Permission Letter No.</td>
 <td >
 <asp:Label ID="LblRefLetterNo" runat="server"></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField">
 Dispensary In-Charge
 </td>
 <td>
 <asp:Label ID="LblDispCMO" runat="server"></asp:Label></td>
 <td class="contentField">
 Advised By (Dr.)</td>
 <td>
 <asp:Label ID="Lbladvisedby" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Date of Issue & Validity</td>
 <td>
 <asp:Label ID="LblDateValidity" runat="server"></asp:Label></td>
 <td class="contentField">
Referred Hospital</td>
 <td >
 <asp:Label ID="LblRefHospital" runat="server"></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField">
 Treatment Referred For</td>
 <td >
 <asp:Label ID="Lbladailment" runat="server"></asp:Label></td>
 <td class="contentField" >
Approved Admission Date</td>
 <td >
 <asp:Label ID="Lbladdate" runat="server"></asp:Label>
 </td>
 </tr>
 
 <tr>
 <td class="gridheader" colspan="4" >
 Admission Information</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" > Provisional Diagnosis</td>
 <td colspan="3"><asp:Label ID="LblprovDiag" runat="server"></asp:Label></td>
 </tr>
 <tr >
 <td class="contentField">
 Provider Eligibility for Procedure<sup>*</sup> </td>
 <td>
 <asp:Label ID="LblEligibility" runat="server"></asp:Label>
 </td>
 <td class="contentField">
 Room Entitlement<sup>*</sup> </td>
 <td>
 <asp:Label ID="LblEntitlement" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Admission Date and Time</td>
 <td >
 <asp:Label ID="ConfirmAddmDateLB" runat="server"></asp:Label></td>
 <td class="contentField" >
 Admission Type</td>
 <td >
 <asp:Label ID="LblAdtype" runat="server"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Patient Status at Discharge</td>
 <td >
 <asp:Label ID="ConfirmPatientStatusLB" runat="server" ></asp:Label></td>
 <td colspan="2" rowspan="2">
<span class="contentField"> Notes:</span>
 <asp:Label ID="ConfirmNotesLB" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 First Occurence Date</td>
 <td >
 <asp:Label ID="ConfirmFODLB" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Discharge Date and Time</td>
 <td >
 <asp:Label ID="ConfirmDischargeDate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Admission/Treatment Nature<sup>*</sup>
 </td>
 <td >
 <asp:Label ID="LblTreatNature" runat="server" ></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Patient Paid Net Amount</td>
 <td >
 <asp:Label ID="ConfirmPaidAmtLB" runat="server" ></asp:Label></td>
 <td colspan="2" >
 <asp:Label ID="TxtRem2" runat="server" /> 
 <br /><br />
 <asp:Label ID="TextBox1" runat="server" CssClass="bluecontent"/>
 </td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Principal Diagnosis:</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmPrincipleDiagnoLB" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Other Diagnosis Information:</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmOthDiagnoLB" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Procedure Code</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmProcedureCodeLB" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Procedure description</td>
 <td colspan="3" >
 <asp:Label ID="ConfirmProcDescLB" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">If Emergency Admission Justified by Treating Doctor</td>
 <td colspan="3">  
 <asp:Label ID="TxtRem3" runat="server" ></asp:Label> 
 <br /><br />
 <asp:Label ID="TextBox2" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">If Period of Stay is Reasonable</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem4" runat="server" ></asp:Label> 
  <br /><br />
 <asp:Label ID="TextBox3" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Reports & Bills Validation</td>
 </tr>
 <tr>
 <td class="contentField">Discount On Cash Payment
 </td>
 <td colspan="3">
 <asp:Label ID="lblDisccash" runat="server" ></asp:Label>  
</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Discharge Summary</td>
 <td colspan="3">
<asp:Label ID="TxtRem5" runat="server" ></asp:Label> 
  <br /><br />
 <asp:Label ID="TextBox4" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Prescriptions & Bills</td>
 <td colspan="3">
<asp:Label ID="TxtRem6" runat="server" ></asp:Label> 
 <br /><br />
 <asp:Label ID="TextBox5" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Investigation & Test Reports</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem7" runat="server" ></asp:Label> 
  <br /><br />
 <asp:Label ID="TextBox6" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Implant Details & Bills</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem8" runat="server" ></asp:Label> 
  <br /><br />
 <asp:Label ID="TextBox7" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr> 
 <tr>
 <td class="gridheader" colspan="4" >
 Treatment Details Validation</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 If treatment is as per present Illness</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem9" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox8" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 If any investigation is ir-relevant</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem10" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox9" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Cost of ir-relevant Tests</td>
 <td colspan="3">
 <asp:Label ID="TxtCostTest" runat="server"></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Ir-relevant Prescriptions</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem11" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox10" runat="server" CssClass="bluecontent"></asp:Label> 
</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Cost of Such Prescriptions</td>
 <td colspan="3">
 <asp:Label ID="TxtCostPres" runat="server"></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Ir-relevant Procedures</td>
 <td colspan="3"> 
<asp:Label ID="TxtIrProc" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox11" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Cost of Such Procedures</td>
 <td colspan="3">
 <asp:Label ID="TxtCostProc" runat="server"></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Non-Medical Expenses</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem12" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox12" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td class="contentField">Cost of Non-Medical Expenses</td>
 <td colspan="3">
 <asp:Label ID="TxtCostNonMed" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Whether Expenses are charged as per agreed Tariff</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem13" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox13" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td class="contentField">Cost of Such Expenses</td>
 <td colspan="3">
 <asp:Label ID="TxtCostCGHSTariff" runat="server"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td colspan="4" class="gridheader">
Whether Package rate are adhered for following
</td>
 </tr>
 <tr><td colspan="4">
 <asp:Label ID="Lblsurgeory0" runat="server" ></asp:Label>
 </td>
 </tr> 
 <tr class="contentBack" id="TRRoomrent" runat="server" visible="false">
 <td class="contentField" >
 Room Rent</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem14" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox14" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr id="TRInvestigation" runat="server" visible="false">
 <td class="contentField" >
 Investigations</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem15" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox15" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack" id="TRConsultaion" runat="server" visible="false">
 <td class="contentField" >
 Consultation</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem16" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox16" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr id="TRConsumables" runat="server" visible="false">
 <td class="contentField" >
 Consumables</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem17" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox17" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack" id="TRSurgery" runat="server" visible="false">
 <td class="contentField" >
 Surgery</td>
 <td colspan="3"> 
<asp:Label ID="TxtRem16_1" runat="server" ></asp:Label>
 <br /><br />
 <asp:Label ID="TextBox18" runat="server" CssClass="bluecontent"></asp:Label> 
 </td>
 </tr>
 <tr id="TR_Matern" runat="server" visible="false">
 <td colspan="4" class="gridheader" >
In case Of Maternity
 </td>
 </tr>
 <tr class="contentBack" id="TR_Matern1" runat="server" visible="false">
 <td class="contentField">Number of Living Children</td>
 <td colspan="3"> <asp:TextBox ID="TxtNumber" runat="server" MaxLength="2"></asp:TextBox></td>
 </tr>
 <tr id="TR_Matern2" runat="server" visible="false">
 <td class="contentField" >
 Whether any limitations on Gravida status applied?</td>
 <td colspan="3">
<asp:Label ID="TxtRem18" runat="server" ></asp:Label> 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Claims Validation Summary<sup>*</sup> 
 </td>
 <td colspan="3">
 <asp:Label ID="TxtValidation" runat="server" ></asp:Label> 
 <br />
 <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label> 
 </td>
 </tr>
 <tr >
 <td class="bluecontentbold">
 CGHS/Payer Validation Remarks 
 </td>
 <td colspan="3">
<asp:Label ID="TxtCGHSRem" runat="server" CssClass="bluecontent"></asp:Label> <br />
 <asp:Label ID="LblCGHSValidator" runat="server" CssClass="bluecontentbold"></asp:Label>  
 </td>
 </tr>
</table>
 <div style="height:60px;"></div>
<div style="width:48%;float:left" class="contentField" > Chief Auditor of UTITSL</div>
<div style="width:48%;" class="contentField"> CGHS Authority</div> 
<br style="page-break-after:always;"/>
 <div style="height:20px; width:100%" class="gridheader"></div> 
 <asp:GridView ID="ServiceLineInfoGridView" runat="server" AutoGenerateColumns="False" RowStyle-HorizontalAlign="Left"
 CellPadding="1" Width="100%" CssClass="content" > 
 <Columns>
 <asp:BoundField DataField="rowcount" HeaderText="S. No." SortExpression="SERVICEDESC" Visible="False" />
 <asp:BoundField DataField="SERVICEDESC" HeaderText="Service Description" SortExpression="SERVICEDESC" >
 <HeaderStyle Width="220px" />
 </asp:BoundField>
 <asp:BoundField DataField="SER_AMOUNT" HeaderText="Amount" SortExpression="SER_AMOUNT" />
 <asp:BoundField DataField="DISCOUNT" HeaderText="Discount" SortExpression="DISCOUNT" />
 <asp:BoundField DataField="NETAMOUNT" HeaderText="Net Amt." SortExpression="NETAMOUNT" />
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Patient Paid Amt." SortExpression="PAIDAMOUNT" />
 <asp:BoundField DataField="BALANCEDUE" HeaderText="Balance Due" SortExpression="BALANCEDUE" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" SortExpression="REMARKS" >
 <HeaderStyle Width="200px" />
 </asp:BoundField> 
 </Columns> 
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>  
 <table width="100%" class="content" id="TRRespDetails" runat="server" visible="false">
 <tr>
 <td colspan="4" class="gridheader">
 Payer Approved Details</td>
 </tr>
 <tr>
 <td class="contentField" width="201px" >
 Submission Time: 
 </td>
 <td width="201px" >
 <asp:Label ID="lblSubtime" runat="server" ></asp:Label>
 </td> 
 <td class="contentField" width="201px">
 Authorized Time:</td>
 <td width="201px" >
 <asp:Label ID="lblauthtime" runat="server" ></asp:Label></td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField">
 Claim No. </td>
 <td >
 <asp:Label ID="LBLauthNo" runat="server" ></asp:Label></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Approved Amount (INR)
 </td>
 <td >
 <asp:Label ID="txtappamount" runat="server" ></asp:Label> </td>
 <td class="contentField" >
 Approved Amount ( in words )</td>
 <td >
  <asp:Label ID="txtappinwords" runat="server" ></asp:Label>
 </td>
 </tr> 
 <tr class="contentBack">
 <td class="contentField" >
 Room Rent CAP</td>
 <td >
  <asp:Label ID="txtrrent" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 Doctor's Fee CAP<br />
 </td>
 <td >
  <asp:Label ID="txtdfee" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Other CAPs</td>
 <td colspan="3" >
 <asp:Label ID="txtothers" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Status</td>
 <td >
 
 <asp:Label ID="LblStatus" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField" >
 Approved By</td>
 <td >
 <asp:Label ID="lblappname" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" > Remarks </td>
 <td colspan="3" >
  <asp:Label ID="txtaremarks" runat="server" ></asp:Label>
 </td> 
 </tr> 
 </table>
 </div>           
              
 </form>
</body>
</html>
