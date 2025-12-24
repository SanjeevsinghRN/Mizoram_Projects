<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="hConnect_Dashboard" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Dashboards:TAMILNADU CHIEF MINISTER'S COMPREHENSIVE HEALTH INSURANCE SCHEME</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="ajaxtabs/tabcontent.js"></script>

<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = ''; 
var x=400;
var y=240; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 

}
function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 


</script>

</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >


 <form id="form1" runat="server" >
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width: 950px; height: 700px; overflow: auto;">
 <table style="width:90%" align="center"  class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">
 
 
 <tr  >
<td style="width:20%" class="headerContent2"><img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
</td>
 <td class="headerContent2" style="width:100%"  >
 
 TAMILNADU CHIEF MINISTER'S COMPREHENSIVE HEALTH INSURANCE SCHEME
 </td> 

 </tr>
  <tr  class="headerContent">
 <td colspan="2" style="background-image:url('ajaxtabs/shade.gif')" align="center">
 Dashboard</td>
 </tr>
<tr class="contentBack">
 
 <td colspan="2" align="center">
 <br />

 <table style="width:99%"  class="content">
  
  <tr align="center" >
  <td style="height:500px; vertical-align:top;width:99%"  > 
 <ul id="stab1" class="shadetabs" style="width:99%; text-align:center" >
<li ><a href="#" rel="searchtab1" >Consolidated</a></li>
<li ><a href="#" rel="searchtab2" >Gender-wise</a></li>
<li><a href="#" rel="searchtab3" > Age-wise </a></li>
<li ><a href="#" rel="searchtab4" > Payer Zone/District </a></li>
<li ><a href="#" rel="searchtab5" > e-Payment </a></li>
<li ><a href="#" rel="searchtab6" > Smart Card Enrollment </a></li>

</ul>

<div style="border:1px solid gray; width:90%; margin-bottom: 1em; padding: 1px" class="contents">

<div id="searchtab1" class="tabcontent" >
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblUpdatedOn" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label1" runat="server"  ></asp:Label></strong>
</div>
<strong style="font-size:larger"> Preauth</strong>

 <table style="width:100%" id="tr_preauth" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
<tr class="headerContent" > 
<td class="contentField" align="center" style="width:20%" rowspan="2">Status</td>
<td style="width:40%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:40%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
</tr>

<tr class="headerContent2" id="tr5">
<td class="contentField" style="width:20%" align="center" >Submitted</td>

<td style="width:20%" class="contentField" align="center"> 
<asp:Label ID="lblSubNo24hr" runat ="server"  ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" >
<asp:Label ID="lblSubAmt24hr" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center"><asp:Label ID="lblSubNoCum" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="right"><asp:Label ID="lblSubAmtCum" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr49">
<td style="width:20%" class="contentField"  align="center" >Need more info</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblNeedInfo24No" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblNeedInfo24Amnt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblNeedInfoCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr6" class="headerContent2">
<td style="width:20%" class="contentField"  align="center"  >Approved</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblAppr24hr" runat ="server"></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblAppr24amt" runat ="server" ></asp:Label></td>

<td style="width:20%" class="contentField"  align="center"><asp:Label ID="lblApprCum" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblApprCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr7">
<td style="width:20%" class="contentField" align="center"  >Denied</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblDenNo24hr" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblDenAmt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblDenNocum" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblDenAmtCum" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr43" class="headerContent2">
<td class="contentField" style="width:20%"  align="center" >Enhance</td>
<td style="width:20%" class="contentField" align="center"> 
<asp:Label ID="lblEnh24No" runat ="server"  ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" >
<asp:Label ID="LblEnh24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center"><asp:Label ID="lblEnhCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="right"><asp:Label ID="lblEnhCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr45">
<td style="width:20%" class="contentField"  align="center" >Enhanced</td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblEnhd24no" runat ="server"></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblEnhd24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="center"><asp:Label ID="lblEnhdCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblEnhdCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr47" class="headerContent2">
<td style="width:20%" class="contentField"  align="center" >Enhance-denied</td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblEnhDnt24No" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblEnhDnt24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblEnhDntCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblEnhDntCumAmt" runat ="server" ></asp:Label></td>
</tr>

</table>

<strong style="font-size:larger"> Claims</strong>
 <table style="width:100%" id="tr_claims" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">

