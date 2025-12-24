<%@ Page Title="" Language="C#" MasterPageFile="~/Payer/HS_Enrollment_Data.master" AutoEventWireup="true" CodeFile="LGD_MIS_Village.aspx.cs" Inherits="Payer_LGD_MIS_Taluk" %>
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
    <td style="width:25%" ></td>
    <td style="width:25%" class="contentbold">District : <asp:Label ID="lblDistrict" runat="server" /></td>
    <td class="contentbold">Taluk : <asp:Label ID="lblTaluk" runat="server" /></td>
    <td></td>   
</tr>

<tr>
    <td colspan="4" align="right">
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
    <td colspan="4" style="width:85%" align ="center"><strong style="font-size:larger">MIS Report </strong></td>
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
            <asp:BoundField HeaderText="Village Code" DataField="Village_Code" ></asp:BoundField>
            <asp:BoundField HeaderText="VILLAGE NAME" DataField="VILLAGE_NAME" ></asp:BoundField>
            
            <asp:HyperLinkField DataTextField="cnt" HeaderText="Count" DataNavigateUrlFields="Village_Code" 
                        DataNavigateUrlFormatString="MIS_LGD_Village.aspx?district={0}" SortExpression="VILLAGE_NAME" />

             <asp:BoundField HeaderText="District_Code" DataField="District_Code" Visible="false" ></asp:BoundField>
             <asp:BoundField HeaderText="Sub_District_Code" DataField="Sub_District_Code" Visible="false" ></asp:BoundField>

        </Columns>
        </asp:GridView>
    </contenttemplate>   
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