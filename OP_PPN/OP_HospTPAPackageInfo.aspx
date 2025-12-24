<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_HospTPAPackageInfo.aspx.cs" Inherits="OP_PPN_OP_HospTPAPackageInfo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Package Rates</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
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

<table width="100%">
<tr>
<td class="headerContent" >
Package Rates</td> 
</tr>
<tr><td>
<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView ID="GridViewPackage" runat="server" OnRowDataBound="GridViewPackage_RowDataBound"
 AutoGenerateColumns="False" CaptionAlign="Left"
CssClass="content" HorizontalAlign="Left"  Width="100%" >
<Columns>
<asp:HyperLinkField DataNavigateUrlFields="Providercode,Providername" DataTextField="Payername" HeaderText="Payer Package" DataNavigateUrlFormatString="OP_TpaHospPackageData.aspx?Providercode={0}&amp;Providername={1}" /> 
<asp:BoundField DataField="grade" HeaderText="Provider Grade" /> 
</Columns>
<HeaderStyle CssClass="headerContent"  />
<AlternatingRowStyle BackColor="GhostWhite"  />
</asp:GridView>
</td> </tr>
</table>
</form>
</body>
</html>
