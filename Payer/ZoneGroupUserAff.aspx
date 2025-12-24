<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ZoneGroupUserAff.aspx.cs" Inherits="Payer_ZoneGroupUserAff"  EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Zone Group and User Affiliation  </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 
<script type="text/javascript" language="javascript">
function onUpdating()
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=140; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() 
{ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
}
</script>
<script type="text/javascript" language="javascript">

function SetContextKey(flag)
{ 
 var a=document.getElementById('<%=HidPayerCode.ClientID %>').value;
 if($find('AutoCompleteBehavior1'))
 {
 $find('AutoCompleteBehavior1').set_contextKey(a); 
 }
 if(flag=='onchange')
 {
 document.getElementById('<%=TxtUserID.ClientID %>').value="";
 }
 }
var isvalid=false;
function ValidateUserIDAval()
{
 if(document.getElementById('<%=TxtUserID.ClientID %>').value.length<1)
 {
 isvalid=false;
 }
}
function UserIDSelected(source, eventArgs ) 
{
 var rates=eventArgs.get_value();
  var corpArray=rates.split(',');
 if(corpArray.length>=1)
 {

 document.getElementById('<%=TxtUserID.ClientID %>').value=corpArray[1];
 document.getElementById('<%=HidUserid.ClientID %>').value=corpArray[1];
 if(corpArray[1].length>3)
 { 
 isvalid=true;
 }
 else
 {
 document.getElementById('<%=TxtUserID.ClientID %>').value="";
 }
 }
}
function ValidateUserID()
{
       if(!isvalid)
        {
        alert('Please Enter valid User');
        document.getElementById('<%=TxtUserID.ClientID %>').value="";
        document.getElementById('<%=HidUserid.ClientID %>').value="";
        return false;
        }
        if(document.getElementById('<%=TxtUserID.ClientID%>').value.length<3)
        {
        alert('Invalid User Name');
        document.getElementById('<%=TxtUserID.ClientID %>').value="";
        return false;
        }
}
</script>

<script type="text/javascript" language="javascript">

function SetContextKey1(flag)
{ 
 var a=document.getElementById('<%=HidPayerCode.ClientID %>').value;
 if($find('AutoCompleteBehavior2'))
 {
 $find('AutoCompleteBehavior2').set_contextKey(a); 
 }
 if(flag=='onchange')
 {
 document.getElementById('<%=TxtZoneGroup.ClientID %>').value="";
 }
 }
var isvalid=false;
function ValidateZonegroupAval()
{
 if(document.getElementById('<%=TxtZoneGroup.ClientID %>').value.length<1)
 {
 isvalid=false;
 }
}
function ZonegroupSelected(source, eventArgs ) 
{
 var rates=eventArgs.get_value();
  var corpArray=rates.split(',');

 if(corpArray.length>=1)
 {
 document.getElementById('<%=TxtZoneGroup.ClientID %>').value=corpArray[0];
 document.getElementById('<%=HidZoneGroupid.ClientID %>').value=corpArray[1];
 if(corpArray[1].length>3)
 { 
 isvalid=true;
 }
 else
 {
 document.getElementById('<%=TxtZoneGroup.ClientID %>').value="";
 }
 }
}

function ValidateZonegroupname()
{
    if(document.getElementById('<%=TxtZoneGroup.ClientID %>').value.length>0)
    {
        if(!isvalid)
        {
        alert('Please Enter valid ZoneGroup Name');
        document.getElementById('<%=TxtZoneGroup.ClientID %>').value="";
        document.getElementById('<%=HidZoneGroupid.ClientID %>').value="";
        return false;
        }
        if(document.getElementById('<%=TxtZoneGroup.ClientID%>').value.length<3)
        {
        alert('Invalid ZoneGroup Name');
        document.getElementById('<%=TxtZoneGroup.ClientID %>').value="";
        return false;
        }
    }
}
 function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',{}|\":<>?;";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again");
document.getElementById(txtbx).value="";
document.getElementById(txtbx).focus();
return false;
}
}
return true;
} 

