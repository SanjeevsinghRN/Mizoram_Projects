<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PowerUserMISGraph.aspx.cs" Inherits="LabSync_PowerUserMISGraph" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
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
</head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam" >
<form id="form1" runat="server">  
<table class="content" width="100%" onmouseover="parent.resizeCaller();">   
<tr><td colspan="4">     
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>  
<table class="content" width="100%" style="text-align:center">
<tr class="headerContent"  >
<td style="width:50%;"> Entity Type wise Pie Chart </td>
 <td style="width: 50%;"> Entity Type wise User Pie Chart </td>
 </tr>
 <tr>
<td>
<div id="entitytypewisepie" runat="server" style="text-align:center; width:450px"></div>
<script type="text/javascript" language="javascript">      
var entitytypenames='<%=ViewState["entitytype_name_count"]%>';   
var entitytypeArrayList =entitytypenames.split("|");       
if(entitytypenames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var entitytype=new Array();
var entitytype_count;
for(i=0;i<entitytypeArrayList.length;i++)
{
    entitytype_count=entitytypeArrayList[i].split(",");
    entitytype.push({ entitytype: entitytype_count[0], Count:entitytype_count[1],entitytype1:entitytype_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(entitytype);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count","entitytype1" ] };
var mychart = new YAHOO.widget.PieChart( "entitytypewisepie", opinionData,
{
	dataField: "Count",
	categoryField: "entitytype",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var entitytype=event.item.entitytype1;
window.open("PowerUserMISHistoGram.aspx?entitytype=" + entitytype + "","mywindow","menubar=1,resizable=1,width=900,height=600");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
 </td>
<td>
<div id="entitytypeuserwisepie" runat="server" style="text-align:center; width:450px;"></div>
<script type="text/javascript" language="javascript">      
var entityusers='<%=ViewState["entitytypeuser_name_count"]%>';   
var entityusersArrayList =entityusers.split("|");       
if(entityusers.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var activeuser=new Array();
var activename_count;
for(i=0;i<entityusersArrayList.length;i++)
{
    activename_count=entityusersArrayList[i].split(",");
    activeuser.push({ entitytype: activename_count[0], Count:activename_count[1],entitytype1:activename_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(activeuser);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count","entitytype1"] };
var mychart = new YAHOO.widget.PieChart( "entitytypeuserwisepie", opinionData,
{
	dataField: "Count",
	categoryField: "entitytype",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var entitytype=event.item.entitytype1;
window.open("PowerUserMISHistoGram.aspx?entitytype=" + entitytype + "","mywindow","menubar=1,resizable=1,width=900,height=600");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
</td> 
</tr>
<tr class="headerContent" style="text-align:center" >
<td > Location wise Entity Pie Chart</td>
<td>Entity wise User Bar and Line Graph </td>
</tr>
<tr>
<td>
<div id="locationwisepie" runat="server" style="text-align:center; width:450px;"></div>
 <script type="text/javascript" language="javascript">      
var locationnames='<%=ViewState["locationwise_name_count"]%>';   
var locationArrayList =locationnames.split("|");       
if(locationnames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var location1=new Array();
var locationnames_count;
for(i=0;i<locationArrayList.length;i++)
{
locationnames_count=locationArrayList[i].split(",");
location1.push({ entitytype: locationnames_count[0], Count:locationnames_count[1]});    
}
var opinionData = new YAHOO.util.DataSource(location1);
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
var location1=event.item.entitytype;
window.open("PowerUserMISHistoGram.aspx?location=" +location1+ "","mywindow","menubar=1,resizable=1,width=900,height=600");
}
mychart.on("itemClickEvent", handleClickEvent);
}
</script>
</td>
<td><%=EntitywiseCreateChart()%> </td>
</tr>
<tr class="headerContent" style="text-align:center" >
<td >Role wise User Bar and Line Graph</td>
<td> Entity wise Active/Inactive Users </td>
</tr>
<tr>
<td><%=CreateRolewiseChart()%> </td> 
<td>
<div id="DivActiveinactive" runat="server" style="text-align:center;width:450px"></div>
<script type="text/javascript" language="javascript">  
var activenames='<%=ViewState["entitywise_active_inactive"]%>';   
var activeArrayList =activenames.split("|");   
if(activenames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var active=new Array();
var activename_count;
for(i=0;i<activeArrayList.length;i++)
{
activename_count=activeArrayList[i].split(",");
active.push({ entitytype: activename_count[0], Count:activename_count[1],entitycode:activename_count[2]});    
}
var opinionData = new YAHOO.util.DataSource(active);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "entitytype", "Count","entitycode" ] };
var mychart = new YAHOO.widget.PieChart( "DivActiveinactive", opinionData,
{
dataField: "Count",
categoryField: "entitytype",
series: [{}],
expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});
function handleClickEvent(event)
{
var entitycode=event.item.entitycode;
window.open("PowerMisActiveinactive.aspx?entitycode=" +entitycode+ "","mywindow","menubar=1,resizable=1,width=900,height=600");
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
