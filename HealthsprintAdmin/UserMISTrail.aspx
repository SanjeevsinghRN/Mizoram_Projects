<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserMISTrail.aspx.cs" Inherits="HealthsprintAdmin_UserMISTrail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
  <title> MSHCS : MIS Download Trail </title>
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
    <form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
    <div style="width:100%;">
    <div style="width:100%;" class="headerContent"> MIS Download Trail for 
<asp:Label ID="LblUserIdName" runat="server" ></asp:Label>

</div>
<asp:GridView CssClass="content" ID="GridView1" runat="server" EnableViewState="false" AutoGenerateColumns="False" 
RowHeaderColumn="HOSPITAL" Width="100%">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="DOWNLOADTIME" HeaderText="MIS Download Time" />
 <asp:BoundField DataField="REQTYPE" HeaderText="Request Type" />
 <asp:BoundField DataField="STATUS" HeaderText="Status" />
 <asp:BoundField DataField="PROVIDER" HeaderText="Hospital" />
 <asp:BoundField DataField="PAYER" HeaderText="Payer" />
 <asp:BoundField DataField="TIMEFROM" HeaderText="From Date" />
 <asp:BoundField DataField="TIMETO" HeaderText="To Date" />
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView>
    </div>
    </form>
</body>
</html>
