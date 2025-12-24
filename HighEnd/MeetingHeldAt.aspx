<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingHeldAt.aspx.cs" Inherits="HighEnd_MeetingHeldAt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> MSHCS : HighEnd</title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<%--<script type="text/javascript" src="../../../jquery-1.2.6.js"></script>--%>
<%--<script type="text/javascript" language="JavaScript" src="../../../CalendarPopup.js"></script>--%>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

    <link rel="stylesheet" href="../js/jquery-ui.css"/>
    <script src="../js/jquery-1.12.4.js"></script>
	<script src="../js/jquery-ui.js"></script>

    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-100:+0"
            });
        });
	</script>
    
<script type="text/javascript" language="javascript">
    function onUpdating() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
        pnlPopup.style.display = '';
        var x = 400;
        var y = 140;
        Sys.UI.DomElement.setLocation(pnlPopup, x, y);
    }
    function onUpdated() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
        pnlPopup.style.display = 'none';
        var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
        pnlLoad.style.display = 'none';
}
    function onLoading() {
        var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
        pnlLoad.style.display = '';
        var x = 400;
        var y = 140;
        Sys.UI.DomElement.setLocation(pnlLoad, x, y);
    }
    function onLoaded() {
        var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
        pnlLoad.style.display = 'none';
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
        pnlPopup.style.display = 'none';
    }
</script>

<script language="javascript" type="text/javascript">
function allownumbers(e) {
        var a = e.charCode;
        if (a == 0) { return; }
        return ((a >= 48 && a <= 57));
}

function InIEvent() {
    $(".date_format").bind("keydown", function (e) {
        if (e.keyCode == 46) {
            return true;
        }
        else {
            return false;
        }
    });

}
$(document).ready(InIEvent);
</script>


</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 

<script type="text/javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
</script>

<table width="100%" style="text-align:left;" class="content">
    
<tr style="width:100%">
<td class="gridheader" colspan="4">Highend Committee Metting</td>
</tr>

<tr id="TR_RefNo" runat="server">
<td  colspan="4" class="gridheader">
 <asp:HyperLink ID="HyperLinkHOME" runat="server" Width="210px" Text="HOME" NavigateUrl="CommitteeMeetingInbox.aspx"></asp:HyperLink> 
</td>
</tr> 

<tr>
<td style="width:25%" class="contentField"><asp:Label ID="lblHospital" runat="server" Text="Payer" /><sup>*</sup></td>
<td style="width:25%"><asp:TextBox ID="TxtHospital" runat="server" Width="98%" Enabled="false"></asp:TextBox></td>
<td style="width:25%" class="contentField"></td>
<td style="width:25%"></td>
</tr>

<tr>
<td class="contentField" style="width:25%">Committee Meeting Date<sup>*</sup></td>
<td style="width:25%"><asp:TextBox id="txtDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" AutoPostBack="true" OnTextChanged="txtDate_TextChanged"  /></td>
<td style="width:25%" class="contentField"></td>
<td style="width:25%"></td>
</tr>

<tr>
<td style="width:25%" class="contentField"><asp:Label ID="Label1" runat="server" Text="Meeting Held At" /><sup>*</sup></td>
<td style="width:25%">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>    
    <asp:TextBox ID="txtHeldAt" runat="server" Width="98%"></asp:TextBox>
    <asp:HiddenField ID="hidHeldAtId" runat="server" />
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVDisease" />
</Triggers>
</asp:UpdatePanel>

    </td>
<td style="width:25%" class="contentField"></td>
<td style="width:25%"></td>
</tr>

<tr>
<td colspan="4" align="center">
<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate> 
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="formbutton" Width="120px" OnClick="BtnSaveYes_Click" />    
    </contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="GVDisease" />
</Triggers>
</asp:UpdatePanel>  
</td>
</tr>


<tr>
    <td colspan="4">        
<asp:UpdatePanel id="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
</contenttemplate>
<Triggers>
<asp:PostBackTrigger ControlID="btnSubmit" />
<asp:AsyncPostBackTrigger ControlID="txtDate" />
<asp:AsyncPostBackTrigger ControlID="GVDisease" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanelMessage">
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
    </td>
</tr>

<tr>
 <td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:GridView CssClass="content" ID="GVDisease" runat="server" Width="100%"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" DataKeyNames="MEETING_HELDAT_ID,MEETING_HELDAT"
    OnSelectedIndexChanged="GVDisease_SelectedIndexChanged" OnRowDataBound="GVDisease_OnRowDataBound" 
    OnRowCommand="GVDisease_RowCommand" OnRowDeleting="GVDisease_RowDeleting">


 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
     
 <asp:BoundField DataField="MEETING_HELDAT" HeaderText="Meeting Held At"></asp:BoundField>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 <asp:ButtonField CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Link" />

 </Columns>
 </asp:GridView>
 </contenttemplate>
<Triggers>
<asp:PostBackTrigger ControlID="btnSubmit" />
<asp:AsyncPostBackTrigger ControlID="txtDate" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
<Animations>
<OnUpdating>
<Parallel duration="0"> 
<ScriptAction Script="onLoading();" /> 
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<ScriptAction Script="onLoaded();" /> 
</Parallel> 
</OnUpdated>
</Animations>
</ajaxToolkit:UpdatePanelAnimationExtender> 
</td>
</tr>

</table>
 
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Saving...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
        <asp:Panel ID="pnlLoad" runat="server" CssClass="progress" style="display:none;">
        <div class="container">
        <div class="header">Loading...</div>
        <div class="body">
        <img src="../imagesNew/activity.gif" alt="" />
        </div>
        </div>
        </asp:Panel>
</form>
</body>
</html>
