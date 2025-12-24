<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsMIS.aspx.cs" Inherits="hConnect_ClaimsMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>MSHCS : Claims MIS Reports </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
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
 <script type="text/javascript" language="javascript">
 
 function EnableDisableControls()
 { 
 var apptype=document.getElementById("<%=DDLAppType.ClientID%>").value;
 
 if(document.getElementById("<%=MisGridView.ClientID%>"))
 { 
 document.getElementById("<%=MisGridView.ClientID%>").style.visibility='hidden';
 }
 
 if(document.getElementById("<%=Lblmsg.ClientID%>"))
 { 
 document.getElementById("<%=Lblmsg.ClientID%>").style.visibility='hidden';
 }
 }  
 function ValidateAppTypeSelORNot(btntype)
 { 
  if(btntype=="btnexcel")
  {   
   if((document.getElementById('<%=MisGridView.ClientID%>'))||(document.getElementById('<%=MisGridView.ClientID%>')))
   {
   document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden';
   setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000)
   return true;
   }
   else
   {
   alert("First Generate Report to Download !!");
   return false;
   }
  }
 

  if (document.getElementById("<%=DDLAppType.ClientID%>").value=="Select Claim Type")
  {
  alert("Please Select Claim Type !!");
  document.getElementById('<%=DDLAppType.ClientID%>').focus();
  return false;
  }

