<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsMISBarGraph.aspx.cs" Inherits="hConnect_ClaimsMISBarGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Claim MIS Bar-Graph </title>
<link rel="stylesheet" href="../stylehcon.css" type="text/css" />
<script type="text/javascript" language="JavaScript" src="../yuichart.js"></script>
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
<asp:Label ID="Label1" runat="server"  CssClass="bluecontentbold"></asp:Label>
 <input type="hidden" id="claimtypetxt" runat="server" />
  <input type="hidden" id="hospcodetxt" runat="server" />
  <input type="hidden" id="fromdatetxt" runat="server" />
  <input type="hidden" id="todatetxt" runat="server" />
  <input type="hidden" id="statustxt" runat="server" />
  <input type="hidden" id="zonetxt" runat="server" />
  <input type="hidden" id="entitycodetxt" runat="server" />
  <input type="hidden" id="hospnametxt" runat="server" />
  
  <input type="hidden" id="villagetxt" runat="server" />
  <input type="hidden" id="familytypetxt" runat="server" />
  <input type="hidden" id="specialclaimtypetxt" runat="server" />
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
	function handleClickEvent(event)
 {
 var monyear=event.item.MONTH;
 var todate= document.getElementById('<%=fromdatetxt.ClientID%>').value;
 var fromdate= document.getElementById('<%=todatetxt.ClientID%>').value;
 var claimtype=document.getElementById('<%=claimtypetxt.ClientID%>').value;
 var hospcode=document.getElementById('<%=hospcodetxt.ClientID%>').value;
 var status=document.getElementById('<%=statustxt.ClientID%>').value;
 var zone=document.getElementById('<%=zonetxt.ClientID%>').value;
 var entitycode=document.getElementById('<%=entitycodetxt.ClientID%>').value;
 var hospname=document.getElementById('<%=hospnametxt.ClientID%>').value;
 var village=document.getElementById('<%=villagetxt.ClientID%>').value;
 var familytype=document.getElementById('<%=familytypetxt.ClientID%>').value;
 var specialclaimtype=document.getElementById('<%=specialclaimtypetxt.ClientID%>').value;                                                                                                                         
     window.open("ClaimsMISBarHistogram.aspx?monyear=" + monyear + "&todate=" + todate +"&fromdate=" + fromdate +"&claimtype="+claimtype+"&hospcode="+hospcode+"&status="+status+"&zone="+zone+"&entitycode="+entitycode+"&hospname="+hospname+"&village="+village+"&familytype="+familytype+"&specialclaimtype="+specialclaimtype+"","mywindow","menubar=1,resizable=1,width=1000,height=600");
 }
   mychart.on("itemClickEvent", handleClickEvent);
}
</script>	
</body>
</html>