<tr class="headerContent" > 
<td class="contentField" align="center" style="width:20%" rowspan="2">Status</td>
<td style="width:40%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:40%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
</tr>
<tr class="headerContent2" id="tr4">
<td class="contentField" style="width:20%"  align="center">Submitted</td>
<td style="width:20%" class="contentField" align="center"> 
<asp:Label ID="lblClm24SubNo" runat ="server"  ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" >
<asp:Label ID="lblClm24SubAmt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center"><asp:Label ID="lblClmCumSubNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="right"><asp:Label ID="lblClmCumSubAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr51">
<td style="width:20%" class="contentField"  align="center" >Need more info</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblClmNeedInfo24No" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblClmNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblClmNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblClmNeedInfoCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr10" class="headerContent2">
<td style="width:20%" class="contentField"  align="center" >Claims head approved</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblClm24ApprNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblClm24ApprAmt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="center"><asp:Label ID="lblClmCumApprNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblClmCumApprAmt" runat ="server"></asp:Label></td>

</tr>


<tr  id="tr11">
<td style="width:20%" class="contentField"  align="center">Denied</td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblClm24DndNo" runat ="server"></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblClm24DndAmt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblClmCumDndNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblClmCumDndAmt" runat ="server"></asp:Label></td>
</tr>
</table>
</div>


<div id="searchtab2" class="tabcontent">
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblSex" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label14" runat="server"  ></asp:Label></strong>
</div>
<strong style="font-size:larger"> Preauth</strong>
  <table style="width:100%" id="tr_Sexwise" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">

<tr class="headerContent" > 
<td class="contentField" align="center" style="width:10%" rowspan="2">Gender</td>
<td class="contentField" align="center" style="width:20%" rowspan="2">Status</td>
<td style="width:35%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:35%" colspan ="2">Cumulative</td>
</tr>

<tr class="headerContent" > 

<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
</tr>

<tr class="headerContent2" id="tr8">
<td class="contentField" style="width:10%" rowspan="7" align="center">Male</td>
<td class="contentField" align="center" style="width:20%" >Submitted</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblMSub24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblMSubAmt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblMSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblMSubCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr66">

<td class="contentField" align="center" style="width:20%" >Need more info</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPNeedInfo24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPNeedInfoCumAmt" runat ="server" ></asp:Label></td>
</tr>


<tr class="headerContent2" id="tr12">
<td class="contentField" align="center" style="width:20%" >Approved</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblMApr24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblMApr24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblMAprCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblMAprCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr13">

<td class="contentField" align="center" style="width:20%" >Denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblMD24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblMD24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblMDCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblMDCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr59" class="headerContent2">

<td class="contentField" align="center" style="width:20%" >Enhance</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPEnh24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPEnh24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPEnhCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPEnhCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr62">

<td class="contentField" align="center" style="width:20%" >Enhanced</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPEnhd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPEnhd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPEnhdCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPEnhdCumAmt" runat ="server" ></asp:Label></td>
</tr>


<tr  id="tr63" class="headerContent2">

<td class="contentField" align="center" style="width:20%" >Enhance-denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPEnDnd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPEnDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPEnDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPEnDndCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr9">
<td class="contentField" style="width:10%" rowspan="7" align="center">Female</td>
<td class="contentField" align="center" style="width:20%" >Submitted</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblFSub24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblFSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblFSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblFSubCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr65" class="headerContent2">

<td class="contentField" align="center" style="width:20%" >Need more info</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPFNeedInfo24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPFNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPFNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPFNeedInfoCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr id="tr14">
<td class="contentField" align="center" style="width:20%"  >Approved</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblFA24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblFA24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblFACumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblFACumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr26" class="headerContent2">
<td class="contentField" align="center" style="width:20%" >Denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblFD24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblFD24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblFDCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblFDCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr60">

<td class="contentField" align="center" style="width:20%" >Enhance</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPFEnh24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPFEnh24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPFEnhCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPFEnhCumAmt" runat ="server" ></asp:Label></td>
</tr>


<tr  id="tr61" class="headerContent2">

<td class="contentField" align="center" style="width:20%" >Enhanced</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPFEnhcd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPFEnhcd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPFEnhcdCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPFEnhcdCumAmt" runat ="server" ></asp:Label></td>
</tr>


<tr id="tr64" >

<td class="contentField" align="center" style="width:20%" >Enhance-denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPFEnhDnd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPFEnhDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPFEnhDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPFEnhDndCumAmt" runat ="server" ></asp:Label></td>
</tr>


