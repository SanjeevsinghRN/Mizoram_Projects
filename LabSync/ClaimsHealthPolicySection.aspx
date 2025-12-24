<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsHealthPolicySection.aspx.cs" ValidateRequest="false" Inherits="LabSync_ClaimsHealthPolicySection" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Policy Section Master database </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript">

 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=130; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 
 function ValidateFields()
 {
 if(document.getElementById('<%=ddlEntity.ClientID%>').value=="0")
 {
 alert("Please Select Payer !!");
 document.getElementById("<%=ddlEntity.ClientID%>").focus();
 return false;
 }  
 if(document.getElementById('<%=TxtSection.ClientID%>').value.length<3)
 {
 alert("Please Enter Policy Section !!");
 document.getElementById("<%=TxtSection.ClientID%>").focus();
 return false;
 } 
 if(document.getElementById('<%=TxtSecDescription.ClientID%>').value.length<3)
 {
 alert("Please Enter Section Description!!");
 document.getElementById("<%=TxtSecDescription.ClientID%>").focus();
 return false;
 } 
 }
 
 function ResetFields()
 {
 document.getElementById("<%=TxtSection.ClientID%>").value="";
 }
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width:100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td style="height:400px; vertical-align:top"> 
 <div style="width:100%;" class="headerContent"> Policy Section Master Database Management
 </div>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Label1" runat="server" CssClass="contentbold" Width="150px">Payer<sup>*</sup></asp:Label> : 
 <asp:DropDownList ID="ddlEntity" runat="server" CssClass="content" >
 </asp:DropDownList>
 <br /> 
 <asp:Label ID="Label3" runat="server" CssClass="contentbold" Width="150px">Policy Section<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtSection" runat="server" MaxLength="50"></asp:TextBox>
 <br />
  <asp:Label ID="Label2" runat="server" CssClass="contentbold" Width="150px">Section Description<sup>*</sup></asp:Label> :
 <asp:TextBox ID="TxtSecDescription" runat="server" MaxLength="500" Width="70%"></asp:TextBox>
 <br />
<asp:Button id="BtnSave" runat="server" CssClass="formbutton" Text="Add New Section" OnClientClick="return ValidateFields();" OnClick="BtnSave_Click"  ></asp:Button>
 </contenttemplate> 
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnSave"></asp:AsyncPostBackTrigger>
 <asp:AsyncPostBackTrigger ControlID="Gridpolicy"></asp:AsyncPostBackTrigger>
 </Triggers>
 </asp:UpdatePanel>
 <br /> 
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<br />
 <asp:GridView CssClass="content" ID="Gridpolicy" runat="server" AutoGenerateColumns="False"  AllowPaging="True" PageSize="20" AllowSorting="True" DataKeyNames="SECTIONID,ENTITYCODE" RowHeaderColumn="HOSPITAL" Width="100%" OnSelectedIndexChanged="Gridpolicy_SelectedIndexChanged" OnPageIndexChanging="Gridpolicy_PageIndexChanging" >
 <Columns>
 <asp:BoundField DataField="TPANAME" HeaderText="Payer Name" SortExpression="TPANAME" />
 <asp:BoundField DataField="ENTITYCODE" HeaderText="Entity Code" Visible="false" />
 <asp:BoundField DataField="SECTIONID" HeaderText="Policy Section ID" Visible="false" />
 <asp:BoundField DataField="SECTIONCODE" HeaderText="Policy Section" SortExpression="TPANAME" />
 <asp:BoundField DataField="SECTIONDESC" HeaderText="Policy Section Description" SortExpression="TPANAME" />
 <asp:CommandField ShowSelectButton="True" SelectText="Update" /> 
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
