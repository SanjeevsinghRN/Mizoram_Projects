<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MISDownloadTrail.aspx.cs" Inherits="HealthsprintAdmin_DownloadMISTrail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
 
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> MSHCS : MIS Download Trail </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript">
 function ValidateDate()
 {
     if (document.getElementById('<%=txtFromDate.ClientID %>').value.length < 3) {
        alert("Please select the date");
        document.getElementById('<%=txtFromDate.ClientID %>').focus();
         return false;
     }

  var dt=document.getElementById('<%=txtFromDate.ClientID %>'); 
 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {	 
     dt.focus();
	 return false;
 } 
 }
 return true
 }

 function onUpdating()
 { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';
 var x=400;
 var y=130; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() 
 { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 
</script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>

<script type="text/javascript" language="JavaScript" id="jscal1x">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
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

<table style="width:100%;"  class="content">
<tr><td style="height:600px;vertical-align:top;">
 <div style="width:100%;" class="headerContent"> MIS Download Trail</div>
 <input id="txtFromDate" runat="server" style="width: 150px" maxlength="10" readonly="readonly" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> &nbsp;
 
 <asp:Button id="BtnMISTrail" runat="server" CssClass="formbutton" OnClientClick="return ValidateDate()" Text="Show MIS Download Trail" OnClick="BtnMISTrail_Click" ></asp:Button>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="msgLB" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
     <br>
     <br></br>
     <asp:GridView ID="GridView1" runat="server" AllowPaging="true" AllowSorting="true" AutoGenerateColumns="False" CssClass="content" EnableViewState="false" OnRowDataBound="GridView1_RowDataBound" PageSize="10" Width="100%">
         <Columns>
             <asp:HyperLinkField DataNavigateUrlFields="userid,username" DataNavigateUrlFormatString="UserMISTrail.aspx?userid={0}&amp;username={1}" DataTextField="userid" HeaderText="User ID" Target="_blank" />
             <asp:BoundField DataField="USERNAME" HeaderText="User Name" SortExpression="USERNAME" />
             <asp:BoundField DataField="USERROLE" HeaderText="Role" SortExpression="USERROLE" />
             <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME" />
             <asp:BoundField DataField="DOWNLOADTIME" HeaderText="MIS Download Time" SortExpression="DOWNLOADTIME" />
             <asp:BoundField DataField="REQTYPE" HeaderText="Request Type" SortExpression="REQTYPE" />
             <asp:BoundField DataField="STATUS" HeaderText="Status" SortExpression="STATUS" />
             <asp:BoundField DataField="PROVIDER" HeaderText="Hospital" SortExpression="PROVIDER" />
             <asp:BoundField DataField="PAYER" HeaderText="Payer" SortExpression="PAYER" />
             <asp:BoundField DataField="TIMEFROM" HeaderText="From Date" SortExpression="TIMEFROM" />
             <asp:BoundField DataField="TIMETO" HeaderText="To Date" SortExpression="TIMETO" />
         </Columns>
         <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
         <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
     </asp:GridView>
</br>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnMISTrail" />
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
 </td></tr></table>

</form>
</body>
</html>
