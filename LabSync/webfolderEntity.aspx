<%@ Page Language="C#" AutoEventWireup="true" CodeFile="webfolderEntity.aspx.cs" Inherits="LabSync_webfolderEntity" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>hConnect: Manage Provider Logos </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
  <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script language="javascript" type="text/javascript">
 function ValidateFields()
 { 
 if(document.getElementById("<%=LblEntityname.ClientID%>").innerHTML.length<3)
 {
  alert("Please Select One Entity !!");
  return false;
 }  
 
 if(document.getElementById("<%=TxtWebfolder.ClientID%>").value.length<4)
 {
  alert("Please Enter Entity Web folder !!");
  document.getElementById("<%=TxtWebfolder.ClientID%>").focus();
  return false;
 } 
 
 if(document.getElementById("<%=DdlPlatform.ClientID%>").value=="0")
 {
  alert("Please Select Entity Platform Home-page !!");
  document.getElementById("<%=DdlPlatform.ClientID%>").focus();
  return false;
 } 
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
 setTimeout('ShowButton()',10000);  
 }
 
 function ShowButton() 
 {
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
 }
 </script>
 </head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td  class="headerContent">
 Manage Entity Web Folder
 </td>
 </tr>
 <tr>
 <td > 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;" runat="server" id="TB_WebFolder" visible="false"> 
 <tr>
 <td style="width:25%" class="contentbold">
 Entity Name<sup>*</sup></td>
 <td style="width:75%" >
 <asp:Label ID="LblEntityname" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Web folder<sup>*</sup></td>
 <td >
 <asp:TextBox ID="TxtWebfolder" runat="server" Width="400px" MaxLength="100"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentbold">
 Entity Platform Home-page<sup>*</sup></td>
 <td >
     <asp:DropDownList ID="DdlPlatform" runat="server" CssClass="content">
     </asp:DropDownList>
 </td>
 </tr>
 
 <tr>
 <td colspan="2"> 
 <asp:Button ID="BTNUpdate" runat="server" Text="Update" CssClass="formbutton" OnClientClick="return ValidateFields();" OnClick="BTNUpdate_Click"/>
 </td>
 </tr>
 </table> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="GridAdWords" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnYes" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 
 </tr>
 
 
 <tr>
 <td > 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridAdWords" runat="server" Width="100%" AllowPaging="true" PageSize="20" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" DataKeyNames="entitycode" OnSelectedIndexChanged="GridAdWords_SelectedIndexChanged" OnPageIndexChanging="GridAdWords_PageIndexChanging">
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Entity Name" />
 <asp:BoundField DataField="WEBFOLDER" HeaderText="Entity Web folder">
 </asp:BoundField>
 <asp:BoundField DataField="HOMEPAGE" HeaderText="Entity Platform Home-page" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 
  <asp:Panel ID="PanelConfirm" runat="server" Style="display: none; width:600px" CssClass="modalPopup">
 <div class="content">
  <asp:Panel ID="Panel4" runat="server"  CssClass="headerContent">  
 <asp:Label id="LblCusName" runat="server" ></asp:Label>
  </asp:Panel>
  </div>
 <br /> 
  <div style="text-align: center;">  
  <asp:Button ID="BtnYes" runat="server" Text="Yes"  Width="80" CssClass="formbutton" OnClick="BTNUpdateYes_Click"/>&nbsp;&nbsp;
  <asp:Button ID="BtnNo" runat="server" Width="80" Text="No" CssClass="formbutton"/> 
  <input type="hidden" runat="server" id="HidTarget" />
  </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"  
  TargetControlID="HidTarget" BehaviorID="MPE2" 
  PopupControlID="PanelConfirm"  X="250" Y="150"
  CancelControlID="BtnNo"  PopupDragHandleControlID="PanelConfirm" />   
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>
 

 </form>
</body>
</html>