function Clear()
{
  document.getElementById('<%=TxtZoneGroup.ClientID %>').value="";
  document.getElementById('<%=TxtUserID.ClientID %>').value="";
   document.getElementById('<%=HidUserid.ClientID %>').value="";
  document.getElementById('<%=HidZoneGroupid.ClientID %>').value="";
}

</script>
<script type="text/javascript" language="javascript">
    function ValidateFields() {
        var IsValid = true;
        if (IsValid && document.getElementById('<%=HidUserid.ClientID%>').value.length < 3) {
            alert("Please Enter  User Name");
            document.getElementById("<%=TxtUserID.ClientID%>").focus();
            IsValid = false;
        }
        if (IsValid && document.getElementById('<%=HidUserid.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=HidUserid.ClientID%>").value, "Zone Group");
        }
        if (IsValid && document.getElementById('<%=HidZoneGroupid.ClientID%>').value.length < 3) {
            alert("Please Enter  Zone Group");
            document.getElementById("<%=TxtZoneGroup.ClientID%>").focus();
            IsValid = false;
        }
        if (IsValid && document.getElementById('<%=HidZoneGroupid.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=HidZoneGroupid.ClientID%>").value, "Zone Group");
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
 <td  class="headerContent"  colspan="2">
 Affiliate User ID to Zone Group
 </td>
 </tr>
 <tr class="headerContent2">
 <td>User ID<sup>*</sup>
 </td>
 <td>Zone Group<sup>*</sup></td>
 </tr>
 <tr>
 <td>
 <asp:TextBox ID="TxtUserID" runat="server" Width="98%"  AutoPostBack="true" ></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtUserID" WatermarkText="Enter User ID" WatermarkCssClass="watermarked" />
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetUseID" ServicePath="UserIdAutoComplete.asmx" OnClientItemSelected="UserIDSelected" TargetControlID="TxtUserID"
 BehaviorID="AutoCompleteBehavior1" UseContextKey="true"> </ajaxToolkit:AutoCompleteExtender>
  <input type="hidden" runat="server" id="HidPayerCode" />
 <input type="hidden" runat="server" id="HidUserid" />
 </td>
 <td>
  <asp:TextBox ID="TxtZoneGroup" runat="server" Width="98%"  AutoPostBack="true"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtZoneGroup" WatermarkText="Enter ZoneGroup Name" WatermarkCssClass="watermarked" />
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetZoneGroup" ServicePath="zoneGroup.asmx" 
 OnClientItemSelected="ZonegroupSelected" TargetControlID="TxtZoneGroup" BehaviorID="AutoCompleteBehavior2" UseContextKey="true"> </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="HidZoneGroupid" /></td>
 </tr>
 <tr>
 <td style="height:500px; vertical-align:top" colspan="2">
 <asp:Button ID="BtnSave" runat="server" Width="100px" Text="Update" CssClass="formbutton" OnClick="BtnSave_Click" OnClientClick="return ValidateFields();"/>
 <br />
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />

 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" AllowPaging="true" PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="USERID,ZONEGROUPID" OnSelectedIndexChanged="GridAff_SelectedIndexChanged" 
 OnRowDataBound="GridAff_RowDataBound" OnPageIndexChanging="GridAff_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="USERNAME" HeaderText="User Name" SortExpression="USERNAME"/>
  <asp:BoundField DataField="USERID" HeaderText="User ID" SortExpression="USERNAME"/>
 <asp:BoundField DataField="ZONEGROUPNAME" HeaderText="ZoneGroup Name" SortExpression="ZONEGROUPNAME"/>
 <asp:BoundField DataField="UPDATEDBY" HeaderText="Updated By" SortExpression="UPDATEDBY"/>
 <asp:BoundField DataField="UPDATEDTIME" HeaderText="Updated Time" SortExpression="UPDATEDTIME"/>
  <asp:CommandField ShowSelectButton="True" SelectText="Delete"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>  
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
 <asp:AsyncPostBackTrigger ControlID="TxtUserID" />
 <asp:AsyncPostBackTrigger ControlID="TxtZoneGroup" />  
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