</table>

<strong style="font-size:larger"> Claims</strong>
<table style="width:100%" id="tb_clmSexWise" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">

<tr class="headerContent" > 
<td class="contentField" align="center" style="width:10%" rowspan="2">Gender</td>
<td class="contentField" align="center" style="width:20%" rowspan="2">Status</td>
<td style="width:35%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:35%" colspan ="2">Cumulative</td>
</tr>

<tr class="headerContent" > 

<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
</tr>
<tr class="headerContent2" id="tr21">
<td class="contentField" style="width:10%" rowspan="4" align="center">Male</td>
<td class="contentField" align="center" style="width:20%" >Submitted</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCMSub24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCMSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCMSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCMSubCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr53">

<td class="contentField" align="center" style="width:20%" >Need more info</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCMNeedInfo24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCMNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCMNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCMNeedInfoCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr22" class="headerContent2">
<td class="contentField" align="center" style="width:20%" >Claims head approved</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCMAppr24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCMAppr24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCMApprCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCMApprCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr27">

<td class="contentField" align="center" style="width:20%" >Denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPMDnd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPMDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPMDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPMDndCumAmt" runat ="server" ></asp:Label></td>

</tr>



<tr  id="tr28" >
<td class="contentField" style="width:10%" rowspan="4" align="center">Female</td>
<td class="contentField" align="center" style="width:20%">Submitted</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCFSub24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCFSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCFSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCFSubCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr class="headerContent2" id="tr54">

<td class="contentField" align="center" style="width:20%">Need more info</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCFNeedInfo24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCFNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCFNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCFNeedInfoCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr29" >

<td class="contentField" align="center" style="width:10%"  >Claims head approved</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCFAppr24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCFAppr24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCFApprCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCFApprCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr30" class="headerContent2">

<td class="contentField" align="center" style="width:20%" >Denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCFDnd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCFDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblCFDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblCFDndCumAmt" runat ="server" ></asp:Label></td>

</tr>


</table>
</div>


<div id="searchtab3" class="tabcontent">

<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblAge" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label16" runat="server"  ></asp:Label></strong>
</div>
<table class="content"  bordercolor="black" style="width:100%" cellpadding="0" cellspacing="0">

<tr >
<td class="contentField" style="width:20%" rowspan="2" align="center">

<asp:DropDownList ID="ddlAgeLimit" runat="server" AutoPostBack="true" 
OnSelectedIndexChanged="ddlAgeLimit_OnSelectedIndexChanged" >
    </asp:DropDownList> <input type="hidden" name="Language" value=""></td>  
<td style="width:80%" align ="center"><strong style="font-size:larger"> Preauth</strong>

<table style="width:100%" id="tb_PreauthAgeWise" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
 <tr class="headerContent" > 
<td class="contentField" align="center" style="width:30%" rowspan="2">Status</td>
<td style="width:35%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:35%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
</tr>
  
<tr id="tr18" class="headerContent2">
<td class="contentField" style="width:30%"  align="center">Submitted</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblageSub24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblageSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblageSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblageSubCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr70">

<td class="contentField" align="center" style="width:30%" >Need more info</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPANeedInfo24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPANeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPANeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPANeedInfoCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  class="headerContent2" id="tr20">
<td style="width:30%" class="contentField"  align="center" >Approved</td>

<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblAgeA24No" runat ="server"></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblAgeA24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="center"><asp:Label ID="lblAgeACumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblAgeACumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr24">
<td style="width:30%" class="contentField"   align="center">Denied</td>

<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblAgeD24No" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblAgeD24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblAgeDCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" ><asp:Label ID="lblAgeDCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr class="headerContent2" id="tr67">

<td class="contentField" align="center" style="width:30%" >Enhance</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPAEnh24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPAEnh24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPAEnhCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPAEnhCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr68">
<td class="contentField" align="center" style="width:30%" >Enhanced</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPAEnhd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPAEnhd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPAEnhdCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPAEnhdCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr class="headerContent2" id="tr69">
<td class="contentField" align="center" style="width:30%" >Enhance-denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPAEnhcDnd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPAEnhcDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPAEnhcDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPAEnhcDndCumAmt" runat ="server" ></asp:Label></td>
</tr>

</table> </td>
</tr>

<tr >
 <td style="width:80%" align ="center"> <strong style="font-size:larger"> Claims</strong>
 
