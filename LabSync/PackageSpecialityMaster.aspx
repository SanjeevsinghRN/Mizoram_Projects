<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PackageSpecialityMaster.aspx.cs" Inherits="LabSync_PackageSpecialityMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Package Speciality Master</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../jquery-1.6.min.js"></script>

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
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
 if(document.getElementById('<%=ddlEntity.ClientID%>').value=="0")
 {
 alert("Please Entity Name");
 document.getElementById('<%=ddlEntity.ClientID%>').focus();
 return false;
 }
var input=document.getElementById('<%=TxtPackageSpeciality.ClientID%>').value;
if(input.length <5)
{
    alert('Please Enter Package Speciality');
 document.getElementById("<%=TxtPackageSpeciality.ClientID%>").focus();
 return false;
}
    if (document.getElementById('<%=TxtPackageSpeciality.ClientID%>').value.length > 0) {
        return chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackageSpeciality.ClientID%>").value, "Package Speciality");
    }
return true;
} 

function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode >= 97 && keyCode <= 122)
{
return true;
}else if(keyCode == 32||keyCode == 8 || keyCode == -1 )
{
return true;
}
else if(keyCode >= 65 && keyCode <= 90)
{
return true;
} 
else if(keyCode >= 47 && keyCode <= 57 || keyCode==45 || keyCode==46)
{
return true;
}
else
{
return false;
}
}
function TextClear()
{
document.getElementById('<%=TxtPackageSpeciality.ClientID%>').value="";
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
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" /> 
<div style="width:100%; " class="headerContent">Package Speciality Master </div>
<table style="width:100%" class="content">
<tr id="TR_Payerhead"  class="contentbold" runat="server">
<td style="width:50%">
<asp:Label ID="LblEntity" runat="server" CssClass="contentbold" Width="150px">Entity<sup>*</sup></asp:Label> :
<asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged"> </asp:DropDownList>
<br />
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional" >
<contenttemplate>
<asp:Label ID="LblPckcategory" runat="server" CssClass="contentbold" Width="150px">Package Speciality<sup>*</sup></asp:Label> :
<asp:TextBox ID="TxtPackageSpeciality" runat="server" MaxLength="500" Width="40%" onblur="return KeyValidate('TxtPackageSpeciality');"></asp:TextBox>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
<asp:AsyncPostBackTrigger ControlID="GVSpeciality" /> 
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr id="TR_PayerSave"  runat="server">
<td colspan="5">
<asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click" /> &nbsp; 
<asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" OnClientClick="TextClear();" Width="120px" OnClick="BtnClear_Click" />
</td>
</tr>
<tr>
<td  style="height:300px" valign="top">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
<contenttemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GVSpeciality" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" DataKeyNames="SUBCATEGORYID" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="true" PageSize="10" OnPageIndexChanging="GVSpeciality_PageIndexChanging" OnSelectedIndexChanged="GVSpeciality_SelectedIndexChanged" >
<Columns>
<asp:BoundField DataField="SPECIALITYNAME" HeaderText="Package Speciality Name" SortExpression="SPECIALITYNAME"/>
<asp:BoundField DataField="CREATEDBY" HeaderText="Updated By" SortExpression="CREATEDBY"/>
<asp:BoundField DataField="CREATEDDATE" HeaderText="Update Time " SortExpression="CREATEDDATE"/>
<asp:CommandField ShowSelectButton="True" SelectText="Update" />
</Columns> 
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
<asp:AsyncPostBackTrigger ControlID="GVSpeciality" /> 
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
</table>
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
</form>
</body>
</html>