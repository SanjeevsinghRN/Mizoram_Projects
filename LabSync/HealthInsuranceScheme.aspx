<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthInsuranceScheme.aspx.cs" Inherits="LabSync_HealthInsuranceScheme" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Health Insurance Scheme</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
 <script type="text/javascript" language="javascript" id="jscal1x">
     var cal1x = new CalendarPopup("testdiv1");
     var cal2x = new CalendarPopup("testdiv2");
     cal2x.showNavigationDropdowns();
 </script>
 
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
if(document.getElementById('<%=txtToDate.ClientID%>').value.length>9)
{ 
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 
if(!compareDate(date1,date2))
{
document.getElementById('<%=txtToDate.ClientID%>').value="";
document.getElementById('<%=txtToDate.ClientID%>').focus();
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
    function FormFieldValidate() {
        if (document.getElementById('<%=DdlPayer.ClientID%>').value == "0") {
            alert('Please Select Payer');
            document.getElementById('<%=DdlPayer.ClientID%>').focus();
            return false;
        }
        if (document.getElementById('<%=DdlPolicy.ClientID%>').value == "0") {
            alert('Please Select a Health Scheme');
            document.getElementById("<%=DdlPolicy.ClientID%>").focus();
            return false;
        }

        if (document.getElementById('<%=txtFromDate.ClientID%>').value.length < 10) {
            alert('Please Select From Date');
            document.getElementById("<%=txtFromDate.ClientID%>").focus();
            return false;
        }
        if (document.getElementById('<%=txtToDate.ClientID%>').value.length < 10) {
            alert('Please Select To Date');
            document.getElementById("<%=txtToDate.ClientID%>").focus();
            return false;
        }
        if (!ValidateDate()) {
            return false;
        }
        var IsValid = true;
        if (document.getElementById('<%=TxtGroupPolicyNo.ClientID%>').value.length < 1) {
            alert('Please Enter Group Policy No');
            document.getElementById("<%=TxtGroupPolicyNo.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtGroupPolicyNo.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtGroupPolicyNo.ClientID%>").value, "Group Policy No");
        }
        if (IsValid && document.getElementById('<%=TxtSum.ClientID%>').value.length < 1) {
            alert('Please Enter Sum Assured');
            document.getElementById("<%=TxtSum.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtSum.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=TxtSum.ClientID%>").value, "Sum Assured'");
        }
        //if(document.getElementById('<%=DdlState.ClientID%>').value=="Select State")
        //{
        // alert('Please Select State !!');
        // document.getElementById("<%=DdlState.ClientID%>").focus();
        // return false;
        //}
        if (IsValid && document.getElementById('<%=TxtBufAmount.ClientID%>').value.length < 1) {
            alert('Please Enter Buffer Coverage/Family');
            document.getElementById("<%=TxtBufAmount.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtBufAmount.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=TxtBufAmount.ClientID%>").value, "Buffer Coverage/Family'");
        }
        if (IsValid && document.getElementById('<%=TxtRemark.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRemark.ClientID%>").value, "Remark'");
        }
        if (!IsValid) {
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" onmouseover="parent.resizeCaller();"><tr> <td> 
<div style="width:100%; " class="headerContent">Payer Health Schemes  Information </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent">
<td style="width:25%"> Payer<sup>*</sup></td>
<td style="width:25%"> Scheme Name <sup>*</sup></td>
<td style="width:25%"> Duration: From<sup>*</sup> </td>
<td style="width:25%"> To Date<sup>*</sup> </td>
 </tr>
 <tr>
 <td><asp:DropDownList ID="DdlPayer" runat="server" CssClass="content" Width="98%" OnSelectedIndexChanged="DdlPayer_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
 <td>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:DropDownList ID="DdlPolicy" runat="server" CssClass="content" Width="98%" ></asp:DropDownList>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="DdlPayer" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 <td><input id="txtFromDate" runat="server" style="width: 80px" maxlength="10" readonly="readonly" type="text" enableviewstate="true"/><a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
</td>
<td><input id="txtToDate" runat="server" style="width: 80px" type="text" readonly="readonly" enableviewstate="true" maxlength="10" /><a id="anchor2x" onclick="cal2x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
</td>
</tr>
<tr class="headerContent">
<td> Group Policy No<sup>*</sup> </td>
<td> Sum Assured<sup>*</sup></td>
<td> Buffer Coverage/Family <sup>*</sup></td>
<td style="width:12%"> State</td>
</tr>
 <tr>
 <td><asp:TextBox ID="TxtGroupPolicyNo" runat="server" MaxLength="20"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtSum" runat="server" MaxLength="10"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtBufAmount" runat="server" MaxLength="10"></asp:TextBox></td>
 <td><asp:DropDownList ID="DdlState" runat="server" CssClass="content" Width="98%" ></asp:DropDownList></td>
 </tr>
 <tr class="headerContent">
 <td colspan="2">Remarks</td>
 <td colspan="2"></td>
 </tr>
  <tr>
 <td colspan="2"><asp:TextBox ID="TxtRemark" runat="server" MaxLength="500" Width="95%" TextMode="MultiLine"></asp:TextBox></td>
 <td colspan="2"></td>
 </tr>
 <tr>
 <td colspan="4" style="height:150px" valign="top">
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb"  Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click" /> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb"  Width="120px" OnClick="BtnClear_Click" />

<br />
<br />

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVHealthScheme" runat="server" Width="100%" AutoGenerateColumns="False"  DataKeyNames="ENTITYCODE,SCHEMEID,UID"  
 HorizontalAlign="Left" OnSelectedIndexChanged="GVHealthScheme_OnSelectedIndexChanged" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" AllowSorting="true">
 <Columns>
 <asp:BoundField DataField="tpaname" HeaderText="Payer"/>
 <asp:BoundField DataField="HEALTHSCHEME" HeaderText="Scheme Name" />
 <asp:BoundField DataField="FROMDATE" HeaderText="Duration: From" />
 <asp:BoundField DataField="TODATE" HeaderText="To Date"/>
 <asp:BoundField DataField="GROUP_POLICYNO" HeaderText="Group Policy No"/>
 <asp:BoundField DataField="SUM_ASSURED1" HeaderText="Sum Assured" />
 <asp:BoundField DataField="BUFFER_COVERAGE_FAMILY2" HeaderText="Buffer Coverage/Family" />
 <asp:BoundField DataField="State" HeaderText="State" />
 <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
 <asp:BoundField DataField="UPDATEBY" HeaderText="Updated By" />
 <asp:BoundField DataField="UPDATEON" HeaderText="Update Time " />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>

 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:asyncPostBackTrigger ControlID="GVHealthScheme" /> 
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
</td></tr></table>
    </form>
</body>
</html>