<table style="width:100%" id="Table11" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
 <tr class="headerContent" > 
<td class="contentField" align="center" style="width:30%" rowspan="2">Status</td>
<td style="width:35%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:35%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
</tr>
<tr class="headerContent2" id="tr1">

<td class="contentField" style="width:30%"  align="center">Submitted</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblClmSub24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblClmSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblClmSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblClmSubCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr id="tr55">
<td style="width:30%" class="contentField"  align="center">Need more info</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCANeedInfo24No" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblCANeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCANeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" ><asp:Label ID="lblCANeedInfoCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr id="tr3" class="headerContent2">
<td style="width:30%" class="contentField" align="center">Claims head approved</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblClmAgeA24No" runat ="server"></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblClmAgeA24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="center"><asp:Label ID="lblClmAgeACumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblClmAgeACumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr16">
<td style="width:30%" class="contentField" align="center">Denied</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblClmAgeD24No" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblClmAgeD24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblClmAgeDCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" ><asp:Label ID="lblClmAgeDCumAmt" runat ="server" ></asp:Label></td>
</tr>

</table>

</tr>


</table>
 </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlAgeLimit" />


</Triggers>
</asp:UpdatePanel>
</div>


<div id="searchtab4" class="tabcontent">

<asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
<ContentTemplate> 
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblDist" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label6" runat="server"  ></asp:Label></strong>
</div>
<table class="content"  bordercolor="black"  cellpadding="0" cellspacing="0">

<tr >
<td class="contentField" style="width:15%" rowspan="2" align="center">

<asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrict_OnSelectedIndexChanged">
    </asp:DropDownList></td>  
<td style="width:85%" align ="center"><strong style="font-size:larger"> Preauth</strong>

<table style="width:100%" id="Table2" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
 <tr class="headerContent" > 
<td class="contentField" align="center" style="width:30%" rowspan="2">Status</td>
<td style="width:35%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:35%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
</tr>

<tr class="headerContent2" id="tr31">
<td class="contentField" style="width:30%" align="center" >Submitted</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblDisSub24No" runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblDisSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblDisSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblDisSubCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr74">

<td class="contentField" align="center" style="width:30%" >Need more info</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPDistNeedInfo24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPDistNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPDistNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPDistNeedInfoCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr33" class="headerContent2">
<td style="width:30%" class="contentField" align="center" >Approved</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblDisA24No" runat ="server"></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblDisA24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="center"><asp:Label ID="lblDisACumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblDisACumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr35">
<td style="width:30%" class="contentField"  align="center" >Denied</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblDisDnd24No" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblDisDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblDisDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" ><asp:Label ID="lblDisDndCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr  id="tr71" class="headerContent2">
<td class="contentField" align="center" style="width:30%" >Enhance</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPDstcEnh24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPDstcEnh24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPDstcEnhCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPDstcEnhCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr72">

<td class="contentField" align="center" style="width:30%" >Enhanced</td>
<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPDstEnhd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPDstEnhd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPDstEnhdCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPDstEnhdCumAmt" runat ="server" ></asp:Label></td>
</tr>

<tr id="tr73" class="headerContent2">

<td class="contentField" align="center" style="width:30%" >Enhance-denied</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblPDistEnhDnd24No"  runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblPDistEnhDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center"><asp:Label ID="lblPDistEnhDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="right"><asp:Label ID="lblPDistEnhDndCumAmt" runat ="server" ></asp:Label></td>
</tr>


</table></td>

</tr>

<tr >
 <td style="width:85%" align ="center"> <strong style="font-size:larger"> Claims</strong>

<table style="width:100%" id="Table1" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
 <tr class="headerContent" > 
<td class="contentField" align="center" style="width:30%" rowspan="2">Status</td>
<td style="width:35%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:35%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
<td style="width:17%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:17%">Amount</td>
</tr>
<tr class="headerContent2" id="tr37">

<td class="contentField" style="width:30%"  align="center">Submitted</td>

<td style="width:17%" class="contentField" align="center"> 
<asp:Label ID="lblCDistSub24No" runat ="server"  ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" >
<asp:Label ID="lblCDistSub24Amt" runat ="server" ></asp:Label></td>
<td style="width:25%" class="contentField" align="center"><asp:Label ID="lblCDistSubCumNo" runat ="server" ></asp:Label></td>
<td style="width:25%" class="contentField"  align="right"><asp:Label ID="lblCDistSubCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr57">
<td style="width:30%" class="contentField"  align="center">Need more info</td>

