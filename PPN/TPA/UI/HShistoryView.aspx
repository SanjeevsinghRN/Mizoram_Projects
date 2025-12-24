<%@OutputCache VaryByParam="*" Duration="110" %>
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/HS/HS_Admin_User.master" EnableEventValidation="false"  AutoEventWireup="true" CodeFile="HShistoryView.aspx.cs" Inherits="PPN_TPA_UI_TPAhistoryView" Title="MSHCS" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <table style="width:100%" class="content">
 <tr>
 <td colspan="4" class="gridheader" >
 Ref ID: 
 <asp:Label ID="LBLRefId" runat="server" Text="RefId" Width="35%"></asp:Label> 
 PreAuth History Id:
 <asp:Label ID="LBLHistoryId" runat="server" Text="HistoryId"></asp:Label></td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False">
 <HeaderStyle CssClass="gridheader" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
 DataNavigateUrlFormatString="HShistoryView.aspx?refno={1}&amp;historyid={0}"
 HeaderText="History Id" />
 <asp:BoundField DataField="hosprequest" HeaderText="Hospital Request" />
 <asp:BoundField DataField="tparesponse" HeaderText="TPA Response" />
 <asp:BoundField DataField="preauthstatus" HeaderText="Preauth Status" />
 <asp:BoundField DataField="authorizedtime" HeaderText="Processing Time" />
 <asp:BoundField DataField="appamount" HeaderText="Approved Amount" />
 </Columns>
 </asp:GridView>
 </td>
 </tr>
 

 <tr>
 <td colspan="4" class="gridheader">
 Patient Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style="width:25%">
 Patient Name</td>
 <td style="width:25%">
 <asp:Label ID="lblpname" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:25%">
 Age</td>
 <td style="width:25%">
 <asp:Label ID="lblage" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Corporate</td>
 <td >
 <asp:Label ID="lblcorporate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Sex</td>
 <td >
 <asp:Label ID="lblsex" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Employee ID</td>
 <td >
 <asp:Label ID="lblcid" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Employee Name</td>
 <td >
 <asp:Label ID="lblempname" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
     TPA/Payer</td>
 <td >
 <asp:Label ID="lbltpa" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Relation</td>
 <td >
 <asp:Label ID="lblrelation" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Policy No./Family Card No.</td>
 <td >
 <asp:Label ID="lblpolno" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Patient Payer/TPA ID</td>
 <td >
 <asp:Label ID="lbltpaid" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Patient IP No.</td>
 <td >
 <asp:Label ID="LBLIPNo" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Preauth Ref No.</td>
 <td >
 <asp:Label ID="lblpreqno" runat="server" ></asp:Label></td>
 </tr>
 <tr  >
  <td class="contentField">
Family Type
 </td>
  <td>
  <asp:Label ID="LblFamilyType" runat="server" ></asp:Label>
  </td>
  <td class="contentField">
Family Card Type
 </td>
  <td>
  <asp:Label ID="LblFamilyCardType" runat="server" ></asp:Label>
  </td>
 </tr>
 <tr>
  <td class="contentField">
 Village</td>
  <td>
  <asp:Label ID="LblVillage" runat="server"></asp:Label>
  </td>
  <td class="contentField">
  </td>
  <td>
  </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Address</td>
 <td >
 <asp:Label ID="lbladdr" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Policy/Product Type</td>
 <td >
 <asp:Label ID="lblpoltype" runat="server" ></asp:Label></td>
 </tr>
 
 <tr>
 <td class="contentField" >
 E-Mail ID</td>
 <td >
 <asp:Label ID="lblmail" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Mobile Number</td>
 <td >
 <asp:Label ID="lblmobile" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Medical Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Admission Ailment</td>
 <td colspan="3" >
 <asp:Label ID="lblaail" runat="server"></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Duration of Present Ailment</td>
 <td colspan="3" >
 <asp:Label ID="lbldurpail" runat="server"></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Earlier History of Present Ailment</td>
 <td colspan="3" >
 <asp:Label ID="lblehpail" runat="server"></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >
 Relevent Clinical Findings</td>
 <td colspan="3" >
 <asp:Label ID="lblrcf" runat="server"></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Whether present ailment is a<br />
 complication of any CHRONIC/ PRE-EXISTING disease/Operation</td>
 <td colspan="3" >
 <asp:Label ID="lblpay" runat="server"></asp:Label></td>
 
 </tr>
 <tr id="TR_dueAlcohol" runat="server">
