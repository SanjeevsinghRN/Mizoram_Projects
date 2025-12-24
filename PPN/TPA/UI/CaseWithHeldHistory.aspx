<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CaseWithHeldHistory.aspx.cs" Inherits="PPN_TPA_UI_CaseWithHeldHistory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> Case Withheld History </title>
<link rel="stylesheet" href="../../../Stylehcon.css" type="text/css" />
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
    <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%;">
<tr>
<td>
<div style="width:100%; text-align:center" class="headerContent"><asp:Label ID="LblHeader" runat="server" >Case Withheld History</asp:Label>
</div> <br />

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVCaseWithHeld" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="false" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField HeaderText="Refno" DataField="REFNO" />
 <asp:BoundField HeaderText="Case Type" DataField="CASETYPE"  />
 <asp:BoundField HeaderText="Remarks" DataField="LOCKEDREMARKS" /> 
 <asp:BoundField HeaderText="Withheld By" DataField="LOCKEDBY"  /> 
  <asp:BoundField HeaderText="Withheld Time" DataField="LOCKEDTIME1" /> 
 <asp:BoundField HeaderText="Released By" DataField="UNLOCKEDBY"  />
 <asp:BoundField HeaderText="Released Remarks" DataField="UNLOCKEDREMARKS" /> 
 <asp:BoundField HeaderText="Released Time" DataField="UNLOCKEDTIME1"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
  
</td>
</tr>
</table>
</form>
</body>
</html>
