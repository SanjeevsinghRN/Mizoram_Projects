<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampMIS.aspx.cs" Inherits="CGHS_HealthCampMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Health Insurance Payer Provider Network Management Platform MIS Reports</title>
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
 <tr style="background-color:#f8f8ff;">
 <td class="glowingtabs" style="font-size:10px;"> 
<ul id="ddtabs2">
<%--<li><a href="PPNMISGraph.aspx"  ><span>Graphical View MIS</span></a></li>--%>
<li><a href="HealthCampMISData.aspx" rel="#iframe" class="selected"><span>Data View MIS</span></a></li>
<li><a href="NCDCampMISData.aspx" rel="#iframe" class="selected"><span>NCD Camp MIS</span></a></li>
<li><a href="HealthCampNotConducted.aspx" rel="#iframe" class="selected"><span>Camp Not Conducted</span></a></li>
<%--<li><a href="PPNHistoryMIS.aspx" rel="#iframe"  runat="server" id="a_histMIS" visible="false" ><span>History MIS</span></a></li>
<li><a href="HospDetailsMIS.aspx" rel="#iframe" runat="server" id="a_Statistics" visible="false"><span>Hospital Statistics</span></a></li>
<li><a id="A_PED" href="PEDStatisticMIS.aspx" rel="#iframe" runat="server" ><span>PED Statistics MIS</span></a></li>--%>
<%--<li><a id="a_penalty" href="../Payer/PenaltyManagement.aspx" rel="#iframe" runat="server"  visible="false"><span>Penalty Management</span></a></li>
<li><a id="a_fm_mis" href="../Payer/FM_MIS.aspx" rel="#iframe" runat="server"  visible="false"><span>Payment MIS</span></a></li>
<li><a id="a_queue" href="../LabSync/QueueRead.aspx" rel="#iframe" runat="server"  visible="false"><span>Queue Data</span></a></li>--%>
<li><a id="a_ppnhome" href="" runat="server"><span> Home </span></a></li>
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
