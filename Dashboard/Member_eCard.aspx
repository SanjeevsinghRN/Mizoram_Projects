<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="Member_eCard.aspx.cs" Inherits="DashBoard_Member_eCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    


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
    }
</script>
<table style="width:100%" class="content trbaccolor table" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

<tr>
    <td class="contentbold">From Date</td>
    <td><asp:TextBox id="txtFromDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
    <td class="contentbold">To Date</td>
    <td><asp:TextBox id="txtToDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
</tr>

<tr>
    <td class="contentbold"></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btnsmallstyle" OnClientClick="javascript:$('#divprogress').show();" />
        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="btnsmallstyle"/> 
    </td>
</tr>

<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
</contenttemplate>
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
</td>

</tr>

<tr class="dashboard_header backcolorgreen forecolore">
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">Member eCard Report </strong></td>
</tr>

<tr align="center">
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        
        <table style="width:50%;" class="content">
            <tr>
                <td class="contentbold">Period</td>
                <td class="contentbold">eCard Count</td>                
            </tr>
            <tr>
                <td class="contentbold"><label id="lbleCardPeriod" runat="server"></label></td>
                <td class="contentbold"><label id="lbleCardCount" runat="server"></label></td>
            </tr>           

            <tr>
                 <td class="contentbold"><label id="lbleCardPeriod_Yesterday" runat="server"></label></td>
                 <td class="contentbold"><label id="lbleCardCount_Yesterday" runat="server"></label></td>
            </tr>
        </table>


    </contenttemplate>
    <Triggers>
        <asp:PostBackTrigger ControlID="btnSearch" />
    </Triggers>
    </asp:UpdatePanel>
     <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel2">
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

</table>
 
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Loading...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>

</asp:Content>