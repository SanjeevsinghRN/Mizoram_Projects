<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampBillCategory.aspx.cs" Inherits="CGHS_HealthCampBillCategory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
  <title>HealthCamp Bill Document</title>
 
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../jquery-1.6.min.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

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
</script>

 
<script type="text/javascript" language="javascript">
function  FormFieldValidate()
{
var input=document.getElementById('<%=TxtDocType.ClientID%>').value;
if(input.length <5)
{
 alert('Please Enter '+document.getElementById("<%=lblsubheader.ClientID%>").innerHTML+ ' !!');
 document.getElementById("<%=TxtDocType.ClientID%>").value="";
 document.getElementById("<%=TxtDocType.ClientID%>").focus();
 return false;
}
else  
{
var str="<";
var str1="/>";
var str2="--";
var str3=";";
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
alert('Special Characters are not Allowed !!');
return false;
}
}
return true;
}
</script>
<script language="javascript" type="text/javascript">  
function chkSpecialChars(txtbx)
{
var input=document.getElementById(txtbx).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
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
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%">
<tr> <td> 
<div style="width:100%; " class="headerContent"><asp:Label ID="lblheader" runat="server"></asp:Label></div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="content">
<tr class="headerContent">
 <td><asp:Label ID="lblsubheader" runat="server"></asp:Label><sup>*</sup></td> 
 </tr>
 <tr>
 <td>
 <input id="HidDocID" runat="server" type="hidden" />
  <asp:TextBox ID="TxtDocType" runat="server" MaxLength="50" Width="48%" onblur=" return chkSpecialChars('TxtDocType');"></asp:TextBox></td> 
  </tr>

 <tr >
 <td >
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" Width="120px" OnClientClick="return FormFieldValidate();" OnClick="BtnSaveUpdate_Click"/> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" Width="120px" OnClick="BtnClear_Click" />

</td>
</tr>
<tr>
 <td style="height:300px" valign="top">
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="GVDocType" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 DataKeyNames="CATEGORY_ID" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"  CaptionAlign="Left" AllowPaging="true" PageSize="10" 
 OnSelectedIndexChanged="GVDocType_SelectedIndexChanged"  >
 <Columns>
 <asp:BoundField DataField="ENTITY_CODE" HeaderText="ENTITY" SortExpression="ENTITY_CODE" Visible="false"/>
 <asp:BoundField DataField="CATEGORY_TYPE"  SortExpression="CATEGORY_TYPE"/> 
 <asp:BoundField DataField="UPDATED_BY" HeaderText="Updated By" SortExpression="UPDATED_BY"/>
 <asp:BoundField DataField="UPDATE_TIME" HeaderText="Update Time " SortExpression="UPDATE_TIME"/>
 <asp:CommandField ShowSelectButton="True" SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>

 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="GVDocType" /> 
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
</td></tr></table>
  </form>
</body>
</html>
