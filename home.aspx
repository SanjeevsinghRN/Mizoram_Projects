<%@OutputCache VaryByParam="*" Duration="100000" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="home.aspx.cs" Inherits="home" EnableSessionState="ReadOnly" EnableViewState="false" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
 <title>MSHCS &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</title>
 
 <!--#include file="script.js"-->
 <!--#include file="scriptfortabs.js"-->
 <link rel="stylesheet" href="style3.css" type="text/css" />
 <script type="text/javascript" src="ddtabmenufiles/ddtabmenu.js">
</script>
<link rel="stylesheet" type="text/css" href="ddtabmenufiles/glowtabs.css" />
<script type="text/javascript">
//SYNTAX: ddtabmenu.definemenu("tab_menu_id", integer OR "auto")
ddtabmenu.definemenu("ddtabs2", 0) //initialize Tab Menu with 1st tab selected
</script>
</head>
<body ondragstart="return false" draggable="false" onselectstart="return false" oncontextmenu="return false">
 <center>
 <form action="home.aspx" id="form1" runat="server" defaultbutton="BtnSearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table class="contents">
 <tr>
 <td align="center">
 
 <table cellpadding="0" cellspacing="0" border="0" width="950" >
 <tr>
 <td colspan="2" valign="top">
 <img alt="" height="78px" src="images/topban.jpg" width="955px" /></td>
 </tr>
 <tr>
 <td colspan="2">
 <table cellpadding="0" cellspacing="0" class="inactive" width="950" id="Table1">
 <tr style="height:26px">
 <td >
 <img alt="" src="images/mainnavleft.png" /></td>
 <td align="center" style="width: 13%; " onmouseover="this.style.cursor='hand';this.className='active'"
 onclick="ReDirectToHome();" onmouseout="this.className='inactive';">
 Home
 </td>
 <td style="width: 2; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td id="item1" align="center" style="width: 13%; " onmouseover="this.style.cursor='hand';this.className='active';dropdownmenu(this, event, menu2, '205px')"
 onmouseout="this.className='inactive';delayhidemenu()">
 About Us</td>
 <td style="width: 2; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td align="center" style="width: 13%; " onmouseover="this.style.cursor='hand';this.className='active';dropdownmenu(this, event, menu3, '208px')"
 onmouseout="this.className='inactive';delayhidemenu()">
 Solutions/Services</td>
 <td style="width: 2; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td align="center" style="width: 13%; " onmouseover="this.style.cursor='hand';this.className='active';dropdownmenu(this, event, menu4, '208px')"
 onmouseout="this.className='inactive';delayhidemenu()">
 Customer/Market</td>
 <td style="width: 2; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td align="center" onmouseover="this.style.cursor='hand';this.className='active';dropdownmenu(this, event, menu7, '208px')"
 onmouseout="this.className='inactive';delayhidemenu()" style="width: 13%; ">
 Partners</td>
 <td style="width: 2; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td align="center" onmouseover="this.style.cursor='hand';this.className='active';dropdownmenu(this, event, menu5, '208px')"
 onmouseout="this.className='inactive';delayhidemenu()" style="width: 13%; ">
 Careers</td>
 <td style="width: 2px; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td align="center" onmouseover="this.style.cursor='hand';this.className='active';dropdownmenu(this, event, menu6, '208px')"
 onmouseout="this.className='inactive';delayhidemenu()" style="width: 13%; ">
 Contact Us</td>
 <td style="width: 2px; ">
 <img alt="" src="images/mainnavline.gif" /></td>
 <td align="center" onmouseover="this.style.cursor='hand';this.className='active'"
 onmouseout="this.className='inactive'" onclick="ReDirectToSearch();" style="width: 13%;">
 Search
 </td>
 <td align="right" >
 <img alt="" src="images/mainnavright.png" /></td>
 </tr>
 </table>
 </td>
 </tr>
 <tr>
 <td colspan="2" align="right">
 <img src="images/ban2.jpg" alt="" /></td>
 </tr>
 <tr>
 <td valign="top">
 <table width="429" style="height: 195;" background="images/table.jpg">
 <tr>
 <td style="width: 220px" valign="bottom">
 <a href="#">
 <img alt="" onmouseover="dropdownmenu(this, event, menu1, '150px')" onmouseout="delayhidemenu()"
 hspace="20" src="images/loginnew.gif" style="border: 0;" align="right" vspace="9" /></a></td>
 <td>
 </td>
 </tr>
 </table>
 
 </td>
 <td valign="top" align="right">
 <img alt="" src="images/ban3.jpg" /></td>
 </tr>
 <tr>
 <td colspan="2" style="height:70px" align="center">
 
 
 <asp:TextBox ID="TextSearchBox" runat="server" Width="300px"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
 TargetControlID="TextSearchBox"
 WatermarkText="Find Doctor, Hospitals & Labs"
 WatermarkCssClass="watermarked" /> 
 <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="BtnSearch_Click" /> 
 
 </td>
 </tr>
 <tr> 
 <td style="width:90%;background-color:#f5f5ff;" colspan="2" class="contents" > 
 <div id="ddtabs2" class="glowingtabs" style="text-align:justify">
