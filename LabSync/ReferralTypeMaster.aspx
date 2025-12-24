<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReferralTypeMaster.aspx.cs" Inherits="LabSync_ReferralTypeMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>HealthCamp Referral Type Master</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css"/>
<link type="text/css" href="../Progress.css" rel="stylesheet"/>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup =$get('<%= this.pnlPopup.ClientID %>');
pnlPopup.style.display='';	
var x=400;
var y=100;
Sys.UI.DomElement.setLocation(pnlPopup,x,y);
}
function onUpdated(){
var pnlPopup=$get('<%= this.pnlPopup.ClientID %>');
pnlPopup.style.display ='none';
}

    function FormFieldValidate() {
        var IsValid = true;
        if (IsValid && document.getElementById('<%=ddlEntity.ClientID%>').value == "0") {
            alert("Please Select Entity Type");
            document.getElementById("<%=ddlEntity.ClientID%>").focus();
            return false;
        }
        var input = document.getElementById('<%=txtReferralType.ClientID%>').value;
        if (input.length < 3) {
            alert('Please Enter Referral Type');
            document.getElementById("<%=txtReferralType.ClientID%>").value = "";
            document.getElementById("<%=txtReferralType.ClientID%>").focus();
            return false;
        }
        else {
            var str = "<";
            var str1 = "/>";
            var str2 = "--";
            var str3 = ";";
            if ((input.indexOf(str) >= 0) || (input.indexOf(str1) >= 0) || (input.indexOf(str2) >= 0) || (input.indexOf(str3) >= 0)) {
                alert('Special Characters are not Allowed');
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=txtReferralType.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferralType.ClientID%>").value, "Referral Type");
        }
        if (!IsValid) {
            return false;
        }
        return true;
    }

function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert("Please Remove Special characters And Try Again.");
document.getElementById(txtbx).value="";
document.getElementById(txtbx).focus();
return false;
}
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
<form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<table style="width:100%">
<tr>
<td> 
<div style="width:100%;" class="headerContent">Referral Type Master</div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate> 
<table style="width:100%" class="content">
<tr>
<td>
<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="150px">Entity<sup>*</sup></asp:Label> :
 <asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged"> </asp:DropDownList>
 <br />
 <asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="150px">Referral Type<sup>*</sup></asp:Label> :
<asp:TextBox ID="txtReferralType" runat="server" MaxLength="100" Width="48%" onblur=" return chkSpecialChars('txtReferralType');"></asp:TextBox></td>
</tr>
<tr>
<td >
<asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click"/>&nbsp;
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" Width="120px" OnClick="BtnClear_Click" />
</td>
</tr>
<tr>
<td style="height:300px" valign="top">
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server"/>
<asp:GridView CssClass="content" ID="GVReferralType" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 DataKeyNames="REFERRAL_TYPE_ID" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="10" 
OnSelectedIndexChanged="GVReferralType_SelectedIndexChanged">
<Columns>
<asp:BoundField DataField="REFERRAL_TYPE" HeaderText="Referral Type" SortExpression="REFERRAL_TYPE"/>
<asp:BoundField DataField="CREATED_BY" HeaderText="Updated By" SortExpression="CREATED_BY"/>
<asp:BoundField DataField="CREATED_ON" HeaderText="Update Time" SortExpression="CREATED_ON"/>
<asp:CommandField ShowSelectButton="True" SelectText="Update"/>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>
</td>
</tr>
</table>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate"/>
<asp:AsyncPostBackTrigger ControlID="GVReferralType"/>
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Processing...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt=""/>
</div>
</div>
</asp:Panel>
</td>
</tr>
</table>
</form>
</body>
</html>
