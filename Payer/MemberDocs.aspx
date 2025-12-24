<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberDocs.aspx.cs" Inherits="hr_hrDocs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server"><title>Employee Documents Management </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
 function ValidateFile()
{
 var regexpr=/(.JPG|.JPEG|.GIF|.PDF|.jpeg|.jpg|.gif|.pdf|.DOC|.doc)$/;
 var flag=true;
 var control="<%=File0.ClientID%>"; 
 if (document.getElementById(control).value.length<3)
 {
 alert("Please Select a  File!");
 return false;
 }
 
 if (document.getElementById(control).value.search(regexpr)==-1) 
 { 
 alert("Only pdf, doc, jpg and gif File Format is Allowed !!");
 return false;
 }
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%;" class="headerContent">Member Documents</div>
 <table style="width:100%" class="content" onmouseover="parent.resizeCaller();">
 <tr>
 <td>
     &nbsp;<asp:FileUpload ID="File0" runat="server" />
 &nbsp;
 <asp:TextBox ID="txtremark0" runat="server" MaxLength="150" Width="60%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtremark0" WatermarkText="Enter File Related Remarks" WatermarkCssClass="watermarked" />
<br />
 &nbsp; <asp:Button ID="BtnUpload" runat="server" Text="Upload New File" CssClass="formbutton" Width="120px" OnClick="BtnUpload_Click" OnClientClick="return ValidateFile();"/>
 
 <br />
 
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <br />
 <asp:GridView ID="GVUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%" OnSelectedIndexChanged="GVUploadedFiles_SelectedIndexChanged" OnRowDeleting="GVNominees_OnRowDeleting" OnRowDataBound="GVNominees_OnRowDataBound" >
 <AlternatingRowStyle BackColor="GhostWhite"/>
 <Columns>
 <asp:BoundField DataField="FILENAME" HeaderText="Uploaded Reports/Files" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
  <asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
  </contenttemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="GVUploadedFiles" /> 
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
 <br />
 </form>
 </body>
</html>