<ul>
<li><a href="General/CustomerHospital.aspx" rel="gc1" ><span> &nbsp; &nbsp; Hospital &nbsp; &nbsp; </span></a></li>
<li><a href="General/CustomerTPA.aspx" rel="gc2"><span>&nbsp; &nbsp;TPA &nbsp; &nbsp;</span></a></li>
<li><a href="General/CustomerInsurance.aspx" rel="gc3"><span> &nbsp;Insurance Company&nbsp;</span></a></li>
<li><a href="General/CustomerCorporate.aspx" rel="gc4"><span> &nbsp;Corporate&nbsp; </span></a></li>
<li><a href="General/CustomerDiagnosticCentre.aspx" rel="gc5"><span>&nbsp; &nbsp;Diagnostic Center &nbsp;&nbsp;</span></a></li>
<li><a href="General/CustomerClinic.aspx" rel="gc6"><span> &nbsp;&nbsp;Clinics &nbsp;&nbsp;</span></a></li>
<li><a href="General/SolutionsPPNetwork.aspx" rel="gc7"><span> &nbsp;Consultancy &nbsp;</span></a></li>
<li><a href="hConnect/hConnectLogin.aspx" rel="gc8"><span> &nbsp;People &nbsp;</span></a></li>

</ul>
</div>
<div class="tabcontainer">

<div id="gc1" class="tabcontent">
 <ul> 
 <li style="color: Black;">In-Patient Insurance Claims Information Exchange Network:
 Enabling exchange of relevant information between payer and provider in real time
 easily & securely </li>
 <li style="color: Black;">iHIS: Internet Based HIS: Enabling small and medium scale providers to capture and manage
 of healthcare data and billing information relevant for Payer Provider Network </li>
 <li style="color: Black;"><a href="hConnect/hConnectLogin.aspx">Online Appointment Scheduling for Consultation, Health Check and Diagnostics</a> </li>
 </ul> 

</div>

<div id="gc2" class="tabcontent">
 <ul>
 <li style="color: Black;">In-Patient Insurance Claims Information Exchange Network:
 Enabling exchange of relevant information between payer and provider in real time
 easily & securely </li>
 <li style="color: Black;"><a href="General/CustomerTPA.aspx">More information</a> </li>
 </ul></div>

