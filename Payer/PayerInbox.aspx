<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerInbox.aspx.cs" Inherits="Payer_PayerInbox" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
<script type="text/javascript">

var iframeids=["_ddajaxtabsiframe-countrydivcontainer"]

var iframehide="no"

function resizeCaller() 
{
 var dyniframe=new Array()
 for (i=0; i<iframeids.length; i++)
 {
 if (document.getElementById)
 resizeIframe(iframeids[i])
 //reveal iframe for lower end browsers? (see var above):
 if ((document.all || document.getElementById) && iframehide=="no")
 {
 var tempobj=document.all? document.all[iframeids[i]] : document.getElementById(iframeids[i])
 tempobj.style.display="block"
 }
 }
}

function resizeIframe(frameid)
{
 
var currentfr=document.getElementById(frameid)
var FFextraHeight="1";
 if (currentfr && !window.opera)
 { 
 currentfr.style.display="block" 
 
 if (currentfr.contentDocument && currentfr.contentDocument.body.offsetHeight) //ns6 syntax
 {
 currentfr.height = currentfr.contentDocument.body.offsetHeight+FFextraHeight; 
 } 
 else if (currentfr.Document && currentfr.Document.body.scrollHeight)
 {
 currentfr.height = currentfr.Document.body.scrollHeight; 
 }
 
 }
 else
 {
 var ffheight=document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight;
 ffheight=ffheight+'px';
 document.getElementsByTagName("iframe").item(0).style.height=ffheight; 
 }
}

function readjustIframe(loadevt) 
{
 var crossevt=(window.event)? event : loadevt
 var iframeroot=(crossevt.currentTarget)? crossevt.currentTarget : crossevt.srcElement
 if (iframeroot)
 resizeIframe(iframeroot.id);
}

function loadintoIframe(iframeid, url)
{
 if (document.getElementById)
 document.getElementById(iframeid).src=url
 
}

if (window.addEventListener)
{
 window.addEventListener("load", resizeCaller, false) 
}
else if (window.attachEvent)
{
 window.attachEvent("onload", resizeCaller) 
 
 }
else
{
 window.onload=resizeCaller 
 }
</script>
 
</head>
<body ondragstart="return false" draggable="false" >
 <table style="width: 100%; text-align:left" class="contents" cellpadding="0" cellspacing="0">
 <tr >
 <td align="right" >
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
  &nbsp; &nbsp; <a href="../UserManagement/Logout.aspx"> Log-Out</a></td>
 </tr>
<tr style="background-color:#f8f8ff; font-size:9px" >
<td class="glowingtabs" > 
<ul id="ddtabs2" >
<li><a href="PayerMember.aspx" target="enrollment"  class="selected" id="a_payermem" runat="server"><span>Members</span></a></li>
<li><a href="PolicySearchUpdate.aspx" rel="#iframe"  runat="server" id="a_policyno" visible="false"><span>Policy Search</span></a></li>
<li><a href="PayerPolicy.aspx" rel="#iframe"  runat="server" id="a_policy" visible="false"><span>Policy Products</span></a></li>
<li><a href="PayerAccount.aspx" rel="#iframe" runat="server" id="a_Account" visible="false"><span>Accounts</span></a></li>
<li><a href="PayerBranch.aspx" rel="#iframe" runat="server" id="a_branch" visible="false"><span>Branch</span></a></li>
<li><a href="PayerAgent.aspx" rel="#iframe" runat="server" id="a_agent" visible="false" ><span>Agents</span></a></li>
<li><a href="AgentCardsGiven.aspx" rel="#iframe" runat="server" id="a_agentcard" visible="false" ><span>Agents Cards Assignment</span></a></li>
<li><a href="AgentPayOut.aspx" rel="#iframe" runat="server" id="a_agentpay" visible="false" ><span>Agents PayOut</span></a></li>
<li><a href="AgentPayOutRule.aspx" rel="#iframe" runat="server" id="a_agentpayrules" visible="false" ><span>Agents PayOut Rules</span></a></li>
<%--<li><a href="PreAuthPayer.aspx"  target="_blank"   runat="server" id="a_newpreauth" visible="false"><span>New Pre-Auth</span></a></li>--%>
<li><a href="../CGHS/EmergencyDraftInbox.aspx" rel="#iframe" runat="server" id="a_emergencyDraftinbx"><span>Emergency Drafts</span></a></li>
<li><a href="../CGHS/Emergency_PreauthDraft.aspx" rel="#iframe" runat="server" id="a_newpreauth" visible="false"><span>New Pre-Auth</span></a></li>
<li><a href="~/CGHS/PPNMISDataEmergency.aspx" rel="#iframe" runat="server" id="a_emergencyMis" visible="false"><span>iSprint MIS</span></a></li>

