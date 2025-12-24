<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocUserIds.aspx.cs" Inherits="hConnect_DocUserIds" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> Manage Doctor User ID </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">

function onUpdating(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';

var x=400;
var y=50; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() {
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
</script>
<script language="javascript" type="text/javascript">
function ValidateSearchInput()
{
    if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
        alert("Please Enter Search Input of atleast 3 Character");
        document.getElementById('<%=Textsearch.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search Text")) {
                return false;
            }
        }
    return true;
}
</script>
 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultfocus="Textsearch" defaultbutton="BtnSearch">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div class="headerContent" style="text-align:center;width:100%"> Consultant User ID Management
 </div>
 <table style="text-align:left;width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr> 
 <td colspan="2" align="center" style="height:50px"> 
 <asp:TextBox ID="Textsearch" runat="server" Width="350px"></asp:TextBox>&nbsp;
 <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return ValidateSearchInput();" OnClick="BtnSearch_Click" />
 </td> 
 </tr>
 <tr>
 <td colspan="2" class="content" align="left" style="width: 100%; height:500px; vertical-align:top" >
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
 
 <asp:GridView CssClass="content" ID="GridViewDoctor" runat="server" Width="100%" DataKeyNames="ISUSERACTIVE,HOSPCODE,ENTITYTYPE"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" PageSize="20" AllowPaging="True"
 CaptionAlign="Left" OnPageIndexChanging="GridViewDoctor_PageIndexChanging" OnRowDataBound="GridViewDoctor_OnRowDataBound" OnRowCommand="GridViewDoctor_OnRowCommand" OnSorting="GridViewDoctor_Sorting" >
 <Columns>
 <asp:BoundField DataField="CONSULTANTNAME" HeaderText="Consultant" SortExpression="CONSULTANTNAME"/>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Hospital" Visible="false" SortExpression="ENTITYNAME"/>
 <asp:BoundField DataField="MEDICALSPECIALITY" HeaderText="Speciality" SortExpression="MEDICALSPECIALITY"/>
 <asp:BoundField DataField="MOBILE" HeaderText="Mobile" SortExpression="MOBILE"/>
 <asp:BoundField DataField="STATUS" HeaderText="Active"/>
 <asp:BoundField DataField="userexist" HeaderText="User ID" SortExpression="userexist"/>
<asp:ButtonField CommandName="Create" Text="Create" HeaderText="Create" ButtonType="Link" />
 <asp:ButtonField CommandName="Disable" Text="Disable" HeaderText="Disable" ButtonType="Link" />
 <asp:TemplateField Visible="false">
<ItemTemplate>
<asp:Label ID="lblUserId" runat="server" Text='<%# Eval("USERID") %>'></asp:Label>
</ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField Visible="false">
<ItemTemplate>
<asp:Label ID="lblEmailId" runat="server" Text='<%# Eval("email") %>'></asp:Label>
</ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 </asp:GridView>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSearch"></asp:AsyncPostBackTrigger>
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
