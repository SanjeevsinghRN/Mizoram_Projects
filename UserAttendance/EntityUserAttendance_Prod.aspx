<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityUserAttendance_Prod.aspx.cs" Inherits="UserAttendance_EntityUserAttendance_Prod" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Attendance and Productivity Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />

<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript">

function FormFieldValidate()
{
if(document.getElementById('<%=txtFromDate.ClientID%>').value.length < 10)
{
 alert('Please Select From Date');
 document.getElementById("<%=txtFromDate.ClientID%>").focus();
 return false;
}
    if(document.getElementById('<%=txtToDate.ClientID%>').value.length < 10)
{
 alert('Please Select To Date');
 document.getElementById("<%=txtToDate.ClientID%>").focus();
 return false;
}
if(ValidateDate()==false)
{
return false;
}
return true;
} 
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
return true;
}
}
}
 
 </script>

<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>

<script type="text/javascript" language="JavaScript" id="jscal1x">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
 </script>
<script type="text/javascript" language="javascript">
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
function Validatesearch()
{
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length < 3) {
        alert("Please enter Search input in 3 characters");
    } 
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
        return chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search");
    }
}
 
 </script>
 <script type="text/javascript" language="javascript">
 function compareDate()
 {
 var dt1=document.getElementById('<%=txtToDate.ClientID %>'); 
 var dt2=document.getElementById('<%=txtFromDate.ClientID %>');
 var d = new Date();
 var currentdate=d.getDate()+ "/" + (d.getMonth()+1) + "/" + d.getFullYear();
 var date1=document.getElementById('<%=txtToDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date3=currentdate;
 var array1=date1.split("/");
 var array2=date2.split("/");
 var array3=date3.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var month3=array3[1];
 var day3=array3[0];
 var year3=array3[2];
 var todatecomp =new Date(parseInt(year1,10),parseInt(month1,10)-1,parseInt(day1,10));
 var fromdatecom =new Date(parseInt(year2,10),parseInt(month2,10)-1,parseInt(day2,10));
 var today =new Date(parseInt(year3,10),parseInt(month3,10)-1,parseInt(day3,10));
 var difference = fromdatecom.getTime() - todatecomp.getTime();
 var difference1 = today.getTime()-todatecomp.getTime();
 if(difference1<0)
 {
 alert(" TO Date should be less or equal to Current Date!!");
 dt1.focus();
 return false;
 
 }
 if(difference>0)
 {
 alert(" From Date should be less or equal to To Date!!");
 dt2.focus();
 return false;
 
 } 
 
 return true;
 }
 </script>
<script type="text/javascript">
    if (document.layers) {
        //Capture the MouseDown event.
        document.captureEvents(Event.MOUSEDOWN);

        //Disable the OnMouseDown event handler.
        document.onmousedown = function () {
            return false;
        };
    }
    else {
        //Disable the OnMouseUp event handler.
        document.onmouseup = function (e) {
            if (e != null && e.type == "mouseup") {
                //Check the Mouse Button which is clicked.
                if (e.which == 2 || e.which == 3) {
                    //If the Button is middle or right then disable.
                    return false;
                }
            }
        };
    }

    //Disable the Context Menu event.
    document.oncontextmenu = function () {
        return false;
    };
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();};">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" >
 <table style="width:100%">
 <tr>
 <td style="height:600px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">  Attendance and Productivity Management  
 </div>
 <br />
  <input type="hidden" runat="server" id="DURATION" />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();return compareDate();" OnClick="Btnsearch_Click"  />
 <br />
 <br />
 
  <span style="background-color:#f0f0ff; text-align:left;">  &nbsp;
<span class="contentbold"> From </span>&nbsp; <input id="txtFromDate" runat="server" style="width: 100px" readonly="readonly" maxlength="10" type="text" /><a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
   &nbsp; &nbsp;  <span class="contentbold"> To</span> &nbsp; 
 <input id="txtToDate" runat="server" style="width: 100px" maxlength="10"  readonly="readonly"  type="text"/><a id="anchor2x" onclick="cal2x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 <asp:Button id="BtnProductivity" runat="server" CssClass="formbutton" OnClientClick="return FormFieldValidate();return compareDate();" Text="Show Productivity" OnClick="BtnProductivity_Click" ></asp:Button>  
      <asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px"  OnClick="ExcelImageBtn_Click" /> 
   </span> 
   <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div>
 
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridEntity" runat="server" Width="100%"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" AllowPaging="true" PageSize="20" RowStyle-HorizontalAlign="Left" OnRowDataBound="GridEntity_RowDataBound"  >
 <Columns> 
<asp:HyperLinkField DataTextField="USERID" HeaderText="User ID Attendance" DataNavigateUrlFields="USERID,USERNAME"
    DataNavigateUrlFormatString="~/HealthsprintAdmin/UserAttendance.aspx?userid={0}&username={1}" Target="UserAttendance"/>
 <asp:BoundField DataField="USERNAME" HeaderText="User Name" SortExpression="USERNAME" />
 <asp:BoundField DataField="USERROLE" HeaderText="User Role" SortExpression="USERROLE" />
 <asp:BoundField DataField="USERIDENTITYNAME" HeaderText="Entity Name" SortExpression="USERIDENTITYNAME" />
 <asp:BoundField DataField="LOGINTIME" HeaderText="First Log-In" SortExpression="LOGINTIME1" />
 <asp:BoundField DataField="LASTLOGOUTTIME" HeaderText="Last Log-Out" SortExpression="LOGOUTTIME1" />
 <asp:BoundField DataField="Duration" HeaderText="Office Duration" SortExpression="Duration" />
 <asp:HyperLinkField  HeaderText="Productivity" DataTextField="userid" DataNavigateUrlFields="userid,username,FROMDATE,TODATE"
    DataNavigateUrlFormatString="~/hr/ProdUser.aspx?userid={0}&username={1}&fromDate={2}&toDate={3}" Target="UserProd"/>
<asp:BoundField  HeaderText="#Transaction" DataField="PRODUCTIVITY" SortExpression="PRODUCTIVITY"/>
 <asp:BoundField  HeaderText="#Average"  DataField="Average" SortExpression="Average" />
 <asp:BoundField  HeaderText="Active"  DataField="Active" SortExpression="Active" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 <br />
 <br />
 </td>
 </tr>
 </table>
 
 </div>
 </form>
</body>
</html>
