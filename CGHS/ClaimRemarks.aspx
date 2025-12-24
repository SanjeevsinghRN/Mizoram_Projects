<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimRemarks.aspx.cs" Inherits="CGHS_ClaimRemarks" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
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
    <form id="form1" runat="server" oncontextmenu="return false"  autocomplete="off">
    <div>
    
        <table cellpadding="0" cellspacing="0" style="width:100%;"  >
            <tr class="contentBack">
                <td style="width:25%;"  class="contentbold"  >Refno</td>
                <td style="width:75%;" >
                    <asp:Label ID="lblrefno" runat="server" ></asp:Label>
                </td>
                 
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
               
            </tr>
            <tr class="contentBack">
                <td class="contentbold">History Id</td>
                <td>
                    <asp:Label ID="lblHistoryid" runat="server" ></asp:Label>
                </td>
               
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
             
            </tr>
            <tr class="contentBack">
                <td class="contentbold">Approver Time</td>
                <td>
                    <asp:Label ID="lblTime" runat="server" ></asp:Label>
                </td>
                 
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
             
            </tr>
            <tr class="contentBack">
                <td class="contentbold">Approver Remarks</td>
                <td>
                    <asp:Label ID="lblRemarks" runat="server" ></asp:Label>
                </td>
                 
            </tr>
            <tr  >
                <td class="contentbold">&nbsp;</td>
                <td>
                    <asp:Label ID="lblMsg" runat="server" Font-Bold="True" ForeColor="Red" ></asp:Label>
                </td>
                 
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
