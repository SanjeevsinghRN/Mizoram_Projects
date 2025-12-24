<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="hConnect_hConnectHome" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Healthcare Networking Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="ajaxtabs/ajaxtabs.js"></script>
<script type="text/javascript" src="ajaxtabs/tabcontent.js"></script> 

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
 document.getElementsByTagName("iframe").item(0).style.width='830px'; 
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
 <link rel="stylesheet" type="text/css" href="ajaxtabs/tabcontent.css" />
</head>
<body ondragstart="return false" draggable="false" ><center> 
 
 <div >
 <table style="width: 815px; text-align:left" class="contents" cellpadding="0" cellspacing="0">
 <tr style="background-color:#f8f8ff; " >
 <td> 
 <img alt="Remedinet" src="../images/logo.png" />
 </td>
 <td style="width:800px">
 <table style="width: 100%;" cellpadding="2" cellspacing="2">
 <tr >
 <td align="right" >
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
 &nbsp; &nbsp; <a href="../usermanagement/logout.aspx"> Log-Out</a></td>
 </tr>
 <tr align="center" style="font-size:11px">
 <td class="glowingtabs"> 
<ul id="ddtabs2" >
<li><a href="Website.htm" rel="#iframe" class="selected"><span>Appointments</span></a></li>
<li><a href="Website1.htm" rel="#iframe"><span>Find Doctor</span></a></li>
<li><a href="Website2.htm" rel="#iframe"><span>Pharmacy</span></a></li>
<li><a href="Website3.htm" rel="#iframe"><span>Claims</span></a></li>
<li><a href="Website4.htm" rel="#iframe"><span>Health Profile</span></a></li>
<li><a href="Website5.htm" rel="#iframe"><span>PHR</span></a></li>
<li><a href="Website6.htm" rel="#iframe"><span>Shared PHR</span></a></li>
<li><a href="Website7.htm" rel="#iframe" ><span>Profile</span></a></li>
<li><a href="Website8.htm" rel="#iframe"><span>Family</span></a></li>
<li><a href="Website9.htm" rel="#iframe"><span>MIS</span></a></li>
</ul>
 </td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td colspan="2">
 <div id="countrydivcontainer" style="width:100%;border-bottom: 1px solid #7e9fff; height:auto; margin-top:5px;" > 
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
 </div> 
 
 </center>
</body>
</html>
