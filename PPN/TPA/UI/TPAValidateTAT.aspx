<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TPAValidateTAT.aspx.cs" Inherits="PPN_TPA_UI_TPAValidateTAT" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>TPAValidate TATGraph</title>
<script type="text/javascript" language="JavaScript" src="../../../yuichart.js"></script>
<link rel="stylesheet" href="../../../stylehcon.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../../../DateValidation1.js"></script>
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
<style type="text/css">
	#chart
	{
		width: 620px;
		height: 340px;
	}
	.chart_title
	{
		display: block;
		font-size: 1.0em;
		font-weight: bold;
		margin-bottom: 0.4em;
	}
	#legend
	{
	    display:"center";
		float: center;
	    list-style: none;
		padding: 1px;
		margin-left: 5px;
		margin-bottom: 5px;
        background-color: #ffffff;
	}
	#legend li
	{
		height: 1em;
		padding-left: 5px;
		margin-bottom: 1px;
		list-style: none;
	}
.categoryName
	{
		display: block;
		padding-left: 1px;
		background-color: #ffffff;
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
</head>
<body ondragstart="return false" draggable="false" id="yahoo-com" class=" yui-skin-sam" style="text-align:center" onload="window.opener.onUpdated();">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<table class="content">
<tr align="left">
<td class="contentbold" >Hospital:</td>
<td><asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="170px" />
</td>
 <td class="contentbold">TPA Zone:</td>
<td ><asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" Width="170px" />
 </td>
 </tr>
 <tr align="left">
 <td class="contentbold">Request type:</td>
 <td ><asp:DropDownList ID="RequestTypeDDL" runat="server" CssClass="content" Width="150px" >
 <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
 <asp:ListItem Value="Claims">Claims</asp:ListItem>
 </asp:DropDownList>
 </td>
 <td class="contentbold">Status:</td>
 <td ><asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="170px" /> 
 </td>
</tr>
<tr align="left">
 <td class="contentField">From</td>
 <td >
 <input id="txtFromDate" runat="server" type="text" maxlength="10"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Choose Date" src="../../../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
 </td>
 <td class="contentField">To</td>
 <td >
 <input id="txtToDate" runat="server" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Choose Date" src="../../../images/calendar.jpg"/></a> 
 </td>
 </tr>
 <tr align="left">
<td >
</td>   
<td colspan="3">
<asp:Button id="BTNTATV" runat="server" CssClass="formbutton" Width="110px" Text="TAT-V"  OnClientClick="return ValidateDate()" OnClick="BTNTATV_Click"></asp:Button>
</td>  
</tr>
<tr height="100px">
<td colspan="4" style="height: 80px">
</td>
</tr>
<tr>
<td colspan="4">  
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional" >
 <ContentTemplate> 
 <asp:Label ID="Label1" runat="server"  CssClass="bluecontentbold" ></asp:Label>
 <asp:Label ID="Label2" runat="server"  CssClass="bluecontentbold" ></asp:Label>
<div id="chart"></div>
<asp:Panel id="Panel1" runat="server">
<table id="legend">
    <tr>
    <td><ul><li class="TAT1" ><span class="categoryName">(TAT 0to2 hour)</span></li></ul></td>
    <td><ul><li class="TAT2" ><span class="categoryName">(TAT 2to4 hour)</span></li></ul></td> 
    <td><ul><li class="TAT4" ><span class="categoryName">(TAT 4to6 hour)</span></li></ul></td>  
    <td><ul><li class="TAT3" ><span class="categoryName">(TAT 6to10 hour)</span></li></ul></td>  
    <td><ul><li class="TAT5" ><span class="categoryName">(TAT>10hour)</span></li></ul></td>    
    </tr>
  </table>
  </asp:Panel>
</ContentTemplate>
</asp:UpdatePanel>
</td> 
</tr>
</table>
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
    return true;
}
}
}
</script>
 <script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>
 <script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>
<script type="text/javascript" language="JavaScript" id="jscal1x">
var cal1x = new CalendarPopup("testdiv1");
 </script>
 <script type="text/javascript"> 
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
    YAHOO.widget.Chart.SWFURL = "../../../yui/build/charts/assets/charts.swf";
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
    YAHOO.widget.Chart.SWFURL = "../../../yui/build/charts/assets/charts.swf";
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
	var mychart = new YAHOO.widget.LineChart( "chart", myDataSource,
	{
		series: seriesDef,
		xField: "MONTH",
		yAxis: currencyAxis,
		dataTipFunction: "getDataTipText",
		expressInstall: "assets/expressinstall.swf"
	});
}
</script>
</form>
</body>
</html>
