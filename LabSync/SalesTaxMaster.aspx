<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SalesTaxMaster.aspx.cs" Inherits="LabSync_SalesTaxMaster" EnableSessionState="ReadOnly" %>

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
    <div style="width:100%" class="headerContent"> Salex Tax Rate Management</div>
     <table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
<td>    

  <asp:UpdatePanel id="UpdatePanel2"  runat="server"  UpdateMode="Conditional">
 <contenttemplate>
  <table width="100%" id="TabProviderAcc" runat="server" visible="True">
  <tr class="headerContent"> 
  <td style="width:20%">
  Item Type</td>
  <td style="width:20%">
  Country<sup>*</sup>
  </td>
  <td style="width:20%">
  State 
  </td>
  <td style="width:20%" >
County/District 
  </td> 
  <td style="width:20%" >
 City
  </td>
  </tr>
  <tr> 
  <td>
  <asp:DropDownList ID="DdlItem" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
  </td>
  <td>
 <asp:DropDownList ID="DdlCountry" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
  </td>
  <td>
  <asp:UpdatePanel id="UpdatePanel3"  runat="server"  UpdateMode="Conditional">
 <contenttemplate>
<asp:DropDownList ID="DdlState" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
   </contenttemplate>  
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DdlCountry"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 </td>
  <td>
  <asp:UpdatePanel id="UpdatePanel4"  runat="server"  UpdateMode="Conditional">
 <contenttemplate>
 <asp:DropDownList ID="DdlCounty" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
   </contenttemplate>  
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DdlState"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePanel5"  runat="server"  UpdateMode="Conditional">
 <contenttemplate>
 <asp:DropDownList ID="DdlCity" runat="server" CssClass="content" Width="97%">
   </asp:DropDownList>
    </contenttemplate>  
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DdlCounty"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 </td>
   
  </tr>
  <tr class="headerContent"> 
  <td  >
  </td>
  <td  >
  State Tax (%)<sup>*</sup>
  </td>
  <td  >
  County/District (%) 
  </td>
  <td   >
 City (%) 
  </td> 
  <td   >
 Total (%)
  </td>

  </tr>
  <tr> 
  <td>
 
  </td>
  <td>
 <asp:TextBox ID="TxtStateTax" runat="server" MaxLength="6"></asp:TextBox> 
  </td>
  <td>
 <asp:TextBox ID="TxtDistrictTax" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
  <td>
 <asp:TextBox ID="TxtCityTax" runat="server" MaxLength="6"></asp:TextBox> 
 </td>
  <td>
 <asp:TextBox ID="TxtTotalTax" runat="server" MaxLength="6"></asp:TextBox> 
  </td> 
  </tr>
  
  <tr>
  <td  colspan="5" >
 <asp:Button ID="BtnUpdate" runat="server" Text="Save"  CssClass="formbutton" OnClientClick="return ValidateFields();" OnClick="BtnUpdate_Click" />
 &nbsp; &nbsp; 
 <input type="Button" value="Cancel" id="BtnReset" class="formbutton" onclick="showHideContent('TabProviderAcc', false)" />
 
  </td>
  </tr>
  </table>
  </contenttemplate>  
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="GVSalTax"></asp:AsyncPostBackTrigger>
 </Triggers> 
 </asp:UpdatePanel>
 
  </td>
  </tr>
  <tr>
  <td >
  <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
 <ContentTemplate>
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  
 <asp:GridView CssClass="content" ID="GVSalTax" runat="server" Width="100%" AllowPaging="false"  
  AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
  CaptionAlign="Left" OnSelectedIndexChanged="GVSalTax_OnSelectedIndexChanged"  DataKeyNames="ITEMID" >
  <Columns>            
  <asp:BoundField DataField="ITEMTYPE" HeaderText="Item Type"/>
  <asp:BoundField DataField="COUNTRY" HeaderText="Country"/>
  <asp:BoundField DataField="STATE" HeaderText="State"/>
  <asp:BoundField DataField="DISTRICT" HeaderText="County/District"/>
  <asp:BoundField DataField="CITY" HeaderText="City"/>
  <asp:BoundField DataField="STATETAX" HeaderText="State Tax(%)"/>
  <asp:BoundField DataField="DISTRICTTAX" HeaderText="County (%)"/>
  <asp:BoundField DataField="CITYTAX" HeaderText="City (%)"/>
  <asp:BoundField DataField="TOTALTAX" HeaderText="Total (%)"/>
  <asp:BoundField DataField="ENTRYBY" HeaderText="Updated By"/>
  <asp:BoundField DataField="ENTRYDATE" HeaderText="Update Time"/>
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
