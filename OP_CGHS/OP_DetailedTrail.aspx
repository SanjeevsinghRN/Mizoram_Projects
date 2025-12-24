<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_DetailedTrail.aspx.cs" Inherits="OP_CGHS_OP_DetailedTrail" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Out-Patient Payer-Provider Network: Detailed Transaction Trail </title>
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
    <form id="form1" runat="server" oncontextmenu="return false" autocomplete="off">
    <div class="contents">
    <div class="headerContent" style="width:100%">Ref Id: <asp:Label ID="LBLRefId" runat="server"></asp:Label>;
    Patient: <asp:Label ID="lblpname" runat="server"></asp:Label>; Payer: <asp:Label ID="lbltpa" runat="server"></asp:Label>; 
    Provider: <asp:Label ID="lblHospname" runat="server" ></asp:Label>
    </div>
    <asp:Label ID="LblPreauthClaim" runat="server" CssClass="bluecontentbold"></asp:Label>
    <asp:GridView ID="DetailTTGridView" CssClass="contents" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
  <asp:BoundField DataField="historyid" HeaderText="History Id" />
 <asp:BoundField DataField="HOSPREQUEST" HeaderText="Provider Request" />
 <asp:BoundField HeaderText="Requested By" DataField="userid" /> 
 <asp:BoundField DataField="datetime1" HeaderText="Submission Time" />
 <asp:BoundField DataField="TPARESPONSE" HeaderText=" Payer Response" />
 <asp:BoundField HeaderText="Processed By" DataField="approvedby" />
 <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
 <asp:BoundField DataField="appamount" HeaderText="App. Amt." /> 
 <asp:BoundField HeaderText="Validated By" DataField="VID" />
 <asp:BoundField HeaderText="Validation Time" DataField="VTIME" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" />
 </asp:GridView>
    </div>
    </form>
</body>
</html>
