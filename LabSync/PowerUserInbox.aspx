<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PowerUserInbox.aspx.cs" Inherits="LabSync_Default" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Entity & User Management Platform </title>
 <link rel="stylesheet" href="../stylesync.css" type="text/css" />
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
 <td > <img alt="" src="" runat="server" id="hconlogo" /></td>
 <td style="width: 95%;">
 <table style="width:100%;">
 <tr>
<td align="right" >
<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>  
 Welcome &nbsp;<a href="../UserManagement/Logout.aspx"> Log-Out </a> </td>
 </tr>
<tr style="background-color:#f8f8ff; font-size:9px" >
<td class="glowingtabs" valign="bottom" > 
<ul id="ddtabs2" >
<li><a href="ManageEntity.aspx" rel="#iframe" class="selected"><span>Entity</span></a></li>
<li><a href="ManageUsers.aspx" rel="#iframe" ><span>Users</span></a></li>
<li><a href="ManageAff.aspx" rel="#iframe"><span>Affiliation</span></a></li>
<li><a href="ManageExpenditureAff.aspx" runat="server" id="a_expenditure" rel="#iframe" visible="false"><span>Expenditure Affiliation</span></a></li>
<li><a href="cst_affiliation.aspx" rel="#iframe"><span>Claims Service Type Affiliation</span></a> </li>
<li><a href="../hConnect/hConImageLogo.aspx" rel="#iframe" runat="server" id="a_entitylogo" visible="false" ><span>Entity Logo</span></a></li>
<li><a href="../HealthsprintAdmin/MISDownloadTrail.aspx" runat="server" id="a_mistrail"  visible="false"  rel="#iframe"><span>MIS Download Trail</span></a></li>
<li><a href="../HealthsprintAdmin/RoleAppLimit.aspx" rel="#iframe" runat="server" id="a_roleapp"  visible="false" ><span>Role Approval Limit</span></a></li>
<li><a href="../Payer/ExcelTemplateMember.aspx" runat="server" id="a_payerexcel" visible="false" rel="#iframe"><span>Payer Excel Template</span></a></li>
<li><a href="../Payer/ExcelPolTemplateMember.aspx" runat="server" id="a_policyexcel" visible="false" rel="#iframe"><span>Policy Excel Template</span></a></li> 
<li><a href="../HealthsprintAdmin/CGHS_DispensaryData.aspx" runat="server" id="a_payerzone"  visible="false"  rel="#iframe"><span>Payer Zones</span></a></li>
<li><a href="TaxationMaster.aspx" runat="server" id="a_incometax"  visible="false"  rel="#iframe"><span>Income Tax</span></a></li>
<li><a href="../hComm/TaxRateData.aspx" runat="server" id="a_tax"  visible="false"  rel="#iframe"><span>Tax Rate</span></a></li>
<li><a href="TaxServiceTDS_Insurance.aspx" runat="server" rel="#iframe" id="a_tds" visible="false" ><span>TDS</span></a></li>
<li><a href="HealthInsuranceScheme.aspx" rel="#iframe" runat="server" id="a_health" visible="false"><span>Health Scheme</span></a></li>
<li><a href="EnablePayerValidatorRole.aspx" rel="#iframe" runat="server" id="a_validator" visible="false"><span>Validator WorkFlow</span></a></li>
<li><a href="EnablePayerClaimsHeadPayment.aspx" rel="#iframe" runat="server" id="a_claimshead" visible="false"><span>Claims Head WorkFlow</span></a></li>
<li><a href="ClaimsAdjudicationEnable.aspx" rel="#iframe" runat="server" id="a_claimsadjudication" visible="false"><span>Claims Adjudication Engine</span></a></li>
<li><a href="ManageInvoice.aspx" rel="#iframe" runat="server" id="a_branch" visible="false" ><span>Platform Enablement & Invoices</span></a></li>
<li><a href="MoUEntity.aspx" rel="#iframe" runat="server" id="a_mou" ><span>Entity MoUs</span></a></li>
<li><a href="../Payer/ManagePayerZone.aspx" rel="#iframe" runat="server" id="a_Zone" visible="false"><span>Zone</span></a></li>
<li><a href="entityMemberDistrict.aspx" rel="#iframe" runat="server" id="a_district" visible="false"><span>Districts</span></a></li>
<li><a href="PayerWelfareBoard.aspx" rel="#iframe" runat="server" id="a_borad" visible="false"><span>Welfare Board</span></a></li>
<li><a href="CategoryMaster.aspx" rel="#iframe" runat="server" id="a_packageCategory" visible="false"><span>Package Category Master</span></a></li>
<li><a href="PackageSpecialityMaster.aspx" rel="#iframe" runat="server" id="a_PackgSpeality" visible="false"><span>Package Speciality Master</span></a></li>
<li><a href="PackageSpecialityMapping.aspx" rel="#iframe" runat="server" id="a_package" visible="false"><span>Package Mapper</span></a></li>
<li><a href="PowerUserEntityAff.aspx" rel="#iframe" runat="server" id="a_powerAff" visible="false"><span>Power User Affiliation</span></a></li>
<li><a href="BulkPackageRateUpdate.aspx" rel="#iframe" runat="server" id="a_pkgRate" visible="false"><span>Package Rate Update</span></a></li>
<li> <a href="../PPN/TPA/UI/TPAPackageInfo.aspx" runat="server" id="a_pkgInfo" visible="false" target="pkg"><span>Package Management</span></a> </li>
 <%--<li><a href="../PPN/TPA/UI/TPANewPackage.aspx" runat="server" id="a_NewPkg" visible="false"><span>Enter New Package</span></a>  </li>
 <li><a href="../LabSync/BulkImportPackagePPN.aspx" runat="server" id="a_bulkimport" target="a_bulkimport" visible="false"> <span>Bulk Package Import</span></a> </li> 
