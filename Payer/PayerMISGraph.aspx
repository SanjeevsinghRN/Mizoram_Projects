<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMISGraph.aspx.cs" Inherits="Payer_PayerMISGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer Information Management Platform MIS Reports </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <style type="text/css">
	#zonechartpie
	{	
		float: center;
		width: 350px;
		height: 220px;
	}
	#Activepie
	{	
		float: center;
		width: 350px;
		height: 220px;
	}
	#corporatechartpie
	{	
		float: center;
		width: 350px;
		height: 220px;
	}
	#branchchartpie
	{	
		float: center;
		width: 350px;
		height: 220px;
	}
	#Policychartpie
	{	
		float: center;
		width: 350px;
		height: 220px;
	}
	#MemberLineAndBar
	{
		width: 500px;
		height: 350px;
		margin-bottom: 3px;
	}
</style> 
 <script type="text/javascript" language="JavaScript" src="../yuichart1.js"></script>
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
    var dt=document.getElementById('<%=txtFromDate.ClientID %>');
    var dt1=document.getElementById('<%=txtToDate.ClientID %>');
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
    if(!date1())
    {
    return false;
    }
    
    }
    document.getElementById('<%=BTNGenerateMIS.ClientID%>').style.display='none';
    setTimeout("document.getElementById('<%=BTNGenerateMIS.ClientID%>').style.display=''",10000);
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
if(!maxdate(366))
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
 return true
}

}
</script>
 </head>
 
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class="yui-skin-sam">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 <tr class="contentBack">
 <td class="contentField" style="width:25%">
 Payer Zone</td>
 <td style="width:25%">
 <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DDLtpaZone_OnSelectedIndexChanged">  
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:25%">
 Branch</td>
 <td style="width:25%"><asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> <asp:DropDownList ID="DropDownList1" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList> 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DDLtpaZone" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr >
 <td class="contentField">
 Policy Type
 </td>
 <td >
 <asp:DropDownList ID="DropDownList3" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList>
 </td>
 <td class="contentField">
 Corporate
 </td>
 <td>
 <asp:DropDownList ID="DropDownList4" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList>
 </td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Member type</td>
 <td>
 <asp:DropDownList ID="MemberTypeDDL" runat="server" CssClass="content"> 
  <asp:ListItem Value="0">Select Member type</asp:ListItem> 
 <asp:ListItem Value="1">Retail</asp:ListItem>
 <asp:ListItem Value="2">Corporate</asp:ListItem>
 <asp:ListItem Value="3">Government</asp:ListItem> 
 </asp:DropDownList>
 </td >
 <td class="contentField">
 Member Status</td>
 <td>
 <asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="80%">
 <asp:ListItem Value="0">Select Member Status</asp:ListItem> 
 <asp:ListItem Value="1">Active</asp:ListItem>
 <asp:ListItem Value="2">Inactive</asp:ListItem>
 </asp:DropDownList>
 </td>
 </tr>
 
 <tr>
 <td class="contentbold" > Duration: From
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  
 
 </td>
 <td class="contentbold" >To
 </td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a> 
 
 </td>
 </tr>
<tr><td colspan="4">
 <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS Graphs" CssClass="formbutton" OnClientClick="return ValidateDate();" OnClick="BTNGenerateMIS_Click"  /> 
     <br />
     <br />     
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>  
 <table class="content" width="100%" style="text-align:center">
 <tr class="headerContent"  >
 <td style="width:50%;">
Zone wise Member-Premium and Claims Pie Chart
 </td>
 <td style="width: 50%;">
Branch wise Member-Premium and Claims  Pie Chart
 </td>
 </tr>
 <tr>
 <td>
 <div id="zonechartpie" runat="server" ></div>
 <script type="text/javascript" language="javascript">
