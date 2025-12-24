<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Email_SMSConfig.aspx.cs" Inherits="hr_EmailConfig" ValidateRequest="false" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Email and Mobile  Management MIS </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
 pnlPopup.style.display = '';	 
 
 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 

    function ValidateFields() {
        var IsValid = true;
        if (IsValid && document.getElementById('<%=TxtMailAs.ClientID %>').value < 3) {
            alert("Please Enter Mail Sent As");
            document.getElementById('<%=TxtMailAs.ClientID %>').focus();
            return false;
        }
        if (IsValid && !ValidateEmail(document.getElementById('<%=TxtMailAs.ClientID %>'))) {
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtMailAs.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtMailAs.ClientID%>').value);
        }
        if (IsValid && document.getElementById('<%=TxtSMTPhost.ClientID %>').value < 3) {
            alert("Please Enter SMTP Host");
            document.getElementById('<%=TxtSMTPhost.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtSMTPhost.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSMTPhost.ClientID%>").value, "SMTP Host");
        }
        if (IsValid && document.getElementById('<%=TxtPort.ClientID %>').value < 1) {
            alert("Please Enter SMTP Port");
            document.getElementById('<%=TxtPort.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtPort.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=TxtPort.ClientID%>").value, "SMTP Port");
        }

        if (IsValid && document.getElementById('<%=TxtSMTPUser.ClientID %>').value < 3) {
            alert("Please Enter SMTP User");
            document.getElementById('<%=TxtSMTPUser.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtSMTPUser.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtSMTPUser.ClientID%>').value);
        }
        if (IsValid && !ValidateEmail(document.getElementById('<%=TxtSMTPUser.ClientID %>'))) {
            return false;
        }

        if (IsValid && document.getElementById('<%=TxtPasswd.ClientID %>').value < 3) {
            alert("Please Enter SMTP Password");
            document.getElementById('<%=TxtPasswd.ClientID %>').focus();
            return false;
        }

        if (IsValid && document.getElementById('<%=TxtTestmail.ClientID %>').value < 3) {
            alert("Please Enter Test Mail ID");
            document.getElementById('<%=TxtTestmail.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtTestmail.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtTestmail.ClientID%>').value);
        }
        if (!ValidateEmail(document.getElementById('<%=TxtTestmail.ClientID %>'))) {
            return false;
        }

        if (IsValid && document.getElementById('<%=TxtIT.ClientID %>').value < 3) {
            alert("Please Enter IT Admin Email");
            document.getElementById('<%=TxtIT.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtIT.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtIT.ClientID%>').value);
        }
        if (!ValidateEmail(document.getElementById('<%=TxtIT.ClientID %>'))) {
            return false;
        }

        if (IsValid && document.getElementById('<%=TxtSMSId.ClientID %>').value < 3) {
            alert("Please Enter SMS Sender Id");
            document.getElementById('<%=TxtSMSId.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtSMSId.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSMSId.ClientID%>").value, "SMS Sender Id");
        }



        if (IsValid && document.getElementById('<%=Txtsmshost.ClientID %>').value < 3) {
            alert("Please Enter SMS Host");
            document.getElementById('<%=Txtsmshost.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=Txtsmshost.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtsmshost.ClientID%>").value, "SMTP Host");
        }
        if (IsValid && document.getElementById('<%=Txtsmsport.ClientID %>').value < 3) {
            alert("Please Enter SMS Port");
            document.getElementById('<%=Txtsmsport.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=Txtsmsport.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=Txtsmsport.ClientID%>").value, "SMS Port");
        }
        if (IsValid && document.getElementById('<%=Txtsmsademail.ClientID %>').value < 3) {
            alert("Please Enter Admin Email");
            document.getElementById('<%=Txtsmsademail.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=Txtsmsademail.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=Txtsmsademail.ClientID%>').value);
        }
        if (!ValidateEmail(document.getElementById('<%=Txtsmsademail.ClientID %>'))) {
            return false;
        }

        if (IsValid && document.getElementById('<%=txtsmsuserid.ClientID %>').value < 3) {
            alert("Please Enter SMS User ID");
            document.getElementById('<%=txtsmsuserid.ClientID %>').focus();
            return false;
        }

        if (IsValid && document.getElementById('<%=txtsmsuserid.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtsmsuserid.ClientID%>").value, "SMS User Id");
        }
        if (IsValid && document.getElementById('<%=txtsmspassword.ClientID %>').value < 3) {
            alert("Please Enter SMS Password");
            document.getElementById('<%=txtsmspassword.ClientID %>').focus();
            return false;
        }

        if (IsValid && document.getElementById('<%=txtsmstestmobile.ClientID %>').value.length != 10) {
            alert("Please Enter Valid Mobile No");
            document.getElementById('<%=txtsmstestmobile.ClientID %>').focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=txtsmstestmobile.ClientID%>').value.length > 0) {
            IsValid = isNumeric(document.getElementById("<%=txtsmstestmobile.ClientID%>").value, "Mobile No");
        }
        if (!IsValid) {
            return false;
        }
        InvisibleBtnSave();

    }

function ValidateEmail(Obj)
{
if(!echeck(Obj.value))
{
    Obj.focus();
    //Obj.select();
    return false;
}
else
{
return true;
}
}
function InvisibleBtnSave()
{
document.getElementById("<%=BtnSave.ClientID %>").style.display='none'; 
document.getElementById("<%=BtnSaveEmail.ClientID %>").style.display='none'; 
document.getElementById("<%=BtnSaveSMS.ClientID %>").style.display='none'; 
setTimeout("ShowSubmit1Button();",30000);
 return true; 
}

function ShowSubmit1Button() 
{
document.getElementById("<%=BtnSave.ClientID %>").style.display='';
document.getElementById("<%=BtnSaveEmail.ClientID %>").style.display='';
document.getElementById("<%=BtnSaveSMS.ClientID %>").style.display='';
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
<div style="width:100%" class="headerContent">Email/SMS Alert Configuration</div>
<table style="width:100%"  class="content"> 
<tr>
<td>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />

<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%"  class="content"> 
 <tr class="headerContent2">
 <td style="width:25%">Platform Code<sup>*</sup></td>
 <td style="width:25%">Mail Sent As(Email Id)<sup>*</sup></td>
 <td style="width:25%">SMTP Host<sup>*</sup></td>
 <td style="width:25%">SMTP Port<sup>*</sup></td>
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="DdlDocCat" runat="server" CssClass="content" Width="96%">
 </asp:DropDownList>
 </td>
 <td>
     <asp:TextBox ID="TxtMailAs" runat="server" MaxLength="150" Width="96%" ></asp:TextBox></td>
 <td><asp:TextBox ID="TxtSMTPhost" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('TxtSMTPhost');"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtPort" runat="server" MaxLength="10" onblur="return SpecialChar('TxtPort');"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td>SMTP User (Email Id)<sup>*</sup></td>
 <td>SMTP Password<sup>*</sup></td>
 <td>Test Email Address<sup>*</sup></td>
 <td>IT Admin Email<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtSMTPUser" runat="server" MaxLength="150" Width="96%" onblur="return SpecialChar('TxtSMTPUser');"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtPasswd" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('TxtPasswd');" TextMode="Password"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtTestmail" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
  <td><asp:TextBox ID="TxtIT" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr  class="headerContent2">
 <td>SMS Sender Id<sup>*</sup></td>
 <td>SMS Host IP/ Web Link<sup>*</sup></td>
 <td>Host Port<sup>*</sup></td>
 <td>SMS Admin Email<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtSMSId" runat="server" MaxLength="8" onblur="return SpecialChar('TxtSMSId');"></asp:TextBox></td>   
   <td><asp:TextBox ID="Txtsmshost" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('Txtsmshost');"></asp:TextBox></td>
  <td><asp:TextBox ID="Txtsmsport" runat="server" MaxLength="10" Width="96%" onblur="return SpecialChar('Txtsmsport');"></asp:TextBox></td>
  <td><asp:TextBox ID="Txtsmsademail" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="headerContent2">
 <td>SMS User Id<sup>*</sup></td>
 <td>SMS Password<sup>*</sup></td>
 <td>SMS Test Mobile No.<sup>*</sup></td>
 <td></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="txtsmsuserid" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('txtsmsuserid');"></asp:TextBox></td>
 <td><asp:TextBox ID="txtsmspassword" runat="server" MaxLength="100" Width="96%" onblur="return SpecialChar('txtsmspassword');" TextMode="Password"></asp:TextBox></td>
 <td><asp:TextBox ID="txtsmstestmobile" runat="server" MaxLength="15" Width="96%" onblur="return SpecialChar('txtsmstestmobile');"></asp:TextBox></td>
  <td>
  </td>
 </tr>
 </table>
 <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton" Width="100px" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" />
<asp:Button ID="BtnSaveEmail" runat="server" Text="Update Email" CssClass="formbutton" Width="100px" OnClientClick="return ValidateFields();" OnClick="BtnSaveEmail_Click" Visible="false"/>
<asp:Button ID="BtnSaveSMS" runat="server" Text="Update SMS" CssClass="formbutton" Width="100px" OnClientClick="return ValidateFields();" OnClick="BtnSaveSMS_Click" Visible="false"/>

<br />
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="GVHealthScheme" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
</tr>
 <tr>
 <td style="height:300px" valign="top">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVHealthScheme" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"  DataKeyNames="ENTITYCODE,PLATFORMCODE,SMTPPASS,TESTMAIL,ITEMAIL,SMSADMINEMAIL,TESTMOBILE,SMSPASS"
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnSelectedIndexChanged="GVHealthScheme_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code"  visible="false"/>
 <asp:BoundField DataField="PLATFORMCODE" HeaderText="PLATFORM"/>
 <asp:BoundField DataField="ESENTAS" HeaderText="Mail Sent As" />
 <asp:BoundField DataField="SMTPHOST" HeaderText="SMTP Host" />
 <asp:BoundField DataField="SMTPPORT" HeaderText="SMTP Port" /> 
 <asp:BoundField DataField="SMTPUSER" HeaderText="SMTP USER" />
 <asp:BoundField DataField="SMSSENDERID" HeaderText="SMS Sender" /> 
 <asp:BoundField DataField="SMSHOST" HeaderText="SMS Host IP" />
 <asp:BoundField DataField="SMSPORT" HeaderText="SMS Port" />
 <asp:BoundField DataField="SMSUSER" HeaderText="SMS User" />
 <asp:BoundField DataField="UpdatedBy" HeaderText="Updated By" />
 <asp:BoundField DataField="Updatetime" HeaderText="Update Time " />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" Font-Size="10px"/>
 </asp:GridView>
  </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSave" /> 
 <asp:asyncPostBackTrigger ControlID="BtnSaveEmail" /> 
 <asp:asyncPostBackTrigger ControlID="BtnSaveSMS" /> 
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
