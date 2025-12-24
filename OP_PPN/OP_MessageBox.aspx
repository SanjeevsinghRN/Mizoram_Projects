<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_MessageBox.aspx.cs" Inherits="OP_PPN_OP_MessageBox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Message Box</title>
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
<script language="javascript" type="text/javascript">
    function validation()
{   
    var IsValid = true;
    if(document.getElementById('<%=Message_entry.ClientID %>').value.length<3)
    {
       alert("Please Enter min 3 characters in Message");
       IsValid = false;
   }
    if (IsValid && document.getElementById('<%=Message_entry.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Message_entry.ClientID%>").value, "Message");
    }
    return IsValid;
}
</script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="800">
<tr>
<td >
<table width="800">
<tr class="gridheader">
<td style="width: 201px;">Patient Name</td>
<td style="width: 201px;">Hospital</td>
<td style="width: 201px;">TPA</td>
<td style="width: 201px;">Patient TPA ID</td>
</tr>
<tr class="bluecontentbold" style="background-color:#f8f8ff">
<td ><asp:Label ID="PatientNameLBL" runat="server"></asp:Label></td>
<td ><asp:Label ID="HospnameLBL" runat="server"></asp:Label></td>
<td ><asp:Label ID="TPAnameLBL" runat="server" ></asp:Label></td>
<td ><asp:Label ID="TPAidLBL" runat="server" ></asp:Label></td>
</tr>
<tr>
<td colspan="4"><asp:Label ID="refnoLBL" runat="server" Visible="False"></asp:Label></td>
</tr>
</table>
</td>
</tr>
<tr>
<td >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="1" CssClass="content" AlternatingRowStyle-BackColor="GhostWhite" Width="800px">
<Columns>
<asp:BoundField HeaderText="Posted By" DataField="postedby">
<ItemStyle Width="100px" />
</asp:BoundField>
<asp:BoundField HeaderText="Posted On" DataField="postedon">
<ItemStyle Width="130px" />
</asp:BoundField>
<asp:BoundField HeaderText="Message" DataField="message" >
<ItemStyle Width="580px" />
</asp:BoundField>
</Columns>
<HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
<AlternatingRowStyle  HorizontalAlign="Left" BackColor="GhostWhite" />
</asp:GridView>
</contenttemplate> 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="submitbutton" /> 
</Triggers>
</asp:UpdatePanel>
</td>
</tr> 
<tr>
<td >
<fieldset><legend class="gridheader">Post Message</legend>
<table style="width: 600px">
<tr class="bluecontentbold">
<td style="height: 100px" width="100">Message: </td>
<td style="height: 100px" width="500">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:TextBox ID="Message_entry" runat="server" Height="150px" TextMode="MultiLine" Width="500px" BackColor="GhostWhite"></asp:TextBox>
</contenttemplate> 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="submitbutton" /> 
</Triggers>
</asp:UpdatePanel> 
</td>
</tr>
<tr>
<td width="100">
</td>
<td width="500" style="background-color: #f8f8ff">
&nbsp;<asp:ImageButton ID="submitbutton" runat="server" ImageUrl="~/images/submit.gif" OnClientClick="return validation();"  OnClick="submitbutton_Click" />
&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; 
<asp:ImageButton ID="cancelbutton" runat="server" ImageUrl="~/images/back.gif" OnClick="cancelbutton_Click" /></td>
</tr>
</table>
</fieldset>
</td>
</tr>
<tr><td ><asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label></td></tr>
</table>
</form>
</body>
</html>
