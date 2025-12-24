<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InscmpMapper.aspx.cs" Inherits="LabSync_InscmpMapper" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Insurance Company Add/Update Mapping </title>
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
 if(document.getElementById('<%=DdlInsComp.ClientID%>').value=="0")
 {
    alert("Please Select a Insurance Company !!");
    document.getElementById('<%=DdlInsComp.ClientID%>').focus();
    return false;
 }
 if(document.getElementById('<%=TxtMapperinscode.ClientID%>').value.length<1)
{
 alert('Please Enter Mapper Insurance Code !!');
 document.getElementById("<%=TxtMapperinscode.ClientID%>").focus();
 return false;
}
 if(document.getElementById('<%=TxtMapperinsname.ClientID%>').value.length<1)
{
 alert('Please Enter Mapper Insurance Name !!');
 document.getElementById("<%=TxtMapperinsname.ClientID%>").focus();
 return false;
}
  if(document.getElementById('<%=BTNUpdate.ClientID%>').value=="Save")
 { 
 if(document.getElementById('<%=GVinscmp.ClientID%>'))
 {
 var gridViewCtl = document.getElementById('<%=GVinscmp.ClientID%>');
 var excelfield=document.getElementById('<%=DdlInsComp.ClientID%>').value;
 var mapfield=document.getElementById('<%=TxtMapperinscode.ClientID%>').value;
 for(var i=1;i<gridViewCtl.rows.length;i++)
 {
     if((excelfield==gridViewCtl.rows[i].cells[1].innerHTML))
     {
         alert("HS Insurance Company Field Already Mapped to Mapper Insurance Name: "+gridViewCtl.rows[i].cells[3].innerHTML+"...Please Update it !!");
         document.getElementById('<%=DdlInsComp.ClientID%>').focus();
         return false;
     } 
 }
 }
 }
var input=document.getElementById("<%=TxtMapperinscode.ClientID%>").value;
var input1=document.getElementById("<%=TxtMapperinsname.ClientID%>").value;
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
 alert("Invalid Mapper Insurance Code !!");
  document.getElementById('<%=TxtMapperinscode.ClientID%>').focus();
 return false;
}
if((input1.indexOf(str)>=0)||(input1.indexOf(str1)>=0)||(input1.indexOf(str2)>=0)||(input1.indexOf(str3)>=0))
{
 alert("Invalid Mapper Insurance Name !!");
  document.getElementById('<%=TxtMapperinsname.ClientID%>').focus();
 return false;
}
}
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GVinscmp.ClientID %>'); 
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
<div style="width:100%;">
<div style="width:100%; text-align:center" class="headerContent">Insurance Company Mapping
</div>
<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="200px">Payer<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" >
 </asp:DropDownList> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="200px">Insurance Company<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="DdlInsComp" runat="server" CssClass="content" >
 </asp:DropDownList> <br />
  <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="200px">Mapper Insurance Code<sup>*</sup></asp:Label> : 
<asp:TextBox ID="TxtMapperinscode" runat="server" MaxLength="200"></asp:TextBox><br />
<asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="200px">Mapper Insurance Name<sup>*</sup></asp:Label> : 
<asp:TextBox ID="TxtMapperinsname" runat="server" MaxLength="200"></asp:TextBox><br />
   <asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Save" OnClick="BTNUpdate_Click" OnClientClick="return ValidateEntry();" ></asp:Button>
   &nbsp; <asp:Button id="BtnReset" runat="server" CssClass="formbutton" Text="Reset" OnClick="BtnReset_Click" ></asp:Button>
  
  </contenttemplate>
 <Triggers>
  <asp:asyncPostBackTrigger ControlID="ddlTPA" /> 
  <asp:asyncPostBackTrigger ControlID="GVinscmp" /> 
 </Triggers>
 </asp:UpdatePanel> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVinscmp" runat="server" Width="100%" AllowPaging="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="HSINSCMPCODE" OnSelectedIndexChanged="GVExcelTemplate_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="HSINSCMPNAME" HeaderText="HS InsCmp Name" />
  <asp:BoundField DataField="HSINSCMPCODE" HeaderText="HS InsCmp Code" />
 <asp:BoundField DataField="MAPPERINSCMPCODE" HeaderText="Mapper InsCmp Code">
 </asp:BoundField>
  <asp:BoundField DataField="MAPPERINSCMPNAME" HeaderText="Mapper InsCmp Name">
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
 </div>
 </form>
</body>
</html>
