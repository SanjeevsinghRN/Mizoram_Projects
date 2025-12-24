<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_TransactionTrail.aspx.cs" Inherits="OP_PPN_OP_TransactionTrail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title></title>
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<script  language="javascript" type="text/javascript">
function validate()
{
    var IsValid = true;
    if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" oncontextmenu="return false" autocomplete="off">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%;" class="content">
<tr>
<td class="contentbold" style="width:12%">Name</td>
<td><input id="txtname" type="text" runat="server"   style="width: 200px" /> &nbsp;
<asp:ImageButton ID="ImageButton1" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../images/search.gif" OnClientClick="return validate();"></asp:ImageButton>
</td>  
<td></td>
</tr>
<tr>
<td class="contentbold">Hospital</td>
<td><asp:DropDownList ID="ddltpa" runat="server" Width="200px"  CssClass="content"></asp:DropDownList></td>
<td align="right"><asp:Button ID="Button1" runat="server" Text="Download EXCEL"  CssClass="formbutton" Width="140px" OnClick="Button1_Click" /></td>
</tr>
<tr>
<td><asp:Button ID="BtnPreAuth" runat="server" Text="Pre-Auth"  CssClass="formbutton" Width="140px" OnClick="BtnPreAuth_Click"/></td>
<td></td>
<td align="right"><asp:Button ID="BtnClaims" runat="server" Text="Claims"  CssClass="formbutton" Width="140px" OnClick="BtnClaims_Click"/></td>
</tr>
<tr>
<td colspan="3" >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="lbltotal" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" EnableViewState="false"
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20" OnRowDataBound="dgrdsearch_RowDataBound">
<Columns>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,type"
DataNavigateUrlFormatString="~/OP_CGHS/OP_DetailedTrail.aspx?refno={0}&type={1}" Target="_blank"/>
<asp:BoundField HeaderText="Patient Name" DataField="pr_name" />
<asp:BoundField HeaderText="DCNAME" DataField="DCNAME" />
<asp:BoundField HeaderText="Requested By" DataField="userid" />
<asp:BoundField HeaderText="Approved By" DataField="APPROVEDBY" />
<asp:BoundField HeaderText="Status" DataField="status" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle  BackColor="GhostWhite" />   
</asp:GridView>    
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ImageButton1" />
<asp:AsyncPostBackTrigger ControlID="BtnPreAuth" />
<asp:AsyncPostBackTrigger ControlID="BtnClaims" />
</Triggers> 
</asp:UpdatePanel> 
</td>
</tr>
</table>
</form>
</body>
</html>
