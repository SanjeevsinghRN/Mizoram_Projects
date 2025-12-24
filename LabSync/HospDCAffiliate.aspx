<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospDCAffiliate.aspx.cs" EnableSessionState="ReadOnly" Inherits="HospDCAffiliate" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> HMS: Print Header Footer Manage </title>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=300;
var y=100;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 

    function Validatesearch() {
        if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
            alert("Please Enter Search Input of atleast 3 Character");
            document.getElementById('<%=Textsearch.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search Text")) {
                return false;
            }
        }
    }
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultbutton="Btnsearch" defaultfocus="Textsearch" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 
 <div style="width:100%" >
 <table style="width:100%"><tr><td style="height:500px; vertical-align:top">
 <div style="width:100%;text-align:center">
 <div style="width:100%;" class="headerContent"> Hospital Affiliation with Diagnostic Center</div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click"/>
 <br /><br />
 </div>
 
 <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView CssClass="content" ID="GVDCAff" runat="server" Width="100%" PageSize="25" OnPageIndexChanging="GVDCAff_OnPageIndexChanging" OnRowDataBound="GVDCAff_OnRowDataBound" 
 AutoGenerateColumns="False" AllowPaging="true" AllowSorting="False" DataKeyNames="ENABLED,DBOPERATION"  OnSelectedIndexChanged="GVDCAff_OnSelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="HOSPNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="HOSPCODE" HeaderText="Entity Code" />
 <asp:CommandField ShowSelectButton="true" SelectText="Enable" HeaderText="Enable" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
</div>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="Btnsearch" />
</Triggers>
</asp:UpdatePanel>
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
<div class="header">Updating...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</td></tr></table>
</div> 

 
</form>
</body>
</html>
