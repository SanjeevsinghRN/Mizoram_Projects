<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MapperMailID.aspx.cs" Inherits="LabSync_MapperMailID" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Hospcode Add/Update Mapping </title>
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
if(document.getElementById('<%=txtboxit.ClientID%>').value.length<1)
{
alert('Please Enter  IT Team EmailId !!');
document.getElementById("<%=txtboxit.ClientID%>").focus();
return false;
}
if(EmailIdValidCheck(document.getElementById('<%=txtboxit.ClientID%>').value)==false)
{
alert("Please Enter Valid IT Team EmailId !!");
document.getElementById("<%=txtboxit.ClientID%>").focus();
return false;
} 
if(EmailIdValidCheck(document.getElementById('<%=txtopteam.ClientID%>').value)==false)
{
alert("Please Enter Valid Operation Team EmailId !!");
document.getElementById("<%=txtopteam.ClientID%>").focus();
return false;
} 
if(EmailIdValidCheck(document.getElementById('<%=txtmanage.ClientID%>').value)==false)
{
alert("Please Enter Valid Management EmailId !!");
document.getElementById("<%=txtmanage.ClientID%>").focus();
return false;
} 


if(document.getElementById('<%=BTNUpdate.ClientID%>').value=="Save")
{
if(document.getElementById('<%=GVhospital.ClientID%>'))
{
var gridViewCtl = document.getElementById('<%=GVhospital.ClientID%>');
var excelfield=document.getElementById('<%=ddlTPA.ClientID%>').value;
for(var i=1;i<gridViewCtl.rows.length;i++)
{
 if((excelfield==gridViewCtl.rows[i].cells[1].innerHTML))
 {
    alert("Payer email ids Already added !!");
    return false;
 }
}
}
}
function EmailIdValidCheck(emailid)
{
var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i; 
if(emailid.length>0)
{
if (!emailfilter.test(emailid)){ return false; }
else { return true; } 
}
else
{
return true;
} 
}


var input=document.getElementById("<%=txtboxit.ClientID%>").value;
var input1=document.getElementById("<%=txtopteam.ClientID%>").value;
var input2=document.getElementById("<%=txtmanage.ClientID%>").value;
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
 alert("Invalid  IT Team Email Id !!");
 document.getElementById('<%=txtboxit.ClientID%>').focus();
 return false;
}
if((input1.indexOf(str)>=0)||(input1.indexOf(str1)>=0)||(input1.indexOf(str2)>=0)||(input1.indexOf(str3)>=0))
{
 alert("Invalid  Operation Team Email Id !!");
  document.getElementById('<%=txtopteam.ClientID%>').focus();
 return false;
}
if((input2.indexOf(str)>=0)||(input2.indexOf(str1)>=0)||(input2.indexOf(str2)>=0)||(input2.indexOf(str3)>=0))
{
 alert("Invalid  Management Team Email Id !!");
  document.getElementById('<%=txtmanage.ClientID%>').focus();
 return false;
}
}
 
</script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GVhospital.ClientID %>'); 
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
<div style="width:100%; text-align:center" class="headerContent">Payer Email Id</div>
<asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="200px">Payer<sup>*</sup></asp:Label> : 
<asp:DropDownList ID="ddlTPA" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlTPA_SelectedIndexChanged" ></asp:DropDownList> 
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="200px">IT Team<sup>*</sup></asp:Label> : 
<asp:TextBox ID="txtboxit" runat="server" MaxLength="100" Width="300px"></asp:TextBox><br />
  <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="200px">Operation Team</asp:Label> : 
<asp:TextBox ID="txtopteam" runat="server" MaxLength="100" Width="300px"></asp:TextBox><br />
  <asp:Label ID="Label4" runat="server" CssClass="contentbold" Width="200px">Management</asp:Label> : 
<asp:TextBox ID="txtmanage" runat="server" MaxLength="200" Width="300px" ></asp:TextBox><br />
<asp:Button id="BTNUpdate" runat="server" CssClass="formbutton" Text="Save"  OnClientClick="return ValidateEntry();" OnClick="BTNUpdate_Click" ></asp:Button>
&nbsp;<asp:Button id="BtnReset" runat="server" CssClass="formbutton" Text="Reset" OnClick="BtnReset_Click" ></asp:Button>
  </contenttemplate>
 <Triggers>
  <asp:asyncPostBackTrigger ControlID="ddlTPA" /> 
  <asp:AsyncPostBackTrigger ControlID="GVhospital" /> 
 </Triggers>
 </asp:UpdatePanel> 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> <input type="hidden" id="HidFd" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVhospital" runat="server" Width="100%" AllowPaging="false"
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" DataKeyNames="ENTITYCODE" OnSelectedIndexChanged="GVExcelTemplate_SelectedIndexChanged" >
 <Columns>
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Payer Name" />
  <asp:BoundField DataField="ENTITYCODE" HeaderText="Payer Code" />
 <asp:BoundField DataField="ITTEAM" HeaderText=" IT Team">
 </asp:BoundField>
  <asp:BoundField DataField="OPTEAM" HeaderText="Operation Team">
 </asp:BoundField>
 <asp:BoundField DataField="MANTEAM" HeaderText="Management">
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
