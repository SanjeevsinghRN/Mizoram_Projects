<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientDetailsMISAll.aspx.cs" Inherits="CGHS_PatientDetailsMISAll"  ValidateRequest="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> MSHCS : PreAuth Request</title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>

    <%--Date start--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />	 
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"   ></script>
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
	<script type="text/javascript" language="JavaScript">
	    $(function () {
	        $(".datepicker").datepicker({
	            onSelect: function (selectedDate) {
	                //alert(selectedDate);
	                Getdateofbirth();
	            },
	            changeMonth: true,
	            changeYear: true,
	            yearRange: "-100:+0",
	            dateFormat: 'dd/mm/yy'
	        });
	    });

	   
	   
	    function allownumbers(e) {
	        var a = e.charCode;
	        if (a == 0) { return; }
	        return ((a >= 48 && a <= 57));
	    }

	</script> 
    <%--Date end--%>

    <script type="text/javascript" language="javascript" id="Script1">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();
        var cal3x = new CalendarPopup("testdiv3");
        cal3x.showNavigationDropdowns();
        var cal4x = new CalendarPopup("testdiv4");
        cal4x.showNavigationDropdowns();

</script>
<script language="javascript" type="text/javascript">

    function ValidateDate() {
        var dt = document.getElementById('<%=txtFromDate.ClientID %>');
        var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
        if (dt.value.length > 0) {
            if (isDate1(dt.value) == false) {
                dt.focus();
                return false;
            }
            if (isDate1(dt1.value) == false) {
                dt1.focus();
                return false;
            }
            if (!date1()) {
                return false;
            }
            else {
                return true;
            }
        }
        else {
            return true;
        }
    }

    function date1() {
        if (document.getElementById('<%=txtToDate.ClientID%>').value) {
            var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
            var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
            if (compareDate(date1, date2) == false) {
                document.getElementById('<%=txtToDate.ClientID%>').value = "";
                return false;
            }
            else {
                if (!maxdate(190)) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }
    }
    function onUpdating() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
        pnlPopup.style.display = '';
        var x = 400;
        var y = 140;
        Sys.UI.DomElement.setLocation(pnlPopup, x, y);
    }
    function onUpdated() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
        pnlPopup.style.display = 'none';
    }

    function maxdate(maxval) {
        if (document.getElementById('<%=txtToDate.ClientID%>').value) {
            var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
            var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
            var array1 = date1.split("/");
            var array2 = date2.split("/");
            var month1 = array1[1];
            var day1 = array1[0];
            var year1 = array1[2];
            var month2 = array2[1];
            var day2 = array2[0];
            var year2 = array2[2];
            var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
            var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));
            var difference = to.getTime() - from.getTime();
            var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
            difference -= daysDifference * 1000 * 60 * 60 * 24;
            if (daysDifference >= parseInt(maxval, 10)) {
                alert("Difference between From Date and To Date should be less than " + maxval + " Days ");
                document.getElementById('<%=txtToDate.ClientID%>').value = "";
                return false;
            }
            else {
                return true;
            }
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="100%" style="text-align:left;" class="content">
<tr style="width:100%">
 
 
<td  colspan="4" class="gridheader">
No of Patient Admitted and Discharged Mis</td>
</tr> 

<tr>
<td class="contentField" style="width: 25%">&nbsp;</td>
<td style="width: 25%">
    &nbsp;</td>
<td class="contentField" style="width: 25%">&nbsp;</td>
<td style="width: 25%">
    &nbsp;</td>
</tr>

<tr >
<td class="contentField">Search From</td>
<td>
    <input id="txtFromDate" runat="server" style="width: 120px" type="text" enableviewstate="true" readonly="readonly" maxlength="10" />
<a id="anchor3x" onclick="cal3x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv3" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' />
</td>
<td class="contentField">To</td>
<td>
    <input id="txtToDate" runat="server" style="width: 120px" type="text" enableviewstate="true" readonly="readonly" maxlength="10" />
<a id="anchor4x" onclick="cal4x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv4" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' /></td>
</tr>

<tr>
<td class="contentField">&nbsp;</td>
<td>
    &nbsp;</td>
<td class="contentField">&nbsp;</td>
<td>
    &nbsp;</td>
</tr>
 

 
<tr  >
<td class="contentField">&nbsp;</td>
<td colspan="2">
<asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="formbutton" OnClientClick="return ValidateDate();"  Width="125px"  OnClick="BTNGenerateMIS_Click" /> 
<asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px"   Text="Expanded MIS" OnClick="Expandmis_Click"></asp:Button> 
<asp:Button id="btnBack" runat="server" CssClass="formbutton" Width="125px"   Text="Back" OnClick="btnBack_Click"></asp:Button> 
    </td>
<td>
    &nbsp;</td>
</tr>

 
</table>
 
 
<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
<br />
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
    <asp:GridView ID="dgrdsearch" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CaptionAlign="Left" CssClass="content" DataKeyNames="ENTRY_DATE" DataSourceID="ObjectDataSource1" HorizontalAlign="Left" OnPageIndexChanging="dgrdsearch_PageIndexChanging" PageSize="10" Width="100%">
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>
                    Sr No.
                </HeaderTemplate>
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:HyperLinkField DataTextField="ENTRY_DATE" HeaderText="Entry Date" SortExpression="ENTRY_DATE" />
            <asp:HyperLinkField DataTextField="HID" HeaderText="History Id" SortExpression="HID" />
            <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME" />
            <asp:BoundField DataField="IPADMITTED" HeaderText="No of IP Patients Admitted" SortExpression="IPADMITTED" />
            <asp:BoundField DataField="IPDISCHARGED" HeaderText="No of IP Patients Discharged" SortExpression="IPDISCHARGED" />
            <asp:BoundField DataField="OPADMITTED" HeaderText="No of OP Patients Admitted" SortExpression="OPADMITTED" />
            <asp:BoundField DataField="OPDISCHARGED" HeaderText="No of OP Patients Discharged" SortExpression="OPDISCHARGED" />
            <asp:BoundField DataField="SUBMIT_BY" HeaderText="Submitted by" SortExpression="SUBMIT_BY" />
            <asp:BoundField DataField="SUBMIT_DATE" HeaderText="Submitted Date" SortExpression="aging" />
        </Columns>
        <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
        <AlternatingRowStyle BackColor="GhostWhite" />
    </asp:GridView>
<br />
</contenttemplate>
<Triggers>
<%--<asp:asyncPostBackTrigger ControlID="DdlProvider" /> --%>
<asp:PostBackTrigger ControlID="BTNGenerateMIS" />
 
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
<div class="header">Saving...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