var zonenames='<%=ViewState["zone_name_count"]%>';      
var zoneList =zonenames.split("|");      
if(zonenames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var zone=new Array();
var zonename_count;
for(i=0;i<zoneList.length;i++)
{
zonename_count=zoneList[i].split(",");
zone.push({ Zonename: zonename_count[0],Count:zonename_count[1],zoneid:zonename_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(zone);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "Zonename", "Count","zoneid" ] };
var mychart = new YAHOO.widget.PieChart( "zonechartpie", opinionData,
{
	dataField: "Count",
	categoryField: "Zonename",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var clickvalue=event.item.zoneid;
var todate= document.getElementById('<%=txtToDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var PayerZone='<%=ViewState["PayerZone"]%>';
var Branch='<%=ViewState["Branch"]%>';
var PolicyType='<%=ViewState["PolicyType"]%>';
var Corporate='<%=ViewState["Corporate"]%>';
var Membertype='<%=ViewState["Membertype"]%>';
var MemberStatus='<%=ViewState["MemberStatus"]%>';
var branchid='<%=ViewState["branchid"]%>';
var policyid='<%=ViewState["policyid"]%>';
var corpname='<%=ViewState["corpname"]%>';
window.open("ZonewiseGraph.aspx?clickvalue="+clickvalue+"&todate=" + todate +"&fromdate=" + fromdate +"&PayerZone="+PayerZone+"&Branch="+Branch+"&PolicyType="+PolicyType+"&Corporate="+Corporate+"&Membertype="+Membertype+"&MemberStatus="+MemberStatus+"&branchid="+branchid+"&policyid="+policyid+"&corpname="+corpname+"","mywindow","menubar=1,resizable=1,width=700,height=500");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
 </td>
 <td>
 <div id="branchchartpie" runat="server" ></div>
 <script type="text/javascript" language="javascript">
var branchnames='<%=ViewState["branch_name_count"]%>';      
var branchList =branchnames.split("|");       
if(branchnames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var branch=new Array();
var branchname_count;
for(i=0;i<branchList.length;i++)
{
branchname_count=branchList[i].split(",");
branch.push({ Branchname: branchname_count[0], Count:branchname_count[1],branch:branchname_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(branch);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "Branchname", "Count","branch" ] };
var mychart = new YAHOO.widget.PieChart( "branchchartpie", opinionData,
{
	dataField: "Count",
	categoryField: "Branchname",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var clickvalue=event.item.branch;
var todate= document.getElementById('<%=txtToDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var PayerZone='<%=ViewState["PayerZone"]%>';
var Branch='<%=ViewState["Branch"]%>';
var PolicyType='<%=ViewState["PolicyType"]%>';
var Corporate='<%=ViewState["Corporate"]%>';
var Membertype='<%=ViewState["Membertype"]%>';
var MemberStatus='<%=ViewState["MemberStatus"]%>';
var policyid='<%=ViewState["policyid"]%>';
var corpname='<%=ViewState["corpname"]%>';
window.open("BranchwiseGraph.aspx?clickvalue="+clickvalue+"&todate=" + todate +"&fromdate=" + fromdate +"&PayerZone="+PayerZone+"&Branch="+Branch+"&PolicyType="+PolicyType+"&Corporate="+Corporate+"&Membertype="+Membertype+"&MemberStatus="+MemberStatus+"&policyid="+policyid+"&corpname="+corpname+"","mywindow","menubar=1,resizable=1,width=700,height=500");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
 </td>
 </tr>
 <tr class="headerContent" style="text-align:center" >
 
 <td >
Policy Type wise Pie Chart
</td>
<td>
Member Type wise User Bar and Line Graph
 </td>
 </tr>
 <tr>
 <td>
 <div id="Policychartpie" runat="server"></div>
 <script type="text/javascript" language="javascript">
var Policynames='<%=ViewState["Policy_name_count"]%>';      
var PolicyList =Policynames.split("|");      
if(Policynames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var Policy=new Array();
var policy_count;
for(i=0;i<PolicyList.length;i++)
{
    policy_count=PolicyList[i].split(",");
    Policy.push({ Policytype: policy_count[0], Count:policy_count[1],policyid:policy_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(Policy);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "Policytype", "Count","policyid" ] };
var mychart = new YAHOO.widget.PieChart( "Policychartpie", opinionData,
{
dataField: "Count",
categoryField: "Policytype",
series: [{}],
expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var clickvalue=event.item.policyid;
var todate= document.getElementById('<%=txtToDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var PayerZone='<%=ViewState["PayerZone"]%>';
var Branch='<%=ViewState["Branch"]%>';
var PolicyType='<%=ViewState["PolicyType"]%>';
var Corporate='<%=ViewState["Corporate"]%>';
var Membertype='<%=ViewState["Membertype"]%>';
var MemberStatus='<%=ViewState["MemberStatus"]%>';
var branchid='<%=ViewState["branchid"]%>';
var corpname='<%=ViewState["corpname"]%>';
window.open("PolicyTypeGraph.aspx?clickvalue="+clickvalue+"&todate=" + todate +"&fromdate=" + fromdate +"&PayerZone="+PayerZone+"&Branch="+Branch+"&PolicyType="+PolicyType+"&Corporate="+Corporate+"&Membertype="+Membertype+"&MemberStatus="+MemberStatus+"&branchid="+branchid+"&corpname="+corpname+"","mywindow","menubar=1,resizable=1,width=700,height=500");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
 </td>
 <td>
 <div id="MemberLineAndBar" runat="server"></div>
 <script type="text/javascript" language="javascript">

var Membernames='<%=ViewState["memb_name_count"]%>';       
var MemberList =Membernames.split("|");
if(Membernames.length>2)
{ 
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
YAHOO.example.numberToCurrency = function( value )
{
	return YAHOO.util.Number.format(value);
}	
var Member=new Array();
var mem_name_count;
for(i=0;i<MemberList.length;i++)
{
 mem_name_count=MemberList[i].split(","); 
 Member.push({Retail:mem_name_count[1],Corporate:mem_name_count[2],Government:mem_name_count[3],ClaimedAmt:mem_name_count[4],monthyear: mem_name_count[0]}); 
}

	YAHOO.util.Event.addListener(window, "load", function()
	{  		
		var incomeData = new YAHOO.util.DataSource(Member);
		incomeData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;  
		incomeData.responseSchema = { fields: [ "Retail","Corporate","Government","monthyear","ClaimedAmt"]};    
		var seriesDef =
		[
		  
			{
				xField: "Retail",
				displayName: "Retail Premium Amt"
			},
			{
				xField: "Corporate",
				displayName: "Corporate Premium Amt"
			},
			{
				xField: "Government",
				displayName: "Government Premium Amt"
			},
			{
				type: "line",
				xField: "ClaimedAmt",
				displayName: "Claimed Amt"
			}
		];   
		var currencyAxis = new YAHOO.widget.NumericAxis();
		currencyAxis.labelFunction = "YAHOO.example.numberToCurrency";   
		var mychart = new YAHOO.widget.BarChart( "MemberLineAndBar", incomeData,
		{
			series: seriesDef,
			yField: "monthyear",
			xAxis: currencyAxis,			
			expressInstall: "../yui/build/charts/assets/expressinstall.swf"
		});	
		function handleClickEvent(eventObj)
{
var monyear=eventObj.item.monthyear;
var str = "";
for(var i in eventObj.item)
{
str += "\n" + i + ": " + eventObj.item[i];
}
str += "\n" + ":" + eventObj.seriesIndex;
var todate= document.getElementById('<%=txtToDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var PayerZone='<%=ViewState["PayerZone"]%>';
var Branch='<%=ViewState["Branch"]%>';
var PolicyType='<%=ViewState["PolicyType"]%>';
var Corporate='<%=ViewState["Corporate"]%>';
var Membertype='<%=ViewState["Membertype"]%>';
var MemberStatus='<%=ViewState["MemberStatus"]%>';
var branchid='<%=ViewState["branchid"]%>';
var policyid='<%=ViewState["policyid"]%>';
var corpname='<%=ViewState["corpname"]%>';
window.open("MemberHistogram.aspx?monyear="+monyear+"&str=" + str + "&todate=" + todate +"&fromdate=" + fromdate +"&PayerZone="+PayerZone+"&Branch="+Branch+"&PolicyType="+PolicyType+"&Corporate="+Corporate+"&Membertype="+Membertype+"&MemberStatus="+MemberStatus+"&policyid="+policyid+"&branchid="+branchid+"&corpname="+corpname+"","mywindow","menubar=1,resizable=1,width=1000,height=700");
}
mychart.on("itemClickEvent", handleClickEvent)	
});
}
</script>
 </td>
 </tr>
  <tr class="headerContent" style="text-align:center" >
 <td >
Corporate wise Member-Premium  and Claims Pie Chart
 </td>
 <td>
Branch wise Active/Inactive Members Pie Chart</td>
 </tr>
 <tr>
 <td>
 <div id="corporatechartpie" runat="server" ></div>
<script type="text/javascript" language="javascript">
var Corpnames='<%=ViewState["corp_count"]%>';      
var corpList =Corpnames.split("|");       
if(Corpnames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var corp=new Array();
var corp_count;
for(i=0;i<corpList.length;i++)
{
corp_count=corpList[i].split(",");
corp.push({ Corporatename: corp_count[0], Count:corp_count[1],corpid:corp_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(corp);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "Corporatename", "Count","corpid" ] };
var mychart = new YAHOO.widget.PieChart( "corporatechartpie", opinionData,
{
	dataField: "Count",
	categoryField: "Corporatename",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var clickvalue=event.item.corpid;
var todate= document.getElementById('<%=txtToDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var PayerZone='<%=ViewState["PayerZone"]%>';
var Branch='<%=ViewState["Branch"]%>';
var PolicyType='<%=ViewState["PolicyType"]%>';
var Corporate='<%=ViewState["Corporate"]%>';
var Membertype='<%=ViewState["Membertype"]%>';
var MemberStatus='<%=ViewState["MemberStatus"]%>';
var branchid='<%=ViewState["branchid"]%>';
var policyid='<%=ViewState["policyid"]%>';
window.open("Corporate.aspx?clickvalue="+clickvalue+"&todate=" + todate +"&fromdate=" + fromdate +"&PayerZone="+PayerZone+"&Branch="+Branch+"&PolicyType="+PolicyType+"&Corporate="+Corporate+"&Membertype="+Membertype+"&MemberStatus="+MemberStatus+"&branchid="+branchid+"&policyid="+policyid+"","mywindow","menubar=1,resizable=1,width=700,height=500");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
 </td> 
 <td>
<div id="Activepie" runat="server"></div>
 <script type="text/javascript" language="javascript">
var Activenames='<%=ViewState["active_name_count"]%>';      
var ActiveList =Activenames.split("|");    
if(Activenames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var Active=new Array();
var active_count;
for(i=0;i<ActiveList.length;i++)
{
    active_count=ActiveList[i].split(",");
    Active.push({ ActiveBranch: active_count[0], Count:active_count[1],branchid:active_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(Active);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "ActiveBranch", "Count","branchid" ] };
var mychart = new YAHOO.widget.PieChart( "Activepie", opinionData,
{
dataField: "Count",
categoryField: "ActiveBranch",
series: [{}],
expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var branchid=event.item.branchid;
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
 </td>
 </tr> 

 </table>
 </td></tr>
 </table>
    </form>
</body>
</html>
