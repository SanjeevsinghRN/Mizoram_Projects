<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserAttendanceMIS.aspx.cs" Inherits="UserAttendance_UserAttendanceMIS" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Online User Attendance  MIS </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
<script type="text/javascript">
    if (document.layers) {
        //Capture the MouseDown event.
        document.captureEvents(Event.MOUSEDOWN);

        //Disable the OnMouseDown event handler.
        document.onmousedown = function () {
            return false;
        };
    }
    else {
        //Disable the OnMouseUp event handler.
        document.onmouseup = function (e) {
            if (e != null && e.type == "mouseup") {
                //Check the Mouse Button which is clicked.
                if (e.which == 2 || e.which == 3) {
                    //If the Button is middle or right then disable.
                    return false;
                }
            }
        };
    }

    //Disable the Context Menu event.
    document.oncontextmenu = function () {
        return false;
    };
</script> 
</head>
<body ondragstart="return false" draggable="false"  autocomplete="off" oncontextmenu="return false">
 <table style="width: 100%; text-align:left" class="contents" cellpadding="0" cellspacing="0">
 <tr >
 <td align="right" >
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
  &nbsp; &nbsp; <a href="../hConnect/Logout.aspx"> Log-Out</a></td>
 </tr>
<tr style="background-color:#f8f8ff; font-size:10px " >
<td class="glowingtabs" > 
<ul id="ddtabs2" >
<li><a id="a_userid_attend" runat="server" href="EntityUserAttendance_Prod.aspx" rel="#iframe"  class="selected"><span>User Attendance MIS</span></a></li>
<li><a id="a_userid_aff_attend" runat="server" href="EntityUserAttendance_Prod.aspx?Affiliated=Y" OnClick="BtnProductivity_Click"  rel="#iframe"><span>Affiliated User Attendance MIS</span></a></li>
<li><a id="a_userid_aff" runat="server" href="UserAffiliationAttendance.aspx"  rel="#iframe"><span> User Id Affiliation </span></a></li>
<li><a id="a1_Home" runat="server" href="../LabSync/PowerUserInbox.aspx"   visible="false"><span>Home</span></a></li>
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
