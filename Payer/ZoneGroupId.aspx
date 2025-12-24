<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ZoneGroupId.aspx.cs" Inherits="Payer_ZoneGroupId" EnableSessionState="ReadOnly"  EnableViewState="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Zone ID Master database </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">

 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=130; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 
     function ValidateFields() {         
         if (document.getElementById('<%=TxtZone.ClientID%>').value.length < 3) {
             document.getElementById("<%=TxtZone.ClientID%>").focus();
             alert("Please enter Zone Group in atleast 3 characters");
             return false;
         }
         if (document.getElementById('<%=TxtZone.ClientID%>').value.length > 0) {
             return chkSpecialCharsByCntrl(document.getElementById("<%=TxtZone.ClientID%>").value, "Zone Group");
         }
     }
 
 
 function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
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
 <table style="width:100%" >
 <tr>
 <td style="height:600px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent"> Zone Groups  Management
 </div> 
 <br />
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="20%">Zone Group<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtZone" runat="server" MaxLength="50" onblur=" return chkSpecialChars('TxtZone');"></asp:TextBox>
 <br />
<asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Save" OnClientClick="return ValidateFields();" Width="100px" OnClick="BtnSave_Click" ></asp:Button>
 <br /> 

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
     <br />
     <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="ZONEGROUPID" CaptionAlign="Left" HorizontalAlign="Left" 
 AllowPaging="True" PageSize="20" AllowSorting="True"  Width="100%" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="EntityName" SortExpression="ENTITYCODE" />
 <asp:BoundField DataField="ZONEGROUPNAME" HeaderText="ZoneGroup" SortExpression="ZONEGROUPNAME"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" /> 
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