<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCNeedInfo24No" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblCNeedInfo24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCNeedInfoCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" ><asp:Label ID="lblCNeedInfoCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr39" class="headerContent2">
<td style="width:30%" class="contentField"  align="center">Claims head approved</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCAppr24No" runat ="server"></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblCAppr24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField"  align="center"><asp:Label ID="lblCApprCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblCApprCumAmt" runat ="server" ></asp:Label></td>

</tr>


<tr  id="tr41">
<td style="width:30%" class="contentField"  align="center">Denied</td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCDnd24No" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right"><asp:Label ID="lblCDnd24Amt" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="center" ><asp:Label ID="lblCDndCumNo" runat ="server" ></asp:Label></td>
<td style="width:17%" class="contentField" align="right" ><asp:Label ID="lblCDndCumAmt" runat ="server" ></asp:Label></td>

</tr>

</table>
</td></tr>


</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlDistrict" />

</Triggers>
</asp:UpdatePanel>
</div>

<div id="searchtab5" class="tabcontent">
<div align="left">
 <strong style="font-size:larger;"  class="headerContent"><asp:Label ID="lblepaymnt" runat="server"  ></asp:Label></strong>
<strong style="font-size:larger;color:Red"  class="headerContent"><asp:Label ID="Label10" runat="server"  ></asp:Label></strong>
</div>
<strong style="font-size:larger"> Paid</strong>

<table style="width:100%" id="Table3" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
  <tr class="headerContent" > 
<td class="contentField" align="center" style="width:20%" rowspan="2">Zones</td>
<td style="width:40%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:40%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
</tr>

<tr class="headerContent2" id="tr75">
<td class="contentField" style="width:20%"  align="center"> Chennai Zone</td>
<td style="width:20%" class="contentField" align="center"> 
<asp:Label ID="lblttk24No" runat ="server"  ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" >
<asp:Label ID="lblttk24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center"><asp:Label ID="lblttkCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="right"><asp:Label ID="lblttkCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr77">
<td style="width:20%" class="contentField" align="center" >Coimbatore Zone</td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblMedi24No" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblMedi24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="center"><asp:Label ID="lblMediNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblMediCumAmt" runat ="server"></asp:Label></td>
</tr>


<tr class="headerContent2" id="tr79">
<td style="width:20%" class="contentField"  align="center">Madurai Zone</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblMdIn24No" runat ="server"></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblMdIn24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblMdInCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblMdInCumAmt" runat ="server"></asp:Label></td>

</tr>


</table>
<strong style="font-size:larger"> Un-Paid</strong>
<table style="width:100%" id="Table4" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
 <tr class="headerContent" > 
<td class="contentField" align="center" style="width:20%" rowspan="2">Zones</td>
<td style="width:40%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:40%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
</tr>

<tr class="headerContent2" id="tr81">
<td class="contentField" style="width:20%"  align="center">Chennai Zone</td>

<td style="width:20%" class="contentField" align="center"> 
<asp:Label ID="lblUttk24No" runat ="server"  ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" >
<asp:Label ID="lblUttk24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center"><asp:Label ID="lblUttkCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="right"><asp:Label ID="lblUttkCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr83">
<td style="width:20%" class="contentField"  align="center" >Coimbatore Zone</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblUMedi24No" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblUMedi24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="center"><asp:Label ID="lblUMediCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblUMediCumAmt" runat ="server"></asp:Label></td>

</tr>

<tr class="headerContent2" id="tr85">
<td style="width:20%" class="contentField"  align="center">Madurai Zone</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblUMd24No" runat ="server"></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblUMd24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblUMdCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblUMdCumAmt" runat ="server"></asp:Label></td>

</tr>



</table>
 <strong style="font-size:larger"> Cancelled</strong>
  <table style="width:100%" id="Table6" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
 <tr class="headerContent" > 
<td class="contentField" align="center" style="width:20%" rowspan="2">Zones</td>
<td style="width:40%" align="center" class="content" colspan ="2">Last 24 hours </td>
<td class="contentField" align="center" style="width:40%" colspan ="2">Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
<td style="width:20%" align="center" class="content">No. </td>
<td class="contentField" align="center" style="width:20%">Amount</td>
</tr>

<tr class="headerContent2" id="tr93">
<td class="contentField" style="width:20%"  align="center">Chennai Zone</td>

