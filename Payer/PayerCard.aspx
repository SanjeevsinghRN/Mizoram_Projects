<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerCard.aspx.cs" Inherits="Payer_PayerCard"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head>
<meta http-equiv="content-type" content="text/html; charset=utf-8" />

 <title>Member ID Card</title>
 <style type="text/css">
 .OuterBorderCSS
 {
 
    border-color: black;
    
    background: #D76243;
   border-style: solid;
   -webkit-print-color-adjust: exact; 
 }
 .LogoCSS
 {
    height:55px;
    position: fixed;
    bottom: 258px;
    right: 1150px;
    left: 145px;
    top: 13px;
 }
  .PhotoCSS
 {
    height: 62px;
    width:70px;
    bottom: 172px;
    right: 1060px;
    left: 250px;
    top: 150px;
 }
 .TrCSS {
  border-top: thin solid;
  border-top-color: white;
  border-top-width : 2px;
  border-bottom: thin solid;
  border-top-color: white;
  border-bottom-width : 2px;
}
table, th, td {
    border: 0px solid black;
    border-collapse: collapse;
    border-color:white;
}
.divCSS {
    border-style: solid;
    border-width: 1px 0px 1px 0px;
    border-collapse: collapse;
    border-color:white;
    width:100%; 
    height:60px; 
    font-weight:bold;
    font-size: 13px;
    text-align:right
}
.HeaderCSS
{
font-size: 15px;
font-weight: bold;
color:white;
}
.HeaderBackCSS
{
font-size: 15px;
font-weight: bold;
color:white;
text-align:right
}
.BackHeaderCSS
{
font-size: 7px;
color:white;
}
.ContentCSS
{
font-size: 12px;
color:Black;
font-weight: bold;
}
.divChip {
    height: 50px;
    width: 50px;
    background-color: powderblue;
}
#divChip1, #divChip2
{
    display:inline;
}
</style>
 <script language="javascript" type="text/javascript">
        function printDiv(divID) {
            //Get the HTML of div
            var divElements = document.getElementById(divID).innerHTML;
            //Get the HTML of whole page
            var oldPage = document.body.innerHTML;
            //Reset the page's HTML with div's HTML only
            document.body.innerHTML = 
              "<html><head><title></title></head><body ondragstart="return false" draggable="false">" + 
              divElements + "</body>";
            //Print Page
            window.print();
            //Restore orignal HTML
            document.body.innerHTML = oldPage;
        }
    </script>
</head>
<%--<body ondragstart="return false" draggable="false" >--%>
<body ondragstart="return false" draggable="false" onload="javascript:printDiv('printablediv')">
 <form id="form1" runat="server">
 <div id="printablediv" style="width: 100%;  height: 200px">
<table>
<tr>
<td> 
<table class="OuterBorderCSS" style="width:3.38583in; height:2.12598in;">
<tr style="height:35%;" >

<td style="width:50%" valign="top" colspan="3" align="center">
<img runat="server" class="LogoCSS" alt="" src="../NewUI_V4/img/Logo.png" id="TN_Logo"/>
<br /><br /><br />
 <asp:Label ID="Label1" runat="server" CssClass="HeaderCSS">Government of Mizoram</asp:Label> 

</td>

</tr>
<tr>
<td class="td" colspan="3">


<div class="divCSS">
<div id="divChip1" ></div>
<div id="divChip2">
<div style="width: 62px; float:left; height:62px;">
<img runat="server" src="" style="width: 65px; float:left; height:60px;"  alt=""  id="Img_QrCode"/> </div>
<div style="width: 259px; float:left; height:20px;text-align: left">&nbsp;&nbsp;Health & Family Welfare Department</div><br />
<div style="width: 259px; float:left; height:20px;text-align: left">&nbsp;&nbsp;Mizoram State Healthcare Scheme</div><br />
<div style="width: 259px; float:left; height:20px;text-align: left;font-size:10px;">&nbsp;&nbsp;(AB-PMJAY leh MSHCS)</div>
</div>
</div>
</td>
</tr>
<tr style="height:35%">
<td colspan="3" style="width:70%" align="left" valign="top">
<div style="width: 250px; float:left; height:48px;text-align: left; ">
<asp:Label ID="lblPolicyNo" runat="server"  CssClass="ContentCSS" ></asp:Label><br />
<asp:Label ID="lblName" runat="server"  Font-Bold="true" CssClass="ContentCSS" Font-Names="LT-ET-Ramya" ></asp:Label><br />
<asp:Label ID="lblAddress" runat="server"  CssClass="ContentCSS" Font-Names="LT-ET-Ramya"></asp:Label>,
<asp:Label ID="lblDistrict" runat="server"  CssClass="ContentCSS" Font-Names="LT-ET-Ramya"></asp:Label><br />
<%--<div style="width: 250px; float:left; height:24px;text-align: left;font-size:small" runat="server" id= "divMembdetails">--%>
<%--</div>--%>
</div>
<div style="width:70px; float:right; height:62px; text-align: left; top: 158px">
<img runat="server" src="" class="PhotoCSS"  alt=""  id = "ImgMember" style="border: 0px solid transparent;"/>
</div>
</td>
</tr>
</table>
 </td>
<td>
<table class="OuterBorderCSS" style="width:3.38583in; height:2.12598in;">
<tr style="height:30%;" >

<td style="width:50%" valign="top" class="BackHeaderCSS">
<asp:Label ID="Label2" runat="server" CssClass="HeaderBackCSS" >&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;सदस्यता पहचान पत्र</asp:Label> 
<hr />
<ul style="list-style-type:disc">
  <li>इस कार्ड को बहुत सुरक्षित रखें.</li>
  <li>यह एक गैर-मौद्रिक निःशुल्क कार्यक्रम है, यदि कोई इस कार्यक्रम से लाभ उठाने के लिए पैसे मांगता है, तो शिकायत करें और विवरण जानें</li>
</ul> 
<div style="text-align:center">
सहायता नं / Help Line
</div>

</td>

</tr>
<tr>
<td class="td" align="center" style ="font-weight:bold; font-size:12px; color:White">
<hr />
1800 000 0000
<hr />
</td>
</tr>
<tr style="height:35%" >
<td class="BackHeaderCSS" valign="top">
<div style="text-align:right">कृपया सम्पर्क करें</div>
<div style="text-align:center; font-size:8px">
Mizoram State Health Care Society (MSHCS)<br />
Dinthar, Aizawl, Mizoram - 796009<br />
Website: https://health.mizoram.gov.in<br />
E-mail: shamizoram@gmail.com<br />
shamizoramlocal@gmail.com <br />
Phone No : 0389-2310842, Fax : 0389-2310844
</div>
</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
 </form>
</body>
</html>
