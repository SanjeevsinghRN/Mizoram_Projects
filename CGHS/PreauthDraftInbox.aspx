<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreauthDraftInbox.aspx.cs" Inherits="CGHS_PreauthDraftInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Health Camp Management Platform remedinet.com </title>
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
<form id="form1" runat="server" autocomplete="off"  >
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
<li><a href="DraftInbox.aspx" id="a_preauthdraftinbox" runat="server"  rel="#iframe"><span>PreAuth Draft</span></a></li>
<li><a href="PreAuthDraftReq.aspx" id="a_newpreauthdraft" runat="server"  rel="#iframe" visible="false"><span>New PreAuth Draft</span></a></li>
<li><a href="http://app.eaglesoftware.in:8084/CMCHIS/showsearchbyurn.do?method=showSearchByUrn" id="a_smartdraft" runat="server"  target="smartcarddraft" visible="false"><span>TN Scheme Members- New</span></a></li>
<li><a href="../PPN/Hospital/UI/HospitalPreauthInbox.aspx" id="a_preauth" runat="server"  target="preauthinbox"><span>PreAuth Inbox</span></a></li>
<li><a id="A3" href="../CGHS/PatientDetails.aspx" rel="#iframe" runat="server"><span>In Out Patient Entry</span></a></li>
<%--<li><a id="A10" href="../CGHS/PatientDetailsMIS.aspx" rel="#iframe" runat="server"><span>In Out Patient MIS</span></a></li>--%>
<li><a href="AadhaarAuthTesting.aspx" id="a_AadhaarValidation" runat="server"  rel="#iframe"  visible="false"><span>Aadhaar Testing</span></a></li>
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
 <tr >
 <td>
  <table id="tblScrolling" cellspacing="1"  style="width:100%;background-color:#9879a0" class="contentNews" cellpadding="0" border="0" runat="server"> 
  <tr id="Tr_ImpNews"   runat="server"  > 
  <td style="width:7%;"  rowspan="3" id="td1" runat="server" align="left" >
  <img src="../images/news_logo4.png" width="88px"/>
  </td>
  <td style="width:10%;  font-weight: bold;color: #0000ff;" rowspan="3" id="td_News" runat="server" align="right" ></td>
<td id="cellScrollImp" runat="server" style="width:73%"></td> 
<td style="width:10%; font-weight: bold; color: purple;" rowspan="3" id="td_NewsPneding" runat="server" ></td>
 </tr>
  <tr id="Tr_RegNews"   runat="server" > 
  <td id="cellScrollReg" runat="server" style="width:70%" ></td> 
 </tr>
 <tr id="rowScrolling"   runat="server" > 
     <td id="cellScrolling" runat="server" style="width: 70%" >
     </td>

 </tr>
 </table>
 </td>
 </tr>

<script type="text/javascript">
var countries=new ddajaxtabs("ddtabs2", "countrydivcontainer")
countries.setpersist(false)
countries.setselectedClassTarget("link") 
countries.init()
</script>

</table>
</form>
</body>
</html>
