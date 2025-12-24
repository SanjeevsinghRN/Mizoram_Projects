<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BulkPackageRateUpdate.aspx.cs" Inherits="LabSync_BulkPackageRateUpdate" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Manage Provider Logos </title>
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
 
 function validateFields() 
 {
 if(document.getElementById('<%=ddlTPA.ClientID%>').value=="0")
 {
 alert("Please Select Payer");
 document.getElementById("<%=ddlTPA.ClientID%>").focus();
 return false;
 } 
 if(document.getElementById('<%=ddlPackage.ClientID%>').value=="0")
 {
 alert("Please Select Package");
 document.getElementById("<%=ddlPackage.ClientID%>").focus();
 return false;
 } 
 
 if(document.getElementById('<%=TxtExistRate.ClientID%>').value.length<1)
 {
 alert("Please Enter Existing Rate");
 document.getElementById("<%=TxtExistRate.ClientID%>").focus();
 return false;
 }  
 if(document.getElementById('<%=TxtNewRate.ClientID%>').value.length<1)
 {
 alert("Please Enter New Rate");
 document.getElementById("<%=TxtNewRate.ClientID%>").focus();
 return false;
 }  
 if(document.getElementById('<%=TxtExistRate.ClientID%>').value==document.getElementById('<%=TxtNewRate.ClientID%>').value)
 {
 alert("Existing Rate and New Rate should not be same");
 document.getElementById("<%=TxtNewRate.ClientID%>").focus();
 return false;
 }
 
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
 setTimeout('ShowButton()',10000);
 }
 
 function ShowButton() 
 {
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
 }
 
function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}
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
 <td  class="headerContent">
 Update Package Rate across Hospitals
 </td>
 </tr>
 <tr>
 <td > 
 
 <table style="width:100%;"  class="contents"> 
 <tr id="TR_payer" runat="server">
 <td style="width:25%" class="contentbold">
 Payer<sup>*</sup></td>
 <td style="width:75%" >
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" AutoPostBack="true">
</asp:DropDownList>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Package<sup>*</sup></td>
 <td >
  <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:DropDownList ID="ddlPackage" runat="server" CssClass="content" Width="90%">
     </asp:DropDownList>     
</contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="ddlTPA" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Existing Rate<sup>*</sup></td>
 <td >
     <asp:TextBox ID="TxtExistRate" runat="server" MaxLength="10"></asp:TextBox> 
 </td>
 </tr>
<tr>
 <td class="contentbold">
 New Rate<sup>*</sup></td>
 <td >
 <asp:TextBox ID="TxtNewRate" runat="server" MaxLength="10"></asp:TextBox> 
 </td>
 </tr>
 </table> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>

 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <br />
 <asp:Button ID="BTNUpdate" runat="server" Text="Update" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click"/>
<br />
 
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
