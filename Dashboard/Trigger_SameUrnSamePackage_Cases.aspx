<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_Trigger.master" AutoEventWireup="true" CodeFile="Trigger_SameUrnSamePackage_Cases.aspx.cs" Inherits="DashBoard_Trigger_SameUrnSamePackage_Cases" %>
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
<table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">


<tr>
    <td style="width:25%" class="contentbold">Zone</td>
    <td style="width:25%"><asp:DropDownList ID="ddlDistrict" CssClass="content" runat="server"></asp:DropDownList></td>
    <td class="contentbold">RefNo Prefix</td>
    <td><asp:DropDownList ID="ddlRefNoPrefix" runat="server"  CssClass="content"></asp:DropDownList></td>   
</tr>

<tr >
    <td class="contentbold">Hospital</td>
    <td><asp:DropDownList ID="DdlProvider" runat="server" CssClass="content" Width="98%"></asp:DropDownList></td>
    <td class="contentbold">Owner Type</td>
    <td> <asp:DropDownList ID="ddlOwnerType" runat="server"  CssClass="content"></asp:DropDownList></td>
</tr>

<tr>
    <td class="contentbold">Caste</td>
    <td><asp:DropDownList ID="ddlCaste" runat="server" CssClass="content"></asp:DropDownList>  </td>
    <td style="width:25%" class="contentbold">Gender</td>
    <td style="width:25%"><asp:DropDownList ID="ddlGender" CssClass="content" runat="server"></asp:DropDownList></td>
</tr>

<tr>
    <td style="width:25%" class="contentbold">Package</td>
    <td style="width:25%" ><asp:DropDownList ID="ddlPackage" runat="server" CssClass="content" Width="98%"></asp:DropDownList> </td>
    <td style="width:25%" class="contentbold">Urn</td>
    <td style="width:25%"><asp:TextBox ID="txtUrn" runat="server"></asp:TextBox></td>
</tr>

<tr>
    <td class="contentbold">Module</td>
    <td><asp:DropDownList ID="ddlModule" runat="server" CssClass="content">
        <asp:ListItem Value="preauth">Preauth</asp:ListItem>
        <asp:ListItem Value="claims">Claims</asp:ListItem>
        <asp:ListItem Value="dc_preauth">DC Preauth</asp:ListItem>
        <asp:ListItem Value="dc_claims">DC Claims</asp:ListItem>
        </asp:DropDownList></td>
    <td style="width:25%" class="contentbold"></td>
    <td style="width:25%"></td>
</tr>

<tr>
    <td class="contentbold">From Date</td>
    <td><asp:DropDownList ID="ddlDate" runat="server" CssClass="content">
        <asp:ListItem Value="FT">First Submit Time</asp:ListItem>
        <asp:ListItem Value="ST">Submit Time</asp:ListItem>
        <asp:ListItem Value="AT">Authorzied Time</asp:ListItem>
        </asp:DropDownList>        
        <asp:TextBox id="txtFromDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
    <td class="contentbold">To Date</td>
    <td><asp:TextBox id="txtToDate" CssClass="date_format" runat="server" style="width: 121px" maxlength="10" /></td>
</tr>

<tr>
    <td class="contentbold"></td>
    <td></td>
    <td></td>
    <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" /> 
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

<tr class="headerContent1">
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">Same Urn Same Package Report </strong></td>
</tr>

<tr>
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <asp:GridView CssClass="content" ID="gvReport" runat="server" Width="100%" 
             ShowFooter="false" OnRowDataBound="gvReport_RowDataBound"
        AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" >
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>Sr.#</HeaderTemplate>
                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="REFNO" DataField="REFNO" ></asp:BoundField>
            <asp:BoundField HeaderText="NAME" DataField="PR_NAME" ></asp:BoundField>
            <asp:BoundField HeaderText="URN" DataField="URN" ></asp:BoundField>
            <asp:BoundField HeaderText="ZONE" DataField="ZONE" ></asp:BoundField>
            <asp:BoundField HeaderText="HOSPITAL" DataField="HOSPNAME" ></asp:BoundField>
            <asp:BoundField HeaderText="STATUS" DataField="STATUS" ></asp:BoundField>
            <asp:BoundField HeaderText="FIRST SUBMIT TIME" DataField="FIRST_SUBMIT_TIME" ></asp:BoundField>
            <asp:BoundField HeaderText="SUBMIT TIME" DataField="SUBMIT_TIME" ></asp:BoundField>
            <asp:BoundField HeaderText="PROCESS TIME" DataField="PROCESS_TIME" ></asp:BoundField>
            <asp:BoundField HeaderText="APPROVED AMOUNT" DataField="APP_AMT" ></asp:BoundField>
            <asp:BoundField HeaderText="PACKAGE" DataField="PACKAGE_PRO" ></asp:BoundField>
            <asp:BoundField HeaderText="CATEGORY" DataField="PKG_CATEGORY" ></asp:BoundField>
        </Columns>
        </asp:GridView>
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