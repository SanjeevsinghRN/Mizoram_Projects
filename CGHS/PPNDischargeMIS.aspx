<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PPNDischargeMIS.aspx.cs" EnableEventValidation="false"  ValidateRequest="false" Inherits="CGHS_PPNDischargeMIS" EnableSessionState="ReadOnly" %>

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
 
function expmisValidate()
{ 
    if(!ValidateDate())
    {
        return false;
    } 
}
 </script>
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
 
return ValidateDate();
 }
 
 </script>
 <script type="text/javascript" language="javascript">

 function onUpdating(){

 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.MisGridView.ClientID %>'); 
 pnlPopup.style.display = ''; 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView); 
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup); 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+70; 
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
 
 </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
    
    <table style="width:100%" class="content">
    <tr>
    <td style="height:300px;" valign="top"> 
    <div onmouseover="if(top.location!=document.location){parent.resizeCaller();}">   
    <div style="width:100%;">
    <div style="width:100%" class="headerContent">Discharge MIS  </div>
    <table style="width:100%">
    <tr>
   
    <td style="width:25%" class="contentbold">
        <asp:Label ID="LblPayerProvider" runat="server" >Hospital</asp:Label></td>
    <td style="width:25%"><asp:DropDownList ID="DdlProvider" runat="server" CssClass="content">
 </asp:DropDownList></td>
  <td style="width:25%" class="contentbold">Discharge Type</td>
    <td style="width:25%">
    <asp:DropDownList ID="ddlDischargetype" runat="server" CssClass="content" />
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
 <tr >
 <td class="contentbold" > Duration: From</td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ></div>   
 </td>
 <td class="contentbold" >To</td>
 <td >
 <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>  
 </td> 
 </tr>
</table>

 <asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="130px" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click"  /> 
 &nbsp; <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="130px"  OnClick="ExcelImageBtn_Click" />  
 &nbsp; <asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px" OnClientClick="return expmisValidate();" Text="Expanded MIS" OnClick="Expandmis_Click"></asp:Button> 

<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="MisGridView" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="20" OnPageIndexChanging="MisGridView_PageIndexChanging"  >
 <Columns>
<asp:BoundField DataField="refno" HeaderText="Ref No." SortExpression="refno" /> 
<asp:BoundField DataField="pr_name" HeaderText="Patient Name" SortExpression="pr_name" />  
<asp:BoundField DataField="pr_sex" HeaderText="Gender" SortExpression="pr_sex"  />
<asp:BoundField DataField="pr_age" HeaderText="Age" SortExpression="pr_age" />
<asp:BoundField DataField="hospname" HeaderText="Hospital" SortExpression="hospname" />
<asp:BoundField DataField="pr_tpa" HeaderText="Payer" SortExpression="pr_tpa" > </asp:BoundField>
<asp:BoundField DataField="tpazone" HeaderText="Payer Zone" SortExpression="tpazone" /> 
<asp:BoundField DataField="district" HeaderText="District" SortExpression="district" Visible="false" />
<asp:BoundField DataField="village" HeaderText="Village" SortExpression="village" Visible="false" />
<asp:BoundField DataField="FAMILYTYPE" HeaderText="Family Type" SortExpression="FAMILYTYPE" Visible="false" />
<asp:BoundField DataField="FamilyCardType" HeaderText="Card Type" SortExpression="FamilyCardType" Visible="false"/>
<asp:BoundField DataField="AgentName" HeaderText="Agent" SortExpression="AgentName" Visible="false" />
<asp:BoundField DataField="datetime" HeaderText="Submission Time" SortExpression="dateorder" />
<asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Authorized Time" SortExpression="dateorder1" />
<asp:BoundField DataField="TIMEDIFF" HeaderText="TAT" SortExpression="timediff1" >
<ItemStyle ForeColor="Blue" />
</asp:BoundField> 
<asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
<asp:BoundField DataField="VALID_TIME" HeaderText="Validation Time" SortExpression="dateorder2" Visible="false"/>
<asp:BoundField DataField="TAT_V" HeaderText="TAT-V " SortExpression="TAT_V" Visible="false">
<ItemStyle ForeColor="Blue" />
</asp:BoundField>
<asp:BoundField DataField="TATI" HeaderText="TAT-I" />
  <asp:BoundField HeaderText="App Amt " DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
<asp:asyncPostBackTrigger ControlID="BTNMIS" />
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
    </div>   
    </div>
     
    </td>
    </tr>
    </table>
    
    </form>
</body>
</html>