<td style="width:20%" class="contentField" align="center"> 
<asp:Label ID="lblCttkC24No" runat ="server"  ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" >
<asp:Label ID="lblCttkC24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center"><asp:Label ID="lblCttkCunNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="right"><asp:Label ID="lblCttkCumAmt" runat ="server" ></asp:Label></td>

</tr>

<tr  id="tr95">
<td style="width:20%" class="contentField"  align="center" >Coimbatore Zone</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblCMedi24No" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblCMedi24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField"  align="center"><asp:Label ID="lblCMediCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblCMediCumAmt" runat ="server"></asp:Label></td>

</tr>

<tr class="headerContent2" id="tr97">
<td style="width:20%" class="contentField" align="center">Madurai Zone</td>

<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblCMd24No" runat ="server"></asp:Label></td>
<td style="width:20%" class="contentField" align="right"><asp:Label ID="lblCMd24Amt" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="center" ><asp:Label ID="lblCMdCumNo" runat ="server" ></asp:Label></td>
<td style="width:20%" class="contentField" align="right" ><asp:Label ID="lblCMdCumAmt" runat ="server"></asp:Label></td>

</tr>


</table>
</div>


<div id="searchtab6" class="tabcontent">
<table style="width:100%" id="Table5" runat="server" class="content"  border="1" 
  bordercolor="black"  cellpadding="0" cellspacing="0">
  
   <tr class="headerContent" > 
<td class="contentField" align="center" style="width:20%" rowspan="2">Zones</td>
<td style="width:40%" align="center" class="content" visible="false" >Last 24 hours </td>
<td class="contentField" align="center" style="width:40%" visible="false" >Cumulative</td>
</tr>
<tr class="headerContent" > 
<td style="width:40%" align="center" class="content" visible="false">No. of card issued </td>
<td style="width:40%" align="center" class="content">No. of card issued </td>
</tr>


<tr class="headerContent2" id="tr87">
<td class="contentField" style="width:20%" align="center" > Chennai Zone</td>

<td style="width:40%" class="contentField" align="center" visible="false"> 
<asp:Label ID="Label3" runat ="server" visible="false" >0</asp:Label></td>
<td style="width:25%" class="contentField"  align="right"><asp:Label ID="Label5" runat ="server" >4269182</asp:Label></td>

</tr>

<tr  id="tr89">
<td style="width:25%" class="contentField"  align="center" >Coimbatore Zone</td>
<td style="width:25%" class="contentField" align="center"  visible="false"><asp:Label ID="Label7" runat ="server" visible="false" >0</asp:Label></td>
<td style="width:25%" class="contentField"  align="right"><asp:Label ID="Label9" runat ="server" >3321734</asp:Label></td>
</tr>

<tr class="headerContent2" id="tr91">
<td style="width:25%" class="contentField"  align="center">Madurai Zone</td>
<td style="width:25%" class="contentField" align="center" visible="false"><asp:Label ID="Label11" runat ="server" visible="false">0</asp:Label></td>
<td style="width:25%" class="contentField"  align="right"><asp:Label ID="Label13" runat ="server" >3199622</asp:Label></td>
</tr>

<tr id="tr2" class="gridheader" >
<td style="width:25%" class="contentField"  align="center">Grand Total</td>
<td style="width:25%" class="contentField" align="center" visible="false"></td>
<td style="width:25%" class="contentField"  align="right" ><asp:Label ID="Label4" runat ="server"  >10790538</asp:Label></td>
</tr>
</table>
</div>

</div>

</td>
</tr>
</table>
 </td>
 </tr>
 
   <tr style="border-top-color:#7e9fff">
 <td colspan="2" align="right" class="bluecontent" style="background-image:url('ajaxtabs/shade.gif')">
 Powered By <a href="http://www.remedinet.com/" target="hConnectLogin"> remedinet.com <img alt="Remedinet" src="../images/logo.png" style="border:0;" /></a>
 </td>
 </tr>
 </table>
 </div>

 <script type="text/javascript">

var myprofile=new ddtabcontent("stab1")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>


 <script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>

 <script type="text/javascript">

var myprofile=new ddtabcontent("ePaytab1")
myprofile.setpersist(true)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>

<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
 TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please wait...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 
 
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel3">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 


 <asp:Panel ID="pnlPopup1" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please wait...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 
</form>
</body>
</html>
