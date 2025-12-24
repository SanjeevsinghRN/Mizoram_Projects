<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialityEMRHeaderManage.aspx.cs" Inherits="SpecialityEMRHeaderManage" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>HMS: Speciality EMR Header Manage</title>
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
        var entity = document.getElementById("<%=DdlSpeciality.ClientID%>");
        var txtH1 = document.getElementById("<%=TxtHeader1.ClientID %>");
        var txtH2 = document.getElementById("<%=TxtHeader2.ClientID %>");
        var txtH3 = document.getElementById("<%=TxtHeader3.ClientID %>");
        if (entity.value == "0") {
            alert("Please Select Speciality");
            document.getElementById("<%=LblMsg.ClientID%>").innerHTML = '';
            entity.focus();
            return false;
        }

        if (txtH1.value.length < 3) {
            alert("Please Enter Header: Unit I");
            txtH1.focus();
            return false;
        }

        var spRemarks = new Array("<%=TxtHeader1.ClientID%>", "<%=TxtHeader2.ClientID%>", "<%=TxtHeader3.ClientID%>");
        var spRemarksText = new Array("Header: Unit I", "Header: Unit II", "Header: Unit III");
        for (var i = 0; i < 2; i++) {
            if (document.getElementById(spRemarks[i])) {
                if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                        return false;
                    }
                }
            }
        }

        return true;
    }

function Clear()
{
document.getElementById("<%=LblMsg.ClientID%>").innerHTML='';
}
function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again");
document.getElementById(txtbx).value="";
document.getElementById(txtbx).focus();
return false;
}
}
return true;
}



</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" defaultfocus="DdlEntity">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%;" class="headerContent">HMS: Speciality EMR Header Manage</div>
 <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <table style="width:100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="contentBack">
 <td class="contentbold" style="width:35%;">
 Speciality<sup>*</sup>
 </td>
 <td style="width:65%;">
 <asp:DropDownList ID="DdlSpeciality" runat="server" CssClass="content" />
 </td>
 </tr>
 <tr>
 <td class="contentbold" style="width:30%;">
 Header: Unit I <sup>*</sup>
 </td>
 <td>
 <asp:TextBox ID="TxtHeader1" MaxLength="100" Width="75%" runat="server" onblur="return chkSpecialChars('TxtHeader1');"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentbold" style="width:30%;">
 Header: Unit II
 </td>
 <td>
 <asp:TextBox ID="TxtHeader2" MaxLength="100" Width="75%" runat="server" onblur="return chkSpecialChars('TxtHeader2');"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold" style="width:30%;">
 Header: Unit III
 </td>
 <td>
 <asp:TextBox ID="TxtHeader3" MaxLength="100" Width="75%" runat="server" onblur="return chkSpecialChars('TxtHeader3');"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack"> 
 <td colspan="3">
 <asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Save" Width="100px" OnClick="BtnSave_Click" OnClientClick="return Validate();" />
 </td>
 </tr>
 </table>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GVSpecialityEMR" /> 
 </Triggers>
 </asp:UpdatePanel>
 
 <div style="height:300px; vertical-align:top; width:100%;">
 <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVSpecialityEMR" runat="server" EnableViewState="true" Width="100%" DataKeyNames="MDID" 
  AutoGenerateColumns="False" AllowPaging="false" AllowSorting="False" OnSelectedIndexChanged="GVSpecialityEMR_OnSelectedIndexChanged">
 <Columns>
 <asp:BoundField DataField="MDNAME" HeaderText="Medical Speciality" />
 <asp:BoundField DataField="HEADER_UNIT1" HeaderText="Header: Unit I" />
 <asp:BoundField DataField="HEADER_UNIT2" HeaderText="Header: Unit II" />
 <asp:BoundField DataField="HEADER_UNIT3" HeaderText="Header: Unit III" /> 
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
</div>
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

</form>
</body>
</html>
