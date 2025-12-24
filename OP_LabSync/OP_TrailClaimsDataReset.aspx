<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_TrailClaimsDataReset.aspx.cs" Inherits="LabSync_OP_TrailClaimsDataReset" EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> Claims Data Reset Trail </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript">
 function ValidateDate()
 {
 var dt=document.getElementById('<%=txtFromDate.ClientID %>'); 
 if(dt.value.length<1)
 {
 alert('Please Enter Claims Reset Date !!');
 return false;
 }
 else if (isDate1(dt.value)==false)
 {	 
 dt.focus();
 return false;
 }
 return true
 }

 function onUpdating()
 { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';
 var x=300;
 var y=150; 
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" >
<form id="form1" defaultbutton="BtnBillTrail" runat="server"  autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>

 <div style="width:100%;" class="headerContent"> Claims Data Reset Audit Trail</div>
 <table style="width:100%; height:300px; " onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td valign="top">
 <input id="txtFromDate" runat="server" style="width: 150px" maxlength="10" type="text" enableviewstate="true" onkeypress="return false;"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> &nbsp;&nbsp;
 <asp:Button id="BtnBillTrail" runat="server" CssClass="formbutton" OnClientClick="return ValidateDate();"  Text="Show Audit Trail" OnClick="BtnBillTrail_Click" ></asp:Button>
 <br /> 
 <div>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView CssClass="content" ID="GVPrintTrail" runat="server" AllowSorting="true"  AutoGenerateColumns="False" Width="100%" 
  AllowPaging="true" PageSize="50"  OnPageIndexChanging="GVPrintTrail_PageIndexChanging" >
 <Columns> 
 <asp:HyperLinkField DataTextField="USERID" HeaderText="Reset By" SortExpression="USERID" DataNavigateUrlFields="USERID,USERNAME"
 DataNavigateUrlFormatString="OP_TrailClaimsDataResetUser.aspx?userid={0}&username={1}" Target="_blank"/>
 <asp:BoundField DataField="USERNAME" HeaderText="User Name" SortExpression="USERNAME"/>
 <asp:BoundField DataField="USERROLE" HeaderText="Role" SortExpression="USERROLE"/> 
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" SortExpression="ENTITYNAME"/>
 <asp:BoundField DataField="REFNO" HeaderText="Ref ID" SortExpression="REFNO"/>
 <asp:BoundField DataField="RESETTYPE" HeaderText="Reset Type" SortExpression="RESETTYPE"/>
 <asp:BoundField DataField="RESETDATE1" HeaderText="Reset Time" SortExpression="RESETDATE"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnBillTrail" />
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
 </div>
</td>
</tr>
</table>
</form>
</body>
</html>