<td class="contentField">
Whether present illness is due to 
</td>
<td colspan="3" >
  <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="content" Font-Size="9px">  
  </asp:CheckBoxList>
</td>
</tr>

 <tr>
 <td class="contentField" >
 B.P. </td>
 <td >
 <asp:Label ID="lblbp" runat="server"></asp:Label></td>
 <td class="contentField" >
 P. A. </td>
 <td >
 <asp:Label ID="lblpa" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 C.S.V. </td>
 <td >
 <asp:Label ID="lblcsv" runat="server"></asp:Label></td><td class="contentField" >
 R.S.</td>
 <td >
 <asp:Label ID="lblrs" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 Pulse</td>
 <td >
 <asp:Label ID="LblPulse" runat="server"></asp:Label></td> 
 <td class="contentField">CNS </td>
 <td >
 <asp:Label ID="LblCNS" runat="server"></asp:Label></td>
 </tr>

 <tr>
 <td class="gridheader" colspan="3" >
 Provisional Diagnosis
 </td>
 <td class="gridheader" >
 ICD 10 Code</td>
 </tr>
 <tr class="contentBack">
 <td colspan="3">
 <asp:Label ID="lblprodiag" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblicd" runat="server" ></asp:Label></td>
 </tr>
 
 
 <tr runat="server" id="ProvDiag1"> 
 <td colspan="3"> 
 <asp:Label ID="LBLPDIAGNOSIS2" runat="server" ></asp:Label> 
 </td> 
 <td > 
 <asp:Label ID="LBLICD2" runat="server" ></asp:Label> 
 </td> 
 </tr> 
 
 <tr runat="server" id="ProvDiag2" class="contentBack"> 
 <td colspan="3">
 <asp:Label ID="LBLPDIAGNOSIS3" runat="server" ></asp:Label> 
 </td> 
 <td >
 <asp:Label ID="LBLICD3" runat="server" ></asp:Label> 
 </td> 
 </tr> 
 
 <tr runat="server" id="ProvDiag3"> 
 <td colspan="3"> 
 <asp:Label ID="LBLPDIAGNOSIS4" runat="server" ></asp:Label> 
 </td> 

 <td > 
 <asp:Label ID="LBLICD4" runat="server" ></asp:Label> 
 </td> 
 </tr > 
 <tr runat="server" id="ProvDiag4" class="contentBack"> 
 <td colspan="3"> 
 <asp:Label ID="LBLPDIAGNOSIS5" runat="server" ></asp:Label> 
 </td> 
 <td > 
 <asp:Label ID="LBLICD5" runat="server" ></asp:Label> 
 </td> 
 </tr>
 
 
 <tr>
 <td class="gridheader" colspan="3">
 Proposed Line of Treatment
 </td>
 <td class="gridheader" >
     ICD PCS Code</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Investigations</td>
 <td   colspan="2" >
 <asp:Label ID="lblInvest" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="lblcpt" runat="server" ></asp:Label></td>
 </tr>
 <tr runat="server" id="TRPLT1" > 
 <td class= "contentField " >Intensive Care</td> 
 <td  colspan="2">
 <asp:Label ID="LBLINTENSIVECARE" runat="server" ></asp:Label> 
 </td> 
 <td >
 <asp:Label ID="LBLCPTCODE2" runat="server" ></asp:Label>
 </td> 
 </tr> 
 
 <tr runat="server" id="TRPLT2" class="contentBack"> 
 <td class= "contentField " >Medical Management</td> 
 <td  colspan="2">
 <asp:Label ID="LBLMEDICALMANGEMENT" runat="server" ></asp:Label> 
 </td> 
 <td >
 <asp:Label ID="LBLCPTCODE3" runat="server" ></asp:Label> 
 
 </td> 
 </tr> 
 
 <tr runat="server" id="TRPLT3"> 
 <td class= "contentField " >Surgical Management</td> 
 <td  colspan="2">
 <asp:Label ID="LBLSURGICALMANAGEMENT" runat="server" ></asp:Label> 
 </td> 
 <td >
 <asp:Label ID="LBLCPTCODE4" runat="server" ></asp:Label> 
 </td> 
 </tr> 
 
 <tr runat="server" id="TRPLT4" class="contentBack"> 
 <td class= "contentField " >Other Treatments</td> 
 <td  colspan="2">
 <asp:Label ID="LBLPROPOSEDOTHERS" runat="server" ></asp:Label> 
 </td> 
 <td >
 <asp:Label ID="LBLCPTCODE5" runat="server" ></asp:Label> 
 </td> 
 </tr> 
 <tr>
