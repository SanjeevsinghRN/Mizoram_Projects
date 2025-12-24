<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MoUEntity.aspx.cs" Inherits="LabSync_MoUEntity" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Networking MoU Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
  pnlPopup.style.display = '';	 
var x=400;
var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 
 pnlPopup.style.display = 'none';
 } 
function Validatesearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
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
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" oncontextmenu="return false">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%; text-align:center">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">Entity MoU Management  </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
 <br />
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridInvoice" runat="server" Width="100%" DataKeyNames="MOUFILE "
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" OnRowDataBound="GridInvoice_OnRowDataBound"
 CaptionAlign="Left"  AllowPaging="true" PageSize="20"  RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridInvoice_PageIndexChanging" >
 <Columns>
 <asp:HyperLinkField DataTextField="ENTITYNAME" HeaderText="Entity Name" DataNavigateUrlFields="ENTITYCODE,ENTITYNAME"
 DataNavigateUrlFormatString="MoUDataEntity.aspx?entitycode={0}&ENTITYNAME={1}" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code"/>
 <asp:BoundField DataField="GRADE" HeaderText="Grade"/>
 <asp:BoundField HeaderText="Location" DataField="LOC" />
 <asp:BoundField DataField="moufrom" HeaderText="MoU: From Date"/>
 <asp:BoundField DataField="mouto" HeaderText="To Date" />   
<asp:TemplateField >
<ItemTemplate>
<asp:LinkButton ID="lbReport" Text="MoU" OnCommand="lbReport_OnCommand"  CommandName='<%# Eval("MOUFILE") %>' runat="server"></asp:LinkButton>
</ItemTemplate>            
</asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
<%--  <asp:PostBackTrigger ControlID="GridInvoice" /> --%>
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
 
 </form>
</body>
</html>
