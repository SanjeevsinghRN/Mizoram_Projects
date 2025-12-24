<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PEDMaster.aspx.cs" Inherits="LabSync_PEDMaster" ValidateRequest="false" EnableEventValidation="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Entity Based Member District Master database </title>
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
function ClearTxtFields()
{
document.getElementById('<%=TxtPED.ClientID %>').value="";
document.getElementById('<%=DdlClaimsField.ClientID %>').value="0";
document.getElementById('<%=DdlReImburseField.ClientID %>').value="0";
document.getElementById('<%=DdlMemberField.ClientID %>').value="0";
}

function FieldValidate()
{
if(isSpclChar(document.getElementById("<%=TxtPED.ClientID%>").value)==false)
{
     alert ("Please Enter a Valid PED Value");
     document.getElementById("<%=TxtPED.ClientID%>").focus();
     return false;
}
    
var str="<";
var str1="/>";
var str2="--";
var str3=";";

var ddlclaims=document.getElementById('<%=DdlClaimsField.ClientID %>').value;
var ddlrem=document.getElementById('<%=DdlReImburseField.ClientID %>').value;
var ddlmem=document.getElementById('<%=DdlMemberField.ClientID %>').value;
var input=document.getElementById("<%=TxtPED.ClientID%>").value;
if (document.getElementById("<%=TxtPED.ClientID%>").value.length<3)
{
    alert("Please Enter PED");
    document.getElementById("<%=TxtPED.ClientID%>").focus();
    return false;
}

if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
    alert("Invalid PED Value ");
    document.getElementById('<%=TxtPED.ClientID%>').focus();
    return false;
}
    
if (ddlclaims =="0" && ddlrem =="0" && ddlmem =="0")
{
    alert("Please Select Atleast one Mapping Field");
    document.getElementById("<%=DdlClaimsField.ClientID%>").focus();
    return false;
}
if(document.getElementById('<%=BtnSave.ClientID%>').value=="Save")
{
    if(document.getElementById('<%=GVPEDMaster.ClientID%>'))
    {
        var giridped = document.getElementById('<%=GVPEDMaster.ClientID%>');
        var pedfield=document.getElementById('<%=TxtPED.ClientID%>').value;
        for(var i=1;i<giridped.rows.length;i++)
    {
    if((pedfield==giridped.rows[i].cells[0].innerHTML))
    {
        alert("PED:"+giridped.rows[i].cells[0].innerHTML+" already Added please update information");
        return false;
    }
}
}
}
    if (document.getElementById('<%=TxtPED.ClientID%>').value.length > 0) {
        return chkSpecialCharsByCntrl(document.getElementById("<%=TxtPED.ClientID%>").value, "PED Value");
    }
} 
 
 function isSpclChar(input)
  {
    var iChars = "!@#$%^&*()+=[]\\\';{}|\":<>?";
    for (var i = 0; i < input.length; i++) {
  	if (iChars.indexOf(input.charAt(i)) != -1) {
  	return false;
  	}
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
 <div style="width:100%;" class="headerContent"> PED Database Management
 </div>
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="headerContent">
 <td style="width:25%">PED<sup>*</sup></td> 
 <td style="width:25%">Claims Field Name<sup>*</sup></td> 
 <td style="width:25%">Re-Imbursement Field Name<sup>*</sup></td> 
 <td style="width:25%">Membership Field Name<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtPED" runat="server" MaxLength="50"></asp:TextBox></td> 
 <td><asp:DropDownList runat="server" ID="DdlClaimsField" CssClass="content"></asp:DropDownList> </td> 
 <td><asp:DropDownList runat="server" ID="DdlReImburseField" CssClass="content"></asp:DropDownList> </td> 
 <td><asp:DropDownList runat="server" ID="DdlMemberField" CssClass="content"></asp:DropDownList> </td> 
 </tr>
 <tr>
 <td colspan="4" style="width:100%; height:400px; vertical-align:top;">
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton"  Text="Save" OnClientClick="return FieldValidate();" OnClick="BtnSave_Click" ></asp:Button>
 <br /> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView CssClass="content" ID="GVPEDMaster" runat="server" AutoGenerateColumns="False" DataKeyNames="PEDID" RowHeaderColumn="HOSPITAL" Width="100%" OnSelectedIndexChanged="GVPEDMaster_SelectedIndexChanged">
 <Columns>
 <asp:BoundField DataField="PED" HeaderText="PED" />
 <asp:BoundField DataField="CLAIMSPED" HeaderText="Claims Field" />
 <asp:BoundField DataField="REIMBURSEPED" HeaderText="Re-Imbursement Field" />
  <asp:BoundField DataField="MEMBERSHIPPED" HeaderText="Membership Field" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </td>
 </tr>
 </table> 
 </contenttemplate> 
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
 </form>
</body>
</html>
