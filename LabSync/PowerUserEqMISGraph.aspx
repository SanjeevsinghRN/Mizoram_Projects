<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PowerUserEqMISGraph.aspx.cs" Inherits="LabSync_PowerUserEqMISGraph" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
 <style type="text/css"> 
 #DivActiveinactive
 { 
  float: center;
  width: 350px;
  height: 220px;
 }
 #entitytypewisepie
 { 
  float: center;
  width: 350px;
  height: 220px;
 }
 #locationwisepie
 { 
  float: center;
  width: 350px;
  height: 220px;
 }
 #entitytypeuserwisepie
 { 
  float: center;
  width: 350px;
  height: 220px;
 }  
</style>
 
 <script type="text/javascript" language="JavaScript" src="../yuichart1.js"></script>
 <script type="text/javascript" language ="Javascript" src="../FusionCharts/FusionCharts.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

 <script type="text/javascript" language="javascript">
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
 </script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>

 <script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1"); 
 </script>
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam" >
 <form id="form1" runat="server">  
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 
  <tr style="background-color:#f4f4ff">
 <td class="contentbold" style="width:25%" > Duration: From
 </td>
 <td style="width:25%">
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY:hidden; POSITION:absolute;background-color:#f8f8ff;z-index:100" ondeactivate='date1()'></div>  
 </td>
 <td class="contentbold" style="width:25%">To
 </td>
 <td style="width:25%">
 <input id="txtToDate" runat="server" style="width: 121px" type="text" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy');return false;"><img alt="" src="../images/calendar.jpg"/></a>  
 </td>
 </tr>
 <tr><td colspan="4">
 <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS Graphs" CssClass="formbutton"  /> 
     <br />
      
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>  
 <table class="content" width="100%" style="text-align:center">
 <tr class="headerContent"  >
 <td style="width:50%;">
 Equipment Type wise Pie Chart
 </td>
 <td style="width: 50%;">
 Equipment Type wise User Pie Chart
 </td>
 </tr>
 <tr>
 <td>
 <div id="entitytypewisepie" runat="server" style="text-align:center; width:450px"></div>
 <script type="text/javascript">      
   var names='<%=ViewState["entitytype_name_count"]%>';   

   var ArrayList =names.split("|");       
if(names.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var abc=new Array();
var spname_count;
for(i=0;i<ArrayList.length;i++)
{
    spname_count=ArrayList[i].split(",");
    abc.push({ entitytype: spname_count[0], Count:spname_count[1]});    
}
var opinionData = new YAHOO.util.DataSource(abc);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count" ] };
var mychart = new YAHOO.widget.PieChart( "entitytypewisepie", opinionData,
{
	dataField: "Count",
	categoryField: "entitytype",
	series: [{}],
	expressInstall: "/yui/examples/charts/assets/expressinstall.swf"
});

}

</script>
 </td>
 <td>
 <div id="entitytypeuserwisepie" runat="server" style="text-align:center; width:450px;"></div>
 <script type="text/javascript">      
   var names='<%=ViewState["entitytypeuser_name_count"]%>';   

   var ArrayList =names.split("|");       
if(names.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var abc=new Array();
var spname_count;
for(i=0;i<ArrayList.length;i++)
{
    spname_count=ArrayList[i].split(",");
    abc.push({ entitytype: spname_count[0], Count:spname_count[1]});    
}
var opinionData = new YAHOO.util.DataSource(abc);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count" ] };
var mychart = new YAHOO.widget.PieChart( "entitytypeuserwisepie", opinionData,
{
	dataField: "Count",
	categoryField: "entitytype",
	series: [{}],
	expressInstall: "/yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var entitytype=event.item.entitytype;

var todate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtToDate.ClientID%>').value;
window.open("EntityMISHistogram.aspx?entitytype=" + entitytype + "&todate=" + todate +"&fromdate=" + fromdate +"","mywindow","menubar=1,resizable=1,width=900,height=600");
}
mychart.on("itemClickEvent", handleClickEvent);

}

</script>
 </td> 
 </tr>
 <tr class="headerContent" style="text-align:center" >
 
 <td >
 Location wise Entity Pie Chart
 </td>
  <td>
  Entity wise User Bar and Line Graph
 </td>
 </tr>
 <tr>
 <td>
 <div id="locationwisepie" runat="server" style="text-align:center; width:450px;"></div>
 <script type="text/javascript">      
   var names='<%=ViewState["locationwise_name_count"]%>';   

   var ArrayList =names.split("|");       
if(names.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var abc=new Array();
var spname_count;
for(i=0;i<ArrayList.length;i++)
{
    spname_count=ArrayList[i].split(",");
    abc.push({ entitytype: spname_count[0], Count:spname_count[1]});    
}
var opinionData = new YAHOO.util.DataSource(abc);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count" ] };
var mychart = new YAHOO.widget.PieChart( "locationwisepie", opinionData,
{
	dataField: "Count",
	categoryField: "entitytype",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var location=event.item.entitytype;

var todate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtToDate.ClientID%>').value;
window.open("EntityMISHistogram.aspx?location=" +location+ "&todate=" + todate +"&fromdate=" + fromdate +"","mywindow","menubar=1,resizable=1,width=900,height=700");
}
mychart.on("itemClickEvent", handleClickEvent);

}

</script>
 </td>
 <td>
  
 </td>
 </tr>
  <tr class="headerContent" style="text-align:center" >
 <td >
  Role wise User Bar and Line Graph
 </td>
 <td>
 Entity wise Active/Inactive Users
 </td>
 </tr>
 <tr>
 <td>
<div id="TATLinegraph" runat="server" style="text-align:center; width:450px"></div>

 </td> 
 <td>
  <div id="DivActiveinactive" runat="server" style="text-align:center;"></div>
<script type="text/javascript">  
    
var names='<%=ViewState["entitywise_active_inactive"]%>';   
   var ArrayList =names.split("|");   
     
if(names.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var abc1=new Array();
var spname_count;
for(i=0;i<ArrayList.length;i++)
{
    spname_count=ArrayList[i].split(",");
    abc1.push({ entitytype: spname_count[0], Count:spname_count[1],entitycode:spname_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(abc1);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count","entitycode" ] };
var mychart = new YAHOO.widget.PieChart( "DivActiveinactive", opinionData,
{
	dataField: "Count",
	categoryField: "entitytype",
	series: [{}],
	expressInstall: "/yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var entitycode=event.item.entitycode;

var todate= document.getElementById('<%=txtFromDate.ClientID%>').value;
var fromdate= document.getElementById('<%=txtToDate.ClientID%>').value;
window.open("EntityWiseActiveinactive.aspx?entitycode=" +entitycode+ "&todate=" + todate +"&fromdate=" + fromdate +"","mywindow","menubar=1,resizable=1,width=900,height=700");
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
