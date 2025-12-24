<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CST_Affiliation.aspx.cs" Inherits="LabSync_ServiceTypeAffiliation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Service Type Affiliation</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
function onUpdating(){ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
var gridView = $get('<%= this.GridAff.ClientID %>'); 

pnlPopup.style.display = '';	 
var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

var x=gridViewBounds.x;
var y=gridViewBounds.y+50; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {

var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

pnlPopup.style.display = 'none';
} 

function ValidateFields()
 {
 if(document.getElementById('<%=DDLPayer.ClientID%>').value=="0")
 {
 alert("Please Select Payer");
 document.getElementById("<%=DDLPayer.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=DDLProvider.ClientID%>').value=="0")
 {
 alert("Please Select Provider");
 document.getElementById("<%=DDLProvider.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=DDLServiceType.ClientID%>').value=="0")
 {
 alert("Please Select Claim Service Type");
 document.getElementById("<%=DDLServiceType.ClientID%>").focus();
 return false;
 }
 }
</script>
<script type="text/javascript">
    if (document.layers) {
        //Capture the MouseDown event.
        document.captureEvents(Event.MOUSEDOWN);

        //Disable the OnMouseDown event handler.
        document.onmousedown = function () {
            return false;
        };
    }
    else {
        //Disable the OnMouseUp event handler.
        document.onmouseup = function (e) {
            if (e != null && e.type == "mouseup") {
                //Check the Mouse Button which is clicked.
                if (e.which == 2 || e.which == 3) {
                    //If the Button is middle or right then disable.
                    return false;
                }
            }
        };
    }

    //Disable the Context Menu event.
    document.oncontextmenu = function () {
        return false;
    };
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%" >
<tr>
<td style="height:700px; vertical-align:top">
<div style="width:100%;" class="headerContent">Claim Service Type Affiliation</div>
<div id="Div_entitytype" runat="server">
<span class="contentbold" style="display:block; width:20%">Payer :<sup>*</sup></span> <asp:DropDownList ID="DDLPayer" runat="server" CssClass="content" 
AutoPostBack="True" OnSelectedIndexChanged="DDLPayer_SelectedIndexChanged" >
</asp:DropDownList> <br />
</div>

<span class="contentbold" style="display:block; width:20%">Provider :<sup>*</sup></span> 
<asp:DropDownList ID="DDLProvider" runat="server"  AutoPostBack="True"  CssClass="content" OnSelectedIndexChanged="DDLProvider_SelectedIndexChanged">
</asp:DropDownList> 
<br />

<asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<span class="contentbold" id="SpnProvEntityTyp" runat="server"  style="display:block; width:20%">Claim Service Type : <sup>*</sup></span><asp:DropDownList ID="DDLServiceType" runat="server" CssClass="content" ></asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="Savebtn" />
</Triggers>
</asp:UpdatePanel>

<br />
<asp:Button ID="Savebtn" runat="server" Text="Save"  Width="120px" CssClass="formbutton" OnClick="Savebtn_Click" OnClientClick="return  ValidateFields();"/>
<br /> 
<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>  
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GridAff" runat="server" Width="100%"  AllowPaging="true" PageSize="10"
AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
CaptionAlign="Left" DataKeyNames="PAYERCODE,PROVIDERCODE,SERVICETYPE" OnSelectedIndexChanged="GridAff_SelectedIndexChanged"
OnPageIndexChanging="GridAff_PageIndexChanging">
<Columns>
<asp:BoundField DataField="TPANAME" HeaderText="Payer" SortExpression="TPANAME">
</asp:BoundField>
<asp:BoundField DataField="HOSPNAME" HeaderText="Provider" SortExpression="HOSPNAME">
</asp:BoundField>
<asp:BoundField DataField="SERVICETYPE" HeaderText="Service Type" SortExpression="SERVICETYPE">
</asp:BoundField>
<asp:BoundField DataField="CREATEDBY" HeaderText="Created By" SortExpression="CREATEDBY"> 
</asp:BoundField>
<asp:BoundField DataField="CREATEDON1" HeaderText="Created On" SortExpression="CREATEDON1"> 
</asp:BoundField>
<%--<asp:TemplateField HeaderText="Delete">
<ItemTemplate>
<asp:LinkButton ID="lnkBtnDelete" runat="server" CommandName="Delete" Text="Delete"></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>--%>
<asp:CommandField ShowSelectButton="True" SelectText="Delete" /> 
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>

</contenttemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DDLPayer" />
<asp:AsyncPostBackTrigger ControlID="DDLProvider" />
<asp:AsyncPostBackTrigger ControlID="Savebtn" />
<asp:AsyncPostBackTrigger ControlID="GridAff" />
</Triggers>
</asp:UpdatePanel> 
<br />
</td>
</tr>
<tr>
<td> 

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
</form>
</body>
</html>
