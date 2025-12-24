<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TpaHighEndPPNMISDataNew.aspx.cs" Inherits="PPN_TPA_UI_TpaHighEndPPNMISDataNew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>hComm: Hospital Management Platform MIS Reports</title>
<link rel="stylesheet" href="../../../Stylehcon.css" type="text/css"/>
<link type="text/css" href="../../../Progress.css" rel="stylesheet"/>
<script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
<script type="text/javascript" language="javascript">
document.write(getCalendarStyles());
</script>
<script type="text/javascript" language="javascript" id="jscal1x">
var cal1x = new CalendarPopup("testdiv1");
</script>
<script language="javascript" type="text/javascript">

function ValidateDate()
{
var dt=document.getElementById('<%=txtFromDate.ClientID%>');
var dt1=document.getElementById('<%=txtToDate.ClientID%>');
if(dt.value.length>0)
{
if(isDate1(dt.value)==false)
{
dt.focus();
return false;
}
if(isDate1(dt1.value)==false)
{
dt1.focus();
return false;
}
if(!date1())
{
return false;
}
else
{
return true;
}
}
else
{
return true;
}
}

functiondate1()
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
{
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
if(compareDate(date1,date2)==false)
{
document.getElementById('<%=txtToDate.ClientID%>').value="";
return false;
}
else
{
if(!maxdate(181))
{
return false;
}
else
{
return true;
}
}
}
}
function onUpdating(){
var pnlPopup =$get('<%=this.pnlPopup.ClientID%>');
pnlPopup.style.display ='';	
var x=400;
var y=140;
Sys.UI.DomElement.setLocation(pnlPopup,x,y);
}
function onUpdated(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
pnlPopup.style.display ='none';
}

function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
{
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
var array1=date1.split("/");
var array2=date2.split("/");
var month1=array1[1];
var day1=array1[0];
var year1=array1[2];
var month2=array2[1];
var day2=array2[0];
var year2=array2[2];
var from =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
var to=new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
var difference = to.getTime()-from.getTime();
var daysDifference = Math.floor(difference/1000/60/60/24);
difference -= daysDifference*1000*60*60*24;
if(daysDifference >= parseInt(maxval,10))
{
 alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
document.getElementById('<%=txtToDate.ClientID%>').value="";
return false;
}
else
{
return true;
}
}

}
function expmisValidate()
{ 
if(!ValidateDate())
{
return false;
}
HIDEBTN('btnexp');
}

function excelValidate()
{
if(!ValidateDate())
{
return false;
}
HIDEBTN('btnexcel');
}

function RTAValidate()
{ 
if(!ValidateDate())
{
return false;
}
HIDEBTN('btnrta');
}

