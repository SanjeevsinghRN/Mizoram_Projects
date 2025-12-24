<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PolicyTypeGraph.aspx.cs" Inherits="Payer_PolicyTypeGraph" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Policy Type wise Graph</title>
     <script type="text/javascript" language="JavaScript" src="../yuichart.js"></script>
<style type="text/css">
	#branchchartpie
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
 <div id="branchchartpie" runat="server" style="text-align:center; width:600px" >
 </div>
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

}
</script>
</center>
</body>
</html>
