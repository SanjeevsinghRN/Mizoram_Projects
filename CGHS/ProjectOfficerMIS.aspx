<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProjectOfficerMIS.aspx.cs" Inherits="CGHS_ProjectOfficerMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>hComm: Hospital Management Platform MIS Reports</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css"/>
<link type="text/css" href="../Progress.css" rel="stylesheet"/>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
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
if(!maxdate(93))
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
<asp:DropDownList ID="RequestTypeDDL" runat="server"
CssClass="content" Width="50%" > 
<asp:ListItem Value="1">Patient Visit</asp:ListItem>
<asp:ListItem Value="2">Hospital Visit</asp:ListItem>
</asp:DropDownList>
</td >
<td class="contentField" style="width:23%">Status</td>
<td style="width:27%">
<asp:DropDownList ID="ddlStatus" runat="server" CssClass="content" Width="80%">
<asp:ListItem Value="-1" Text="All" Selected="True"></asp:ListItem>
 <asp:ListItem Text="Submitted" Value="Submitted"></asp:ListItem>
 <asp:ListItem Text="Approved" Value="Approved"></asp:ListItem>
 <asp:ListItem Text="No Discrepancy" Value="No Discrepancy"></asp:ListItem>
 <asp:ListItem Text="Money Collection" Value="Money Collection"></asp:ListItem>
 <asp:ListItem Text="Dissatisfied Treatment " Value="Dissatisfied Treatment"></asp:ListItem>
</asp:DropDownList>
</td>
</tr>
<tr >
<td class="contentbold" > Duration: From</td>
<td>
<input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  
</td>
<td class="contentbold" >To</td>
<td ><input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> </td>
 </tr>
<tr><td colspan="4" style="width:100%; height:200px; vertical-align:top;">
<asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="125px" OnClientClick="return ValidateDate()" OnClick="BTNGenerateMIS_Click" /> 
<asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px" OnClientClick="return expmisValidate();" Text="Expanded MIS" OnClick="Expandmis_Click"></asp:Button> 
<br />
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
<contenttemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<asp:GridView CssClass="content" ID="GridPatientVisit" Visible="false" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="REFNO" >
 <Columns>
    <asp:HyperLinkField DataTextField="VisitID" HeaderText="Ref ID"   SortExpression="VisitID" />
    <asp:BoundField DataField="REFNO" HeaderText="CMCHIS Ref ID" SortExpression="refno" />
    <asp:BoundField DataField="PR_NAME" HeaderText="Patient Name" SortExpression="PR_NAME" />
    <asp:BoundField DataField="DateofVisit" HeaderText="Date of Visit" SortExpression="DateofVisit" />
    <asp:BoundField DataField="DISTRICT" HeaderText="District" SortExpression="DISTRICT" />
    <asp:BoundField DataField="PR_POLNO" HeaderText="Smart Card No" SortExpression="PR_POLNO" />
    <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME" />
    <asp:BoundField DataField="PACKAGE_PRO" HeaderText="Treatment Plan" SortExpression="PACKAGE_PRO" />
    <asp:BoundField DataField="PO_STATUS" HeaderText="Status" SortExpression="PO_STATUS" />
	<asp:BoundField DataField="VigilanceofficerName" HeaderText="Submitted by" SortExpression="VigilanceofficerName" />
    <asp:BoundField DataField="modiffied_date" HeaderText="Submitted Date" SortExpression="modiffied_date" />
    </Columns>
    <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
    </asp:GridView>
<asp:GridView id="GridHospitalVisit" runat="server" Visible="false" Width="100%" CssClass="content" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="HospVisitId">
 <Columns>
    <asp:HyperLinkField DataTextField="HospVisitId" HeaderText="Ref ID"   SortExpression="HospVisitId" />
    <asp:BoundField DataField="DateofVisit" HeaderText="Date of Visit" SortExpression="DateofVisit" />
    <asp:BoundField DataField="DISTRICT" HeaderText="District" SortExpression="DISTRICT" />
    <asp:BoundField DataField="HospitalName" HeaderText="Hospital Name" SortExpression="HospitalName" />
    <asp:BoundField DataField="PO_STATUS" HeaderText="Status" SortExpression="PO_STATUS" />
	<asp:BoundField DataField="VigilanceofficerName" HeaderText="Submitted by" SortExpression="VigilanceofficerName" />
    <asp:BoundField DataField="modiffied_date" HeaderText="Submitted Date" SortExpression="modiffied_date" />
    </Columns>
    <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
    </asp:GridView>
 </contenttemplate>
 <Triggers>
<asp:AsyncPostBackTrigger ControlID="BTNGenerateMIS" />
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
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td></tr>
 </table>
 </form>
</body>
</html>