<td class="contentField">If surgery, type of Anesthesia
</td>
<td colspan="3"> 
    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="content">
    </asp:CheckBoxList>
</td>
</tr>
 
 <tr>
 <td class="gridheader" colspan="4" >
 Pre Existing Ailments
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Hypertension</td>
 <td  colspan="3">
 <asp:Label ID="lblhyper" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Diabetes</td>
 <td  colspan="3">
 <asp:Label ID="lbldiabet" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Heart Disease</td>
 <td  colspan="3">
 <asp:Label ID="lblheart" runat="server" > </asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 COPD</td>
 <td  colspan="3">
 <asp:Label ID="lblcopd" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Bronchail Asthma
 </td>
 <td  colspan="3">
 <asp:Label ID="lblastama" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 S.T.D./HIV</td>
 <td  colspan="3">
 <asp:Label ID="lblstd" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Pre8" runat="server">
 <td class="contentField" >
  Epilepsy</td>
 
 <td colspan="3" >
  <asp:Label ID="lblEpilepsy" runat="server" ></asp:Label>

 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre9" runat="server">
 <td class="contentField" >
  Cancer</td>
 
 <td colspan="3">
  <asp:Label ID="LblCancer" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_Pre10" runat="server">
 <td class="contentField" >
  Arthritis</td>
  <td colspan="3" >
 <asp:Label ID="lblarthiritis" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_Pre11" runat="server">
 <td class="contentField">
 Congenital Disease
 </td>
 <td><asp:Label ID="LblCongDisease" runat="server"></asp:Label></td>
 <td class="contentField" >
  Consanguineous Marriage
 </td>
 <td><asp:Label ID="LblConsagMarriage" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Other Diseases</td>
 <td  colspan="3">
 <asp:Label ID="lblothers" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Pre13" runat="server">
 <td class="contentField" >
 Alcohol/Drugs Intoxication
 </td>
 <td  colspan="3">
  <asp:Label ID="lbldrugs" runat="server" ></asp:Label>
  </td>
 </tr>
