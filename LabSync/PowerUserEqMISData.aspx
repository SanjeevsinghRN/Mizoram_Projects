<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PowerUserEqMISData.aspx.cs" Inherits="LabSync_PowerUserEqMISData" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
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
if(!maxdate(366))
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
 </script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>

 <script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 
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
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div onmouseover="parent.resizeCaller();">
 <table id="TableId" runat="server" style="width:100%; text-align:left" >
 <tr>
 <td colspan="4" class="headerContent1" >
 Equipment Management MIS </td>
 </tr>
   <tr class="contentBack" id="TR_entitytype" runat="server" >
 <td class="contentbold">
 Entity Type </td> 
 <td>
 <asp:DropDownList ID="DDLEntitytype" runat="server" Width="140px" 
  CssClass="content" AutoPostBack="True" >
  </asp:DropDownList>
 </td>
 <td class="contentbold" style="width:20%">
 Entity Name
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional" >
 <ContentTemplate>
 <asp:DropDownList ID="DDLEntityname" runat="server" Width="200px" CssClass="content">
  </asp:DropDownList>
 </ContentTemplate>
 <Triggers>
 
 <asp:AsyncPostBackTrigger ControlID="DdlZone" /> 
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
  <tr id="TrZone">
 <td class="contentbold" style="width:20%">
     Equipment Type</td>
 <td>
 <asp:DropDownList ID="DdlZone" runat="server" Width="200px" CssClass="content" AutoPostBack="true" >
 </asp:DropDownList>
 </td>
  <td class="contentbold">
 </td> 
 <td>
 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
     Equipment</td>
 <td>
 <asp:UpdatePanel id="UpdatePanel6" runat="server" UpdateMode="Conditional" >
 <ContentTemplate>
 <asp:DropDownList ID="DdlRole" runat="server" CssClass="content">
 </asp:DropDownList>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td class="contentbold">
     Equipment Status
 </td>
 <td>
 <asp:DropDownList ID="DdlStatus" runat="server" CssClass="content">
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

<asp:Button id="BTNGenerateMIS" runat="server" CssClass="formbutton" Width="150px" Text="Generate User MIS" ></asp:Button> &nbsp; 
<asp:Button id="ExcelImageBtn" runat="server" CssClass="formbutton" Width="150px" Text="Download EXCEL MIS"></asp:Button> 

<br />
<br />
 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="MisGridView" runat="server" Width="100%" RowStyle-Height="18px" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" AllowPaging="True" PageSize="30"  >
 <Columns> 
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name"  />
 <asp:BoundField DataField="ENTITYTYPE" HeaderText="Equipment Type"  >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="city" HeaderText="Equipment" />
 <asp:BoundField DataField="total" HeaderText="Schedule Time"  />
 <asp:BoundField HeaderText="Scheduler" DataField="SCHEDULEDBY" SortExpression="SCHEDULEDBY"/>
 <asp:BoundField DataField="USERROLE" HeaderText="Remarks"  />
 <asp:BoundField DataField="total" HeaderText="Status"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" /> 
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BTNGenerateMIS" /> 
 </Triggers>
 </asp:UpdatePanel>

 </td>
 </tr>
 
 </table>
 
 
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
    </div>
    </form>
</body>
</html>
