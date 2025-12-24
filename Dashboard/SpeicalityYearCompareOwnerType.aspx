<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="SpeicalityYearCompareOwnerType.aspx.cs" Inherits="DashBoard_SpeicalityYearCompareOwnerType" Culture="hi-IN" %>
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
<table style="width:100%" class="content trbaccolor" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">


<tr>
    <td class="contentbold">Compare Year 1</td>
    <td><asp:TextBox id="txtYear1" runat="server" style="width: 121px" maxlength="10" Text="9" CssClass="textbox" /></td>
    <td class="contentbold">Compare Year 2</td>
    <td><asp:TextBox id="txtYear2" runat="server" style="width: 121px" maxlength="10" Text="X" CssClass="textbox" /></td>
</tr>

<%--<tr>
<asp:DropDownList ID="ddlServiceType" runat="server" style="width: 121px" maxlength="10"   CssClass="textbox">
        <asp:ListItem Text="PRE-AUTH" Value="PRE-AUTH" />
        <asp:ListItem Text="CLAIMS" Value="CLAIMS" />
    </asp:DropDownList>

</tr>--%>

     <tr>
            <td class="contentbold">Module
            </td>
            <td>
                <asp:DropDownList ID="ddlServiceType" runat="server" Style="width: 121px" maxlength="10" CssClass="textbox">
                    <asp:ListItem Text="PRE-AUTH" Value="PRE-AUTH" />
                    <asp:ListItem Text="CLAIMS" Value="CLAIMS" />
                </asp:DropDownList>
            </td>
        </tr>

<tr>
    <td class="contentbold"></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" CssClass="btnsmallstyle" runat="server" Text="Search" OnClick="btnSearch_Click" OnClientClick="javascript:$('#divprogress').show();" />
        <asp:Button ID="btnDownload" CssClass="btnsmallstyle" runat="server" Text="Download" OnClick="btnDownload_Click" /> 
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
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">Speciality - Year Compare OwnerType Report </strong></td>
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
             <asp:BoundField HeaderText="CATEGORY" DataField="PKG_CATEGORY" ></asp:BoundField>
            
             <asp:BoundField HeaderText="YEAR1_DME" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR1_DME" ></asp:BoundField>
             <asp:BoundField HeaderText="YEAR1_DME_AMT"  DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR1_DME_AMT" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR2_DME" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR2_DME" ></asp:BoundField>
              <asp:BoundField HeaderText="YEAR2_DME_AMT" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR2_DME_AMT" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR1_DMS" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR1_DMS" ></asp:BoundField>
              <asp:BoundField HeaderText="YEAR1_DMS_AMT" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR1_DMS_AMT" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR2_DMS" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR2_DMS" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR2_DMS_AMT" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR2_DMS_AMT" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR1_PVT" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR1_PVT" ></asp:BoundField>
             <asp:BoundField HeaderText="YEAR1_PVT_AMT" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR1_PVT_AMT" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR2_PVT" DataFormatString="{0:N0}" HtmlEncode="false" DataField="YEAR2_PVT" ></asp:BoundField>
            <asp:BoundField HeaderText="YEAR2_PVT_AMT" DataFormatString="{0:N0}" HtmlEncode="false"  DataField="YEAR2_PVT_AMT"  ></asp:BoundField>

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