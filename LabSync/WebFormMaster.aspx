<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WebFormMaster.aspx.cs" Inherits="LabSync_WebFormMaster" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Webforms Master Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=50;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 

</script>
<script type="text/javascript" language="javascript">

    function Validation() {
        var IsValid = true;
        if (IsValid && document.getElementById('<%=TxtWebform.ClientID%>').value.length < 2) {
            document.getElementById('<%=LblCategory.ClientID%>').innerHTML = '';
            alert("Please Enter Web Form Name");
            document.getElementById('<%=TxtWebform.ClientID%>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtWebform.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtWebform.ClientID%>").value, "Web Form Name");
        }
        if (IsValid && document.getElementById('<%=TxtWebformLocation.ClientID%>').value.length < 2) {
            document.getElementById('<%=LblCategory.ClientID%>').innerHTML = '';
            alert("Please Enter Web Form Location");
            document.getElementById('<%=TxtWebformLocation.ClientID%>').focus();
            return false;
        }
        else if (IsValid && document.getElementById('<%=TxtWebformLocation.ClientID%>').value.length > 2) {
            var wLoc = document.getElementById('<%=TxtWebformLocation.ClientID%>').value;
            var lastValue = wLoc.substring(wLoc.length - 1);
            if (lastValue != "/") {
                alert("Please Enter Last Letter / in Web Form Location");
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtWebformLocation.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtWebformLocation.ClientID%>").value, "Webform Location w.r.t. Root");
        }
        if (!IsValid) {
            return false;
        }
        return true;
    }

function ClearValues()
{
document.getElementById('<%=TxtWebform.ClientID%>').value="";
document.getElementById('<%=TxtWebformLocation.ClientID%>').value="";
document.getElementById('<%=BtnUpdate.ClientID%>').value="Save";
document.getElementById('<%=LblCategory.ClientID%>').innerHTML='';
document.getElementById('<%=hidUpdate.ClientID%>').value="Save";

}

function KeyValidate(eventRef)
{	
	var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
	if(keyCode == 32 || keyCode == 58 || keyCode == 59 )
	{
	return false;
	}
	else
	{
	return true;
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
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
    <table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabCategory" runat="server">
<tr class="headerContent"> 
<td style="width:30%">
 WebForm<sup>*</sup></td>
<td style="width:70%">
 Webform Location w.r.t. Root<sup>*</sup>
</td>
</tr>
<tr> 
<td  >
<asp:TextBox ID="TxtWebform" runat="server" MaxLength="200" Width="98%"></asp:TextBox> 
</td>
<td  >
<asp:TextBox ID="TxtWebformLocation" runat="server" MaxLength="500" Width="90%"></asp:TextBox> 
</td>
</tr>
<tr>
<td colspan="2"  >
<asp:Button ID="BtnUpdate" runat="server"  Text="Save" Width="80px" CssClass="formbutton"  OnClick="BtnUpdate_Click" OnClientClick="return Validation(); "/> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCancel" style="width:80px;" class="formbutton" runat="server" onclick="ClearValues()" />
<asp:HiddenField ID="hidUpdate" runat="server" Value="Save"/>
</td>
</tr>
</table>
</contenttemplate> 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVCategory" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height:400px;vertical-align:top">
<asp:UpdatePanel ID="UpdatePanel6" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblCategory" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GVCategory" runat="server" Width="100%" AllowPaging="True"  PageSize="20" OnPageIndexChanging="GVCategory_OnPageIndexChanging"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="FORMID,FORMNAME" OnSelectedIndexChanged="GVCategory_OnSelectedIndexChanged" >   
<Columns> 
<asp:BoundField DataField="FORMNAME" HeaderText="Webform" SortExpression="FORMNAME"/>
<asp:BoundField DataField="FORMLOCATION" HeaderText="Webform Location" SortExpression="FORMLOCATION"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDT1" HeaderText="Update Time" SortExpression="ENTRYDT"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
<asp:AsyncPostBackTrigger ControlID="BtnCancel" />
</Triggers>
</asp:UpdatePanel>

<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Updating...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>

<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel6">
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
</td>
</tr>
</table>
    </form>
</body>
</html>
