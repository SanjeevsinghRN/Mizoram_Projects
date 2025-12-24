<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_MIS.aspx.cs" EnableEventValidation="false"  ValidateRequest="false" Inherits="Payer_FM_MIS" EnableSessionState="ReadOnly" %>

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
    <div style="width:100%" class="headerContent">Payment MIS  </div>
    <table style="width:100%">
    <tr>
   
    <td style="width:25%" class="contentbold">
        <asp:Label ID="LblPayerProvider" runat="server" >Hospital</asp:Label></td>
    <td style="width:25%"><asp:DropDownList ID="DdlProvider" runat="server" CssClass="content">
 </asp:DropDownList></td>
  <td style="width:25%" class="contentbold"></td>
    <td style="width:25%"></td>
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
<tr id="distid" runat="server" visible="false">
    <td class="contentbold">
 District
 </td>
 <td>
 <asp:DropDownList id="DdlDistrict" runat="server" CssClass="content" >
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
    </table>
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional" >
 <ContentTemplate>
 <asp:Button ID="BTNMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="130px" OnClientClick="return ValidateDate()" OnClick="BTNMIS_Click"  />
 &nbsp; <asp:Button ID="ExcelImageBtn" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="130px"  OnClick="ExcelImageBtn_Click" /> 
 &nbsp; <asp:Button ID="BTNChart" runat="server" Visible="false"  Text="Pie Chart" CssClass="formbutton" Width="130px" OnClientClick="return ValidateDate()"  />
 &nbsp;<asp:Button ID="BTNBar" runat="server" Visible="false" Text="Bar Graph" CssClass="formbutton"  Width="130px" OnClientClick="return ValidateDate()"  />
&nbsp;<asp:Button id="BTNTAT" runat="server" Visible="false" CssClass="formbutton" Width="130px" Text="TAT Graph" OnClientClick="return ValidateDate()"  /> 

 </ContentTemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="ExcelImageBtn" /> 
 </Triggers>
 </asp:UpdatePanel>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="MisGridView" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="20" OnPageIndexChanging="MisGridView_PageIndexChanging"  >
 <Columns>
 <asp:BoundField DataField="REFNO" HeaderText="Ref Id" SortExpression="REFNO" />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Hospital" SortExpression="ENTITYNAME" />
 <asp:BoundField DataField="HOSPITAL_ZONE" HeaderText="Zone" SortExpression="HOSPITAL_ZONE" />
 <asp:BoundField DataField="HC_DISTRICT" HeaderText="District" SortExpression="HC_DISTRICT" />
 <asp:BoundField DataField="TOTAL_BILL_AMOUNT" HeaderText="Bill Amt." SortExpression="TOTAL_BILL_AMOUNT"/>
 <asp:BoundField DataField="APPROVED_AMOUNT" HeaderText="App.Amt." SortExpression="APPROVED_AMOUNT" />
 <asp:BoundField DataField="ST" HeaderText="Service Tex" SortExpression="ST" />
 <asp:BoundField DataField="TDS" HeaderText="TDS" SortExpression="TDS" />
 <asp:BoundField DataField="NETPAYBLE" HeaderText="Net Payable" SortExpression="NETPAYBLE" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS">
 
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="APPROVE_TIME1" HeaderText="Claim Process Time" SortExpression="APPROVE_TIME"/>
 <asp:BoundField DataField="CREATIONTIME1" HeaderText="EFT Creation Time" SortExpression="CREATIONTIME"/>
 <asp:BoundField DataField="CONFIRMTIME1" HeaderText="EFT Confirmation Time" SortExpression="CONFIRMTIME"/>
 <asp:BoundField DataField="timediff" HeaderText="TAT" SortExpression="timediff" >
 <ItemStyle ForeColor="Blue" />
 </asp:BoundField>
 <asp:BoundField DataField="CREATEDBY" HeaderText="EFT Created By" />
 <asp:BoundField DataField="CONFIRMBY" HeaderText="EFT Confirmed By" />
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
