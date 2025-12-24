<%@ Page AutoEventWireup="true" CodeFile="HealthCampBillDocument.aspx.cs" Inherits="CGHS_HealthCampBillDocument"
 Language="C#" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
 <title>HealthCamp Bill Document</title>
 <link href="../stylesync.css" rel="stylesheet" type="text/css" />
 <link href="../Progress.css" rel="stylesheet" type="text/css" /> 
 <script language="javascript" src="../LoginValidate.js" type="text/javascript"></script>
 
 <script language="javascript" type="text/javascript">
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


 <script language="javascript" type="text/javascript">
function  FormFieldValidate()
{
var input=document.getElementById('<%=TxtDocType.ClientID%>').value;
if(input.length <5)
{
 alert('Please Enter Document Type !!');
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
 <form id="form1" runat="server">
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
  </ajaxToolkit:ToolkitScriptManager>
  <table style="width: 100%">
 <tr>
  <td>
  <div class="headerContent" style="width: 100%;">
 HealthCamp Bill Document Type Master
  </div>
  <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <ContentTemplate>
  <table class="content" style="width: 100%">
 <tr id="TR_Payerhead" runat="server" class="headerContent">
  <td style="width: 50%">
  Document Category<sup>*</sup></td>
  <td>
  Document Type<sup>*</sup>
  </td>
   </tr>
   <tr id="TR_Payerhead1" runat="server">
  <td>
  <input id="HidDocID" runat="server" type="hidden" />
  <asp:DropDownList ID="DdlDocCat" runat="server" CssClass="content" DataTextField="DOCUMENT_CATEGORY" DataValueField="BILL_DOCUMENT_CATEGORY_MASTER_ID">
  </asp:DropDownList>
  </td>
  <td>
  <asp:TextBox ID="TxtDocType" runat="server" MaxLength="50" Width="98%" onblur="return chkSpecialChars('TxtDocType');"></asp:TextBox></td>
   </tr>
   <tr id="TR_PayerSave" runat="server">
  <td colspan="2">
  <asp:Button ID="BtnSaveUpdate" runat="server" CssClass="formbuttonb" OnClick="BtnSaveUpdate_Click"
   OnClientClick="return FormFieldValidate();"  Text="Save" Width="120px" />&nbsp;
  <asp:Button ID="BtnClear" runat="server" CssClass="formbuttonb" OnClick="BtnClear_Click"
   Text="Clear" Width="120px" />
  </td>
   </tr>
   <tr>
  <td colspan="2" style="height: 300px" valign="top">
  <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
  <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
  <asp:GridView ID="GVDocType" runat="server" AllowPaging="true" AllowSorting="True"
   AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" CaptionAlign="Left"
   CssClass="content" DataKeyNames="BILL_DOCUMENT_TYPE_ID" HorizontalAlign="Left" OnSelectedIndexChanged="GVDocType_SelectedIndexChanged" 
   PageSize="10" Width="100%">
   <Columns>
  <asp:BoundField DataField="DOCUMENT_CATEGORY" HeaderText="Document Category" SortExpression="DOCUMENT_CATEGORY" />
  <asp:BoundField DataField="DOCUMENT_TYPE" HeaderText="Document Type" SortExpression="DOCUMENT_TYPE" />
  <asp:BoundField DataField="UPDATED_BY" HeaderText="Updated By" SortExpression="UPDATED_BY" />
  <asp:BoundField DataField="UPDATE_TIME" HeaderText="Update Time " SortExpression="UPDATE_TIME" />
  <asp:CommandField SelectText="Update" ShowSelectButton="True" />
   </Columns>
   <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
  </asp:GridView>
  </td>
   </tr>
  </table>
 </ContentTemplate>
 <Triggers>
  <asp:AsyncPostBackTrigger ControlID="BtnSaveUpdate" />
  <asp:AsyncPostBackTrigger ControlID="BtnClear" />
  <asp:AsyncPostBackTrigger ControlID="GVDocType"  />
 </Triggers>
  </asp:UpdatePanel>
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
   Updating...</div>
  <div class="body">
   <img alt="" src="../imagesNew/activity.gif" />
  </div>
 </div>
  </asp:Panel>
  </td>
 </tr>
  </table>
 </form>
</body>
</html>
