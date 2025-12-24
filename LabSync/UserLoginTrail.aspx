<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserLoginTrail.aspx.cs" Inherits="LabSync_UserLoginTrail" 
 EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> User Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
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

 <table style="width:100%" >
 <tr><td>
 <div class="headerContent">
 Login Trail for <asp:Label ID="UserNameLB" runat="server" ></asp:Label> 
 [<asp:Label ID="UserIdLB" runat="server" ></asp:Label> ]
 </div>

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <br />
 <asp:GridView ID="GridView1" runat="server" CssClass="content" Width="100%"
 AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" CellPadding="1"> 
 <Columns>
 <asp:BoundField DataField="logintime" HeaderText="Login Time" />
 <asp:BoundField DataField="logouttime" HeaderText="Logout Time" />
 <asp:BoundField DataField="duration" HeaderText="Duration" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td></tr></table>

 </form>
</body>
</html>
