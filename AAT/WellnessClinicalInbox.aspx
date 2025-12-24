<%@ Page Title="" Language="C#" MasterPageFile="~/AAT/HS_Wellness_User.master" AutoEventWireup="true" CodeFile="WellnessClinicalInbox.aspx.cs" Inherits="AAT_WellnessClinicalInbox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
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


<table width="100%" class="content">
<tr>
<td colspan="4" class="gridheader">
Wellness Checkup Report Inbox
</td>
</tr>

<tr>
 <td class="contentbold" style="width:25%;">Report Ref No</td>
 <td style="width:25%;"><asp:TextBox ID="txtReportRefno" MaxLength="30"  runat="server"></asp:TextBox></td>
 <td style="width:25%;" class="contentbold">Patient Name </td>
 <td style="width:25%;"><asp:TextBox ID="txtPatientName" MaxLength="150"  runat="server"></asp:TextBox></td>
 </tr>

<tr>
 <td class="contentbold" style="width:25%;">PIN</td>
 <td style="width:25%;"><asp:TextBox ID="txtRefno" MaxLength="30"  runat="server"></asp:TextBox></td>
 <td style="width:25%;" class="contentbold">Aadhaar No </td>
 <td style="width:25%;"><asp:TextBox ID="txtAadhaarNo" MaxLength="150" TextMode="Password"   runat="server"></asp:TextBox></td>
 </tr>
 <tr >
 <td style="width:25%;" class="contentbold">Mobile No </td>
 <td style="width:25%;"><asp:TextBox ID="txtMobile" runat="server" MaxLength="10"></asp:TextBox></td>
 <td style="width:25%;" class="contentbold">Payer/TPA</td>
 <td style="width:25%;"><asp:DropDownList ID="ddltpa" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList></td>
 </tr>

     


<tr>
<td></td>
<td></td>
<td></td>
<td><asp:ImageButton ID="ImageButton2" OnClientClick="return Validatesearch();" OnClick="BtnSearch_Click" runat="server" ImageUrl="../images/search.gif"></asp:ImageButton>
</td>
</tr>

<tr>
<td colspan="4" >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"   OnRowDataBound="dgrdsearch_RowDataBound"
CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" PageSize="10" DataKeyNames="REFNO">
<Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr No.
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
<asp:HyperLinkField DataTextField="REFNO" HeaderText="PIN" DataNavigateUrlFields="REFNO,REPORTREFNO"
DataNavigateUrlFormatString="WellnessClinical.aspx?REFNO={0}&amp;REPORTREFNO={1}" SortExpression="REFNO" />
    <asp:HyperLinkField DataTextField="REPORTREFNO" HeaderText="Report Refno" DataNavigateUrlFields="REFNO,REPORTREFNO"
DataNavigateUrlFormatString="WellnessClinical.aspx?REFNO={0}&amp;REPORTREFNO={1}" SortExpression="REFNO" />
<%--<asp:BoundField HeaderText="REPORTREFNO" DataField="REPORTREFNO" SortExpression="REPORTREFNO" />--%>
    <asp:BoundField HeaderText="PATIENT_NAME" DataField="PATIENT_NAME" SortExpression="PATIENT_NAME" />
<%--<asp:BoundField HeaderText="PATIENT_DISTRICT" DataField="PATIENT_DISTRICT" SortExpression="PATIENT_DISTRICT" />--%>

    <asp:BoundField HeaderText="HEIGHTS" DataField="HEIGHTS" SortExpression="HEIGHTS" />
    <asp:BoundField HeaderText="WEIGHTS" DataField="WEIGHTS" SortExpression="WEIGHTS" />
    <asp:BoundField HeaderText="BMI" DataField="BMI" SortExpression="BMI" />
    <asp:BoundField HeaderText="BP" DataField="BPS" SortExpression="BP" />
    <asp:BoundField HeaderText="PR" DataField="PR" SortExpression="PR" />
<asp:BoundField HeaderText="SUBMIT_STATUS" DataField="SUBMIT_STATUS" SortExpression="SUBMIT_STATUS" />
<asp:BoundField HeaderText="SUBMIT_BY" DataField="SUBMIT_BY" SortExpression="SUBMIT_BY" ></asp:BoundField>
<asp:BoundField HeaderText="SUBMIT_DATE" DataField="SUBMIT_DATE" SortExpression="SUBMIT_DATE" />
</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ImageButton2" />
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
<div class="header">Loading...</div>
<div class="body">
<img src="../../../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel> 
</td>
</tr>
</table>
</asp:Content>

