<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMasters.aspx.cs" Inherits="Payer_PayerInbox" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer Masters Management Platform </title>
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
<tr style="background-color:#f8f8ff; font-size:10px" >
<td class="glowingtabs" > 
<ul id="ddtabs2" >
<li><a href="../LabSync/CorporateInbox.aspx" id="a_corp" rel="#iframe" runat="server"><span>Corporate</span></a></li>
<li><a href="../LabSync/PayerTPAInsurerAffiliation.aspx" runat="server" rel="#iframe" id="a_tpaAff" ><span>Insurer & TPA Affiliation</span></a></li>

<li><a href="../LabSync/ClaimsHealthPolicySection.aspx" runat="server" rel="#iframe" id="a_polSec"  ><span>Policy Sections</span></a></li>
<li><a href="RuleSectionAffiliation.aspx" runat="server" rel="#iframe" id="a_rulesecaff"   ><span>Rule Section Affiliation</span></a></li>
<li><a href="../LabSync/ClaimsValidationScoreCardWeight.aspx" runat="server" rel="#iframe" id="a_score"   ><span>Scorecard Weights</span></a></li>
<li><a href="../LabSync/entityMemberTaluk.aspx" runat="server" rel="#iframe" id="a_taluk" ><span>Taluk Master</span></a></li>
<li><a href="../LabSync/VillageCardFamilyMaster.aspx" runat="server" rel="#iframe" id="a_villagecard"   ><span>Village, Family & Card Master</span></a></li>
<li><a href="../LabSync/GroupDivisionMaster.aspx" runat="server" rel="#iframe" id="a_groupmaster"  ><span>Group Master</span></a></li>
<li><a href="../LabSync/SpecialClaimTypeMaster.aspx" runat="server" rel="#iframe" id="a_special"  ><span>Special Claim Type</span></a></li>
<li><a href="ManagePayerZone.aspx" runat="server" rel="#iframe" id="a_zone"  ><span>Zone</span></a></li>
<li><a href="RoomTypeMaster.aspx" runat="server" rel="#iframe" id="a_roomtype"  ><span>Room Type</span></a></li>
<li><a href="../LabSync/PreAuthClaimsAgingMaster.aspx" runat="server" rel="#iframe" id="a_aging"  ><span>Aging Master</span></a></li>
<li><a href="../LabSync/PackageICD10Mapping.aspx" runat="server" rel="#iframe" id="a_pkgicd"  ><span>Package & ICD Mapping</span></a></li>
<li><a href="PolicyFamilyPremium_SAMaster.aspx" runat="server" rel="#iframe" id="a_FamilyPrm" ><span>Family Premium Calculator</span></a></li>
<li><a href="PolicyMemberPremium_SAMaster.aspx" runat="server" rel="#iframe" id="a_MemPrm" ><span>Member Premium Calculator</span></a></li>
<li><a href="PenaltyMaster.aspx" runat="server" rel="#iframe" id="a_penalty" ><span>Delay Penalty Master</span></a></li>
<li><a href="../LabSync/IdCardTemplateMaster.aspx" id="a_idTemplate" rel="#iframe" runat="server" visible="false"><span>Id Card Template</span></a></li>
<li><a href="AgentTypeMaster.aspx" id="a_agenttype" rel="#iframe" runat="server"><span>Agent Type</span></a></li>
<li><a href="EmployeeGradeMaster.aspx" id="a_empgrade" rel="#iframe" runat="server"><span>Employee Grade</span></a></li>
<li><a href="ClaimProcessFees.aspx" id="a_processfees" rel="#iframe" runat="server"><span>Claim Process Fees & Service Tax</span></a></li>
<li><a href="TaxPayeeAccounts.aspx" rel="#iframe" runat="server" id="a_taxPayeeAcc"><span>Payee Account</span></a></li>
<li><a href="OtherDeductionAffiliation.aspx" rel="#iframe" runat="server" id="a_OtherAccAffi"><span>Other Account Affiliation</span></a></li>
<li><a href="OtherDuduction.aspx" rel="#iframe" runat="server" id="a_otherDeduction"><span>Other Deduction</span></a></li>
<li><a href="ID_Prefix_SuffixMaster.aspx" id="a_prefix" rel="#iframe" runat="server"><span>ID Prefix and Suffix Master</span></a></li>
<li><a href="ZoneGroupId.aspx" id="a_ZoneGroup" rel="#iframe" runat="server"><span>Zone Groups</span></a></li>
<li><a href="ZoneGroupZonesAff.aspx" id="azonegroup_aff" rel="#iframe" runat="server"><span>Zone Group and Zone Affiliation</span></a></li>
<li><a href="ZoneGroupUserAff.aspx" id="a_zonegroup_userid" rel="#iframe" runat="server"><span>Zone Group and User ID Affiliation</span></a></li>
<li><a href="../LabSync/EntityGardeMaster.aspx" id="a1EntityGardeMaster" rel="#iframe" runat="server"><span>Entity Grade</span></a></li>
<li><a href="../MastersNew/MasterTypeData.aspx" id="a_master_type_data" rel="#iframe" runat="server"><span>Misc. Masters e.g. States</span></a></li>
<li><a href="PackageInvestigationMap.aspx" id="a1_PackageInvestigationMap" rel="#iframe" runat="server"><span>Package Investigation Mapping</span></a></li>
<li><a href="../PPN/TPA/UI/TPAPackageBuffer.aspx" id="a_PackageBuffer" rel="#iframe" runat="server"><span>Package Buffer</span></a></li>
<li><a href="../LabSync/EmpanelmentAuthType.aspx?MasterType=FT" id="a_functinarytype" rel="#iframe" runat="server"><span>Functionary Types</span></a></li>
<li><a href="PayerInbox.aspx" runat="server"  id="a_home"  ><span>Home</span></a></li>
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