<div id="gc3" class="tabcontent">
 <ul>
 <li style="color: Black;">Pre-Policy Insurance Information Exchange Platform: Enabling
 electronic exchange of information between insurance company, diagnostic centers,customers
 to reduce policy issue/customer acquisition time </li>
 <li style="color: Black;">In-Patient Insurance Claims Information Exchange Network:
 Enabling exchange of relevant information between payer and provider in real time
 easily & securely </li>
 <li style="color: Black;"><a href="General/CustomerInsurance.aspx">More information</a>
 </li>
 </ul></div>
 
 <div id="gc4" class="tabcontent">
 <ul>
 <li style="color: Black;">Out-Patient Claims Management Network: How to manage and keep
 track of out-patient expenses between employer, employee and healthcare providers
 in seamless and accountable manner? </li>
 <li style="color: Black;"><a href="General/CustomerCorporate.aspx">More information</a>
 </li>
 </ul></div>
 <div id="gc5" class="tabcontent">
 <ul>
 <li style="color: Black;">iLIS: Internet enabled Lab Information System: Enabling diagnostic
 centre to capture and manage their patient/customer healthcare data using secure
 web based platform </li>
 <li style="color: Black;">Pre-Policy Insurance Information Exchange Platform: Enabling
 electronic exchange of information between insurance company, diagnostic centers,customers
 to reduce policy issue/customer acquisition time </li>
 <li style="color: Black;"><a href="General/CustomerDiagnosticCentre.aspx">More information</a>
 </li>
 </ul></div>
 <div id="gc6" class="tabcontent">
 <ul>
 <li style="color: Black;">iCIS: Internet enabled Clinic Information System: Enabling clinics to
 capture and manage their patient/customer healthcare data using secure web based
 platform </li>
 <li style="color: Black;">hConnect: Connecting Clinics and physician to patients thru medical networking platform. </li>
 <li style="color: Black;"><a href="General/CustomerClinic.aspx">More information</a>
 </li>
 </ul></div>
 <div id="gc7" class="tabcontent">
 <ul>
 <li style="color: Black;">Radiology KPO: Comprehensive consultancy from systems, processes
 and policies view points </li>
 <li style="color: Black;">Insurance Claims Process Outsourcing </li>
 <li style="color: Black;"><a href="General/SolutionsPPNetwork.aspx">More information</a>
 </li>
 </ul></div>
 <div id="gc8" class="tabcontent">
 <ul>
 <li style="color: Black;">Web EMR: Enabling individuals to access personal medical record
 anywhere, anytime electronically. </li>
 <li style="color: Black;">hConnect: Medical Networking Platform connecting people to doctors and healthcare providers. </li>
 <li style="color: Black;"><a href="hConnect/hConnectLogin.aspx">Online Appointment Scheduling for Consultation, Health Check and Diagnostics</a>
 </li>
 </ul>
 </div>
 </div>
 
 </td> 
 
 </tr>
 </table>
 
 </td>
 </tr>
 
 <tr>
 <td class="content" style="background-color:#f8f8ff">
 <center>
 <a href="home.aspx" class="default">Home</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <a href="iSprint_sitemap.aspx"
 class="default">Sitemap</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <a class="default" href="General/contactus.aspx">
 Contact Us</a> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<a class="default" href="General/privacysecurity.aspx">
 Privacy and Security</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <a class="default" href="General/WebSiteUsageTerms_New.aspx">
 Website Usage Terms</a>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
 <a href="#" onclick="this.style.behavior='url(#default#homepage)';this.setHomePage('http://www.remedinet.com/');">Make Remedinet Your Homepage</a>
 
 <br />
 Registered address: 8/1, Ground Floor, Balaji Mansion,, Bannerghatta Main Rd, Sarakki Industrial Layout, Industrial Area, Stage 2, JP Nagar, Bengaluru, Karnataka 560076. 
 <br />
 © 2006 Remedinet Technologies Private Limited. All Rights Reserved.
 </center>
 </td>
 </tr>
 </table>
 </form>
 </center>
 <script type="text/javascript">var infolink_pid = 33427;
var infolink_cat=Health;</script>
<script type="text/javascript" src="http://resources.infolinks.com/js/infolinks_main.js"></script>
 
<script type="text/javascript">
var gaJsHost = (("https:" == document.location.protocol) ? "https://ssl." : "http://www.");
document.write(unescape("%3Cscript src='" + gaJsHost + "google-analytics.com/ga.js' type='text/javascript'%3E%3C/script%3E"));
</script>
<script type="text/javascript">
try {
var pageTracker = _gat._getTracker("UA-844218-2");
pageTracker._setDomainName("remedinet.com");
pageTracker._trackPageview();
} catch(err) {}</script>

</body>
</html>