<%@ Page Language="C#" AutoEventWireup="true" EnableSessionState="ReadOnly" ValidateRequest="false" CodeFile="SMSEmailFooterMsg.aspx.cs" Inherits="LabSync_SMSEmailFooterMsg" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Manage Provider SMS and Email Message </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" href="../Progress.css" type="text/css" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script language="javascript" type="text/javascript">

function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=300;
var y=200; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 

    function ValidateFiles() {
        var IsValid = true;
        if (document.getElementById("<%=LblEntityname.ClientID%>").innerHTML.length < 3) {
            alert("Please Select One Entity");
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtSMS.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSMS.ClientID%>").value, "SMS Content");
        }
        if (IsValid && document.getElementById('<%=TxtEmail.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtEmail.ClientID%>").value, "Email Content");
        }

        if (!IsValid) {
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Manage Entity's SMS and Email Message
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;"> 
 <tr>
 <td style="width:25%" class="contentbold">
 Entity Name</td>
 <td style="width:75%" >
 <asp:Label ID="LblEntityname" CssClass="bluecontentbold" runat="server"></asp:Label>
 <input type="hidden" id="HidEntityCode" runat="server" />
 <input type="hidden" id="HidOperation" runat="server" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 SMS Content</td>
 <td >
 <asp:TextBox ID="TxtSMS" runat="server" Width="80%" MaxLength="100"></asp:TextBox> 
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Email Content</td>
 <td >
 <asp:TextBox ID="TxtEmail" runat="server" Width="80%" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 
 <tr>
 <td colspan="2"> 
 <asp:Button ID="BTNUpdate" runat="server" Text="Update" OnClick="BTNUpdate_OnClick" Width="100px" CssClass="formbutton" OnClientClick="return ValidateFiles();" />
 </td>
 </tr>
 </table> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVFooter" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView CssClass="content" ID="GVFooter" runat="server" Width="100%" AllowPaging="true" PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" OnPageIndexChanging="GVFooter_OnPageIndexChanging" 
 OnSelectedIndexChanged="GVFooter_OnSelectedIndexChanged" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="ENTITYCODE,OPERATION">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="SMSFOOTER" HeaderText="SMS Content">
 </asp:BoundField>
 <asp:BoundField DataField="EMAILFOOTER" HeaderText="Email Content" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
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
 </td>
 </tr>
 </table>
 
 </form>
</body>
</html>