return ValidateDate();
 }
 
 
 
 function onUpdating(){

 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = ''; 
 
 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';  
 } 
 function Decrement()
 { 
 CounterStart--; 
	if(CounterStart <= 0) 
	{	onUpdated(); }
	else 
	{ 	setTimeout('Decrement()',100);}
 }
 
 
 function expmisValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
 HIDEBTN('btnexp');
 }
 
 function excelValidate()
 { 
 if(!ValidateAppTypeSelORNot('btnexcel'))
 {
 return false;
 }
  HIDEBTN('btnexcel');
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

function Claimtypechange()
{
  if (document.getElementById("<%=DDLAppType.ClientID%>").value == "OP")
  {
   document.getElementById("<%=TD_OPVisit.ClientID%>").style.visibility='visible'; 
   document.getElementById("<%=TD_OPVisitDrop.ClientID%>").style.visibility='visible';
  }
  else
  {
  document.getElementById("<%=TD_OPVisit.ClientID%>").style.visibility='hidden';
  document.getElementById("<%=TD_OPVisitDrop.ClientID%>").style.visibility='hidden'; 
  }
}
 </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 
 <table style="width:100%" class="content">
 <tr>
 <td style="height:650px;" valign="top"> 
 
 <div style="width:100%;">
 <div style="width:100%" class="headerContent">Claims (Re-Imbursement) MIS  </div>
 <table style="width:100%">
 <tr>
 <td style="width:25%" class="contentbold">Claim Type</td>
 <td style="width:25%"><asp:DropDownList ID="DDLAppType" runat="server"  CssClass="content" onchange="Claimtypechange();" >
 <asp:ListItem>Select Claim Type</asp:ListItem>
 <asp:ListItem>IP</asp:ListItem>
 <asp:ListItem>OP</asp:ListItem>
 <asp:ListItem>SP</asp:ListItem>
 </asp:DropDownList></td>
   <td style="width:25%" class="contentbold"><asp:Label runat="server" ID="lblInsurance" >Insurance</asp:Label></td>
 <td style="width:25%"><asp:DropDownList ID="DdlInsurance" runat="server" CssClass="content">
 </asp:DropDownList></td>
 </tr>
 <tr>
   <td style="width:25%" class="contentbold">Hospital/Lab/Clinic</td>
 <td style="width:25%"><asp:DropDownList ID="DdlProvider" runat="server" CssClass="content">
 </asp:DropDownList></td>
  <td style="width:25%" class="contentbold"><asp:Label runat="server" ID="lbltpa" >TPA</asp:Label>
  </td>
 <td style="width:25%"><asp:DropDownList ID="DdlTpa" runat="server" CssClass="content">
 </asp:DropDownList>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Status
 </td>
 <td>
 <asp:DropDownList ID="DdlStatus" runat="server" CssClass="content">
 </asp:DropDownList>
 </td>
 <td class="contentbold">
 Zone
 </td>
 <td>
 <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="content">
 </asp:DropDownList>
 </td> 
 </tr>
 <tr id="TR_Village" runat="server" visible="false">
 <td class="contentbold"><asp:Label runat="server" ID="lblVillage" visible="false">Village</asp:Label></td>
 <td><asp:DropDownList id="DdlVillage" runat="server" CssClass="content" Visible="false">
 </asp:DropDownList></td>
 <td class="contentbold"><asp:Label runat="server" ID="LblSPType" visible="false">Special Claim Type</asp:Label></td>
 <td><asp:DropDownList id="DdlSPClaimType" runat="server" CssClass="content" Visible="false">
 </asp:DropDownList></td>
 </tr>
 <tr runat="server" class="contentBack" id="TR_FamilyCardType" visible="false">
  <td class="contentField">
 <asp:Label runat="server" ID="lblFamilyType" Visible="false"> Family Type </asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" Visible="false"></asp:DropDownList></td>
   <td class="contentField">
 <asp:Label runat="server" ID="lblcardType" Visible="false"> Card Type </asp:Label>
 </td>
 <td><asp:DropDownList ID="DdlCardType" runat="server" CssClass="content" Visible="false"></asp:DropDownList></td>
 </tr>
 <tr id="TR_OPVisit" runat="server">
 <td id="TD_OPVisit" class="contentbold">
 OP Visit Type
 </td>
 <td id="TD_OPVisitDrop" >
 <asp:DropDownList ID="DdlOPvisit" runat="server" CssClass="content">
  <asp:ListItem >Select OP Visit Type</asp:ListItem>
 <asp:ListItem Value="0">Pre-Hospitalization</asp:ListItem>
 <asp:ListItem Value="1">Post-Hospitalization</asp:ListItem>
 </asp:DropDownList>
 </td>
 <td  class="contentbold">
     Filter By</td>
 <td >
 <asp:DropDownList ID="DdlDateFilter" runat="server" CssClass="content" Width="60%">
 <asp:ListItem Value="ST" Selected="true">Submission Time</asp:ListItem>
 <asp:ListItem Value="AT">Authorized Time</asp:ListItem>
 <asp:ListItem Value="BT">Both</asp:ListItem>
 </asp:DropDownList>
 </td> 
 </tr>
 <tr >
 <td class="contentbold" > Duration: From
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>  
 
 </td>
 <td class="contentbold" >To
 </td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 
 </td>
 
 </tr>
<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional" >
 <ContentTemplate>
 <asp:Button ID="BTNMIS" runat="server" Text="Claim MIS" CssClass="formbutton" Width="100px" OnClick="BTNMIS_Click"  />
 &nbsp; <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="100px" OnClick="ExcelImageBtn_Click" OnClientClick="return excelValidate();" /> 
 &nbsp; <asp:Button ID="Expandmis" runat="server" Text="Expanded MIS" CssClass="formbutton" Width="100px" OnClick="Expandmis_Click"  OnClientClick="return expmisValidate();" /> 
  &nbsp; <asp:Button ID="BTNChart" runat="server" Text="Pie Chart" CssClass="formbutton" Width="100px" OnClick="BTNChart_Click"  />
 &nbsp;<asp:Button ID="BTNBar" runat="server" Text="Bar Graph" CssClass="formbutton"  Width="100px" OnClick="BTNBar_Click"  />
&nbsp;<asp:Button id="BTNTAT" runat="server" CssClass="formbutton" Width="100px" Text="TAT Graph" OnClick="BTNTAT_Click" /> 
<asp:Button ID="BtnSP" runat="server" Text="Special Claim MIS" Visible="false" CssClass="formbutton" Width="130px" OnClientClick="return ValidateDate()" OnClick="BtnSP_Click"   />

 <asp:Button ID="BtnClaimsHeadED" runat="server" Text="ED/Claims Head MIS" CssClass="formbutton" Width="130px" OnClick="BtnClaimsHeadED_Click"  />
 
 </ContentTemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="ExcelImageBtn" /> 
 <asp:PostBackTrigger ControlID="Expandmis" /> 
 </Triggers>
 </asp:UpdatePanel>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="MisGridView" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" OnPageIndexChanging="MisGridView_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
 <asp:BoundField DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
 <asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
 <asp:BoundField DataField="tpazone" HeaderText="Zone" SortExpression="tpazone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" SortExpression="PR_TPAID"/>
 <asp:BoundField DataField="CLAIMTYPE" HeaderText="Claim Type" SortExpression="CLAIMTYPE" />
 <asp:BoundField DataField="TREATMENTCOST" HeaderText="Bill Amt." SortExpression="TREATMENTCOST"/>
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App.Amt." SortExpression="TOTALAPPAMOUNT" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" SortExpression="CLAIMSTATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="REQTIME" HeaderText="Submit Time" SortExpression="DATEORDER1"/>
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" SortExpression="DATEORDER2"/>
 <asp:BoundField DataField="TIMEDIFF" HeaderText="TAT" SortExpression="TIMEDIFF" >
 <ItemStyle ForeColor="Blue" />
 </asp:BoundField>
 <asp:BoundField DataField="APPROVEDBY" HeaderText="Processed By" SortExpression="APPROVEDBY" />
 <asp:BoundField DataField="VTIME" HeaderText="Validation Time" SortExpression="VTIME" Visible="false"/>
 <asp:BoundField DataField="TAT_V" HeaderText="TAT-V" SortExpression="TAT_V" Visible="false">
 <ItemStyle ForeColor="Blue" />
 </asp:BoundField>
 <asp:BoundField DataField="NOMINEE" HeaderText="Nominee" Visible="false" SortExpression="NOMINEE" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
 
 <asp:GridView CssClass="content" ID="GVSP" runat="server" Width="100%"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns> 
 <asp:HyperLinkField DataTextField="SPCLAIMTYPE"  HeaderText="Special Claim Type" DataNavigateUrlFields="SPCLAIMTYPE,fromdate,todate,status,zone,hospcode,inscompcode,tpacode,village,familytype,specialclaimtype" DataNavigateUrlFormatString="ClaimMISSpecialZoomIn.aspx?SPCLAIMTYPE={0}&fromdate={1}&todate={2}&status={3}&zone={4}&hospcode={5}&inscompcode={6}&tpacode={7}&village={8}&familytype={9}&specialclaimtype={10}" Target="_blank" /> 
 <asp:BoundField HeaderText="#Claims" DataField="total"  />
 <asp:BoundField HeaderText="Total Bill Amt." DataField="reqamt" />
 <asp:BoundField HeaderText="Approved Amt." DataField="appamt"/>
 </Columns>
<HeaderStyle CssClass="headerContent" />
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BTNMIS" /> 
 <asp:asyncPostBackTrigger ControlID="BtnSP" />
 <asp:asyncPostBackTrigger ControlID="BtnClaimsHeadED" />
 </Triggers>
 </asp:UpdatePanel>
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <div class="header">Processing...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
</td>

</tr>
 </table>
 
 </div>   
 
 </td>
 </tr>
 </table>
 
 </form>
</body>
</html>
