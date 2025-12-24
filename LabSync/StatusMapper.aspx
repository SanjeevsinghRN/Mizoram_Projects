<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StatusMapper.aspx.cs" Inherits="LabSync_StatusMapper" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Status Add/Update Mapping </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
 function ValidateEntry()
 { 
 var str="<";
var str1="/>";
var str2="--";
var str3=";";
 if(document.getElementById('<%=ddlTPA.ClientID%>').value=="0")
 {
    alert("Please Select a Payer !!");
    document.getElementById('<%=ddlTPA.ClientID%>').focus();
    return false;
 }
 if(document.getElementById('<%=statusDDL.ClientID%>').value=="All status")
 {
    alert("Please Select a HS Status !!");
    document.getElementById('<%=statusDDL.ClientID%>').focus();
    return false;
 }
  if(document.getElementById('<%=TxtMapperstatusid.ClientID%>').value.length<1)
{
 alert('Please Enter Mapper Status Id !!');
 document.getElementById("<%=TxtMapperstatusid.ClientID%>").focus();
 return false;
}
 
 if(document.getElementById('<%=TxtMapperstatus.ClientID%>').value.length<1)
{
 alert('Please Enter Mapper Status !!');
 document.getElementById("<%=TxtMapperstatus.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=DDLEntitytype.ClientID%>').value=="Select")
{
 alert('Please Select Entity Type !!');
 document.getElementById("<%=DDLEntitytype.ClientID%>").focus();
 return false;
}
 if(document.getElementById('<%=BTNUpdate.ClientID%>').value=="Save")
 { 
 if(document.getElementById('<%=GVstatus.ClientID%>'))
 {
 var gridViewCtl = document.getElementById('<%=GVstatus.ClientID%>');
 var excelfield=document.getElementById('<%=statusDDL.ClientID%>').value;
 var excelfieldtype=document.getElementById('<%=DDLEntitytype.ClientID%>').value;
 var mapfield=document.getElementById('<%=TxtMapperstatus.ClientID%>').value;
 var mapcode=document.getElementById('<%=TxtMapperstatusid.ClientID%>').value;
 for(var i=1;i<gridViewCtl.rows.length;i++)
 {
     if((excelfield==gridViewCtl.rows[i].cells[0].innerHTML)&&(mapfield==gridViewCtl.rows[i].cells[2].innerHTML))
     {
        alert("HS Status: "+excelfield+" Already Mapped to Mapper Status: "+gridViewCtl.rows[i].cells[2].innerHTML+"...Please Update it !!");
        document.getElementById('<%=statusDDL.ClientID%>').focus();
        return false;
     }
 }
}
 }
var input=document.getElementById("<%=TxtMapperstatus.ClientID%>").value;
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
 alert("Invalid Mapper Status !!");
 document.getElementById('<%=TxtMapperstatus.ClientID%>').focus();
 return false;
}
}
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GVstatus.ClientID %>'); 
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
 </script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table  style="width:100%;"  onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td>
<div style="width:100%; text-align:center" class="headerContent">Status Mapping
</div>
<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="200px">Payer<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" >
 </asp:DropDownList> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="200px">HS Status<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="statusDDL" runat="server" CssClass="content" ></asp:DropDownList> <br />
 <asp:Label ID="Label5" runat="server" CssClass="contentbold" Width="200px">Mapper Status Id<sup>*</sup></asp:Label> : 
<asp:TextBox ID="TxtMapperstatusid" runat="server" MaxLength="200"></asp:TextBox><br />
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="200px">Mapper Status<sup>*</sup></asp:Label> : 
<asp:TextBox ID="TxtMapperstatus" runat="server" MaxLength="200"></asp:TextBox><br />
  <asp:Label ID="Label4" runat="server" Text="Payer" CssClass="contentbold" Width="200px">Entity Type<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DDLEntitytype" runat="server" CssClass="content" ></asp:DropDownList><br />
  <asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Save" OnClick="BTNUpdate_Click" OnClientClick="return ValidateEntry();" ></asp:Button>
  &nbsp; <asp:Button id="BtnReset" runat="server" CssClass="formbutton" Text="Reset" OnClick="BtnReset_Click" ></asp:Button>
  </contenttemplate>
 <Triggers>
  <asp:asyncPostBackTrigger ControlID="ddlTPA" /> 
  <asp:AsyncPostBackTrigger ControlID="GVstatus" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVstatus" runat="server" Width="100%" AllowPaging="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="MAPPERSTATUSID"  OnSelectedIndexChanged="GVExcelTemplate_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="HSSTATUS" HeaderText="HS Status" />
 <asp:BoundField DataField="MAPPERSTATUSID" HeaderText="Mapper Status Id" />
  <asp:BoundField DataField="MAPPERSTATUS" HeaderText="Mapper Status" />
 <asp:BoundField DataField="STATUSBY" HeaderText="Entity Type">
 </asp:BoundField>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="ddlTPA" />
 <asp:AsyncPostBackTrigger ControlID="BtnReset" />  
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
