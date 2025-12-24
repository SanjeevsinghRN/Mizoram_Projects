<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PolicySearchUpdate.aspx.cs" Inherits="Payer_PolicySearchUpdate" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>
<script type="text/javascript" language="javascript">
 function ValidateDate()
 {
	var dt=document.getElementById('<%=txtFromDate.ClientID %>');
 var	dt1=document.getElementById('<%=txtToDate.ClientID %>');
 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 if (isDate1(dt1.value)==false)
 
 {
 dt1.focus();
 return false;
 }
 return date1();
 }

 return true
 }

function date1()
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
 return maxdate(36600); 
}
}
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
 var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
 var difference = to.getTime() - from.getTime();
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
</script> 

<script type="text/javascript" language="javascript">
function DatePassedCheck(date1)
{
var now=new Date();
var date2=now.format("dd/MM/yyyy");
var array1=date1.split("/");
var array2=date2.split("/");

var month1=array1[1];
var day1=array1[0];
var year1=array1[2];
var month2=array2[1];
var day2=array2[0];
var year2=array2[2];
var flag=false;

if(parseInt(year1,10)<parseInt(year2,10))
{
 return true;
}
else if(parseInt(year1,10)==parseInt(year2,10))
{
 if(parseInt(month1,10)<parseInt(month2,10))
 {
 return true;
 }
 else if(parseInt(month1,10)==parseInt(month2,10))
 {
 if(parseInt(day1,10)<=parseInt(day2,10))
 {
 return true;
 }
 else
 {
 flag=true;
 }
 }
 else
 {
 flag=true;
 }
}
else
{
 flag=true;
}
if(flag)
{
 alert("First Premium Paid Date Should be less than or equal to Today !!"); 
 return false;
}
}

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}
</script>
 
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=Txtpolno.ClientID%>').value.length<3) 
{
 alert('Please Enter Policy No. !!');
 document.getElementById("<%=Txtpolno.ClientID%>").focus();
 return false;
}

/*
if(document.getElementById('<%=DdlInsTPA.ClientID%>').value=="0")
{
 alert('Please Select Insurance Co. !!');
 document.getElementById("<%=DdlInsTPA.ClientID%>").focus();
 return false;
}
*/

if(document.getElementById('<%=Txtpolprem.ClientID%>').value.length<1)
{
 alert('Please Enter Policy Premium !!');
 document.getElementById("<%=Txtpolprem.ClientID%>").focus();
 return false;
}


if(document.getElementById('<%=ddlpolicytype.ClientID%>').value=="0")
{
 alert('Please Enter Policy Type !!');
 document.getElementById("<%=ddlpolicytype.ClientID%>").focus();
 return false;
}


if(document.getElementById('<%=Txtpolsum.ClientID%>').value.length<1)
{
 alert('Please Enter Policy Sum Assured !!');
 document.getElementById("<%=Txtpolsum.ClientID%>").focus();
 return false;
} 

var rdomembtype=document.getElementsByName("<%=RadMembType.ClientID%>"); 
if(rdomembtype.length==3)
{
 if(rdomembtype[1].checked)
 {
 if(document.getElementById("<%=ddlcorporate.ClientID%>").value=="0")
 {
 alert("Please Select Corporate !!");
 document.getElementById("<%=ddlcorporate.ClientID%>").focus();
 return false;
 }
 if(document.getElementById("<%=TxtEmpNo.ClientID%>").value.length<1)
 {
 alert("Please Enter Employee No. !!");
 document.getElementById("<%=TxtEmpNo.ClientID%>").focus();
 return false;
 }
 }
} 

var fromdt=document.getElementById('<%=txtFromDate.ClientID %>');
if(fromdt.value.length<1)
{
 alert('Please Enter Policy Start Date !!');
 fromdt.focus();
 return false;
}
if(fromdt.value.length>0)
{
if (isDate1(fromdt.value)==false)
{
fromdt.focus();
return false;
}
}

var todt=document.getElementById('<%=txtToDate.ClientID %>');
if(todt.value.length<1)
{
 alert('Please Enter Policy Closure Date !!');
 todt.focus();
 return false;
}
if(todt.value.length>0)
{
if (isDate1(todt.value)==false)
{
todt.focus();
return false;
}
}

if(date1()==false)
{
return false;
}

/*
var paiddt=document.getElementById('<%=TxtFirstPremDate.ClientID %>');

if(paiddt.value.length>9)
{
if (isDate1(paiddt.value)==false)
{
paiddt.focus();
return false;
}
}
*/

if(DatePassedCheck(paiddt.value)==false)
{
paiddt.value="";
paiddt.focus();
return false;
}

return true;
} 

function validateSearchinput()
{
	var input=document.getElementById('<%=Textsearch.ClientID%>').value;
 if(input.length<3||input.length>50)
 {
 alert("Please Enter Search Input of atleast 3 Character !!");
 return false;
 }
} 