<li><a href="../OP_CGHS/OP_EmergencyDraftInbox.aspx" rel="#iframe" runat="server" id="a_emergencyDraftinbx_dc" visible="false"><span>DC Emergency Drafts</span></a></li>
<li><a href="../OP_CGHS/OP_Emergency_PreauthDraft.aspx" rel="#iframe" runat="server" id="a_newpreauth_dc" visible="false"><span>DC New Pre-Auth</span></a></li>
<li><a href="~/OP_CGHS/OP_PPNMISDataEmergency.aspx" rel="#iframe" runat="server" id="a_emergencyMis_dc" visible="false"><span>DC iSprint MIS</span></a></li>

<li><a href="PreAuthPayerInbox.aspx" rel="#iframe"   runat="server" id="a_preauthsearch"  ><span>Search Pre-Auth</span></a></li>
<li><a href="ClaimsPayer.aspx" rel="#iframe"   runat="server" id="a_newclaim"   ><span>Search Claim</span></a></li>
<li><a href="ReImburseClaims.aspx?ctype=IP"  rel="#iframe" runat="server" id="a_newReImb"><span>New IP Re-Imbursement</span></a></li>
<li><a href="ReImburseClaims.aspx?ctype=OP"  rel="#iframe" runat="server" id="a_OP" visible="false"><span>New OP Re-Imbursement</span></a></li>
<li><a href="ReImburseClaims.aspx?ctype=SP"  rel="#iframe" runat="server" id="a_SP" visible="false"><span>New Special Claim</span></a></li>

<li><a href="../PPN/TPA/UI/TPAInbox.aspx"  target="preauth"   runat="server" id="a_preauth" ><span>Pre-Auth</span></a></li>
<li><a href="../PPN/TPA/UI/TPAClaimInbox.aspx"   target="claim"  runat="server" id="a_claim" ><span>Claims</span></a></li>

<li><a href="../hConnect/ClaimsHomehCon.aspx"  target="reimbursment" runat="server" id="a_Reimb" ><span>Re-Imbursement Claims</span></a></li>
<li><a href="FM_Inbox.aspx"  runat="server" id="a_fm" visible="false"  target="epayment"><span>e-Payment</span></a></li>

<li><a href="UploadMemberPolicyExcel.aspx" runat="server" id="a_policyUpload" rel="#iframe"><span>Member Policy Upload</span></a></li>

<li><a href="UploadMemberExcel.aspx" runat="server" id="a_membupload" rel="#iframe"><span>Member Bulk Upload</span></a></li>
<li><a href="UploadClaimsExcel.aspx" runat="server" id="a_claimupload" rel="#iframe"  ><span>Claims Bulk Upload</span></a></li>
<li><a href="BulkCancellationMember.aspx" runat="server" id="a_bulkCancel" rel="#iframe" visible="false"><span>Bulk DeActivation</span></a></li>

<li><a href="../LabSync/ICDPCSRateStayDocICUPharmaValidation.aspx" runat="server" rel="#iframe" id="a_pkgrule"  visible="false"><span>Package Rules</span></a></li>
<li><a href="PackageClaimsBillDataAnalysis.aspx" runat="server" rel="#iframe" id="a_pkgruledata"  visible="false"><span>Package Rules Profiler</span></a></li>
<li><a href="../LabSync/ClaimsPackageRuleDataBulkImport.aspx" runat="server" rel="#iframe" id="a_bulk" visible="false"><span>Bulk Import of Package Rules</span></a></li>
<li><a href="../LabSync/ClaimsHealthPolicySection.aspx" runat="server" rel="#iframe" id="a_polSec" visible="false"><span>Policy Sections</span></a></li>
<li><a href="RuleSectionAffiliation.aspx" runat="server" rel="#iframe" id="a_rulesecaff" visible="false" ><span>Rule Section Affiliation</span></a></li>

