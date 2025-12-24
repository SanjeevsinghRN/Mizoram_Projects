<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PmjayResponse.aspx.cs" Inherits="PMJAY_PmjayResponse" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> User Management </title>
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
    function Validatesearch() {
        return true;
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
 <table style="width:100%; text-align:center">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent">PMJAY Response </div>
 <br />
 <asp:Button ID="btnGenerate" runat="server" Text="Generate" CssClass="formbutton" OnClientClick="return Validatesearch();"  OnClick="btnGenerate_Click"/>
 <asp:Button ID="btnDownload" runat="server" Text="Download" CssClass="formbutton"  OnClick="btnDownload_Click"/>
 <br />
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GvPmjay" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="RESPONSE"
 CaptionAlign="Left"  AllowPaging="false" RowStyle-HorizontalAlign="Left" OnRowCommand="GvPmjay_RowCommand"  >
 <Columns>

  <asp:BoundField DataField="RESPONSE" HeaderText="RESPONSE" SortExpression="RESPONSE"/>  
  <asp:BoundField HeaderText="HOSPITAL" DataField="HOSPITAL" SortExpression="HOSPITAL" ItemStyle-Width="10%" />
  <asp:BoundField HeaderText="PREAUTH" DataField="PREAUTH" SortExpression="PREAUTH" ItemStyle-Width="10%" />
  <asp:BoundField HeaderText="CLAIMS" DataField="CLAIMS" SortExpression="CLAIMS" ItemStyle-Width="10%"/>
  <asp:BoundField HeaderText="EPAYMENT" DataField="EPAYMENT" SortExpression="EPAYMENT" ItemStyle-Width="10%" />
  <asp:BoundField HeaderText="PREAUTH_DC" DataField="PREAUTH_DC" SortExpression="PREAUTH_DC" ItemStyle-Width="10%"/>
  <asp:BoundField HeaderText="CLAIMS_DC" DataField="CLAIMS_DC" SortExpression="CLAIMS_DC" ItemStyle-Width="10%"/>
  <asp:BoundField HeaderText="EPAYMENT_DC" DataField="EPAYMENT_DC" SortExpression="EPAYMENT_DC" ItemStyle-Width="10%" />
  <asp:TemplateField HeaderText="Update" visible="false">
      <ItemTemplate>
          <asp:LinkButton ID="lnkIsEnable" runat="server" CommandName="IsEnable" Text='Re-Push' CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
      </ItemTemplate>
  </asp:TemplateField>
  </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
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
