<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EnablePayerValidatorRole.aspx.cs" Inherits="LabSync_EnablePayerValidatorRole"  EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Branch Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 
 <table style="width:100%;" >
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent">Payer Validator Role Management </div>
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridAff" /> 
 </Triggers>
 </asp:UpdatePanel>

<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel2">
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
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"   OnRowDataBound="GridAff_OnRowDataBound" OnSelectedIndexChanged="GridAff_SelectedIndexChanged" OnRowCommand="GridAff_RowCommand" >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name">
 </asp:BoundField>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code"> 
 </asp:BoundField>
 <asp:TemplateField HeaderText="Status" Visible="false">
 <ItemTemplate>
 <asp:Label ID="Lblstatus" runat="server" Text='<%# Eval("VSTATUS") %>'></asp:Label>
 </ItemTemplate>
  </asp:TemplateField>
 
 <asp:CommandField ShowSelectButton="True"  SelectText="Enable" HeaderText="Update" />
 <asp:TemplateField HeaderText="Billing Validation Mandatory"> 
 <ItemTemplate>
 <asp:Label ID="Lblstatus1" runat="server" Text='<%# Eval("CL_BILL_VSTATUS") %>' Visible="false"></asp:Label>
 <asp:LinkButton ID="Lblbillstatus" runat="server" CommandName="Bill_Enable" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField HeaderText="User Zone Affiliation"> 
 <ItemTemplate>
 <asp:Label ID="Lblstatus2" runat="server" Text='<%# Eval("USERZONEAFF") %>' Visible="false"></asp:Label>
 <asp:LinkButton ID="LblUserZoneAffiliation" runat="server" CommandName="UserZone_Enable"  ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 </asp:UpdatePanel>
 
 <div style="height:100px">
 </div>
 </td>
 </tr>
 </table> 
 </form>
</body>
</html>
