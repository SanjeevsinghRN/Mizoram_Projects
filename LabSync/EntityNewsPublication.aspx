<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EntityNewsPublication.aspx.cs"
Inherits="LabSync_EntityNewsPublication" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Entity News Publication</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" src="../HISClientValidate.js"> </script>
<link type="text/css" href="../dhtmlwindow/dhtmlwindow.css" rel="stylesheet" />
<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow_1.js"></script>
<script type="text/javascript" language="javascript">
function CheckSelectedOrNot()
{

 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 count++;
 if(all[i].checked==true)
 {
 flag=true;
 break;
 }
 }
 }
 if(flag)
 {
 rowindex=count;
 return true;
 }
 else
 {
 alert("Please Select a role !!");
 return false;
 }
}

function closepopup()
 {
  //var window = dhtmlwindow.open("googlebox", "iframe", "../LabSync/EntityNewsPublication.aspx?newsid="+newsid+"&pubTo="+pubTo+"","Roles", "width=900px,height=350px,resize=1,scrolling=1,center=1")
  var window = document.getElementById("<%=form1.ClientID%>");
  window.close();
  //return false;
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
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
</ajaxToolkit:ToolkitScriptManager>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<table style="width: 100%">
<tr valign="top">
<td>
<asp:GridView CssClass="content" ID="GV_HospitalRoles" runat="server" Width="95%"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left">
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate></HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect1" runat="server" EnableViewState="true" />
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="role" HeaderText="Hospital Role" HeaderStyle-Width="50%">
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
</td>
<td>
<asp:GridView CssClass="content" ID="GV_TpaRole" runat="server" Width="95%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left">
 <Columns>
 <asp:TemplateField>
 <HeaderTemplate></HeaderTemplate>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect1" runat="server"/>
 </ItemTemplate>
 <HeaderStyle  Width="35px" />
 </asp:TemplateField>
 <asp:BoundField DataField="role" HeaderText="TPA Role" HeaderStyle-Width="50%">
 </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
</td>
</tr>
<tr>
<td colspan="2">
<asp:Button ID="btnSave" runat="server" Text="Publish" OnClick="btnSave_Click" OnClientClick="return CheckSelectedOrNot();" CssClass="formbutton"/>
</td>
<%--<input type="button" value="Close" onclick="window.close();" />--%>
</tr>
<tr>
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> 
</tr>
</table>
</form>
</body>
</html>
