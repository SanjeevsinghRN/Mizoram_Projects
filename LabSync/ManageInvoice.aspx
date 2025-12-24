<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageInvoice.aspx.cs" Inherits="LabSync_ManageInvoice" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Invoice Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 var gridView = $get('<%= this.GridInvoice.ClientID %>'); 
 
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 
function Validatesearch()
{
    //return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
    if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
        return chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search");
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
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center" onmouseover="parent.resizeCaller();">
 <table style="width:100%">
 <tr>
 <td> 
 <div style="width:100%;" class="headerContent">Entity Invoice Management  </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click"/>
 <br />
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridInvoice" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left"  AllowPaging="true" PageSize="25"  RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridInvoice_PageIndexChanging" OnRowDataBound="GridInvoice_RowDataBound">
 <Columns>
 <asp:HyperLinkField DataTextField="ENTITYNAME" HeaderText="Entity Name" DataNavigateUrlFields="ENTITYCODE,ENTITYTYPE,ENTITYNAME,JOBROLE"
 DataNavigateUrlFormatString="EntityInvoices.aspx?entitycode={0}&amp;entitytype={1}&amp;entityname={2}&amp;jobrole={3}" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code"/>
 <asp:BoundField DataField="ENTITYTYPE_DISPLAY" HeaderText="Entity Type">
 </asp:BoundField>
 <asp:BoundField HeaderText="Location" DataField="LOC" />
 <asp:BoundField DataField="ENTITYTYPE" HeaderText="ENTITYTYPE" Visible="False" />
 <asp:BoundField DataField="platform" HeaderText="Platform"/>
 <asp:BoundField DataField="BUS_MODEL" HeaderText="Business Model"/> 
 <asp:BoundField DataField="LASTINVDATE" HeaderText="Last Invoice Date"/>
 <asp:BoundField DataField="LASTPAYDATE" HeaderText="Last Payment Date" />   
 <asp:ButtonField CommandName="Share" Text="Email Invoice" ButtonType="Link" Visible="False" />
 <asp:TemplateField Visible="false">
 <ItemTemplate>
 <asp:Label ID="lblentity" runat="server" Text='<%# Eval("ENTITYTYPE") %>' ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </td>
 </tr>
 </table> 
 </div>
 </form>
</body>
</html>
