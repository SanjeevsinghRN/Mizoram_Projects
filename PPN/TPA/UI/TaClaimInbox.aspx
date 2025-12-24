<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaClaimInbox.aspx.cs" Inherits="PPN_TPA_UI_TaClaimInbox"
    MasterPageFile ="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false" Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="ClaimsInbox" runat="server">
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js"></script>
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
function Validatesearch() {
    var IsValid = false;
    if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 2) {
            IsValid = true;
        }
        if (document.getElementById('<%=txtname.ClientID%>').value.length > 2) {
            IsValid = true;
        }
        if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 2) {
            IsValid = true;
        }
        if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 2) {
            IsValid = true;
        }
        if (document.getElementById('<%=ddltpa.ClientID%>').value != 'All') {
            IsValid = true;
        }
        if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select Claims Status') {
            IsValid = true;
        }
        if (document.getElementById('<%=DdlPkgCategory.ClientID%>').value != '0') {
            IsValid = true;
        }
        if (document.getElementById('<%=Ddlpkgsubcategory.ClientID%>').value != '0') {
            IsValid = true;
        }
        if (!IsValid) {
            alert("Please Enter correct value for search");
        }

        if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
        }
        if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
        }
        if (IsValid && document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
        }
        if (IsValid && document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Card No");
        }
        return IsValid;
    }

    function loadRevertClaimsStatus(reqtype, refno, Patientname) {
        dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/ClaimsRevert.aspx?reqtype=" + reqtype + "&refno=" + refno + "&Patientname=" + Patientname + "", "Revert Claims Status", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
    }

</script>
<table style="width:100%;" class="content">
<tr>
<td colspan="4" class="gridheader">
Claims Inbox
</td>
</tr>

<tr>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label3" runat="server" >Ref No.</asp:Label></td>
<td style="width:25%;"><input id="txtRefNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
<td style=" width:25%;" class="contentbold"><asp:Label ID="Label1" runat="server" >Name</asp:Label></td>
<td style="width:25%;"><input class="content" id="txtname" type="text" runat="server" style="width:98%"/></td>
</tr>

<tr>
<td style=" width:25%;" class="contentbold"><asp:Label ID="Label2" runat="server" >TA URN No.</asp:Label></td>
<td style="width:25%;"><input id="txtUrnNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label4" runat="server" >Card No.</asp:Label></td>
<td style="width:25%;"><input id="txtCardNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
</tr>

<tr>
<td style="width:25%;" class="contentbold" ><asp:Label ID="Label5" runat="server" >Hospital</asp:Label></td>
<td style="width:25%;"><asp:DropDownList ID="ddltpa" runat="server" Width="100%" CssClass="content" ></asp:DropDownList></td>
<td class="contentbold" style="width:25%;"><asp:Label ID="LabelPkgCategory" runat="server">Package Category</asp:Label></td>
<td style="width:25%;"><asp:DropDownList ID="DdlPkgCategory" runat="server" Width="98%" CssClass="content" ></asp:DropDownList></td>
</tr>

<tr>
<td class="contentbold" ><asp:Label ID="Label6" runat="server" >Status</asp:Label></td>
<td ><asp:DropDownList ID="statusDDL" runat="server" Width="100%" CssClass="content"></asp:DropDownList></td>
<td style="width:25%;" class="contentbold"><asp:Label ID="LblPkgSubcategory" runat="server" >Package Sub-Category</asp:Label>
</td><td style="width:25%;"><asp:DropDownList ID="Ddlpkgsubcategory" runat="server" Width="98%" CssClass="content" ></asp:DropDownList></td>
</tr>

<tr>
<td>
<asp:DropDownList ID="DDLtpaZone" runat="server" Width="100%" CssClass="content" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged">
</asp:DropDownList></td>
<td colspan="2" >
<asp:Button ID="BTNsub" runat="server" Text="Submitted" CssClass="formbutton" OnClick="BTNsub_Click" Visible="false" />
&nbsp;
<asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" OnClick="BTNUnProcessed_Click" />&nbsp;
&nbsp;<asp:Button ID="BTNProcessed" runat="server" Text="Processed" CssClass="formbutton" OnClick="BTNProcessed_Click" />
</td>
<td><asp:ImageButton ID="BTNsearch" runat="server" ImageUrl="../../../images/search.gif" OnClientClick="return Validatesearch();" OnClick="BTNsearch_Click1"></asp:ImageButton></td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" DataSourceID="ObjectDataSource2" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" 
AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging1" PageSize="20" OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_OnRowCommand" DataKeyNames="refno">
<Columns>
<asp:TemplateField>
<HeaderTemplate>
Sr.#
</HeaderTemplate>
<ItemTemplate>
<%# Container.DataItemIndex + 1 %>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Lock" >
<ItemTemplate>
<asp:Image runat="server" ID="ImgLock" />
<asp:HyperLink NavigateUrl="" id="HlinkBlock" runat="server" ForeColor="red"  Visible="false" Target="_blank" ></asp:HyperLink>
<asp:Button id="lnkUnLock" text="UnLock" runat="server"   Visible="false" CommandName="UnLock"  CssClass="formbutton" Width="55px"></asp:Button> 
</ItemTemplate>
<ItemStyle HorizontalAlign="Center" />
<HeaderStyle HorizontalAlign="Center" />
</asp:TemplateField>

