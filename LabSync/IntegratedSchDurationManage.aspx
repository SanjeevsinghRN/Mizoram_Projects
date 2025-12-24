<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IntegratedSchDurationManage.aspx.cs" Inherits="IntegratedSchDurationManage" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity: Integrated Appointment Schedule Duration Manage </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

<script type="text/javascript" language="javascript">
function onUpdating()
{
var pnlPopup = $get('<%=this.pnlPopup.ClientID%>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=50;
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}

function onUpdated() 
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = 'none';
} 
</script>
<script language="javascript" type="text/javascript">

    function Validate() {
        var entity = document.getElementById("<%=DdlEntity.ClientID%>");
        var txtAR = document.getElementById("<%=TxtDurAR_R.ClientID %>");
        var txtCon = document.getElementById("<%=TxtDurR_Con.ClientID %>");
        if (entity.value == "Select Entity") {
            alert("Please Select Entity");
            document.getElementById("<%=LblMsg.ClientID%>").innerHTML = '';
            entity.focus();
            return false;
        }

        if (txtAR.value.length < 1) {
            alert("Please Enter AR Unit-R Unit Duration");
            txtAR.focus();
            return false;
        }

        if (document.getElementById('<%=TxtDurAR_R.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=TxtDurAR_R.ClientID%>").value, "AR Unit-R Unit Duration")) {
                return false;
            }
        }

        if (txtCon.value.length < 1) {
            alert("Please Enter R Unit-Consultation Unit Duration");
            txtCon.focus();
            return false;
        }

        if (document.getElementById('<%=TxtDurR_Con.ClientID%>').value.length > 0) {
            if (!isNumeric(document.getElementById("<%=TxtDurR_Con.ClientID%>").value, "R Unit-Consultation Unit Duration")) {
                return false;
            }
        }
    }

</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultfocus="DdlEntity">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%;" class="headerContent"> Entity: Integrated Appointment Schedule Duration Manage</div>
 <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="headerContent2">
 <td class="contentbold" style="width:40%;">
 Entity<sup>*</sup>
 </td>
 <td class="contentbold" style="width:30%;">
 Duration: AR Unit - R Unit (Minutes)<sup>*</sup>
 </td>
 <td class="contentbold" style="width:30%;">
 Duration: R Unit - Consultation Unit (Minutes)<sup>*</sup>
 </td>
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="DdlEntity" runat="server" CssClass="content" AutoPostBack="true" />
 </td>
 <td class="contentbold" style="width:30%;">
 <asp:TextBox ID="TxtDurAR_R" MaxLength="4" runat="server"></asp:TextBox>
 </td>
 <td class="contentbold" style="width:30%;">
 <asp:TextBox ID="TxtDurR_Con" MaxLength="4" runat="server"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="3">
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Save" Width="100px" OnClick="BtnSave_Click" OnClientClick="return Validate();" />
 </td>
 </tr>
 <tr>
 <td colspan="3" style="height:300px; vertical-align:top">
 <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVEntitySch" runat="server" EnableViewState="true" Width="100%" 
  AutoGenerateColumns="False" AllowPaging="true" PageSize="20" AllowSorting="False"
   OnSelectedIndexChanged="GVEntitySch_OnSelectedIndexChanged" OnPageIndexChanging="GVEntitySch_OnPageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" />
 <asp:BoundField DataField="AR_R_UNIT" HeaderText="Duration: AR Unit - R Unit" />
 <asp:BoundField DataField="R_CONSULT_UNIT" HeaderText="Duration: R Unit - Consultation Unit" /> 
 <asp:CommandField ShowSelectButton="true" SelectText="Update" HeaderText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnSave" />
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
<div class="header">Updating...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
 </td>
 </tr>
 </table>
 </ContentTemplate>
  <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVEntitySch" /> 
 </Triggers>
 </asp:UpdatePanel>
</form>
</body>
</html>
