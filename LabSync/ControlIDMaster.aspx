<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ControlIDMaster.aspx.cs" Inherits="LabSync_ControlIDMaster" EnableSessionState="ReadOnly" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Control ID Webforms Master Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup =$get('<%= this.pnlPopup.ClientID %>');
pnlPopup.style.display ='';	
var x=400;
var y=50;
Sys.UI.DomElement.setLocation(pnlPopup,x,y);
}

function onUpdated(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
pnlPopup.style.display ='none';
}

</script>
<script type="text/javascript" language="javascript">
function ClearValues()
{
document.getElementById('<%=TxtControlID.ClientID %>').value="";
document.getElementById('<%=DdlControlType.ClientID %>').value="B-H";
document.getElementById('<%=DdlWebform.ClientID %>').value="Select WebForm";
document.getElementById('<%=BtnUpdate.ClientID %>').value="Save";
document.getElementById('<%=LblCategory.ClientID %>').innerHTML='';
document.getElementById('<%=hidSave.ClientID %>').value="Save";

}

    function chkSpecialChars() {
        var input = document.getElementById('<%=TxtControlID.ClientID %>').value;
        var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
        for (var i = 0; i < input.length; i++) {
            if (iChars.indexOf(input.charAt(i)) != -1) {
                alert("Please Remove Special characters And Try Again");
                document.getElementById('<%=TxtControlID.ClientID %>').focus();
                return false;
            }
        }
        return true;
    }

    function Validate() {
        if (document.getElementById('<%=TxtControlID.ClientID %>').value.length < 2) {
            alert('Please Enter Control Id');
            document.getElementById('<%=TxtControlID.ClientID %>').focus();
            document.getElementById('<%=LblCategory.ClientID %>').innerHTML = '';
            return false;
        }

        if (document.getElementById('<%=DdlWebform.ClientID %>').value == "Select WebForm") {
            alert('Please Select Web Form');
            document.getElementById('<%=DdlWebform.ClientID %>').focus();
            document.getElementById('<%=LblCategory.ClientID %>').innerHTML = '';
            return false;
        }
        if (!chkSpecialChars()) {
            return false;
        }
        var IsValid = true;
        if (IsValid && document.getElementById('<%=TxtControlID.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtControlID.ClientID%>").value, "PED Value");
        }
        var IsValid = true;
        if (IsValid && document.getElementById('<%=Txtdefault.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtdefault.ClientID%>").value, "Control Default Value");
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
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%" id="TabCategory" runat="server">
<tr class="headerContent">
<td >Control ID<sup>*</sup></td>
<td>Control Default Value<sup>*</sup></td>
<td > Control Type<sup>*</sup></td>
<td style="width:30%">Webform<sup>*</sup></td>
</tr>
<tr>
<td><asp:TextBox ID="TxtControlID" runat="server" MaxLength="200" Width="98%"></asp:TextBox></td>
<td><asp:TextBox ID="Txtdefault" runat="server" MaxLength="200" Width="98%"></asp:TextBox></td>
<td><asp:DropDownList ID="DdlControlType" runat="server" CssClass="content" style="width:97%">
<asp:ListItem Value="B-H">Button-HTML</asp:ListItem>
<asp:ListItem Value="B-N">Button-NET</asp:ListItem>
<asp:ListItem Value="D-H">Dropdown-HTML</asp:ListItem>
<asp:ListItem Value="D-N">Dropdown-NET</asp:ListItem>
<asp:ListItem Value="H-H">Hyperlink-HTML</asp:ListItem>
<asp:ListItem Value="H-N">Hyperlink-NET</asp:ListItem>
<asp:ListItem Value="I-H">Input-HTML</asp:ListItem>
<asp:ListItem Value="I-N">Input-NET</asp:ListItem>

</asp:DropDownList>
</td>
<td><asp:DropDownList ID="DdlWebform" runat="server" CssClass="content" style="width:97%"></asp:DropDownList></td>
</tr>
<tr>
<td colspan="3">
<asp:Button ID="BtnUpdate" runat="server" Text="Save" Width="80px" CssClass="formbutton" OnClick="BtnUpdate_OnClick" OnClientClick="return Validate();"/>&nbsp; &nbsp;
<input type="Button" value="Cancel" id="BtnCancel" style="width:80px;" class="formbutton" runat="server" onclick="return ClearValues();"/>
<asp:HiddenField ID="hidSave" runat="server" Value="Save"/>
</td>
</tr>
</table>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVControl"/>
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height:400px;vertical-align:top">
<asp:UpdatePanel ID="UpdatePanel6" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblCategory" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<asp:GridView CssClass="content" ID="GVControl" runat="server" Width="100%" AllowPaging="True"  PageSize="20" OnPageIndexChanging="GVControl_OnPageIndexChanging"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="CONTROLID,FORMID,CONTROLTYPE" OnSelectedIndexChanged="GVControl_OnSelectedIndexChanged" >   
<Columns> 
<asp:BoundField DataField="WEBCONTROLID" HeaderText="Control ID" SortExpression="WEBCONTROLID"/>
<asp:BoundField DataField="DEFAULTVALUE" HeaderText="Control Default Value" SortExpression="DEFAULTVALUE"/>
<asp:BoundField DataField="CONTROLTYPE" HeaderText="Control Type" SortExpression="CONTROLTYPE"/>
<asp:BoundField DataField="FORMNAME" HeaderText="Webform" SortExpression="FORMNAME"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDT1" HeaderText="Update Time" SortExpression="ENTRYDT"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
</Triggers>
</asp:UpdatePanel>
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Updating...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt=""/>
</div>
</div>
</asp:Panel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel6">
<Animations>
<OnUpdating>
<Parallel duration="0">
<ScriptAction Script="onUpdating();"/>
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<ScriptAction Script="onUpdated();"/>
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
