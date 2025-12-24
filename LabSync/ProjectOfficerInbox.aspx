<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProjectOfficerInbox.aspx.cs" Inherits="CGHS_ProjectOfficeInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Patient Visit</title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
 <link rel="stylesheet" href="" type="text/css" runat="server" id="hConStyle" />
 <link type="text/css" href="../../../Progress.css" rel="stylesheet" />
 <link rel="stylesheet" href="../../../dhtmlwindow/dhtmlwindow.css" type="text/css" />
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
    <form id="form1" runat="server">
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
<li><a href="../CGHS/PatientVisit.aspx" id="a_PatientVisitinbox" runat="server"  rel="#iframe" target="PatientVisit"><span>Patient Visit</span></a></li>
<li><a href="../CGHS/HospitalVisit.aspx" id="a_HospitalVisit" runat="server"  rel="#iframe" target="HospitalVisit"><span>Hospital Visit</span></a></li>
<li><a href="../CGHS/ProjectOfficerMIS.aspx" id="a_preauth" runat="server"  rel="#iframe"  target="preauthinbox"><span>MIS</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe" id="a_profile" runat="server"><span>Profile</span></a></li>
 </ul>
 </td>
 </tr>
 <tr>
 <td>
 <div id="countrydivcontainer" style="width: 100%; border-bottom: 1px solid #7e9fff; height: auto; margin-top: 5px;">
 </div>
 </td>
 </tr>
 <tr> <td colspan="2" class="footershade"> 
 </td> 
 </tr>
 </table>


<script type="text/javascript">
var countries=new ddajaxtabs("ddtabs2", "countrydivcontainer")
countries.setpersist(false)
countries.setselectedClassTarget("link") 
countries.init()
</script>

    </form>
</body>
</html>
