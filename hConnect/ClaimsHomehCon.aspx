<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsHomehCon.aspx.cs" Inherits="hConnect_hConnectHome" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Claims  Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="ajaxtabs/ajaxtabs.js"></script>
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
<body ondragstart="return false" draggable="false" ><center> 
 <div >
 <table style="width: 100%; text-align:left" class="contents" cellpadding="0" cellspacing="0">
 <tr style="background-color:#f8f8ff; " >
 <td> 
 <img alt="" src="" runat="server" id="hconlogo" />
 </td>
 <td style="width:94%" >
 <table style="width: 100%;" cellpadding="2" cellspacing="2" >
 <tr >
 <td align="right" >
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
 &nbsp; &nbsp; <a href="Logout.aspx"> Log-Out</a> </td>
 </tr>
 <tr align="center">
 <td class="glowingtabs"> 
<ul id="ddtabs2">
<li ><a href="Claims.aspx" rel="#iframe" class="selected"><span>Claims Re-Imbursement</span></a></li>
<li><a href="ClaimsMIS.aspx" rel="#iframe"><span>MIS Reports </span></a></li>
<li><a href="FM_ReImbClaimPayment.aspx" rel="#iframe"><span>e-Payment</span></a></li>
<li><a href="ProfilehCon.aspx" rel="#iframe"><span>Profile</span></a></li>
</ul>

 </td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td colspan="2">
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
 </div> 
 
 </center>
</body>
</html>
