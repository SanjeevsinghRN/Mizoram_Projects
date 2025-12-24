<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManagePayerZone.aspx.cs" Inherits="Payer_ManagePayerZone" ValidateRequest="false" EnableEventValidation="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Payer Zone Master database </title>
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
var input=document.getElementById('<%=TxtZone.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again");
document.getElementById('<%=TxtZone.ClientID %>').focus();
return false;
}
}
return true;
}
 
function KeyValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;

if ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) ||(keyCode==8 || keyCode==32 || keyCode==-1 )||(keyCode >= 48 && keyCode <= 57 ))
{
returnValue = true;
}

if (keyCode == 40 || keyCode == 41 || keyCode==45 || keyCode==47)
{
returnValue = true;
}

if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
} 

function validateText()
{
var card=document.getElementById('<%=TxtZone.ClientID %>').value;
var str="<";
var str1="/>";
var str2="--";
var str3=";"; 
if((card.indexOf(str)>=0)||(card.indexOf(str1)>=0)||(card.indexOf(str2)>=0)||(card.indexOf(str3)>=0))
{
 alert("Please Remove Special Char.(<,/>,--,;)");
 document.getElementById('<%=TxtZone.ClientID %>').focus();
 return false;
}
else
{
return true;
}
}
 
     function ValidateFields() {
         if (document.getElementById('<%=TxtZone.ClientID%>').value.length < 3) {
             alert("Please Enter Payer Zone min. Three Char");
             document.getElementById("<%=TxtZone.ClientID%>").focus();
             return false;
         }
         if (document.getElementById('<%=TxtZone.ClientID%>').value.length > 0) {
             return chkSpecialCharsByCntrl(document.getElementById("<%=TxtZone.ClientID%>").value, "Payer Zone");
        }
         if (!validateText()) {
             return false;
         }
         if (!chkSpecialChars()) {
             return false;
         }
     }
 
 function ResetFields()
 {
 document.getElementById("<%=TxtZone.ClientID%>").value="";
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
 <td style="height:500px;vertical-align:top;"> 
 <div style="width:100%;" class="headerContent"> Payer Zone Database Management
 </div> 
 <br />
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="150px">Payer Zone<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtZone" runat="server" MaxLength="50"></asp:TextBox>
 <br />
<asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Add New Zone" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" ></asp:Button>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
     <br />
 <asp:GridView CssClass="content" ID="GridView1" runat="server" AutoGenerateColumns="False" 
 AllowPaging="True" PageSize="10" AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" OnPageIndexChanging="GV_PageIndexChanging" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GV_OnRowDataBound" OnSorting="GridView1_Sorting">
 <Columns>
 <asp:BoundField DataField="entityname" HeaderText="Entity Name" SortExpression="entityname" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" SortExpression="ENTITYCODE" />
 <asp:BoundField DataField="ZONENAME" HeaderText="Payer Zone" SortExpression="ZONENAME" />
 <asp:CommandField ShowSelectButton="True" SelectText="Delete" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave" />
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
 <div class="header">Updating...</div>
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
