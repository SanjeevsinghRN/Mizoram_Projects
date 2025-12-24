<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ZonewiseGraph.aspx.cs" Inherits="Payer_ZonewiseGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Member type wise Premium and Claims Pie Chart Page</title>
     <script type="text/javascript" language="JavaScript" src="../yuichart.js"></script>
     <style type="text/css">
	#Membertypechartpie
	{	
		float: center;
		width: 400px;
		height: 300px;
	}
	</style>
</head>
<body ondragstart="return false" draggable="false">
   <center>
<b style="color:#7e9fff "> <asp:Label ID="Lblmsg" runat="server"></asp:Label> </b>
 <div id="Membertypechartpie" runat="server" style="text-align:center; width:600px" >
 </div>
 <script type="text/javascript" language="javascript">
var Membernames='<%=ViewState["Membertype_name_count"]%>';      
var MembertypeList =Membernames.split("|");       
if(Membernames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var Member=new Array();
var Membertype_count;
for(i=0;i<MembertypeList.length;i++)
{
Membertype_count=MembertypeList[i].split(",");
Member.push({ Membertype: Membertype_count[0], Count:Membertype_count[1]});    
}
var opinionData = new YAHOO.util.DataSource(Member);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "Membertype", "Count" ] };
var mychart = new YAHOO.widget.PieChart( "Membertypechartpie", opinionData,
{
	dataField: "Count",
	categoryField: "Membertype",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});

}
</script>
</center>
</body>
</html>
