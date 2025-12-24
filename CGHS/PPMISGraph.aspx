<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PPMISGraph.aspx.cs" Inherits="CGHS_PPMISGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>remedinet.com Payer-Provider Pre-Policy Platform MIS Reports</title>
 <meta http-equiv="content-type" content="text/html; charset=utf-8"/>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <style type="text/css">
	#chartpie
	{	
		float: center;
		width: 350px;
		height: 220px;
	}
	#chartbar
	{	
		float: center;
		width: 500px;
		height: 200px;
	}
	.chart_title
	{
		display: block;
		font-size: 1.2em;
		font-weight: bold;
		margin-bottom: 0.4em;
	}
	.categoryName
	{
		display: block;
		padding-left: 4px;
		background-color: #ffffff;
	}
	#TATLinegraph
	{
	    float: center;
		width: 320px;
		height: 200px;
	}
	.chart_title
	{
		display: block;
		font-size: 1.0em;
		font-weight: bold;
		margin-bottom: 0.4em;
	}	
    .categoryName
	{
		display: block;
		padding-left: 1px;
		background-color: #ffffff;
	}
	#legendTATP
	{
	    display:"center";
		float: center;
	    list-style: none;
		padding: 1px;
		margin-left: 5px;
		margin-bottom: 5px;
        background-color: #ffffff;
	}
	#legendTATP li
	{
		height: 1em;
		padding-left: 5px;
		margin-bottom: 1px;
		list-style: none;
	}	
	.TAT1
	{
		background-color: #00b8bf;
	}
	.TAT2
	{
		background-color: #8dd5e7;
	}
	.TAT3
	{
		background-color: #ffa928;
	}
	.TAT4
	{
		background-color: #edff9f;
	}
	.TAT5
	{
		background-color: #c0fff6;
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
 document.write(getCalendarStyles());
 </script>
 <script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1"); 
 </script> 
 </head> 
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam" >
 <form id="form1" runat="server">  
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 <tr class="contentBack">
 <td class="contentField" style="width:25%">
 Status</td>
 <td style="width:25%">
 <asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="80%">
 </asp:DropDownList>
 </td>
 <td style="width:25%"></td>
  <td style="width:25%"></td>
 </tr>
 <tr >
 <td class="contentField">
 <asp:Label ID="LblH" runat="server">Provider/Lab</asp:Label>
 </td>
 <td >
 <asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList>
 </td>
 <td class="contentField">
 <asp:Label ID="LblPayer" runat="server">Payer </asp:Label>
 </td>
 <td>
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" Width="100%">
 </asp:DropDownList>
 </td>
 
 </tr>
 <tr style="background-color:#f4f4ff">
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
 <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS Graphs" CssClass="formbutton" OnClientClick="return ValidateDate();" OnClick="BTNGenerateMIS_Click" /> 
     <br />
     <br />
     <br />     
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>  
 <table class="content" width="100%" style="text-align:center">
 <tr class="headerContent"  >
 <td style="width:50%;">
 Case Volume Pie Chart
 </td>
 <td style="width: 50%;">
 Case Volume Bar Graph
 </td>
 </tr>
 <tr>
 <td>
 <div id="chartpie" runat="server" style="text-align:center; width:450px;"></div>
 <script type="text/javascript" language="javascript">
var names='<%=ViewState["piename"]%>';       
var ArrayList =names.split("|");
var value='<%=ViewState["pievalue"]%>';    
var ArrayList1 =value.split("|");
if(value.length>0)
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
	var mychart = new YAHOO.widget.PieChart( "chartpie", opinionData,
	{
		dataField: "Pattient",
		categoryField: "Total",
		series: [{}],
		expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
	});
}
</script>
 </td>
 <td>
 <div id="chartbar" runat="server" style="text-align:center; width:450px"></div>
 <script type="text/javascript" language="javascript">
var names='<%=ViewState["barname"]%>';       
var ArrayList =names.split("|");
var value='<%=ViewState["barvalue"]%>';    
var ArrayList1 =value.split("|");
if(value.length>0)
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
			size:17
		}
	},
	
];

