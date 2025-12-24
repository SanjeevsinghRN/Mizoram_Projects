<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PowerUserMISData.aspx.cs" Inherits="LabSync_PowerUserMISData" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> Entity Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.MisGridView.ClientID %>'); 
 pnlPopup.style.display = ''; 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView); 
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup); 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+70; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';  
 } 
 function Decrement()
 { 
    CounterStart--; 
	if(CounterStart <= 0) 
	{	onUpdated(); }
	else 
	{ 	setTimeout('Decrement()',100);}
 }
 function HIDENBTN(type)
{ 
if(type=='btnexcel')
{
 document.getElementById("<%=ExcelImageBtn.ClientID%>").style.visibility='hidden';    
 setTimeout("document.getElementById('<%=ExcelImageBtn.ClientID%>').style.visibility='visible'",10000) 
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
<body ondragstart="return false" draggable="false" onload="parent.resizeCaller();">
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div onmouseover="parent.resizeCaller();">
 <table id="TableId" runat="server" style="width:100%; text-align:left" >
 <tr>
 <td colspan="4" class="headerContent1" >
 User Management MIS </td>
 </tr>
 <tr class="contentBack" >
 <td class="contentbold">
 Entity Type </td> 
 <td>
 <asp:DropDownList ID="DDLEntitytype" runat="server" Width="140px" CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLEntity_SelectedIndexChanged"  >
  </asp:DropDownList>
 </td>
 <td class="contentbold" style="width:20%">
 Entity Name
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional" >
 <ContentTemplate>
 <asp:DropDownList ID="DDLEntityname" runat="server" Width="200px" CssClass="content">
  </asp:DropDownList>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DdlZone" /> 
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
  <tr id="TrZone">
 <td class="contentbold" style="width:20%">
     Zone/Location</td>
 <td>
 <asp:DropDownList ID="DdlZone" runat="server" Width="200px" CssClass="content"  >
 </asp:DropDownList>
 </td>
  <td class="contentbold">
 </td> 
 <td>
 
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold">
 Role
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel6" runat="server" UpdateMode="Conditional" >
 <ContentTemplate>
 <asp:DropDownList ID="DdlRole" runat="server" CssClass="content">
 </asp:DropDownList>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="DDLEntitytype" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td class="contentbold">
 User Status
 </td>
 <td>
 <asp:DropDownList ID="DdlStatus" runat="server" CssClass="content">
 </asp:DropDownList>
 </td>
 
 </tr>
 
 <tr>
 <td colspan="4">
<asp:Button id="BTNGenerateMIS" runat="server" CssClass="formbutton" Width="150px" Text="Generate User MIS" OnClick="BTNGenerateMIS_Click"></asp:Button> &nbsp; 
<asp:Button id="ExcelImageBtn" runat="server" CssClass="formbutton" Width="150px" Text="Download EXCEL MIS" OnClick="ExcelImageBtn_Click" OnClientClick=" HIDENBTN('btnexcel');" ></asp:Button> 

<br />
<br />
 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="MisGridView" runat="server" Width="100%" RowStyle-Height="18px" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" AllowPaging="True" PageSize="20"  OnPageIndexChanging="MisGridView_OnPageIndexChanging"  >
 <Columns> 
 <asp:BoundField DataField="entitytype_display" HeaderText="Entity Type"  >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
<asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name"  />
 <asp:BoundField DataField="city" HeaderText="Location"  >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField> 
 <asp:BoundField DataField="USERROLE" HeaderText="Role"   >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="total" HeaderText="#Users"  />
 <asp:BoundField DataField="active" HeaderText="#Active Users"  >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="inactive" HeaderText="#InActive Users" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" /> 
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BTNGenerateMIS" /> 
 </Triggers>
 </asp:UpdatePanel>
 
 </td>
 </tr>
 
 </table>
 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
 <Animations>
 <OnUpdating>
 <Parallel duration="0">
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
 </Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender> 
 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </div>
 </form>
</body>
</html>
