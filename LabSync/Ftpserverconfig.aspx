<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ftpserverconfig.aspx.cs" Inherits="LabSync_Ftpserverconfig" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Ftp Server Configuration</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css"/>
<link type="text/css" href="../Progress.css" rel="stylesheet"/>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup=$get('<%=this.pnlPopup.ClientID%>');
pnlPopup.style.display='';	
var x=400;
var y=150;
Sys.UI.DomElement.setLocation(pnlPopup,x,y);
}

function onUpdated()
{
var pnlPopup=$get('<%=this.pnlPopup.ClientID%>');
pnlPopup.style.display='none';
}

    function ValidateFields() {
        var IsValid = true;
        if (IsValid && document.getElementById('<%=ddlEntity.ClientID %>').value == "0") {
            alert("Please Select Entity");
            document.getElementById('<%=ddlEntity.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=DdlBankInfo.ClientID %>').value == "0") {
            alert("Please Select Bank Detail");
            document.getElementById('<%=DdlBankInfo.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtFTPServer.ClientID%>').value.length < 3) {
            alert("Please Enter Ftp Server Info");
            document.getElementById('<%=TxtFTPServer.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtFTPServer.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFTPServer.ClientID%>").value, "Ftp Server Info");
        }
        if (document.getElementById('<%=TxtFolderName.ClientID%>').value.length < 3) {
            alert("Please Enter Ftp Folder Name");
            document.getElementById('<%=TxtFolderName.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtFTPServer.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFTPServer.ClientID%>").value, "Ftp Folder Name");
        }
        if (IsValid && document.getElementById('<%=TxtLoginId.ClientID%>').value.length < 3) {
            alert("Please Enter Login Id");
            document.getElementById('<%=TxtLoginId.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtFTPServer.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFTPServer.ClientID%>").value, "Login Id");
        }
        if (IsValid && document.getElementById('<%=TxtPasswd.ClientID%>').value.length < 3) {
            alert("Please Enter Login Password");
            document.getElementById('<%=TxtPasswd.ClientID %>').focus();
            return false;
        }
        if (!IsValid) {
            return false;
        }
        return true;
        
    }

function SpecialChar(input1)
{
var input= document.getElementById(input1).value;
var str="<";
var str1="/>";
var str2="--";
var str3=";";
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
alert('Special Characters are not Allowed !!');
document.getElementById(input1).value="";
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
<form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<div style="width:100%" class="headerContent">Ftp Server Configuration</div>
<table style="width:100%" class="content">
<tr>
<td>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server"/>
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table style="width:100%" class="content">
<tr class="headerContent2">
<td style="width:25%">Entity Name<sup>*</sup></td>
<td style="width:25%">FTP Bank INfo <sup>*</sup></td>
<td style="width:25%">FTP Server <sup>*</sup></td>
</tr>
<tr>
<td>
<asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" Width="96%" AutoPostBack="True" OnSelectedIndexChanged="DDLEntitytype_SelectedIndexChanged"></asp:DropDownList>
</td>
<td><asp:DropDownList ID="DdlBankInfo" runat="server" CssClass="content" Width="96%"></asp:DropDownList></td>
<td><asp:TextBox ID="TxtFTPServer" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('TxtSMTPhost');"></asp:TextBox></td>
</tr>
<tr class="headerContent2">
<td>FTP Folder Name<sup>*</sup></td>
<td>FTP Login ID<sup>*</sup></td>
<td >FTP Password<sup>*</sup></td>
</tr>
<tr>
<td><asp:TextBox ID="TxtFolderName" runat="server" MaxLength="100" Width="96%" ></asp:TextBox></td>
<td><asp:TextBox ID="TxtLoginId" runat="server" MaxLength="150" Width="96%" onblur="return SpecialChar('TxtSMTPUser');"></asp:TextBox></td>
<td><asp:TextBox ID="TxtPasswd" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('TxtPasswd');" TextMode="Password"></asp:TextBox></td>
</tr>
</table>
<asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton" Width="100px"  OnClientClick="return ValidateFields();" OnClick="BtnSaveEdit_Click" />
<br/>
</contenttemplate>
<Triggers><asp:AsyncPostBackTrigger ControlID="GVHealthScheme"/></Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td style="height:300px" valign="top">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label><asp:HiddenField ID="identitycolum" runat="server"  />
<asp:GridView CssClass="content" ID="GVHealthScheme" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"  DataKeyNames="entitycode,bankcode,bankaccount,Ftppassword,id" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"  OnSelectedIndexChanged="GVHealthScheme_SelectedIndexChanged">
<Columns>
<asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name"/>
<asp:BoundField DataField="bankname" HeaderText="Bank Name" SortExpression="" />
<asp:BoundField DataField="bankaccount" HeaderText="Bakn Account" SortExpression=""/>
<asp:BoundField DataField="FTPServer" HeaderText="Ftp Server" SortExpression=""/>
<asp:BoundField DataField="ftpfolder" HeaderText="Ftp Folder Name" SortExpression=""/>
<asp:BoundField DataField="FtploginID" HeaderText="Ftp Login Id" SortExpression=""/>
<asp:BoundField DataField="Updatedby" HeaderText="Update BY" SortExpression=""/>
<asp:BoundField DataField="Updatedtime1" HeaderText="Update Time" SortExpression=""/>
<asp:CommandField ShowSelectButton="True" SelectText="Update"/>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" Font-Size="10px"/>
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="BtnSave" />
<asp:asyncPostBackTrigger ControlID="ddlEntity" />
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
<div class="header">Saving...</div>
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
