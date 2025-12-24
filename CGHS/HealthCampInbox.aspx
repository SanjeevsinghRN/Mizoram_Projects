<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampInbox.aspx.cs" Inherits="CGHS_HealthCampInbox"  EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Health Camp Management Platform remedinet.com </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
<script type="text/javascript">

var iframeids=["_ddajaxtabsiframe-countrydivcontainer"]
var iframehide="yes"

function resizeCaller() 
{
var dyniframe=new Array()
for (i=0; i<iframeids.length; i++)
{
if (document.getElementById)
resizeIframe(iframeids[i])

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
<body ondragstart="return false" draggable="false">
 <table style="width: 100%; text-align: left" class="contents" cellpadding="0" cellspacing="0">
 <tr>
 <td align="right">
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent"></asp:Label>
 &nbsp; &nbsp; <a href="../UserManagement/Logout.aspx">Log-Out</a> 
 </td>
 </tr>
 <tr style="background-color: #f8f8ff; font-size: 9px">
 <td class="glowingtabs">
 <ul id="ddtabs2">
<li><a href="HealthCamps.aspx" id="a_healthcamps" runat="server"  rel="#iframe"><span>Health Camps</span></a></li>
<li><a href="HealthCampHospitalInbox.aspx" id="a_HCSchedule" runat="server"  rel="#iframe"><span>Health Camp Schedule</span></a></li>
<li><a href="HealthCampScheduleNew.aspx" id="a_new_healthcamp" runat="server"  rel="#iframe" visible="false"><span>New Health Camp</span></a></li>
<li><a href="HealthCampTpaBillInbox.aspx" id="a_bills" runat="server"  rel="#iframe"><span>Claim Bills</span></a></li>
<li><a href="HealthCampHospBillInbox.aspx" id="a_HCBills" runat="server" rel="#iframe"><span>Health CampClaims/Bills</span></a></li>
<li><a href="HealthCamps.aspx" id="a_payment" runat="server"  rel="#iframe"><span>Payments</span></a></li>
<li><a href="HealthCampMasters.aspx" id="a_hc_masters" runat="server"  ><span>HealthCamp Masters</span></a></li>
<li><a href="HealthCampAttendee.aspx" id="a_hc_attendees" runat="server" rel="#iframe" visible="false"><span>HealthCamp Attendees</span></a></li>
<li><a href="NCDCampInbox.aspx" id="a_ncdCamps" runat="server"  rel="#iframe" visible="false"><span>NCD Camps</span></a></li>
<li><a href="NCDCamp.aspx" id="a_new_ncdCamp" runat="server"  rel="#iframe" visible="false"><span>New NCD Camp</span></a></li>
<li><a href="HealthCampMIS.aspx" id="a_mis" runat="server" ><span> MIS</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe" id="a_profile" runat="server"><span>Profile</span></a></li>
<li><a id="a_ppnhome" href="" runat="server" visible="false"><span> Back </span></a></li>
 </ul>
 </td>
 </tr>
 <tr>
 <td>
 <div id="countrydivcontainer" style="width: 100%; border-bottom: 1px solid #7e9fff; height: auto; margin-top: 5px;">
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
