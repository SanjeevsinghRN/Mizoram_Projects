<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProdCases.aspx.cs" Inherits="hr_ProdCases"  EnableSessionState="ReadOnly" EnableViewState="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> Online HRM: Employee Productivity</title>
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
 <div style="width:100%;" class="content">
 <div style="width:100%;" class="headerContent">Productivity : <asp:Label ID="lblUserIdNameEntity" runat="server"></asp:Label> 
 </div>
 <div>
<asp:Button ID="ExcelImageBtn" runat="server" Text="Download EXCEL" CssClass="formbutton" Width="130px"  OnClick="ExcelImageBtn_Click"/> 
</div>
 <asp:GridView CssClass="content" ID="GridView1" runat="server" EnableViewState="false" AutoGenerateColumns="False" Width="100%">
 <Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr.#
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="REFNO" HeaderText="Ref No" />
 <asp:BoundField DataField="datetime1" HeaderText="Date"/>
 <asp:BoundField DataField="TPARESPONSE" HeaderText="Status"/>
 <asp:BoundField DataField="APPAMOUNT" HeaderText="Approved Amount"/>
      <asp:BoundField DataField="PKG_CATEGORY" HeaderText="Speciality"/>
     <asp:BoundField DataField="PAYER_ZONE" HeaderText="PAYER ZONE"/>
 </Columns>
 <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </div>
 </form>
</body>
</html>
