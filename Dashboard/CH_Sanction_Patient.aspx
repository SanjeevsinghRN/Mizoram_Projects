<%@ Page Title="" Language="C#" MasterPageFile="~/DashBoard/HS_Report_User.master" AutoEventWireup="true" CodeFile="CH_Sanction_Patient.aspx.cs" Inherits="DashBoard_CH_Sanction_Patient" %>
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
    <td style="width:25%" class="contentbold">Zone</td>
    <td style="width:25%"><asp:DropDownList ID="ddlDistrict" CssClass="textbox" runat="server"></asp:DropDownList></td>
    <td class="contentbold" style="width:25%"><asp:Label ID="lblAge" runat="server" Text="Age" Visible="false" /></td>
    <td style="width:25%">
        <asp:DropDownList ID="ddlAge" runat="server" Visible="false" CssClass="textbox">
        <asp:ListItem Value="All">All</asp:ListItem>
        <asp:ListItem Value="0-5">0-5</asp:ListItem>
        <asp:ListItem Value="6-13">6-13</asp:ListItem>
        <asp:ListItem Value="14-19">14-19</asp:ListItem>
        <asp:ListItem Value="20-60">20-60</asp:ListItem>
        <asp:ListItem Value="61-1000">Above 60</asp:ListItem>
        </asp:DropDownList>
    </td>   
</tr>

<tr >
    <td class="contentbold">Hospital</td>
    <td><asp:DropDownList ID="DdlProvider" runat="server" CssClass="textbox" ></asp:DropDownList></td>
    <td class="contentbold">Owner Type</td>
    <td> <asp:DropDownList ID="ddlOwnerType" runat="server"  CssClass="textbox"></asp:DropDownList>
    </td>
</tr>

<tr>
    <td class="contentbold">Caste</td>
    <td><asp:DropDownList ID="ddlCaste" runat="server" CssClass="textbox"></asp:DropDownList>  </td>
    <td style="width:25%" class="contentbold">Gender</td>
    <td style="width:25%"><asp:DropDownList ID="ddlGender" CssClass="textbox" runat="server"></asp:DropDownList></td>
</tr>

<tr>
    <td class="contentbold">Report Type</td>
    <td><asp:DropDownList ID="ddlReportType" runat="server" Enabled="false" CssClass="textbox">
        <asp:ListItem Value="patient">Patient List</asp:ListItem>
        </asp:DropDownList></td>
   <td class="contentbold">RefNo Prefix</td>
   <td><asp:DropDownList ID="ddlRefNoPrefix" runat="server" CssClass="textbox"></asp:DropDownList></td>
</tr>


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
        <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" CssClass="btnsmallstyle" /> 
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
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">CH Sanction Patient Report </strong></td>
</tr>

<tr>
    <td colspan="4">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <contenttemplate> 
        <asp:GridView CssClass="content" ID="gvReport" runat="server" Width="100%" 
        AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" >
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>Sr.#</HeaderTemplate>
                <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Ref No" DataField="Ref No" ></asp:BoundField>
            <asp:BoundField HeaderText="Patient Name" DataField="Patient Name" ></asp:BoundField>
            <asp:BoundField HeaderText="Gender" DataField="Gender" ></asp:BoundField>
            <asp:BoundField HeaderText="Patient Age" DataField="Patient Age" ></asp:BoundField>
            <asp:BoundField HeaderText="Payer Zone" DataField="Payer Zone" ></asp:BoundField>
            <asp:BoundField HeaderText="Hospital" DataField="Hospital" ></asp:BoundField>
            <asp:BoundField HeaderText="Caste" DataField="Member Caste/Category" ></asp:BoundField>
            <asp:BoundField HeaderText="Card No" DataField="Card No" ></asp:BoundField>
            <asp:BoundField HeaderText="Patient TPA ID" DataField="Patient TPA ID" ></asp:BoundField>
            <asp:BoundField HeaderText="Patient Address" DataField="Patient Address" ></asp:BoundField>
            <asp:BoundField HeaderText="Patient Village" DataField="Patient Village" ></asp:BoundField>
            <asp:BoundField HeaderText="Pincode" DataField="PINCODE" ></asp:BoundField>
            <asp:BoundField HeaderText="Patient Mobile" DataField="Patient Mobile" ></asp:BoundField>
            <asp:BoundField HeaderText="Authorized Time" DataField="Authorized Time" ></asp:BoundField>
            <asp:BoundField HeaderText="Package" DataField="Package/Procedure Name" ></asp:BoundField>
            <asp:BoundField HeaderText="Final App Amt" DataField="Final App Amt" ></asp:BoundField>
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