<%--Karthick changed on flagging start 21-04-2014--%>
<asp:TemplateField HeaderText="Msg" visible="true">
<ItemTemplate>

<asp:ImageButton runat="server" ID="imgbtn_msg" ImageUrl="~/images/blank.png" CommandName="" CommandArgument=""/>
<asp:ImageButton runat="server" ID="imgbtn_msgU" ImageUrl="~/images/blank.png" CommandName="" CommandArgument=""/>
<asp:ImageButton runat="server" ID="imgbtn_msgD" ImageUrl="~/images/blank.png" CommandName="" CommandArgument=""/>
</ItemTemplate>
<ItemStyle HorizontalAlign="Center" />
<HeaderStyle HorizontalAlign="Center" />
</asp:TemplateField>
<%--Karthick changed on flagging end 21-04-2014--%>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="~/CGHS/ClaimTA.aspx?refno={0}" SortExpression="refno" />
<asp:BoundField HeaderText="Patient Name"  DataField="pr_name" SortExpression="pr_name" >
<ItemStyle Width="120px" />
</asp:BoundField>
<asp:BoundField HeaderText="Card No" DataField="pr_polno" SortExpression="pr_polno" /> 
<asp:BoundField HeaderText="Zone" DataField="tpazone" SortExpression="tpazone" />
<asp:BoundField HeaderText="Hospital" DataField="hospname" SortExpression="hospname" > <ItemStyle Width="130px" />
</asp:BoundField>
<asp:BoundField HeaderText="Submit Time" DataField="CLAIMSUBMIT_DATE" SortExpression="CLAIMSUBTIME" ></asp:BoundField>
<asp:BoundField HeaderText="Process Time" DataField="CLAIMPROCESS_DATE" SortExpression="CLAIMPROTIME" />
<asp:BoundField HeaderText="Claim Status" DataField="CLAIMSTATUS" SortExpression="CLAIMSTATUS" />
<asp:BoundField HeaderText="App Amt." DataField="claimappamount" SortExpression="claimappamount" />
<asp:TemplateField Visible="false">
<ItemTemplate>
<asp:LinkButton ID="BtnPrint" OnClick="BtnPrint_OnClick" runat="Server" Text="Print" OnDataBinding="BtnPrint_DataBinding">
</asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Select" Visible="false">
<ItemTemplate>
<asp:Label ID="lblHid" Text='<%# Eval("HID") %>' runat="server"></asp:Label>
</ItemTemplate> 
</asp:TemplateField>   
<asp:BoundField HeaderText="Aging (Days)"  DataField="AGING" SortExpression="AGINGSORT" > </asp:BoundField>
<asp:BoundField HeaderText="Total Aging (Days)"  DataField="TOTAGING" SortExpression="TOTAGINGSORT"> </asp:BoundField>
<asp:BoundField HeaderText="Package" DataField="PACKAGE_PRO" SortExpression="PACKAGE_PRO" />
<asp:BoundField HeaderText="Category" DataField="PKG_CATEGORY" SortExpression="PKG_CATEGORY"/>
<%--Karthick changed on flagging start 21-04-2014--%>
<asp:BoundField DataField="INT_MSG_STATUS" Visible="False" />
<asp:BoundField DataField="INT_MSG_LASTPOSTEDBY" Visible="False" />
<asp:BoundField DataField="HIST_TABLE_SIZE" Visible="False" />
<asp:TemplateField>
   <HeaderTemplate>Revert</HeaderTemplate>
   <ItemTemplate>
   <asp:HyperLink ID="lnkRevert" runat="server" Text="Revert" NavigateUrl="" /> 
   </ItemTemplate>
</asp:TemplateField>
<%--Karthick changed on flagging end 21-04-2014--%>
</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" /> 
<asp:AsyncPostBackTrigger ControlID="BTNprocessed" /> 
<asp:AsyncPostBackTrigger ControlID="BTNsub"/> 
<asp:AsyncPostBackTrigger ControlID="BTNsearch" />
<asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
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