<li><a href="../LabSync/ClaimsValidationScoreCardWeight.aspx" runat="server" rel="#iframe" id="a_score" visible="false" ><span>Scorecard Weights</span></a></li>
<li><a href="../LabSync/VillageCardFamilyMaster.aspx" runat="server" rel="#iframe" id="a_villagecard" visible="false" ><span>Village, Family & Card Master</span></a></li>
<li><a href="../LabSync/GroupDivisionMaster.aspx" runat="server" rel="#iframe" id="a_groupmaster" visible="false"><span>Group Master</span></a></li>
<li><a href="../LabSync/SpecialClaimTypeMaster.aspx" runat="server" rel="#iframe" id="a_special" visible="false"><span>Special Claim Type</span></a></li>
<li><a href="ManagePayerZone.aspx" runat="server" rel="#iframe" id="a_zone" visible="false"><span>Zone</span></a></li>
<li><a href="RoomTypeMaster.aspx" runat="server" rel="#iframe" id="a_roomtype" visible="false"><span>Room Type</span></a></li>
<li><a href="../LabSync/PayerTPAInsurerAffiliation.aspx" runat="server" rel="#iframe" id="a_tpaAff" visible="false"><span>Insurer & TPA Affiliation</span></a></li>
<li><a href="../LabSync/CorporateInbox.aspx" id="a_corp" rel="#iframe" runat="server" visible="false"><span>Corporate</span></a></li>
<li><a href="Print_eCard.aspx" runat="server" id="a_ecard" rel="#iframe"><span>Print & eCard</span></a></li>

<li><a href="../LabSync/PreAuthClaimsAgingMaster.aspx" runat="server" rel="#iframe" id="a_aging" visible="false"><span>Aging Master</span></a></li>
<li><a href="../LabSync/PackageICD10Mapping.aspx" runat="server" rel="#iframe" id="a_pkgicd" visible="false"><span>Package & ICD Mapping</span></a></li>
<li><a href="PayerMIS.aspx" runat="server" id="a_mis" ><span>MIS</span></a></li>
<li><a href="../PPN/TPA/UI/SMS_MIS.aspx" runat="server" id="a_SMSMIS" target="_blank" visible="false"><span>SMS MIS</span></a></li>
<li><a href="../PPN/TPA/UI/Mail_MIS.aspx" runat="server" id="a_MailMIS" target="_blank" visible="false"><span>Mail MIS</span></a></li>
<li><a href="../CGHS/PPNMIS.aspx" runat="server" id="a_claimmis" visible="false" ><span>Claim MIS</span></a></li>
<li><a href="../PPN/TPA/UI/PreauthReset.aspx" runat="server" id="a_PreauthData" visible="false" target="_blank"><span>Reset Preauth Data</span></a></li>
<li><a href="PayerMasters.aspx" runat="server" id="a_master" visible="false" ><span>Masters</span></a></li>
<li><a href="http://115.249.172.177:8084/TANHINSAPPLET" id="a_smartdraft" runat="server"  target="smartcarddraft" visible="false"><span>TN Scheme Members- New</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe"><span>Profile</span></a></li>
</ul>
 </td>
 </tr>
 <tr>
 <td >
 <div id="countrydivcontainer" style="width:100%;border-bottom: 1px solid #7e9fff; height:auto;margin-top:5px;" >
 
 </div> 
 </td> 
 </tr>
 
 <script type="text/javascript">
var countries=new ddajaxtabs("ddtabs2", "countrydivcontainer")
countries.setpersist(false)
countries.setselectedClassTarget("link") 
countries.init()

</script>
 </table>
</body>
</html>
