<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UpdateLockTime.aspx.cs" Inherits="HealthsprintAdmin_RoleAppLimit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS </title>
  <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
     <script language="javascript" type="text/javascript" src="../LoginValidate.js"></script>
      <script language="javascript" type="text/javascript">
          function ValidateFields() {
              var IsValid = true;
              if (document.getElementById("<%=DdlEntity.ClientID%>").value == "0") {
                  alert("Please Select Entity");
                  return false;
              }
              if (IsValid && document.getElementById("<%=TxtPreauth.ClientID%>").value.length < 1) {
                  alert("Please Enter Preauth Lock Duration(in Min)");
                  document.getElementById("<%=TxtPreauth.ClientID%>").focus();
                  return false;
              }
              if (IsValid && document.getElementById('<%=TxtPreauth.ClientID%>').value.length > 0) {
                  IsValid = isNumeric(document.getElementById("<%=TxtPreauth.ClientID%>").value, "Preauth Lock Duration");
              }
              if (IsValid && document.getElementById("<%=TxtClaim.ClientID%>").value.length < 1) {
                  alert("Please Enter Claim Lock Duration(in Min)");
                  document.getElementById("<%=TxtClaim.ClientID%>").focus();
                  return false;
              }
              if (IsValid && document.getElementById('<%=TxtClaim.ClientID%>').value.length > 0) {
                  IsValid = isNumeric(document.getElementById("<%=TxtClaim.ClientID%>").value, "Claim Lock Duration");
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
<body ondragstart="return false" draggable="false">
  <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
  
  <asp:UpdatePanel id="UpdatePanel1"  runat="server"  UpdateMode="Conditional">
 <contenttemplate> 
  <table style="text-align:left; width:100%" class="content">
  <tr class="headerContent">
 <td colspan="3" >
     Update Lock Duration for Preauth/Claim</td>
  </tr>
  <tr class="headerContent2">
  <td style="width:25%">
      Payer<sup>*</sup></td>
 <td style="width:25%">
     Preauth(in Min)<sup>*</sup></td>
 <td style="width:25%">
     Claim(in Min)<sup>*</sup></td>  
  </tr>
  <tr>
  <td>
  <asp:DropDownList ID="DdlEntity" runat="server" OnSelectedIndexChanged="DdlEntity_OnSelectedIndexChanged" AutoPostBack="True" CssClass="content">
  </asp:DropDownList>
  </td>
 <td>
   <asp:TextBox ID="TxtPreauth" runat="server" MaxLength="2"></asp:TextBox></td>
 <td>
   <asp:TextBox ID="TxtClaim" runat="server" MaxLength="2"></asp:TextBox></td>

  </tr>
  </table>
 </contenttemplate> 
 </asp:UpdatePanel>
  
  <asp:UpdatePanel id="UpdatePanel2"  runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMsg" runat="server"  CssClass="bluecontentbold"></asp:Label><br />
 <asp:Button ID="BtnAddUpdate" OnClientClick="return ValidateFields();" OnClick="BtnAddUpdate_OnClick" runat="server" Text="Update" Width="80px" CssClass="formbutton" />
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DdlEntity"></asp:AsyncPostBackTrigger>
 </Triggers>  
 </asp:UpdatePanel>
  
  </form>
</body>
</html>