--%>
<li><a href="UploadLogoStyle.aspx" rel="#iframe" runat="server" id="a_logoupload" visible="false"><span>Logo Upload</span></a></li>
<li><a href="webfolderEntity.aspx" rel="#iframe" runat="server" id="a_webfolder" visible="false"><span>Webfolder</span></a></li>
<li><a href="Banks.aspx" rel="#iframe" runat="server" id="a_bank" visible="false"><span>Banks</span></a></li>
<li><a href="XMLMapping.aspx" runat="server" rel="#iframe" id="a_FMapper" visible="false" ><span>Field Mapper</span></a></li>
<li><a href="TaxMaster.aspx" runat="server" rel="#iframe" id="a_saletax" visible="false" ><span>Sales Tax</span></a></li>
<li><a href="ClaimsValidationEnable.aspx" runat="server" rel="#iframe" id="a_vengine" visible="false" ><span>Validation Engine</span></a></li>
<li><a href="ClaimsValidationRules.aspx" runat="server" rel="#iframe" id="a_vrules" visible="false" ><span>Validation Rules</span></a></li>
<li><a href="ClaimsHealthPolicySection.aspx" runat="server" rel="#iframe" id="a_polsection" visible="false" ><span>Policy Section</span></a></li>
<li><a href="ICDPCSRateStayDocICUPharmaValidation.aspx" runat="server" rel="#iframe" id="a_pkgrule" visible="false"><span>Package Rules</span></a></li>
<li><a href="ICDCodesPCSAff.aspx" runat="server" rel="#iframe" id="a_pkgAFF" visible="false" ><span>ICDPCS Affiliation</span></a></li>
<li><a href="ClaimsValidationScoreCardWeight.aspx" runat="server" rel="#iframe" id="a_score" visible="false" ><span>Scorecard Weights</span></a></li>
<li><a href="SMSEmailFooterMsg.aspx" runat="server" rel="#iframe" id="a_footer" visible="false"><span>SMS Footer</span></a></li>
<li><a href="../Payer/BulkCancellationMember.aspx" runat="server" id="a_bulkCancel" rel="#iframe" visible="false"><span>Bulk Activation/ DeActivation</span></a></li>
<li><a href="PEDMaster.aspx" runat="server" rel="#iframe" id="a_ped" visible="false"><span>PED</span></a></li>
<li><a href="WebFormMaster.aspx" runat="server" rel="#iframe" id="a_webform" visible="false"><span>WebForm Master</span></a></li>
<li><a href="ControlIDMaster.aspx" runat="server" rel="#iframe" id="a_controlid" visible="false"><span>ControlID Master</span></a></li>
<li><a href="LabelTextMaster.aspx" runat="server" rel="#iframe" id="a_label_text_master" visible="false"><span>Label Text Master</span></a></li>
<li><a href="RoleBasedAccessAuthorization.aspx" runat="server" rel="#iframe" id="a_authorization" visible="false"><span>WebForm Access Authorization</span></a></li>
<li><a href="UpdateLockTime.aspx" runat="server" rel="#iframe" id="a_lock"><span>Lock Duration</span></a></li>
<li><a href="EventLogManagement.aspx" runat="server" rel="#iframe" id="a_event" visible="false"><span>Event Log</span></a></li>
<li><a href="../Payer/EmployerCorporateKeywords.aspx" runat="server" rel="#iframe" id="a_corp_keyword" visible="false"><span>Corporate Name Keyword</span></a></li>
<li><a href="TollFreeFaxNumPayer.aspx" runat="server" rel="#iframe" id="a_payerfax" visible="false"><span>Payer Fax & Email</span></a></li>
<li><a href="EnableAgentWorkflow.aspx" runat="server" rel="#iframe" id="a_agentworkflow" visible="false"><span>Agent WorkFlow</span></a></li>
<li><a href="PowerUserMIS.aspx" runat="server" id="a_mis" ><span>User MIS</span></a></li>
<li><a href="PowerUserEqMIS.aspx" runat="server" id="a_eqmis" ><span>Equipment MIS</span></a></li>
<li><a href="Email_SMSConfig.aspx" runat="server" rel="#iframe" id="a_email_sms_config" visible="false"><span>Email & SMS Config</span></a></li>
<li><a href="Ftpserverconfig.aspx" runat="server" rel="#iframe"  id="a_ftpconfig" visible="false" ><span>Ftp Server Config</span></a></li>
<li><a href="ReferralTypeMaster.aspx" runat="server" rel="#iframe" id="a_referral_type" visible="false"><span>Referral Type Master</span></a></li>
<li><a href="AutoMisEmailAffilation.aspx" runat="server" rel="#iframe"  id="a_auto_misemail" visible="false"><span>Auto MIS Email Affiliation</span></a></li>
<%--<li><a href="AuditTrailMisEmail.aspx" runat="server" rel="#iframe"  id="a_misaudittrail" visible="false"><span>Auto MIS Email Audit Trail</span></a></li>--%>
<li><a href="../MastersNew/MasterType.aspx" runat="server" rel="#iframe"  id="a1MasterType" visible="false"><span>Master Type</span></a></li>
<li><a href="../MastersNew/MasterTypeData.aspx" id="a_master_type_data" rel="#iframe" runat="server" visible="false"><span>Misc. Masters(Central)</span></a></li>
<li><a href="../MastersNew/MasterTypeAffiliation.aspx" runat="server" rel="#iframe" id="a_mastertype_aff" visible="false" ><span>Masters Type Affiliation</span></a></li>
<li><a href="../MastersNew/MasterTypeAffiliationDataSet.aspx" runat="server" rel="#iframe" id="a_master_aff_data" visible="false"><span>Masters Type Affiliation Data(Central)</span></a></li>
<li><a href="hCommPowerMasters.aspx" runat="server"  id="a_hcomm" visible="false"><span>hComm Masters</span></a></li>
<li><a href="../UserAttendance/UserAttendanceMIS.aspx" runat="server"  id="a1_UserAttendence" visible="false"><span>User Attendence</span></a></li>
<li><a href="../CGHS/ClaimBillCustomizationMsater.aspx" rel="#iframe" runat="server"  id="ClaimBillCustomization" visible="false"><span>Claim Bill Customization</span></a></li>
<li><a href="../PPN/TPA/UI/SMS_MIS.aspx" runat="server" id="a_SMSMIS" target="_blank" visible="false"><span>SMS MIS</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" runat="server" rel="#iframe" id="a_profile"><span>Profile</span></a></li>
</ul>
 </td>
 </tr> 
 </table></td>
 </tr>
 <tr>
 <td colspan="2" >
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
