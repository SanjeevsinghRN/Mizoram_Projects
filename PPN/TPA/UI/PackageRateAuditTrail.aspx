<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PackageRateAuditTrail.aspx.cs" Inherits="PPN_TPA_UI_PackageRateAuditTrail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<table width="100%">

<tr>
<td class="gridheader" colspan="2" >
Payer Provider Package Rate Audit Trail</td>
</tr>

<tr>
<td class="contentbold" style="width:10%" >Provider Name</td>
<td style="width:35%">
<asp:DropDownList ID="HospitalDDL" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
</td>
</tr>

<tr>
<td class="contentbold" style="width:10%" >Procedure</td>
<td style="width:35%" >
<asp:DropDownList ID="ProcedureDDL" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
</td>
</tr>

<tr>
<td class="contentbold" style="width:10%" ></td>
<td>
<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="formbutton" OnClick="btnSearch_Click" />
<asp:Button ID="btnDownload" runat="server" Text="Download Excel" CssClass="formbutton" OnClick="btnDownload_Click"/>
</td>
</tr>

<tr>
<td colspan="2">
<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView ID="dgrdsearch" runat="server"  AlternatingRowStyle-BackColor="GhostWhite"
AutoGenerateColumns="False" CaptionAlign="Left" 
AllowSorting="false" AllowPaging="false" 
CssClass="content" HorizontalAlign="Left"  Width="100%" >
<Columns>
<asp:BoundField HeaderText="Hospital" DataField="HOSPNAME" SortExpression="HOSPNAME" />
<asp:BoundField HeaderText="Grade" DataField="PROVIDER_GRADE" SortExpression="PROVIDER_GRADE" />
<asp:BoundField HeaderText="Procedure Code" DataField="PROCEDURECODE" SortExpression="PROCEDURECODE" />
<asp:BoundField HeaderText="Name Of Investigation / Treatment Procedure" DataField="PROCEDURE_DESCRIPTION" SortExpression="PROCEDURE_DESCRIPTION"/>
<asp:BoundField HeaderText="Package Rate" DataField="GRADE_RATES" SortExpression="GRADE_RATES"/>
<asp:BoundField HeaderText="Update By" DataField="CREATEDBY" SortExpression="CREATEDBY"/>
<asp:BoundField HeaderText="Update On" DataField="CREATEDON1" SortExpression="CREATEDON1"/>
</Columns>
<HeaderStyle CssClass="gridheaders" HorizontalAlign="Center"/>
<AlternatingRowStyle BackColor="GhostWhite" />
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
</asp:Content>

