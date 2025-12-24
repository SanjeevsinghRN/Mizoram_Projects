<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BranchwiseGraph.aspx.cs" Inherits="Payer_BranchwiseGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Branch wise Agent-Premium and Claims Pie Chart Page</title>
     <script type="text/javascript" language="JavaScript" src="../yuichart.js"></script>
     <style type="text/css">
	#Agentschartpie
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
 <div id="Agentschartpie" runat="server" style="text-align:center; width:600px" >
 </div>
 <script type="text/javascript" language="javascript">
var agentnames='<%=ViewState["agent_name_count"]%>';      
var agentList =agentnames.split("|");       
if(agentnames.length>2)
{            
YAHOO.widget.Chart.SWFURL = "../yui/build/charts/assets/charts.swf";
var agent=new Array();
var agentname_count;
for(i=0;i<agentList.length;i++)
{
agentname_count=agentList[i].split(",");
agent.push({ Agents: agentname_count[0], Count:agentname_count[1]});    
}
var opinionData = new YAHOO.util.DataSource(agent);
opinionData.responseType = YAHOO.util.DataSource.TYPE_JSARRAY;
opinionData.responseSchema = { fields: [ "Agents", "Count" ] };
var mychart = new YAHOO.widget.PieChart( "Agentschartpie", opinionData,
{
	dataField: "Count",
	categoryField: "Agents",
	series: [{}],
	expressInstall: "../yui/examples/charts/assets/expressinstall.swf"
});

}
</script>
</center>
</body>
</html>
