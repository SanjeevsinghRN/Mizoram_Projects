<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserAffiliationAttendance.aspx.cs" Inherits="UserAttendance_UserAffiliationAttendance" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>User Affiliation  </title>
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



function ClearHospCode2(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
if(keyCode != 13)
{
document.getElementById('<%=HidUserid.ClientID%>').value="";
}
}

function ValidateHospcode()
{
var TxtUserID=document.getElementById('<%=TxtUserID.ClientID%>');
var HidUserid=document.getElementById('<%=HidUserid.ClientID%>');

if(TxtUserID.value=='Enter User ID'||TxtUserID.value.length<3||HidUserid.value.length<3)
{           
HidUserid.value="";
alert('Please Enter Valid User ID');
TxtUserID.focus();
return false;
}


setTimeout('MakeBtnVisible()',200);
}

function MakeBtnVisible()
{
$find("TextBoxWatermarkExtender1").set_Text("");
document.getElementById('<%=HidUserid.ClientID%>').value = "";
}

</script>

<script type="text/javascript" language="javascript">
function UserIDSelected1(source, eventArgs ) 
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
function SetContextKey()
{ 
 var a=document.getElementById('<%=HidPayerCode.ClientID %>').value;
     if($find('AutoCompleteBehavior2'))
     {
     $find('AutoCompleteBehavior2').set_contextKey(a); 
     }
     
 }
    function Validatesearch()
{
    if (document.getElementById('<%=TxtUserID.ClientID%>').value.length < 3) {
        alert("Please enter User ID in 3 characters");
    }
    //return validateSearchinput(document.getElementById("<%=TxtUserID.ClientID%>"));
    if (document.getElementById('<%=TxtUserID.ClientID%>').value.length > 0) {
        return chkSpecialCharsByCntrl(document.getElementById("<%=TxtUserID.ClientID%>").value, "User ID");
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
 <td  class="headerContent"  >
 Affiliate User ID
 </td>
 </tr>
 <tr class="headerContent2" id="tr_userid1" runat="server">
 <td>User ID<sup>*</sup>
 </td> 
 </tr>
 <tr id="tr_userid2" runat="server">
 <td>
 <asp:TextBox ID="TxtUserID" runat="server" Width="98%"  onkeyup="SetContextKey()"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtUserID" WatermarkText="Enter User ID" WatermarkCssClass="watermarked" />
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetAllUserID" ServicePath="../Payer/UserIdAutoComplete.asmx" OnClientItemSelected="UserIDSelected1" TargetControlID="TxtUserID"
 BehaviorID="AutoCompleteBehavior2" UseContextKey="true"> </ajaxToolkit:AutoCompleteExtender>
 <input type="hidden" runat="server" id="HidPayerCode" />
 <input type="hidden" runat="server" id="HidUserid" />
 </td>
 
 </tr>
 <tr>
 <td style="height:500px; vertical-align:top" >
 <asp:Button ID="BtnImport" runat="server" Width="100px" Text="Update" CssClass="formbutton"  OnClientClick="return Validatesearch();" OnClick="BtnImport_OnClick" />
 <br />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%" AllowPaging="false" PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="USERID,entitycode"  OnRowDeleting="GridAff_OnRowDeleting" OnRowDataBound="GridAff_OnRowDataBound" OnPageIndexChanging="GridAff_PageIndexChanging"  OnRowCommand="GridAff_RowCommand" >
 <Columns>
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" Visible="false" />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="USERID" HeaderText="User ID" />
  <asp:BoundField DataField="USERROLE" HeaderText="User Role" />
 <asp:BoundField DataField="USERIDENTITYNAME" HeaderText="User ID Entity" /> 
 <asp:ButtonField  CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Link"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnImport" />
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
