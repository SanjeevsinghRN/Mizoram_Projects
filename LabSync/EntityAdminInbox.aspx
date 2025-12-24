<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityAdminInbox.aspx.cs" Inherits="LabSync_AdminInbox" %>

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
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
  &nbsp; &nbsp; <a href="../usermanagement/logout.aspx"> Log-Out </a></td>
 </tr>
<tr style="background-color:#f8f8ff; font-size:10px" >
<td class="glowingtabs"> 
<ul id="ddtabs2" >
<li><a href="../Payer/PayerMember.aspx" id="a_enrollment_inbox" class="selected"><span>Members</span></a></li>
<li><a href="EntityManageUsers.aspx" rel="#iframe" class="selected"><span>Manage Users</span></a></li>
<li><a href="EntityManageAff.aspx" rel="#iframe" ><span>Manage Affiliation</span></a></li>
<li><a href="ManageExpenditureAff.aspx" runat="server" id="a_expenditure" rel="#iframe" visible="false"><span>Expenditure Affiliation</span></a></li>
<li><a href="../Payer/ZoneGroupId.aspx" id="a_ZoneGroup" rel="#iframe" runat="server"><span>Zone Groups</span></a></li>
<li><a href="../Payer/ZoneGroupZonesAff.aspx" id="azonegroup_aff" rel="#iframe" runat="server"><span>Zone Group and Zone Affiliation</span></a></li>
<li><a href="../Payer/ZoneGroupUserAff.aspx" id="a_zonegroup_userid" rel="#iframe" runat="server"><span>Zone Group and User ID Affiliation</span></a></li>
<li><a href="../Payer/ManagePayerZone.aspx" runat="server" rel="#iframe" id="a_zone"  ><span>Zone</span></a></li>
<li><a href="EntityInvoices.aspx" rel="#iframe" runat="server" id="a_branch" visible="false"><span>Manage Invoices</span></a></li>
<li><a href="PowerUserEqMIS.aspx" runat="server" id="a1" visible="false" ><span>Equipment MIS</span></a></li>
<li><a href="UsersMessagePublish.aspx" rel="#iframe" ><span>News Publication</span></a></li>
<li><a href="../Payer/FM_ClaimNetPayable.aspx" rel="#iframe" ><span>e-Payment NetPayable</span></a></li>
<li><a href="../Payer/FM_ClaimDeduction.aspx" rel="#iframe" ><span>e-Payment Deduction</span></a></li>
<li><a href="../PMJAY/PmjayResponse.aspx" rel="#iframe" ><span>Pmjay Response</span></a></li>
<li><a href="../CGHS/PPN_LO_Cancelled_MIS.aspx" rel="#iframe" ><span>LO Cancelled MIS</span></a></li>
<li><a href="../HighEnd/HighEndReq_Issues.aspx" rel="#iframe" ><span>Highend Files</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe"><span>Profile</span></a></li>
</ul>
 </td>
 </tr>
 </table>
 </td>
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
