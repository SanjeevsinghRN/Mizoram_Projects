<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LabelTextMaster.aspx.cs" Inherits="LabSync_LabelTextMaster" EnableEventValidation="false"%>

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



function ClearValues()
{
document.getElementById('<%=DdlLabelControl.ClientID %>').options.length = 1;
document.getElementById('<%=TxtControlID.ClientID %>').value="";
document.getElementById('<%=DdlWebform.ClientID %>').disabled=false;
document.getElementById('<%=DdlLabelControl.ClientID %>').disabled=false;
document.getElementById('<%=DdlWebform.ClientID %>').value="Select WebForm";
document.getElementById('<%=DdlLabelControl.ClientID %>').value="Select Label ID";
document.getElementById('<%=BtnUpdate.ClientID %>').value="Save";
document.getElementById('<%=hidSave.ClientID %>').value="Save";

}

function Validate()
{
 var lbltext=document.getElementById('<%=TxtControlID.ClientID %>').value;
if(document.getElementById('<%=DdlWebform.ClientID %>').value=="Select WebForm")
{
alert('Please Select Web Form');
document.getElementById('<%=DdlWebform.ClientID %>').focus();
document.getElementById('<%=LblMsg.ClientID %>').innerHTML='';
return false;
}
if(document.getElementById('<%=DdlLabelControl.ClientID %>').value=="Select Label ID")
{
alert('Please Select Label ID');
document.getElementById('<%=DdlLabelControl.ClientID %>').focus();
document.getElementById('<%=LblMsg.ClientID %>').innerHTML='';
return false;
}
if(lbltext.length<3)
{
alert('Please Enter Label Text');
document.getElementById('<%=TxtControlID.ClientID %>').focus();
document.getElementById('<%=LblMsg.ClientID %>').innerHTML='';
return false;
}

 else
    {
        var str="<";
        var str1="/>";
        var str2="--";
        
        if((lbltext.indexOf(str)>=0)||(lbltext.indexOf(str1)>=0)||(lbltext.indexOf(str2)>=0))
        {
        alert('Special Characters are not Allowed');
        document.getElementById("<%=TxtControlID.ClientID%>").value="";
        return false;
        }
    }
     if (document.getElementById('<%=TxtControlID.ClientID%>').value.length > 0) {
         return chkSpecialCharsByCntrl(document.getElementById("<%=TxtControlID.ClientID%>").value, "Label Text");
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
<td style="width:33%">
 Webform<sup>*</sup>
</td>
<td style="width:33%">
 Label ID<sup>*</sup></td>
 <td >
 Label Text<sup>*</sup></td>
</tr>
<tr> 
<td>
<asp:DropDownList ID="DdlWebform" runat="server" AutoPostBack="true" CssClass="content" OnSelectedIndexChanged="DdlWebform_OnSelectedIndexChanged">
 </asp:DropDownList>
</td>
<td>
<asp:DropDownList ID="DdlLabelControl" runat="server"  CssClass="content" >
 </asp:DropDownList>
 </td>
<td>
<asp:TextBox ID="TxtControlID" runat="server" MaxLength="200" Width="98%"></asp:TextBox> 
</td>

</tr>
<tr>
<td colspan="3"  >
<asp:Button ID="BtnUpdate" runat="server"  Text="Save" Width="100px" CssClass="formbutton" OnClick="BtnUpdate_OnClick" OnClientClick="return Validate();" /> &nbsp; &nbsp; 
<input type="Button" value="Cancel" id="BtnCancel" style="width:100px;" class="formbutton" runat="server" onclick="return ClearValues();"  />
<asp:HiddenField ID="hidSave" runat="server" Value="Save"/>
</td>
</tr>
</table>
</contenttemplate> 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVControl" />
<asp:AsyncPostBackTrigger ControlID="DdlWebform" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height:400px;vertical-align:top">
<asp:UpdatePanel ID="UpdatePanel6" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
<asp:GridView CssClass="content" ID="GVControl" runat="server" Width="100%" AllowPaging="True"  PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" DataKeyNames="CONTROLID,FORMID,CONTROLIDTEXT" OnSelectedIndexChanged="GVControl_OnSelectedIndexChanged">   
<Columns> 
<asp:BoundField DataField="FORMNAME" HeaderText="Webform" SortExpression="FORMNAME"/>
<asp:BoundField DataField="WEBCONTROLID" HeaderText="Label Control ID" SortExpression="WEBCONTROLID"/>
<asp:BoundField DataField="CONTROLIDTEXT" HeaderText="Label Text" SortExpression="CONTROLIDTEXT"/>
<asp:BoundField DataField="ENTRYBY" HeaderText="Updated By" SortExpression="ENTRYBY"/>
<asp:BoundField DataField="ENTRYDT" HeaderText="Update Time" SortExpression="ENTRYDT"/>
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
<asp:AsyncPostBackTrigger ControlID="DdlWebform" />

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
