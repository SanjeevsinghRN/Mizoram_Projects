<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PPNHistoryMIS.aspx.cs" Inherits="CGHS_PPNHistoryMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hComm: Hospital Management Platform MIS Reports </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 </script>
<script language="javascript" type="text/javascript">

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
if(!maxdate(10))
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
function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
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
 alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
 else
 {
 return true;
 }
}
}

 function expmisValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
 HIDEBTN('btnexp');
 }
 

function HIDEBTN(btntype)
{ 
var timeout=10000;
if(btntype=='btnexp')
{
 document.getElementById("<%=Expandmis.ClientID%>").style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=Expandmis.ClientID%>').style.visibility='visible'",10000) 
} 
else if(btntype=='btnexcel')
{
 document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000) 
} 
 
}
</script>
 </head>
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();" id="yahoo-com" class=" yui-skin-sam" >
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="600"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" onmouseover="parent.resizeCaller();">
 <tr class="contentBack">
 <td class="contentField" style="width:24%">
 Request type</td>
 <td style="width:26%">
 <asp:DropDownList ID="RequestTypeDDL" runat="server" AutoPostBack="true" CssClass="content" Width="50%" OnSelectedIndexChanged="RequestTypeDDL_SelectedIndexChanged"> 
 <asp:ListItem Value="PreAuth">PreAuth</asp:ListItem>
 <asp:ListItem Value="Claims">Claims</asp:ListItem>
 </asp:DropDownList>
 </td >
 <td class="contentField" style="width:23%">
 Status</td>
 <td style="width:27%">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:DropDownList ID="statusDDL" runat="server" CssClass="content" Width="80%"></asp:DropDownList>
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="RequestTypeDDL" /> 
</Triggers>
</asp:UpdatePanel>
 </td>
 </tr>
 <tr >
 <td class="contentField">
 <asp:Label ID="LblH" runat="server">Hospital</asp:Label>
 </td>
 <td >
 <asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
 </td>
 <td class="contentField">
 <asp:Label ID="LblPayer" runat="server">Payer </asp:Label>
 </td>
 <td>
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
 </td>
 </tr>
 <tr class="contentBack" runat="server" visible="false">
 <td class="contentField">
 <asp:Label ID="lblZone" runat="server">Zone</asp:Label>
 </td>
 <td >
 <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content" Width="60%"></asp:DropDownList>
 </td>
 <td class="contentField">
 <asp:Label ID="lblTAT" runat="server">TAT </asp:Label>
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <asp:DropDownList ID="ddlTAT" runat="server" CssClass="content" Width="50%"></asp:DropDownList>
 </contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="RequestTypeDDL" /> 
</Triggers>
</asp:UpdatePanel>
 </td>
 </tr>
 <tr id="TR_DistBoard" visible="false" class="contentBack" runat="server">
 <td class="contentField">
 <asp:Label ID="LblDistrict" runat="server">District</asp:Label>
 </td>
 <td >
 <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="content" Width="60%"></asp:DropDownList>
 </td>

<td class="contentField">
 <asp:Label ID="LblQuery" runat="server">Query Response Pending</asp:Label>
 </td>
 <td >
 <asp:DropDownList ID="DdlQueryPend" runat="server" CssClass="content" Width="60%"></asp:DropDownList>
 </td>
 </tr>
 
 <tr>
  <td class="contentField">Filter By</td>
 <td>
 <asp:DropDownList ID="DdlDateFilter" runat="server" Width="60%" CssClass="content">
 <asp:ListItem Value="ST" Selected="true">Submission Time</asp:ListItem>
 <asp:ListItem Value="AT">Authorized Time</asp:ListItem>
 <asp:ListItem Value="BT">Both</asp:ListItem>
 </asp:DropDownList>
 </td>
 <td class="contentField">Package Category</td>
 <td>
 <asp:DropDownList ID="DdlCategory" runat="server" CssClass="content" Width="60%"></asp:DropDownList>
 </td>

 </tr>
 <tr class="contentBack" >
 <td class="contentbold" > Duration: From [DD/MM/YYYY]
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
 </td>
 <td class="contentbold" >To [DD/MM/YYYY]
 </td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar5.jpg"/></a> 
 </td>
 </tr>
 <tr  ><td colspan="4" style="width:100%;">
 <asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="130px" OnClientClick="return ValidateDate()" OnClick="BTNGenerateMIS_Click" /> 
 <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="130px" OnClientClick="HIDEBTN('btnexcel');" OnClick="ExcelImageBtn_Click"/> 
 <asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="130px" OnClientClick="return expmisValidate();" Text="Expanded MIS" Visible="false" OnClick="Expandmis_Click"></asp:Button> 
 </td></tr>
 
 <tr ><td colspan="4" style="width:100%; height:200px; vertical-align:top;">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:GridView id="GVHistoryMIS" runat="server" CssClass="content" Width="100%" RowHeaderColumn="HOSPITAL" AllowSorting="True" PageSize="20" OnPageIndexChanging="GVHistoryMIS_PageIndexChanging1" AllowPaging="True" AutoGenerateColumns="False">
 <Columns>
 <asp:BoundField DataField="refno" HeaderText="Ref No." SortExpression="refno" /> 
 <asp:BoundField DataField="historyid" HeaderText="History Id" />
 <asp:BoundField DataField="pr_name" HeaderText="Patient Name" SortExpression="pr_name" />
 <asp:BoundField DataField="pr_sex" HeaderText="Gender" />
 <asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
 <asp:BoundField DataField="tpazone" HeaderText="Payer Zone" SortExpression="tpazone" Visible="false"/>
 <asp:BoundField DataField="datetime" HeaderText="Submission Time" SortExpression="DATETIME1" />
 <asp:BoundField DataField="AUTHORIZEDTIME1" HeaderText="Authorized Time" SortExpression="AUTHORIZEDTIME" />
 <asp:BoundField DataField="TIMEDIFF" HeaderText="TAT" SortExpression="timediff1" Visible="false" >
 <ItemStyle ForeColor="Blue" />
 </asp:BoundField> 
 <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
 <asp:BoundField HeaderText="Bill Amt" DataField="billamt" SortExpression="billamt" />
 <asp:BoundField HeaderText="Preauth Amt." DataField="Preauthamt" SortExpression="Preauthamt" Visible="false"/>
 <asp:BoundField HeaderText="App. Amt" DataField="appamount" SortExpression="appamount" />
 <asp:BoundField HeaderText="Policy/ Card Type" DataField="poltype" SortExpression="poltype" />
 <asp:BoundField HeaderText="Speciality" DataField="docspeciality" SortExpression="docspeciality" Visible="false"/>
 
 <asp:BoundField HeaderText="District" DataField="district" SortExpression="district" />
 
 <asp:BoundField HeaderText="Category" DataField="PKG_CATEGORY1" SortExpression="PKG_CATEGORY1"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> &nbsp; &nbsp; &nbsp;&nbsp;
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BTNGenerateMIS" />
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 
 </td></tr>
 </table>
 </form>
</body>
</html>
