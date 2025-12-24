<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OTNotes_Preauth.aspx.cs"
Inherits="CGHS_OTNotes_Preauth" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
Namespace="System.Web.UI" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>OT Notes Upload</title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />

<script type="text/javascript" src="../HISClientValidate.js"> </script>

<script type="text/javascript" language="javascript" />

<style type="text/css">
body {font-family: verdana, arial, helvetica, sans-serif;font-size: 12px;}
 h1 {color: #C7D92C;	font-size: 18px; font-weight: 400;}
a {	color: white;}
#text {	margin: 25px; }
ul { list-style: none; }

.example {	
	padding: 0 20px;
	float: left;		
	width: 230px;
}

.wrapper {
	width: 133px;
	margin: 0 auto;
}

div.button {
	height: 20px;	
	width: 133px;
	
	
	font-size: 14px;
	color: #C7D92C;
	text-align: center;
	padding-top: 15px;
}
div.button.hover {
	background: url(button.png) 0 56px;
	color: #95A226;	
}
</style>

<script type="text/javascript" src="../FileUpload_Scripts/jquery-1.2.6.min.js"></script>

<script type="text/javascript" src="../Fileupload_Jquery/jquery.ajax_upload.0.6.min.js"></script>

<script type="text/javascript">/*<![CDATA[*/
$(document).ready(function()
{
alert('');
	var button = $('#btn'), interval;
		$.ajax_upload(button,{
		action: 'FileHandler.ashx',
		name: 'myfile',
		onSubmit : function(file, ext){
			// change button text, when user selects file			
			button.text('Uploading');
			
			// If you want to allow uploading only 1 file at time,
			// you can disable upload button
			this.disable();
			
			// Uploding -> Uploading. -> Uploading...
			interval = window.setInterval(function(){
				var text = button.text();
				if (button.text().length < 13){
					button.text(button.text() + '.');					
				} else {
					button.text('Uploading');				
				}
			}, 200);
		},
		onComplete: function(file, response){
			button.text('Upload');
			
			// Although plugins emulates hover effect automatically,
			// it doens't work when button is disabled
			button.removeClass('hover');
			
			window.clearInterval(interval);
						
			// enable upload button
			this.enable();
			
			$("#<%= lblMsg.ClientID %>").text(file);		
									
		}
	});
	
	
});/*]]>*/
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
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
</ajaxToolkit:ToolkitScriptManager>
<div>
<table class="content" width="100%">
<tr>
<td colspan="4" class="headerContent1">
OT Notes for Ref ID:
<asp:Label ID="LBLRefId" runat="server" Width="30%"></asp:Label>
Patient Name:
<asp:Label ID="LBLPatientName" runat="server"></asp:Label>
</td>
</tr>
<tr id="tr_Upload" runat="server" visible="false">
<td colspan="3">
<asp:FileUpload ID="FileOtNotes" runat="server" />
<%--<div id="btn" class="button" > Upload</div>--%>
</td>
<td>
<asp:Button ID="BtnUpload" Style="width: 140px;" runat="server" Text="Upload" CssClass="formbutton"
OnClick="BtnUpload_Click" /></td>
</tr>
<tr>
<td>
</td>
<td colspan="3">
<asp:Label ID="lblMsg" runat="server" CssClass="bluecontentbold" Width="49%"></asp:Label>
</td>
</tr>
<tr>
<td colspan="4">

<asp:GridView CssClass="content" ID="GV_OTNotes" runat="server" Width="100%" AutoGenerateColumns="False"
HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"
AllowPaging="false" OnRowCommand="GV_OTNotes_RowCommand">
<Columns>
<asp:BoundField DataField="HID" HeaderText="HID" />
<asp:TemplateField HeaderText="Affidavit File">
<ItemTemplate>
<asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("FILE_NAME")%>'
Text='<%# Eval("FILE_NAME")%>'></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="CREATED_BY" HeaderText="Created By" />
<asp:BoundField DataField="CREATED_ON" HeaderText="Created On" />
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
</asp:GridView>
<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
</ContentTemplate>
<Triggers>
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
</table>
</div>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
TargetControlID="UpdatePanel1">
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
<div class="container">
<div class="header">
Loading...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
