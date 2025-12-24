<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AutoMisEmailAffilation.aspx.cs" Inherits="LabSync_AutoMisEmailAffilation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>Special Mis Email Management Platform</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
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

function chkSpecialChars()
{
var input=document.getElementById('').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById('').focus();
return false;
}
}
return true;
}

function validateText()
{
var card=document.getElementById('').value;
var str="<";
var str1="/>";
var str2="--";
if((card.indexOf(str)>=0)||(card.indexOf(str1)>=0)||(card.indexOf(str2)>=0))
{
 alert("Please Remove Special Char.(<,/>,--,;)!!");
 document.getElementById('').focus();
 return false;
}
else
{
return true;
}
}

 function TpaSelected( source, eventArgs ) 
 {
 //document.getElementById('<%=HidPayerCode.ClientID%>').value=eventArgs.get_value();
 var txtid=source.get_element().id;
 var payer=eventArgs.get_value();
 var payerArray=payer.split('|');
 if(payerArray.length>1)
 { 
 document.getElementById(txtid).value=payerArray[0];
 document.getElementById('<%=HidPayer.ClientID %>').value=payerArray[0];
 document.getElementById('<%=HidPayerCode.ClientID %>').value=payerArray[1];
 }
 else
 { 
 document.getElementById(txtid).value='';
 document.getElementById('<%=HidPayer.ClientID %>').value='';
 document.getElementById('<%=HidPayerCode.ClientID %>').value='';
 }
 }
 
 function PayerSchemeCode( source, eventArgs ) 
 { 
 var payerscheme=eventArgs.get_value();
 if(payerscheme!='')
 document.getElementById('<%=hidpayerscheme.ClientID%>').value=payerscheme;
 else
 document.getElementById('<%=hidpayerscheme.ClientID%>').value='';
 }
 function SetContextKey()
 { 
 var a=document.getElementById('<%=HidPayerCode.ClientID %>').value; 
 if($find('PackageBehavior1'))
 {
 $find('PackageBehavior1').set_contextKey(a); 
 }
 }
 
    function ValidateFields() {
        var IsValid = true;
       
        if (IsValid && document.getElementById('<%=txtPayerName.ClientID%>').value.length < 3 || document.getElementById('<%=txtPayerName.ClientID%>').value == "Enter Payer Name") {
            alert("Please Enter Entity Name");
            document.getElementById("<%=txtPayerName.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=txtPayerName.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPayerName.ClientID%>").value, "Entity Name");
        }
        if (IsValid && document.getElementById('<%=TxtPayerScheme.ClientID%>').value.length < 3 || document.getElementById('<%=TxtPayerScheme.ClientID%>').value == "Enter Payer Scheme Name") {
            alert("Please Enter Scheme Name");
            document.getElementById("<%=TxtPayerScheme.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=txtPayerName.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPayerName.ClientID%>").value, "Scheme Name");
        }
        if (IsValid && document.getElementById('<%=TxtMailId1.ClientID%>').value.length < 3) {
            alert("Please Enter From Email Id");
            document.getElementById("<%=TxtMailId1.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtMailId1.ClientID%>').value.length > 3) {
            if (EmailValidCheck(document.getElementById('<%=TxtMailId1.ClientID%>').value) == false) {
                document.getElementById("<%=TxtMailId1.ClientID%>").focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtMailId1.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtMailId1.ClientID%>').value);
        }
        if (IsValid && document.getElementById('<%=TxtMailId2.ClientID%>').value.length < 3) {
            alert("Please Enter To Email Id");
            document.getElementById("<%=TxtMailId2.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtMailId2.ClientID%>').value.length > 3) {
            if (EmailValidCheck(document.getElementById('<%=TxtMailId2.ClientID%>').value) == false) {
                document.getElementById("<%=TxtMailId2.ClientID%>").focus();
                return false;
            }
        }
        if (IsValid && document.getElementById('<%=TxtMailId2.ClientID%>').value.length > 0) {
            IsValid = echeck(document.getElementById('<%=TxtMailId2.ClientID%>').value);
        }
        if (document.getElementById('<%=TxtGovemails.ClientID%>').value.length < 3) {
            alert("Please Enter Govermenet Mail/s");
            document.getElementById("<%=TxtGovemails.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtUiicEmails.ClientID%>').value.length < 3) {
            alert("Please Enter Scheme Admin Mail/s");
            document.getElementById("<%=TxtUiicEmails.ClientID%>").focus();
            return false;
        }
        if (IsValid && document.getElementById('<%=TxtGovemails.ClientID%>').value.length > 3) {
            var emails = document.getElementById('<%=TxtGovemails.ClientID%>').value;
            var arremail = new Array();
            arremail = emails.split(',');
            var count = arremail.length;
            for (i = 0; i < count; i++) {
                if (EmailValidCheck(arremail[i]) == false) {
                    document.getElementById('<%=TxtGovemails.ClientID%>').focus();
                    return false;
                }
            }
        }
        if (IsValid && document.getElementById('<%=TxtUiicEmails.ClientID%>').value.length > 3) {
            var emails = document.getElementById('<%=TxtUiicEmails.ClientID%>').value;
            var arremail = new Array();
            arremail = emails.split(',');
            var count = arremail.length;
            for (i = 0; i < count; i++) {
                if (EmailValidCheck(arremail[i]) == false) {
                    document.getElementById('<%=TxtUiicEmails.ClientID%>').focus();
                    return false;
                }
            }
        }
         if (IsValid && document.getElementById('<%=ddlReportType.ClientID%>').value == "") {
            alert("Please Select Report Type");
            document.getElementById("<%=ddlReportType.ClientID%>").focus();
            return false;
        }
        if (!IsValid) {
            return false;
        }
    }
function EmailValidCheck(email)
{
 var email1=email;
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 if(email1.length>0)
 {
 var returnval=emailfilter.test(email1); 
 if (returnval==false)
 {
 alert("Please Enter Valid Email/s ID")
 return false;
 }
 } 
}
function clearText(txt)
{
if(txt =="TxtMailId1")
{
document.getElementById('<%=TxtMailId1.ClientID%>').value="";
}
if(txt =="TxtMailId2")
{
document.getElementById('<%=TxtMailId2.ClientID%>').value="";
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
<table style="width:100%" class="content">
<tr>
<td> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<table width="100%">
<tr  class="contentBack"> 
<td class="contentField" style="width:20%;">Entity Name<sup>*</sup></td>
<td style="width:30%;">
<asp:TextBox ID="txtPayerName" runat="server" Width="97%" MaxLength="100"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtPayerName" WatermarkText="Enter Payer Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListTPA" ServicePath="~/PPN/TPA/UI/TPAAutoComplete.asmx" OnClientItemSelected="TpaSelected" TargetControlID="txtPayerName"></ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidPayerCode" />
<input type="hidden" runat="server" id="HidPayer" />
</td>
<td class="contentField" style="width:20%">Scheme Name<sup>*</sup></td>
<td style="width:30%;">
<asp:TextBox ID="TxtPayerScheme" runat="server" Width="97%" MaxLength="100" onkeyup="SetContextKey();"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPayerScheme" WatermarkText="Enter Payer Scheme Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayerSchemeCode" ServicePath="AutoPayerSchemeCode.asmx" OnClientItemSelected="PayerSchemeCode" OnClientItemOver="PayerSchemeCode" UseContextKey="true" TargetControlID="TxtPayerScheme" BehaviorID="PackageBehavior1"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="hidpayerscheme" />
</td>
</tr>
<tr> 
<td class="contentField">From Email Id <sup>*</sup></td>
<td><asp:TextBox ID="TxtMailId1" runat="server" MaxLength="100" Width="97%" Text="onlineremedinet@remedinet.com"></asp:TextBox></td>
<td class="contentField">To Email Id(Common)<sup>*</sup></td>
<td><asp:TextBox ID="TxtMailId2" runat="server" MaxLength="100" Width="97%" Text="onlineremedinet@remedinet.com"></asp:TextBox></td>
</tr>
<tr class="contentBack"> 
<td class="contentField">Gov. Email/s<sup>*</sup></td>
<td><asp:TextBox ID="TxtGovemails" runat="server" MaxLength="500" TextMode="MultiLine" Width="97%"></asp:TextBox></td>
<td class="contentField">Scheme Admin Email/s<sup>*</sup></td>
<td><asp:TextBox ID="TxtUiicEmails" runat="server" MaxLength="500" TextMode="MultiLine" Width="97%"></asp:TextBox></td>
</tr>
<tr>
<td class="contentField">Enable Auto Email</td>
<td><asp:CheckBox ID="ChkEnable" runat="server"/></td>
<td class="contentField">Report Type<sup>*</sup></td>
<td><asp:DropDownList ID="ddlReportType" runat="server">
    <asp:ListItem Value="">Select</asp:ListItem>
    <asp:ListItem Value="Daily">Daily</asp:ListItem>
    <asp:ListItem Value="Notifiable Disease">Notifiable Disease</asp:ListItem>
    <asp:ListItem Value="AAT">AAT</asp:ListItem>
    <asp:ListItem Value="PMJAY">PMJAY</asp:ListItem>
  </asp:DropDownList></td>
</tr>
<tr>
<td colspan="4">
    <br>
    <br></br>
    <asp:Button ID="BtnItemUpdate" runat="server" CssClass="formbutton" OnClick="BtnItemUpdate_click" OnClientClick="return ValidateFields();" Text="Save" Width="70px" />
    &nbsp; &nbsp;
    <asp:Button ID="BtnCancel" runat="server" CssClass="formbutton" OnClick="BtnCancel_click" style="width:70px;" Text="Cancel" />
</br>
</td>
</tr>
</table>
</contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVItem" />
</Triggers> 
</asp:UpdatePanel>  
</td>
</tr>
<tr>
<td style="height:500px;vertical-align:top;">
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
<ContentTemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" ></asp:ObjectDataSource>
<asp:GridView CssClass="content" ID="GVItem" runat="server" Width="100%"  AutoGenerateColumns="False" AllowPaging="true" AllowSorting="true" PageSize="10"  HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" DataKeyNames="AUTO_MIS_EMAIL_ID,payercode,shemecode" OnSelectedIndexChanged="GVItem_SelectedIndexChanged" OnPageIndexChanging="GVItem_PageIndexChanging">
<Columns> 
<asp:BoundField DataField="TPANAME" HeaderText="Entity Name" SortExpression="TPANAME" />
<asp:BoundField DataField="HEALTHSCHEME" HeaderText="Scheme Name" SortExpression="HEALTHSCHEME" /> 
<asp:BoundField DataField="FromEmail" HeaderText="From Email" />
<asp:BoundField DataField="ToEmail" HeaderText="To Email" />
<asp:BoundField DataField="GOVEMAILS" HeaderText="Gov. Emails" />
<asp:BoundField DataField="UIICEMAILS" HeaderText="Scheme Admin Emails" />
<asp:BoundField DataField="AUTOEMAIL" HeaderText="Auto Email Aff." /> 
<asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" SortExpression="UPDATEDBY" />
<asp:BoundField DataField="UPDATEDTIME1" HeaderText="Updated Time" SortExpression="UPDATEDTIME" />
<asp:BoundField DataField="REPORTTYPE" HeaderText="Report Type" SortExpression="REPORTTYPE" />
<asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnItemUpdate" />
<asp:AsyncPostBackTrigger ControlID="BtnCancel" />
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

</td>
</tr>
</table>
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
