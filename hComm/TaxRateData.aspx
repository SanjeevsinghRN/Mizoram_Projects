<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaxRateData.aspx.cs" Inherits="hComm_TaxRateData" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>MSHCS : Tax Rate Management </title>
 <link rel="stylesheet" href="../stylehcon.css" type="text/css" />
 <script language="javascript" type="text/javascript">
function FloatingPointNoValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;
if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
{
 returnValue = true;
}
else if(keyCode == 46)
   {
     returnValue = true;
    }
    if ( navigator.appName.indexOf('Microsoft') != -1 )
     window.event.returnValue = returnValue;
  return returnValue;
}
function Validatetext() {
    if (document.getElementById('<%=TxtSTax.ClientID%>').value.length <= 0 && document.getElementById('<%=Txtvat.ClientID%>').value.length <= 0 && document.getElementById('<%=TxtCst.ClientID%>').value.length <= 0) {
        alert("Please Enter the Values and submit");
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
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
    <div >
    <table style="width:100%" class="contents">
    <tr>
    <td colspan="4" class="headerContent">
    Tax Rate Management
    </td>
    </tr>
    <tr>
    <td class="contentbold" style="width:25%">
        Service Tax</td>
    <td>
        <asp:TextBox ID="TxtSTax" runat="server" MaxLength="10"></asp:TextBox>%
    </td>
    <td class="contentbold" style="width:25%">
        VAT</td>
    <td>
    <asp:TextBox ID="Txtvat" runat="server" MaxLength="10"></asp:TextBox>%</td>
    </tr>
    <tr>
    <td class="contentbold">
        CST</td>
    <td><asp:TextBox ID="TxtCst" runat="server" MaxLength="10"></asp:TextBox>%</td>
    <td class="contentbold"></td>
    <td></td>
    </tr>
    </table>
    
 <asp:Button ID="BtnSaveRate" runat="server" Text="Update Tax Rates" CssClass="formbutton" Width="150px"  OnClientClick="return Validatetext();" OnClick="BtnSaveRate_Click" />
  <br />
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnSaveRate"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>
