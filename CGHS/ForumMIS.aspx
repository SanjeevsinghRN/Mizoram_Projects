<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForumMIS.aspx.cs" EnableEventValidation="false"  ValidateRequest="false"  Inherits="CGHS_ForumMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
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
}

function excelValidate()
{
if(!ValidateDate())
{
return false;
}
}

</script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<table class="content" width="100%" onmouseover="parent.resizeCaller();">
<tr class="contentBack">
 <td class="contentField" style="width:24%">
     <asp:Label ID="lblPayer" runat="server"></asp:Label>
     <sup>*</sup>:</td>
 <td style="width:26%">
     <asp:DropDownList ID="DdlProvider" runat="server"  OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
 </td >
 <td class="contentField" style="width:23%">
     Subject<sup>*</sup>:</td>
 <td style="width:27%">
     <asp:DropDownList ID="ddlForumSubject" runat="server" ></asp:DropDownList>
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
<asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px" OnClientClick="return excelValidate();"  OnClick="ExcelImageBtn_Click"/> 
<br />
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
<contenttemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<asp:GridView id="GridView1" runat="server" CssClass="content" Width="100%"  AllowSorting="True" PageSize="20" OnPageIndexChanging="GridView1_PageIndexChanging1" AllowPaging="True" AutoGenerateColumns="False">
<Columns>
 <asp:BoundField DataField="Hospital" HeaderText="Hospital" SortExpression="Hospital" /> 
 <asp:BoundField DataField="Question" HeaderText="Question" SortExpression="Question" /> 
 <asp:BoundField DataField="User ID" HeaderText="User ID" SortExpression="User ID" /> 
 <asp:BoundField DataField="Submit Date" HeaderText="Submit Date" SortExpression="Submit Date" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView> 

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BTNGenerateMIS" />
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