<tr id="TR_Pre14" runat="server">
<td class="contentField">Smoking History</td>
<td colspan="3">
<asp:Label ID="lblsmoking" runat="server"></asp:Label>
</td>
</tr>
 <tr>
 <td  colspan="4" >
 <table runat="server" id="TABLEMaternity" class="content"> 
 <tr> 
 <td class= "gridheader " colspan= "4 ">Maternity Details</td> 
 </tr> 
 <tr class= "contentField"> 
 <td style= "width: 200px; ">G</td> 
 <td style= "width: 200px; ">P</td> 
 <td style= "width: 200px; ">L</td> 
 <td style= "width: 200px; ">A</td> 
 </tr> 
 <tr > 
 <td >
 <asp:Label ID="LBLG" runat="server" ></asp:Label>
 </td> 
 <td> 
 <asp:Label ID="LBLP" runat="server" ></asp:Label> 
 </td> 
 <td > 
 <asp:Label ID="LBLL" runat="server" ></asp:Label> 
 </td> 
 <td > 
 <asp:Label ID="LBLA" runat="server" ></asp:Label> 
 </td> 
 </tr> 
 <tr class="contentBack"> 
 <td class= "contentField">LMP</td> 

 <td > 
 <asp:Label ID="LBLLMP" runat="server" ></asp:Label> 
 </td> 
 <td class= "contentField ">EDD</td> 
 <td > 
 <asp:Label ID="LBLEDD" runat="server" ></asp:Label> 
 </td> 
 </tr> 
 <tr> 
 <td class= "contentField " >Expected</td> 
 <td >
 <asp:Label ID="LBLEXPECTED" runat="server" ></asp:Label>
 </td> 
 <td > 
 </td> 
 <td ></td> 
 </tr>
 </table> 
 </td>
 </tr>
 <tr>
 <td  colspan="4">
 <table class="content" style="width:100%">
 <tr>
 <td class="gridheader" colspan="4" >
 In case of RTA/Accident 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField"  style="width:25%">
 Cause of Injury</td>
 <td  style="width:25%">
 <textarea id="txtinjuri" rows="4" runat="server" style="width:95%" readonly="readOnly"   cols="4"></textarea>
 </td>
 <td class="contentField"  style="width:25%">
 Date of Accident</td>
 <td >
 <asp:Label ID="txtinjurydate" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td >
 <span class="contentField">F.I.R/M.L.C/ Doc Certificate</span></td>
 <td >
 <asp:Label ID="lblfir" runat="server" ></asp:Label></td>
 <td class="contentField" >

 </td>
 <td >
 </td>
 </tr>
 </table>
 </td>
 </tr>

 <tr>
 <td class="gridheader" colspan="4" >
 Hospital Information
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Admission Date</td>
 <td >
 <asp:Label ID="lbladate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Treating Doctor</td>
 <td >
 <asp:Label ID="lbldoctor" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Discharge Date</td>
 <td >
 <asp:Label ID="lblddate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Registration No.</td>
 <td >
 <asp:Label ID="lblregistrationno" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Duration Stay</td>
 <td >
 <asp:Label ID="lbldurstay" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Doctor's Phone No.</td>
 <td >
 <asp:Label ID="lbldphone" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Room Type</td>
 <td >
 <asp:Label ID="lblrtype" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Request Type</td>
 <td class="blueContentBold" >
 <asp:Label ID="lblreqtypeh" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Room Rent/Day</td>
 <td >
 <asp:Label ID="lblrrent" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Doctor Fees</td>
 <td >
 <asp:Label ID="lbldfee" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Medicine &amp; Consumables</td>
 <td >
 <asp:Label ID="lblmedicine" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td >
 <asp:Label ID="lblicharge" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Surgeon Charges</td>
 <td >
 <asp:Label ID="LblSurgeonCharges" runat="server" ></asp:Label>
</td>
 <td class="contentField" >
 Assistant Surgeon Charges</td>
 <td >
 <asp:Label ID="LblAsstSurgeon" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
Anesthesia Charges</td>
 <td >
 <asp:Label ID="LblAnesthesia" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 OT Charges</td>
 <td >
 <asp:Label ID="lblexpen" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField"  >
 Implant Name</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblImplantName" runat="server"></asp:Label>
 </td>
  <td class="contentField"  >
 Implant Charges</td>
 <td class="bluecontentbold" >
 <asp:Label ID="LblImplantCharges" runat="server"></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Consumables Charges</td>
 <td >
 <asp:Label ID="LblConsumables" runat="server" ></asp:Label>
 
 </td>
 <td class="contentField" >
 Diet Charges</td>
 <td >
 <asp:Label ID="lblDiet" runat="server" ></asp:Label>
 </td>
 
 </tr>
 <tr>
  <td class="contentField" >
 BedSide Procedure Charges</td>
 <td >
 <asp:Label ID="LblBedsidecharges" runat="server" ></asp:Label>
 </td>

 <td class="contentField" >
 Other Charges</td>
 <td >
 <asp:Label ID="lblhosinfoothers" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Package Description : Charges</td>
 <td class="bluecontentbold"  colspan="3">
 <asp:Label ID="lblPackageRate" runat="server"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Treatment Cost</td>
 <td class="blueContentBold" >
 <asp:Label ID="lbltcost" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Treatment Cost (In Words)</td>
 <td class="blueContentBold" >
 <asp:Label ID="lblcinwords" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Case Sheet</td>
 <td colspan="3" >
 <asp:Label ID="lblcasesheet" runat="server"></asp:Label>
 </td>
 </tr>
 
 
 <tr>
 <td colspan="4" >
 <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged" >
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Files" >
 <HeaderStyle Width="300px" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="300px" />
 </asp:BoundField>
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" >
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 Processing Time Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Submission Time</td>
 <td >
 <asp:Label ID="lbluptime" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Authorised Time</td>
 <td >
 <asp:Label ID="lblauthtime" runat="server" ></asp:Label></td>
 </tr>
