<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberDependant.aspx.cs" Inherits="Payer_MemberDependant" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
</script>
<script language="javascript" type="text/javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=TxtName.ClientID%>').value.length<3)
{
 alert('Please Enter Dependant Name !!');
 document.getElementById("<%=TxtName.ClientID%>").focus();
 return false;
}
else if(document.getElementById('<%=DdlRelation.ClientID%>').value=="0")
{
 alert('Please Select Dependant\'s Relation with Member !!');
 document.getElementById('<%=DdlRelation.ClientID%>').focus();
 return false;
}
}    
</script>
</head>
<body ondragstart="return false" draggable="false">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Member Dependent Information</div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<table style="width:100%" class="contents">
<tr class="headerContent">
 <td style="width:15%"> Dependant Name<sup>*</sup></td>
 <td style="width:15%"> Relation with Member<sup>*</sup></td>
 <td style="width:10%"> Age (in Years)</td>
 <td style="width:20%"> Dependant ID Card</td>
 <td style="width:12%"> Dependant Tel.No.</td>
 <td style="width:15%"> Dependant Address</td>
 <td style="width:13%"> Dependant Guardian</td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtName" runat="server" MaxLength="50" Width="95%"></asp:TextBox></td>
 <td><asp:DropDownList ID="DdlRelation" runat="server" Width="98%" ></asp:DropDownList></td>
 <td><asp:TextBox ID="TxtAge" runat="server" MaxLength="3" Width="95%"></asp:TextBox></td>
 <td><asp:DropDownList id="DdlIdCard" runat="server" CssClass="content" Width="45%">
 </asp:DropDownList>  <asp:TextBox ID="TxtIdCard" runat="server" MaxLength="30" Width="45%"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtPhone" runat="server" MaxLength="15" Width="95%"></asp:TextBox></td>
 <td><asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" Width="95%" TextMode="MultiLine"></asp:TextBox></td>
 <td> <asp:TextBox ID="TxtGuardian" runat="server" MaxLength="50" Width="95%"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td colspan="7">
 <asp:Button ID="BtnSaveUpdate" runat="server" Text="Save" CssClass="formbuttonb" OnClick="BtnSaveUpdate_OnClick" Width="120px" /> &nbsp; 
 <asp:Button ID="BtnClear" runat="server" Text="Clear" CssClass="formbuttonb" OnClick="BtnClear_OnClick" Width="120px" />
  </td>
 </tr>
 <tr>
 <td colspan="7"> 
 <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <asp:GridView CssClass="content" ID="GVDependants" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" OnRowDataBound="GVDependants_OnRowDataBound" CaptionAlign="Left"
 AllowPaging="false" OnSelectedIndexChanged="GVDependants_OnSelectedIndexChanged" OnRowDeleting="GVDependants_OnRowDeleting" >
 <Columns>
 <asp:BoundField DataField="DEPENDANT" HeaderText="Dependant Name" />
 <asp:BoundField DataField="DEP_RELATION" HeaderText="Relation" />
 <asp:BoundField DataField="DEP_AGE" HeaderText="Age (in Years)" />
 <asp:BoundField DataField="DEP_IDCARD" HeaderText="Nominee ID Card" />
 <asp:BoundField DataField="DEP_PHONE" HeaderText="Nominee Tel.No." />
 <asp:BoundField DataField="DEP_ADDRESS" HeaderText="Nominee Address" />
 <asp:BoundField DataField="DEP_GUARDIAN" HeaderText="Nominee Guardian" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 <asp:CommandField ShowDeleteButton="True"  SelectText="Delete" />
 <asp:TemplateField Visible="False">
 <ItemTemplate>
 <asp:Label ID="LblAddress" runat="server" Text='<%# Eval("ADDRESS") %>'></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns> 
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
</table>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="BtnSaveUpdate" /> 
 <asp:asyncPostBackTrigger ControlID="GVDependants" /> 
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

</form>
</body>
</html>
