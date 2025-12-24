<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeFile="HospDetailsMIS.aspx.cs" Inherits="CGHS_HospDetailsMIS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Hospital Statistics remedinet.com</title>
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
if(document.getElementById('<%=GVHospDetails.ClientID %>') || document.getElementById('<%=GridView1.ClientID %>'))
{
 document.getElementById("<%=BtnDownload.ClientID%>").style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=BtnDownload.ClientID%>').style.visibility='visible'",10000) 
 }
 else
 {
 alert("Please Generate the Statistics MIS First !!");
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
 <div style="width:100%" class="headerContent"> Hospital Statistics </div>
  <br />
 <table class="content" style="width:100%" >
  <tr>
 <td class="contentbold"  style="width:25%">
 Hospital</td>
 <td style="width:25%">
 <asp:DropDownList ID="Ddlhosp" runat="server" Width="100%" CssClass="content" >
 </asp:DropDownList></td>
 <td class="contentbold" style="width:25%" > Filter By 
  </td>
 <td style="width:25%" >
 <asp:DropDownList ID="DdlDateTime" runat="server" CssClass="content" Width="60%">
 <asp:ListItem Value="ST" Selected="true">Submission Time</asp:ListItem>
 <asp:ListItem Value="AT">Authorized Time</asp:ListItem>
 </asp:DropDownList>
 </td>
 </tr> 
  <tr >
 <td class="contentbold" > Duration: From
 </td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  ondeactivate='date1()'></div>  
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
 <asp:Button ID="BtnSearch" runat="server" Text="Generate MIS" CssClass="formbutton"  OnClientClick="return ValidateDate();" OnClick="BtnSearch_Click" />  
 &nbsp;
 <asp:Button ID="BtnPreAuth" runat="server" Text="PreAuth Status MIS" CssClass="formbutton"  OnClientClick="return ValidateDate();" OnClick="BtnPreAuth_Click" />  
 &nbsp;
 <asp:Button ID="BtnClaim" runat="server" Text="Claim Status MIS" CssClass="formbutton"  OnClientClick="return ValidateDate();" OnClick="BtnClaim_Click" />  
 &nbsp;
 <asp:Button ID="BtnDownload" runat="server" Text="EXCEL MIS" CssClass="formbutton" Width="130px" OnClientClick="return HIDEBTN();" OnClick="BtnDownload_Click" />   
 </td>
 </tr>
  </table>  
  <table>
  <tr>
  <td style="height:500px; vertical-align:top; width:100%" > 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource> 
 
 <asp:GridView CssClass="content" ID="GVHospDetails" AllowPaging="true" AllowSorting="true" PageSize="20" runat="server" AutoGenerateColumns="False" EnableViewState="false"  Width="100%" >
 <Columns>
 
 <asp:BoundField DataField="HOSPNAME" HeaderText="Provider"  SortExpression="HOSPNAME" />
 <asp:BoundField DataField="ADDRESS" HeaderText="Address"  />
 <asp:BoundField DataField="LOC" HeaderText="City" SortExpression="LOC"></asp:BoundField> 
  <asp:BoundField DataField="DMO" HeaderText="PreAuthorizer"  />
 <asp:BoundField DataField="HOSPITALMD" HeaderText="Hospital MD" Visible="false" />
 <asp:BoundField DataField="PHONE" HeaderText="Contact No." ></asp:BoundField>
 <asp:BoundField DataField="PREAUTHCNT" HeaderText="#Preauth" SortExpression="PREAUTHCNT" ></asp:BoundField>
 <asp:BoundField DataField="APPROVERDPREAUTH" HeaderText="#Approved" SortExpression="APPROVERDPREAUTH"></asp:BoundField>
  <asp:BoundField DataField="ENHANCEDPREAUTH" HeaderText="#Enhanced" SortExpression="ENHANCEDPREAUTH"></asp:BoundField>
 <asp:BoundField DataField="NEEDMOREINFOPREAUTH" HeaderText="#Need More Info" SortExpression="NEEDMOREINFOPREAUTH"></asp:BoundField>
 <asp:BoundField DataField="DENIEDPREAUTH" HeaderText=" #Denied" SortExpression="DENIEDPREAUTH" ></asp:BoundField>  
 <asp:BoundField DataField="CANCELLEDPREAUTH" HeaderText="#Cancelled"  SortExpression="CANCELLEDPREAUTH"></asp:BoundField>  
 <asp:BoundField DataField="INFOSUBMITTEDPREAUTH" HeaderText="#Info Submitted" SortExpression="INFOSUBMITTEDPREAUTH" ></asp:BoundField>
 <asp:BoundField DataField="ENHANCEPREAUTH" HeaderText="#Enhance" SortExpression="ENHANCEPREAUTH" ></asp:BoundField>  
 <asp:BoundField DataField="RECONSIDERPREAUTH" HeaderText="#Reconsider" SortExpression="RECONSIDERPREAUTH" ></asp:BoundField>   
 <asp:BoundField DataField="SURGEORYDONE" HeaderText="#Surgeory Done" SortExpression="SURGEORYDONE" ></asp:BoundField>
 <asp:BoundField DataField="EXPIRED" HeaderText="#Expired"  SortExpression="EXPIRED" ></asp:BoundField> 
 <asp:BoundField DataField="TOTALPREAUTHAPPAMOUNT" HeaderText="Preauth App. Amt." SortExpression="TOTALPREAUTHAPPAMOUNT" ></asp:BoundField>
 <asp:BoundField DataField="CLAIMCOUNT" HeaderText="#Claims" SortExpression="CLAIMCOUNT" ></asp:BoundField>
 <asp:BoundField DataField="UNSUBMITTEDCLAIMS" HeaderText="#Unsubmitted" SortExpression="UNSUBMITTEDCLAIMS" ></asp:BoundField>
 <asp:BoundField DataField="APPROVERDCLAIM" HeaderText="#Approved" SortExpression="APPROVERDCLAIM" ></asp:BoundField> 
 <asp:BoundField DataField="DENIEDCLAIM" HeaderText="#Denied" SortExpression="DENIEDCLAIM" ></asp:BoundField>
 <asp:BoundField DataField="NEEDMOREINFOCLAIM" HeaderText="#Need More Info" SortExpression="NEEDMOREINFOCLAIM" ></asp:BoundField>
 <asp:BoundField DataField="CANCELLEDCLAIM" HeaderText="#Cancelled" SortExpression="CANCELLEDCLAIM" ></asp:BoundField>
 <asp:BoundField DataField="RECONSIDERCLAIMS" HeaderText="#Reconsider" SortExpression="RECONSIDERCLAIMS" ></asp:BoundField>
 <asp:BoundField DataField="INFOSUBMITTEDCLAIMS" HeaderText="#Info Submitted" SortExpression="INFOSUBMITTEDCLAIMS" ></asp:BoundField> 
 <asp:BoundField DataField="TOTALCLAIMAPPAMOUNT" HeaderText="Claims App. Amt." SortExpression="TOTALCLAIMAPPAMOUNT" ></asp:BoundField>
 <asp:BoundField DataField="PAIDCLAIMS" HeaderText="#Paid Claims" SortExpression="PAIDCLAIMS"></asp:BoundField>
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Total Paid Amt." SortExpression="PAIDAMOUNT" ></asp:BoundField>

</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView> 
 
 <asp:GridView CssClass="content" ID="GridView1" AllowPaging="true"  PageSize="20" runat="server" AutoGenerateColumns="False" EnableViewState="false"  Width="100%" OnPageIndexChanging="GridView1_OnPageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="MONTH1" HeaderText="Month-Year"  />
 <asp:BoundField DataField="CASES" HeaderText="#Cases"  ></asp:BoundField>
 <asp:BoundField DataField="APPROVERDCASES" HeaderText="#Approved" ></asp:BoundField>
  <asp:BoundField DataField="ENHANCEDCASES" HeaderText="#Enhanced" ></asp:BoundField>
 <asp:BoundField DataField="NEEDMOREINFOCASES" HeaderText="#Need More Info" ></asp:BoundField>
 <asp:BoundField DataField="DENIEDCASES" HeaderText="#Denied"  ></asp:BoundField>  
 <asp:BoundField DataField="CANCELLEDCASES" HeaderText="#Cancelled"  ></asp:BoundField>  
 <asp:BoundField DataField="INFOSUBMITTEDCASES" HeaderText="#Info Submitted"  ></asp:BoundField>
 <asp:BoundField DataField="ENHANCECASES" HeaderText="#Enhance"  ></asp:BoundField>  
 <asp:BoundField DataField="RECONSIDERCASES" HeaderText="#Reconsider"  ></asp:BoundField>   
 <asp:BoundField DataField="SURGEORYDONE" HeaderText="#Surgeory Done"  ></asp:BoundField>
 <asp:BoundField DataField="EXPIRED" HeaderText="#Expired"   ></asp:BoundField> 
 <asp:BoundField DataField="BILLAMOUNT" HeaderText="Bill. Amt."  ></asp:BoundField>
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt."  ></asp:BoundField>
 <asp:BoundField DataField="ENHANCEDAMOUNT" HeaderText="Enhanced Amt."  ></asp:BoundField>
 <asp:BoundField DataField="CANCELLEDAMOUNT" HeaderText="Cancelled Amt."  ></asp:BoundField>
 <asp:BoundField DataField="DENIEDAMOUNT" HeaderText="Denied Amt."  ></asp:BoundField> 
<asp:BoundField DataField="PAIDCLAIMS" HeaderText="#Paid Claims" ></asp:BoundField>
 <asp:BoundField DataField="PAIDAMOUNT" HeaderText="Total Paid Amt."  ></asp:BoundField>
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnPreAuth" />
 <asp:AsyncPostBackTrigger ControlID="BtnClaim" />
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