var mychart = new YAHOO.widget.ColumnChart( "chartbar", salesData,
{
	series: seriesDef,
	xField: "MONTH",
	style:
	{
     	border: {color: 0x96acb4, size: 1},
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
var tpacode="";var hospname="";
var hospcode="";var tpaname="";
if(document.getElementById('<%=ddlTPA.ClientID%>'))
{
 tpacode= document.getElementById('<%=ddlTPA.ClientID%>').value;
 tpaname='<%=ViewState["tpaname"]%>';
}
if(document.getElementById('<%=HospitalDDL.ClientID%>'))
{
 hospcode= document.getElementById('<%=HospitalDDL.ClientID%>').value;
 hospname='<%=ViewState["hospname"]%>';
}
var status= document.getElementById('<%=statusDDL.ClientID%>').value;
var fromdate= document.getElementById('<%=txtToDate.ClientID%>').value;
var todate= document.getElementById('<%=txtFromDate.ClientID%>').value;
window.open("PPMISBarHistogram.aspx?monyear=" + monyear + "&todate=" + todate +"&fromdate=" + fromdate +"&status="+status+"&tpacode="+tpacode+"&hospcode=" + hospcode + "&tpaname=" + tpaname + "&hospname=" + hospname + "","mywindow","menubar=1,resizable=1,width=1000,height=700");
}
mychart.on("itemClickEvent", handleClickEvent);	
}

</script>
 </td>
 </tr>
 <tr class="headerContent" style="text-align:center" >
 
 <td >
 Gender wise Request Volume Line & Bar Graph
 </td>
  <td>
  Age Group wise Case Volume Line & Bar Graph
 </td>
 </tr>
 <tr>
 <td>
 <%=CreateGenderwiseChart()%>
 </td>
 <td>
 <%=CreateAgeGroupWiseChart()%>
 </td>
 </tr>
  <tr class="headerContent" style="text-align:center" >
 <td >
  TAT Line Graph
 </td>
 <td>
 Billing Line & Bar Graph
 </td>
 </tr>
 <tr>
 <td>
 <div id="TATLinegraph" runat="server" style="text-align:center; width:450px"></div>
<asp:Panel id="PanelTATP" runat="server" style="text-align:center; width:450px" Visible="false">
<table id="legendTATP">
    <tr>
    <td><ul><li class="TAT1" ><span class="categoryName">(TAT 0to2 hour)</span></li></ul></td>
    <td><ul><li class="TAT2" ><span class="categoryName">(TAT 2to4 hour)</span></li></ul></td> 
    <td><ul><li class="TAT4" ><span class="categoryName">(TAT 4to6 hour)</span></li></ul></td>  
    <td><ul><li class="TAT3" ><span class="categoryName">(TAT 6to10 hour)</span></li></ul></td>  
    <td><ul><li class="TAT5" ><span class="categoryName">(TAT>10hour)</span></li></ul></td>    
    </tr>
  </table>
  </asp:Panel>
 <script type="text/javascript" language="javascript"> 

         var Tat=new Array('TAT 0 to 2 hour','TAT 2 to 4 hour','TAT 4 to 6 hour','TAT 6 to 10 hour','TAT > 10 hour');
          var value1='<%=ViewState["month"]%>';    
          var Month =value1.split("|"); 
          var value2='<%=ViewState["count"]%>';    
          var count =value2.split("|"); 
          var value5='<%=ViewState["monthname"]%>';
          var Montharray=value5.split("|");
          var Monthname=new Array("JAN","FEB","MAR","APR","MAY","JUN","JUL","AUG","SEP","OCT","NOV","DEC");
          var tmp=new Array(); 
          var val="";        
          for(k=0;k<=12;k++)
          {
              if(Montharray[0]==Monthname[k])              
              {
                    val=k; 
              }
          }       
         for(k=0;k<=12;k++)
         {
            tmp[k]=Monthname[val];
            val++;            
            if(val==12)
            {
                val=0;
            }       
         }
          Monthname=tmp;
          var tat='<%=ViewState["tat"]%>'; 
          var ArrayList1 =tat.split("|");
          var TempArr=new Array();
          var cnt=0;
          for(i=0;i<=Montharray.length;i++)
          {
                for(j=i+1;j<=Montharray.length;j++)
                {   
                    if(Montharray[i]!=Montharray[j])
                    {    
                            TempArr[cnt]=Month[i];
                            cnt++;                                                       
                            break;
                    }
                    else
                    {
                          i=j;   
                    }
                }  
          }    
             var tmp2=new Array();   
             var substr=new String();
             var h=0;
             substr=TempArr[0];
             substr= substr.substring(substr.length-5,substr.length-1);
             for(z=0;z<Monthname.length-1;z++)
            {              
              if(TempArr[h])
              {    
                   if(TempArr[h].match(Monthname[z]))
                   {
                     tmp2[z]=TempArr[h];
                     h++; 
                   }                  
                   else
                   {
                   tmp2[z]=Monthname[z]+"\n("+substr+")";
                   }
              }
              else
              {
                   tmp2[z]=Monthname[z]+"\n("+substr+")";
              }
              if(Monthname[z]=="DEC")
             {
               substr=parseInt(substr)+1;               
             }
           }
              TempArr=tmp2; 
              ReqCount = new Array();   
              for(p=0;p<=Tat.length;p++)        
               {
                  ReqCount[p] = new Array ();   
               }
               for(p=1;p<=Tat.length;p++)
               {         
                monthcount=0;
                for(r=0;r<=TempArr.length;r++)                     
                 {
                   for(q=0;q<=tat.length;q++)
                   { 
                      if((ArrayList1[q]==Tat[p-1])&& (Month[q]==TempArr[r]))
                       {
                           ReqCount[p-1][monthcount]=count[q]; 
                            monthcount++;
                            break;                                          
                       }
                        else
                          {                            
                             if(q==tat.length)                         
                             {     
                                ReqCount[p-1][monthcount]=0; 
                                monthcount++;
                                break;         
                             }                       
                          }
                    }             
                 }
              }
if(value1.length > 0)
{         
    YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
     var abc=new Array();
     for(i=0;i<TempArr.length;i++)
     {  
      var obj = {MONTH:TempArr[i]};
      for(j=0;j<=Tat.length;j++)
      {
        obj["SUM" + (j+1)]=ReqCount[j][i];
      }
        abc.push(obj);
   }
    YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
    var myDataSource = new YAHOO.util.DataSource(abc);
	myDataSource.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
	var respschema=new Array("MONTH");
	for(j=1;j<=Tat.length;j++)
    {
        var str="SUM"+j;
        respschema.push(str);
    }	
	myDataSource.responseSchema =
	{		
		fields: respschema	
	};
     var seriesDef=new Array();
     for(j=1;j<=Tat.length;j++)
     {
       var str="SUM"+j;
       seriesDef.push({displayName: Tat[j-1], yField:''+str+''});
     }
	var currencyAxis = new YAHOO.widget.NumericAxis();
	currencyAxis.labelFunction = "formatCurrencyAxisLabel";
	function formatCurrencyAxisLabel( value )
	{
		return YAHOO.util.Number.format( value,
		{
			thousandsSeparator: ",",
			decimalPlaces: 0
		});
	}
	function getDataTipText( item, index, series )
	{
		var toolTipText = series.displayName + " \n" + item.MONTH;
	    toolTipText += "\n" + formatCurrencyAxisLabel( item[series.yField] );
		return toolTipText;
	}
	var mychart = new YAHOO.widget.LineChart( "TATLinegraph", myDataSource,
	{
		series: seriesDef,
		xField: "MONTH",
		yAxis: currencyAxis,
		dataTipFunction: "getDataTipText",
		expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
	});
}
</script>
 </td> 
 <td>
  <%=CreateTotBillAmountChart()%>
 </td>
 </tr> 
 </table>
 </td></tr>
 </table> 
 </form>
</body>
</html>
