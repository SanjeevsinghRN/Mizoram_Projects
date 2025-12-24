<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ItemtypeMaster.aspx.cs" Inherits="Payer_ItemtypeMaster"  EnableSessionState="ReadOnly"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Tax Rate Management Platform </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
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
<script language="javascript" type="text/javascript">
		
  function showHideContent(id, show)
  { 
 if (document.getElementById(id)) 
 {
  var elem = document.getElementById(id);
 if (show) 
 {
  elem.style.display = 'block';
  elem.style.visibility = 'visible';
 } 
 else
 {
  elem.style.display = 'none';
  elem.style.visibility = 'hidden';
 } 
 document.getElementById('Lblmsg').innerText="";
  
 }
  } 	
function ValidateFields()
{

}
</script>
</head>
<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">    
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
    <div style="width:100%" class="headerContent"> Inventory Items Type Management</div>
     <table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
<td>    

  <asp:UpdatePanel id="UpdatePanel2"  runat="server"  UpdateMode="Conditional">
 <contenttemplate>
  <table width="100%" id="TabProviderAcc" runat="server" visible="false">
  <tr class="headerContent"> 
  <td style="width:20%">
  Item Type<sup>*</sup></td>
  <td style="width:80%">
  Item description<sup>*</sup>
  </td>
  </tr>
  
  <tr> 
  <td>
 <asp:TextBox ID="TxtItemType" runat="server" MaxLength="6"></asp:TextBox> 
  </td>
  <td>
 <asp:TextBox ID="TextItem" runat="server" MaxLength="100" Width="80%"></asp:TextBox> 
 </td>
 
  </tr>
  
  <tr>
  <td  colspan="2" >
 <asp:Button ID="BtnUpdate" runat="server" Text="Update"  CssClass="formbutton" OnClientClick="return ValidateFields();" />
 &nbsp; &nbsp; 
 <input type="Button" value="Cancel" id="BtnReset" class="formbutton" onclick="showHideContent('TabProviderAcc', false)" />
 
  </td>
  </tr>
  </table>
  </contenttemplate>  
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="GridProviderAcc"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 
  </td>
  </tr>
  <tr>
  <td >
  <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  
 <asp:GridView CssClass="content" ID="GridProviderAcc" runat="server" Width="100%" AllowPaging="false"  
  AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" DataKeyNames="HOSPCODE,BANKCODE,ACCTYPEID" >
  <Columns>  
  <asp:BoundField DataField="HOSPNAME" HeaderText="Item Type"/>
  <asp:BoundField DataField="HOSPNAME" HeaderText="Description"/>
  <asp:BoundField DataField="HOSPNAME" HeaderText="Updated By"/>
  <asp:BoundField DataField="HOSPNAME" HeaderText="Update Time"/>
  <asp:CommandField ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
  </Columns>
  <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"  />
 </asp:GridView>
 </ContentTemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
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
