<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LabMISBarGraph.aspx.cs" Inherits="hComm_LabMISBarGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>LabMIS Bar Graph </title>
<meta http-equiv="content-type" content="text/html; charset=utf-8"/>
<script type="text/javascript" src="../yuichart1.js"></script>
<style type="text/css">
	#chart
	{
		width: 580px;
		height: 400px;
	}
	.chart_title
	{
		display: block;
		font-size: 1.2em;
		font-weight: bold;
		margin-bottom: 0.4em;
	}
</style>
</head>
<body ondragstart="return false" draggable="false" id="yahoo-com" class=" yui-skin-sam" style="text-align:center" onload="window.opener.onUpdated();">
<div id="custom-doc" class="yui-t2" style="height: 5px">
</div>
<b style="color:#7e9fff"><asp:Label ID="Label1" runat="server"></asp:Label> </b>
<div id="chart"></div>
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
            abc.push({ MONTH: ArrayList[i], COUNT:ArrayList1[i]});
        }
	var salesData = new YAHOO.util.DataSource(abc);
	salesData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
	salesData.responseSchema = { fields: ["MONTH", "COUNT"] };
	var seriesDef =
	[
		{
			yField: "COUNT",
			displayName: "",
			style:
			{
				image: "../yui/examples/charts/assets/tube.png",
				mode: "no-repeat",
			    color: 0x2e434d,
				size: 5
			}
		},
		
	];

	var mychart = new YAHOO.widget.ColumnChart( "chart", salesData,
	{
		series: seriesDef,
		xField: "MONTH",
		style:
		{
	     	border: {color: 0x96acb4, size: 3},
			font: {name: "Arial ", size: 11, color: 0x586b81},
			dataTip:
			{
				border: {color: 0x2e434d, size:1},
				font: {name: "Black", size: 12, color: 0x586b71}
			}
		},
		expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
	});
	}
</script>	
<script type="text/javascript" src="../yui/assets/dpSyntaxHighlighter.js"></script>
<script type="text/javascript" language="javascript"> 
dp.SyntaxHighlighter.HighlightAll('code'); 
</script>
<script type="text/javascript" src='../yui/assets/YUIexamples.js'></script>
</body>
</html>

