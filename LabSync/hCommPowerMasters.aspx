<%@ Page Language="C#" AutoEventWireup="true" CodeFile="hCommPowerMasters.aspx.cs" Inherits="LabSync_hCommPowerMasters" EnableSessionState="ReadOnly" EnableViewState="false"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>RCM Masters</title>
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
var FFextraHeight="1"; 
var currentfr=document.getElementById(frameid)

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
  &nbsp; &nbsp; <a href="../usermanagement/logout.aspx"> Log-Out</a></td>
 </tr>
<tr style="background-color:#f8f8ff; font-size:9px " >
<td class="glowingtabs" > 
<ul id="ddtabs2" >
<li><a href="../hConnect/AddGroupID.aspx" rel="#iframe" runat="server" id="a_newgroup" visible="false"  ><span>New Group</span></a></li>
<li><a href="../hConnect/AffiliateGroupHosp.aspx" rel="#iframe" runat="server" id="a_groupaff"   visible="false" ><span>Group Affiliation</span></a></li>
<li><a href="../hConnect/AffiliateUser_Zone.aspx" runat="server" id="a_userzone"   rel="#iframe"  visible="false"><span>User Zone Affiliation</span></a></li>
<li><a href="../hConnect/AsscociatedSpeciality.aspx" runat="server" id="a_special"   rel="#iframe"><span>Provider Specialities</span></a></li>
<li><a href="../HealthsprintAdmin/PrePaidManagement.aspx" runat="server" id="a_prepaid"   rel="#iframe" visible="false"><span>PrePaid Model</span></a></li>
<li><a href="../hConnect/ADDDiagnosticTest.aspx" runat="server" id="a_newtest"   rel="#iframe"><span>Diagnostic Tests</span></a></li>
<li><a href="DCTestSpecialityUpdate.aspx" rel="#iframe" runat="server" id="a_mdupdate"  visible="false" ><span>Diagnostic Test Update</span></a></li>
<li><a href="HospDCAffiliate.aspx" rel="#iframe" runat="server" id="a_HospDcAff"  ><span>Hosp DC Enable</span></a></li>
<li><a href="HISPrintHeaderManage.aspx" rel="#iframe" runat="server" id="a_printheader"  ><span>Print Header</span></a></li>
<li><a href="HISBedStrengthManage.aspx" rel="#iframe" runat="server" id="a_bed"><span>Manage Beds</span></a></li>
<li><a href="../hConnect/DocUserIds.aspx" rel="#iframe" runat="server" id="a_DocID"  ><span>Doc UserId</span></a></li>
<li><a href="InventoryMaster.aspx" runat="server" rel="#iframe" id="a_inventory"  visible="false"><span>Inventory Master</span></a></li>
<li><a href="PhMasterProductInbox.aspx" runat="server" rel="#iframe" id="a_pharmacy" ><span>Pharmacy Master</span></a></li>
<li><a href="PhArticleType.aspx" runat="server" rel="#iframe" id="a_AType" ><span>Article Type</span></a></li>
<li><a href="IntegratedApptScheduleManage.aspx" runat="server" rel="#iframe" id="a_IntegratedAppt"  ><span>Integrated Scheduling</span></a></li>
<li><a href="IntegratedSchDurationManage.aspx" runat="server" rel="#iframe" id="a_ScheduleDur"  ><span>Schedule Duration</span></a></li>
<li><a href="SpecialityEMRHeaderManage.aspx" runat="server" rel="#iframe" id="a_EMRHeader"  ><span>Speciality EMR Header</span></a></li>


<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe"><span>Profile</span></a></li>
<li><a id="a_ppnhome" runat="server"  href="PowerUserInbox.aspx" ><span> Home </span></a></li>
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
