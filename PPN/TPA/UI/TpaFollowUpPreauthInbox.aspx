<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TpaFollowUpPreauthInbox.aspx.cs" Inherits="PPN_TPA_UI_TpaFollowUpPreauthInbox"
ValidateRequest="false" EnableEventValidation="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Claim Inbox</title>
<link rel="stylesheet" href="../../../Style.css" type="text/css" />
<link type="text/css" href="../../../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = ''; 
var x=400;
var y=140; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
function Validatesearch()
{
    var IsValid = false;
    if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
     IsValid = true;
 }
 if (document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
        IsValid = true;
    }
    if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
        IsValid = true;
    }

    if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
        IsValid = true;
    }
    if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
        IsValid = true;
    }
    if (document.getElementById('<%=DdlPkgCategory.ClientID%>').value != '0') {
        IsValid = true;
    }
    if (document.getElementById('<%=statusDDL.ClientID%>').value != 'Select PreAuth Status') {
        IsValid = true;
    }
    if (document.getElementById('<%=DdlPkgCategory.ClientID%>').value != '0') {
        IsValid = true;
    }
    if (!IsValid) {
        alert("Please Enter correct value for search");
    }
    if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length != 22) {
        alert("Please Enter URN (22 digit)");
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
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
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCardNo.ClientID%>").value, "Card No");
    }
    return IsValid;

}
</script>
    				 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off"  >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="100%" class="content">
<tr>
<td colspan="4" class="gridheader">
PreAuth Inbox
</td>
</tr>

<tr>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label4" runat="server" >Ref No.</asp:Label></td>
<td style="width:25%;"><input id="txtRefNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
<td style=" width:25%;" class="contentbold"><asp:Label ID="LblSearchH" runat="server" >Name</asp:Label></td>
<td style="width:25%;"><input id="txtname" type="text" runat="server" style="width:98%" maxlength="30" /></td>
</tr>

<tr>
<td style=" width:25%;" class="contentbold"><asp:Label ID="Label1" runat="server" >URN No.</asp:Label></td>
<td style="width:25%;"><input id="txtUrnNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label2" runat="server" >Card No.</asp:Label></td>
<td style="width:25%;"><input id="txtCardNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
</tr>

<tr>
<td style=" width:25%;" class="contentbold"><asp:Label ID="Label3" runat="server" >Hospital</asp:Label></td>
<td style="width:25%;"><asp:DropDownList ID="ddltpa" runat="server" Width="100%" CssClass="content" ></asp:DropDownList></td>
<td style="width:25%;" class="contentbold"><asp:Label ID="LabelPkgCategory" runat="server" >Package Category</asp:Label></td>
<td style="width:25%;"><asp:DropDownList ID="DdlPkgCategory" runat="server" Width="98%" CssClass="content" ></asp:DropDownList></td>
</tr>

<tr>
<td class="contentbold" >Status</td>
<td >
<asp:DropDownList ID="statusDDL" runat="server" Width="48%" CssClass="content"></asp:DropDownList> 
    </td>
<td align="left" class="contentbold">&nbsp;</td>
<td align="left" >
<asp:ImageButton ID="ImageButton2" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" runat="server" ImageUrl="../../../images/search.gif"></asp:ImageButton>
</td>
</tr>
<tr>
<td >
<asp:DropDownList ID="DDLtpaZone" runat="server" Width="100%" CssClass="content" >
</asp:DropDownList></td>
<td colspan="3" >
<input id="BTNunprocessed" type="button" class="formbutton" value="Unprocessed" runat="server" onserverclick="BTNunprocessed_ServerClick" />&nbsp;
<input id="BTNprocessed" type="button" class="formbutton" value="Processed" runat="server" onserverclick="BTNprocessed_ServerClick" />&nbsp;
<input id="btnall" type="button" value="All Transactions" class="formbutton" runat="server" onserverclick="btnall_ServerClick" /></td>
</tr>
<tr>
<td colspan="4" >
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="dgrdsearch" runat="server" Width="100%" 
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
CaptionAlign="Left" AllowPaging="True" OnPageIndexChanging="dgrdsearch_PageIndexChanging" DataSourceID="ObjectDataSource1" OnRowDataBound="dgrdsearch_RowDataBound" OnRowCommand="dgrdsearch_OnRowCommand" PageSize="10" DataKeyNames="refno">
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
<asp:ImageButton runat="server" ID="ImgLock"/>
<asp:HyperLink NavigateUrl="" id="HlinkBlock" runat="server" ForeColor="red"  Visible="false" Target="_blank" ></asp:HyperLink>
<asp:Button id="lnkUnLock" text="UnLock" runat="server"   Visible="false" CommandName="UnLock"  CssClass="formbutton" Width="55px"></asp:Button> 
</ItemTemplate>
<ItemStyle HorizontalAlign="Center" />
<HeaderStyle HorizontalAlign="Center" />
</asp:TemplateField>
<asp:TemplateField HeaderText="Mail" visible="false">
<ItemTemplate>
<asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument=""/>
</ItemTemplate>
<ItemStyle HorizontalAlign="Center" />
<HeaderStyle HorizontalAlign="Center" />
</asp:TemplateField>
<asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
DataNavigateUrlFormatString="TPADetails.aspx?refno={0}" SortExpression="refno" />
<asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name" />
<asp:BoundField HeaderText="Zone" DataField="tpazone" SortExpression="tpazone" />
<asp:BoundField HeaderText="Hospital" DataField="hospname" SortExpression="hospname" ></asp:BoundField>
<asp:BoundField HeaderText="Submit Time" DataField="Adate" SortExpression="datetime_new" />
<asp:BoundField HeaderText="Process Time" DataField="processtime" SortExpression="AUTHORIZEDTIME_NEW" />
<asp:BoundField HeaderText="Preauth Status" DataField="status" SortExpression="status"  ItemStyle-Font-Bold="true" />
<asp:BoundField HeaderText="App Amt." DataField="TOTALAPPAMOUNT" SortExpression="TOTALAPPAMOUNT" >
<ItemStyle ForeColor="Blue" />
</asp:BoundField>
<asp:BoundField DataField="mailstatus" Visible="False" />
<asp:BoundField DataField="lastpostedby" Visible="False" />
<asp:BoundField HeaderText="Validation"  DataField="VREMARKS" SortExpression="VREMARKS" Visible="false"  >
<ItemStyle ForeColor="DarkGreen" />
</asp:BoundField>
<asp:BoundField HeaderText="Aging (days hh:mi:ss)"  DataField="AGING" SortExpression="AGING" > 
</asp:BoundField>
<asp:BoundField HeaderText="Total Aging (days hh:mi:ss)"  DataField="TOTAGING" SortExpression="TOTAGING" > 
</asp:BoundField>
<asp:BoundField HeaderText="Corporate" DataField="pr_corp" SortExpression="pr_corp" />
<asp:BoundField HeaderText="Package Name" DataField="PACKAGE_PRO" SortExpression="PACKAGE_PRO" />
<asp:BoundField HeaderText="Package Category" DataField="PKG_CATEGORY" SortExpression="PKG_CATEGORY"/>
</Columns>
<HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BTNUnProcessed" /> 
<asp:AsyncPostBackTrigger ControlID="BTNprocessed" /> 
<asp:AsyncPostBackTrigger ControlID="btnall" /> 
<asp:AsyncPostBackTrigger ControlID="ImageButton2" />
<asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
<asp:AsyncPostBackTrigger ControlID="statusDDL" />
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
</form>
</body>
</html>