<tr runat="server" id="TR_CAP0">
 <td colspan="4" class="gridheader" >
 Payer/TPA CAP Details</td>
 </tr>
 <tr class="contentBack" runat="server" id="TR_CAP1">
 <td class="contentField" >
 Room Charges/Day CAP</td>
 <td >
 <asp:Label ID="txtrrent" runat="server" ></asp:Label></td>
 <td class="contentField" >ICU Charges/Day CAP
 </td>
 <td><asp:Label ID="LblICUCap" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField">
 Medicine Charges CAP</td>
 <td >
 <asp:Label ID="LblmedicineCAP" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Investigation Charges CAP</td>
 <td >
 <asp:Label ID="LblInvestigationCAP" runat="server" ></asp:Label></td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField" >
 Surgeon Charges CAP</td>
 <td >
 <asp:Label ID="LblsurgeonCAP" runat="server" ></asp:Label>
</td>
 <td class="contentField" >
 Assistant Surgeon Charges CAP</td>
 <td>
 <asp:Label ID="LblAsstSurgeonCAP" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
Anesthesia Charges CAP</td>
 <td >
 <asp:Label ID="LblAnesthesiaCAP" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 OT Charges CAP</td>
 <td >
 <asp:Label ID="LblOTCAP" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack" runat="server" id="TR_CAP2">
 <td class="contentField" >Consultation Charges CAP
 </td>
 <td >
 <asp:Label ID="txtdfee" runat="server" ></asp:Label></td>

 <td class="contentField" >Other Charges CAP</td>
 <td><asp:Label ID="txtothers" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
Duration of Stay(Days) CAP</td>
 <td >
 <asp:Label ID="lblDurationCAP" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 OT Package CAP</td>
 <td >
 <asp:Label ID="lblOTPackageCAP" runat="server" ></asp:Label></td>
 </tr>
 <tr> 
 <td colspan="4" class="gridheader" >
 Payer/TPA Approved Details</td>
 </tr>
 <tr class="contentBack" runat="server" id="TR_Auth">
 <td class="contentField">
 Authorization No.</td>
 <td >
 <asp:Label ID="lblauthorisation" runat="server" ></asp:Label></td>
 <td >
 
 </td>
 <td >
 <asp:Label ID="lblreqtypet" runat="server"></asp:Label></td>
 
 </tr>
 <tr>
 <td class="contentField" >Claim No.
 </td>
 <td >
 <asp:Label ID="LblClaimno" runat="server"></asp:Label></td>
 <td class="contentField" >File No.
 </td>
 <td ><asp:Label ID="Lblfileno" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="gridheader">
 <td >Co-Payment</td>
 <td>Co-Payment Type</td> 
 <td>Co-Payment % / Absolute</td>
 <td>Co-Payment Remarks</td>
 </tr>
 <tr>
 <td>
 <asp:Label ID="LblCopayment" runat="server"></asp:Label>
 
 </td>
 <td><asp:Label ID="lblCopayType" runat="server"></asp:Label>
 </td>
 <td>
 <asp:Label ID="lblCopayPercent" runat="server"></asp:Label> / <asp:Label ID="LblAbsValue" runat="server"></asp:Label>
 </td>
 <td>
 <asp:Label ID="lblCoPayRemarks" runat="server"></asp:Label>
 </td>
 </tr>
 <tr runat="server" id="TR_AppAmt0">
 <td class="contentField" >
 Approved Amount
 </td>
 <td class="bluecontentBold" >
 <asp:Label ID="txtappamount" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Approved Amount in words</td>
 <td class="bluecontentBold" >
 <asp:Label ID="amountinwords" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Status</td>
 <td class="bluecontentBold" >
 <asp:Label ID="LBLstatus" runat="server" ></asp:Label></td>
 <td class="contentField">
 Approved By</td>
 <td >
 <asp:Label ID="llblappname" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Remarks</td>
 <td colspan="3" >
 <textarea id="txtaremarks" runat="server" readonly="readOnly" style="width: 98%;" rows="4" cols="4"></textarea>
 </td> 
 </tr>
 </table>
</asp:Content>
