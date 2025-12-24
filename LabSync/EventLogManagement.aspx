<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EventLogManagement.aspx.cs" Inherits="LabSync_EventLogManagement"  EnableSessionState="ReadOnly" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Event Log Management </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
function Validatesearch()
{
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length < 3) {
        alert("Please enter search input of atleast 3 characters");
    }
    //return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
        return chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search");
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

  <table style="width:100%; text-align:center">
  <tr >
  <td style="height:500px; vertical-align:top"> 
  <div style="width:100%;" class="headerContent">Event Log Management </div>
  <div style="height:15px"></div>
  <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
  <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
<div style="height:15px"></div>
<asp:Button ID="BtnApplication" runat="server" Text="Application" CssClass="formbutton" OnClick="BtnApplication_Click"  />&nbsp;
<asp:Button ID="BtnSystem" runat="server" Text="System" CssClass="formbutton" OnClick="BtnSystem_Click"  />&nbsp;
<asp:Button ID="BtnWarn" runat="server" Text="Warning" CssClass="formbutton" OnClick="BtnWarn_Click"  />
 <asp:Button ID="BtnError" runat="server" Text="Error" CssClass="formbutton" OnClick="BtnError_Click"   />
 <br /> 
 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GridMember" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="5" DataKeyNames="EventTransID" OnPageIndexChanging="GridMember_OnPageIndexChanging" OnSorting="GridMember_OnSorting" >
 <Columns>
 <asp:BoundField DataField="EventTransID" HeaderText="Event Trans ID"  SortExpression="EventTransID" Visible="false"/> 
 <asp:BoundField DataField="EventLogType" HeaderText="Event Log Type"  SortExpression="EventLogType" /> 
 <asp:BoundField DataField="EventType" HeaderText="Event Type" SortExpression="EventType" />
 <asp:BoundField DataField="EventTime" HeaderText="Event Time" SortExpression="EventTime" />
 <asp:BoundField DataField="Location1" HeaderText="Location" SortExpression="Location1" />
 <asp:BoundField DataField="Source1" HeaderText="Source" SortExpression="Source1" />
 <asp:BoundField DataField="Category1" HeaderText="Category" SortExpression="Category1" />
 <asp:BoundField DataField="EventID" HeaderText="Event ID" SortExpression="EventID" />
 <asp:BoundField DataField="User1" HeaderText="User" SortExpression="User1" />
 <asp:BoundField DataField="Computer" HeaderText="Computer" SortExpression="Computer" />
 <asp:BoundField DataField="Message" HeaderText="Message" SortExpression="Message" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="GridMember" /> 
 <asp:asyncPostBackTrigger ControlID="Btnsearch" />   
 <asp:asyncPostBackTrigger ControlID="BtnSystem" />
 <asp:asyncPostBackTrigger ControlID="BtnApplication" />   
 <asp:asyncPostBackTrigger ControlID="BtnWarn" />
 <asp:asyncPostBackTrigger ControlID="BtnError" />
 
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
