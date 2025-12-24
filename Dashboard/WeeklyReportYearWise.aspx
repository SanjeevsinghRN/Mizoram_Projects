<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="WeeklyReportYearWise.aspx.cs" Inherits="DashBoard_WeeklyReportYearWise" %>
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


<tr style="display:none">
    <td class="contentbold">First Submit Date</td>
    <td><asp:TextBox id="txtFromDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" Text="11/01/2017" /></td>
    <td class="contentbold"></td>
    <td></td>
</tr>

<tr>
    <td class="contentbold"></td>
    <td></td>
    <td></td>
    <td align="right"><asp:Button ID="btnSearch" CssClass="btnsmallstyle1" runat="server" Text="Search" OnClick="btnSearch_Click" />
        <asp:Button ID="btnDownload" runat="server" CssClass="btnsmallstyle1" Text="Download" OnClick="btnDownload_Click" /> 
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

<tr class="dashboard_header">
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">Year wise Weekly PreAuth Approved Report </strong></td>
</tr>

<tr>
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <div class="rounded_corners" style="width: 100%">
        <asp:GridView CssClass="content" ID="gvReport" runat="server" Width="100%" 
             ShowFooter="True" AutoGenerateColumns="False" HorizontalAlign="Right" CaptionAlign="Right"
             HeaderStyle-CssClass="textalign" HeaderStyle-ForeColor="White" RowStyle-BackColor="#E1F5FE" 
             AlternatingRowStyle-BackColor="#3bceac"  RowStyle-ForeColor="#3A3A3A" 
             RowStyle-Height="35" HeaderStyle-Height="35" >
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>Sr.#</HeaderTemplate>
                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Year" DataField="Year" ></asp:BoundField>
             <asp:BoundField HeaderText="Week" DataField="Week" ></asp:BoundField>
            
            <asp:BoundField HeaderText="6H_Govt" DataField="6H_Govt" ></asp:BoundField>
            <asp:BoundField HeaderText="7H_Govt" DataField="7H_Govt" ></asp:BoundField>
            <asp:BoundField HeaderText="8H_Govt" DataField="8H_Govt" ></asp:BoundField>
            <asp:BoundField HeaderText="9H_Govt" DataField="9H_Govt" ></asp:BoundField>
            <asp:BoundField HeaderText="X_Govt" DataField="10H_Govt" ></asp:BoundField>

            <asp:BoundField HeaderText="6H_Pvt" DataField="6H_Pvt" ></asp:BoundField>
            <asp:BoundField HeaderText="7H_Pvt" DataField="7H_Pvt" ></asp:BoundField>
            <asp:BoundField HeaderText="8H_Pvt" DataField="8H_Pvt" ></asp:BoundField>
            <asp:BoundField HeaderText="9H_Pvt" DataField="9H_Pvt" ></asp:BoundField>
            <asp:BoundField HeaderText="X_Pvt" DataField="10H_Pvt" ></asp:BoundField>

        </Columns>
        </asp:GridView>
      </div>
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