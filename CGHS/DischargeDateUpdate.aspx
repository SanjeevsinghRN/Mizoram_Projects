<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DischargeDateUpdate.aspx.cs" Inherits="CGHS_DischargeDateUpdate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>Update Discharge Date</title>
 <link rel="stylesheet" href="../Style.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" src="../HISClientValidate.js"> </script>
 <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
 </script>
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
 
function  ValidateDate()
{
   dt= document.getElementById('<%=txtDischargeDate.ClientID %>');
   if(dt.value.length < 10)
    {
    alert("Please Enter valid Discharge date");
    document.getElementById("<%=txtDischargeDate.ClientID%>").focus();
    return false;
    }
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
<body ondragstart="return false" draggable="false">
 <form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" cellspacing="0">
 <tr>
 <td colspan="2" class="headerContent1">Ref ID: <asp:Label ID="LBLRefId" runat="server" ></asp:Label></td>
 <td colspan="2" class="headerContent1">Patient Name: <asp:Label ID="LBLPatientName" runat="server"></asp:Label></td>
 </tr>
 <tr id="tr_DDate" runat="server">
 <td class="contentField" style="width:25%" >Discharge Date<sup>*</sup></td>
 <td colspan="2">
 <input style="WIDTH: 100px" id="txtDischargeDate" type="text" readonly="readonly" maxlength="10" runat="server" enableviewstate="true" />
 <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtDischargeDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></a> <div style="VISIBILITY: hidden; POSITION: absolute; BACKGROUND-COLOR: #f8f8ff" id="testdiv2" ondeactivate="date1()"></div>
  </td>
 <td><asp:Button ID="BtnUpdateDate" style="width:140px;" runat="server" Text="Update" CssClass="formbutton" OnClick="BtnUpdateDate_update" /></td> 
 </tr>
 <tr>
 <td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="GV_Updatedate" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
<Columns> 
<asp:BoundField DataField="HID" HeaderText="HID"/>
<asp:BoundField DataField="DISCHARGE_DATE" HeaderText="Discharge Date" />
<asp:BoundField DataField="CREATED_BY" HeaderText="Created By" />
<asp:BoundField DataField="CREATED_ON" HeaderText="Created On" />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnUpdateDate" /> 
 <asp:AsyncPostBackTrigger ControlID="GV_Updatedate" /> 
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
 </td>
 </tr>
 </table>
 </form>
</body>
</html>