function HIDEBTN(btntype)
{
var timeout=10000;
if(btntype=='btnexp')
{
document.getElementById("<%=Expandmis.ClientID%>").style.visibility='hidden';
setTimeout("document.getElementById('<%=Expandmis.ClientID%>').style.visibility='visible'",10000)
}
else if(btntype=='btnexcel')
{
document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden';
setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000)
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<table class="content" width="100%" onmouseover="parent.resizeCaller();">

<tr class="contentBack">
<td class="contentField" style="width:24%">Request type</td>
<td style="width:26%">
<asp:DropDownList ID="RequestTypeDDL" runat="server" AutoPostBack="true" CssClass="content" Width="50%" OnSelectedIndexChanged="RequestTypeDDL_SelectedIndexChanged"> 
<%--<asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>--%>
<asp:ListItem Value="Claims">Claims</asp:ListItem>
</asp:DropDownList>
</td >
</tr>



 <tr class="contentBack" style="display:none;">
<td class="contentField" style="width:24%">Request type</td>
<td style="width:26%">
<asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" CssClass="content" Width="50%" OnSelectedIndexChanged="RequestTypeDDL_SelectedIndexChanged"> 
<asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
<asp:ListItem Value="Claims">Claims</asp:ListItem>
</asp:DropDownList>
</td >

<td class="contentField" style="width:23%;" >Status</td>
<td style="width:27%"><asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="80%" style="display:none;"></asp:DropDownList>
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="RequestTypeDDL" /> 
</Triggers>
</asp:UpdatePanel></td>
</tr>
<tr >
<td class="contentField"> <asp:Label ID="LblH" runat="server">Hospital</asp:Label> </td>
<td > <asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="100%"></asp:DropDownList> </td>
<td class="contentField"> <asp:Label ID="LblPayer" runat="server" style="display:none;">Payer </asp:Label> </td>
<td> <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" Width="100%" style="display:none;"></asp:DropDownList> </td>
</tr>
<tr class="contentBack">
<td class="contentField"><asp:Label ID="lblZone" runat="server" style="display:none;">Zone</asp:Label> </td>
<td > <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" Width="60%" style="display:none;"></asp:DropDownList> </td>
<td class="contentField"><asp:Label ID="lblTAT" runat="server" style="display:none;">TAT </asp:Label></td>
<td> <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:DropDownList ID="ddlTAT" runat="server" CssClass="content" Width="60%" style="display:none;"></asp:DropDownList>
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="RequestTypeDDL" /> 
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr  runat="server" id="TR_DistVillage" visible="false" style="display:none;">
<td class="contentField"><asp:Label runat="server" ID="lblVillage" Visible="false">Village</asp:Label> </td>
<td><asp:DropDownList id="DdlVillage" runat="server" CssClass="content" Width="60%" Visible="false"></asp:DropDownList> </td>
<td class="contentField"><asp:Label runat="server" ID="LblDistrict" Visible="false">District</asp:Label></td>
<td><asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" Width="60%" Visible="false"></asp:DropDownList></td>
</tr>
<tr runat="server" class="contentBack" id="TR_FamilyCardType" visible="false" style="display:none;">
<td class="contentField"><asp:Label runat="server" ID="lblFamilyType" Visible="false" > Family Type </asp:Label></td>
<td><asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" Visible="false" Width="60%"></asp:DropDownList></td>
<td class="contentField"><asp:Label runat="server" ID="lblcardType" Visible="false"> Card Type </asp:Label></td>
<td><asp:DropDownList ID="DdlCardType" runat="server" CssClass="content" Visible="false" Width="60%"></asp:DropDownList></td>
</tr>
<tr >
<td  class="contentField" style="width:24%; display:none;">Gender</td>
<td style="width:26%">
<asp:DropDownList ID="DDLGender" runat="server"  CssClass="content" Width="60%" style="display:none;"> 
<asp:ListItem Value="0">Select Gender</asp:ListItem>
<asp:ListItem Value="1">Male</asp:ListItem>
<asp:ListItem Value="2">Female</asp:ListItem>
<asp:ListItem Value="3">Transgender</asp:ListItem>
</asp:DropDownList>
</td >
<td class="contentField" style="width:23%;display:none;">Age Group</td>
<td style="width:27%"><asp:DropDownList ID="DDLAgeGroup" runat="server" CssClass="content" Width="60%" style="display:none;"></asp:DropDownList></td>
</tr>
<tr  runat="server" id="TR_Agent" >
<td class="contentbold" style="width:25%; display:none;"> Filter By</td>
<td style="width:25%" >
<asp:DropDownList ID="DdlDateFilter" runat="server" CssClass="content" Width="60%" style="display:none;">
<asp:ListItem Value="ST" Selected="true">Submission Time</asp:ListItem>
<asp:ListItem Value="AT">Authorized Time</asp:ListItem>
<asp:ListItem Value="FST">First Submission Time</asp:ListItem>
<asp:ListItem Value="BT">Both</asp:ListItem>
</asp:DropDownList>
</td>
<td class="contentField">
<asp:Label runat="server" ID="LblAgent" Visible="false" style="display:none;">Agent</asp:Label>
</td>
<td><asp:DropDownList id="DDLAgent" runat="server" CssClass="content" Width="60%" Visible="false" style="display:none;"></asp:DropDownList></td>
</tr>

<tr id="trDischargetype" runat="server" style="display:none;">
<td class="contentbold">Discharge Type</td>
<td class="contentField">
<asp:UpdatePanel ID="dischargePanel" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:DropDownList ID="ddlDischargetype" runat="server" Enabled="false"/>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="RequestTypeDDL" />
</Triggers>
</asp:UpdatePanel>

</td>
<td></td>
<td></td>
</tr>



<tr >
<td class="contentbold" > Duration: From</td>
<td>
<input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../../../images/calendar.jpg"/></a>
<div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  
</td>
<td class="contentbold" >To</td>
<td ><input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../../../images/calendar.jpg"/></a> </td>
 </tr>
<tr><td colspan="4" style="width:100%; height:200px; vertical-align:top;">
<asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="125px" OnClientClick="return ValidateDate()" OnClick="BTNGenerateMIS_Click" /> 
<%--<asp:Button id="BtnCaseVolume" runat="server" CssClass="formbutton" Width="125px" OnClientClick="return ValidateDate()" Text="Request Volume" OnClick="BtnCaseVolume_Click"></asp:Button> --%>
<%--<asp:Button id="Btnbillmis" runat="server" CssClass="formbutton" Width="105px" Text="Bill MIS" OnClientClick="return ValidateDate()" OnClick="Btnbillmis_Click"></asp:Button> --%>
<%--<asp:Button id="BtnMaternity" runat="server" CssClass="formbutton" Width="105px" Text="Maternity MIS" OnClientClick="return ValidateDate()" OnClick="BtnMaternity_Click" ></asp:Button>--%> 
<%--<asp:Button id="BtmPaqckageMIS" runat="server" CssClass="formbutton" Width="105px" Text="Package MIS" OnClientClick="return ValidateDate()" OnClick="BtmPaqckageMIS_Click" ></asp:Button> --%>
<asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px" OnClientClick="return excelValidate();"  OnClick="ExcelImageBtn_Click"/> 
<asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px" OnClientClick="return expmisValidate();" Text="Expanded MIS" Visible="false" OnClick="Expandmis_Click"></asp:Button> 
<%--<asp:Button id="BtnRTA" runat="server" CssClass="formbutton" Width="110px" OnClientClick="return RTAValidate();" Text="Accident MIS" OnClick="BtnRTA_Click"></asp:Button>--%> 
<br />
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
<contenttemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<asp:GridView id="GridView1" runat="server" CssClass="content" Width="100%" RowHeaderColumn="HOSPITAL" AllowSorting="True" PageSize="20" OnPageIndexChanging="GridView1_PageIndexChanging1" AllowPaging="True" AutoGenerateColumns="False">

       
<Columns>
<asp:BoundField DataField="Patient_Name" HeaderText="Patient Name" SortExpression="PatientName" /> 
<asp:BoundField DataField="Payer_Zone" HeaderText="Payer Zone" SortExpression="PayerZone" />  
<asp:BoundField DataField="Hospital" HeaderText="Hospital" SortExpression="Hospital"  />
<asp:BoundField DataField="App_Amt" HeaderText="App Amt" SortExpression="AppAmt" />
<asp:BoundField DataField="Package" HeaderText="Package" SortExpression="Package" />
<asp:BoundField DataField="Card_No" HeaderText="Card No" SortExpression="CardNo"/>
<asp:BoundField DataField="Patient_TPA_ID" HeaderText="Patient TPA ID" SortExpression="PatientTPAID"/> 
<asp:BoundField DataField="Ref_No" HeaderText="Ref No" SortExpression="RefNo"/>
<asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status"/>
<asp:BoundField DataField="AuthorizedTime" HeaderText="Authorized Time" SortExpression="AuthorizedTime" />
<asp:BoundField DataField="Final_App_Amt" HeaderText="Final App Amt" SortExpression="FinalAppAmt"/>
<asp:BoundField DataField="Claim_STATUS" HeaderText="Claim STATUS" SortExpression="ClaimSTATUS" />
<asp:BoundField DataField="Highend_Ref_No" HeaderText="Highend Ref No" SortExpression="HighendRefNo" />
<asp:BoundField DataField="PD_Approved_Date" HeaderText="PD Approved Date" SortExpression="PD Approved Date" />

<asp:BoundField DataField="PaymentStatus" HeaderText="Payment Status" SortExpression="Payment Status" />
<asp:BoundField DataField="Paid_Date" HeaderText="Paid Date" SortExpression="Paid Date" />
<asp:BoundField DataField="Paid_Amt" HeaderText="Paid Amt" SortExpression="Paid Amt" />

<asp:BoundField DataField="Total_Package" HeaderText="Total Package" SortExpression="Total Package" />    
<asp:BoundField DataField="TNHSP_SHARE" HeaderText="TNHSP Share" SortExpression="TNHSP Share" />    
</Columns>
     
    
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView> 
<asp:GridView CssClass="content" ID="GridView3" runat="server" EnableViewState="false" AutoGenerateColumns="False" Width="100%" >
<Columns>
<asp:BoundField DataField="Tpa" HeaderText="Payer" > 
<ItemStyle Width="300" />
</asp:BoundField>
<asp:BoundField DataField="DAY" HeaderText="Date"  Visible="false" />
<asp:BoundField DataField="total" HeaderText="#Total Requests" > 
</asp:BoundField>
<asp:BoundField DataField="processed" HeaderText="#Processed" >
</asp:BoundField>
<asp:BoundField DataField="validated" HeaderText="#Validated" Visible="false" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
</asp:GridView>
<asp:GridView id="GridView2" runat="server" CssClass="content" Width="100%" Visible="false"  AutoGenerateColumns="False" EnableViewState="false" >
<Columns>
<asp:BoundField DataField="hospname" HeaderText="Hospital" >
<ItemStyle Width="300" />
</asp:BoundField>
<asp:BoundField DataField="total" HeaderText="#Total Requests" />
<asp:BoundField DataField="processed" HeaderText="#Processed" />
<asp:BoundField DataField="validated" HeaderText="#Validated" Visible="false" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView> 
<asp:GridView CssClass="content" ID="GridView4" runat="server" EnableViewState="false" AutoGenerateColumns="False" Width="100%" >
<Columns>
<asp:BoundField DataField="Tpa" HeaderText="Payer" />
<asp:BoundField DataField="DAY" HeaderText="Date"  Visible="false" />
<asp:BoundField DataField="reqamt" HeaderText="REQ. AMT. " >
<HeaderStyle Width="150px" />
</asp:BoundField>
<asp:BoundField DataField="appamt" HeaderText="APP. AMT. " >
<HeaderStyle Width="150px" />
</asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
</asp:GridView> 
<asp:GridView CssClass="content" ID="GridView5" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  Width="100%" >
<Columns>
<asp:BoundField DataField="hospname" HeaderText="Hospital"  />
 <asp:BoundField DataField="DAY" HeaderText="Date"  Visible="false" />
 <asp:BoundField DataField="reqamt" HeaderText="BILL. AMT. " >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
 <asp:BoundField DataField="appamt" HeaderText="APP. AMT. " >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 
 <asp:GridView CssClass="content" ID="GVPackageMIS" runat="server"  AutoGenerateColumns="False" EnableViewState="false"  Width="100%" >
 <Columns>
 <asp:BoundField DataField="PACKAGE_PRO" HeaderText="Package Name" />
 <asp:BoundField DataField="volume" HeaderText="Volume" />
  <asp:BoundField DataField="reqamt" HeaderText="Bill. AMT." >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
  <asp:BoundField DataField="appamt" HeaderText="APP. AMT." >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
 
 <asp:GridView CssClass="content" ID="GVMaternityHosp" runat="server" EnableViewState="false" AutoGenerateColumns="False" Width="100%" >
 <Columns>
 <asp:HyperLinkField DataTextField="Tpa"  HeaderText="Payer" DataNavigateUrlFields="hospcode,fromdate,todate,reqtype,hospname,tpa,tpacode" DataNavigateUrlFormatString="MaternityMISZoomIn.aspx?hospcode={0}&fromdate={1}&todate={2}&reqtype={3}&hospname={4}&tpa={5}&tpacode={6}" Target="_blank"  /> 
 <asp:BoundField DataField="Total" HeaderText="Volume" >
 <HeaderStyle Width="150px" /></asp:BoundField>
 <asp:BoundField DataField="LCS" HeaderText="#LCS" >
 <HeaderStyle Width="150px" /></asp:BoundField>
  <asp:BoundField DataField="NORMALDEL" HeaderText="#Normal" >
 <HeaderStyle Width="150px" /></asp:BoundField>
 <asp:BoundField DataField="reqamt" HeaderText="Bill. AMT." >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
 <asp:BoundField DataField="appamt" HeaderText="APP. AMT. " >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>
 
  <asp:GridView CssClass="content" ID="GVMaternityTPA" runat="server" EnableViewState="false" AutoGenerateColumns="False" Width="100%" >
 <Columns>
 <asp:HyperLinkField DataTextField="hospname"  HeaderText="Hospital" DataNavigateUrlFields="hospcode,fromdate,todate,reqtype,hospname,tpa,tpacode" DataNavigateUrlFormatString="MaternityMISZoomIn.aspx?hospcode={0}&fromdate={1}&todate={2}&reqtype={3}&hospname={4}&tpa={5}&tpacode={6}" Target="_blank" /> 
 <asp:BoundField DataField="Total" HeaderText="Volume" >
 <HeaderStyle Width="150px" /></asp:BoundField>
 <asp:BoundField DataField="LCS" HeaderText="#LCS" >
 <HeaderStyle Width="150px" /></asp:BoundField>
  <asp:BoundField DataField="NORMALDEL" HeaderText="#Normal" >
 <HeaderStyle Width="150px" /></asp:BoundField>
 <asp:BoundField DataField="reqamt" HeaderText="Bill. AMT. " >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
 <asp:BoundField DataField="appamt" HeaderText="APP. AMT. " >
 <HeaderStyle Width="150px" />
 </asp:BoundField>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers>
<%-- <asp:asyncPostBackTrigger ControlID="BTNGenerateMIS" />
 <asp:AsyncPostBackTrigger ControlID="BtnCaseVolume"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="Btnbillmis"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="BtmPaqckageMIS"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="BtnMaternity"></asp:AsyncPostBackTrigger>--%>
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../../../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td></tr>
 </table>
 </form>
</body>
</html>
