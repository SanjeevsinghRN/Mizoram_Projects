<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_PreauthClaimMaster.aspx.cs" Inherits="OP_PPN_OP_PreauthClaimInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>remedinet.com: Online Health Insurance Network </title>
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
    var tempobj = document.all ? document.all[iframeids[i]] : document.getElementById(iframeids[i])
    if (tempobj != null)
        tempobj.style.display = "block"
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
var ffheight=document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight+50;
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
<body ondragstart="return false" draggable="false">
<table style="width: 100%; text-align:left" class="contents" cellpadding="0" cellspacing="0">
<tr >
<td align="right" >
<a href="../PPN/TPA/UI/TPAInbox.aspx"> Back To IP</a>
Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
&nbsp; &nbsp; <a href="../UserManagement/Logout.aspx"> Log-Out</a></td>
</tr>
<tr style="background-color:#f8f8ff; font-size:9px"  >
<td class="glowingtabs" > 
<ul id="ddtabs2" >
<li><a class="selected" href="../OP_CGHS/OP_DraftInbox.aspx" rel="#iframe" visible="false" id="a_DraftInbox" runat="server"><span>DC Drafts</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_PreAuthInbox.aspx" rel="#iframe" id="a_preauth" visible="false"  runat="server"><span>PreAuth</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_PreAuthInbox_RTPCR.aspx" rel="#iframe" id="a_preauth_rtpcr" visible="false"  runat="server"><span>PreAuth RTPCR</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_PreAuthInbox_Inward.aspx" rel="#iframe" id="a_preauth_inward" visible="false"  runat="server"><span>PreAuth Inward</span></a></li>
<li><a class="selected" href="../OP_CGHS/OP_PreAuthRequest.aspx" rel="#iframe" visible="false" id="a_NewPreAuthDraft" runat="server"><span>New DC Draft</span></a></li>
<li><a class="selected" href="../OP_CGHS/OP_PreAuthRequestBulk.aspx" rel="#iframe" id="a_NewPreAuthDraftBulk" visible="false" runat="server"><span>New DC Draft Upload</span></a></li>
<li><a class="selected" href="../OP_CGHS/OP_PreAuthRequest.aspx" rel="#iframe" id="a1_NewPreAuth" visible="false" runat="server"><span>New PreAuth</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_ClaimInbox.aspx" rel="#iframe" id="a_claims" visible="false" runat="server"><span>Claims</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_ClaimInbox_RTPCR.aspx" rel="#iframe" id="a_claims_rtpcr" visible="false" runat="server"><span>Claims RTPCR</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_ClaimInbox_Inward.aspx" rel="#iframe" id="a_claims_inward" visible="false" runat="server"><span>Claims Inward</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_AdvancedSearch.aspx" rel="#iframe" id="a_search" visible="false" runat="server"><span>Search</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_TransactionTrail.aspx" rel="#iframe" visible="false" id="a_TransactionTrail" runat="server"><span>Transaction Trail</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_HospTPAPackageInfo.aspx" rel="#iframe" visible="false" id="a_PayerPackages" runat="server"><span>Payer Packages</span></a></li>
<li><a class="selected" href="../OP_CGHS/OP_PPNMISData.aspx" rel="#iframe" id="a_iSprintMis" visible="false" runat="server"><span>iSprint MIS</span></a></li>
<li><a class="selected" href="../OP_CGHS/OP_PPNHistoryMIS.aspx" rel="#iframe" id="a_HistoryMis" visible="false" runat="server"><span>History MIS</span></a></li>
<li><a class="selected" href="../OP_LabSync/OP_ClaimsDataUpdate.aspx"  rel="#iframe" id="a_dcResetClaimsFile" visible="false" runat="server" target="_blank"><span>Reset Claims Data</span></a></li>
<li><a class="selected" href="../OP_CGHS/OP_ClaimsResettlement.aspx"  rel="#iframe" id="a_resettlementClaims" visible="false" runat="server" target="_blank"><span>Resettlement Claims</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_TPAPackageInfo.aspx" rel="#iframe" visible="false" id="a_PackageRateMgr" runat="server"><span>Package Rates Manager</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_TPANewPackage.aspx" rel="#iframe" visible="false" id="a_NewPacakge" runat="server"><span>Enter New Package</span></a></li>
<li><a class="selected" href="../OP_LabSync/OP_BulkImportPackagePPN.aspx" rel="#iframe" visible="false" id="a_BulkPackageImport" runat="server"><span>Bulk Package Import</span></a></li>
<li><a href="../OP_PPN/OP_TPAPackageTemplate.aspx" rel="#iframe" class="selected" visible="false" id="a_PackageExcelTemplate" runat="server"><span>Package Excel Template</span></a></li>
<li><a class="selected" href="../OP_PPN/OP_EditPreauth.aspx" rel="#iframe"  id="a_editPreauth" runat="server"><span>DC Edit PreAuth Info</span></a></li>

<li><a class="selected" id="a_dc_fm_mis" href="../OP_Payer/OP_FM_MIS.aspx" rel="#iframe" runat="server"  visible="false"><span>DC Payment MIS</span></a></li>
<li><a href="../Expenditure/ExpensesInbox.aspx" target="Expenditure" runat="server" visible="false"   id="a_expenditure"><span>GH Expenditure</span></a></li>
<%--<li><a class="selected" href="../OP_Payer/OP_FM_Inbox.aspx" visible="false" target="OPe-Payment" id="a_opEpayment" runat="server"><span>OP e-Payment</span></a></li>--%>
<li><a href="http://app.eaglesoftware.in:8084/CMCHIS/showsearchbyurn.do?method=showSearchByUrn" id="a_smartdraft" runat="server"  target="smartcarddraft" visible="false"><span>TN Scheme Members- New</span></a></li>
<li><a href="../CGHS/AadhaarAuthTesting.aspx" id="a_AadhaarValidation" runat="server"  rel="#iframe"  visible="false"><span>Aadhaar Testing</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe" class="selected" id="a_Profile" runat="server"><span>Profile</span></a></li>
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
