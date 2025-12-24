<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PEDStatisticMIS.aspx.cs" Inherits="CGHS_PEDStatisticMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>PED Statistic MIS Reports </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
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
 </script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
 <script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 </script>
 <script language="javascript" type="text/javascript">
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
return maxdate(181); 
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
alert("Difference between From Date and To Date should be  less than "+maxval+" Days ");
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

function ValidateAppTypeSelORNot(btntype)
{ 
if(btntype=="btnexcel")
{   
if(document.getElementById('<%=GVPEDPatientMIS.ClientID%>'))
{
document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden';
setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000)
return true;
}
else
{
alert("First Generate Report to Download !!");
return false;
}
}
return ValidateDate();
} 

</script>
 
 <script type="text/javascript" language="javascript">

 function onUpdating(){

 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GVPEDPatientMIS.ClientID %>'); 
  pnlPopup.style.display = ''; 
 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';  
 } 
 function Decrement()
 { 
    CounterStart--; 
	if(CounterStart <= 0) 
	{	onUpdated(); }
	else 
	{ 	setTimeout('Decrement()',100);}
 }
 
 </script>
 
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 <tr>
 <td colspan="4" class="headerContent1" >
 PED Statistics Reports </td>
 </tr>
  <tr >
 <td  class="contentField" style="width:24%">
 Gender</td>
 <td style="width:26%">
 <asp:DropDownList ID="DDLGender" runat="server"  CssClass="content" Width="50%" > 
 <asp:ListItem Value="0">Select Gender</asp:ListItem>
 <asp:ListItem Value="1">Male</asp:ListItem>
 <asp:ListItem Value="2">Female</asp:ListItem>
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:23%">
 Age Group</td>
 <td style="width:27%">
 <asp:DropDownList ID="DDLAgeGroup" runat="server" CssClass="content" Width="50%">
 </asp:DropDownList>
 </td>
 </tr>
 <tr style="background-color:#f4f4ff;">
 <td class="contentbold"   style="width:25%" > Duration: From
 </td>
 <td  style="width:25%">
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  
 
 </td>
 <td class="contentbold"  style="width:25%"> To
 </td>
 <td  style="width:25%">
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 </td>
 </tr>
 
  <tr><td colspan="4" style="width:100%; height:400px; vertical-align:top;">
 <br />
 <asp:Button ID="BtnPEDPatientMIS" runat="server" Text="PED Patient MIS" CssClass="formbutton" Width="120px" OnClientClick="return ValidateDate()" OnClick="BtnPEDPatientMIS_Click" /> 
 &nbsp; <asp:Button ID="BtnPEDMemberMIS" runat="server" Text="PED Member MIS" CssClass="formbutton"  Visible="false" Width="120px" OnClick="BtnPEDMemberMIS_Click"  />
 &nbsp; <asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px"  OnClick="ExcelImageBtn_Click" /> 
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView id="GVPEDPatientMIS" runat="server" CssClass="content" Width="100%" AutoGenerateColumns="False" AllowSorting="True" >
 <Columns>
 <asp:HyperLinkField DataTextField="diseasetype"  HeaderText="PED" DataNavigateUrlFields="diseasetype,fromdate,todate,age1,age2,btntype,pedname,gender" DataNavigateUrlFormatString="PEDStatMISZoomIn.aspx?diseasetype={0}&fromdate={1}&todate={2}&age1={3}&age2={4}&btntype={5}&pedname={6}&gender={7}" Target="_blank"  SortExpression="diseasetype"/> 
 <asp:BoundField DataField="TOTAL" HeaderText="#Total" SortExpression="TOTAL" />
 <asp:BoundField DataField="Male" HeaderText="#Male" SortExpression="Male" />
 <asp:BoundField DataField="Female" HeaderText="#Female" SortExpression="Female" />
 <asp:BoundField DataField="Billamt" HeaderText="Bill Amt." SortExpression="Billamt" />
 <asp:BoundField DataField="Appamt" HeaderText="App. Amt." SortExpression="Appamt" />
 </Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>

 </contenttemplate>
 <Triggers>
<asp:asyncPostBackTrigger ControlID="BtnPEDPatientMIS"/>  
<asp:asyncPostBackTrigger ControlID="BtnPEDMemberMIS"/>  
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
