phr<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsMISPieChart.aspx.cs" Inherits="hConnect_ClaimsMISPieChart" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Claims MIS Pie-Chart</title>
<link rel="stylesheet" type="text/css" href="../yui/assets/yui.css" />
<script type="text/javascript" language="JavaScript" src="../yuichart.js"></script>
<link rel="stylesheet" href="../stylehcon.css" type="text/css" />
<style type="text/css">
	#chart
	{
		float: left;
		width: 400px;
		height: 300px;
	}
	.chart_title
	{
		display: block;
		font-size: 1.2em;
		font-weight: bold;
		margin-bottom: 0.4em;
	}

	#legend
	{
		float: left;
		list-style: none;
		padding: 5px;
		margin-left: 10px;
		margin-top: 90px;
		background-color: #ffffff;
	}
	#legend li
	{
		height: 1.2em;
		padding-left: 15px;
		margin-bottom: 4px;
		list-style: none;
	}
	.categoryName
	{
		display: block;
		padding-left: 4px;
		background-color: #ffffff;
	}
</style>
</head>
<body ondragstart="return false" draggable="false" id="yahoo-com" style="text-align:center" class=" yui-skin-sam" onload="window.opener.onUpdated();">
<div class="yui-u first example" style="text-align:center; width:600px ">
<asp:Label ID="Label1" runat="server"  CssClass="bluecontentbold" ></asp:Label>	  
    <br />
	<div id="chart" style="text-align:center; width:600px">
    <br />
    <br />
</div>
<script type="text/javascript">

   var names='<%=ViewState["my"]%>';       
   var ArrayList =names.split("|");
   var value='<%=ViewState["value"]%>';    
   var ArrayList1 =value.split("|");
           
if(names.length>0)
  {         
	YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
    var abc=new Array();
    for(i=0;i<ArrayList.length;i++)
    {
        abc.push({ Total: ArrayList[i], Pattient:ArrayList1[i]});
        
    }
	    var opinionData = new YAHOO.util.DataSource(abc);
	    opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
	    opinionData.responseSchema = { fields: [ "Total", "Pattient" ] };
	    var mychart = new YAHOO.widget.PieChart( "chart", opinionData,
	    {
		    dataField: "Pattient",
		    categoryField: "Total",
		    series: [{}],
		    expressInstall: "assets/expressinstall.swf"
	    });
  }
</script>	
</div>
</body>
</html>
