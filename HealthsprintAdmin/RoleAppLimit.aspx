<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RoleAppLimit.aspx.cs" Inherits="HealthsprintAdmin_RoleAppLimit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <script language="javascript" type="text/javascript" src="../LoginValidate.js"></script>
 <script language="javascript" type="text/javascript">
     function FieldValidate() {

         if (document.getElementById("<%=DDLEntitytype.ClientID%>").value == "0") {
             alert("Please Select Entity Type");
             document.getElementById("<%=DDLEntitytype.ClientID%>").focus();
             return false;
         }
         if (document.getElementById("<%=DDLRole.ClientID%>").value == "Select") {
             alert("Please Select Role");
             document.getElementById("<%=DDLRole.ClientID%>").focus();
             return false;
         }
         if (document.getElementById("<%=DDLEntityname.ClientID%>").value == "0") {
             alert("Please Select Entity Name");
             document.getElementById("<%=DDLEntityname.ClientID%>").focus();
             return false;
         }
         if (document.getElementById("<%=TxtAppLimit.ClientID%>").value == "") {
             alert("Please Enter Approval Limit");
             document.getElementById("<%=TxtAppLimit.ClientID%>").focus();
             return false;
         }
         if (document.getElementById('<%=TxtAppLimit.ClientID%>').value.length > 0) {
             return isNumeric(document.getElementById("<%=TxtAppLimit.ClientID%>").value, "Approval Limit");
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
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="text-align:left; width:100%" class="content">
 <tr class="gridheader">
 <td colspan="4" >
 Add/Update Role Specific Approval Limit for Specific Entity
 </td>
 </tr>
 <tr class="headerContent2">
 <td style="width:25%">
 Entity Type<sup>*</sup>
 </td>
 <td style="width:25%">
 Role<sup>*</sup>
 </td>
 <td style="width:25%">
 Entity Name<sup>*</sup>
 </td>
 <td style="width:25%">Approval Limit<sup>*</sup> </td>
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="DDLEntitytype" runat="server" OnSelectedIndexChanged="DDLEntitytype_OnSelectedIndexChanged" AutoPostBack="True" CssClass="content">
 </asp:DropDownList>
 </td>
 <td>
 <asp:DropDownList ID="DDLRole" runat="server" Width="150px" OnSelectedIndexChanged="DDLRole_OnSelectedIndexChanged" AutoPostBack="True" CssClass="content">
 </asp:DropDownList>
 </td>
 <td>
 <asp:DropDownList ID="DDLEntityname" runat="server" Width="200px" OnSelectedIndexChanged="DDLEntityname_OnSelectedIndexChanged" CssClass="content" AutoPostBack="True">
 </asp:DropDownList>
 </td>
 <td>
 <asp:TextBox ID="TxtAppLimit" runat="server" MaxLength="10"></asp:TextBox>
 </td>
 </tr>
 </table>
 </contenttemplate> 
 </asp:UpdatePanel>
 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label><br />
 <asp:Button ID="BtnAddUpdate" OnClick="BtnAddUpdate_OnClick" runat="server" Text="Save" Width="80px" CssClass="formbutton" />
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DDLRole"></asp:AsyncPostBackTrigger>
 <asp:AsyncPostBackTrigger ControlID="DDLEntityname"></asp:AsyncPostBackTrigger>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 
 </form>
</body>
</html>
