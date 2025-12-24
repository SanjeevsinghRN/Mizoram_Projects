<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialMIS.aspx.cs" Inherits="CGHS_SpecialMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
     <title>Special MIS remedinet.com</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
if(!maxdate(190))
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
function HIDEBTN()
{ 
if(document.getElementById('<%=GVHospDetails.ClientID %>') || document.getElementById('<%=GVPackage.ClientID %>') || document.getElementById('<%=GVZone.ClientID %>') || document.getElementById('<%=GVConsolidated.ClientID %>'))
{
 document.getElementById("<%=BtnDownload.ClientID%>").style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=BtnDownload.ClientID%>').style.visibility='visible'",10000) 
 }
 else
 {
 alert("Please Generate the MIS First !!");
 return false;
 }
}
</script>
 <script type="text/javascript" language="javascript">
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
 
 </script>
 </head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >
    <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" ></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%" class="headerContent"> Special MIS </div>
  <br />
 <table class="content" style="width:100%" >
  <tr>
 <td class="contentbold"  style="width:25%">
 Hospital</td>
 <td style="width:25%">
 <asp:DropDownList ID="Ddlhosp" runat="server" Width="100%" CssClass="content" >
 </asp:DropDownList></td>
 <td class="contentbold" style="width:25%" > City\Location
  </td>
 <td style="width:25%" >
   <asp:DropDownList id="DdlCity" runat="server" CssClass="content" >
 </asp:DropDownList>
 </td>
 </tr> 
  <tr>
 <td class="contentbold"  style="width:25%">
 Zone</td>
 <td style="width:25%">
 <asp:DropDownList ID="ddlZone" runat="server" Width="100%" CssClass="content" >
 </asp:DropDownList></td>
 <td class="contentbold" style="width:25%" > MIS Type
  </td>
 <td style="width:25%" >
   <asp:DropDownList id="ddlMISType" runat="server" CssClass="content" OnSelectedIndexChanged="ddlMISType_SelectedIndexChanged" AutoPostBack="true" >
 </asp:DropDownList>
 </td>
 </tr>  
  <tr >
 <td class="contentbold" > Duration: From
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  ></div>  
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
 <asp:Button ID="BtnGovtMIS" runat="server" Text="Govt MIS" CssClass="formbutton"  OnClientClick="return ValidateDate();" OnClick="BtnGovtMIS_Click" />  
 &nbsp;
 <asp:Button ID="BtnInsMIS" runat="server" Text="Insurance MIS" CssClass="formbutton"  OnClientClick="return ValidateDate();" OnClick="BtnInsMIS_Click" />  
 &nbsp;
 <asp:Button ID="BtnDownload" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="130px" OnClientClick="return HIDEBTN();"  OnClick="BtnDownload_Click"/>   
 </td>
 </tr>
  </table>  
  <table style="width:100%" >
  <tr>
  <td style="height:500px; vertical-align:top; width:100%" > 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource> 
 
 <asp:GridView CssClass="content" ID="GVHospDetails" AllowPaging="true" AllowSorting="true" PageSize="20" runat="server" AutoGenerateColumns="False" EnableViewState="false"  Width="100%" >
 <Columns>
 
 <asp:BoundField DataField="HOSPNAME" HeaderText="Provider"  SortExpression="HOSPNAME" />
 <asp:BoundField DataField="LOC" HeaderText="City" SortExpression="LOC"></asp:BoundField> 
 <asp:BoundField DataField="totalpreauth" HeaderText="Total No Of Preauth" SortExpression="totalpreauth" ></asp:BoundField>
 <asp:BoundField DataField="totalpreauthAPP" HeaderText="Total No Of Preauth Approved" SortExpression="totalpreauthAPP"></asp:BoundField>
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="Total Preauth App. Amt." SortExpression="TOTALPREAUTHAPPAMOUNT" Visible="false"></asp:BoundField>
 <asp:BoundField DataField="totalsubmmitclaim" HeaderText="Total No Of Claims" SortExpression="totalsubmmitclaim" ></asp:BoundField> 
 <asp:BoundField DataField="totalCLAIMAPP" HeaderText="Total No Of Claims Approved" SortExpression="totalCLAIMAPP" ></asp:BoundField>  
 <asp:BoundField DataField="TOTALCLAIMAPPAMOUNT" HeaderText="Total Claims App. Amt." SortExpression="TOTALCLAIMAPPAMOUNT" Visible="false" ></asp:BoundField>
 <%--<asp:BoundField DataField="PAIDCLAIMS" HeaderText="#Paid Claims" SortExpression="PAIDCLAIMS"></asp:BoundField>
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Total Paid Amt." SortExpression="PAIDAMOUNT" ></asp:BoundField>
--%>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView> 
 
 <asp:ObjectDataSource id="ObjectDataSource2" runat="server"></asp:ObjectDataSource> 
 <asp:GridView CssClass="content" ID="GVZone" AllowPaging="true" AllowSorting="true" PageSize="20" runat="server" AutoGenerateColumns="False" EnableViewState="false"  Width="100%"  >
 <Columns> 
 <%--<asp:BoundField DataField="HOSPNAME" HeaderText="Provider"  SortExpression="HOSPNAME" />--%>
 <asp:BoundField DataField="TPAZONE1" HeaderText="ZONE" SortExpression="TPAZONE1"></asp:BoundField> 
 <asp:BoundField DataField="totalpreauth" HeaderText="Total No Of Preauth" SortExpression="totalpreauth" ></asp:BoundField>
 <asp:BoundField DataField="totalpreauthAPP" HeaderText="Total No Of Preauth Approved" SortExpression="totalpreauthAPP"></asp:BoundField>
 <asp:BoundField DataField="TOTALPREAUTHAPPAMOUNT" HeaderText="Total Preauth App. Amt." SortExpression="TOTALPREAUTHAPPAMOUNT" Visible="false"></asp:BoundField>
 <asp:BoundField DataField="totalsubmmitclaim" HeaderText="Total No Of Claims" SortExpression="totalsubmmitclaim" ></asp:BoundField> 
 <asp:BoundField DataField="totalCLAIMAPP" HeaderText="Total No Of Claims Approved" SortExpression="totalCLAIMAPP" ></asp:BoundField>  
 <asp:BoundField DataField="totalCLAIMAPPAMT" HeaderText="Total Claims App. Amt." SortExpression="totalCLAIMAPPAMT"  ></asp:BoundField>
 <%--<asp:BoundField DataField="PAIDCLAIMS" HeaderText="#Paid Claims" SortExpression="PAIDCLAIMS"></asp:BoundField>
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Total Paid Amt." SortExpression="PAIDAMOUNT" ></asp:BoundField>
--%>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView> 
 
  <asp:ObjectDataSource id="ObjectDataSource3" runat="server"></asp:ObjectDataSource> 
 <asp:GridView CssClass="content" ID="GVPackage" AllowPaging="true" AllowSorting="true" PageSize="20" runat="server" AutoGenerateColumns="False" EnableViewState="false"  Width="100%" >
 <Columns> 
 <%--<asp:BoundField DataField="HOSPNAME" HeaderText="Provider"  SortExpression="HOSPNAME" />--%>
 <asp:BoundField DataField="PROCEDURE_DESCRIPTION" HeaderText="Package" SortExpression="PROCEDURE_DESCRIPTION"></asp:BoundField> 
 <asp:BoundField DataField="totalpreauth" HeaderText="Total No Of Preauth" SortExpression="totalpreauth" ></asp:BoundField>
 <asp:BoundField DataField="totalpreauthAPP" HeaderText="Total No Of Preauth Approved" SortExpression="totalpreauthAPP"></asp:BoundField>
 <asp:BoundField DataField="TOTALPREAUTHAPPAMOUNT" HeaderText="Total Preauth App. Amt." SortExpression="TOTALPREAUTHAPPAMOUNT" Visible="false"></asp:BoundField>
 <asp:BoundField DataField="totalsubmmitclaim" HeaderText="Total No Of Claims" SortExpression="totalsubmmitclaim" ></asp:BoundField> 
 <asp:BoundField DataField="totalCLAIMAPP" HeaderText="Total No Of Claims Approved" SortExpression="totalsubmmitclaim" ></asp:BoundField>  
 <%--<asp:BoundField DataField="totalCLAIMAPPAMT" HeaderText="Claims App. Amt." SortExpression="totalCLAIMAPPAMT"  ></asp:BoundField>--%>
 <%--<asp:BoundField DataField="PAIDCLAIMS" HeaderText="#Paid Claims" SortExpression="PAIDCLAIMS"></asp:BoundField>
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Total Paid Amt." SortExpression="PAIDAMOUNT" ></asp:BoundField>
--%>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView> 
 
 <asp:GridView CssClass="content" ID="GVConsolidated"  runat="server" AutoGenerateColumns="False" EnableViewState="false"  Width="100%"  >
 <Columns> 
 <%--<asp:BoundField DataField="HOSPNAME" HeaderText="Provider"  SortExpression="HOSPNAME" />--%>
 <asp:BoundField DataField="DATE" HeaderText="DATE" ></asp:BoundField> 
 <asp:BoundField DataField="refno" HeaderText="Total No Of Preauth"></asp:BoundField>
 <asp:BoundField DataField="approvereffno" HeaderText="Total No Of Preauth Approved" ></asp:BoundField>
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="Total Preauth App. Amt." ></asp:BoundField>
 <asp:BoundField DataField="claimtotalclaim" HeaderText="Total No Of Claims"  ></asp:BoundField> 
 <asp:BoundField DataField="claimapprovreffno" HeaderText="Total No Of Claims Approved"  ></asp:BoundField>  
 <asp:BoundField DataField="TOTALclaimAPPAMOUNT" HeaderText="Total Claims App. Amt."  ></asp:BoundField>
 <asp:BoundField DataField="totalpaymentstatus" HeaderText="Total Paid Claims"  ></asp:BoundField>  
 <asp:BoundField DataField="totalnetpaybleAmt" HeaderText="Total Paid Amount"  ></asp:BoundField>
 <%--<asp:BoundField DataField="PAIDCLAIMS" HeaderText="#Paid Claims" SortExpression="PAIDCLAIMS"></asp:BoundField>
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Total Paid Amt." SortExpression="PAIDAMOUNT" ></asp:BoundField>
--%>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView> 
 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnGovtMIS" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnInsMIS" />
<%-- <asp:AsyncPostBackTrigger ControlID="ddlMISType" /> --%>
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
 
</td> </tr>
 </table>
 </form>
</body>
</html>
