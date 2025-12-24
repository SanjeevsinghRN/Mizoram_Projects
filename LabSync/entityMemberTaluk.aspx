<%@ Page Language="C#" AutoEventWireup="true" CodeFile="entityMemberTaluk.aspx.cs" Inherits="LabSync_entityMemberTaluk" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Entity Based Member Taluk Master database </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 <script type="text/javascript" language="javascript">

 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 
function chkSpecialChars()
{
var input=document.getElementById('<%=TxtTaluk.ClientID %>').value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;"; 
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById('<%=TxtTaluk.ClientID %>').focus();
return false;
}
}
return true;
}
 
function validateText()
{
var card=document.getElementById('<%=TxtTaluk.ClientID %>').value;
var str="<";
var str1="/>";
var str2="--";
if((card.indexOf(str)>=0)||(card.indexOf(str1)>=0)||(card.indexOf(str2)>=0))
{
 alert("Please Remove Special Char.(<,/>,--,;)!!");
 document.getElementById('<%=TxtTaluk.ClientID %>').focus();
 return false;
}
else
{
return true;
}
}
 
 function ValidateFields()
 {
 if(document.getElementById('<%=ddlEntity.ClientID%>').value=="0")
 {
 alert("Please Select Entity !!");
 document.getElementById("<%=ddlEntity.ClientID%>").focus();
 return false;
 }  
 if(document.getElementById('<%=TxtTaluk.ClientID%>').value.length<3)
 {
 alert("Please Enter Taluk !!");
 document.getElementById("<%=TxtTaluk.ClientID%>").focus();
 return false;
 } 
 if(!chkSpecialChars())
 {
 return false;
 }
 if(!validateText())
 {
 return false;
 }
 }
 
 function ResetFields()
 {
 document.getElementById("<%=TxtTaluk.ClientID%>").value="";
 }
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%">
 <tr>
 <td style="height:500px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent"> Entity Based Member Taluk Database Management
 </div>
 <asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="150px">Entity<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" >
 </asp:DropDownList>
 <br /> 
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="150px">Taluk<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtTaluk" runat="server" MaxLength="50"></asp:TextBox>
 <br />
<asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Add New Taluk" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click" ></asp:Button>
 <br /> 
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
     <br />
 <asp:GridView CssClass="content" ID="GridView1" runat="server" AutoGenerateColumns="False"  AllowPaging="True" PageSize="10" AllowSorting="True" RowHeaderColumn="HOSPITAL" Width="100%" OnPageIndexChanging="GV_PageIndexChanging" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GV_OnRowDataBound" >
 <Columns>
 <asp:BoundField DataField="entityname" HeaderText="Entity Name" SortExpression="entityname" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" SortExpression="ENTITYCODE" />
 <asp:BoundField DataField="TALUKNAME" HeaderText="Taluk" SortExpression="TALUKNAME" />
 <asp:CommandField ShowSelectButton="True" SelectText="Delete" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 <AlternatingRowStyle HorizontalAlign="Left" BackColor="GhostWhite" />
 </asp:GridView> 
 </contenttemplate> 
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
 </form>
</body>
</html>