function SetMasterContextKey()
 { 
 a=document.getElementById('<%=hidTpacode.ClientID %>').value; 
 if($find('ACBVillage'))
 {
 $find('ACBVillage').set_contextKey(a); 
 }
 } 
 
 function VillageAutoSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var villagename=eventArgs.get_value();
 if(villagename.length>2)
 { 
 document.getElementById(txtid).value=villagename; 
 }
 else
 { 
 document.getElementById(txtid).value=villagename;
 }
} 
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Policy Search and Update Management</div>
<table style="width:100%; text-align:center">
 <tr >
 <td style="height:500px; vertical-align:top"> 
 
 <div style="height:25px"></div>
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50" ToolTip="Search input is case sensitive. e.g., ABC is different than abc."></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return validateSearchinput();" OnClick="Btnsearch_OnClick"/>
 <div style="height:25px"></div>
 <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblPolicyMsg1" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <table style="width:100%; text-align:left" class="content" id="Tab_PolicyData" visible="false" runat="server">
 <tr>
 <td class="contentField">
 Policy No.<sup>*</sup></td>
 <td><asp:TextBox ID="Txtpolno" runat="server" MaxLength="50" Width="98%" Enabled="false"></asp:TextBox></td>
 <td class="contentField">
 </td>
 <td>
 </td>
 </tr>
 <tr>
 <td style="width:25%;" class="contentbold"><asp:Label ID="LblIns_TPA" runat="server">Insurance</asp:Label><sup>*</sup></td>
 <td style="width:25%;">
 <asp:DropDownList ID="DdlInsTPA" runat="server" CssClass="content" Width="98%" AutoPostBack="true" OnSelectedIndexChanged="DdlInsTPA_SelectedIndexChanged"/>
 </td>
 <td class="contentField" style="width:25%">
 Policy Premium<sup>*</sup></td>
 <td style="width:25%">
 <asp:TextBox ID="Txtpolprem" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Policy Product<sup>*</sup></td>
 <td>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="ddlpolicytype" runat="server" Width="98%" CssClass="content" >
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlInsTPA" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 <td class="contentField">
 Policy Sum Assured<sup>*</sup></td>
 <td><asp:TextBox ID="Txtpolsum" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
 </tr>
 <tr id="tr_memType" runat="server" visible="false">
 <td class="contentField">
 Member Type<sup>*</sup></td>
 <td>
 <asp:RadioButtonList ID="RadMembType" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Selected="True" Value="0">Retail</asp:ListItem>
 <asp:ListItem Value="1">Corporate</asp:ListItem>
 <asp:ListItem Value="2">Government</asp:ListItem>
 </asp:RadioButtonList></td>
 <td class="contentField">
 Corporate</td>
 <td> <asp:DropDownList ID="ddlcorporate" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList> </td>
 </tr>
 <tr>
 <td class="contentField"><asp:Label ID="LblBranchZoneH" runat="server" >Branch Zone/Project Office</asp:Label></td>
 <td>
 <asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlBranchZone_OnSelectedIndexChanged">
 </asp:DropDownList>
 </td>
 
 <td class="contentField"><asp:Label ID="LblBranchNameH" runat="server" >Branch Name/Circle</asp:Label></td>
 <td><asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="DdlBranch" runat="server" Width="98%" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlBranch_OnSelectedIndexChanged">
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DDLtpaZone" /> 

 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Agent/Officer<sup>*</sup></td>
 <td>
 <asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="ddlagent" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DdlBranch" /> 
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td class="contentField">
 Employee No.</td>
 <td>
 <asp:TextBox ID="TxtEmpNo" runat="server" MaxLength="10" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Policy Start Date<sup>*</sup></td>
 <td><input id="txtFromDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
 </td>
 <td class="contentField">
 Policy Closure Date<sup>*</sup></td>
 <td><input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 </td>
 </tr>
 <tr  id="tr_premiumFreq" runat="server" visible="false">
 <td class="contentField">
 First Premium Paid Date</td>
 <td><input id="TxtFirstPremDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=TxtFirstPremDate.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 
 </td>
 <td class="contentField">
 Premium Frequency</td>
 <td>
 <asp:DropDownList ID="Ddlfrequency" runat="server">
 <asp:ListItem>Monthly</asp:ListItem>
 <asp:ListItem>Quarterly</asp:ListItem>
 <asp:ListItem>Half Yearly</asp:ListItem>
 <asp:ListItem>Yearly</asp:ListItem>
 <asp:ListItem>One Time</asp:ListItem>
 </asp:DropDownList>
 </td>
 </tr>
 <tr class="headerContent2">
 <td>Family Type</td>
 <td>Family Card Type </td>
 <td>Card No.</td>
 <td>Group/Division</td>
 
 </tr>
 <tr>
 <td> <asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" >
 </asp:DropDownList>
 </td>
 <td><asp:DropDownList ID="DdlCardType" runat="server" CssClass="content" Width="98%">
 </asp:DropDownList> 
 </td>
 <td> 
 <asp:TextBox ID="TxtRationCardNo" runat="server" MaxLength="30" Width="98%"></asp:TextBox>
 </td>
 <td> <asp:DropDownList ID="DdlGroupDivision" runat="server" CssClass="content" >
 </asp:DropDownList>
 </td>
 
 </tr>
 
 <tr class="headerContent2">

 <td> Nominee Name</td>
 <td> Relation with Main Member</td>
 <td>Village</td>
 <td></td>
 </tr>
 <tr>
 
 <td><asp:TextBox ID="TxtName" runat="server" MaxLength="50" Width="95%"></asp:TextBox></td>
 <td><asp:DropDownList ID="DdlRelation" runat="server" CssClass="content" Width="98%" ></asp:DropDownList></td>
 <td><asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
 <input type="hidden" runat="server" id="hidTpacode" />
 </td>
 <td></td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:Button ID="BtnPolicy" runat="server" Text="Update" CssClass="formbuttonb" Width="120px" OnClick="BtnUpdate_OnClick"/>
 </td>
 </tr>
 
 </table>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="Btnsearch"></asp:AsyncPostBackTrigger>
  <asp:AsyncPostBackTrigger ControlID="DdlBranch" />
 </Triggers> 
 </asp:UpdatePanel>
 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnPolicy"></asp:AsyncPostBackTrigger>
 <asp:AsyncPostBackTrigger ControlID="Btnsearch"></asp:AsyncPostBackTrigger>
 
 </Triggers> 
 </asp:UpdatePanel>
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel4" >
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </td>
 </tr>
</table>
 <div style="height:50px">

</div>
</form>
</body>
</html>
